using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using AstatRadon.Core.Models;
using Microsoft.Data.Sqlite;

namespace AstatRadon.Infrastructure.Persistence;

public sealed class LocalStore(string path, bool readOnly = false)
{
	private readonly SemaphoreSlim gate = new SemaphoreSlim(1, 1);

	private static void ValidateNote(Note note)
	{
		if (note.Id.Length is < 1 or > 200 || note.Title.Length > 200 || note.Content.Length > 2000000 || note.Tags.Length > 2000)
			throw new ArgumentException("Запись превышает допустимый размер.");
		if (note.Kind is not ("Note" or "Case" or "Evidence") || note.Status is not ("Open" or "Active" or "On Hold" or "Closed") || note.Priority is not ("Low" or "Normal" or "High" or "Critical"))
			throw new ArgumentException("Тип, статус или приоритет записи недопустим.");
	}

	private SqliteConnection Open()
	{
		string directory = Path.GetDirectoryName(Path.GetFullPath(path)) ?? throw new InvalidOperationException("Не удалось определить каталог локальной базы данных.");
		Directory.CreateDirectory(directory);
		SqliteConnection sqliteConnection = new SqliteConnection(new SqliteConnectionStringBuilder
		{
			DataSource = path,
			Mode = readOnly ? SqliteOpenMode.ReadOnly : SqliteOpenMode.ReadWriteCreate,
			Pooling = false
		}.ToString());
		try
		{
			sqliteConnection.Open();
			sqliteConnection.CreateFunction("contains_text", (string? text, string? search) => (text?.Contains(search ?? "", StringComparison.OrdinalIgnoreCase) ?? false) ? 1 : 0, isDeterministic: true);
			return sqliteConnection;
		}
		catch
		{
			sqliteConnection.Dispose();
			throw;
		}
	}

	private async Task<T> WithConnection<T>(Func<SqliteConnection, T> action, CancellationToken ct = default(CancellationToken))
	{
		await gate.WaitAsync(ct);
		try
		{
			return await Task.Run(() =>
			{
				ct.ThrowIfCancellationRequested();
				using SqliteConnection arg = Open();
				return action(arg);
			}, ct);
		}
		finally
		{
			gate.Release();
		}
	}

	public Task InitializeAsync()
	{
		return WithConnection((SqliteConnection db) =>
		{
			using (SqliteCommand sqliteCommand = db.CreateCommand())
			{
				sqliteCommand.CommandText = "PRAGMA journal_mode=WAL; PRAGMA synchronous=FULL;";
				sqliteCommand.ExecuteNonQuery();
			}
			using SqliteTransaction sqliteTransaction = db.BeginTransaction();
			using SqliteCommand sqliteCommand2 = db.CreateCommand();
			sqliteCommand2.Transaction = sqliteTransaction;
			sqliteCommand2.CommandText = "CREATE TABLE IF NOT EXISTS schema_version(version INTEGER PRIMARY KEY);\nCREATE TABLE IF NOT EXISTS settings(key TEXT PRIMARY KEY, value TEXT NOT NULL);\nCREATE TABLE IF NOT EXISTS notes(id TEXT PRIMARY KEY, title TEXT NOT NULL, content TEXT NOT NULL, pinned INTEGER NOT NULL DEFAULT 0, favorite INTEGER NOT NULL DEFAULT 0, updated TEXT NOT NULL, kind TEXT NOT NULL DEFAULT 'Note', status TEXT NOT NULL DEFAULT 'Open', priority TEXT NOT NULL DEFAULT 'Normal', tags TEXT NOT NULL DEFAULT '');\nINSERT OR IGNORE INTO schema_version VALUES(1);";
			int result = sqliteCommand2.ExecuteNonQuery();
			sqliteCommand2.CommandText = "SELECT MAX(version) FROM schema_version";
			int version = Convert.ToInt32(sqliteCommand2.ExecuteScalar());
			if (version is < 1 or > 2)
			{
				throw new InvalidOperationException("Версия базы данных не поддерживается. Обновите приложение.");
			}
			if (version == 1)
			{
				var columns = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
				sqliteCommand2.CommandText = "PRAGMA table_info(notes)";
				using (SqliteDataReader reader = sqliteCommand2.ExecuteReader()) while (reader.Read()) columns.Add(reader.GetString(1));
				sqliteCommand2.CommandText = "";
				if (!columns.Contains("kind")) { sqliteCommand2.CommandText = "ALTER TABLE notes ADD COLUMN kind TEXT NOT NULL DEFAULT 'Note'"; sqliteCommand2.ExecuteNonQuery(); }
				if (!columns.Contains("status")) { sqliteCommand2.CommandText = "ALTER TABLE notes ADD COLUMN status TEXT NOT NULL DEFAULT 'Open'"; sqliteCommand2.ExecuteNonQuery(); }
				if (!columns.Contains("priority")) { sqliteCommand2.CommandText = "ALTER TABLE notes ADD COLUMN priority TEXT NOT NULL DEFAULT 'Normal'"; sqliteCommand2.ExecuteNonQuery(); }
				if (!columns.Contains("tags")) { sqliteCommand2.CommandText = "ALTER TABLE notes ADD COLUMN tags TEXT NOT NULL DEFAULT ''"; sqliteCommand2.ExecuteNonQuery(); }
				sqliteCommand2.CommandText = "INSERT OR IGNORE INTO schema_version VALUES(2)"; sqliteCommand2.ExecuteNonQuery();
			}
			sqliteTransaction.Commit();
			return result;
		});
	}

	public Task<string?> GetSettingAsync(string key)
	{
		return WithConnection((SqliteConnection db) =>
		{
			using SqliteCommand sqliteCommand = db.CreateCommand();
			sqliteCommand.CommandText = "SELECT value FROM settings WHERE key=$key";
			sqliteCommand.Parameters.AddWithValue("$key", key);
			return sqliteCommand.ExecuteScalar() as string;
		});
	}

	public Task SetSettingAsync(string key, string value)
	{
		return WithConnection((SqliteConnection db) =>
		{
			using SqliteCommand sqliteCommand = db.CreateCommand();
			sqliteCommand.CommandText = "INSERT INTO settings VALUES($key,$value) ON CONFLICT(key) DO UPDATE SET value=excluded.value";
			sqliteCommand.Parameters.AddWithValue("$key", key);
			sqliteCommand.Parameters.AddWithValue("$value", value);
			return sqliteCommand.ExecuteNonQuery();
		});
	}

	public Task CheckIntegrityAsync(CancellationToken cancellationToken = default)
	{
		return WithConnection(db =>
		{
			using var command = db.CreateCommand();
			command.CommandText = "PRAGMA integrity_check";
			using var registration = cancellationToken.Register(command.Cancel);
			cancellationToken.ThrowIfCancellationRequested();
			if (command.ExecuteScalar() as string != "ok")
				throw new InvalidDataException("Резервная копия базы повреждена.");
			cancellationToken.ThrowIfCancellationRequested();
			return true;
		}, cancellationToken);
	}

	public Task<List<Note>> SearchNotesAsync(string search = "")
	{
		return WithConnection((SqliteConnection db) =>
		{
			using SqliteCommand sqliteCommand = db.CreateCommand();
			bool legacySnapshot = false;
			if (readOnly)
			{
				sqliteCommand.CommandText = "SELECT MAX(version) FROM schema_version";
				int version = Convert.ToInt32(sqliteCommand.ExecuteScalar(), CultureInfo.InvariantCulture);
				if (version is < 1 or > 2) throw new InvalidOperationException("Версия базы данных не поддерживается.");
				legacySnapshot = version == 1;
			}
			sqliteCommand.CommandText = legacySnapshot
				? "SELECT id,title,content,pinned,favorite,updated,'Note','Open','Normal','' FROM notes WHERE contains_text(title || ' ' || content,$search)=1 ORDER BY pinned DESC,updated DESC"
				: "SELECT id,title,content,pinned,favorite,updated,kind,status,priority,tags FROM notes WHERE contains_text(title || ' ' || content || ' ' || kind || ' ' || status || ' ' || priority || ' ' || tags,$search)=1 ORDER BY pinned DESC,updated DESC";
			sqliteCommand.Parameters.AddWithValue("$search", search);
			using SqliteDataReader sqliteDataReader = sqliteCommand.ExecuteReader();
			List<Note> list = new List<Note>();
			while (sqliteDataReader.Read())
			{
				list.Add(new Note(sqliteDataReader.GetString(0), sqliteDataReader.GetString(1), sqliteDataReader.GetString(2), sqliteDataReader.GetBoolean(3), sqliteDataReader.GetBoolean(4), DateTimeOffset.Parse(sqliteDataReader.GetString(5), CultureInfo.InvariantCulture), sqliteDataReader.GetString(6), sqliteDataReader.GetString(7), sqliteDataReader.GetString(8), sqliteDataReader.GetString(9)));
			}
			return list;
		});
	}

	public Task SaveNoteAsync(Note note)
	{
		return WithConnection((SqliteConnection db) =>
		{
			ValidateNote(note);
			using SqliteCommand sqliteCommand = db.CreateCommand();
			sqliteCommand.CommandText = "INSERT INTO notes(id,title,content,pinned,favorite,updated,kind,status,priority,tags) VALUES($id,$title,$content,$pin,$fav,$updated,$kind,$status,$priority,$tags) ON CONFLICT(id) DO UPDATE SET title=excluded.title,content=excluded.content,pinned=excluded.pinned,favorite=excluded.favorite,updated=excluded.updated,kind=excluded.kind,status=excluded.status,priority=excluded.priority,tags=excluded.tags";
			sqliteCommand.Parameters.AddWithValue("$id", note.Id);
			sqliteCommand.Parameters.AddWithValue("$title", note.Title);
			sqliteCommand.Parameters.AddWithValue("$content", note.Content);
			sqliteCommand.Parameters.AddWithValue("$pin", note.Pinned);
			sqliteCommand.Parameters.AddWithValue("$fav", note.Favorite);
			sqliteCommand.Parameters.AddWithValue("$updated", note.UpdatedAt.ToString("O"));
			sqliteCommand.Parameters.AddWithValue("$kind", note.Kind);
			sqliteCommand.Parameters.AddWithValue("$status", note.Status);
			sqliteCommand.Parameters.AddWithValue("$priority", note.Priority);
			sqliteCommand.Parameters.AddWithValue("$tags", note.Tags);
			return sqliteCommand.ExecuteNonQuery();
		});
	}

	public Task SaveNewNotesAsync(IReadOnlyList<Note> notes)
	{
		ArgumentNullException.ThrowIfNull(notes);
		var snapshot = notes.ToArray();
		if (snapshot.Length is < 1 or > 500) throw new ArgumentException("Допустимо 1–500 записей.", nameof(notes));
		foreach (var note in snapshot) ValidateNote(note);
		return WithConnection(db =>
		{
			using var transaction = db.BeginTransaction();
			using var command = db.CreateCommand();
			command.Transaction = transaction;
			command.CommandText = "INSERT INTO notes(id,title,content,pinned,favorite,updated,kind,status,priority,tags) VALUES($id,$title,$content,$pin,$fav,$updated,$kind,$status,$priority,$tags)";
			foreach (var note in snapshot)
			{
				command.Parameters.Clear();
				command.Parameters.AddWithValue("$id", note.Id);
				command.Parameters.AddWithValue("$title", note.Title);
				command.Parameters.AddWithValue("$content", note.Content);
				command.Parameters.AddWithValue("$pin", note.Pinned);
				command.Parameters.AddWithValue("$fav", note.Favorite);
				command.Parameters.AddWithValue("$updated", note.UpdatedAt.ToString("O", CultureInfo.InvariantCulture));
				command.Parameters.AddWithValue("$kind", note.Kind);
				command.Parameters.AddWithValue("$status", note.Status);
				command.Parameters.AddWithValue("$priority", note.Priority);
				command.Parameters.AddWithValue("$tags", note.Tags);
				command.ExecuteNonQuery();
			}
			transaction.Commit();
			return snapshot.Length;
		});
	}

	public Task DeleteNoteAsync(string id)
	{
		return WithConnection((SqliteConnection db) =>
		{
			using SqliteCommand sqliteCommand = db.CreateCommand();
			sqliteCommand.CommandText = "DELETE FROM notes WHERE id=$id";
			sqliteCommand.Parameters.AddWithValue("$id", id);
			return sqliteCommand.ExecuteNonQuery();
		});
	}

	public Task BackupAsync(string target)
	{
		return WithConnection((SqliteConnection db) =>
		{
			if (Path.GetFullPath(target).Equals(Path.GetFullPath(path), StringComparison.OrdinalIgnoreCase))
			{
				throw new ArgumentException("Выберите другой файл.");
			}
			using SqliteConnection sqliteConnection = new SqliteConnection(new SqliteConnectionStringBuilder
			{
				DataSource = target,
				Pooling = false
			}.ToString());
			sqliteConnection.Open();
			db.BackupDatabase(sqliteConnection);
			return true;
		});
	}

	public async Task RestoreAsync(string source) => _ = await ImportBackupAsync(source);

	public Task<int> ImportBackupAsync(string source) => ImportBackupAsync(source, null);

	public Task<int> ImportBackupAsync(string source, Func<Note, Note>? transformNote)
	{
		return WithConnection((SqliteConnection db) =>
		{
			if (Path.GetFullPath(source).Equals(Path.GetFullPath(path), StringComparison.OrdinalIgnoreCase) || new FileInfo(source).Length > 256000000)
			{
				throw new ArgumentException("Выберите отдельную резервную копию размером до 256 МБ.");
			}
			var notes = new List<Note>();
			var settings = new List<(string Key, string Value)>();
			using (SqliteConnection backup = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = source, Mode = SqliteOpenMode.ReadOnly, Pooling = false }.ToString()))
			{
				backup.Open();
				// Hold one read snapshot across validation, notes and settings.
				using SqliteTransaction snapshot = backup.BeginTransaction(deferred: true);
				using SqliteCommand check = backup.CreateCommand();
				check.Transaction = snapshot;
				check.CommandText = "PRAGMA integrity_check";
				if (check.ExecuteScalar() as string != "ok") throw new InvalidOperationException("Резервная копия повреждена.");
				check.CommandText = "SELECT MAX(version) FROM schema_version";
				int backupVersion = Convert.ToInt32(check.ExecuteScalar(), CultureInfo.InvariantCulture);
				if (backupVersion is < 1 or > 2) throw new InvalidOperationException("Неподдерживаемая версия резервной копии.");
				check.CommandText = backupVersion >= 2
					? "SELECT id,title,content,pinned,favorite,updated,kind,status,priority,tags FROM notes ORDER BY updated"
					: "SELECT id,title,content,pinned,favorite,updated,'Note','Open','Normal','' FROM notes ORDER BY updated";
				using (SqliteDataReader reader = check.ExecuteReader())
				{
					while (reader.Read())
					{
						if (notes.Count >= 50000) throw new InvalidOperationException("В копии слишком много локальных записей.");
						var id = reader.GetString(0); var title = reader.GetString(1); var content = reader.GetString(2);
						var note = new Note(id, title, content, reader.GetBoolean(3), reader.GetBoolean(4), DateTimeOffset.Parse(reader.GetString(5), CultureInfo.InvariantCulture), reader.GetString(6), reader.GetString(7), reader.GetString(8), reader.GetString(9));
						if (transformNote is not null) note = transformNote(note);
						try { ValidateNote(note); }
						catch (ArgumentException ex) { throw new InvalidOperationException("В резервной копии найдена недопустимая локальная запись.", ex); }
						notes.Add(note);
					}
				}
				check.CommandText = "SELECT key,value FROM settings";
				using (SqliteDataReader reader = check.ExecuteReader()) while (reader.Read()) settings.Add((reader.GetString(0), reader.GetString(1)));
			}
			using SqliteTransaction transaction = db.BeginTransaction();
			using SqliteCommand insertNote = db.CreateCommand();
			insertNote.Transaction = transaction;
			insertNote.CommandText = "INSERT OR IGNORE INTO notes(id,title,content,pinned,favorite,updated,kind,status,priority,tags) VALUES($id,$title,$content,$pin,$fav,$updated,$kind,$status,$priority,$tags)";
			var idParameter = insertNote.Parameters.Add("$id", SqliteType.Text); var titleParameter = insertNote.Parameters.Add("$title", SqliteType.Text); var contentParameter = insertNote.Parameters.Add("$content", SqliteType.Text); var pinParameter = insertNote.Parameters.Add("$pin", SqliteType.Integer); var favoriteParameter = insertNote.Parameters.Add("$fav", SqliteType.Integer); var updatedParameter = insertNote.Parameters.Add("$updated", SqliteType.Text); var kindParameter = insertNote.Parameters.Add("$kind", SqliteType.Text); var statusParameter = insertNote.Parameters.Add("$status", SqliteType.Text); var priorityParameter = insertNote.Parameters.Add("$priority", SqliteType.Text); var tagsParameter = insertNote.Parameters.Add("$tags", SqliteType.Text);
			var imported = 0;
			foreach (Note note in notes)
			{
				idParameter.Value = note.Id; titleParameter.Value = note.Title; contentParameter.Value = note.Content; pinParameter.Value = note.Pinned; favoriteParameter.Value = note.Favorite; updatedParameter.Value = note.UpdatedAt.ToString("O", CultureInfo.InvariantCulture); kindParameter.Value = note.Kind; statusParameter.Value = note.Status; priorityParameter.Value = note.Priority; tagsParameter.Value = note.Tags;
				imported += insertNote.ExecuteNonQuery();
			}
			using SqliteCommand insertSetting = db.CreateCommand();
			insertSetting.Transaction = transaction;
			insertSetting.CommandText = "INSERT OR IGNORE INTO settings(key,value) VALUES($key,$value)";
			var keyParameter = insertSetting.Parameters.Add("$key", SqliteType.Text); var valueParameter = insertSetting.Parameters.Add("$value", SqliteType.Text);
			foreach (var setting in settings) { keyParameter.Value = setting.Key; valueParameter.Value = setting.Value; insertSetting.ExecuteNonQuery(); }
			transaction.Commit();
			return imported;
		});
	}
}

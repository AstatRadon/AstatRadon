using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using AstatRadon.Core.Models;
using Microsoft.Data.Sqlite;

namespace AstatRadon.Infrastructure.Persistence;

public sealed class LocalStore(string path)
{
	private readonly SemaphoreSlim gate = new SemaphoreSlim(1, 1);

	private SqliteConnection Open()
	{
		Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path)) ?? throw new InvalidOperationException("Локальная база должна иметь путь к каталогу."));
		SqliteConnection sqliteConnection = new SqliteConnection(new SqliteConnectionStringBuilder
		{
			DataSource = path,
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
			sqliteCommand2.CommandText = "CREATE TABLE IF NOT EXISTS schema_version(version INTEGER PRIMARY KEY);\nCREATE TABLE IF NOT EXISTS settings(key TEXT PRIMARY KEY, value TEXT NOT NULL);\nCREATE TABLE IF NOT EXISTS notes(id TEXT PRIMARY KEY, title TEXT NOT NULL, content TEXT NOT NULL, pinned INTEGER NOT NULL DEFAULT 0, favorite INTEGER NOT NULL DEFAULT 0, updated TEXT NOT NULL);\nINSERT OR IGNORE INTO schema_version VALUES(1);";
			int result = sqliteCommand2.ExecuteNonQuery();
			sqliteCommand2.CommandText = "SELECT MAX(version) FROM schema_version";
			if (Convert.ToInt32(sqliteCommand2.ExecuteScalar()) != 1)
			{
				throw new InvalidOperationException("Версия базы данных не поддерживается. Обновите приложение.");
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

	public Task<List<Note>> SearchNotesAsync(string search = "")
	{
		return WithConnection((SqliteConnection db) =>
		{
			using SqliteCommand sqliteCommand = db.CreateCommand();
			sqliteCommand.CommandText = "SELECT id,title,content,pinned,favorite,updated FROM notes WHERE contains_text(title || ' ' || content,$search)=1 ORDER BY pinned DESC,updated DESC";
			sqliteCommand.Parameters.AddWithValue("$search", search);
			using SqliteDataReader sqliteDataReader = sqliteCommand.ExecuteReader();
			List<Note> list = new List<Note>();
			while (sqliteDataReader.Read())
			{
				list.Add(new Note(sqliteDataReader.GetString(0), sqliteDataReader.GetString(1), sqliteDataReader.GetString(2), sqliteDataReader.GetBoolean(3), sqliteDataReader.GetBoolean(4), DateTimeOffset.Parse(sqliteDataReader.GetString(5), CultureInfo.InvariantCulture)));
			}
			return list;
		});
	}

	public Task SaveNoteAsync(Note note)
	{
		return WithConnection((SqliteConnection db) =>
		{
			if (note.Title.Length > 200 || note.Content.Length > 2000000)
			{
				throw new ArgumentException("Заметка превышает допустимый размер.");
			}
			using SqliteCommand sqliteCommand = db.CreateCommand();
			sqliteCommand.CommandText = "INSERT INTO notes VALUES($id,$title,$content,$pin,$fav,$updated) ON CONFLICT(id) DO UPDATE SET title=excluded.title,content=excluded.content,pinned=excluded.pinned,favorite=excluded.favorite,updated=excluded.updated";
			sqliteCommand.Parameters.AddWithValue("$id", note.Id);
			sqliteCommand.Parameters.AddWithValue("$title", note.Title);
			sqliteCommand.Parameters.AddWithValue("$content", note.Content);
			sqliteCommand.Parameters.AddWithValue("$pin", note.Pinned);
			sqliteCommand.Parameters.AddWithValue("$fav", note.Favorite);
			sqliteCommand.Parameters.AddWithValue("$updated", note.UpdatedAt.ToString("O"));
			return sqliteCommand.ExecuteNonQuery();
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

	public Task RestoreAsync(string source)
	{
		return WithConnection((SqliteConnection db) =>
		{
			if (Path.GetFullPath(source).Equals(Path.GetFullPath(path), StringComparison.OrdinalIgnoreCase) || new FileInfo(source).Length > 256000000)
			{
				throw new ArgumentException("Выберите резервную копию размером до 256 МБ.");
			}
			using (SqliteConnection sqliteConnection = new SqliteConnection(new SqliteConnectionStringBuilder
			{
				DataSource = source,
				Mode = SqliteOpenMode.ReadOnly,
				Pooling = false
			}.ToString()))
			{
				sqliteConnection.Open();
				using SqliteCommand sqliteCommand = sqliteConnection.CreateCommand();
				sqliteCommand.CommandText = "PRAGMA integrity_check";
				if (sqliteCommand.ExecuteScalar() as string != "ok")
				{
					throw new InvalidOperationException("Резервная копия повреждена.");
				}
				sqliteCommand.CommandText = "SELECT MAX(version) FROM schema_version";
				if (Convert.ToInt32(sqliteCommand.ExecuteScalar()) != 1)
				{
					throw new InvalidOperationException("Неподдерживаемая версия резервной копии.");
				}
				sqliteCommand.CommandText = "SELECT COUNT(*) FROM notes WHERE length(content)>2000000 OR length(title)>200";
				if (Convert.ToInt64(sqliteCommand.ExecuteScalar()) != 0L)
				{
					throw new InvalidOperationException("В резервной копии превышены лимиты заметок.");
				}
			}
			using (SqliteConnection sqliteConnection2 = new SqliteConnection(new SqliteConnectionStringBuilder
			{
				DataSource = path + ".before-restore-" + DateTime.UtcNow.ToString("yyyyMMddHHmmssfff") + ".db",
				Pooling = false
			}.ToString()))
			{
				sqliteConnection2.Open();
				db.BackupDatabase(sqliteConnection2);
			}
			using (SqliteCommand sqliteCommand2 = db.CreateCommand())
			{
				sqliteCommand2.CommandText = "ATTACH DATABASE $source AS recovery";
				sqliteCommand2.Parameters.AddWithValue("$source", source);
				sqliteCommand2.ExecuteNonQuery();
			}
			using SqliteTransaction sqliteTransaction = db.BeginTransaction();
			using SqliteCommand sqliteCommand3 = db.CreateCommand();
			sqliteCommand3.Transaction = sqliteTransaction;
			sqliteCommand3.CommandText = "DELETE FROM notes; DELETE FROM settings; INSERT INTO notes SELECT id,title,content,pinned,favorite,updated FROM recovery.notes; INSERT INTO settings SELECT key,value FROM recovery.settings;";
			int result = sqliteCommand3.ExecuteNonQuery();
			sqliteTransaction.Commit();
			return result;
		});
	}
}

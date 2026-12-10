using System;
using System.IO;
using Microsoft.Extensions.Logging;

namespace AstatRadon.Desktop.Services;

public sealed class SafeLogProvider(string path) : ILoggerProvider, IDisposable
{
	private sealed class SafeLogger(SafeLogProvider owner, string category) : ILogger
	{
		public IDisposable? BeginScope<TState>(TState state) where TState : notnull
		{
			return null;
		}

		public bool IsEnabled(LogLevel level)
		{
			return level >= LogLevel.Warning;
		}

		public void Log<TState>(LogLevel level, EventId id, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
		{
			if (!IsEnabled(level))
			{
				return;
			}
			lock (owner.gate)
			{
				try
				{
					if (File.Exists(owner.path) && new FileInfo(owner.path).Length > 1000000)
					{
						File.Move(owner.path, owner.path + ".1", overwrite: true);
					}
					// Exception messages and formatted log state can contain credentials, tokens, or user input.
					// The stack is useful for diagnosing failures and does not include those values.
					var stack = exception?.StackTrace;
					if (stack?.Length > 12000)
					{
						stack = stack[..12000] + " [truncated]";
					}
					var details = string.IsNullOrWhiteSpace(stack) ? string.Empty : Environment.NewLine + stack;
					File.AppendAllText(owner.path, $"{DateTimeOffset.UtcNow:O} {level} {category} Event={id.Id} Exception={exception?.GetType().FullName ?? "none"}{details}{Environment.NewLine}");
				}
				catch (Exception)
				{
				}
			}
		}
	}

	private readonly string path = path;

	private readonly object gate = new object();

	public ILogger CreateLogger(string categoryName)
	{
		return new SafeLogger(this, categoryName);
	}

	public void Dispose()
	{
	}
}

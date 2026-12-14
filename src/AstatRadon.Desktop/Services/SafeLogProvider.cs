using System;
using System.IO;
using AstatRadon.Core.Diagnostics;
using Microsoft.Extensions.Logging;

namespace AstatRadon.Desktop.Services;

public sealed class SafeLogProvider(string path) : ILoggerProvider, IDisposable
{
	private const int MaximumLogBytes = 1_000_000;
	private const int MaximumCategoryCharacters = 160;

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
			try
			{
				lock (owner.gate)
				{
					// Exception messages and formatted log state can contain credentials, tokens, or user input.
					// The stack is useful for diagnosing failures and does not include those values.
					var stack = exception?.StackTrace;
					if (stack?.Length > 12000)
					{
						stack = stack[..12000] + " [truncated]";
					}
					var details = string.IsNullOrWhiteSpace(stack) ? string.Empty : Environment.NewLine + stack;
					var safeCategory = category.Length <= MaximumCategoryCharacters ? category : category[..MaximumCategoryCharacters];
					BoundedDiagnosticFile.Append(owner.path,
						$"{DateTimeOffset.UtcNow:O} {level} {safeCategory} Event={id.Id} Exception={exception?.GetType().FullName ?? "none"}{details}{Environment.NewLine}",
						MaximumLogBytes);
				}
			}
			catch (Exception) { }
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

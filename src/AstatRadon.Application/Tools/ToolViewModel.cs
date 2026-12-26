using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using AstatRadon.Core.Tools;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AstatRadon.Application.Tools;

public partial class ToolViewModel : ObservableObject
{
	[ObservableProperty]
	private string input = "";

	[ObservableProperty]
	private string output = "";

	[ObservableProperty]
	private string message = "";

	[ObservableProperty]
	private ToolOperation selectedOperation = ToolEngine.Operations[0];

	[ObservableProperty]
    private ToolRunStage? runStage;

    [ObservableProperty]
    private ToolExecutionResult? structuredResult;

    public event Action<ToolOperation>? OperationCompleted;

	public void RecordExternalResult(string output)
	{
		StructuredResult = null;
        RunStage = null;
        Output = output;
		Message = "Проверка завершена. Выполнен один запрос без чтения тела ответа.";
		OperationCompleted?.Invoke(SelectedOperation);
	}

	[RelayCommand(IncludeCancelCommand = true)]
	private async Task RunAsync(CancellationToken ct)
	{
		Message = "";
        Output = "";
        StructuredResult = null;
        RunStage = null;
		if ((object)SelectedOperation == null)
		{
			Message = "Выберите операцию.";
			return;
		}
		string source = Input;
		ToolOperation selected = SelectedOperation;
		string operation = selected.Id;
		try
		{
			bool finished = false;
            var progressGate = new object();
            var progress = new Progress<ToolRunProgress>(step =>
            {
                lock (progressGate)
                {
                    if (!finished && !ct.IsCancellationRequested)
                    {
                        RunStage = step.Stage;
                        Message = step.Message;
                    }
                }
            });
            ToolExecutionResult result;
            try { result = await ToolExecutionSession.RunAsync(operation, source, progress, ct); }
            finally { lock (progressGate) finished = true; }
            ct.ThrowIfCancellationRequested();
            StructuredResult = result;
            Output = result.Result;
            RunStage = ToolRunStage.Completed;
			Message = "Готово.";
			OperationCompleted?.Invoke(selected);
		}
		catch (OperationCanceledException)
		{
			RunStage = null;
            StructuredResult = null;
            Message = "Операция отменена.";
		}
		catch (Exception ex2) when ((ex2 is ArgumentException || ex2 is FormatException || ex2 is JsonException || ex2 is XmlException || ex2 is RegexMatchTimeoutException) ? true : false)
		{
			RunStage = null;
            StructuredResult = null;
            Message = ex2.Message;
		}
	}

	[RelayCommand]
	private void Clear()
	{
		RunCommand.Cancel();
        RunStage = null;
        StructuredResult = null;
		Input = "";
		Output = "";
		Message = "";
	}

	[RelayCommand]
	private void Swap()
	{
		string text = Output;
		string text2 = Input;
		Input = text;
		Output = text2;
	}
}

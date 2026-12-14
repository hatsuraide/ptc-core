using System;
using System.Windows;
using Ptc.Services;

namespace Ptc.Wpf;

public interface IMessageBoxManager : IService
{
	bool IsDisabled { get; set; }

	Action<string> ShowExceptionMessage { get; set; }

	Func<Window, string, string, MessageBoxResult> ShowCriticalErrorMessage { get; set; }

	Func<Window, string, string, MessageBoxResult> ShowCriticalWarningMessage { get; set; }

	Func<Window, string, string, MessageBoxButton, MessageBoxResult> ShowCriticalQuestionMessage { get; set; }

	MessageBoxResult ShowWarning(Window window, string msg, string title);

	MessageBoxResult ShowQuestion(Window window, string msg, string title, MessageBoxButton button);

	MessageBoxResult ShowError(Window window, string msg, string title);

	MessageBoxResult ShowInfo(Window window, string msg, string title);

	MessageBoxResult ShowWarning(string msg, string title);

	MessageBoxResult ShowQuestion(string msg, string title, MessageBoxButton button);

	MessageBoxResult ShowError(string msg, string title);

	MessageBoxResult ShowInfo(string msg, string title);

	int ShowQuestionWithOptions(Window window, string prompt, string title, MessageBoxImage icon, CheckBoxData[] checkBoxesData, string[] buttonsKey, string defaultButtonKey, string cancelButtonKey);

	MessageBoxResult ShowOkDialog(Window ownerWindow, string message, string caption, MessageBoxImage imageName);
}

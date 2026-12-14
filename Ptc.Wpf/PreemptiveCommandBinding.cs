using System;
using System.Windows;
using System.Windows.Input;

namespace Ptc.Wpf;

public class PreemptiveCommandBinding
{
	private readonly UIElement _element;

	private readonly bool _bindingMarksEventAsHandled;

	private readonly CommandBinding _binding;

	private readonly CanExecuteRoutedEventHandler _canExecuteWrapper;

	private readonly ExecutedRoutedEventHandler _executedWrapper;

	private static void EmptyEventHandler(object sender, EventArgs e)
	{
	}

	internal PreemptiveCommandBinding(UIElement element, ICommand command, ExecutedRoutedEventHandler previewExecuted, CanExecuteRoutedEventHandler previewCanExecute, bool bindingMarksEventAsHandled)
	{
		_element = element;
		_bindingMarksEventAsHandled = bindingMarksEventAsHandled;
		if (_bindingMarksEventAsHandled)
		{
			_binding = new CommandBinding(command, EmptyEventHandler);
			if (previewCanExecute != null)
			{
				_binding.CanExecute += previewCanExecute;
				_binding.PreviewCanExecute += previewCanExecute;
			}
			if (previewExecuted != null)
			{
				_binding.PreviewExecuted += previewExecuted;
			}
			return;
		}
		if (previewCanExecute != null)
		{
			_canExecuteWrapper = (object sender, CanExecuteRoutedEventArgs args) =>
			{
				if (args.Command == command)
				{
					previewCanExecute(sender, args);
				}
			};
		}
		if (previewExecuted == null)
		{
			return;
		}
		_executedWrapper = (object sender, ExecutedRoutedEventArgs args) =>
		{
			if (args.Command == command)
			{
				previewExecuted(sender, args);
			}
		};
	}

	public void Add()
	{
		if (_bindingMarksEventAsHandled)
		{
			_element.CommandBindings.Add(_binding);
			return;
		}
		if (_canExecuteWrapper != null)
		{
			CommandManager.AddPreviewCanExecuteHandler(_element, _canExecuteWrapper);
		}
		if (_executedWrapper != null)
		{
			CommandManager.AddPreviewExecutedHandler(_element, _executedWrapper);
		}
	}

	public void Remove()
	{
		if (_bindingMarksEventAsHandled)
		{
			_element.CommandBindings.Remove(_binding);
			return;
		}
		if (_canExecuteWrapper != null)
		{
			CommandManager.RemovePreviewCanExecuteHandler(_element, _canExecuteWrapper);
		}
		if (_executedWrapper != null)
		{
			CommandManager.RemovePreviewExecutedHandler(_element, _executedWrapper);
		}
	}
}

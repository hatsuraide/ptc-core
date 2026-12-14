using System.Windows;
using System.Windows.Input;
using Ptc.Undo;

namespace Ptc.Wpf;

public static class UndoRedoHelper
{
	public static void CanExecuteUndoCommand(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = CanUndo(sender, e);
	}

	public static void CanExecuteUndoCommandPreview(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = CanUndo(sender, e);
		e.Handled = true;
	}

	public static void HandleUndoCommand(object sender, ExecutedRoutedEventArgs e)
	{
		CommandBuffer.Undo();
		e.Handled = true;
	}

	public static void CanExecuteRedoCommand(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = CanRedo(sender, e);
	}

	public static void CanExecuteRedoCommandPreview(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = CanRedo(sender, e);
		e.Handled = true;
	}

	public static void HandleRedoCommand(object sender, ExecutedRoutedEventArgs e)
	{
		CommandBuffer.Redo();
		e.Handled = true;
	}

	private static ICanBlockUndoRedo TryFindICanBlockUndoRedoAncestorUntilAncestorIsReached(object topParent, RoutedEventArgs args)
	{
		object originalSource = args.OriginalSource;
		object obj = ((originalSource is DependencyObject) ? originalSource : null);
		if (obj == null)
		{
			return null;
		}
		return ((DependencyObject)obj).TryFindAncestorIncludingSelfUntilGivenAncestorIsReached<ICanBlockUndoRedo>((DependencyObject)((topParent is DependencyObject) ? topParent : null));
	}

	private static bool CanUndo(object sender, RoutedEventArgs e)
	{
		if (CommandBuffer.CanUndo)
		{
			ICanBlockUndoRedo canBlockUndoRedo = TryFindICanBlockUndoRedoAncestorUntilAncestorIsReached(sender, e);
			if (canBlockUndoRedo == null)
			{
				return true;
			}
			return !canBlockUndoRedo.BlockUndoRedo;
		}
		return false;
	}

	private static bool CanRedo(object sender, RoutedEventArgs e)
	{
		if (CommandBuffer.CanRedo)
		{
			ICanBlockUndoRedo canBlockUndoRedo = TryFindICanBlockUndoRedoAncestorUntilAncestorIsReached(sender, e);
			if (canBlockUndoRedo == null)
			{
				return true;
			}
			return !canBlockUndoRedo.BlockUndoRedo;
		}
		return false;
	}
}

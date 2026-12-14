using System;
using System.Windows.Input;
using Ptc.Wpf;

namespace Ptc.FunctionalitiesLimitation;

public abstract class BaseFunctionalityCommandWrapper : ICommand
{
	protected RoutedUICommand NestedCommand { get; private set; }

	protected EnumFunctionalityKey FunctionalityKey { get; private set; }

	public abstract EnumFunctionalityBehaviorKey CommandFunctionalityBehaviorKey { get; }

	public virtual event EventHandler CanExecuteChanged
	{
		add
		{
			NestedCommand.CanExecuteChanged += value;
		}
		remove
		{
			NestedCommand.CanExecuteChanged -= value;
		}
	}

	protected BaseFunctionalityCommandWrapper(RoutedUICommand nestedCommand)
	{
		NestedCommand = nestedCommand;
		if (nestedCommand is RoutedUICommandWithFunctionalityKey)
		{
			FunctionalityKey = ((RoutedUICommandWithFunctionalityKey)nestedCommand).FunctionalityKey;
		}
		else
		{
			DebugTools.FailAssertion($"{nestedCommand} Nested command is not of RoutedUICommandWithFunctionalityKey type, perhaps it wasn't changed yet.");
		}
	}

	protected BaseFunctionalityCommandWrapper(BaseFunctionalityCommandWrapper previousBaseFunctionalityCommandWrapper)
	{
		NestedCommand = previousBaseFunctionalityCommandWrapper.NestedCommand;
		FunctionalityKey = previousBaseFunctionalityCommandWrapper.FunctionalityKey;
	}

	public virtual void Execute(object parameter)
	{
		throw new NotImplementedException();
	}

	public virtual bool CanExecute(object parameter)
	{
		throw new NotImplementedException();
	}
}

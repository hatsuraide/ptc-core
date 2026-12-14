using System;
using System.Windows;
using System.Windows.Input;
using Ptc.Services;
using Ptc.Wpf;

namespace Ptc.FunctionalitiesLimitation;

public class UIFunctionalityCommandWrapper : BaseFunctionalityCommandWrapper
{
	private EnumFunctionalityBehaviorKey _commandFunctionalityBehaviorKey;

	public override EnumFunctionalityBehaviorKey CommandFunctionalityBehaviorKey => _commandFunctionalityBehaviorKey;

	public IInputElement CommandTarget { private get; set; }

	private FrameworkElement LockedUIItem { get; set; }

	public override event EventHandler CanExecuteChanged;

	public event EventHandler<EventArgs> FunctionalityBehaviorChanged = delegate
	{
	};

	public UIFunctionalityCommandWrapper(RoutedUICommand nestedCommand, FrameworkElement lockedUIItem)
		: base(nestedCommand)
	{
		if (nestedCommand is RoutedUICommandWithFunctionalityKey)
		{
			_commandFunctionalityBehaviorKey = FunctionalityServiceWrapper.Instance.GetFunctionalityBehaviorKey(FunctionalityKey);
			FunctionalityServiceWrapper.Instance.FunctionalityServiceLicenseTypeChanged += OnFunctionalityServiceWrapperPropertyChanged;
		}
		else
		{
			DebugTools.FailAssertion(nestedCommand.Name + " : " + nestedCommand.GetType().Name);
		}
		Initialize(lockedUIItem);
	}

	public UIFunctionalityCommandWrapper(UIFunctionalityCommandWrapper previousUIFunctionalityCommandWrapper, FrameworkElement lockedUIItem)
		: base(previousUIFunctionalityCommandWrapper)
	{
		_commandFunctionalityBehaviorKey = previousUIFunctionalityCommandWrapper.CommandFunctionalityBehaviorKey;
		CommandTarget = previousUIFunctionalityCommandWrapper.CommandTarget;
		FunctionalityServiceWrapper.Instance.FunctionalityServiceLicenseTypeChanged += OnFunctionalityServiceWrapperPropertyChanged;
		Initialize(lockedUIItem);
	}

	private void Initialize(FrameworkElement lockedUIItem)
	{
		LockedUIItem = lockedUIItem;
		base.CanExecuteChanged += OnBaseCanExecuteChanged;
	}

	private void OnBaseCanExecuteChanged(object sender, EventArgs eventArgs)
	{
		FrameworkElement lockedUIItem = LockedUIItem;
		if (lockedUIItem == null || lockedUIItem.IsVisible)
		{
			CanExecuteChanged?.Invoke(sender, eventArgs);
		}
	}

	public override void Execute(object parameter)
	{
		Execute(parameter, out var _);
	}

	public void Execute(object parameter, out bool executed)
	{
		executed = false;
		switch (CommandFunctionalityBehaviorKey)
		{
		case EnumFunctionalityBehaviorKey.FreemiumBehavior:
		{
			DisplayFreemiumAboutBoxCommandParameter displayFreemiumAboutBoxCommandParameter = new DisplayFreemiumAboutBoxCommandParameter(LockedUIItem, FunctionalityKey);
			FunctionalitiesLimitationCommands.DisplayFreemiumAboutBox.Execute(displayFreemiumAboutBoxCommandParameter, null);
			break;
		}
		case EnumFunctionalityBehaviorKey.FullBehavior:
		case EnumFunctionalityBehaviorKey.TrialBehavior:
			NestedCommand.Execute(parameter, CommandTarget);
			executed = true;
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	public override bool CanExecute(object parameter)
	{
		return NestedCommand.CanExecute(parameter, CommandTarget);
	}

	private void OnFunctionalityServiceWrapperPropertyChanged(object sender, EventArgs eventArgs)
	{
		UpdateFunctionalityBehaviour();
	}

	private void UpdateFunctionalityBehaviour()
	{
		EnumFunctionalityBehaviorKey commandFunctionalityBehaviorKey = CommandFunctionalityBehaviorKey;
		_commandFunctionalityBehaviorKey = FunctionalityServiceWrapper.Instance.GetFunctionalityBehaviorKey(FunctionalityKey);
		if (CommandFunctionalityBehaviorKey != commandFunctionalityBehaviorKey)
		{
			FunctionalityBehaviorChanged(this, EventArgs.Empty);
		}
	}
}

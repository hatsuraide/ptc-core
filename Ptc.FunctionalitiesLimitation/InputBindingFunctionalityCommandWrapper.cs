using System;
using System.Windows;
using System.Windows.Input;
using Ptc.Services;
using Ptc.Wpf;

namespace Ptc.FunctionalitiesLimitation;

public class InputBindingFunctionalityCommandWrapper : BaseFunctionalityCommandWrapper
{
	public override EnumFunctionalityBehaviorKey CommandFunctionalityBehaviorKey => FunctionalityServiceWrapper.Instance.GetFunctionalityBehaviorKey(FunctionalityKey);

	public InputBindingFunctionalityCommandWrapper(RoutedUICommand nestedCommand)
		: base(nestedCommand)
	{
	}

	public override void Execute(object parameter)
	{
		NestedCommand.Execute(parameter, null);
	}

	public bool CanExecute(object parameter, IInputElement commandTarget)
	{
		if (CanExecute(parameter))
		{
			return NestedCommand.CanExecute(parameter, commandTarget);
		}
		return false;
	}

	public override bool CanExecute(object parameter)
	{
		EnumFunctionalityBehaviorKey enumFunctionalityBehaviorKey = CommandFunctionalityBehaviorKey;
		if (NestedCommand is IHasFunctionalityKeyAccordingToParameter)
		{
			enumFunctionalityBehaviorKey = GetFunctionalityBehaviorAccordingParameter(parameter, NestedCommand as IHasFunctionalityKeyAccordingToParameter);
		}
		switch (enumFunctionalityBehaviorKey)
		{
		case EnumFunctionalityBehaviorKey.FreemiumBehavior:
			return false;
		case EnumFunctionalityBehaviorKey.FullBehavior:
		case EnumFunctionalityBehaviorKey.TrialBehavior:
			return true;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	public void Execute(object parameter, IInputElement commandTarget)
	{
		if (CanExecute(parameter, commandTarget))
		{
			NestedCommand.Execute(parameter, commandTarget);
		}
	}

	private static EnumFunctionalityBehaviorKey GetFunctionalityBehaviorAccordingParameter(object parameter, IHasFunctionalityKeyAccordingToParameter commandWithParameter)
	{
		EnumFunctionalityKey functionalityKeyAccordingParameter = commandWithParameter.GetFunctionalityKeyAccordingParameter(parameter, failAssertionIfNotFound: false);
		return FunctionalityServiceWrapper.Instance.GetFunctionalityBehaviorKey(functionalityKeyAccordingParameter);
	}
}

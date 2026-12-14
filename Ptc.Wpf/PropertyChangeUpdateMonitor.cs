using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Ptc.Wpf;

public class PropertyChangeUpdateMonitor : IDisposable
{
	private Dictionary<string, (object oldVal, object newVal)> _propertiesUpdated;

	private readonly INotifyPropertyChanged _objectToMonitor;

	private readonly Action<IDictionary<string, (object, object)>> _actionToPerform;

	public PropertyChangeUpdateMonitor(INotifyPropertyChanged objectToMonitor, Action<IDictionary<string, (object, object)>> actionToPerform)
	{
		_objectToMonitor = objectToMonitor;
		_objectToMonitor.PropertyChanged += OnPropertyChanged;
		_propertiesUpdated = new Dictionary<string, (object, object)>();
		_actionToPerform = actionToPerform;
	}

	private void OnPropertyChanged(object sender, PropertyChangedEventArgs args)
	{
		string propertyName = args.PropertyName;
		object obj = null;
		object item = null;
		if (args is IPropertyChangedEventArgsExtended propertyChangedEventArgsExtended)
		{
			obj = propertyChangedEventArgsExtended.OldValue;
			item = propertyChangedEventArgsExtended.NewValue;
		}
		if (!_propertiesUpdated.ContainsKey(propertyName))
		{
			_propertiesUpdated.Add(propertyName, (obj, item));
			return;
		}
		DebugTools.DevAssert(_propertiesUpdated[propertyName].newVal == null || object.Equals(_propertiesUpdated[propertyName].newVal, obj), null);
		if (_propertiesUpdated[propertyName].oldVal == null)
		{
			_propertiesUpdated[propertyName] = (obj, item);
		}
		else
		{
			_propertiesUpdated[propertyName] = (_propertiesUpdated[propertyName].oldVal, item);
		}
	}

	public void Dispose()
	{
		_objectToMonitor.PropertyChanged -= OnPropertyChanged;
		if (_propertiesUpdated != null)
		{
			_actionToPerform(_propertiesUpdated);
		}
		_propertiesUpdated = null;
	}
}

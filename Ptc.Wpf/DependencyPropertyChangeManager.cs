using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Data;

namespace Ptc.Wpf;

public static class DependencyPropertyChangeManager
{
	private class DependencyPropertyChangeNotifier : DependencyObject, IDisposable
	{
		private static readonly Type _typeOfPropertyChangeNotifier = typeof(DependencyPropertyChangeNotifier);

		private readonly DependencyObject _sourceObject;

		private readonly DependencyProperty _sourceProperty;

		public static readonly DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(object), _typeOfPropertyChangeNotifier, new PropertyMetadata((PropertyChangedCallback)HandleValueChanged));

		[CompilerGenerated]
		private DependencyPropertyChangedEventHandler m_SourcePropertyChanged;

		public event DependencyPropertyChangedEventHandler SourcePropertyChanged
		{
			[CompilerGenerated]
			add
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				DependencyPropertyChangedEventHandler val = this.m_SourcePropertyChanged;
				DependencyPropertyChangedEventHandler val2;
				do
				{
					val2 = val;
					DependencyPropertyChangedEventHandler value2 = (DependencyPropertyChangedEventHandler)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_SourcePropertyChanged, value2, val2);
				}
				while (val != val2);
			}
			[CompilerGenerated]
			remove
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				DependencyPropertyChangedEventHandler val = this.m_SourcePropertyChanged;
				DependencyPropertyChangedEventHandler val2;
				do
				{
					val2 = val;
					DependencyPropertyChangedEventHandler value2 = (DependencyPropertyChangedEventHandler)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_SourcePropertyChanged, value2, val2);
				}
				while (val != val2);
			}
		}

		public DependencyPropertyChangeNotifier(DependencyProperty property, DependencyObject sourceObject)
		{
			if (property == null || sourceObject == null)
			{
				throw new ArgumentNullException((property == null) ? "property" : "sourceObject");
			}
			_sourceProperty = property;
			_sourceObject = sourceObject;
			BindingOperations.SetBinding((DependencyObject)(object)this, ValueProperty, new Binding
			{
				Path = new PropertyPath(property),
				Mode = BindingMode.OneWay,
				Source = sourceObject
			});
		}

		private static void HandleValueChanged(DependencyObject dObj, DependencyPropertyChangedEventArgs eArgs)
		{
			DependencyPropertyChangeNotifier dependencyPropertyChangeNotifier = dObj as DependencyPropertyChangeNotifier;
			if (DebugTools.AssertNotNull(dependencyPropertyChangeNotifier, null).Passed)
			{
				dependencyPropertyChangeNotifier.FireSourcePropertyChanged(eArgs.OldValue, eArgs.NewValue);
			}
		}

		public bool HasSourcePropertyChangedHandlers()
		{
			return this.m_SourcePropertyChanged != null;
		}

		private void FireSourcePropertyChanged(object oldValue, object newValue)
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			if (this.m_SourcePropertyChanged != null)
			{
				this.m_SourcePropertyChanged.Invoke((object)_sourceObject, new DependencyPropertyChangedEventArgs(_sourceProperty, oldValue, newValue));
			}
		}

		public void Dispose()
		{
			this.m_SourcePropertyChanged = null;
			BindingOperations.ClearBinding((DependencyObject)(object)this, ValueProperty);
		}

		static DependencyPropertyChangeNotifier()
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Expected Obj, but got Unknown
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Expected Obj, but got Unknown
		}
	}

	private static readonly Type _typeOfPropertyChangeManager = typeof(DependencyPropertyChangeManager);

	private static readonly DependencyPropertyKey _propertyChangeNotifiersKey = DependencyProperty.RegisterAttachedReadOnly("PropertyChangeNotifiers", typeof(IDictionary<DependencyProperty, DependencyPropertyChangeNotifier>), _typeOfPropertyChangeManager, new PropertyMetadata((PropertyChangedCallback)null));

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	private static IDictionary<DependencyProperty, DependencyPropertyChangeNotifier> GetPropertyChangeNotifiers(DependencyObject dObj, bool create)
	{
		if (DebugTools.AssertNotNull(dObj, null).Failed)
		{
			return null;
		}
		IDictionary<DependencyProperty, DependencyPropertyChangeNotifier> dictionary = dObj.GetValue(_propertyChangeNotifiersKey.DependencyProperty) as IDictionary<DependencyProperty, DependencyPropertyChangeNotifier>;
		if ((dictionary == null) & create)
		{
			dictionary = new Dictionary<DependencyProperty, DependencyPropertyChangeNotifier>();
			dObj.SetValue(_propertyChangeNotifiersKey, (object)dictionary);
		}
		return dictionary;
	}

	private static void ClearPropertyChangeNotifiers(DependencyObject dObj)
	{
		if (DebugTools.AssertNotNull(dObj, null).Passed)
		{
			dObj.ClearValue(_propertyChangeNotifiersKey);
		}
	}

	public static void AddPropertyChangedHandler(DependencyProperty property, DependencyObject obj, DependencyPropertyChangedEventHandler handler)
	{
		if (!DebugTools.AssertNotNull(obj, null).Failed && !DebugTools.AssertNotNull(property, null).Failed)
		{
			IDictionary<DependencyProperty, DependencyPropertyChangeNotifier> propertyChangeNotifiers = GetPropertyChangeNotifiers(obj, create: true);
			if (!propertyChangeNotifiers.TryGetValue(property, out var value))
			{
				value = (propertyChangeNotifiers[property] = new DependencyPropertyChangeNotifier(property, obj));
			}
			value.SourcePropertyChanged += handler;
		}
	}

	public static void RemovePropertyChangedHandler(DependencyProperty property, DependencyObject obj, DependencyPropertyChangedEventHandler handler)
	{
		if (DebugTools.AssertNotNull(obj, null).Failed || DebugTools.AssertNotNull(property, null).Failed)
		{
			return;
		}
		IDictionary<DependencyProperty, DependencyPropertyChangeNotifier> propertyChangeNotifiers = GetPropertyChangeNotifiers(obj, create: false);
		if (propertyChangeNotifiers == null || !propertyChangeNotifiers.TryGetValue(property, out var value))
		{
			return;
		}
		value.SourcePropertyChanged -= handler;
		if (!value.HasSourcePropertyChangedHandlers())
		{
			value.Dispose();
			propertyChangeNotifiers.Remove(property);
			if (propertyChangeNotifiers.IsNullOrEmpty())
			{
				ClearPropertyChangeNotifiers(obj);
			}
		}
	}

	static DependencyPropertyChangeManager()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
	}
}

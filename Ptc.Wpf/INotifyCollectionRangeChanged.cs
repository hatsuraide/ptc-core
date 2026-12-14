using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;

namespace Ptc.Wpf;

public interface INotifyCollectionRangeChanged : IEnumerable, INotifyCollectionChanged
{
	event NotifyCollectionChangedEventHandler RangeChanging;

	event NotifyCollectionChangedEventHandler RangeChanged;

	int Count();

	bool IsEmpty();
}
public interface INotifyCollectionRangeChanged<out T> : IEnumerable<T>, IEnumerable, INotifyCollectionRangeChanged, INotifyCollectionChanged
{
}

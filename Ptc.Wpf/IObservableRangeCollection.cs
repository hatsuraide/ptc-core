using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;

namespace Ptc.Wpf;

public interface IObservableRangeCollection<T> : ICollection<T>, IEnumerable<T>, IEnumerable, INotifyCollectionRangeChanged<T>, INotifyCollectionRangeChanged, INotifyCollectionChanged
{
	void AddRange(IEnumerable<T> itemsToAdd);

	int RemoveRange(IEnumerable<T> itemsToRemove);
}

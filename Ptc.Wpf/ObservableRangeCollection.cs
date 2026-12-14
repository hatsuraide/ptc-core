using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;

namespace Ptc.Wpf;

public class ObservableRangeCollection<T> : ObservableCollection<T>, IObservableRangeCollection<T>, ICollection<T>, IEnumerable<T>, IEnumerable, INotifyCollectionRangeChanged<T>, INotifyCollectionRangeChanged, INotifyCollectionChanged
{
	private class RangeChangeLock : IDisposable
	{
		private readonly bool _oldAllowed;

		private readonly ObservableRangeCollection<T> _collecton;

		public RangeChangeLock(ObservableRangeCollection<T> collection)
		{
			_collecton = collection;
			_oldAllowed = collection._fireRangeChangesAllowed;
			_collecton._fireRangeChangesAllowed = false;
		}

		public void Dispose()
		{
			_collecton._fireRangeChangesAllowed = _oldAllowed;
		}
	}

	private bool _fireRangeChangesAllowed = true;

	public event NotifyCollectionChangedEventHandler RangeChanging;

	public event NotifyCollectionChangedEventHandler RangeChanged;

	public ObservableRangeCollection()
	{
	}

	public ObservableRangeCollection(IEnumerable<T> collection)
		: base(collection)
	{
	}

	private void FireRangeChanged(NotifyCollectionChangedEventArgs args)
	{
		if (_fireRangeChangesAllowed)
		{
			OnRangeChanged(args);
		}
	}

	protected virtual void OnRangeChanged(NotifyCollectionChangedEventArgs args)
	{
		if (RangeChanged != null)
		{
			RangeChanged(this, args);
		}
	}

	private void FireRangeChanging(NotifyCollectionChangedEventArgs args)
	{
		if (_fireRangeChangesAllowed)
		{
			OnRangeChanging(args);
		}
	}

	protected virtual void OnRangeChanging(NotifyCollectionChangedEventArgs args)
	{
		if (RangeChanging != null)
		{
			RangeChanging(this, args);
		}
	}

	int INotifyCollectionRangeChanged.Count()
	{
		return Count;
	}

	public bool IsEmpty()
	{
		return Count == 0;
	}

	public void AddRange(IEnumerable<T> itemsToAdd)
	{
		if (!DebugTools.AssertNotNull(itemsToAdd, null).Failed)
		{
			List<T> list = itemsToAdd.ToList();
			int count = Count;
			if (list.Count > 0)
			{
				FireRangeChanging(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, list, count));
			}
			using (new RangeChangeLock(this))
			{
				list.Each(Add);
			}
			if (list.Count > 0)
			{
				FireRangeChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, list, count));
			}
		}
	}

	public int RemoveRange(IEnumerable<T> itemsToRemove)
	{
		if (DebugTools.AssertNotNull(itemsToRemove, null).Failed)
		{
			return 0;
		}
		if (!itemsToRemove.Any())
		{
			return 0;
		}
		List<T> remainingItems = Items.ToList();
		itemsToRemove.Each((T item) =>
		{
			remainingItems.Remove(item);
		});
		int num = Count - remainingItems.Count;
		if (num != 0)
		{
			List<T> list = new List<T>();
			int num2 = 0;
			int num3 = 0;
			for (; num2 < Items.Count; num2++)
			{
				if (num3 > remainingItems.Count)
				{
					break;
				}
				if (num3 < remainingItems.Count && object.Equals(Items[num2], remainingItems[num3]))
				{
					num3++;
				}
				else
				{
					list.Add(Items[num2]);
				}
			}
			List<T> list2 = new List<T>();
			int num4 = 0;
			int num5 = 0;
			for (; num4 <= Items.Count; num4++)
			{
				if (num5 > list.Count)
				{
					break;
				}
				if (num5 < list.Count && object.Equals(Items[num4], list[num5]))
				{
					list2.Add(Items[num4]);
					num5++;
				}
				else
				{
					if (list2.Count <= 0)
					{
						continue;
					}
					num4 -= list2.Count;
					FireRangeChanging(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, list2, num4));
					using (new RangeChangeLock(this))
					{
						for (int num6 = list2.Count; num6 > 0; num6--)
						{
							RemoveAt(num4);
						}
					}
					FireRangeChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, list2, num4));
					list2 = new List<T>();
				}
			}
			DebugTools.DevAssert(Count == remainingItems.Count, null);
		}
		return num;
	}

	protected override void InsertItem(int index, T item)
	{
		FireRangeChanging(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, item, index));
		base.InsertItem(index, item);
	}

	protected override void MoveItem(int oldIndex, int newIndex)
	{
		FireRangeChanging(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Move, base[oldIndex], oldIndex, newIndex));
		base.MoveItem(oldIndex, newIndex);
	}

	protected override void RemoveItem(int index)
	{
		FireRangeChanging(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, base[index], index));
		base.RemoveItem(index);
	}

	protected override void SetItem(int index, T item)
	{
		FireRangeChanging(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Replace, item, base[index], index));
		base.SetItem(index, item);
	}

	protected override void ClearItems()
	{
		List<T> list = Items.ToList();
		if (list.Count > 0)
		{
			FireRangeChanging(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, list, 0));
		}
		using (new RangeChangeLock(this))
		{
			base.ClearItems();
		}
		if (list.Count > 0)
		{
			FireRangeChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, list, 0));
		}
	}

	protected override void OnCollectionChanged(NotifyCollectionChangedEventArgs args)
	{
		base.OnCollectionChanged(args);
		FireRangeChanged(args);
	}
}

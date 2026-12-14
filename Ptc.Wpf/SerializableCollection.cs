using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Ptc.Wpf;

[Serializable]
public abstract class SerializableCollection<T> : ObservableRangeCollection<T>, ISerializable where T : class
{
	protected SerializableCollection()
	{
	}

	protected SerializableCollection(IEnumerable<T> items)
		: base(items)
	{
	}

	public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		int count = Count;
		info.AddValue("count", count);
		for (int i = 0; i < Count; i++)
		{
			info.AddValue(i.ToString(), base[i]);
		}
	}

	protected SerializableCollection(SerializationInfo info, StreamingContext context)
	{
		int num = (int)info.GetValue("count", typeof(int));
		for (int i = 0; i < num; i++)
		{
			Add(info.GetValue(i.ToString(), info.GetType()) as T);
		}
	}
}

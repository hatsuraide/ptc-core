using System;
using System.Collections.Generic;

namespace Ptc.Wpf;

public class WeakMultiCastDelegate<TDelegate> where TDelegate : class
{
	private readonly List<WeakDelegate> _weakDelegates = new List<WeakDelegate>();

	static WeakMultiCastDelegate()
	{
		if (!typeof(TDelegate).IsSubclassOf(typeof(Delegate)))
		{
			throw new InvalidOperationException("TDelegate must be a delegate type.");
		}
	}

	public void Combine(TDelegate tDelegate)
	{
		if (tDelegate != null)
		{
			Delegate[] invocationList = (tDelegate as Delegate).GetInvocationList();
			foreach (Delegate realDelegate in invocationList)
			{
				_weakDelegates.Add(new WeakDelegate(realDelegate));
			}
		}
	}

	public void Remove(TDelegate tDelegate)
	{
		if (tDelegate == null)
		{
			return;
		}
		Delegate[] invocationList = (tDelegate as Delegate).GetInvocationList();
		foreach (Delegate obj in invocationList)
		{
			Delegate thisDelegate = obj;
			WeakDelegate weakDelegate = _weakDelegates.Find((WeakDelegate item) => item?.Equal(thisDelegate) ?? false);
			if (weakDelegate != null)
			{
				_weakDelegates.Remove(weakDelegate);
			}
		}
	}

	public void Invoke(object[] arguments)
	{
		List<WeakDelegate> list = new List<WeakDelegate>();
		foreach (WeakDelegate weakDelegate in _weakDelegates)
		{
			if (weakDelegate != null)
			{
				if (weakDelegate.IsWeakReferenceAlive)
				{
					weakDelegate.Invoke(arguments);
				}
				else
				{
					list.Add(weakDelegate);
				}
			}
		}
		foreach (WeakDelegate item in list)
		{
			_weakDelegates.Remove(item);
		}
	}
}

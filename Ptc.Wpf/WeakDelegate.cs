using System;
using System.Reflection;

namespace Ptc.Wpf;

public class WeakDelegate
{
	private readonly WeakReference _weakReference;

	private readonly MethodInfo _method;

	public bool IsWeakReferenceAlive
	{
		get
		{
			if (_weakReference != null)
			{
				return _weakReference.Target != null;
			}
			return true;
		}
	}

	public WeakDelegate(Delegate realDelegate)
	{
		if ((object)realDelegate == null || realDelegate.Method == null)
		{
			throw new ArgumentNullException("realDelegate");
		}
		_weakReference = ((realDelegate.Target == null) ? null : new WeakReference(realDelegate.Target));
		_method = realDelegate.Method;
	}

	public void Invoke(object[] arguments)
	{
		if (_weakReference == null)
		{
			_method.Invoke(null, arguments);
			return;
		}
		object target = _weakReference.Target;
		if (target != null)
		{
			_method.Invoke(target, arguments);
		}
	}

	public bool Equal(Delegate realDelegate)
	{
		if ((object)realDelegate == null)
		{
			return false;
		}
		if (_weakReference != null)
		{
			if (_weakReference.Target == realDelegate.Target)
			{
				return _method == realDelegate.Method;
			}
			return false;
		}
		if (realDelegate.Target == null)
		{
			return _method == realDelegate.Method;
		}
		return false;
	}
}

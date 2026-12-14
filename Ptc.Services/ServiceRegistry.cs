using System;
using System.ComponentModel.Design;

namespace Ptc.Services;

public class ServiceRegistry : ServiceContainer, IServiceRegistry, IServiceContainer, IServiceProvider
{
	public void AddService<T>(IService service, bool shouldConnect = true) where T : IService
	{
		if (shouldConnect && DebugTools.DevAssert(!service.IsConnected, null).Passed)
		{
			service.IsConnected = true;
		}
		AddService(typeof(T), service);
	}

	public void RemoveService<T>(bool shouldDisconnect = true) where T : class, IService
	{
		T service = GetService<T>();
		RemoveService(typeof(T));
		if (((service != null) & shouldDisconnect) && DebugTools.DevAssert(service.IsConnected, null).Passed)
		{
			service.IsConnected = false;
		}
	}

	public T GetService<T>() where T : IService
	{
		return (T)GetService(typeof(T));
	}
}

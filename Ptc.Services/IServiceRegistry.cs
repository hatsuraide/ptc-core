using System;
using System.ComponentModel.Design;

namespace Ptc.Services;

public interface IServiceRegistry : IServiceContainer, IServiceProvider
{
	void AddService<T>(IService service, bool shouldConnect = true) where T : IService;

	void RemoveService<T>(bool shouldDisconnect = true) where T : class, IService;

	T GetService<T>() where T : IService;
}

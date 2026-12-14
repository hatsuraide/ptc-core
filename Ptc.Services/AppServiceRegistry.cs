namespace Ptc.Services;

public static class AppServiceRegistry
{
	private static readonly ServiceRegistry _serviceProvider = new ServiceRegistry();

	public static void AddService<T>(IService service, bool shouldConnect = true) where T : class, IService
	{
		_serviceProvider.AddService<T>(service, shouldConnect);
	}

	public static void RemoveService<T>(bool shouldDisconnect = true) where T : class, IService
	{
		_serviceProvider.RemoveService<T>(shouldDisconnect);
	}

	public static T GetService<T>() where T : class, IService
	{
		return _serviceProvider.GetService<T>();
	}
}

using System;
using System.Collections.Generic;
using System.Linq;

namespace MacAndroidFileTransfer.Services;

public static class ServiceManager
{
    private static List<Service> _services = new();

    public static T GetService<T>() where T : Service
    {
        var service = _services.FirstOrDefault(x => x.GetType() == typeof(T));
        if (service == null)
        {
            service = Activator.CreateInstance<T>();
            _services.Add(service);
        }
        return service as T;
    }
}
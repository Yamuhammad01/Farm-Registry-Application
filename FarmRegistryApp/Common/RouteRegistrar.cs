using System.Reflection;

namespace FarmRegistryApp.Common;

public static class RouteRegistrar
{
   
    public static void RegisterRoutes(this Shell shell) 
    {
        var assembly = shell.GetType().Assembly;
        var types = assembly.GetTypes().Where(t=> string.Equals(t.Namespace, shell.GetType().Namespace, StringComparison.OrdinalIgnoreCase)
                && t!= shell.GetType()).ToArray();

        foreach (var type in types) 
            Routing.RegisterRoute(type.Name, type);
    }

    public static void RegisterRoutesAll(Assembly assembly)
    {
        var pageTypes = assembly.GetTypes()
            .Where(t => typeof(Page).IsAssignableFrom(t) && !t.IsAbstract);

        foreach (var pageType in pageTypes)
        {
            // Use the class name as the route name (you can customize this)
            var routeName = pageType.Name;
            Routing.RegisterRoute(routeName, pageType);
        }
    }
}
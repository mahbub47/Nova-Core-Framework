using NovaCoreFramework.Controller.Attributes;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace NovaCoreFramework.Controller
{
    internal class ControllerDiscovery
    {
        public static List<ControllerActionDescriptor> Discover(Assembly assembly)
        {
            var descriptors = new List<ControllerActionDescriptor>();

            var controllerTypes = assembly.GetTypes().Where(IsController).ToList();

            Console.WriteLine($"Found {controllerTypes.Count} controller('s)");

            foreach( var controllerType in controllerTypes )
            {
                string baseRoute = GetBaseRoute(controllerType);

                Console.WriteLine($" Controller: {controllerType.Name} -> {baseRoute}");

                var actions = GetActionMethods(controllerType);

                foreach( var action in actions )
                {
                    var httpAttr = action.GetCustomAttribute<HttpMethodAttribute>()!;

                    string fullRoute = BuildFullRoute(baseRoute, httpAttr.Template);

                    var descriptor = new ControllerActionDescriptor
                    {
                        ControllerType = controllerType,
                        ActionMethod = action,
                        RoutePattern = fullRoute,
                        HttpMethod = httpAttr.Method
                    };

                    descriptors.Add( descriptor );

                    Console.WriteLine($"    {httpAttr.Method,-8}" + $" {fullRoute}");
                }
            }

            return descriptors;
        }

        private static bool IsController(Type type)
        {
            return
                type.GetCustomAttribute<ApiControllerAttribute>() != null &&
                typeof(ControllerBase).IsAssignableFrom(type) &&
                !type.IsAbstract;
        }

        private static string GetBaseRoute(Type type)
        {
            var routeAttrr = type.GetCustomAttribute<RouteAttribute>();

            if (routeAttrr == null)
                return "";

            string template = routeAttrr.Template;

            string controllerName = type.Name.Replace("Controller", "", StringComparison.OrdinalIgnoreCase).ToLower();

            return template.Replace("[controller]", controllerName, StringComparison.OrdinalIgnoreCase);
        }

        private static List<MethodInfo> GetActionMethods(Type type)
        {
            return type.GetMethods(BindingFlags.Public | BindingFlags.Instance)
                .Where(m => m.GetCustomAttribute<HttpMethodAttribute>() != null)
                .ToList();
        }

        private static string BuildFullRoute(string baseRoute, string? template)
        {
            if (string.IsNullOrEmpty(template))
                return $"/{baseRoute}";

            return $"/{baseRoute}/{template}";
        }
    }
}

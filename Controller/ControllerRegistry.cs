using NovaCoreFramework.Routing;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace NovaCoreFramework.Controller
{
    public class ControllerRegistry
    {
        private readonly Router _router;
        private readonly List<ControllerActionDescriptor> _descriptors = new();

        public ControllerRegistry(Router router)
        {
            _router = router;
        }

        public void RegisterControllers(Assembly assemby)
        {
            _descriptors.AddRange(ControllerDiscovery.Discover(assemby));

            foreach(var descriptor in _descriptors)
            {
                var desc = descriptor;

                _router.Register(desc.HttpMethod, desc.RoutePattern, (ctx) => ActionInvoker.Invoke(desc, ctx));
            }

            Console.WriteLine($"Registered {_descriptors.Count} Routes");
        }
    }
}

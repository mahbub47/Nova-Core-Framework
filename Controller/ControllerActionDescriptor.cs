using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace NovaCoreFramework.Controller
{
    public class ControllerActionDescriptor
    {
        public Type ControllerType { get; set; } = null!;
        public MethodInfo ActionMethod { get; set; } = null!;
        public string RoutePattern { get; set; } = "";
        public string HttpMethod { get; set; } = "";

        public string DisplayName =>
            $"{ControllerType.Name}" + $".{ActionMethod.Name}" + $" [{HttpMethod} {RoutePattern}]";
    }
}

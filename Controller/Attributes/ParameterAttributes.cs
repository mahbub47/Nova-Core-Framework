using System;
using System.Collections.Generic;
using System.Text;

namespace NovaCoreFramework.Controller.Attributes
{
    [AttributeUsage(AttributeTargets.Parameter)]
    public class FromBodyAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.Parameter)]
    public class FromRouteAttribute : Attribute { public string? Name { get; set; } }

    [AttributeUsage(AttributeTargets.Parameter)]
    public class FromQueryAttribute : Attribute { public string? Name { get; set; } }

    [AttributeUsage(AttributeTargets.Parameter)]
    public class FromHeaderAttribute : Attribute { public string? Name { get; set; } }

    [AttributeUsage(AttributeTargets.Parameter)]
    public class FromServiceAttribute : Attribute { }
}

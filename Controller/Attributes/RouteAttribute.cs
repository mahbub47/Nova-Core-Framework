using System;
using System.Collections.Generic;
using System.Text;

namespace NovaCoreFramework.Controller.Attributes
{
    [AttributeUsage(
        AttributeTargets.Method |
        AttributeTargets.Class
        )]
    public class RouteAttribute : Attribute
    {
        public string Template { get; }

        public RouteAttribute(string template)
        {
            Template = template;
        }
    }
}

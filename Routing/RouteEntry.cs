using NovaCoreFramework.Core;
using Service.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace NovaCoreFramework.Routing
{
    public class RouteEntry
    {
        public string Method { get; } = "";
        public string Pattern { get; } = "";
        public Func<HTTPContext, IResult> Handler { get; }

        public RouteEntry(string method, string pattern, Func<HTTPContext, IResult> handler)
        {
            Method = method;
            Pattern = pattern;
            Handler = handler;
        }
    }
}

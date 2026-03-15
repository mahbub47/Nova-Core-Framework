using System;
using System.Collections.Generic;
using System.Text;

namespace NovaCoreFramework.Controller.ActionResults
{
    public interface IActionResult
    {
        int StatusCode { get; }
        string StatusText { get; }
        string Body { get; }
        string ContentType { get; }
    }
}

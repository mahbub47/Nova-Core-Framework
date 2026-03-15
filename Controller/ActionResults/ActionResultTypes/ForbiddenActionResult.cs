using System;
using System.Collections.Generic;
using System.Text;

namespace NovaCoreFramework.Controller.ActionResults.ActionResultTypes
{
    public class ForbiddenActionResult : IActionResult
    {
        public int StatusCode => 403;

        public string StatusText => "Forbidden";

        public string Body => """{"error": "Forbidden"}""";

        public string ContentType => "application/json";
    }
}

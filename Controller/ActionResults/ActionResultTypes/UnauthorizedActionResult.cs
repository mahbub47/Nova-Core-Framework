using System;
using System.Collections.Generic;
using System.Text;

namespace NovaCoreFramework.Controller.ActionResults.ActionResultTypes
{
    public class UnauthorizedActionResult : IActionResult
    {
        public int StatusCode => 401;

        public string StatusText => "Unauthorized";

        public string Body => """{"error": "Unauthorized"}""";

        public string ContentType => "application/json";
    }
}

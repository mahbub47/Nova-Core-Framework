using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace NovaCoreFramework.Controller.ActionResults.ActionResultTypes
{
    public class NoContentActionResult : IActionResult
    {
        public int StatusCode => 204;

        public string StatusText => "No Content";

        public string Body => "";

        public string ContentType => "application/json";
    }
}

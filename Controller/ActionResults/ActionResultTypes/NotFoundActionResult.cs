using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace NovaCoreFramework.Controller.ActionResults.ActionResultTypes
{
    public class NotFoundActionResult : IActionResult
    {
        private readonly string _body;

        public NotFoundActionResult(string message = "Not Found")
        {
            _body = JsonSerializer.Serialize(new { error = message });
        }

        public int StatusCode => 404;

        public string StatusText => "Not Found";

        public string Body => _body;

        public string ContentType => "application/json";
    }
}

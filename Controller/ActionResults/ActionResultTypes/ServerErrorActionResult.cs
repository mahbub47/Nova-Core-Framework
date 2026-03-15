using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace NovaCoreFramework.Controller.ActionResults.ActionResultTypes
{
    public class ServerErrorActionResult : IActionResult
    {
        private readonly string _body;

        public ServerErrorActionResult(string message = "Internal Server Error")
        {
            _body = JsonSerializer.Serialize(new
            {
                error = message
            });
        }
        public int StatusCode => 500;

        public string StatusText => "Internal Server Error";

        public string Body => _body;

        public string ContentType => "application/json";
    }
}

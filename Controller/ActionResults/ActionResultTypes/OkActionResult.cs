using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace NovaCoreFramework.Controller.ActionResults.ActionResultTypes
{
    public class OkActionResult : IActionResult
    {
        private readonly string _body;

        public OkActionResult(object? data = null)
        {
            _body = data == null ? "" : JsonSerializer.Serialize(data);
        }
        public int StatusCode => 200;

        public string StatusText => "Ok";

        public string Body => _body;

        public string ContentType => "application/json";
    }
}

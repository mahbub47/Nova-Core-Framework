using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace NovaCoreFramework.Controller.ActionResults.ActionResultTypes
{
    public class CreatedActionResult: IActionResult
    {
        private readonly string _body;

        public CreatedActionResult(object? data = null)
        {
            _body = data == null ? "" : JsonSerializer.Serialize(data);
        }

        public int StatusCode => 201;

        public string StatusText => "Created";

        public string Body => _body;

        public string ContentType => "application/json";
    }
}

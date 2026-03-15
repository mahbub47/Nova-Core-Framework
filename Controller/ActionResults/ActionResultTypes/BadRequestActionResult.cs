using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace NovaCoreFramework.Controller.ActionResults.ActionResultTypes
{
    public class BadRequestActionResult : IActionResult
    {
        private readonly string _body;

        public BadRequestActionResult(object? error = null)
        {
            _body = error == null ? """{"error":"Bad Request"}""" : JsonSerializer.Serialize(error);
        }
        public int StatusCode => 400;

        public string StatusText => "Bad Request";

        public string Body => _body;

        public string ContentType => "application/json";
    }
}

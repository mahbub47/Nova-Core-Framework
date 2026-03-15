using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace NovaCoreFramework.Controller.ActionResults.ActionResultTypes
{
    public class ValidationErrorActionResult : IActionResult
    {
        private readonly string _body;

        public ValidationErrorActionResult(Dictionary<string, List<string>> errors)
        {
            _body = JsonSerializer.Serialize(new
            {
                message = "Validation error",
                errors = errors
            });
        }

        public int StatusCode => 422;

        public string StatusText => "Unprocessable Entity";

        public string Body => _body;

        public string ContentType => "application/json";
    }
}

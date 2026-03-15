using System;
using System.Collections.Generic;
using System.Text;

namespace NovaCoreFramework.Controller.Attributes
{
    [AttributeUsage(AttributeTargets.Method)]
    public abstract class HttpMethodAttribute : Attribute
    {
        public string? Template { get; }
        public abstract string Method { get; }

        protected HttpMethodAttribute(string? template = null)
        {
            Template = template;
        }
    }

    public class HttpGetAttribute : HttpMethodAttribute
    {
        public override string Method => "GET";

        public HttpGetAttribute() : base(null) { }

        public HttpGetAttribute(string template) : base(template) { }
    }

    public class HttpPostAttribute : HttpMethodAttribute
    {
        public override string Method => "POST";

        public HttpPostAttribute() : base(null) { }

        public HttpPostAttribute(string template) : base(template) { }
    }

    public class HttpPutAttribute : HttpMethodAttribute
    {
        public override string Method => "PUT";

        public HttpPutAttribute() : base(null) { }

        public HttpPutAttribute(string template) : base(template) { }
    }

    public class HttpDeleteAttribute : HttpMethodAttribute
    {
        public override string Method => "DELETE";

        public HttpDeleteAttribute() : base(null) { }

        public HttpDeleteAttribute(string template) : base(template) { }
    }

    public class HttpPatchAttribute : HttpMethodAttribute
    {
        public override string Method => "PATCH";

        public HttpPatchAttribute() : base(null) { }

        public HttpPatchAttribute(string template) : base(template) { }
    }
}

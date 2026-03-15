using NovaCoreFramework.Core;
using NovaCoreFramework.Validation;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace NovaCoreFramework.Binding
{
    public static class HTTPContextExtensions
    {
        public static T? FromRoute<T>(this HTTPContext ctx, string key)
        {
            if(!ctx.Request.RouteParams.TryGetValue(key, out var value))
            {
                Console.WriteLine($"Route params not found: {key}");
                return default;
            }

            return ConvertValue<T>(value);
        }

        public static T? FromQuery<T>(this HTTPContext ctx, string key, T? defaultValue = default)
        {
            if(!ctx.Request.Query.TryGetValue(key, out string? value))
                return defaultValue;

            return ConvertValue<T>(value);
        }

        public static T? FromBody<T>(this HTTPContext ctx)
        {
            if (string.IsNullOrEmpty(ctx.Request.Body))
                return default;

            try
            {
                return JsonSerializer.Deserialize<T>(ctx.Request.Body, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"Body deserialization failed: {ex.Message}");
                return default;
            }
        }

        public static string? FromHeader(this HTTPContext ctx, string key)
        {
            ctx.Request.Headers.TryGetValue(key, out string? value);
            return value;
        }


        private static T? ConvertValue<T>(string value)
        {
            try
            {
                var targetType = typeof(T);

                var underlyingType = Nullable.GetUnderlyingType(targetType) ?? targetType;

                var converted = Convert.ChangeType(value, underlyingType);

                return (T?)converted;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Cannot convert {value} to {typeof(T).Name}");
                return default;
            }
        }

        public static ValidationResult<T> BindAndValidate<T>(this HTTPContext ctx)
        {
            T? obj = ctx.FromBody<T>();

            return Validator.Validate(obj);
        }
    }

}

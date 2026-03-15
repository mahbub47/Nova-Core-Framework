using NovaCoreFramework.Controller.Attributes;
using NovaCoreFramework.Core;
using NovaCoreFramework.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Text.Json;

namespace NovaCoreFramework.Controller
{
    public class ParameterResolver
    {
        public static object?[] ResolveParameters(MethodInfo method, HTTPContext context)
        {
            var parameters = method.GetParameters();
            var resolved = new object?[parameters.Length];

            for (int i = 0; i < parameters.Length; i++)
            {
                resolved[i] = ResolveParameter(parameters[i], context);
            }

            return resolved;
        }

        private static object? ResolveParameter(ParameterInfo parameter, HTTPContext context)
        {
            var fromBoody = parameter.GetCustomAttribute<FromBodyAttribute>();

            if (fromBoody != null)
                return ResolveFromBody(parameter, context);

            var fromRoute = parameter.GetCustomAttribute<FromRouteAttribute>();

            if (fromRoute != null)
                return ResolveFromRoute(parameter, fromRoute, context);

            var fromQuery = parameter.GetCustomAttribute<FromQueryAttribute>();

            if(fromQuery != null)
                return ResolveFromQuery(parameter, fromQuery, context);

            var fromHeader = parameter.GetCustomAttribute<FromHeaderAttribute>();

            if( fromHeader != null)
                return ResolveFromHeader(parameter, fromHeader, context);

            var fromService = parameter.GetCustomAttribute<FromServiceAttribute>();

            if (fromService != null)
                return ResolveFromServices(parameter, context);

            return ResolveInferred(parameter, context);
        }

        private static object? ResolveFromBody(ParameterInfo parameter, HTTPContext context)
        {
            if(string.IsNullOrWhiteSpace(context.Request.Body))
                return null;

            try
            {
                return JsonSerializer.Deserialize(
                    context.Request.Body,
                    parameter.ParameterType,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true,
                    });
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"Body binding failed: {ex.Message}");
                return null;
            }
        }

        private static object? ResolveFromRoute(
            ParameterInfo parameter,
            FromRouteAttribute attr,
            HTTPContext context
            )
        {
            string key = attr.Name ?? parameter.Name ?? "";

            if (!context.Request.RouteParams.TryGetValue(key, out string? value))
                return GetDefault(parameter);

            return ConvertValue(value, parameter.ParameterType);
        }

        private static object? ResolveFromQuery(
            ParameterInfo parameter,
            FromQueryAttribute attr,
            HTTPContext context
            )
        {
            string key = attr.Name ?? parameter.Name ?? "";

            if (!context.Request.Query.TryGetValue(key, out string? value))
                return GetDefault(parameter);

            return ConvertValue(value, parameter.ParameterType);
        }

        private static object? ResolveFromHeader(
            ParameterInfo parameter,
            FromHeaderAttribute attr,
            HTTPContext context
            )
        {
            string key = attr.Name ?? parameter.Name ?? "";

            if (!context.Request.Headers.TryGetValue(key, out string? value))
                return GetDefault(parameter);

            return ConvertValue(value, parameter.ParameterType);
        }

        private static object? ResolveFromServices(
            ParameterInfo parameter,
            HTTPContext context
            )
        {
            var method = typeof(ScopedContainer)
                .GetMethod("GetService")!
                .MakeGenericMethod(parameter.ParameterType);

            return method.Invoke(context.Services, null);
        }

        private static object? ResolveInferred(
            ParameterInfo parameter,
            HTTPContext context)
        {
            var type = parameter.ParameterType;
            var name = parameter.Name ?? "";

            if (IsSimpleType(type))
            {
                if (context.Request.RouteParams
                    .TryGetValue(name, out string? routtVal))
                    return ConvertValue(routtVal, type);

                if(context.Request.Query
                    .TryGetValue(name, out string? queryVal))
                    return ConvertValue(queryVal, type);

                return GetDefault(parameter);
            }

            if(!string.IsNullOrWhiteSpace(context.Request.Body))
            {
                try
                {
                    return JsonSerializer.Deserialize(
                        context.Request.Body,
                        type,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true,
                        });
                }
                catch { }
            }
            return null;
        }

        public static object? ConvertValue(string value, Type targetType)
        {
            try
            {
                var underlying = Nullable.GetUnderlyingType(targetType) ?? targetType;

                if (underlying == typeof(string))
                    return value;

                if (underlying == typeof(int))
                    return int.Parse(value);

                if (underlying == typeof(long))
                    return long.Parse(value);

                if (underlying == typeof(float))
                    return float.Parse(value);

                if (underlying == typeof(double))
                    return double.Parse(value);

                if (underlying == typeof(bool))
                    return bool.Parse(value);

                if (underlying == typeof(Guid))
                    return Guid.Parse(value);

                if (underlying == typeof(DateTime))
                    return DateTime.Parse(value);

                return Convert.ChangeType(value, underlying);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Type conversion failed: {value} -> {targetType.Name} {ex.Message}");
                return null;
            }
        }

        private static bool IsSimpleType(Type type)
        {
            var underlying = Nullable.GetUnderlyingType(type) ?? type;

            return underlying.IsPrimitive
                || underlying == typeof(string)
                || underlying == typeof(Guid)
                || underlying == typeof(DateTime)
                || underlying == typeof(decimal);
        }

        private static object? GetDefault(ParameterInfo parameter)
        {
            if(!parameter.ParameterType.IsValueType)
                return null;

            var underlying = Nullable.GetUnderlyingType(parameter.ParameterType);

            if (underlying != null)
                return null;

            return Activator.CreateInstance(parameter.ParameterType);
        }
    }
}

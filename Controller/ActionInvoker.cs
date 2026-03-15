using NovaCoreFramework.Controller.ActionResults;
using NovaCoreFramework.Controller.ActionResults.ActionResultTypes;
using NovaCoreFramework.Core;
using NovaCoreFramework.Results.ResultTypes;
using Service.Results;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace NovaCoreFramework.Controller
{
    public static class ActionInvoker
    {
        public static IResult Invoke(ControllerActionDescriptor descriptor, HTTPContext context)
        {
            try
            {
                var controller = (ControllerBase)Activator.CreateInstance(descriptor.ControllerType)!;

                controller.HttpContext = context;

                object?[] parameters = ParameterResolver.ResolveParameters(
                    descriptor.ActionMethod,
                    context);

                Console.WriteLine($"Invoking: {descriptor.DisplayName}");

                var result = descriptor.ActionMethod.Invoke(controller, parameters);

                if (result is IActionResult actionResult)
                    return ConvertToResult(actionResult);

                return ConvertToResult(new NoContentActionResult());
            }
            catch(TargetInvocationException tie)
            {
                var inner = tie.InnerException ?? tie;

                Console.WriteLine($"ActionInvoker Error: {inner.Message}");
                return new InternalServerErrorResult(inner.Message);
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Invoker error: {ex.Message}");

                return new InternalServerErrorResult(ex.Message);
            }
        }


        private static IResult ConvertToResult(IActionResult actionResult)
        {
            return new ActionResultWrapper(actionResult);
        }
    }

    public class ActionResultWrapper: IResult
    {
        private readonly IActionResult _actionResult;

        public ActionResultWrapper(IActionResult actionResult) => _actionResult = actionResult;

        public int StatusCode => _actionResult.StatusCode;

        public string StatusText => _actionResult.StatusText;

        public string Body => _actionResult.Body;

        public string ContentType => _actionResult.ContentType;
    }
}

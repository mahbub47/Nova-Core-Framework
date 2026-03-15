using NovaCoreFramework.Validation.Attributes;
using Service.Results;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Text;

namespace NovaCoreFramework.Validation;
    public static class Validator
    {
        public static ValidationResult<T> Validate<T>(T? obj)
        {
            var result = new ValidationResult<T>
            {
                Value = obj,
            };

            if(obj == null)
            {
                result.AddError("body", "Request body is required");
                return result;
            }

            var properties = typeof(T).GetProperties();

            foreach(var property in properties)
            {
                var value = property.GetValue(obj);

                var attributes = property.GetCustomAttributes<ValidationAttribute>();

                foreach(var attribute in attributes)
                {
                    if (!attribute.IsValid(value))
                    {
                        result.AddError(property.Name, attribute.GetErrormessage(property.Name));
                    }
                }
            }
            return result;
        }
    }


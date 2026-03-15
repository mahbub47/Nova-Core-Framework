using System;
using System.Collections.Generic;
using System.Text;

namespace NovaCoreFramework.Validation.Attributes
{

    public class MinValueAttribute : ValidationAttribute
    {
        private readonly int _min;

        public MinValueAttribute(int min) => _min = min;
        public override string GetErrormessage(string fieldName) => ErrorMessage ?? $"{fieldName} must be atleast {_min}";

        public override bool IsValid(object? value)
        {
            if( value == null) return true;

            try
            {
                double num = Convert.ToDouble(value);
                return num >= _min;
            }
            catch { return false; }
        }
    }
}

using System;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using FluentValidation;
using FluentValidation.Validators;

namespace EM.BusinessLogic.Securities.Validation
{
    public class IsinValidator<T> : PropertyValidator<T, string>
    {
        private static readonly Regex regex = new Regex("[A-Z]{2}([A-Z0-9]){9}[0-9]", RegexOptions.Compiled);

        public override string Name => "IsinValidator";

        protected override string GetDefaultMessageTemplate(string errorCode)
        {
            return "'{PropertyName}' is not a valid International Securities Identification Number.";
        }

        public override bool IsValid(ValidationContext<T> context, string value)
        {
            // Optional values are always valid.
            if (value == null)
            {
                return true;
            }

            // Allow dashes and spaces?
            //value = value.Replace("-", "").Replace(" ", "");

            // Validate country code prefix, digit suffix and total length.
            if (!regex.IsMatch(value)) return false;

            // Convert any letters to numbers by taking the ASCII code of the capital letter and subtracting 55.
            var digits = new StringBuilder();
            foreach (var c in value)
            {
                if (c >= '0' && c <= '9') digits.Append(c);
                else if (c >= 'A' && c <= 'Z') digits.Append(c - 55);
                else return false; // whoops!
            }

            // Validate the check digit using the Luhn algorithm.
            int checksum = 0;
            bool evenDigit = false;
            foreach (char digit in digits.ToString().ToCharArray().Reverse())
            {
                if (!char.IsDigit(digit))
                {
                    return false; // whoops!
                }

                int digitValue = (digit - '0') * (evenDigit ? 2 : 1);
                evenDigit = !evenDigit;

                while (digitValue > 0)
                {
                    checksum += digitValue % 10;
                    digitValue /= 10;
                }
            }

            return (checksum % 10) == 0;
        }
    }

    public static partial class DefaultValidatorExtensions
    {
        /// <summary>
        /// Defines a 'Isin' validator on the current rule builder.
        /// Validation will fail if the property is not a valid ISIN.
        /// </summary>
        /// <typeparam name="T">Type of object being validated</typeparam>
        /// <typeparam name="TProperty">Type of property being validated</typeparam>
        /// <param name="ruleBuilder">The rule builder on which the validator should be defined</param>
        /// <returns></returns>
        public static IRuleBuilderOptions<T, string> Isin<T>(this IRuleBuilder<T, string> ruleBuilder)
        {
            return ruleBuilder.SetValidator(new IsinValidator<T>());
        }
    }
}

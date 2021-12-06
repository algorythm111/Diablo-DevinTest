using FluentValidation;
using System.Text.RegularExpressions;

namespace EM.BusinessLogic.Connectors.Validation
{
    public class ExportFileDefinitionValidator : AbstractValidator<ExportFileDefinition>
    {
        private static readonly Regex validFileNameRegex = new Regex(
            @"^(?!^(?:PRN|AUX|CLOCK\$|NUL|CON|COM\d|LPT\d)(?:\..+)?$)(?:\.*?(?!\.))[^\x00-\x1f\\?*:"";|\/<>]+(?<![\s.])$",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        private static readonly Regex dateMacrosRegex = new Regex(@"%DATE:[^%]+%", RegexOptions.Compiled);

        public ExportFileDefinitionValidator()
        {
            RuleFor(x => x.FileName).NotEmpty();

            RuleFor(x => RemoveDateMacros(x.FileName))
                .Matches(validFileNameRegex)
                .WithMessage((x, y) => $"'File Name' is not in the correct format: \"{y}\"");
        }

        private string RemoveDateMacros(string value)
        {
            return dateMacrosRegex.Replace(value, string.Empty);
        }
    }
}

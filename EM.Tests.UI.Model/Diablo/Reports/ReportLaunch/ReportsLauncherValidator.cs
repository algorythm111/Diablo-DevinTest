using FluentValidation;

namespace EM.Tests.UI.Model.Diablo.Reports.ReportLaunch
{
    public class ReportsLauncherValidator : AbstractValidator<ReportsLauncher>
    {
        public ReportsLauncherValidator()
        {
            RuleFor(x => x.ReportCode).NotEmpty();
            RuleFor(x => x.CompanyName).NotEmpty();
            RuleFor(x => x.ReportName).NotEmpty();
            RuleFor(x => x.TitleParametersAsString).NotEmpty();
        }
    }
}

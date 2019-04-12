using FluentValidation.Results;

namespace EM.BusinessLogic.Interfaces
{
    public interface IValidatable
    {
        ValidationResult Validate();
    }
}

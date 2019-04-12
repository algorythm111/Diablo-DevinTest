namespace EM.BusinessLogic.Interfaces.Validation
{
    public interface ITaxValidationRepository
    {
        bool IsDuplicateName(string name, int companyId);
    }
}

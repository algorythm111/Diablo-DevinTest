namespace EM.BusinessLogic.Interfaces.Validation
{
    public interface ICompanyValidationRepository
    {
        public bool IsGrantPackageLinked(int companyId);
        public bool IsPlanLinked(int companyId);
        bool IsExerciseAgreementTypeChanged(int companyId, string v);
    }
}

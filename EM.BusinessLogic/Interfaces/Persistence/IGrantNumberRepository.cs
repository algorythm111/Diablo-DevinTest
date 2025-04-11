namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IGrantNumberRepository
    {
        string GetNextGrantNumber(int planId, int userId, int companyId, string awardCode);
        bool IsCompanyLevelGrantNumber(int companyId);
    }
}

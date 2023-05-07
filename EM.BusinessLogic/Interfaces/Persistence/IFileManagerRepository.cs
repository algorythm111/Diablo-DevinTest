namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IFileManagerRepository
    {
        string GetRootFolder(int companyId);
    }
}
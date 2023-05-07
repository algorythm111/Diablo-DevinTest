namespace EM.BusinessLogic.FileManager.Base
{
    public interface IPhysicalFileProviderBase : IFileProviderBase
    {
        void RootFolder(string contentRootPath);
    }

}

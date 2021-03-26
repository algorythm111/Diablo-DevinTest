namespace EM.Imports.Common.Factories.Interfaces
{
    public interface IImportFactory
    {
        void Import(decimal runLogId, string clientCompanyId, int importType);
    }
}

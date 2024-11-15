using System.Collections.Generic;
using EM.BusinessLogic.SchemaProperties;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface ISchemaPropertiesRepository
    {
        List<SchemaProperty> GetSchemaProperties(string schemaName);
        string GetSchemaPropertyValueByName(string name);
        string GetSchemaPropertyValueByName(string name, string defaultValue);
        string GetDbaEnvironment();
    }
}
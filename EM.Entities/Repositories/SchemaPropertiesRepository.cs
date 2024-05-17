using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.SchemaProperties;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Entities.Repositories
{
    public class SchemaPropertiesRepository : SessionInfoRepository, ISchemaPropertiesRepository
    {
        private readonly Lazy<IDictionary<string, string>> _schemaProperties;

        public SchemaPropertiesRepository(IOracleContext dbContext) : base(dbContext) 
        {
            _schemaProperties = new Lazy<IDictionary<string, string>>(InitializeSchemaPropertyCache, true);
        }

        [Transaction]
        public List<SchemaProperty> GetSchemaProperties(string schemaName)
        {
            var subQuery = from master in context.EMS_SCHEMA_PROPERTY_MAST_NAME
                join value in context.EMS_SCHEMA_PROPERTY_MAST_VALUE.Where(a=>a.SCHEMANAME.ToUpper() == schemaName.ToUpper()) on master.SCHEMAPROPERTYNAMEID equals value.SCHEMAPROPERTYNAMEID
                select new
                {
                    master.SCHEMAPROPERTYNAMEID,
                    value.SCHEMAPROPERTYVALUEID,
                    master.NAME,
                    value.VALUE
                };

            var entities = (from master in context.EMS_SCHEMA_PROPERTY_MAST_NAME
                join value in subQuery on master.SCHEMAPROPERTYNAMEID equals value.SCHEMAPROPERTYNAMEID into
                    masterValues
                from masterValue in masterValues.DefaultIfEmpty()
                select new
                {
                    MasterId = (int)master.SCHEMAPROPERTYNAMEID,
                    ValueId = (int?)masterValue.SCHEMAPROPERTYVALUEID,
                    Name = master.NAME,
                    Value = masterValue.VALUE,
                    DefaultValue = master.DEFAULTVALUE
                }).OrderBy(a=>a.Name).ToList();

            var schemaProperties = new List<SchemaProperty>();
            entities.ForEach(entity =>
            {
                var schemaProperty = new SchemaProperty
                {
                    MasterId = entity.MasterId,
                    ValueId = entity.ValueId,
                    Name = entity.Name,
                    Value = entity.Value,
                    DefaultValue = entity.DefaultValue
                };

                schemaProperties.Add(schemaProperty);
            });

            return schemaProperties;
        }

        /// <summary>
        /// get schema property value by name
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        [Transaction]
        public string GetSchemaPropertyValueByName(string name)
        {
            return GetSchemaPropertyValueByName(name, "OFF");
        }

        [Transaction]
        public string GetSchemaPropertyValueByName(string name, string defaultValue)
        {
            return _schemaProperties.Value.TryGetValue(name, out var value)
                ? value
                : defaultValue;
        }

        private IDictionary<string, string> InitializeSchemaPropertyCache()
        {
            return context.EMS_SCHEMA_PROPERTIES.AsNoTracking()
                .ToDictionary(sp => sp.NAME, sp => sp.VALUE);
        }
    }
}
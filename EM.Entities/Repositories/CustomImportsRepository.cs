using EM.BusinessLogic.CustomImport;
using EM.BusinessLogic.Interfaces.Persistence;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace EM.Entities.Repositories
{
    public class CustomImportsRepository : SessionInfoRepository, ICustomImportsRepository
    {
        private readonly ILogger<CustomImportsRepository> _logger;

        public CustomImportsRepository(IOracleContext databaseContext, ILogger<CustomImportsRepository> logger) : base(databaseContext)
        {
            _logger = logger;
        }

        public async Task<List<MappingField>> GetMappingFieldsAsync(decimal fileTypeId)
        {
            try
            {
                var columns = await context.EMS_CIMP_COLUMNS
                    .Where(x=>x.CIMPFILETYPEID == fileTypeId)
                    .Select(x => new MappingField
                    {
                        Id = (int) x.CIMPCOLUMNID,
                        FieldName = x.DISPLAYNAME,
                        Type = x.DATATYPE,
                        IsRequired = x.REQUIRED == "Y"
                    }).ToListAsync();

                return columns;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during GetMappingFieldsAsync for {fileTypeId}.", fileTypeId);
            }

            return null;
        }

        public async Task<List<FileType>> GetFileTypes()
        {
            try
            {
                var fileTypes = await context.EMS_CIMP_FILE_TYPES
                    .Select(x => new FileType
                    {
                        Id = (int) x.CIMPFILETYPEID,
                        Type = x.CODE,
                        FileName = x.DISPLAYNAME
                    }).ToListAsync();
                
                    return fileTypes;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during GetFileTypes");
            }

            return null;
        }
    }
}

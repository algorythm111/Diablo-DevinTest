using System.Collections.Generic;

namespace EM.BusinessLogic.CustomImport
{
    public class GetMappingFieldsResponse<T> where T : MappingField
    {
        public IEnumerable<T> MappingFields { get; set; }
    }
}
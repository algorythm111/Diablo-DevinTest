using EM.DTO.GrantAttribute;
using System.Collections.Generic;

namespace EM.BusinessLogic.GrantAttribute
{
    public class GrantAttributeToUpdate : GrantAttributeToCreate
    {
        public int Id { get; set; }

        public List<GrantAttributeListValueDto> DeletedListOfValues { get; set; }

    }
}

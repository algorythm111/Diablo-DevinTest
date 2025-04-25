using EM.BusinessLogic.GrantAttribute;
using EM.DTO.GrantAttribute;
using EM.DTO.TransactionAttribute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.TransactionAttribute
{
    public class TransactionAttributeToUpdate : TransactionAttributeToCreate
    {
        public long Id { get; set; }

        public List<TransactionAttributeListValueDto> ListOfValues { get; set; }
        public List<TransactionAttributeListValueDto> DeletedListOfValues { get; set; }

    }
}

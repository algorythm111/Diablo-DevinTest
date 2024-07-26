using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.GrantAttribute;
using NewRelic.Api.Agent;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.BusinessLogic.GrantAttribute
{
    public class GrantAttributeToUpdate : GrantAttributeToCreate
    {
        public int Id { get; set; }

        public List<GrantAttributeListValueDto> DeletedListOfValues { get; set; }

        /// <summary>
        /// Update Grant Attribute
        /// </summary>
        /// <param name="service"></param>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [Transaction]
        public virtual async Task<ISaveResult> UpdateAsync(IGrantAttributeService service, int companyId, int userId)
        {            
            return await service.UpdateGrantAttributeAsync(this, companyId, userId);            
        }       
    }
}

using EM.DTO.TransactionAttribute.Enums;

namespace EM.DTO.TransactionAttribute
{
    public class TransactionAttributeCreateDto
    {
        public TransactionAttributeDataType DataTypeId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Disable { get; set; }
    }
}

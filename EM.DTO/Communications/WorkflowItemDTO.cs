namespace EM.DTO.Communications
{
    public class WorkflowItemDTO
    {
        public int Id { get; set; }
        public string CodeDescription { get; set; }
        public int? ItemCodeTypeId { get; set; }
        public string SystemMessageHandler { get; set; }
    }
}
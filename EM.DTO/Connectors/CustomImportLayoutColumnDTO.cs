namespace EM.DTO.Connectors
{
    public class CustomImportLayoutColumnDTO
    {
        public int ColumnId { get; set; }
        public int ColumnOrder { get; set; }
        public string Title { get; set; }
        public string Format { get; set; }
        public bool UpdateWithNull { get; set; }
        public decimal? EquityHolderAttributeId { get; set; }
        public decimal? EquityHolderAttributeIdAsOfDate { get; set; }
        public decimal? GrantAttributeId { get; set; }
    }
}

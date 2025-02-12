namespace EM.BusinessLogic.CustomImport
{
    public class CustomImportLayoutColumn
    {
        public int ColumnId { get; set; }
        public int ColumnOrder { get; set; }
        public string Title { get; set; }
        public string Format { get; set; }
        public bool UpdateWithNull { get; set; }
        public bool IsEquityHolderAttribute { get; set; }
        public int? EquityHolderAttributeColumnId { get; set; }
    }
}

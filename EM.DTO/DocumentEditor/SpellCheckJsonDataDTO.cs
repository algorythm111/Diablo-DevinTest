namespace EM.DTO.DocumentEditor
{
    public class SpellCheckJsonDataDTO
    {
        public int LanguageID { get; set; }
        public string TexttoCheck { get; set; }
        public bool CheckSpelling { get; set; }
        public bool CheckSuggestion { get; set; }
        public bool AddWord { get; set; }
    }
}

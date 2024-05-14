namespace EM.DTO.Transactions
{
    public class TaLetterDTO : BaseDto
    {
        public long Id { get; set; }
        public string LetterName { get; set; }
        public string Schedule { get; set; }
        public long ControlNumber { get; set; }
        public string ControlNumberPrefix { get; set; }
    }
}

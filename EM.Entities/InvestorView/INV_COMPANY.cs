namespace EM.Entities.InvestorView
{
    // ReSharper disable InconsistentNaming
    public class INV_COMPANY
    {
        public int    ID        { get; set; }
        public int    INVFIRMID { get; set; }
        public string NAME      { get; set; }

        public virtual INV_FIRM INV_FIRM { get; set; }
    }
}
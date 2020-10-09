using EM.BusinessLogic.Interfaces;

namespace EM.BusinessLogic.Analytics
{
    public class ManagementCarveOutDetail : BaseEntity
    {
        public decimal? EndValue { get; set; }
        public decimal Range { get; set; }
        public decimal StartValue { get; set; }
    }
}

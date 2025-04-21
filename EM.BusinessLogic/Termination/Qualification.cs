using EM.BusinessLogic.Interfaces;

namespace EM.BusinessLogic.Termination
{
    public class Qualification : BaseEntity
    {
        public string Expression { get; set; }

        public string TerminationAction { get; set; }

        public int SortOrder { get; set; }

        public ProrationSettings ProrationSettings { get; set; }
    }
}

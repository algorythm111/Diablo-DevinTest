using System.Collections.Generic;

namespace EM.BusinessLogic.Interfaces.Results
{
    public interface ISaveResult<T>
    {
        bool Successful { get; }
        IList<string> Errors { get; set; }
        IList<string> Messages { get; set; }
        IList<string> Warnings { get; set; }
        int RecordsChanged { get; set; }
        List<T> CreatedIds { get; set; }
    }
}

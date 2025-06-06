using EM.DTO.Connectors.Enums;
using System.Collections.Generic;
using System.Linq;

namespace EM.DTO.Connectors
{
    public class CompanyFileTransferModeDTO
    {
        public int[] ManualExportFileIds { get; set; }
        public int[] ScheduledExportFileIds { get; set; }
        public int[] ImportFileIds { get; set; }
        public bool HoldIndefinitely { get; set; }
        public bool HoldUntilTime { get; set; }
        public bool? EsppFile { get; set; } = false;

        public IEnumerable<TransferMode> GetEnabledTransferModes(int fileId)
        {
            var transferModes = new List<TransferMode>();

            if (ImportFileIds?.Contains(fileId) ?? false)
            {
                transferModes.AddRange(new List<TransferMode> { TransferMode.Manual, TransferMode.Scheduled });
                return transferModes;
            }
            if (ScheduledExportFileIds?.Contains(fileId) ?? false)
            {
                transferModes.Add(TransferMode.Scheduled);
            }
            if (ManualExportFileIds?.Contains(fileId) ?? false)
            {
                transferModes.Add(TransferMode.Manual);
            }

            return transferModes;
        }
    }
}

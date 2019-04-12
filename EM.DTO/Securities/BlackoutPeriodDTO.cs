using EM.DTO.Equityholders;
using System;
using System.Collections.Generic;

namespace EM.DTO.Securities
{
    public class BlackoutPeriodDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime BlackoutStart { get; set; }
        public DateTime BlackoutEnd { get; set; }
        public bool IgnoreTerminationNonSection16Insiders { get; set; }
        public List<string> BlackoutMethods { get; set; } // enum
        public List<ParticipantGroupDTO> ParticipantGroups { get; set; }
        public BlackoutAssignmentDTO BlackoutAssignment { get; set; }

        public BlackoutPeriodDTO()
        {
            BlackoutMethods = new List<string>();
            ParticipantGroups = new List<ParticipantGroupDTO>();
        }
    }
}

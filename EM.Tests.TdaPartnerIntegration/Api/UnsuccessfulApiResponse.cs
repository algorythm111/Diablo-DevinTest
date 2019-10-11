using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.TdaPartnerIntegration.Api
{
    public class UnsuccessfulApiResponse
    {
        [Required]
        public int StatusCode { get; set; }

        public string ReasonPhrase { get; set; }

        public Dictionary<string, string[]> Errors { get; set; }
    }
}

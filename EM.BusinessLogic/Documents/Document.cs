using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Documents
{
    public class Document
    {
        public string ContentType { get; set; }
        public byte[] Data { get; set; }
        public string Description { get; set; }
        public string FileName { get; set; }
        public decimal? Id { get; set; }
        public string Name { get; set; }
        public ushort Ordinal { get; set; }
        public bool UseMergeTags { get; set; }
    }
}

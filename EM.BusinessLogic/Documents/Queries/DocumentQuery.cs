using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Documents.Queries
{
    public class DocumentQuery
    {
        public string Title { get; set; }
        public string Category { get; set; }
        public string Prefix { get; set; }
        public int Code { get; set; }
        public int Id { get; set; }
        public byte[] Data { get; set; }
        public string ContentType { get; set; }
        public string FileName { get; set; }
    }
}

using System.Collections.Generic;
using System.Linq;

namespace EM.UI.MVC.Areas.Reports.Views
{
    public class TableDesigner
    {
        public Dictionary<string, string> x;

        public List<string> Headers { get { return x.Keys.ToList(); } }

        public void AddHeader(string headerName)
        {
            if(!x.ContainsKey(headerName))
                x.Add(headerName, "");
        }
    }
}
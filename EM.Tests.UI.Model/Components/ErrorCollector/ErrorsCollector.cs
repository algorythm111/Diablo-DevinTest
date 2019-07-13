using System;
using System.Collections.Generic;

namespace EM.Tests.UI.Model.Components.ErrorCollector
{
    [Obsolete]
    /// <summary>
    /// ErrorsCollector structure
    /// TODO: try to remove usage of it if you will have 'free' time 
    /// </summary>
    public class ErrorsCollector
    {
        public int Count { get; set; }
        public string ErrorMessage { get; set; }
        public List<string> ListOfFields { get; set; }

        public ErrorsCollector()
        {
            Count = 0;
            ErrorMessage = "";
            ListOfFields = new List<string>();
        }
    }
}

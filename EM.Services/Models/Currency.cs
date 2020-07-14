using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EM.Services.Models
{
    public class Currency
    {
        public string Symbol { get; set; }
        public string Name { get; set; }

        public Currency(string symbol, string name)
        {
            Symbol = symbol;
            Name = name;
        }
    }
}
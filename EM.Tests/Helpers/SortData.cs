using EM.DTO.Common;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace EM.Tests.Helpers
{
    public class SortData<T> 
    {
        public SortDTO   SortDTO{ get; set; }
        public List<T> Data { get; set; }
        public List<T> Expecation { get; set; }
    }
}

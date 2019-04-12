using System.Data;
using System.Linq;

namespace EM.Tests.UI.Model.Components
{
    public static class DataRowCollectionExtensions
    {
        public static bool IsDistinct(this DataRowCollection dataRowCollection)
        {
            var d = dataRowCollection.OfType<DataRow>();
            return d.All(r => d.Count(x => x.ItemArray.SequenceEqual(r.ItemArray)) == 1);
        }
    }
}

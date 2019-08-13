using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Components
{
    public static class DataTableExtensions
    {
        public static EnumerableRowCollection<DataRow> FindRows(this DataTable dataTable, Func<DataRow, bool> predicate)
        {
            return dataTable.AsEnumerable().Where(predicate);
        }

        public static EnumerableRowCollection<DataRow> FindRows(this DataTable dataTable, string columnName, string value)
        {
            return dataTable.FindRows(r => r.StringField(columnName) == value);
        }

        public static DataRow FindRow(this DataTable dataTable, Func<DataRow, bool> predicate)
        {
            return dataTable.AsEnumerable().Single(predicate);
        }

        public static DataRow FindRow(this DataTable dataTable, string columnName, string value)
        {
            return dataTable.FindRow(r => r.StringField(columnName) == value);
        }

        public static DataRow FindRow(this EnumerableRowCollection<DataRow> dataTable, string columnName, string value)
        {
            return dataTable.Single(r => r.StringField(columnName) == value);
        }
    }
}

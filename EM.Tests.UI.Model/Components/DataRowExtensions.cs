using EM.Tests.UI.Model.Diablo;
using EM.Utilities.Extensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Components
{
    public static class DataRowExtensions
    {
        public static string StringField(this DataRow row, DataColumn column) => row.Field<string>(column);
        public static string StringField(this DataRow row, int columnIndex) => row.StringField(row.Table.Columns[columnIndex]);
        public static string StringField(this DataRow row, string columnName) => row.StringField(row.Table.Columns[columnName]);

        public static decimal DecimalField(this DataRow row, DataColumn column) => decimal.Parse(row.StringField(column), NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign | NumberStyles.AllowCurrencySymbol);
        public static decimal DecimalField(this DataRow row, int columnIndex) => row.DecimalField(row.Table.Columns[columnIndex]);
        public static decimal DecimalField(this DataRow row, string columnName) => row.DecimalField(row.Table.Columns[columnName]);

        public static decimal? NullableDecimalField(this DataRow row, DataColumn column) => string.IsNullOrWhiteSpace(row.StringField(column)) ? (decimal?)null : DecimalField(row, column);
        public static decimal? NullableDecimalField(this DataRow row, int columnIndex) => row.NullableDecimalField(row.Table.Columns[columnIndex]);
        public static decimal? NullableDecimalField(this DataRow row, string columnName) => row.NullableDecimalField(row.Table.Columns[columnName]);

        public static int IntegerField(this DataRow row, DataColumn column) => int.Parse(row.StringField(column), NumberStyles.AllowThousands | NumberStyles.AllowLeadingSign);
        public static int IntegerField(this DataRow row, int columnIndex) => row.IntegerField(row.Table.Columns[columnIndex]);
        public static int IntegerField(this DataRow row, string columnName) => row.IntegerField(row.Table.Columns[columnName]);

        public static DateTime DateField(this DataRow row, DataColumn column) => DiabloHelper.ParseDate(row.StringField(column));
        public static DateTime DateField(this DataRow row, int columnIndex) => row.DateField(row.Table.Columns[columnIndex]);
        public static DateTime DateField(this DataRow row, string columnName) => row.DateField(row.Table.Columns[columnName]);

        public static bool BooleanField(this DataRow row, DataColumn column)
        {
            var value = row.StringField(column);
            if (value.Equals("yes", StringComparison.InvariantCultureIgnoreCase) || value.Equals("true", StringComparison.InvariantCultureIgnoreCase))
                return true;
            else if (value.Equals("no", StringComparison.InvariantCultureIgnoreCase) || value.Equals("false", StringComparison.InvariantCultureIgnoreCase))
                return false;
            throw new ArgumentException($"\"{value}\" is not a valid boolean value");
        }
        public static bool BooleanField(this DataRow row, int columnIndex) => row.BooleanField(row.Table.Columns[columnIndex]);
        public static bool BooleanField(this DataRow row, string columnName) => row.BooleanField(row.Table.Columns[columnName]);

        public static T EnumField<T>(this DataRow row, DataColumn column) => row.StringField(column).GetValueFromDescription<T>();
        public static T EnumField<T>(this DataRow row, int columnIndex) => row.EnumField<T>(row.Table.Columns[columnIndex]);
        public static T EnumField<T>(this DataRow row, string columnName) => row.EnumField<T>(row.Table.Columns[columnName]);
    }
}

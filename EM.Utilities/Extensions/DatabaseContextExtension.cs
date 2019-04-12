using System.Data.Entity;

namespace EM.Utilities.Extensions
{
    public static class DatabaseContextExtension
    {
        /// <summary>
        /// Extension method for truncating a table in the DB Context
        /// </summary>
        /// <param name="database"></param>
        /// <param name="tableName"></param>
        public static void Truncate(this Database database, string tableName)
        {
            database.ExecuteSqlCommand($"TRUNCATE TABLE {tableName}");
        }
    }
}

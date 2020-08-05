using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Utilities.Helpers
{
    public class ApplicationHelper
    {
        /// <summary>
        /// Given a type, gives you the directory where that type's assembly exists
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static string GetCodeBaseDirectory<T>()
        {
            string executingDirectory = Path.GetDirectoryName(new Uri(typeof(T).Assembly.CodeBase).LocalPath);
            return executingDirectory;
        }
    }
}

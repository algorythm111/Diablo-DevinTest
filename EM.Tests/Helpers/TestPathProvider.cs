using System.IO;
using EM.BusinessLogic.Interfaces;

namespace EM.Tests.Helpers
{
    public class TestPathProvider : IPathProvider
    {
        public string TestingPath { get; set; }

        public TestPathProvider(string localFilePath)
        {
            TestingPath = localFilePath;
        }

        public string MapPath(string path)
        {
            return Path.Combine(TestingPath, path);
        }
    }
}

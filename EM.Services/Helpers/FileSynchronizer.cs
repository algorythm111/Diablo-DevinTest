using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Reflection;
using EM.BusinessLogic.Interfaces;
using EM.Entities;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Helpers
{
    /// <summary>
    /// Used to copy content files between web farm servers
    /// </summary>
    public class FileSynchronizer
    {
        private static readonly Serilog.ILogger log = Serilog.Log.ForContext<FileSynchronizer>();

        /// <summary>
        /// Physical path on the web server to the company's files
        /// </summary>
        public string CompanyFolderAbsolutePath { get; private set; }

        /// <summary>
        /// Virtual path where we start looking for company files
        /// </summary>
        public string CompanyFolderVirtualPath
        {
            get { return  "images"; }
        }

        /// <summary>
        /// Default ctor needs a request so we can figure out relative file paths
        /// </summary>
        /// <param name="path"></param>
        /// <param name="pathProvider"></param>
        public FileSynchronizer(string path, IPathProvider pathProvider)
        {
            var localPath = pathProvider.MapPath(path);
            CompanyFolderAbsolutePath = Path.Combine(localPath, CompanyFolderVirtualPath);
            log.Debug("Absolute path for company file sync is {CompanyFolderAbsolutePath}", CompanyFolderAbsolutePath);
        }


        /// <summary>
        /// Kick off the synchronization
        /// </summary>
        /// <param name="companyId">Which company is this for?</param>
        /// <param name="forceInitialDeletes">Nuke existing data before copying?</param>
        [Trace]
        public void SynchronizeCompanyFiles(decimal companyId, bool forceInitialDeletes = false)
        {
            log.Debug("Starting synchronization of company files for {CompanyId}", companyId);
            if (forceInitialDeletes)
            {
                var matchingFiles = Directory.GetFiles("", companyId + "*.*");
                foreach (var file in matchingFiles)
                {
                    try
                    {
                        File.Delete(file);
                    }
                    catch (Exception ex)
                    {
                         log.Warning(ex, "Failed to delete {FilePath}", file);   
                    }
                }
            }

            using (var context = new OracleContext())
            {
                // get the files that need synchronizing
                var files = context.EMS_COMPANY_FILES.Where(x => x.COMPANYID == companyId).ToList();
                foreach (var file in files)
                {
                    string fileName = "";
                    decimal fileId = file.FILEID;
                    int fileType = file.TYPEID.ToInt();
                    DateTime lastWriteDB = file.LASTMODDATETIME ?? DateTime.MinValue;
                    switch (fileType)
                    {
                        case 1:
                            // images
                            fileName = Path.Combine(CompanyFolderAbsolutePath,file.COMPANYID + "_" + file.FILENAME);
                            if (file.FILENAME.Trim().Length == 0) fileName = fileName + file.FILEID + ".png";
                            if (fileName.Substring(fileName.Length - 4, 4) != ".png") fileName = fileName + ".png";
                            break;
                        case 2:
                            // company css
                            fileName = Path.Combine(CompanyFolderAbsolutePath, file.COMPANYID + ".css");
                            break;
                        case 3:
                            // company logo
                            fileName = Path.Combine(CompanyFolderAbsolutePath, file.COMPANYID + ".png");
                            break;
                        case 4:
                            // broker logo
                            fileName = Path.Combine(CompanyFolderAbsolutePath, file.COMPANYID + ".png");
                            break;
                    }

                    // does it need an update?
                    DateTime lastWriteActual = File.GetLastWriteTime(fileName);
                    if (lastWriteActual != lastWriteDB)
                    {
                        // verify the write location exists
                        string fullpath = new FileInfo(fileName).Directory.FullName;
                        if (!Directory.Exists(fullpath)) Directory.CreateDirectory(fullpath);

                        // get the binary data
                        var updateInfo =
                            context.EMS_COMPANY_FILES.Where(x => x.COMPANYID == companyId && x.FILEID == fileId)
                                .Select(x => new
                                {
                                    typeid = x.TYPEID,
                                    data = x.EMS_COMPANY_FILE_DATA.DATA
                                }).ToList();
                        // write 'em
                        foreach (var item in updateInfo)
                        {
                            using (var ms = new MemoryStream(item.data))
                            {
                                ms.Position = 0;
                                if (item.typeid == 2)
                                {
                                    using (var sr = new StreamReader(ms))
                                    {
                                        File.WriteAllText(fileName, sr.ReadToEnd());
                                    }
                                }
                                else
                                {
                                    using(var image = Image.FromStream(ms))
                                    {
                                        image.Save(fileName, ImageFormat.Png);
                                    }
                                }
                                File.SetLastWriteTime(fileName, new DateTime(lastWriteDB.Ticks));
                            }
                        }
                    }

                }

            }

            log.Debug("Finished synchronization of company files for {CompanyId}", companyId);
        }
    }
}
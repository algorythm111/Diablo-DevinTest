using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using Serilog;
using Syncfusion.EJ2.SpellChecker;

namespace EM.Services.Helpers
{
    /// <summary>
    /// Helper methods for Syncfusion.
    /// </summary>
    public class SyncfusionHelper
    {
        private static readonly ILogger Logger = Log.Logger.ForContext<SyncfusionHelper>();

        /// <summary>
        /// Initialize Syncfusion's spell checker.
        /// </summary>
        public static void InitializeDictionaries()
        {
            string path = Path.Combine(AppDomain.CurrentDomain.GetData("DataDirectory").ToString(), "SpellCheck");
            string jsonFilePath = Path.Combine(path, "spellcheck.json");

            if (File.Exists(jsonFilePath))
            {
                string json = File.ReadAllText(jsonFilePath);
                List<DictionaryData> dictionaryDataList = JsonConvert.DeserializeObject<List<DictionaryData>>(json);
                List<DictionaryData> dictionaries = new List<DictionaryData>();
                string personalDictPath = null;

                foreach (DictionaryData spellCheck in dictionaryDataList)
                {
                    DictionaryData item = new DictionaryData(spellCheck.LanguadeID, Path.Combine(path, spellCheck.DictionaryPath), Path.Combine(path, spellCheck.AffixPath));
                    dictionaries.Add(item);
                    personalDictPath = Path.Combine(path, spellCheck.PersonalDictPath);
                }
                SpellChecker.InitializeDictionaries(dictionaries, personalDictPath, dictionaryCacheLimit: 3);
                Logger.Information("SpellChecker initialized with {Count} dictionary/ies", dictionaries.Count);
            }
            else
            {
                Logger.Warning("Spellcheck file not found: {FileName}", jsonFilePath);
            }
        }
    }
}
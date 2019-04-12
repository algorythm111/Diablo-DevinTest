using EM.BusinessLogic.Reports.Enums;
using log4net;
using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Diablo.Reports
{
    public class DsvReport
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(DsvReport));

        public DsvReport(string fileName, ReportResponseFormat reportResponseFormat)
        {
            ReportResponseFormat = reportResponseFormat;
            FileName = fileName;
            Delimiter = GetDelimiter(reportResponseFormat);
        }

        public ReportResponseFormat ReportResponseFormat { get; }
        public string FileName { get; }
        public string Delimiter { get; }

        public List<string[]> Lines
        {
            get
            {
                var lines = new List<string[]>();

                using (TextFieldParser parser = new TextFieldParser(FileName))
                {
                    parser.SetDelimiters(Delimiter);
                    while (!parser.EndOfData)
                        lines.Add(parser.ReadFields());
                }
                log.Debug($"Parsed {lines.Count} lines from file {FileName}");
                return lines;
            }
        }


        public DataTable DataTable
        {
            get
            {
                {
                    var dataTable = new DataTable();
                    var length = Lines.Max(x => x.Length);

                    foreach (var line in Lines)
                    {
                        if (dataTable.Columns.Count == 0)
                        {
                            if (line.Length == length)
                            {
                                // Process headers
                                if (dataTable.Columns.Count == 0)
                                {
                                    foreach (var field in line)
                                    {
                                        AddTableColumnPreventingDuplicates(dataTable, field);
                                    }
                                    continue;
                                }
                            }
                        }
                        else
                        {
                            // Process rows
                            var row = dataTable.NewRow();
                            for (int i = 0; i < line.Count(); i++)
                            {
                                row[i] = line[i];
                            }
                            dataTable.Rows.Add(row);
                        }
                    }
                    return dataTable;
                }
            }
        }

        public DataTable DataTableWithoutHeader(params string[] columnNames)
        {
            var dataTable = new DataTable();
            foreach (var field in columnNames)
            {
                AddTableColumnPreventingDuplicates(dataTable, field);
            }
            using (TextFieldParser parser = new TextFieldParser(FileName))
            {
                parser.SetDelimiters(Delimiter);
                while (!parser.EndOfData)
                {
                    string[] fields = parser.ReadFields();

                    // skip info on top or bottom
                    if (fields.Count() <= 1) continue;

                    // Process rows
                    var row = dataTable.NewRow();
                    for (int i = 0; i < fields.Count(); i++)
                    {
                        row[i] = fields[i];
                    }
                    dataTable.Rows.Add(row);
                }
            }
            return dataTable;
        }

        private static void AddTableColumnPreventingDuplicates(DataTable resultsTable, string columnName)
        {
            for (int i = 0; true; i++)
            {
                var name = i == 0 ? columnName : $"{columnName} ({i})";
                if (!resultsTable.Columns.Contains(name))
                {
                    resultsTable.Columns.Add(name);
                    break;
                }
            }
        }

        private static string GetDelimiter(ReportResponseFormat reportResponseFormat)
        {
            switch (reportResponseFormat)
            {
                case ReportResponseFormat.Csv: return ",";
                case ReportResponseFormat.Txt: return "\t";
                default: throw new ArgumentException();
            }
        }
    }
}

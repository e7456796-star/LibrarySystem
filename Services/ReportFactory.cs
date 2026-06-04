using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;

namespace LibrarySystem.Services
{
    public interface IReport
    {
        string FileExtension { get; }
        string Description { get; }
        void Generate(DataTable data, string filePath);
    }

    public class CsvReport : IReport
    {
        public string FileExtension => ".csv";
        public string Description => "CSV файл";

        public void Generate(DataTable data, string filePath)
        {
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                // Headers
                writer.WriteLine(string.Join(",", data.Columns.Cast<DataColumn>().Select(c => c.ColumnName)));

                // Data
                foreach (DataRow row in data.Rows)
                {
                    writer.WriteLine(string.Join(",", row.ItemArray.Select(item => item?.ToString() ?? "")));
                }
            }
        }
    }

    public static class ReportFactory
    {
        public static IReport CreateReport(string type)
        {
            return type.ToLower() switch
            {
                "csv" => new CsvReport(),
                _ => throw new ArgumentException($"Unknown report type: {type}")
            };
        }

        public static List<string> GetAvailableFormats()
        {
            return new List<string> { "CSV" };
        }
    }
}
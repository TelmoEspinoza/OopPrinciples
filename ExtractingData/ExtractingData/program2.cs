using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Globalization;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        string csvFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "chain_breaking_test_data.csv");
        string connectionString = @"Server=localhost;Database=TestCertDb;User Id=sa;Password=DB_Password;MultipleActiveResultSets=true;Encrypt=false";
        string tableName = "ChainBreakingTest";

        try
        {
            if (!File.Exists(csvFilePath))
                throw new FileNotFoundException($"CSV file not found at {csvFilePath}", csvFilePath);

            DataTable table = LoadCsvToDataTable(csvFilePath);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                using (SqlBulkCopy bulkCopy = new SqlBulkCopy(conn))
                {
                    bulkCopy.DestinationTableName = tableName;

                    // Map columns explicitly (recommended)
                    bulkCopy.ColumnMappings.Add("Sample_ID", "Sample_ID");
                    bulkCopy.ColumnMappings.Add("Chain_Length_mm", "Chain_Length_mm");
                    bulkCopy.ColumnMappings.Add("Material_Type", "Material_Type");
                    bulkCopy.ColumnMappings.Add("Load_Applied_kN", "Load_Applied_kN");
                    bulkCopy.ColumnMappings.Add("Break_Load_kN", "Break_Load_kN");
                    bulkCopy.ColumnMappings.Add("Elongation_mm", "Elongation_mm");
                    bulkCopy.ColumnMappings.Add("Failure_Mode", "Failure_Mode");

                    bulkCopy.WriteToServer(table);
                }
            }

            Console.WriteLine("Data successfully imported!");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }

    static DataTable LoadCsvToDataTable(string filePath)
    {
        DataTable dt = new DataTable();

        using (var reader = new StreamReader(filePath))
        {
            bool isHeader = true;

            while (!reader.EndOfStream)
            {
                string? line = reader.ReadLine();
                if (line == null)
                    break;

                var values = line.Split(',');

                if (isHeader)
                {
                    foreach (var header in values)
                    {
                        dt.Columns.Add(header);
                    }
                    isHeader = false;
                }
                else
                {
                    dt.Rows.Add(values);
                }
            }
        }

        return dt;
    }
}
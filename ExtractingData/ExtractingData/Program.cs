using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.IO;

namespace CSVImportScript
{
    class Program
    {
        static void ImportCsv(string[] args)
        {
            DataTable csvData = new DataTable();
            using (StreamReader sr = new StreamReader("chain_breaking_test_data.csv"))
            {
                string? headerLine = sr.ReadLine();
                if (headerLine == null)
                    return;

                string[] headers = headerLine.Split(',');
                foreach (string header in headers)
                {
                    csvData.Columns.Add(header);

                }
                while (!sr.EndOfStream)
                {
                    string? rowLine = sr.ReadLine();
                    if (rowLine == null)
                        break;

                    string[] rows = rowLine.Split(',');
                    DataRow dr = csvData.NewRow();
                    for (int i = 0; i < headers.Length; i++)
                    {
                        dr[i] = rows[i];
                    }
                    csvData.Rows.Add(dr);

                }
            }

            string connectionString = "Data Source = localhost;Database=TestCertDb;User Id=sa;Password=DB_Password;MultipleActiveResultSets=true;Encrypt=false";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                foreach (DataRow row in csvData.Rows)
                {
                    SqlCommand cmd = new SqlCommand("Insert into Results (Sample_ID,Chain_Length_mm,Material_Type,Load_Applied_kN,Break_Load_kN,Elongation_mm,Failure_Mode) VALUES (@Sample_ID,@Chain_Length_mm,@Material_Type,@Load_Applied_kN,@Break_Load_kN,@Elongation_mm,@Failure_Mode)", connection);
                    cmd.Parameters.AddWithValue("@Sample_ID", row["Sample_ID"]);
                    cmd.Parameters.AddWithValue("@Chain_Length_mm", row["Chain_Length_mm"]);
                    cmd.Parameters.AddWithValue("@Material_Type", row["Material_Type"]);
                    cmd.Parameters.AddWithValue("@Load_Applied_kN", row["Load_Applied_kN"]);
                    cmd.Parameters.AddWithValue("@Break_Load_kN", row["Break_Load_kN"]);
                    cmd.Parameters.AddWithValue("@Elongation_mm", row["Elongation_mm"]);
                    cmd.Parameters.AddWithValue("@Failure_Mode", row["Failure_Mode"]);


                    cmd.ExecuteNonQuery();

                }
            }
            Console.WriteLine("CSV data importe succesfully.!!");
        }

    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;


namespace ResidencialRentControl1.Data
{
    public static class DbInit
    {
        public static void Crear()
        {
            string master = @"Server=.\SQLEXPRESS;Database=master;Trusted_Connection=True;TrustServerCertificate=True;";
            using var con = new SqlConnection(master);
            con.Open();

            new SqlCommand(
            "IF DB_ID('RentasDB') IS NULL CREATE DATABASE RentasDB", con)
            .ExecuteNonQuery();
        }

        public static void Tabla()
        {
            using var con = new SqlConnection(Db.cs);
            con.Open();

            string sql = @"
IF OBJECT_ID('Rentas') IS NULL
CREATE TABLE Rentas(
Id INT IDENTITY PRIMARY KEY,
Inquilino VARCHAR(100),
Departamento VARCHAR(20),
Monto DECIMAL(10,2),
FechaVencimiento DATE,
FechaPago DATE NULL
)";

            new SqlCommand(sql, con).ExecuteNonQuery();
        }
    }
}

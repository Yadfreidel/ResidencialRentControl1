using Microsoft.Data.SqlClient;
using ResidencialRentControl1.Commands;
using ResidencialRentControl1.Data;
using ResidencialRentControl1.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResidencialRentControl1.ViewModels
{
    public class MainVM
    {
        public ObservableCollection<Renta> Lista { get; set; } = new();

        public RelayCommand GuardarCmd => new RelayCommand(_ => Guardar());

        public string Inquilino { get; set; }
        public string Departamento { get; set; }
        public decimal Monto { get; set; }
        public DateTime Vence { get; set; } = DateTime.Today;

        public void Guardar()
        {
            using var con = new SqlConnection(Db.cs);
            con.Open();

            var cmd = new SqlCommand(
            "INSERT INTO Rentas VALUES(@i,@d,@m,@f,NULL)", con);

            cmd.Parameters.AddWithValue("@i", Inquilino);
            cmd.Parameters.AddWithValue("@d", Departamento);
            cmd.Parameters.AddWithValue("@m", Monto);
            cmd.Parameters.AddWithValue("@f", Vence);

            cmd.ExecuteNonQuery();
            Cargar();
        }

        public void Cargar()
        {
            Lista.Clear();
            using var con = new SqlConnection(Db.cs);
            con.Open();

            var rd = new SqlCommand("SELECT * FROM Rentas", con).ExecuteReader();

            while (rd.Read())
            {
                Lista.Add(new Renta
                {
                    Id = (int)rd["Id"],
                    Inquilino = rd["Inquilino"].ToString(),
                    Departamento = rd["Departamento"].ToString(),
                    Monto = (decimal)rd["Monto"],
                    FechaVencimiento = (DateTime)rd["FechaVencimiento"],
                    FechaPago = rd["FechaPago"] as DateTime?
                });
            }
        }

        public MainVM() => Cargar();
    }
}

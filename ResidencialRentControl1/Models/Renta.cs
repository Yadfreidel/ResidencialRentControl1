using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResidencialRentControl1.Models
{
    public class Renta
    {
        public int Id { get; set; }
        public string Inquilino { get; set; }
        public string Departamento { get; set; }
        public decimal Monto { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public DateTime? FechaPago { get; set; }

        public int DiasAtraso
        {
            get
            {
                if (FechaPago != null) return 0;
                return (DateTime.Today - FechaVencimiento).Days;
            }
        }

        public string Estado
        {
            get
            {
                if (FechaPago != null) return "Pagado";
                if (DiasAtraso > 0) return "Vencido";
                return "Pendiente";
            }
        }
    }
}

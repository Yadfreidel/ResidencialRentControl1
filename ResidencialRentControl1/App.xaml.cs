using ResidencialRentControl1.Data;
using System.Configuration;
using System.Data;
using System.Windows;

namespace ResidencialRentControl1
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            DbInit.Crear();   // crea base de datos
            DbInit.Tabla();   // crea tabla

            base.OnStartup(e);
        }
    }

}

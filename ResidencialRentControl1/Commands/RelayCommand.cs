using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace ResidencialRentControl1.Commands
{
    public class RelayCommand : ICommand
    {
        private readonly Action<object> exec;

        public RelayCommand(Action<object> e) => exec = e;

        public bool CanExecute(object p) => true;
        public void Execute(object p) => exec(p);

        public event EventHandler CanExecuteChanged;
    }
}

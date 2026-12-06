using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATMConsole.Domain.Models
{
    public class Billete
    {
        public int Denominacion { get; set; }

        public int Cantidad { get; set; }

        public decimal ValorTotal => Denominacion * Cantidad;
    }
}

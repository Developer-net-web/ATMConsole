using ATMConsole.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATMConsole.Domain.Models
{
    public class Movimiento
    {
        public string Folio { get; set; } = string.Empty;

        public TipoMovimiento Tipo { get; set; }

        public decimal Importe { get; set; }

        public DateTime Fecha { get; set; }

        public decimal SaldoResultante { get; set; }

        public Dictionary<int, int> BilletesEntregados { get; set; } = new();
    }
}

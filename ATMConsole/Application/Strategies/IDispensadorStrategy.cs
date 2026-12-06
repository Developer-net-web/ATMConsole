using ATMConsole.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATMConsole.Application.Strategies
{
    public interface IDispensadorStrategy
    {
        Dictionary<int, int> CalcularBilletes(decimal importe, IReadOnlyCollection<Billete> inventario);
    }
}

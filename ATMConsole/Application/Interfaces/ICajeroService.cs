using ATMConsole.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATMConsole.Application.Interfaces
{
    public interface ICajeroService
    {
        decimal ConsultarSaldo();

        void Depositar(decimal importe);

        Dictionary<int, int> Retirar(decimal importe);

        List<Movimiento> ObtenerMovimientos();

        decimal ObtenerTotalRetirosDelDia();
    }
}

using ATMConsole.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATMConsole.Application.Strategies
{
    public class DispensadorEfectivoStrategy : IDispensadorStrategy
    {
        public Dictionary<int, int> CalcularBilletes(
            decimal importe,
            IReadOnlyCollection<Billete> inventario)
        {
            if (importe <= 0 || importe % 50 != 0)
                throw new InvalidOperationException(
                    "El importe debe ser positivo y múltiplo de 50.");

            var resultado = new Dictionary<int, int>();
            int restante = (int)importe;

            foreach (var billete in inventario.OrderByDescending(x => x.Denominacion))
            {
                int cantidad = Math.Min(
                    restante / billete.Denominacion,
                    billete.Cantidad);

                if (cantidad > 0)
                {
                    resultado.Add(billete.Denominacion, cantidad);
                    restante -= cantidad * billete.Denominacion;
                }
            }

            if (restante > 0)
                throw new InvalidOperationException(
                    "No hay suficientes billetes para entregar el importe solicitado.");

            return resultado;
        }
    }
}

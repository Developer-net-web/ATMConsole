using ATMConsole.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATMConsole.Application.Interfaces
{
    public interface IMovimientoRepository
    {
        List<Movimiento> ObtenerTodos();

        void GuardarTodos(List<Movimiento> movimientos);        
    }
}

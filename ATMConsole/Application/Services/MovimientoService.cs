using ATMConsole.Application.Interfaces;
using ATMConsole.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATMConsole.Application.Services
{
    public class MovimientoService
    {
        private readonly IMovimientoRepository _repository;

        public MovimientoService(IMovimientoRepository repository)
        {
            _repository = repository;
        }

        public List<Movimiento> ObtenerHistorial()
        {
            return _repository.ObtenerTodos()
                .OrderByDescending(x => x.Fecha)
                .ToList();
        }
    }
}

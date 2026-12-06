using ATMConsole.Application.Interfaces;
using ATMConsole.Application.Strategies;
using ATMConsole.Domain.Enums;
using ATMConsole.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATMConsole.Application.Services
{
    public class CajeroService : ICajeroService
    {
        private readonly Cuenta _cuenta;
        private readonly IMovimientoRepository _movimientoRepository;
        private readonly IDispensadorStrategy _dispensador;

        private readonly List<Billete> _inventario;

        private readonly decimal _limiteRetiroDiario = 6000m;

        public CajeroService(
            Cuenta cuenta,
            IMovimientoRepository movimientoRepository,
            IDispensadorStrategy dispensador,
            List<Billete> inventario)
        {
            _cuenta = cuenta;
            _movimientoRepository = movimientoRepository;
            _dispensador = dispensador;
            _inventario = inventario;
        }

        public decimal ConsultarSaldo()
        {
            return _cuenta.Saldo;
        }

        public void Depositar(decimal importe)
        {
            _cuenta.Depositar(importe);            

            RegistrarMovimiento(TipoMovimiento.Deposito, importe);
        }

        public Dictionary<int, int> Retirar(decimal importe)
        {
            ValidarLimiteRetiro(importe);

            var billetes = _dispensador.CalcularBilletes(
                importe,
                _inventario);

            _cuenta.Retirar(importe);

            ActualizarInventario(billetes);           
            
            RegistrarMovimiento(TipoMovimiento.Retiro, importe, billetes);

            return billetes;
        }

        public List<Movimiento> ObtenerMovimientos()
        {
            return _movimientoRepository.ObtenerTodos();
        }

        public decimal ObtenerTotalRetirosDelDia()
        {
            return ObtenerMovimientos()
                .Where(x =>
                    x.Tipo == TipoMovimiento.Retiro &&
                    x.Fecha.Date == DateTime.Today)
                .Sum(x => x.Importe);
        }

        private void ValidarLimiteRetiro(decimal importe)
        {
            if (importe <= 0)
                throw new InvalidOperationException(
                    "El importe debe ser mayor a cero.");

            decimal totalRetirado = ObtenerTotalRetirosDelDia();

            if (totalRetirado + importe > _limiteRetiroDiario)
                throw new InvalidOperationException(
                    "Se ha excedido el límite de retiro diario.");
        }

        private void ActualizarInventario(Dictionary<int, int> billetes)
        {
            foreach (var item in billetes)
            {
                var billete = _inventario.First(x =>
                    x.Denominacion == item.Key);

                billete.Cantidad -= item.Value;
            }
        }

        private void RegistrarMovimiento(
            TipoMovimiento tipo,
            decimal importe,
            Dictionary<int, int>? billetes = null)
        {
            var movimientos = _movimientoRepository.ObtenerTodos();

            movimientos.Add(new Movimiento
            {
                Folio = Guid.NewGuid().ToString("N")[..10].ToUpper(),
                Tipo = tipo,
                Importe = importe,
                Fecha = DateTime.Now,
                SaldoResultante = _cuenta.Saldo,
                BilletesEntregados = billetes ?? new Dictionary<int, int>()
            });

            _movimientoRepository.GuardarTodos(movimientos);
        }
    }
}

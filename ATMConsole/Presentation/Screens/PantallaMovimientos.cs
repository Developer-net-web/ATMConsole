using ATMConsole.Application.Services;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATMConsole.Presentation.Screens
{
    public class PantallaMovimientos
    {
        private readonly MovimientoService _movimientoService;

        public PantallaMovimientos(MovimientoService movimientoService)
        {
            _movimientoService = movimientoService;
        }

        public void Mostrar()
        {
            var movimientos = _movimientoService.ObtenerHistorial();

            var tabla = new Table()
                .Border(TableBorder.Rounded)
                .AddColumn("Folio")
                .AddColumn("Fecha")
                .AddColumn("Operación")
                .AddColumn("Importe")
                .AddColumn("Saldo");

            foreach (var movimiento in movimientos)
            {
                tabla.AddRow(
                    movimiento.Folio,
                    movimiento.Fecha.ToString("dd/MM/yyyy HH:mm"),
                    movimiento.Tipo.ToString(),
                    movimiento.Importe.ToString("C2"),
                    movimiento.SaldoResultante.ToString("C2"));
            }

            AnsiConsole.Write(
                new Panel(tabla)
                    .Header("[bold cyan]HISTORIAL DE MOVIMIENTOS[/]")
                    .BorderColor(Color.Blue));
        }
    }
}

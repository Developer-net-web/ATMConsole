using ATMConsole.Domain.Models;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATMConsole.Presentation.Screens
{
    public class PantallaComprobante
    {
        public void Mostrar(Movimiento movimiento)
        {
            var tabla = new Table()
                .Border(TableBorder.Rounded)
                .AddColumn("[cyan]Concepto[/]")
                .AddColumn("[white]Detalle[/]");

            tabla.AddRow("Folio", movimiento.Folio);
            tabla.AddRow("Operación", movimiento.Tipo.ToString());
            tabla.AddRow("Fecha", movimiento.Fecha.ToString("dd/MM/yyyy HH:mm:ss"));
            tabla.AddRow("Importe", movimiento.Importe.ToString("C2"));
            tabla.AddRow("Saldo", movimiento.SaldoResultante.ToString("C2"));

            if (movimiento.BilletesEntregados.Count > 0)
            {
                string billetes = string.Join(
                    ", ",
                    movimiento.BilletesEntregados.Select(
                        x => $"{x.Value} x ${x.Key}"));

                tabla.AddRow("Billetes", billetes);
            }

            AnsiConsole.Write(
                new Panel(tabla)
                    .Header("[bold green]COMPROBANTE DE OPERACIÓN[/]")
                    .BorderColor(Color.Green)
                    .Padding(1, 1));
        }
    }
}

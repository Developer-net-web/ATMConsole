using ATMConsole.Application.Interfaces;
using ATMConsole.Domain.Models;
using ATMConsole.Presentation.Helpers;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATMConsole.Presentation.Screens
{
    public class PantallaCuenta
    {
        private readonly Cuenta _cuenta;
        private readonly ICajeroService _cajeroService;
        private readonly IAutenticacionService _autenticacionService;
        private readonly PantallaComprobante _pantallaComprobante;

        public PantallaCuenta(Cuenta cuenta, ICajeroService cajeroService, IAutenticacionService autenticacionService, PantallaComprobante pantallaComprobante)
        {
            _cuenta = cuenta;
            _cajeroService = cajeroService;
            _autenticacionService = autenticacionService;
            _pantallaComprobante = pantallaComprobante;
        }

        public void MostrarResumen()
        {
            var tabla = new Table()
                .NoBorder()
                .AddColumn("Cuenta")
                .AddColumn("Saldo");

            tabla.AddRow(
                _cuenta.NumeroCuenta,
                $"[bold green]{_cajeroService.ConsultarSaldo():C2}[/]");

            AnsiConsole.Write(
                new Panel(tabla)
                    .Header("[bold cyan]INFORMACIÓN DE CUENTA[/]")
                    .BorderColor(Color.Blue));
        }

        public void Depositar()
        {
            decimal importe = ConsolaHelper.SolicitarImporte(
                "Importe a depositar:");

            if (!AnsiConsole.Confirm(
                $"¿Confirmas el depósito de {importe:C2}?"))
                return;

            try
            {
                _cajeroService.Depositar(importe);

                MostrarUltimoComprobante();
            }
            catch (Exception ex)
            {
                ConsolaHelper.MostrarMensaje(ex.Message, Color.Red);
            }
        }

        public void Retirar()
        {
            decimal importe = ConsolaHelper.SolicitarImporte(
                "Importe a retirar:");

            if (!AnsiConsole.Confirm(
                $"¿Confirmas el retiro de {importe:C2}?"))
                return;

            try
            {
                _cajeroService.Retirar(importe);

                MostrarUltimoComprobante();
            }
            catch (Exception ex)
            {
                ConsolaHelper.MostrarMensaje(ex.Message, Color.Red);
            }
        }

        public void CambiarNip()
        {
            string nipActual = ConsolaHelper.SolicitarTexto(
                "NIP actual:",
                secreto: true);

            string nipNuevo = ConsolaHelper.SolicitarTexto(
                "Nuevo NIP:",
                secreto: true);

            string confirmacion = ConsolaHelper.SolicitarTexto(
                "Confirma el nuevo NIP:",
                secreto: true);

            if (nipNuevo != confirmacion)
            {
                ConsolaHelper.MostrarMensaje(
                    "Los NIP no coinciden.",
                    Color.Red);

                return;
            }

            bool actualizado = _autenticacionService.CambiarNip(
                nipActual,
                nipNuevo);

            ConsolaHelper.MostrarMensaje(
                actualizado
                    ? "NIP actualizado correctamente."
                    : "No fue posible actualizar el NIP.",
                actualizado ? Color.Green : Color.Red);
        }

        private void MostrarUltimoComprobante()
        {
            var movimientos = _cajeroService.ObtenerMovimientos();

            var movimiento = movimientos
                .OrderByDescending(x => x.Fecha)
                .First();

            _pantallaComprobante.Mostrar(movimiento);
        }
    }
}

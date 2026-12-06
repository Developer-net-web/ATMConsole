using ATMConsole.Presentation.Helpers;
using ATMConsole.Presentation.Screens;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace ATMConsole.Presentation.Menus
{
    public class MenuPrincipal
    {
        private readonly PantallaCuenta _pantallaCuenta;
        private readonly PantallaMovimientos _pantallaMovimientos;
       
        public MenuPrincipal(PantallaCuenta pantallaCuenta, PantallaMovimientos pantallaMovimientos)
        {
            _pantallaCuenta = pantallaCuenta;
            _pantallaMovimientos = pantallaMovimientos;
        }

        public void Mostrar()
        {
            bool continuar = true;

            while (continuar)
            {
                ConsolaHelper.MostrarEncabezado("Menú principal");

                _pantallaCuenta.MostrarResumen();

                string opcion = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("[bold cyan]Selecciona una operación[/]")
                        .HighlightStyle(new Style(Color.Green))
                        .AddChoices(
                            "Consultar saldo",
                            "Retirar efectivo",
                            "Depositar efectivo",
                            "Movimientos",
                            "Cambiar NIP",
                            "Retirar tarjeta"));

                try
                {
                    switch (opcion)
                    {
                        case "Consultar saldo":
                            _pantallaCuenta.MostrarResumen();
                            break;

                        case "Retirar efectivo":
                            _pantallaCuenta.Retirar();
                            break;

                        case "Depositar efectivo":
                            _pantallaCuenta.Depositar();
                            break;

                        case "Movimientos":
                            _pantallaMovimientos.Mostrar();
                            break;

                        case "Cambiar NIP":
                            _pantallaCuenta.CambiarNip();
                            break;

                        case "Retirar tarjeta":
                            continuar = false;
                            ConsolaHelper.MostrarMensaje(
                                "Gracias por utilizar ATM BANK.",
                                Color.Green);
                            break;
                    }
                }
                catch (Exception ex)
                {
                    ConsolaHelper.MostrarMensaje(ex.Message, Color.Red);
                }

                if (continuar)
                    ConsolaHelper.Pausar();
            }
        }
    }
}

using ATMConsole.Application.Interfaces;
using ATMConsole.Presentation.Helpers;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATMConsole.Presentation.Screens
{
    public class PantallaLogin
    {
        private readonly IAutenticacionService _autenticacionService;

        public PantallaLogin(IAutenticacionService autenticacionService)
        {
            _autenticacionService = autenticacionService;
        }

        public bool IniciarSesion()
        {
            const int intentosMaximos = 3;

            for (int intento = 1; intento <= intentosMaximos; intento++)
            {
                ConsolaHelper.MostrarEncabezado("Acceso al cajero");

                string nip = ConsolaHelper.SolicitarTexto(
                    "Ingresa tu NIP:",
                    secreto: true);

                if (_autenticacionService.ValidarNip(nip))
                {
                    AnsiConsole.MarkupLine("\n[green]Acceso autorizado.[/]");
                    return true;
                }

                int restantes = intentosMaximos - intento;

                ConsolaHelper.MostrarMensaje(
                    restantes > 0
                        ? $"NIP incorrecto. Intentos restantes: {restantes}"
                        : "Has agotado tus intentos.",
                    Color.Red);

                if (restantes > 0)
                    ConsolaHelper.Pausar();
            }

            return false;
        }
    }
}

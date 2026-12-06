using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATMConsole.Presentation.Helpers
{
    public static class ConsolaHelper
    {
        public static void MostrarEncabezado(string titulo)
        {
            AnsiConsole.Clear();

            AnsiConsole.Write(
                new FigletText("ATM BANK")
                    .Centered()
                    .Color(Color.Blue));

            AnsiConsole.Write(
                new Rule($"[bold cyan]{titulo}[/]")
                    .Centered());

            AnsiConsole.WriteLine();
        }

        public static void MostrarMensaje(string mensaje, Color color)
        {
            AnsiConsole.MarkupLine(
                $"[{color.ToString().ToLowerInvariant()}]{Markup.Escape(mensaje)}[/]");
        }

        public static void Pausar()
        {
            AnsiConsole.MarkupLine("\n[grey]Presiona cualquier tecla para continuar...[/]");
            Console.ReadKey(true);
        }

        public static string SolicitarTexto(string mensaje, bool secreto = false)
        {
            var prompt = new TextPrompt<string>(mensaje)
                .AllowEmpty();

            if (secreto)
                prompt.Secret();

            return AnsiConsole.Prompt(prompt);
        }

        public static decimal SolicitarImporte(string mensaje)
        {
            while (true)
            {
                string entrada = AnsiConsole.Ask<string>(mensaje);

                if (decimal.TryParse(
                    entrada,
                    System.Globalization.NumberStyles.Number,
                    System.Globalization.CultureInfo.GetCultureInfo("es-MX"),
                    out decimal importe) && importe > 0)
                {
                    return importe;
                }

                MostrarMensaje(
                    "Ingresa un importe válido mayor a cero.",
                    Color.Red);
            }
        }
    }
}

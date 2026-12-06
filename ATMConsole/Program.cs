using ATMConsole.Application.Interfaces;
using ATMConsole.Application.Services;
using ATMConsole.Application.Strategies;
using ATMConsole.Domain.Enums;
using ATMConsole.Domain.Models;
using ATMConsole.Infrastructure.Persistence;
using ATMConsole.Infrastructure.Security;
using ATMConsole.Presentation.Menus;
using ATMConsole.Presentation.Screens;
using Microsoft.Extensions.DependencyInjection;
using System.Globalization;
using System.Text;

namespace ATMConsole;

public class Program
{
    private const decimal SaldoInicial = 5000m;

    public static void Main(string[] args)
    {
        try
        {
            ConfigurarConsola();            

            using var serviceProvider = ConfigurarServicios();

            IniciarAplicacion(serviceProvider);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nOcurrió un error al iniciar el cajero: {ex.Message}");
        }
    }
   
    private static void ConfigurarConsola()
    {
        Console.OutputEncoding = Encoding.UTF8;

        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.GetCultureInfo("es-MX");

        CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.GetCultureInfo("es-MX");
    }

    private static ServiceProvider ConfigurarServicios()
    {
        var services = new ServiceCollection();

        // Infrastructure
        services.AddSingleton<IMovimientoRepository, JsonMovimientoRepository>();

        services.AddSingleton<IConfiguracionSeguridadRepository, JsonConfiguracionSeguridadRepository>();

        services.AddSingleton<IPasswordHasher, PasswordHasher>();

        // Domain
        services.AddSingleton(sp =>
        {
            var repository = sp.GetRequiredService<IMovimientoRepository>();

            var movimientos = repository.ObtenerTodos();

            decimal saldo = SaldoInicial
                + movimientos
                    .Where(x => x.Tipo == TipoMovimiento.Deposito)
                    .Sum(x => x.Importe)
                - movimientos
                    .Where(x => x.Tipo == TipoMovimiento.Retiro)
                    .Sum(x => x.Importe);

            if (saldo < 0)
                throw new InvalidDataException("El historial contiene operaciones inconsistentes.");

            return new Cuenta("**** **** **** 4521", "CLIENTE DEMOSTRACIÓN", saldo);
        });

        services.AddSingleton(new List<Billete>
        {
            new() { Denominacion = 500, Cantidad = 20 },
            new() { Denominacion = 200, Cantidad = 30 },
            new() { Denominacion = 100, Cantidad = 30 },
            new() { Denominacion = 50, Cantidad = 40 }
        });

        // Application
        services.AddSingleton<IDispensadorStrategy, DispensadorEfectivoStrategy>();
        services.AddSingleton<ICajeroService, CajeroService>();
        services.AddSingleton<IAutenticacionService, AutenticacionService>();
        
        services.AddSingleton<MovimientoService>();

        // Presentation
        services.AddTransient<PantallaLogin>();
        services.AddTransient<PantallaCuenta>();
        services.AddTransient<PantallaMovimientos>();
        services.AddTransient<PantallaComprobante>();

        services.AddTransient<MenuPrincipal>();

        return services.BuildServiceProvider();
    }

    private static void IniciarAplicacion(ServiceProvider serviceProvider)
    {
        var pantallaLogin = serviceProvider.GetRequiredService<PantallaLogin>();

        if (!pantallaLogin.IniciarSesion())
        {
            Console.WriteLine("\nSesión finalizada.");

            return;
        }

        var menuPrincipal = serviceProvider.GetRequiredService<MenuPrincipal>();

        menuPrincipal.Mostrar();
    }
}
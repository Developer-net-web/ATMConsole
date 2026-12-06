using ATMConsole.Application.Interfaces;
using ATMConsole.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ATMConsole.Infrastructure.Persistence
{
    public class JsonConfiguracionSeguridadRepository : IConfiguracionSeguridadRepository
    {
        private readonly string _rutaArchivo;
        private readonly IPasswordHasher _passwordHasher;

        private readonly JsonSerializerOptions _opciones = new()
        {
            WriteIndented = true
        };

        public JsonConfiguracionSeguridadRepository(
            IPasswordHasher passwordHasher)
        {
            _passwordHasher = passwordHasher;

            string directorio = Path.Combine(
                AppContext.BaseDirectory,
                "Data");

            Directory.CreateDirectory(directorio);

            _rutaArchivo = Path.Combine(
                directorio,
                "seguridad.json");
        }

        public ConfiguracionSeguridad Obtener()
        {
            if (!File.Exists(_rutaArchivo))
            {
                var configuracionInicial = CrearConfiguracionInicial();

                Guardar(configuracionInicial);

                return configuracionInicial;
            }

            string json = File.ReadAllText(_rutaArchivo);

            var configuracion =
                JsonSerializer.Deserialize<ConfiguracionSeguridad>(
                    json,
                    _opciones);

            if (configuracion is null ||
                string.IsNullOrWhiteSpace(configuracion.Sal) ||
                string.IsNullOrWhiteSpace(configuracion.Hash))
            {
                throw new InvalidDataException(
                    "La configuración de seguridad no es válida.");
            }

            return configuracion;
        }

        public void Guardar(ConfiguracionSeguridad configuracion)
        {
            string json = JsonSerializer.Serialize(
                configuracion,
                _opciones);

            string archivoTemporal = _rutaArchivo + ".tmp";

            File.WriteAllText(archivoTemporal, json);

            File.Move(
                archivoTemporal,
                _rutaArchivo,
                overwrite: true);
        }

        private ConfiguracionSeguridad CrearConfiguracionInicial()
        {
            string nipInicial = "1234";

            string sal = Convert.ToBase64String(
                RandomNumberGenerator.GetBytes(16));

            string hash = _passwordHasher.GenerarHash(
                nipInicial,
                sal);

            return new ConfiguracionSeguridad
            {
                Sal = sal,
                Hash = hash
            };
        }
    }
}

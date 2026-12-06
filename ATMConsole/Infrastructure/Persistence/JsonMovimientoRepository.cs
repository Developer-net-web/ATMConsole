using ATMConsole.Application.Interfaces;
using ATMConsole.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ATMConsole.Infrastructure.Persistence
{    
    public class JsonMovimientoRepository : IMovimientoRepository
    {
        private readonly string _rutaArchivo;

        private readonly JsonSerializerOptions _opciones = new()
        {
            WriteIndented = true
        };

        public JsonMovimientoRepository()
        {
            string directorio = Path.Combine(
                AppContext.BaseDirectory,
                "Data");

            Directory.CreateDirectory(directorio);

            _rutaArchivo = Path.Combine(
                directorio,
                "movimientos.json");
        }

        public List<Movimiento> ObtenerTodos()
        {
            if (!File.Exists(_rutaArchivo))
                return new List<Movimiento>();

            string json = File.ReadAllText(_rutaArchivo);

            return JsonSerializer.Deserialize<List<Movimiento>>(
                json,
                _opciones) ?? new List<Movimiento>();
        }

        public void GuardarTodos(List<Movimiento> movimientos)
        {
            string json = JsonSerializer.Serialize(
                movimientos,
                _opciones);

            string archivoTemporal = _rutaArchivo + ".tmp";

            File.WriteAllText(archivoTemporal, json);

            File.Move(
                archivoTemporal,
                _rutaArchivo,
                overwrite: true);
        }
       
    }
}

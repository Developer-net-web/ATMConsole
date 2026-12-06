using ATMConsole.Application.Interfaces;
using ATMConsole.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATMConsole.Application.Services
{
    public class AutenticacionService : IAutenticacionService
    {
        private readonly IConfiguracionSeguridadRepository _repository;
        private readonly IPasswordHasher _passwordHasher;

        public AutenticacionService(IConfiguracionSeguridadRepository repository, IPasswordHasher passwordHasher)
        {
            _repository = repository;
            _passwordHasher = passwordHasher;
        }

        public bool ValidarNip(string nip)
        {
            var configuracion = _repository.Obtener();

            return _passwordHasher.VerificarHash(
                nip,
                configuracion.Sal,
                configuracion.Hash);
        }

        public bool CambiarNip(string nipActual, string nipNuevo)
        {
            if (!ValidarNip(nipActual))
                return false;

            if (string.IsNullOrWhiteSpace(nipNuevo) ||
                nipNuevo.Length != 4 ||
                !nipNuevo.All(char.IsDigit))
                return false;

            string sal = Convert.ToBase64String(
                System.Security.Cryptography.RandomNumberGenerator.GetBytes(16));

            string hash = _passwordHasher.GenerarHash(nipNuevo, sal);

            _repository.Guardar(new ConfiguracionSeguridad
            {
                Sal = sal,
                Hash = hash
            });

            return true;
        }
    }
}

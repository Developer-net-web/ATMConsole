using ATMConsole.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ATMConsole.Infrastructure.Security
{
    public class PasswordHasher : IPasswordHasher
    {
        private const int Iteraciones = 100_000;
        private const int LongitudHash = 32;

        public string GenerarHash(string valor, string sal)
        {
            byte[] saltBytes = Convert.FromBase64String(sal);

            byte[] hashBytes = Rfc2898DeriveBytes.Pbkdf2(
                valor,
                saltBytes,
                Iteraciones,
                HashAlgorithmName.SHA256,
                LongitudHash);

            return Convert.ToBase64String(hashBytes);
        }

        public bool VerificarHash(
            string valor,
            string sal,
            string hash)
        {
            try
            {
                string hashCalculado = GenerarHash(valor, sal);

                byte[] hashOriginal = Convert.FromBase64String(hash);
                byte[] hashNuevo = Convert.FromBase64String(hashCalculado);

                return CryptographicOperations.FixedTimeEquals(
                    hashOriginal,
                    hashNuevo);
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}

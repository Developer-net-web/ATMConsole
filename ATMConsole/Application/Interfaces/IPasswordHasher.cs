using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATMConsole.Application.Interfaces
{
    public interface IPasswordHasher
    {
        string GenerarHash(string valor, string sal);

        bool VerificarHash(string valor, string sal, string hash);
    }
}

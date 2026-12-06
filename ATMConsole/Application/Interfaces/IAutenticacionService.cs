using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATMConsole.Application.Interfaces
{
    public interface IAutenticacionService
    {
        bool ValidarNip(string nip);

        bool CambiarNip(string nipActual, string nipNuevo);
    }
}

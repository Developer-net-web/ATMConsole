using ATMConsole.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATMConsole.Application.Interfaces
{
    public interface IConfiguracionSeguridadRepository
    {
        ConfiguracionSeguridad Obtener();

        void Guardar(ConfiguracionSeguridad configuracion);
    }
}

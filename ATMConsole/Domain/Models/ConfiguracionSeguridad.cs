using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATMConsole.Domain.Models
{
    public class ConfiguracionSeguridad
    {
        public string Sal { get; set; } = string.Empty;

        public string Hash { get; set; } = string.Empty;
    }
}

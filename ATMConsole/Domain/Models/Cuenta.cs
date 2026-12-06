using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATMConsole.Domain.Models
{
    public class Cuenta
    {
        public string NumeroCuenta { get; private set; }

        public string Titular { get; private set; }

        public decimal Saldo { get; private set; }

        public Cuenta(
            string numeroCuenta,
            string titular,
            decimal saldoInicial)
        {
            if (saldoInicial < 0)
                throw new ArgumentException("El saldo inicial no puede ser negativo.");

            NumeroCuenta = numeroCuenta;
            Titular = titular;
            Saldo = saldoInicial;
        }

        public void Depositar(decimal importe)
        {
            if (importe <= 0)
                throw new InvalidOperationException(
                    "El importe debe ser mayor a cero.");

            Saldo += importe;
        }

        public void Retirar(decimal importe)
        {
            if (importe <= 0)
                throw new InvalidOperationException(
                    "El importe debe ser mayor a cero.");

            if (importe > Saldo)
                throw new InvalidOperationException(
                    "Saldo insuficiente.");

            Saldo -= importe;
        }
    }
}

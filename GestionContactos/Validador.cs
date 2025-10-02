using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionContactos
{
    public class Validador
    {
        public static bool ValidarTextoNoVacio(string texto)
        {
            return !string.IsNullOrWhiteSpace(texto);
        }

        public static bool ValidarEmail(string email)
        {
            // Validación básica de email
            return ValidarTextoNoVacio(email) && email.Contains("@") && email.Contains(".");
        }

        public static bool ValidarTelefono(string telefono)
        {
            // Validación básica: que no esté vacío y contenga solo números, guiones y espacios
            if (!ValidarTextoNoVacio(telefono))
                return false;

            foreach (char c in telefono)
            {
                if (!char.IsDigit(c) && c != '-' && c != ' ' && c != '(' && c != ')')
                    return false;
            }
            return true;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionContactos
{
    public class GestorContactos
    {
        private List<Contacto> contactos;

        public GestorContactos()
        {
            contactos = new List<Contacto>();
        }

        // Propiedad para obtener la cantidad de contactos
        public int CantidadContactos => contactos.Count;

        // Método para agregar un contacto
        public bool AgregarContacto(string nombre, string telefono, string email)
        {
            if (string.IsNullOrWhiteSpace(nombre) ||
                string.IsNullOrWhiteSpace(telefono) ||
                string.IsNullOrWhiteSpace(email))
            {
                return false;
            }

            contactos.Add(new Contacto(nombre, telefono, email));
            return true;
        }

        // Método para obtener todos los contactos
        public List<Contacto> ObtenerTodosLosContactos()
        {
            return new List<Contacto>(contactos);
        }

        // Método para buscar un contacto por nombre exacto
        public Contacto BuscarContactoExacto(string nombre)
        {
            return contactos.Find(c =>
                c.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));
        }

        // Método para buscar contactos similares
        public List<Contacto> BuscarContactosSimilares(string nombre)
        {
            return contactos.Where(c =>
                c.Nombre.Contains(nombre, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        // Método para eliminar un contacto
        public bool EliminarContacto(string nombre)
        {
            int eliminados = contactos.RemoveAll(c =>
                c.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));
            return eliminados > 0;
        }

        // Método para contar contactos que coinciden con un nombre
        public int ContarCoincidencias(string nombre)
        {
            return contactos.Count(c =>
                c.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));
        }

        // Método para obtener contactos con un nombre específico
        public List<Contacto> ObtenerContactosPorNombre(string nombre)
        {
            return contactos.Where(c =>
                c.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        // Métodos para estadísticas
        public int ContarContactosConEmail()
        {
            return contactos.Count(c => !string.IsNullOrWhiteSpace(c.Email));
        }

        public int ContarContactosConTelefono()
        {
            return contactos.Count(c => !string.IsNullOrWhiteSpace(c.Telefono));
        }

        public Dictionary<string, int> ObtenerNombresFreuentes(int top = 3)
        {
            return contactos
                .GroupBy(c => c.Nombre.Split(' ')[0])
                .OrderByDescending(g => g.Count())
                .Take(top)
                .ToDictionary(g => g.Key, g => g.Count());
        }
    }
}

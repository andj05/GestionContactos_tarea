using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionContactos
{
    public class InterfazUsuario
    {
        private GestorContactos gestor;

        public InterfazUsuario(GestorContactos gestor)
        {
            this.gestor = gestor;
        }

        public void MostrarMenu()
        {
            Console.Clear();
            Console.WriteLine("╔══════════════════════════════════════════════════╗");
            Console.WriteLine("║    SISTEMA DE GESTIÓN DE CONTACTOS              ║");
            Console.WriteLine("╚══════════════════════════════════════════════════╝");
            Console.WriteLine();
            Console.WriteLine("  1.  Agregar nuevo contacto");
            Console.WriteLine("  2.  Mostrar todos los contactos");
            Console.WriteLine("  3.  Buscar contacto por nombre");
            Console.WriteLine("  4.  Eliminar contacto");
            Console.WriteLine("  5.  Estadísticas");
            Console.WriteLine("  6.  Salir");
            Console.WriteLine();
            Console.Write("Seleccione una opción: ");
        }

        public void MostrarMensaje(string mensaje, TipoMensaje tipo = TipoMensaje.Info)
        {
            string icono = tipo switch
            {
                TipoMensaje.Exito => "✅",
                TipoMensaje.Error => "❌",
                TipoMensaje.Advertencia => "⚠️",
                TipoMensaje.Info => "💡",
                _ => ""
            };

            Console.WriteLine($"\n{icono} {mensaje}");
        }

        public void MostrarEncabezado(string titulo)
        {
            Console.Clear();
            Console.WriteLine("═══════════════════════════════════════");
            Console.WriteLine($"       {titulo.ToUpper()}");
            Console.WriteLine("═══════════════════════════════════════\n");
        }

        public void MostrarSeparador()
        {
            Console.WriteLine("───────────────────────────────────────────────────────────────────────────");
        }

        public void MostrarContacto(Contacto contacto, bool conEncabezado = false)
        {
            if (conEncabezado)
            {
                MostrarSeparador();
            }
            Console.WriteLine($"   Nombre:   {contacto.Nombre}");
            Console.WriteLine($"   Teléfono: {contacto.Telefono}");
            Console.WriteLine($"   Email:    {contacto.Email}");
            if (conEncabezado)
            {
                MostrarSeparador();
            }
        }

        public void MostrarListaContactos(List<Contacto> contactos)
        {
            for (int i = 0; i < contactos.Count; i++)
            {
                Console.WriteLine($"[{i + 1}] {contactos[i]}");
            }
        }

        public string LeerTexto(string mensaje)
        {
            Console.Write(mensaje);
            return Console.ReadLine();
        }

        public void EsperarTecla()
        {
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }
    }
}

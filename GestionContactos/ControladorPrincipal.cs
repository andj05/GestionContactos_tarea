using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionContactos
{
    public class ControladorPrincipal
    {
        private GestorContactos gestor;
        private InterfazUsuario interfaz;

        public ControladorPrincipal()
        {
            gestor = new GestorContactos();
            interfaz = new InterfazUsuario(gestor);
        }

        public void Ejecutar()
        {
            bool salir = false;

            while (!salir)
            {
                interfaz.MostrarMenu();
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        AgregarContacto();
                        break;
                    case "2":
                        MostrarTodosLosContactos();
                        break;
                    case "3":
                        BuscarContacto();
                        break;
                    case "4":
                        EliminarContacto();
                        break;
                    case "5":
                        MostrarEstadisticas();
                        break;
                    case "6":
                        salir = true;
                        Console.WriteLine("\n¡Gracias por usar el Sistema de Gestión de Contactos!");
                        break;
                    default:
                        interfaz.MostrarMensaje("Opción no válida. Por favor, intente nuevamente.", TipoMensaje.Error);
                        interfaz.EsperarTecla();
                        break;
                }

                if (!salir)
                {
                    interfaz.EsperarTecla();
                }
            }
        }

        private void AgregarContacto()
        {
            interfaz.MostrarEncabezado("AGREGAR NUEVO CONTACTO");

            string nombre = interfaz.LeerTexto("Nombre completo: ");
            if (!Validador.ValidarTextoNoVacio(nombre))
            {
                interfaz.MostrarMensaje("El nombre no puede estar vacío.", TipoMensaje.Error);
                return;
            }

            string telefono = interfaz.LeerTexto("Teléfono: ");
            if (!Validador.ValidarTelefono(telefono))
            {
                interfaz.MostrarMensaje("El teléfono no es válido.", TipoMensaje.Error);
                return;
            }

            string email = interfaz.LeerTexto("Email: ");
            if (!Validador.ValidarEmail(email))
            {
                interfaz.MostrarMensaje("El email no es válido.", TipoMensaje.Error);
                return;
            }

            bool agregado = gestor.AgregarContacto(nombre, telefono, email);

            if (agregado)
            {
                interfaz.MostrarMensaje("Contacto agregado exitosamente.", TipoMensaje.Exito);
            }
            else
            {
                interfaz.MostrarMensaje("Error al agregar el contacto.", TipoMensaje.Error);
            }
        }

        private void MostrarTodosLosContactos()
        {
            interfaz.MostrarEncabezado("LISTA DE CONTACTOS");

            if (gestor.CantidadContactos == 0)
            {
                Console.WriteLine("📭 La lista de contactos está vacía.");
                Console.WriteLine("   Utilice la opción 1 del menú para agregar contactos.");
                return;
            }

            Console.WriteLine($"Total de contactos: {gestor.CantidadContactos}\n");
            interfaz.MostrarSeparador();

            List<Contacto> contactos = gestor.ObtenerTodosLosContactos();
            interfaz.MostrarListaContactos(contactos);

            interfaz.MostrarSeparador();
        }

        private void BuscarContacto()
        {
            interfaz.MostrarEncabezado("BUSCAR CONTACTO");

            if (gestor.CantidadContactos == 0)
            {
                Console.WriteLine("📭 La lista de contactos está vacía.");
                Console.WriteLine("   No hay contactos para buscar.");
                return;
            }

            string nombreBuscado = interfaz.LeerTexto("Ingrese el nombre a buscar: ");

            if (!Validador.ValidarTextoNoVacio(nombreBuscado))
            {
                interfaz.MostrarMensaje("Debe ingresar un nombre para buscar.", TipoMensaje.Error);
                return;
            }

            Console.WriteLine();

            // Búsqueda exacta
            Contacto encontradoExacto = gestor.BuscarContactoExacto(nombreBuscado);

            if (encontradoExacto != null)
            {
                Console.WriteLine("✅ Contacto encontrado:");
                interfaz.MostrarContacto(encontradoExacto, true);
            }
            else
            {
                Console.WriteLine($"❌ No se encontró un contacto con el nombre exacto '{nombreBuscado}'.");
            }

            // Búsqueda de similares (excluyendo el exacto si existe)
            List<Contacto> similares = gestor.BuscarContactosSimilares(nombreBuscado)
                .Where(c => !c.Nombre.Equals(nombreBuscado, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (similares.Count > 0)
            {
                Console.WriteLine($"\n💡 Se encontraron {similares.Count} contacto(s) similar(es):");
                interfaz.MostrarSeparador();
                foreach (var contacto in similares)
                {
                    Console.WriteLine($"   • {contacto}");
                }
                interfaz.MostrarSeparador();
            }
            else if (encontradoExacto == null)
            {
                Console.WriteLine("   No se encontraron contactos similares.");
            }
        }

        private void EliminarContacto()
        {
            interfaz.MostrarEncabezado("ELIMINAR CONTACTO");

            if (gestor.CantidadContactos == 0)
            {
                Console.WriteLine("📭 La lista de contactos está vacía.");
                Console.WriteLine("   No hay contactos para eliminar.");
                return;
            }

            string nombreEliminar = interfaz.LeerTexto("Ingrese el nombre del contacto a eliminar: ");

            if (!Validador.ValidarTextoNoVacio(nombreEliminar))
            {
                interfaz.MostrarMensaje("Debe ingresar un nombre para eliminar.", TipoMensaje.Error);
                return;
            }

            // Verificar cuántos contactos coinciden
            int coincidencias = gestor.ContarCoincidencias(nombreEliminar);

            if (coincidencias == 0)
            {
                Console.WriteLine($"\n❌ No se encontró ningún contacto con el nombre '{nombreEliminar}'.");

                // Sugerir contactos similares
                List<Contacto> similares = gestor.BuscarContactosSimilares(nombreEliminar);
                if (similares.Count > 0)
                {
                    Console.WriteLine("\n💡 ¿Quizás se refería a alguno de estos?");
                    foreach (var contacto in similares)
                    {
                        Console.WriteLine($"   • {contacto.Nombre}");
                    }
                }
                return;
            }

            if (coincidencias == 1)
            {
                Contacto contactoAEliminar = gestor.BuscarContactoExacto(nombreEliminar);
                Console.WriteLine("\nContacto a eliminar:");
                interfaz.MostrarContacto(contactoAEliminar, true);

                string confirmacion = interfaz.LeerTexto("\n¿Está seguro de eliminar este contacto? (S/N): ");

                if (confirmacion?.ToUpper() == "S")
                {
                    bool eliminado = gestor.EliminarContacto(nombreEliminar);
                    if (eliminado)
                    {
                        interfaz.MostrarMensaje("Contacto eliminado exitosamente.", TipoMensaje.Exito);
                    }
                }
                else
                {
                    interfaz.MostrarMensaje("Operación cancelada.", TipoMensaje.Advertencia);
                }
            }
            else
            {
                List<Contacto> contactosCoincidentes = gestor.ObtenerContactosPorNombre(nombreEliminar);
                Console.WriteLine($"\n⚠️  Se encontraron {coincidencias} contactos con ese nombre:");
                interfaz.MostrarListaContactos(contactosCoincidentes);
                Console.WriteLine("\n💡 Para eliminar contactos específicos cuando hay duplicados,");
                Console.WriteLine("    se recomienda implementar selección por índice en una versión futura.");
            }
        }

        private void MostrarEstadisticas()
        {
            interfaz.MostrarEncabezado("ESTADÍSTICAS");

            if (gestor.CantidadContactos == 0)
            {
                Console.WriteLine("📭 No hay contactos registrados.");
                return;
            }

            Console.WriteLine($"📊 Total de contactos: {gestor.CantidadContactos}");
            Console.WriteLine($"📧 Contactos con email: {gestor.ContarContactosConEmail()}");
            Console.WriteLine($"📱 Contactos con teléfono: {gestor.ContarContactosConTelefono()}");

            var nombresFreuentes = gestor.ObtenerNombresFreuentes();

            if (nombresFreuentes.Count > 0)
            {
                Console.WriteLine("\n🏆 Nombres más frecuentes:");
                foreach (var par in nombresFreuentes)
                {
                    Console.WriteLine($"   • {par.Key}: {par.Value} contacto(s)");
                }
            }
        }
    }
}

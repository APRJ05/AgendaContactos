using System;
using System.Globalization; // CharUnicodeInfo, UnicodeCategory (para quitar tildes)
using System.Text;          // StringBuilder, NormalizationForm, Encoding

namespace AgendaContactos
{
    // Clase Contacto
    // Representa los datos de una persona en la agenda. Solo guarda información, no sabe nada de la lista.

    public class Contacto
    {
        public string Nombre { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }

        public Contacto(string nombre, string telefono, string correo)
        {
            Nombre = nombre;
            Telefono = telefono;
            Correo = correo;
        }

        // Devuelve el contacto en una sola línea con formato de tabla.
        public override string ToString()
        {
            return $"{Nombre,-20} {Telefono,-15} {Correo}";
        }
    }

    // Clase Nodo
    // Cada nodo guarda un contacto (el dato) y una referencia al siguiente nodo. Si Siguiente es null, es el último de la lista.
    public class Nodo
    {
        public Contacto Dato { get; set; }
        public Nodo Siguiente { get; set; }

        public Nodo(Contacto dato)
        {
            Dato = dato;
            Siguiente = null; // Al crearse, todavía no apunta a nadie.
        }
    }

    // Clase ListaEnlazadaAgenda
    // Lista simplemente enlazada: solo se recorre en un sentido, desde la cabeza hasta el último nodo.
    public class ListaEnlazadaAgenda
    {
        private Nodo cabeza;   // Primer nodo de la lista (null si está vacía).
        private int cantidad;  // Número de contactos guardados.

        public int Cantidad => cantidad;

        public ListaEnlazadaAgenda()
        {
            cabeza = null;
            cantidad = 0;
        }

        public bool EstaVacia()
        {
            return cabeza == null;
        }

        // Agregar un contacto al FINAL de la lista.
        // Complejidad: O(n), porque hay que recorrer hasta el último.
        public void AgregarAlFinal(Contacto contacto)
        {
            Nodo nuevo = new Nodo(contacto);

            // Caso 1: lista vacía -> el nuevo nodo pasa a ser la cabeza.
            if (cabeza == null)
            {
                cabeza = nuevo;
            }
            else
            {
                // Caso 2: avanzar hasta el nodo cuyo Siguiente es null.
                Nodo actual = cabeza;
                while (actual.Siguiente != null)
                {
                    actual = actual.Siguiente;
                }
                // Enlazar el último nodo con el nuevo.
                actual.Siguiente = nuevo;
            }

            cantidad++;
        }

        // Eliminar el primer contacto cuyo nombre coincida (sin distinguir mayúsculas/minúsculas).
        // Devuelve true si lo eliminó, false si no lo encontró.
        // Complejidad: O(n) en el peor caso.
        public bool EliminarPorNombre(string nombre)
        {
            if (cabeza == null)
            {
                return false; // Nada que eliminar.
            }

            // Caso 1: el contacto a eliminar está en la cabeza.
            // Basta con mover la cabeza al segundo nodo.
            if (SonIguales(cabeza.Dato.Nombre, nombre))
            {
                cabeza = cabeza.Siguiente;
                cantidad--;
                return true;
            }

            // Caso 2: buscarlo en el resto de la lista.
            // Se guarda el nodo ANTERIOR, porque es el que hay que
            // "re-enlazar" para saltarse el nodo eliminado.
            Nodo anterior = cabeza;
            Nodo actual = cabeza.Siguiente;

            while (actual != null)
            {
                if (SonIguales(actual.Dato.Nombre, nombre))
                {
                    // El anterior ahora apunta al que venía después del
                    // actual; el nodo actual queda desconectado y el
                    // recolector de basura de .NET libera su memoria.
                    anterior.Siguiente = actual.Siguiente;
                    cantidad--;
                    return true;
                }
                anterior = actual;
                actual = actual.Siguiente;
            }

            return false; // Se recorrió toda la lista sin encontrarlo.
        }

        // Mostrar todos los contactos, del primero al último. Complejidad: O(n).
        public void MostrarTodos()
        {
            if (cabeza == null)
            {
                Console.WriteLine("  La agenda está vacía.");
                return;
            }

            Console.WriteLine($"  #   {"Nombre",-20} {"Teléfono",-15} Correo");
            Console.WriteLine("  " + new string('-', 65));

            Nodo actual = cabeza;
            int posicion = 1;
            while (actual != null)
            {
                Console.WriteLine($"  {posicion,-3} {actual.Dato}");
                actual = actual.Siguiente;
                posicion++;
            }

            Console.WriteLine($"  Total de contactos: {cantidad}");
        }

        // Compara dos nombres ignorando mayúsculas y espacios extra.
        private bool SonIguales(string a, string b)
        {
            return string.Equals(Normalizar(a), Normalizar(b), StringComparison.OrdinalIgnoreCase);
        }

        private static string Normalizar(string texto)
        {
            string descompuesto = texto.Trim().Normalize(NormalizationForm.FormD);
            StringBuilder sb = new StringBuilder();
            bool espacioPrevio = false;
            foreach (char c in descompuesto)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark) continue;
                if (char.IsWhiteSpace(c))
                {
                    if (!espacioPrevio) sb.Append(' ');
                    espacioPrevio = true;
                    continue;
                }
                sb.Append(c);
                espacioPrevio = false;
            }
            return sb.ToString();
        }
    }

    // Menú de consola para usar la agenda.
    public class Program
    {
        
        public static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            ListaEnlazadaAgenda agenda = new ListaEnlazadaAgenda();

            // Contactos de ejemplo para no empezar con la lista vacía.
            agenda.AgregarAlFinal(new Contacto("Ana Martinez", "809-555-1234", "ana.martinez@gmail.com"));
            agenda.AgregarAlFinal(new Contacto("Carlos Perez", "829-555-9876", "carlos.perez@hotmail.com"));
            agenda.AgregarAlFinal(new Contacto("Laura Gomez", "849-555-4567", "laura.gomez@outlook.com"));

            int opcion;
            do
            {
                Console.WriteLine();
                Console.WriteLine("========== AGENDA DE CONTACTOS ==========");
                Console.WriteLine("1. Agregar contacto");
                Console.WriteLine("2. Eliminar contacto por nombre");
                Console.WriteLine("3. Mostrar todos los contactos");
                Console.WriteLine("4. Salir");
                Console.Write("Seleccione una opción: ");

                string entrada = Console.ReadLine();
                if (entrada == null) break; // Fin de la entrada.
                Console.WriteLine();

                if (!int.TryParse(entrada, out opcion))
                {
                    opcion = 0; // Fuerza el mensaje de opción inválida.
                }

                switch (opcion)
                {
                    case 1:
                        Console.Write("Nombre: ");
                        string nombre = LeerTextoObligatorio();
                        Console.Write("Teléfono: ");
                        string telefono = LeerTextoObligatorio();
                        Console.Write("Correo electrónico: ");
                        string correo = LeerTextoObligatorio();

                        agenda.AgregarAlFinal(new Contacto(nombre, telefono, correo));
                        Console.WriteLine($">> Contacto \"{nombre}\" agregado al final de la agenda.");
                        break;

                    case 2:
                        if (agenda.EstaVacia())
                        {
                            Console.WriteLine(">> La agenda está vacía, no hay nada que eliminar.");
                            break;
                        }
                        Console.Write("Nombre del contacto a eliminar: ");
                        string aEliminar = LeerTextoObligatorio();

                        if (agenda.EliminarPorNombre(aEliminar))
                            Console.WriteLine($">> Contacto \"{aEliminar}\" eliminado.");
                        else
                            Console.WriteLine($">> No se encontró ningún contacto llamado \"{aEliminar}\".");
                        break;

                    case 3:
                        Console.WriteLine("Lista de contactos:");
                        agenda.MostrarTodos();
                        break;

                    case 4:
                        Console.WriteLine("Saliendo de la agenda. ¡Hasta luego!");
                        break;

                    default:
                        Console.WriteLine(">> Opción no válida. Intente de nuevo.");
                        break;
                }
            } while (opcion != 4);
        }

        // Lee una línea y vuelve a pedirla si el usuario la deja vacía.
        private static string LeerTextoObligatorio()
        {
            string texto = Console.ReadLine();
            while (string.IsNullOrWhiteSpace(texto))
            {
                Console.Write("   Este campo no puede estar vacío. Intente de nuevo: ");
                texto = Console.ReadLine();
            }
            return texto.Trim();
        }
    }
}

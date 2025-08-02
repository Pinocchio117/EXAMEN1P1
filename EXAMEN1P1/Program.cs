using EXAMEN1P1.Base;
using EXAMEN1P1.Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EXAMEN1P1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Base.BaseDeDatos.CargarDatosCiudad();
            Base.BaseDeDatos.CargarDatosSuperHeroe();
            while (true)
            {
                Console.Clear();
                Console.Clear();
                Console.WriteLine("Bienvenido Al Sistema De SuperHeroes y Ciudades");
                Console.WriteLine("1. Registrar un nuevo SuperHeroe");
                Console.WriteLine("2. buscar un SuperHeroe PorID");
                Console.WriteLine("3. mostrar todos los SuperHeroes");
                Console.WriteLine("4. Actualizar la informacion de un SuperHeroe");
                Console.WriteLine("5. Borrar la informacion de un SuperHeroe");
                Console.WriteLine("6. AgregarCiudad");
                Console.WriteLine("7. Buscar Ciudad");
                Console.WriteLine("8. Mostar lista de Ciudades");
                Console.WriteLine("9. Actualizar la informacion de una Ciudad");
                Console.WriteLine("10. Borrar la informacion de una Ciudad");
                Console.WriteLine("11. Exit");
                Console.WriteLine();
                Console.WriteLine("=====================================================");
                Console.WriteLine("=====================================================");
                Console.Write("*************Seleccione una opción:******************");
                Console.WriteLine();
                string opcion = Console.ReadLine();
                switch (opcion)
                {
                    case "1":
                        AgregarSuperHeroe();
                        break;
                    case "2":
                        GetSuperHeroePorID();
                        break;
                    case "3":
                        ListarHeroe();
                        break;
                    case "4":
                        ActualizarInformacionSuperHeroe();
                        break;
                    case "5":
                        BorrarInformacionSuperHeroe();
                        break;
                    case "6":
                        AgregarCiudad();
                        break;
                    case "7":
                        BuscarCiudadPorID();
                        break;
                    case "8":
                        ListarCiudad();
                        break;
                    case "9":
                        ActualizarInformacionCiudad();
                        break;
                    case "10":
                        BorrarInformacionCiudad();
                        break;
                    case "11":
                        Console.WriteLine("Saliendo del sistema...");
                        return;
                    default:
                        Console.WriteLine("Opción no válida, por favor intente de nuevo.");
                        break;
                }

            }

        }

        private static void BorrarInformacionCiudad()
        {
            Console.Clear();
            Console.WriteLine("Ingrese el ID de la Ciudad que desea eliminar:");
            string id = Console.ReadLine();
            Ciudad ciudad = BaseDeDatos.BaseDeDatosCiudad.FirstOrDefault(c => c.GetId() == id);
            if (ciudad != null)
            {
                BaseDeDatos.BaseDeDatosCiudad.Remove(ciudad);
                BaseDeDatos.GuardarDatosCiudad();
                Console.WriteLine("Ciudad eliminada exitosamente.");
            }
            else
            {
                Console.WriteLine("No se encontró una Ciudad con ese ID.");
            }
        }

        private static void ActualizarInformacionCiudad()
        {
            Console.Clear();
            Console.WriteLine("Ingrese el ID de la Ciudad que desea actualizar:");
            string id = Console.ReadLine();
            Ciudad ciudad = BaseDeDatos.BaseDeDatosCiudad.FirstOrDefault(c => c.GetId() == id);
            if (ciudad == null)
            {
                Console.WriteLine("No se encontró una Ciudad con ese ID.");

            }
            else
            {
                Console.WriteLine("Ingrese el nuevo héroe insignia:");
                string nuevoHeroeInsignia = Console.ReadLine();
                ciudad.ActualizarHeroeInsignia(nuevoHeroeInsignia);
                BaseDeDatos.GuardarDatosCiudad();
                Console.WriteLine("Información de la Ciudad actualizada exitosamente.");
            }
        }

        private static void ListarCiudad()
        {
            Console.Clear();
            Console.WriteLine("Lista de Ciudades:");
            Base.BaseDeDatos.listarCiudad();
            
        }

        private static void BuscarCiudadPorID()
        {
            Console.Clear();
            Console.WriteLine("Ingrese el ID de la Ciudad que desea buscar:");
            string id = Console.ReadLine();
            Ciudad ciudad = BaseDeDatos.BaseDeDatosCiudad.FirstOrDefault(c => c.GetId() == id);
            if (ciudad != null)
            {
                Console.WriteLine("Ciudad encontrada:");
                ciudad.Imprimir();
            }
            else
            {
                Console.WriteLine("No se encontró una Ciudad con ese ID.");
            }
        }

        private static void AgregarCiudad()
        {
            Console.Clear();
            Console.WriteLine("Ingrese los datos de la Ciudad:");
            Console.Write("apodo: ");
            string apodo = Console.ReadLine();
            Console.WriteLine("Pais");
            string pais = Console.ReadLine();
            Console.WriteLine("Continente");
            string continente = Console.ReadLine();
            Console.WriteLine("Poblacion");
            string poblacion = Console.ReadLine();
            Console.WriteLine("Heroe Insignea");
            string heroeInsignea = Console.ReadLine();
            Console.WriteLine("Villano Insignia");
            string villanoInsignia = Console.ReadLine();
            Ciudad objCiudad = new Ciudad(0, apodo, pais, continente, poblacion, heroeInsignea, villanoInsignia);
            BaseDeDatos.GuardarDatosCiudad();

        }

        private static void BorrarInformacionSuperHeroe()
        {
            Console.Clear();
            Console.WriteLine("Ingrese el ID del SuperHéroe que desea eliminar:");
            string id = Console.ReadLine();
            SuperHeroe superHeroe = BaseDeDatos.GetIdB(id);
            if (superHeroe != null)
            {
                BaseDeDatos.BaseDatosSuperHeroe.Remove(superHeroe);
                BaseDeDatos.GuardarDatosSuperHeroe();
                Console.WriteLine("SuperHéroe eliminado exitosamente.");
            }
            else
            {
                Console.WriteLine("No se encontró un SuperHéroe con ese ID.");
            }
        }

        private static void ActualizarInformacionSuperHeroe()
        {
            Console.Clear();
            Console.WriteLine("Ingrese el ID del SuperHéroe que desea actualizar:");
            string id = Console.ReadLine();
            SuperHeroe objSuperHeroeCosultado = BaseDeDatos.GetIdB(id);
            if (objSuperHeroeCosultado != null)
            {
                Console.WriteLine("Ingrese la nueva debilidad:");
                string nuevaDebilidad = Console.ReadLine();
                objSuperHeroeCosultado.ActualizarDebilidad(nuevaDebilidad);
                BaseDeDatos.GuardarDatosSuperHeroe();
                Console.WriteLine("Información del SuperHéroe actualizada exitosamente.");
            }
            else
            {
                Console.WriteLine("No se encontró un SuperHéroe con ese ID.");
            }
        }

        private static void ListarHeroe()
        {
            Console.Clear();
            Console.WriteLine("Lista de SuperHéroes:");
            BaseDeDatos.ListarHeroe();
            Console.ReadLine();

        }


        public static void GetSuperHeroePorID()
        {
            Console.Clear();
            Console.WriteLine("Ingrese el ID del SuperHéroe que desea buscar:");
            string id = Console.ReadLine();
            SuperHeroe objsuperHeroe = BaseDeDatos.GetIdB(id);
            if (objsuperHeroe != null)
            {
                Console.WriteLine("SuperHéroe encontrado:");
                objsuperHeroe.imprimir();
            }
            else
            {
                Console.WriteLine("No se encontró un SuperHéroe con ese ID.");
            }
        }

        internal static void AgregarSuperHeroe()
        {
            Console.Clear();
            Console.WriteLine("Ingrese los datos del SuperHéroe:");
            Console.Write("Alias: ");
            string alias = Console.ReadLine();
            Console.Write("Identidad Civil: ");
            string identidadCivil = Console.ReadLine();
            Console.Write("Poderes: ");
            string poderes = Console.ReadLine();
            Console.Write("Debilidades: ");
            string debilidades = Console.ReadLine();
            Console.Write("Habilidades: ");
            string habilidades = Console.ReadLine();
            Console.Write("Mutaciones: ");
            string mutaciones = Console.ReadLine();
            Console.Write("Raza: ");
            string raza = Console.ReadLine();
            SuperHeroe objSuperHeroe = new SuperHeroe(0, alias, identidadCivil, poderes, debilidades, habilidades, mutaciones, raza);
            BaseDeDatos.GuardarDatosSuperHeroe();
            Console.WriteLine("Heroe creado exitosamente.");
            Console.ReadKey();


        }


    }   
}

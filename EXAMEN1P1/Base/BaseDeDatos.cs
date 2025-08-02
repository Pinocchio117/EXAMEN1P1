using EXAMEN1P1.Clases;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;

namespace EXAMEN1P1.Base
{
    public class BaseDeDatos
    {
        public static List<Ciudad> BaseDeDatosCiudad = new List<Ciudad>();
        private static string NombreBaseDeDatosCiudad = "BaseDeDatosCiudad.dat";

        public static void GuardarDatosCiudad()
        {
            BinaryFormatter bf = new BinaryFormatter();
            FileStream ArchivoUsuario = new FileStream(NombreBaseDeDatosCiudad, FileMode.Create);
            bf.Serialize(ArchivoUsuario, NombreBaseDeDatosCiudad);
            ArchivoUsuario.Close();
        }
        public static void CargarDatosCiudad()
        {
            if (File.Exists(NombreBaseDeDatosCiudad))
            {
                BinaryFormatter bf = new BinaryFormatter();
                FileStream ArchivoUsuario = new FileStream(NombreBaseDeDatosCiudad, FileMode.Open);
                BaseDeDatosCiudad = (List<Ciudad>)bf.Deserialize(ArchivoUsuario);
                ArchivoUsuario.Close();
            }
        }
        public static List<SuperHeroe> BaseDatosSuperHeroe = new List<SuperHeroe>();
        private static string NombreBaseDeDatosSuperHeroe = "BaseDeDatosSuperHeroe.dat";

        public static void GuardarDatosSuperHeroe()
        {
            BinaryFormatter bf = new BinaryFormatter();
            FileStream ArchivoUsuario = new FileStream(NombreBaseDeDatosSuperHeroe, FileMode.Create);
            bf.Serialize(ArchivoUsuario, BaseDatosSuperHeroe);
            ArchivoUsuario.Close();
        }
        public static void CargarDatosSuperHeroe()
        {
            if (File.Exists(NombreBaseDeDatosSuperHeroe))
            {
                BinaryFormatter bf = new BinaryFormatter();
                FileStream ArchivoUsuario = new FileStream(NombreBaseDeDatosSuperHeroe, FileMode.Open);
                BaseDatosSuperHeroe = (List<SuperHeroe>)bf.Deserialize(ArchivoUsuario);
                ArchivoUsuario.Close();
            }
        }
        public static void ListarHeroe()
        {
            foreach (var item in BaseDatosSuperHeroe)
            {
                item.imprimir();
                Console.WriteLine("-------------------------------");
            }

        }
        public static void listarCiudad()
        {
            foreach (var item in BaseDeDatosCiudad)
            {
                item.Imprimir();
                Console.WriteLine("-------------------------------");
            }
        }
        public static SuperHeroe GetIdB(string id)
        {
            return BaseDatosSuperHeroe.FirstOrDefault(h => h.getid() == id);

        }


    }
}

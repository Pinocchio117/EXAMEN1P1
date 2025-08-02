using EXAMEN1P1.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EXAMEN1P1.Clases
{
    [Serializable]
    public class SuperHeroe
    {
        private int id;
        private string Alias;
        private string IdentidadCivil;
        private string Poderes;
        private string Debilidades;
        private string Habilidades;
        private string Mutaciones;
        private string raza;

        public SuperHeroe(int id, string alias, string identidadCivil, string poderes, string debilidades, string habilidades, string mutaciones, string raza)
        {
            int secuencialGenerado = BaseDeDatos.BaseDatosSuperHeroe.Count() + 1;
            this.id = secuencialGenerado;

            Alias = alias;
            IdentidadCivil = identidadCivil;
            Poderes = poderes;
            Debilidades = debilidades;
            Habilidades = habilidades;
            Mutaciones = mutaciones;
            this.raza = raza;
            BaseDeDatos.BaseDatosSuperHeroe.Add(this);

        }
        public void imprimir()
        {
            Console.WriteLine("ID: " + id);
            Console.WriteLine("Alias: " + Alias);
            Console.WriteLine("Identidad Civil: " + IdentidadCivil);
            Console.WriteLine("Poderes: " + Poderes);
            Console.WriteLine("Debilidades: " + Debilidades);
            Console.WriteLine("Habilidades: " + Habilidades);
            Console.WriteLine("Mutaciones: " + Mutaciones);
            Console.WriteLine("Raza: " + raza);


        }
        public string getid()
        {
            return id.ToString();
        }

        public void ActualizarDebilidad(string NuevaDebilidad)
        {
            this.Debilidades = NuevaDebilidad;


        }
        public void getidB()
        {
            Console.WriteLine("ID: " + id);

        }



    }
}

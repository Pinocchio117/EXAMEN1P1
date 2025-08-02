using EXAMEN1P1.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EXAMEN1P1.Clases
{
    [Serializable]
    public class Ciudad
    {
        private int id;
        private string apodo;
        private string pais;
        private string continente;
        private string poblacion;
        private string HeroeInsignea;
        private string VillanoInsignia;

        public Ciudad(int id, string apodo, string pais, string continente, string poblacion, string heroeInsignea, string villanoInsignia)
        {
            int secuencialGenerado = BaseDeDatos.BaseDeDatosCiudad.Count() + 1;

            this.id = secuencialGenerado;


            this.apodo = apodo;
            this.pais = pais;
            this.continente = continente;
            this.poblacion = poblacion;
            HeroeInsignea = heroeInsignea;
            VillanoInsignia = villanoInsignia;
            BaseDeDatos.BaseDeDatosCiudad.Add(this);
        }

        public void Imprimir()
        {
            Console.WriteLine("ID: " + id);
            Console.WriteLine("apodo: " + apodo);
            Console.WriteLine("País: " + pais);
            Console.WriteLine("Continente: " + continente);
            Console.WriteLine("Población: " + poblacion);
            Console.WriteLine("Héroe Insignia: " + HeroeInsignea);
            Console.WriteLine("Villano Insignia: " + VillanoInsignia);
        }
        public string GetId()
        {
            return id.ToString();
        }
        public void ActualizarHeroeInsignia(string nuevoHeroeInsignia)
        {
            this.HeroeInsignea = nuevoHeroeInsignia;
        }


    }
}

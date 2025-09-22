using CIudadesLibrary.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace CIudadesLibrary.Dao
{
    public class CiudadDao
    {
        private Ciudad[] listado = new Ciudad[10];
        private int pos = 0;

        public void AgregarCiudad(Ciudad ciudad)
        {
            try
            {
                listado[pos] = ciudad;
                pos++;

            }

            catch(IndexOutOfRangeException ex)

            {
                Console.WriteLine("No se pueden agregar más de 10 ciudades");

            }
        }

        public Ciudad[] MostrarCiudad()
        {
            return listado;
        }
    }
}

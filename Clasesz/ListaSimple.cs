using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clasesz
{
    internal class ListaSimple
    { //datos que vamos a guardar
        public Vertice primero = null;

        public void Insertar(Ciudad d)
        {
            //1.Crear un nuevo nuevo
            Vertice nuevo = new Vertice();
            nuevo.dato = d;

            if (primero == null)
            {
                primero = nuevo;
            }
            else
            {
                //ubicar al ultimo
                Vertice temp = primero;

                while (temp.sig != null)
                {
                    temp = temp.sig;
                }
                //temp es el ultimo elemento
                temp.sig = nuevo;
            }
        }

        public void Mostrar()
        {
            Vertice temp = primero;

            while (temp != null)
            {
                Console.WriteLine(temp.dato);
                temp = temp.sig;
            }
        }
       
      
    }
}


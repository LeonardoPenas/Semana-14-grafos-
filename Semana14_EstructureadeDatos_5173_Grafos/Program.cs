using Clasesz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana14_EstructureadeDatos_5173_Grafos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Grafo g = new Grafo(3);
            g.GenerarMatriz();
            g.MostrarMatriz();


        }
    }
}

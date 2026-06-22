using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Clasesz
{
    public class Grafo
    {
        //1.Lista Vertices
        //2.Matriz Ady
        //3.Crear Grafo
        //4.Recorres Grafo
        ListaSimple l_vertices = new ListaSimple();
        int[,] ma;

        public Grafo(int canditad)
        {
            for (int i = 0; i < canditad; i++)
            {
                Ciudad c = new Ciudad();
                Console.WriteLine("Ingrese nombre de la ciudad: ");
                c.nombre = Console.ReadLine();
                Console.Write("Tipo de clima: ");
                c.clima = Console.ReadLine();
                Console.Write("TEMPERATURA: ");
                c.temperatura = float.Parse(Console.ReadLine());

                l_vertices.Insertar(c);
            }
            ma = new int[canditad, canditad];
        }
        public Vertice GetInicio()
        {
            return;
        }
        public void GenerarMatriz()
        {
            Random r = new Random();
            for (int i = 0; i < ma.GetLength(0); i++)

            {
                for (int j = 0; j < ma.GetLength(1); j++)
                {
                    ma[i, j] = r.Next(0, 2);
                }
            }
        }
        public void MostrarMatriz()
        {
            for (int i = 0; i < ma.GetLength(0); i++)
            {
                for (int j = 0; +j < ma.GetLength(1); i++)
                {
                    Console.Write(ma[i, j] + "/t");
                }
                Console.WriteLine();
            }

        }
        public void CrearGrafo()
        {
            {
                Vertice temp_i = l_vertices.primero;
                for (int i = 0; i < ma.GetLength(0); i++)
                {
                    Vertice temp_j = l_vertices.primero;
                    for (int j = 0; +j < ma.GetLength(1); j++)
                    {
                        //i,j
                        //temp_i,temp_j
                        if (ma[i, j] == 1)
                        {
                            // unir temp_j = temp_j.sig;
                            // temp_i.arista1 = temp_j;
                            if (temp_i.arista1 == null) temp_i.arista1 = temp_j;
                            else if (temp_i.arista2 == null) temp_i.arista2 = temp_j;
                            else if (temp_i.arista3 == null) temp_i.arista3 = temp_j;
                            else if (temp_i.arista4 == null) temp_i.arista4 = temp_j;
                            else if (temp_i.arista5 == null) temp_i.arista5 = temp_j;
                        }
                        temp_j = temp_j.sig;


                    }
                    temp_i = temp_i.sig;
                }

            }
        }

        public void Recorreer(Vertice v)
        {
            Console.WriteLine("------------------------------");
            Console.Write("Vertice Actual: \n" + v.dato );
            Console.WriteLine("-----------------------------");
            Console.WriteLine("Viajes disponibles: ");
            if(v.arista1 != null) Console.WriteLine("1. "+v.dato);
            if (v.arista1 != null) Console.WriteLine("2. " + v.dato);
            if (v.arista1 != null) Console.WriteLine("3. " + v.dato);
            if (v.arista1 != null) Console.WriteLine("4. " + v.dato);
            if (v.arista1 != null) Console.WriteLine("5. " + v.dato);
            Console.WriteLine("Ingrese una alternativa: ");
            int op = int.Parse(Console.ReadLine());

            switch (op)
            {
                case 1:
                    Recorreer(v.arista1);
                    break;
                case 2:
                    Recorreer(v.arista2);
                    break;
                case 3:
                    Recorreer(v.arista3);
                    break;
                case 4:
                    Recorreer(v.arista4);
                    break;
                case 5:
                    Recorreer(v.arista5);
                    break;
                default:
                    break;
            }
        }
    }


    
}

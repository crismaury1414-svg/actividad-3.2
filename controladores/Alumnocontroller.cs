using actividad_3._2.entidades;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace actividad_3._2.controladores
{
    internal class Alumnocontroller
    {
        // Arreglo 
        private Alumno[] alumnos = new Alumno[100];
        private int cont = 0;

        // listar todos los alumnos
        public Alumno[] Listartodo() { return alumnos; }

        // Registrar alumnos 
        public void Registrar(Alumno alumno) {
            {
                alumnos[cont] = alumno;
                cont++;
            }
    }
       // Eliminar alumnos del arreglo
        public void Eliminar(String codigo)
        { 
        int posicion = Array .FindIndex(alumnos, alumno => alumno.Codigo == codigo);

            // Logica de eliminacion
            for (int i = 0; i < cont; i++)
            {
                if (i >= posicion)
                {
                    alumnos[i] = alumnos[i + 1];
                }
            }
            cont--;
       
        }

        // Metodo comparacion
        public class MetodoComparacion : IComparer
        {

            int IComparer.Compare(object x, object y)
            {
                if (((Alumno)x).pronedio < ((Alumno)y).pronedio) return -1; // ordenar de forma ascendente
                else if (((Alumno)x).pronedio == ((Alumno)y).pronedio) return 0;
                else return 1;

            }

        }    

        // ordenar alumnos segun su promedio
        public Alumno[] Ordenar()
        {
            Array.Sort (alumnos,0,cont, new MetodoComparacion());
            return alumnos;
        }



        // Buscar alumno segun su codigo
        public Alumno[] Buscarporcodigo(String codigo) {
            return Array.FindAll(alumnos, alumno => alumno != null && alumno.Codigo.Contains(codigo));


        }

        

    }
}




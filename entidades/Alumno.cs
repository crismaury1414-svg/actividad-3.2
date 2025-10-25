using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace actividad_3._2.entidades
{
    internal class Alumno
    {
        // Constructor
        public Alumno() { }

        // proiedades automaticas de los atributos
        public String Codigo { get; set; }
        public String Nombre { get; set; }

        public double pronedio { get; set; }
    }
}

using actividad_3._2.entidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Contracts;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace actividad_3._2
{
    public partial class Form1 : Form
    {
        // Llamar al controlador
        private AlumnoController alumnoControler = new AlumnoController();
        private string Codigo;

        public string Nombre { get; private set; }

        private double Promedio;

        public Form1()
        {
            InitializeComponent();
        }

        // Mostrar 
        private void MostrarAlumnos(Alumno[] alumno)
        {
            dgAlumnos.DataSource = null;
            dgAlumnos.DataSource = alumno;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            MostrarAlumnos(alumnoController.Ordenar());

        }




        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            //validar campos de entrada
            if (tbcodigo.Text == "" || tbNombre.Text == "" || tbPromedio.Text == "")
            {
                MessageBox.Show("Ingrese todos los campos")
                    ; return;
            }

            //crear el alumno
            Alumno alumno = new Alumno();
            {
                Codigo = tbcodigo.Text;
                Nombre = tbNombre.Text;
                Promedio = double.Parse(tbPromedio.Text);

            }
            ;

            // Registrar alumno en el arreglo
            alumnoController.Registrar(alumno);

            // mostrar los alumnos
            MostrarAlumnos(alumnoController.Listartodo());

            Limpiarcampos();

        }

        private void Mostraralumnos(object value)
        {
            throw new NotImplementedException();
        }

        public void Limpiarcampos()
        {
            tbcodigo.Clear();
            tbNombre.Clear();
            tbPromedio.Clear();
            tbtBuscar.Clear();
        }

        private class AlumnoController
        {
            public AlumnoController()
            {
            }

            internal static Alumno[] Listartodo()
            {
                throw new NotImplementedException();
            }

            internal static Alumno[] ListarTodo()
            {
                throw new NotImplementedException();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgAlumnos.SelectedRows.Count > 0)
            {
                MessageBox.Show("seleccione un registro para eliminar");
                return;
            }

            // Obtener el codigo
            string codigo = dgAlumnos.SelectedRows[0].Cells[0].Value.ToString();

            // Eliminar la fila seleccionada
            object value = alumnoController.Eliminar(codigo);

            // mostrar 
            MostrarAlumnos(AlumnoController.ListarTodo());
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {

            // Validar Campo
            if (tbtBuscar.Text == "")
            {
                MessageBox.Show("Ingrese el codigo a buscar ");
                return;
            }

            // Obtener el codigo
            string codigo = tbtBuscar.Text;

            //Mostrar los alumnos de la busqueda
            MostrarAlumnos(alumnoController.BuscarPorCodigo(codigo));
        }
    }

    internal class alumnoController
    {
        internal static Alumno[] BuscarPorCodigo(string codigo)
        {
            throw new NotImplementedException();
        }

        internal static object Eliminar(string codigo)
        {
            throw new NotImplementedException();
        }

        internal static Alumno[] Listartodo()
        {
            throw new NotImplementedException();
        }

        internal static Alumno[] Ordenar()
        {
            throw new NotImplementedException();
        }

        internal static void Registrar(Alumno alumno)
        {
            throw new NotImplementedException();
        }
    }
}
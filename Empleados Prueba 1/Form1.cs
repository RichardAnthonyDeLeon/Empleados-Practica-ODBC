using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Odbc;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Empleados_Prueba_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
                
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        Conexion cn = new Conexion();

        //Funcion para insertar------------

        void insertarEmpleado()
        {


            //cadena a insertar

            string cadena = "INSERT INTO empleados (nombre_completo, puesto, departamento) VALUES ('" + Txt_nombre.Text + "', '" + Txt_puesto.Text + "', '" + Txt_dpto.Text + "');";
            OdbcCommand consulta = new OdbcCommand(cadena, cn.conexion());
            consulta.ExecuteNonQuery();


        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void Btn_agregar_Click(object sender, EventArgs e)
        {
            insertarEmpleado();
            Txt_dpto.Text = "";
            Txt_puesto.Text = "";
            Txt_nombre.Text = "";
        }
    }
}

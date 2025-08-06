using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PROYECTO_INTEGRADOR_ONE
{
    public partial class Form7 : Form
    {
        public Form7()
        {
            InitializeComponent(); // ✅ Esto está bien
        }
        // private ProveedorConsulta proveedorConsulta = new ProveedorConsulta();
        //private ProveedorAlta proveedorAlta;

        //public Form7(ProveedorAlta proveedorAlta)
        //{
        //    InitializeComponent();
        //    proveedorConsulta.Nombre = proveedorAlta.Nombre;
        //    proveedorConsulta.Empresa = proveedorAlta.Empresa;
        //    proveedorConsulta.Telefono = proveedorAlta.Telefono;
        //    proveedorConsulta.Direccion = proveedorAlta.Direccion;
        //}



        private void button3_Click(object sender, EventArgs e)
        {
            //txtNombre.Text = proveedorConsulta.Nombre;
            //txtEmpresa.Text = proveedorConsulta.Empresa.ToString();
            //txtTelefono.Text = proveedorConsulta.Telefono.ToString();
            //txtDireccion.Text = proveedorConsulta.Direccion;
        }
        

        private void Form7_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 nuevoFormulario = new Form1();
            nuevoFormulario.Show();
            this.Hide();
        }
    }
}

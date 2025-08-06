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
    public partial class Form6 : Form
    {
       // ProveedorAlta proveedorAlta = new ProveedorAlta();
        public Form6()
        {
            InitializeComponent();
        }

        private void Form6_Load(object sender, EventArgs e)
        {


        }

        private void btnGuardar_Click(object sender, EventArgs e) { 
   //     {
   //         proveedorAlta.RegistrarProveedor(
   //    txtNombre.Text,
   //    txtEmpresa.Text,
   //    txtTelefono.Text,
   //    txtDireccion.Text
   //);

   //         lblMensaje.Text = "Proveedor registrado correctamente.";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form7 nuevoFormulario = new Form7();
            nuevoFormulario.Show();
            this.Hide();
            //Form7 consultaForm = new Form7(proveedorAlta); // pasas el objeto a Form3
            //consultaForm.Show();
            //this.Hide();


        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 nuevoFormulario = new Form1();
            nuevoFormulario.Show();
            this.Hide();
        }

        private void lblMensaje_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void txtDireccion_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtTelefono_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtEmpresa_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}

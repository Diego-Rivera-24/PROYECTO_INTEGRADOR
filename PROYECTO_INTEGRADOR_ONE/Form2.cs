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
    public partial class Form2 : Form

    {
        //ProductoAlta productoAlta = new ProductoAlta();

        public Form2()
        {
            InitializeComponent();
        }



        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
        //productoAlta.RegistrarProducto(
        //txtNombre.Text,
        
        //decimal.Parse(txtPrecio.Text),
        //int.Parse(txtStock.Text),
        //txtCategoria.Text
        //);

        //    lblMensaje.Text = "Producto registrado correctamente.";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form3 nuevoFormulario = new Form3();
            nuevoFormulario.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form3 nuevoFormulario = new Form3();
            nuevoFormulario.Show();
            this.Hide();
            //Form3 consultaForm = new Form3(productoAlta); // pasas el objeto a Form3
            //consultaForm.Show();
            //this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 nuevoFormulario = new Form1();
            nuevoFormulario.Show();
            this.Hide();
        }
    }
    }


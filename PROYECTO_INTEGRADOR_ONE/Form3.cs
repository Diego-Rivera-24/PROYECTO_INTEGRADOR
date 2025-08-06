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
    public partial class Form3 : Form
    {
        //private ProductoConsulta productoConsulta = new ProductoConsulta();

        public Form3()
        {
            InitializeComponent(); // ✅ Esto está bien
        }

        //productoConsulta.Nombre = productoAlta.Nombre;
        //productoConsulta.Precio = productoAlta.Precio;
        //productoConsulta.Stock = productoAlta.Stock;
        //productoConsulta.Categoria = productoAlta.Categoria;


        private void button1_Click(object sender, EventArgs e)
        {
            //txtNombre.Text = productoConsulta.Nombre;
            //txtPrecio.Text = productoConsulta.Precio.ToString("F2");
            //txtStock.Text = productoConsulta.Stock.ToString();
            //txtCategoria.Text = productoConsulta.Categoria;
        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 nuevoFormulario = new Form1();
            nuevoFormulario.Show();
            this.Hide();
        }
    }
}

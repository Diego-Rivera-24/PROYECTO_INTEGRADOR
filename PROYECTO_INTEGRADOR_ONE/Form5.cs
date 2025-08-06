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
    public partial class Form5 : Form
    {
       // private MaterialConsulta productoConsulta = new MaterialConsulta();

        public Form5()
        {
            InitializeComponent(); // ✅ Esto está bien
        }

        //public Form5(MaterialAlta productoAlta)
        //{
        //    InitializeComponent();
        //    productoConsulta.Nombre = productoAlta.Nombre;
        //    productoConsulta.Costo = productoAlta.Costo;
        //    productoConsulta.Tipo = productoAlta.Tipo;
        //    productoConsulta.Kilogramo = productoAlta.Kilogramo;
        //}

        private void button1_Click(object sender, EventArgs e)
        {


            //txtNombre.Text = productoConsulta.Nombre;
            //txtCosto.Text = productoConsulta.Costo.ToString();
            //txtTipo.Text = productoConsulta.Tipo.ToString();
            //txtKilogramo.Text = productoConsulta.Kilogramo;
        }

        private void Form5_Load(object sender, EventArgs e)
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

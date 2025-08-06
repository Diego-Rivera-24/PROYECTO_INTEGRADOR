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
    public partial class Form4 : Form
    {
       // MaterialAlta materialAlta = new MaterialAlta();
        public Form4()
        {
            InitializeComponent();
        }

        private void btnguardar_Click(object sender, EventArgs e)
        {
    //        materialAlta.RegistrarMaterial(
    //    txtNombre.Text,
    //    txtTipo.Text,
    //    decimal.Parse(txtCosto.Text),
    //    txtUnidad.Text
    //);

    //        lblMensaje.Text = "Material registrado correctamente.";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 nuevoFormulario = new Form1();
            nuevoFormulario.Show();
            this.Hide();
        }

        private void Form4_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

            Form5 nuevoFormulario = new Form5();
            nuevoFormulario.Show();
            this.Hide();
            //Form5 consultaForm = new Form5(materialAlta); // pasas el objeto a Form3
            //consultaForm.Show();
            //this.Hide();

        }

    }
    }


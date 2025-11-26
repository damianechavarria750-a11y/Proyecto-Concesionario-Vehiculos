using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace proyectofinalconsecionario
{
    public partial class FormDetallesVehiculo : Form
    {
        private Vehiculo vehiculo;
        private Formvehiculos formAnterior;

        public FormDetallesVehiculo(Vehiculo vehiculo, Formvehiculos anterior)
        {
            InitializeComponent();

            this.vehiculo = vehiculo;
            this.formAnterior = anterior;

            CargarDatos();
        }

        private void CargarDatos()
        {
            lblMarca.Text = vehiculo.Marca;
            lblModelo.Text = vehiculo.Modelo;
            lblAño.Text = vehiculo.Año.ToString();
            lblPrecio.Text = vehiculo.Precio;

            if (vehiculo.Imagen != null)
                pbImagen.Image = vehiculo.Imagen;
            else
                pbImagen.Image = null;
        }



        private void btnVolver_Click(object sender, EventArgs e)
        {
            if (formAnterior != null)
            {
                formAnterior.Show();
            }
            else
            {
                Form1 inicio = new Form1();
                inicio.Show();
            }

            this.Close();
        }
    }


}

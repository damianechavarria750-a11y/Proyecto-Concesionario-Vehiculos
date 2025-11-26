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
    public partial class FormContacto : Form
    {
        public FormContacto()
        {
            InitializeComponent();
        }

        private void btnInicioC_Click(object sender, EventArgs e)
        {
            Form1 inicio = new Form1(); 
            inicio.Show();
            this.Hide();
        }

        private void btnVehiculos_Click(object sender, EventArgs e)
        {
            Formvehiculos vehiculos = new Formvehiculos();
            vehiculos.Show();
            this.Hide();
        }
    }
}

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
    public partial class Formvehiculos : Form
    {
        public Formvehiculos()
        {
            InitializeComponent();
            this.Load += Formvehiculos_Load; 
        }

        private void btnInicio_Click(object sender, EventArgs e)
        {
            Form1 inicio = new Form1();
            inicio.Show();

            this.Hide();
        }

        private List<Vehiculo> listaVehiculos = new List<Vehiculo>();

        private void Formvehiculos_Load(object sender, EventArgs e)
        {

            string basePath = System.IO.Path.Combine(Application.StartupPath, "imagenes");

            var lista = new List<Vehiculo>()
    {
        new Vehiculo("Mazda CX5", "Mazda", "CX5", 2020, "109.900.000", Properties.Resources.MazdaCx5),
        new Vehiculo("Mazda 3", "Mazda", "3 Grand Touring", 2015, "55.900.000", Properties.Resources.Mazda3),
        new Vehiculo("Toyota Sequoia", "Toyota", "Sequoia Limited", 2025, "484.900.000", Properties.Resources.ToyotaSequoia),
        new Vehiculo("Nissan Pathfinder", "Nissan", "Pathfinder Exclusive", 2017, "89.900.000", Properties.Resources.Nissan),
        new Vehiculo("Toyota 4Runner", "Toyota", "4Runner", 2014, "144.900.000", Properties.Resources.Toyota4runner),
        new Vehiculo("Toyota Yaris Cross", "Toyota", "Yaris Cross XLS", 2024, "134.900.000", Properties.Resources.ToyotaYaris),
        new Vehiculo("Honda CRV", "Honda", "CRV LX Plus", 2020, "104.900.000", Properties.Resources.Honda),
        new Vehiculo("Mazda CX30", "Mazda", "CX30 Touring", 2020, "131.900.000", Properties.Resources.MazdaCx30)
    };

            pbMazdaCx5.Tag = lista[0];
            pbMazda3.Tag = lista[1];
            pbToyotaSequoia.Tag = lista[2];
            pbNissan.Tag = lista[3];
            pbToyota4runner.Tag = lista[4];
            pbToyotaYaris.Tag = lista[5];
            pbHonda.Tag = lista[6];
            pbMazdaCx30.Tag = lista[7];

            pbMazdaCx5.Click += Vehiculo_Click;
            pbMazda3.Click += Vehiculo_Click;
            pbToyotaSequoia.Click += Vehiculo_Click;
            pbNissan.Click += Vehiculo_Click;
            pbToyota4runner.Click += Vehiculo_Click;
            pbToyotaYaris.Click += Vehiculo_Click;
            pbHonda.Click += Vehiculo_Click;
            pbMazdaCx30.Click += Vehiculo_Click;
        }

        private Image LoadImageSafe(string path)
        {
            try
            {
                if (System.IO.File.Exists(path))
                    return Image.FromFile(path);
            }
            catch {  }
            return null;
        }


        private void Vehiculo_Click(object sender, EventArgs e)
        {
            PictureBox pb = sender as PictureBox;
            Vehiculo v = pb.Tag as Vehiculo;

            FormDetallesVehiculo form = new FormDetallesVehiculo(v, this);
            form.Show();
            this.Hide();
        }

        private void btnContactoV_Click(object sender, EventArgs e)
        {
            FormContacto contacto = new FormContacto();
            contacto.Show();
            this.Hide();
        }
    }
}

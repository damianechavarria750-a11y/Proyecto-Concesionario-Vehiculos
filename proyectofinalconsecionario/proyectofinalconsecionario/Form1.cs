namespace proyectofinalconsecionario
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            var listaInicio = new List<Vehiculo>()
    {
        new Vehiculo("Toyota Sequoia", "Toyota", "Sequoia Limited", 2025, "484.900.000", Properties.Resources.ToyotaSequoia),
        new Vehiculo("Mazda 3", "Mazda", "3 Grand Touring", 2015, "55.900.000", Properties.Resources.Mazda3),
        new Vehiculo("Mazda CX5", "Mazda", "CX5 Grand Touring", 2020, "109.900.000", Properties.Resources.MazdaCx5)
    };

            pbInicioToyotaSequoia.Tag = listaInicio[0];
            pbInicioMazda3.Tag = listaInicio[1];
            pbInicioMazdaCX5.Tag = listaInicio[2];

            pbInicioToyotaSequoia.Click += Vehiculo_Click;
            pbInicioMazda3.Click += Vehiculo_Click;
            pbInicioMazdaCX5.Click += Vehiculo_Click;
        }

        private void Vehiculo_Click(object sender, EventArgs e)
        {
            PictureBox pb = sender as PictureBox;
            Vehiculo vehiculo = pb.Tag as Vehiculo;

            FormDetallesVehiculo detalle = new FormDetallesVehiculo(vehiculo, null);
            detalle.Show();
            this.Hide();
        }

        private void btnVehiculos_Click(object sender, EventArgs e)
        {
            Formvehiculos form = new Formvehiculos();
            form.Show();

            this.Hide(); // 
        }


        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btnContacto_Click(object sender, EventArgs e)
        {
            FormContacto contacto = new FormContacto();
            contacto.Show();
            this.Hide();
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClasesEjercicioPrueba.Repository;
using ClasesEjercicioPrueba.Repository;
using ClasesEjercicioPrueba.Repository;
using VehiculoRepository;


namespace Consola
{
    public partial class Form1 : Form
    {
        private VehiculoRepository _repository;
        public Form1()
        {
            InitializeComponent();
            _repository = new VehiculoRepository();

            // Configuración del DataGridView (se hace 1 vez al inicio)
            dataGridViewVehiculos.AutoGenerateColumns = true;
            dataGridViewVehiculos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                string marca = txtMarca.Text;
                string modelo = txtModelo.Text;

                // Validar que Año sea un número
                if (!int.TryParse(txtAnio.Text, out int anio))
                {
                    MessageBox.Show("El campo Año debe ser numérico");
                    return;
                }

                // Crear objeto vehículo
                Vehiculo vehiculo = new Vehiculo
                {
                    Marca = marca,
                    Modelo = modelo,
                    Anio = anio
                };

                // Usar repositorio para guardar
                VehiculoRepository repo = new VehiculoRepository();
                repo.Agregar(vehiculo);

                MessageBox.Show("Vehículo registrado con éxito ✅");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            VehiculoRepository repo = new VehiculoRepository();
            var lista = repo.ObtenerTodos();

            dgvVehiculos.DataSource = lista;
        }

        private void txtMarca_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtModelo_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtAnio_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

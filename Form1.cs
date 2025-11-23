using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoDescuento
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cboTipo.Items.Add("General");
            cboTipo.SelectedIndex = 0;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            // Validar nombre
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Ingrese el nombre del producto.");
                return;
            }

            // Validar precio numérico
            if (!decimal.TryParse(txtPrecio.Text, out decimal precio) || precio <= 0)
            {
                MessageBox.Show("Ingrese un precio válido (mayor que 0).");
                return;
            }

            string tipo = cboTipo.SelectedItem.ToString();
            Producto producto;

            // Polimorfismo
            if (tipo == "Tecnología")
                producto = new Tecnologia(txtNombre.Text, precio);
            else if (tipo == "Alimento")
                producto = new Alimento(txtNombre.Text, precio);
            else
                producto = new Producto(txtNombre.Text, precio);

            decimal descuento = producto.CalcularDescuento();
            decimal total = precio - descuento;

            MessageBox.Show($"Producto: {producto.Nombre}\n" +
                            $"Precio: {precio:C}\n" +
                            $"Descuento aplicado: {descuento:C}\n" +
                            $"Valor final: {total:C}");
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}

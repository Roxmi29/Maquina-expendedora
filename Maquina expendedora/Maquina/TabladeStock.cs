using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Maquina_expendedora.Maquina
{
    public partial class TabladeStock : Form
    {
        private List<Producto> productos;

        public TabladeStock(List<Producto> productos)
        {
            InitializeComponent();
            this.productos = productos;

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = productos;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                var producto = (Producto)dataGridView1.CurrentRow.DataBoundItem;

                producto.Nombre = textBox1.Text;

                if (int.TryParse(textBox2.Text, out int codigo))
                    producto.Id = codigo;
                else
                {
                    MessageBox.Show("El código debe ser un número entero.");
                    return;
                }

                if (decimal.TryParse(textBox3.Text, out decimal precio))
                    producto.Precio = precio;
                else
                {
                    MessageBox.Show("El precio debe ser un número válido.");
                    return;
                }

                if (int.TryParse(textBox4.Text, out int cantidad))
                {

                    producto.Cantidad += cantidad;
                    MessageBox.Show($"Se añadieron {cantidad} unidades. Nuevo stock de {producto.Nombre}: {producto.Cantidad}");
                }
                else
                {
                    MessageBox.Show("La cantidad debe ser un número entero.");
                    return;
                }


                dataGridView1.DataSource = null;
                dataGridView1.DataSource = productos;

                MessageBox.Show("Producto editado correctamente.");
            }
            else
            {
                MessageBox.Show("Seleccione un producto en la tabla.");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                var producto = (Producto)dataGridView1.CurrentRow.DataBoundItem;

                var confirm = MessageBox.Show($"¿Seguro que quieres eliminar {producto.Nombre}?",
                                              "Confirmar eliminación",
                                              MessageBoxButtons.YesNo,
                                              MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    productos.Remove(producto);

                    dataGridView1.DataSource = null;
                    dataGridView1.DataSource = productos;

                    MessageBox.Show("Producto eliminado correctamente.");
                }
            }
            else
            {
                MessageBox.Show("Seleccione un producto en la tabla.");
            }
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                var producto = (Producto)dataGridView1.CurrentRow.DataBoundItem;
                textBox1.Text = producto.Nombre;
                textBox2.Text = producto.Id.ToString();
                textBox3.Text = producto.Precio.ToString("0.00");
                textBox4.Text = producto.Cantidad.ToString();
            }
        }
    }
}
using Maquina_expendedora.Maquina;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Maquina_expendedora
{
    public partial class Form1 : Form
    {
        private TextBox textBoxActivo;
        private int idSeleccionado = 0;
        private decimal precioSeleccionado = 0;

        private List<Producto> productos = new List<Producto>
        {
            new Producto { Id = 1, Nombre = "Coca Cola", Cantidad = 10, Precio = 35.00m },
            new Producto { Id = 2, Nombre = "Agua Dasani", Cantidad = 8, Precio = 20.00m },
            new Producto { Id = 3, Nombre = "Jugo de Naranja", Cantidad = 5, Precio = 25.00m },
            new Producto { Id = 4, Nombre = "Oreo", Cantidad = 6, Precio = 28.00m },
            new Producto { Id = 5, Nombre = "Waffers", Cantidad = 4, Precio = 18.00m },
            new Producto { Id = 6, Nombre = "Dino", Cantidad = 3, Precio = 15.00m },
            new Producto { Id = 7, Nombre = "Hershey", Cantidad = 7, Precio = 30.00m },
            new Producto { Id = 8, Nombre = "Milky Way", Cantidad = 5, Precio = 28.00m },
            new Producto { Id = 9, Nombre = "Milka", Cantidad = 2, Precio = 32.00m },
            new Producto { Id = 10, Nombre = "Papitas Lay's", Cantidad = 9, Precio = 22.00m },
            new Producto { Id = 11, Nombre = "Doritos", Cantidad = 6, Precio = 22.00m },
            new Producto { Id = 12, Nombre = "Cheetos", Cantidad = 4, Precio = 20.00m }
        };

        public Form1()
        {
            InitializeComponent();

            textBox1.Enter += TextBox_Enter;
            textBox3.Enter += TextBox_Enter;
            textBox5.Enter += TextBox_Enter;

            textBox1.KeyDown += textBox1_KeyDown;

            textBox5.TextChanged += textBox5_TextChanged;

            textBox6.ReadOnly = true;

            textBox5.Enabled = false; 
            textBox4.Enabled = false; 
            textBox6.Enabled = false; 
            textBox3.Enabled = false; 

            progressBar1.Value = 0;
            pictureBox13.BackColor = Color.Gray;
        }

        private void TextBox_Enter(object sender, EventArgs e)
        {
            textBoxActivo = sender as TextBox;
        }

        private void EscribirNumero(string numero)
        {
            if (textBoxActivo != null)
                textBoxActivo.Text += numero;
        }

        private void button1_Click(object sender, EventArgs e) { EscribirNumero("1"); }
        private void button2_Click(object sender, EventArgs e) { EscribirNumero("2"); }
        private void button3_Click(object sender, EventArgs e) { EscribirNumero("3"); }
        private void button4_Click(object sender, EventArgs e) { EscribirNumero("4"); }
        private void button5_Click(object sender, EventArgs e) { EscribirNumero("5"); }
        private void button6_Click(object sender, EventArgs e) { EscribirNumero("6"); }
        private void button7_Click(object sender, EventArgs e) { EscribirNumero("7"); }
        private void button8_Click(object sender, EventArgs e) { EscribirNumero("8"); }
        private void button9_Click(object sender, EventArgs e) { EscribirNumero("9"); }
        private void button10_Click(object sender, EventArgs e) { EscribirNumero("0"); }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ConfirmarProducto();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            ConfirmarProducto();
        }
        private void ConfirmarProducto()
        {
            if (int.TryParse(textBox1.Text, out int idProducto))
            {
                var producto = productos.FirstOrDefault(p => p.Id == idProducto);
                if (producto != null)
                {
                    textBox1.Text = producto.Nombre;
                    idSeleccionado = producto.Id;
                    precioSeleccionado = producto.Precio;

                    textBox4.Text = producto.Precio.ToString("0.00");
                    textBox5.Enabled = true; 
                    textBox4.Enabled = true; 
                    textBox6.Enabled = true; 
                    textBox3.Enabled = true; 
                }
                else
                {
                    MessageBox.Show("Producto no encontrado.");
                    textBox1.Clear();
                    idSeleccionado = 0;
                    precioSeleccionado = 0;
                    textBox4.Clear();
                    textBox6.Clear();
                    textBox5.Enabled = false;
                    textBox4.Enabled = false;
                    textBox6.Enabled = false;
                    textBox3.Enabled = false;
                }
            }
        }

        private void button13_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox3.Clear();
            textBox2.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();

            progressBar1.Value = 0;
            pictureBox13.BackColor = Color.Gray;
            idSeleccionado = 0;
            precioSeleccionado = 0;
            textBox5.Enabled = false;
            textBox4.Enabled = false;
            textBox6.Enabled = false;
            textBox3.Enabled = false;
        }

        private void button12_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(textBox3.Text, out decimal pago))
            {
                if (idSeleccionado > 0)
                {
                    var producto = productos.FirstOrDefault(p => p.Id == idSeleccionado);

                    if (producto != null)
                    {
                        if (!int.TryParse(textBox5.Text, out int cantidadSolicitada) || cantidadSolicitada <= 0)
                        {
                            MessageBox.Show("Ingrese una cantidad válida en el campo Cantidad.");
                            return;
                        }

                        if (producto.Cantidad < cantidadSolicitada)
                        {
                            pictureBox13.BackColor = Color.Red;
                            MessageBox.Show($"Stock insuficiente. Solo quedan {producto.Cantidad} unidades de {producto.Nombre}.");
                            return;
                        }

                        decimal precioTotal = producto.Precio * cantidadSolicitada;
                        textBox6.Text = precioTotal.ToString("0.00");

                        if (pago >= precioTotal)
                        {
                            progressBar1.Value = 0;
                            for (int i = 0; i <= 100; i += 10)
                            {
                                progressBar1.Value = i;
                                System.Threading.Thread.Sleep(50);
                                Application.DoEvents();
                            }

                            decimal cambio = pago - precioTotal;
                            textBox2.Text = cambio.ToString("0.00");

                            pictureBox13.BackColor = Color.Green;

                            producto.Cantidad -= cantidadSolicitada;

                            MessageBox.Show($"Compra realizada: {cantidadSolicitada} unidad(es) de {producto.Nombre}.");

                            textBox1.Clear();
                            textBox3.Clear();
                            textBox5.Clear();
                            idSeleccionado = 0;
                            precioSeleccionado = 0;
                            textBox5.Enabled = false;
                            textBox4.Enabled = false;
                            textBox6.Enabled = false;
                            textBox3.Enabled = false;
                        }
                        else
                        {
                            pictureBox13.BackColor = Color.Red;
                            MessageBox.Show("Pago insuficiente.");
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Debe confirmar un producto antes de pagar.");
                }
            }
            else
            {
                MessageBox.Show("Ingrese un monto válido.");
            }
        }
        private void textBox5_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(textBox5.Text, out int cantidad) && precioSeleccionado > 0)
            {
                decimal precioTotal = precioSeleccionado * cantidad;
                textBox6.Text = precioTotal.ToString("0.00");
            }
            else
            {
                textBox6.Clear();
            }
        }

        private void button14_Click(object sender, EventArgs e)
        {
            TabladeStock inventarioForm = new TabladeStock(productos);
            inventarioForm.ShowDialog();
        }
    }
}
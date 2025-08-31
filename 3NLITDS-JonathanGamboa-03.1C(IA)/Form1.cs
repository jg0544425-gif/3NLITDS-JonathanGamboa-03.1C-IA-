using System;
using System.Windows.Forms;

namespace _3NLIDTS_JonathanGamboa_03C
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Conversión
        private void btnConvertir_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(txtCelsius.Text))
                {
                    double c = double.Parse(txtCelsius.Text);
                    txtFahrenheit.Text = (c * 9 / 5 + 32).ToString("0.00");
                    txtKelvin.Text = (c + 273.15).ToString("0.00");
                }
                else if (!string.IsNullOrWhiteSpace(txtFahrenheit.Text))
                {
                    double f = double.Parse(txtFahrenheit.Text);
                    double c = (f - 32) * 5 / 9;
                    txtCelsius.Text = c.ToString("0.00");
                    txtKelvin.Text = (c + 273.15).ToString("0.00");
                }
                else if (!string.IsNullOrWhiteSpace(txtKelvin.Text))
                {
                    double k = double.Parse(txtKelvin.Text);
                    double c = k - 273.15;
                    txtCelsius.Text = c.ToString("0.00");
                    txtFahrenheit.Text = (c * 9 / 5 + 32).ToString("0.00");
                }
                else
                {
                    MessageBox.Show("Por favor, ingresa un valor en uno de los campos.", "Aviso");
                }
            }
            catch
            {
                MessageBox.Show("Entrada inválida. Ingresa solo números.", "Error");
            }
        }

        // Limpiar
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtCelsius.Clear();
            txtFahrenheit.Clear();
            txtKelvin.Clear();
        }

        // Salir
        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Copiar
        private void btnCopiarC_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtCelsius.Text))
                Clipboard.SetText(txtCelsius.Text);
        }

        private void btnCopiarF_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtFahrenheit.Text))
                Clipboard.SetText(txtFahrenheit.Text);
        }

        private void btnCopiarK_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtKelvin.Text))
                Clipboard.SetText(txtKelvin.Text);
        }
    }
}

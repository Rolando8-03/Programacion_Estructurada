using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FrmEdades
{
    public partial class Form1 : Form
    {
        private readonly List<int> edades = new List<int>();

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int edad) || edad < 0 || edad > 130)
            {
                MessageBox.Show("Ingresá una edad entera entre 0 y 130.");
                textBox1.Focus();
                return;
            }
            edades.Add(edad);
            lblEdades.Text = $"Edades: {string.Join(", ", edades)}\nPromedio: {edades.Average():0.0}";
            textBox1.Clear();
            textBox1.Focus();
        }
    }
}

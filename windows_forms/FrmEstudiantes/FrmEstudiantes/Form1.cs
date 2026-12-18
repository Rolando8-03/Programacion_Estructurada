using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FrmEstudiantes
{
    class Estudiante
    {
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Carrera { get; set; }
        public decimal Nota { get; set; }
    }
    public partial class Form1 : Form
    {
        private readonly BindingList<Estudiante> listaEstudiantes = new BindingList<Estudiante>();
        public Form1()
        {
            InitializeComponent();
            dgvEstudiantes.DataSource = listaEstudiantes;
            dgvEstudiantes.ReadOnly = true;
            dgvEstudiantes.AllowUserToAddRows = false;
            btnEliminar.Click += (sender, args) =>
            {
                if (dgvEstudiantes.CurrentRow?.DataBoundItem is Estudiante estudiante)
                    listaEstudiantes.Remove(estudiante);
            };
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbApellido.Text) || string.IsNullOrWhiteSpace(tbNombre.Text) ||
                string.IsNullOrWhiteSpace(tbCarrera.Text) || string.IsNullOrWhiteSpace(tbNota.Text))
            {
                MessageBox.Show("Por favor, complete todos los campos.");
                return;
            }
            if (!decimal.TryParse(tbNota.Text, out decimal nota) || nota < 0 || nota > 100)
            {
                MessageBox.Show("Ingresá una nota entre 0 y 100.");
                return;
            }
            listaEstudiantes.Add(new Estudiante
            {
                Nombre = tbNombre.Text.Trim(), Apellido = tbApellido.Text.Trim(),
                Carrera = tbCarrera.Text.Trim(), Nota = nota
            });
            tbNombre.Clear();
            tbApellido.Clear();
            tbCarrera.Clear();
            tbNota.Clear();
            tbNombre.Focus();
        }
    }
}

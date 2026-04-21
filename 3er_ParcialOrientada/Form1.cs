using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3er_ParcialOrientada
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txbEdad.Text) || !int.TryParse(txbEdad.Text, out int edad))
            {
                MessageBox.Show("Ingrese una edad válida.");
                return;
            }

            if (edad < 12 || edad > 90)
            {
                MessageBox.Show("La edad debe estar entre 12 y 90 años.");
                return;
            }
            double costoBase = 0;
            if (rbMB.Checked) costoBase = 300;
            else if (rbME.Checked) costoBase = 500;
            else if (rbMP.Checked) costoBase = 800;
            else
            {
                MessageBox.Show("Seleccione un tipo de membresía.");
                return;
            }
            double costoServicios = 0;
            if (cbS1G1.Checked) costoServicios += 80;
            if (cbS2G1.Checked) costoServicios += 50;
            if (cbS1G2.Checked) costoServicios += 100;
            if (cbS2G2.Checked) costoServicios += 40;

            double total = costoBase + costoServicios;

           
            if (edad >= 12 && edad <= 17)
                total *= 0.85; 
            else if (edad >= 60)
                total *= 0.80;

            MessageBox.Show($"El costo total de la membresía es: ${total:F2}");
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            txbEdad.Clear();
            rbMB.Checked = false;
            rbME.Checked = false;
            rbMP.Checked = false;
            cbS1G1.Checked = false;
            cbS2G1.Checked = false;
            cbS1G2.Checked = false;
            cbS2G2.Checked = false;
        }
    }
}







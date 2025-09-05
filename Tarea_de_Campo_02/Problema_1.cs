using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tarea_de_Campo_02
{
    public partial class Problema_1 : Form
    {
        public Problema_1()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (cmbCategoria.SelectedIndex == -1 || !double.TryParse(txtPromedio.Text, out double promedio))
            {
                MessageBox.Show("Ingrese datos válidos.");
                return;
            }

            // Obtener categoría y pensión base
            decimal pensionBase = 0;
            switch (cmbCategoria.SelectedItem.ToString())
            {
                case "A": pensionBase = 550; break;
                case "B": pensionBase = 500; break;
                case "C": pensionBase = 460; break;
                case "D": pensionBase = 400; break;
            }

            // Calcular descuento
            decimal descuento = 0;
            if (promedio >= 14 && promedio < 16)
                descuento = 0.10m;
            else if (promedio >= 16 && promedio < 18)
                descuento = 0.12m;
            else if (promedio >= 18 && promedio <= 20)
                descuento = 0.15m;

            decimal rebaja = pensionBase * descuento;
            decimal nuevaPension = pensionBase - rebaja;

            // Mostrar resultados
            lblRebaja.Text = $"Rebaja: S/. {rebaja:F2}";
            lblNuevaPension.Text = $"Nueva Pensión: S/. {nuevaPension:F2}";
        }
    }
}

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
    public partial class Problema_2 : Form
    {
        public Problema_2()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            // Validar entrada
            if (cmbChocolates.SelectedIndex == -1 || numUpDownCantidad.Value == 0)
            {
                MessageBox.Show("Ingrese datos válidos.");
                return;
            }

            // Obtener precio unitario
            decimal precioUnitario = 0;
            switch (cmbChocolates.SelectedItem.ToString())
            {
                case "Primor": precioUnitario = 8.5m; break;
                case "Dulzura": precioUnitario = 10.0m; break;
                case "Tentación": precioUnitario = 7.0m; break;
                case "Explosión": precioUnitario = 12.5m; break;
            }

            int cantidad = (int)numUpDownCantidad.Value;
            decimal importeCompra = precioUnitario * cantidad;

            // Calcular descuento
            decimal descuentoPorcentaje = 0;
            if (cantidad < 5)
                descuentoPorcentaje = 0.04m;
            else if (cantidad < 10)
                descuentoPorcentaje = 0.065m;
            else if (cantidad < 15)
                descuentoPorcentaje = 0.09m;
            else
                descuentoPorcentaje = 0.115m;

            decimal descuento = importeCompra * descuentoPorcentaje;
            decimal importePagar = importeCompra - descuento;

            // Calcular caramelos
            int caramelosPorChocolate = importePagar >= 250 ? 3 : 2;
            int totalCaramelos = caramelosPorChocolate * cantidad;

            // Mostrar resultados
            lblImporte.Text = $"Importe: S/. {importeCompra:F2}";
            lblDescuento.Text = $"Descuento: S/. {descuento:F2}";
            lblTotalPago.Text = $"Total a Pagar: S/. {importePagar:F2}";
            lblCaramelos.Text = $"Caramelos: {totalCaramelos}";
        }
    }
}

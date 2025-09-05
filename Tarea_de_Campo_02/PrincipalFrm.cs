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
    public partial class PrincipalFrm : Form
    {
        public PrincipalFrm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Problema_1 problema1Form = new Problema_1();
            problema1Form.ShowDialog();
        }

        private void btnProblema02_Click(object sender, EventArgs e)
        {
            Problema_2 problema2Form = new Problema_2();
            problema2Form.ShowDialog();
        }
    }
}

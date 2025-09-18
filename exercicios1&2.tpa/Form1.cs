using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace exercicios1_2.tpa
{
    public partial class frmmedia : Form
    {
        public frmmedia()
        {
            InitializeComponent();
        }

        private void btncalcular_Click(object sender, EventArgs e)
        {
            string MC, ID;
            Double N1, N2, N3, media, MA;

            N1 = Convert.ToDouble(txtn1.Text);
            N2 = Convert.ToDouble(txtn2.Text);
            N3 = Convert.ToDouble(txtn3.Text);
            media = Convert.ToDouble(txtmedia.Text);

            MA = (N1 + N2 * 2 + N3 * 3 + media) / 7;

            if (MA >= 90)
            {
                MC = "A, Aprovado";
            }
            else if(MA >= 75 && MA < 90)
            {
                MC = " B, Aprovado";
            }
            else if (MA >= 60 && MA < 75)
            {
                MC = "C, Aprovado";
            }
            else if (MA >= 40 && MA < 60)
            {
                MC = "D, Reprovado";
            }
            else
            {
                MC = "E, Reprovado";
            }

            txtresult.Text = "Seu ID é: " + txtid.Text + "." + " Sua média de exercicios é: " + txtmedia.Text + "." + " Sua média de aproveitamento é: " + MA + "." + "E o seu conceito e sua situação final são: " + MC + ".";

        }
    }
}

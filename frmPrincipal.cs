using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pryBarraza_sp2_FERRO
{
    public partial class frmPrincipal : Form
    {

        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void frmPrincipal_Load(object sender, EventArgs e)
        {

        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            int Distancia = Convert.ToInt32(nudDistancia.Value);
            int CantDias = Convert.ToInt32(nudCantDias.Value);
            int distanciaTotal = Distancia * 2;
            int PrecioFInal = distanciaTotal * 5;
            if (CantDias == 0 && Distancia == 0)
            {
                MessageBox.Show("Ingrese valores validos para calcular el precio final del viaje");
                rtbResultados.Clear();
                return;
            }

            if (distanciaTotal > 100 && nudCantDias.Value > 7)
            {
                PrecioFInal = PrecioFInal / 2;
                rtbResultados.Text = "El precio final del viaje es de: $" + PrecioFInal + "___Precio con descuento incluido___";
            }
            else
            {
                rtbResultados.Text = "El precio final del viaje es de: $" + PrecioFInal;
            }

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            nudDistancia.Value = 0;
            nudCantDias.Value = 0;
            rtbResultados.Clear();
        }
        private void nudDistancia_Click(object sender, EventArgs e)
        {
            if (nudDistancia.Enabled == true)
            {
                nudCantDias.Enabled = true;
            }
        }

        private void nudCantDias_Click(object sender, EventArgs e)
        {
            if (nudCantDias.Enabled != false)
            {
                btnCalcular.Enabled = true;
            }

        }
    }
}

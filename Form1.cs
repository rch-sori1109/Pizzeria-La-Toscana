namespace Soriano_Rachell_LaToscona
{
    public partial class FrmLaToscana : Form
    {
        public FrmLaToscana()
        {
            InitializeComponent();

            grpExtras.Enabled = false;
            pnlResumen.Visible = false;

            lblSubtotal.Text = "RD$ 0.00";
            lblDescuento.Text = "RD$ 0.00";
            lblRecargo.Text = "RD$ 0.00";
            lblTotal.Text = "RD$ 0.00";

            btnCalcular.Click += btnCalcular_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnSalir.Click += btnSalir_Click;

            rdbPersonal.CheckedChanged += Tamano_CheckedChanged;
            rdbMediana.CheckedChanged += Tamano_CheckedChanged;
            rdbFamiliar.CheckedChanged += Tamano_CheckedChanged;
        }

        private void Tamano_CheckedChanged(object sender, EventArgs e)
        {
            grpExtras.Enabled =
                rdbPersonal.Checked ||
                rdbMediana.Checked ||
                rdbFamiliar.Checked;
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text.Trim() == "")
            {
                MessageBox.Show("Debe introducir el nombre del cliente.");
                txtNombre.Focus();
            }
            else if (txtTelefono.Text.Trim() == "")
            {
                MessageBox.Show("Debe introducir el teléfono del cliente.");
                txtTelefono.Focus();
            }
            else if (!rdbPersonal.Checked &&
                     !rdbMediana.Checked &&
                     !rdbFamiliar.Checked)
            {
                MessageBox.Show("Debe seleccionar el tamaño de la pizza.");
            }
            else if (!rdbLlevar.Checked &&
                     !rdbDomicilio.Checked &&
                     !rdbLocal.Checked)
            {
                MessageBox.Show("Debe seleccionar el tipo de entrega.");
            }
            else
            {
                decimal precioTamano = 0m;

                if (rdbPersonal.Checked)
                {
                    precioTamano = 250m;
                }
                else if (rdbMediana.Checked)
                {
                    precioTamano = 450m;
                }
                else if (rdbFamiliar.Checked)
                {
                    precioTamano = 700m;
                }

                decimal precioExtras = 0m;

                if (chkQuesoExtra.Checked)
                {
                    precioExtras += 80m;
                }

                if (chkPeperoni.Checked)
                {
                    precioExtras += 100m;
                }

                if (chkVegetales.Checked)
                {
                    precioExtras += 60m;
                }

                decimal cantidad = nudCantidad.Value;

                decimal subtotal = (precioTamano + precioExtras) * cantidad;

                decimal descuento = 0m;
                decimal recargo = 0m;

                if (rdbLlevar.Checked)
                {
                    descuento = subtotal * 0.05m;
                }
                else if (rdbDomicilio.Checked)
                {
                    recargo = 150m;
                }

                decimal total = subtotal - descuento + recargo;

                lblSubtotal.Text = "RD$ " + subtotal.ToString("N2");
                lblDescuento.Text = "RD$ " + descuento.ToString("N2");
                lblRecargo.Text = "RD$ " + recargo.ToString("N2");
                lblTotal.Text = "RD$ " + total.ToString("N2");

                pnlResumen.Visible = true;

                MessageBox.Show(
                    "Pedido calculado correctamente.",
                    "La Toscana",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtTelefono.Clear();

            nudCantidad.Value = 1;

            rdbPersonal.Checked = false;
            rdbMediana.Checked = false;
            rdbFamiliar.Checked = false;

            chkQuesoExtra.Checked = false;
            chkPeperoni.Checked = false;
            chkVegetales.Checked = false;

            rdbLlevar.Checked = false;
            rdbDomicilio.Checked = false;
            rdbLocal.Checked = false;

            grpExtras.Enabled = false;

            pnlResumen.Visible = false;

            lblSubtotal.Text = "RD$ 0.00";
            lblDescuento.Text = "RD$ 0.00";
            lblRecargo.Text = "RD$ 0.00";
            lblTotal.Text = "RD$ 0.00";

            txtNombre.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Esta seguro de que desea salir del programa?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (respuesta == DialogResult.Yes)
            {
                Close();
            }
        }
        private void nudCantidad_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}

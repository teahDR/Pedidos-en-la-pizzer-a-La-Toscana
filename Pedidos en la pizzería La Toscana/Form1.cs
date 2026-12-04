namespace Pedidos_en_la_pizzería_La_Toscana
{
    public partial class Form1 : Form
    {
        //precios
        const decimal precio_personal = 250m;
        const decimal precio_mediana = 450m;
        const decimal precio_familiar = 700m;
        const decimal precio_Queso = 80m;
        const decimal precio_Peppe = 100m;
        const decimal precio_Vegetales = 60m;
        const decimal Descuento_Llevar = 0.05m;
        const decimal Recargo_Domicilio = 150m;

        public Form1()
        {
            InitializeComponent();
            nudCantidad.Minimum = 1;
            nudCantidad.Maximum = 20;
            grpExtras.Enabled = false;
            pnlResumen.Visible = false;
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            //verificar datos
            if (txtNombre.Text == "" || txtTelefono.Text == "")
            {
                MessageBox.Show("Por favor, complete los campos de nombre y teléfono.", "Campos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;

            }
            //tamaño de pizza
            if (!rbPersonal.Checked && !rbMediana.Checked && !rbFamiliar.Checked)
            {
                MessageBox.Show("Por favor, seleccione un tamaño de pizza.", "Tamaño no seleccionado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //tipo de pedido
            if (!rbLlevar.Checked && !rbDomicilio.Checked && !rbLocal.Checked)
            {
                MessageBox.Show("Por favor, seleccione un tipo de pedido.", "Tipo de pedido no seleccionado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //calcular subtotal
            decimal subtotal = 0m;

            // Seleccionar tamaño
            if (rbPersonal.Checked)
            {
                subtotal = precio_personal;
            }
            else if (rbMediana.Checked)
            {
                subtotal = precio_mediana;
            }
            else if (rbFamiliar.Checked)
            {
                subtotal = precio_familiar;
            }

            // Sumar ingredientes extras
            if (chkQueso.Checked)
            {
                subtotal += precio_Queso;
            }

            if (chkPepperoni.Checked)
            {
                subtotal += precio_Peppe;
            }

            if (chkVegetales.Checked)
            {
                subtotal += precio_Vegetales;
            }

            // Multiplicar por la cantidad
            subtotal = subtotal * nudCantidad.Value;

            // Calcular descuento y recargo
            decimal descuento = 0m;
            decimal recargo = 0m;

            if (rbLlevar.Checked)
            {
                descuento = subtotal * Descuento_Llevar;
            }
            else if (rbDomicilio.Checked)
            {
                recargo = Recargo_Domicilio;
            }

            // Calcular total
            decimal total = subtotal - descuento + recargo;

            // Mostrar resultados
            lblSubtotal.Text = $"Subtotal: RD$ {subtotal:F2}";
            lblDescuento.Text = $"Descuento: RD$ {descuento:F2}";
            lblRecargo.Text = $"Recargo: RD$ {recargo:F2}";
            lblTotal.Text = $"Total: RD$ {total:F2}";
            pnlResumen.Visible = true;
        }

        //boton de salir
        private void BtnSalir_click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Está seguro de que desea salir?", "Confirmar salida", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        //boton de limpiar
        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtTelefono.Clear();
            rbPersonal.Checked = false;
            rbMediana.Checked = false;
            rbFamiliar.Checked = false;
            chkQueso.Checked = false;
            chkPepperoni.Checked = false;
            chkVegetales.Checked = false;
            rbLlevar.Checked = false;
            rbDomicilio.Checked = false;
            rbLocal.Checked = false;
            nudCantidad.Value = 1;
            grpExtras.Enabled = false;
            pnlResumen.Visible = false;
        }
    
    //ingredientes extras
    private void tamanoseleccionado_CheckedChanged(object sender, EventArgs e)
        {
            grpExtras.Enabled = rbPersonal.Checked || rbMediana.Checked || rbFamiliar.Checked;

        }
    }
}


using System.ComponentModel;

namespace Pedidos_en_la_pizzería_La_Toscana
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlEncabezado = new Panel();
            label2 = new Label();
            label1 = new Label();
            grpCliente = new GroupBox();
            nudCantidad = new NumericUpDown();
            label5 = new Label();
            txtTelefono = new TextBox();
            txtNombre = new TextBox();
            label4 = new Label();
            textBoxt = new Label();
            backgroundWorker1 = new BackgroundWorker();
            rbPersonal = new RadioButton();
            rbMediana = new RadioButton();
            grpTamano = new GroupBox();
            rbFamiliar = new RadioButton();
            grpExtras = new GroupBox();
            chkVegetales = new CheckBox();
            chkPepperoni = new CheckBox();
            chkQueso = new CheckBox();
            grpEntrega = new GroupBox();
            rbLocal = new RadioButton();
            rbDomicilio = new RadioButton();
            rbLlevar = new RadioButton();
            pnlResumen = new Panel();
            lblTotal = new Label();
            lblRecargo = new Label();
            lblDescuento = new Label();
            lblSubtotal = new Label();
            pnlBotones = new Panel();
            btnSalir = new Button();
            btnLimpiar = new Button();
            btnCalcular = new Button();
            pnlEncabezado.SuspendLayout();
            grpCliente.SuspendLayout();
            ((ISupportInitialize)nudCantidad).BeginInit();
            grpTamano.SuspendLayout();
            grpExtras.SuspendLayout();
            grpEntrega.SuspendLayout();
            pnlResumen.SuspendLayout();
            pnlBotones.SuspendLayout();
            SuspendLayout();
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.DarkRed;
            pnlEncabezado.Controls.Add(label2);
            pnlEncabezado.Controls.Add(label1);
            pnlEncabezado.Location = new Point(12, 12);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(873, 97);
            pnlEncabezado.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = SystemColors.ButtonFace;
            label2.Location = new Point(345, 52);
            label2.Name = "label2";
            label2.Size = new Size(172, 25);
            label2.TabIndex = 1;
            label2.Text = "Registro de pedidos";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonFace;
            label1.Location = new Point(275, 14);
            label1.Name = "label1";
            label1.Size = new Size(321, 38);
            label1.TabIndex = 0;
            label1.Text = "PIZZERÍA LA TOSCANA";
            // 
            // grpCliente
            // 
            grpCliente.Controls.Add(nudCantidad);
            grpCliente.Controls.Add(label5);
            grpCliente.Controls.Add(txtTelefono);
            grpCliente.Controls.Add(txtNombre);
            grpCliente.Controls.Add(label4);
            grpCliente.Controls.Add(textBoxt);
            grpCliente.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpCliente.ForeColor = Color.DarkRed;
            grpCliente.Location = new Point(26, 124);
            grpCliente.Name = "grpCliente";
            grpCliente.Size = new Size(833, 108);
            grpCliente.TabIndex = 2;
            grpCliente.TabStop = false;
            grpCliente.Text = "Datos del pedido";
            // 
            // nudCantidad
            // 
            nudCantidad.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nudCantidad.Location = new Point(683, 63);
            nudCantidad.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            nudCantidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(99, 31);
            nudCantidad.TabIndex = 6;
            nudCantidad.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ActiveCaptionText;
            label5.Location = new Point(570, 68);
            label5.Name = "label5";
            label5.Size = new Size(87, 25);
            label5.TabIndex = 4;
            label5.Text = "Cantidad:";
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(221, 65);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(330, 31);
            txtTelefono.TabIndex = 3;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(221, 24);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(330, 31);
            txtNombre.TabIndex = 2;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ActiveCaptionText;
            label4.Location = new Point(16, 65);
            label4.Name = "label4";
            label4.Size = new Size(82, 25);
            label4.TabIndex = 1;
            label4.Text = "telefono:";
            // 
            // textBoxt
            // 
            textBoxt.AutoSize = true;
            textBoxt.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxt.ForeColor = SystemColors.ActiveCaptionText;
            textBoxt.Location = new Point(16, 27);
            textBoxt.Name = "textBoxt";
            textBoxt.Size = new Size(163, 25);
            textBoxt.TabIndex = 0;
            textBoxt.Text = "Nombre completo:";
            // 
            // rbPersonal
            // 
            rbPersonal.AutoSize = true;
            rbPersonal.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbPersonal.ForeColor = SystemColors.ActiveCaptionText;
            rbPersonal.Location = new Point(16, 30);
            rbPersonal.Name = "rbPersonal";
            rbPersonal.Size = new Size(103, 29);
            rbPersonal.TabIndex = 4;
            rbPersonal.TabStop = true;
            rbPersonal.Text = "Personal";
            rbPersonal.UseVisualStyleBackColor = true;
            rbPersonal.CheckedChanged += tamanoseleccionado_CheckedChanged;
            // 
            // rbMediana
            // 
            rbMediana.AutoSize = true;
            rbMediana.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbMediana.ForeColor = SystemColors.ActiveCaptionText;
            rbMediana.Location = new Point(14, 66);
            rbMediana.Name = "rbMediana";
            rbMediana.Size = new Size(105, 29);
            rbMediana.TabIndex = 5;
            rbMediana.TabStop = true;
            rbMediana.Text = "Mediana";
            rbMediana.UseVisualStyleBackColor = true;
            rbMediana.CheckedChanged += tamanoseleccionado_CheckedChanged;
            // 
            // grpTamano
            // 
            grpTamano.Controls.Add(rbFamiliar);
            grpTamano.Controls.Add(rbMediana);
            grpTamano.Controls.Add(rbPersonal);
            grpTamano.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpTamano.ForeColor = Color.DarkRed;
            grpTamano.Location = new Point(12, 238);
            grpTamano.Name = "grpTamano";
            grpTamano.Size = new Size(220, 153);
            grpTamano.TabIndex = 3;
            grpTamano.TabStop = false;
            grpTamano.Text = "Tamaño\t";
            // 
            // rbFamiliar
            // 
            rbFamiliar.AutoSize = true;
            rbFamiliar.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbFamiliar.ForeColor = SystemColors.ActiveCaptionText;
            rbFamiliar.Location = new Point(14, 101);
            rbFamiliar.Name = "rbFamiliar";
            rbFamiliar.Size = new Size(97, 29);
            rbFamiliar.TabIndex = 6;
            rbFamiliar.TabStop = true;
            rbFamiliar.Text = "Familiar";
            rbFamiliar.UseVisualStyleBackColor = true;
            rbFamiliar.CheckedChanged += tamanoseleccionado_CheckedChanged;
            // 
            // grpExtras
            // 
            grpExtras.Controls.Add(chkVegetales);
            grpExtras.Controls.Add(chkPepperoni);
            grpExtras.Controls.Add(chkQueso);
            grpExtras.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpExtras.ForeColor = Color.DarkRed;
            grpExtras.Location = new Point(287, 238);
            grpExtras.Name = "grpExtras";
            grpExtras.Size = new Size(220, 153);
            grpExtras.TabIndex = 4;
            grpExtras.TabStop = false;
            grpExtras.Text = "Extras";
            // 
            // chkVegetales
            // 
            chkVegetales.AutoSize = true;
            chkVegetales.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkVegetales.ForeColor = SystemColors.ActiveCaptionText;
            chkVegetales.Location = new Point(17, 102);
            chkVegetales.Name = "chkVegetales";
            chkVegetales.Size = new Size(113, 29);
            chkVegetales.TabIndex = 0;
            chkVegetales.Text = "Vegetales";
            chkVegetales.UseVisualStyleBackColor = true;
            // 
            // chkPepperoni
            // 
            chkPepperoni.AutoSize = true;
            chkPepperoni.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkPepperoni.ForeColor = SystemColors.ActiveCaptionText;
            chkPepperoni.Location = new Point(17, 66);
            chkPepperoni.Name = "chkPepperoni";
            chkPepperoni.Size = new Size(118, 29);
            chkPepperoni.TabIndex = 1;
            chkPepperoni.Text = "Pepperoni";
            chkPepperoni.UseVisualStyleBackColor = true;
            // 
            // chkQueso
            // 
            chkQueso.AutoSize = true;
            chkQueso.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkQueso.ForeColor = SystemColors.ActiveCaptionText;
            chkQueso.Location = new Point(17, 31);
            chkQueso.Name = "chkQueso";
            chkQueso.Size = new Size(133, 29);
            chkQueso.TabIndex = 0;
            chkQueso.Text = "Queso extra";
            chkQueso.UseVisualStyleBackColor = true;
            // 
            // grpEntrega
            // 
            grpEntrega.Controls.Add(rbLocal);
            grpEntrega.Controls.Add(rbDomicilio);
            grpEntrega.Controls.Add(rbLlevar);
            grpEntrega.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpEntrega.ForeColor = Color.DarkRed;
            grpEntrega.Location = new Point(608, 238);
            grpEntrega.Name = "grpEntrega";
            grpEntrega.Size = new Size(220, 153);
            grpEntrega.TabIndex = 5;
            grpEntrega.TabStop = false;
            grpEntrega.Text = "Entrega";
            // 
            // rbLocal
            // 
            rbLocal.AutoSize = true;
            rbLocal.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbLocal.ForeColor = SystemColors.ActiveCaptionText;
            rbLocal.Location = new Point(16, 102);
            rbLocal.Name = "rbLocal";
            rbLocal.Size = new Size(115, 29);
            rbLocal.TabIndex = 6;
            rbLocal.TabStop = true;
            rbLocal.Text = "en el local";
            rbLocal.UseVisualStyleBackColor = true;
            // 
            // rbDomicilio
            // 
            rbDomicilio.AutoSize = true;
            rbDomicilio.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbDomicilio.ForeColor = SystemColors.ActiveCaptionText;
            rbDomicilio.Location = new Point(15, 66);
            rbDomicilio.Name = "rbDomicilio";
            rbDomicilio.Size = new Size(127, 29);
            rbDomicilio.TabIndex = 5;
            rbDomicilio.Text = "A domicilio";
            rbDomicilio.UseVisualStyleBackColor = true;
            // 
            // rbLlevar
            // 
            rbLlevar.AutoSize = true;
            rbLlevar.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbLlevar.ForeColor = SystemColors.ActiveCaptionText;
            rbLlevar.Location = new Point(15, 31);
            rbLlevar.Name = "rbLlevar";
            rbLlevar.Size = new Size(116, 29);
            rbLlevar.TabIndex = 4;
            rbLlevar.TabStop = true;
            rbLlevar.Text = "Para llevar";
            rbLlevar.UseVisualStyleBackColor = true;
            // 
            // pnlResumen
            // 
            pnlResumen.BackColor = Color.MistyRose;
            pnlResumen.Controls.Add(lblTotal);
            pnlResumen.Controls.Add(lblRecargo);
            pnlResumen.Controls.Add(lblDescuento);
            pnlResumen.Controls.Add(lblSubtotal);
            pnlResumen.Location = new Point(12, 397);
            pnlResumen.Name = "pnlResumen";
            pnlResumen.Size = new Size(842, 146);
            pnlResumen.TabIndex = 6;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.ForeColor = Color.DarkRed;
            lblTotal.Location = new Point(427, 112);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(169, 25);
            lblTotal.TabIndex = 0;
            lblTotal.Text = "Total a pagar: RD$";
            // 
            // lblRecargo
            // 
            lblRecargo.AutoSize = true;
            lblRecargo.Location = new Point(14, 92);
            lblRecargo.Name = "lblRecargo";
            lblRecargo.Size = new Size(80, 25);
            lblRecargo.TabIndex = 2;
            lblRecargo.Text = "Recargo:";
            // 
            // lblDescuento
            // 
            lblDescuento.AutoSize = true;
            lblDescuento.Location = new Point(14, 49);
            lblDescuento.Name = "lblDescuento";
            lblDescuento.Size = new Size(100, 25);
            lblDescuento.TabIndex = 1;
            lblDescuento.Text = "Descuento:";
            // 
            // lblSubtotal
            // 
            lblSubtotal.AutoSize = true;
            lblSubtotal.Location = new Point(14, 12);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(83, 25);
            lblSubtotal.TabIndex = 0;
            lblSubtotal.Text = "Subtotal:";
            // 
            // pnlBotones
            // 
            pnlBotones.BackColor = Color.MistyRose;
            pnlBotones.Controls.Add(btnSalir);
            pnlBotones.Controls.Add(btnLimpiar);
            pnlBotones.Controls.Add(btnCalcular);
            pnlBotones.Location = new Point(17, 566);
            pnlBotones.Name = "pnlBotones";
            pnlBotones.Size = new Size(842, 53);
            pnlBotones.TabIndex = 7;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.Gainsboro;
            btnSalir.Location = new Point(631, 12);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(138, 29);
            btnSalir.TabIndex = 2;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += BtnSalir_click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.Gainsboro;
            btnLimpiar.Location = new Point(352, 12);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(138, 29);
            btnLimpiar.TabIndex = 1;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += BtnLimpiar_Click;
            // 
            // btnCalcular
            // 
            btnCalcular.BackColor = Color.Gainsboro;
            btnCalcular.Location = new Point(66, 12);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(138, 29);
            btnCalcular.TabIndex = 0;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = false;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(897, 643);
            Controls.Add(pnlBotones);
            Controls.Add(pnlResumen);
            Controls.Add(grpEntrega);
            Controls.Add(grpExtras);
            Controls.Add(grpTamano);
            Controls.Add(grpCliente);
            Controls.Add(pnlEncabezado);
            Name = "Form1";
            Text = "Form1";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            grpCliente.ResumeLayout(false);
            grpCliente.PerformLayout();
            ((ISupportInitialize)nudCantidad).EndInit();
            grpTamano.ResumeLayout(false);
            grpTamano.PerformLayout();
            grpExtras.ResumeLayout(false);
            grpExtras.PerformLayout();
            grpEntrega.ResumeLayout(false);
            grpEntrega.PerformLayout();
            pnlResumen.ResumeLayout(false);
            pnlResumen.PerformLayout();
            pnlBotones.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel pnlEncabezado;
        private Label label1;
        private Label label2;
        private GroupBox grpCliente;
        private GroupBox groupBox1;
        private Label label4;
        private Label textBoxt;
        private Label label5;
        private TextBox txtTelefono;
        private TextBox txtNombre;
        private TextBox textBox2;
        private TextBox textBox1;
        private NumericUpDown nudCantidad;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private RadioButton rbPersonal;
        private RadioButton rbMediana;
        private RadioButton radioButton1;
        private RadioButton radioButton2;
        private GroupBox grpTamano;
        private GroupBox groupBox2;
        private RadioButton rbFamiliar;
        private GroupBox grpExtras;
        private GroupBox groupBox3;
        private CheckBox chkVegetales;
        private GroupBox grpEntrega;
        private CheckBox chkPepperoni;
        private CheckBox chkQueso;
        private GroupBox groupBox4;
        private RadioButton rbLocal;
        private RadioButton rbDomicilio;
        private RadioButton rbLlevar;
        private Panel pnlResumen;
        private Panel panel2;
        private Label lblRecargo;
        private Label lblDescuento;
        private Label lblSubtotal;
        private Panel pnlBotones;
        private Button btnSalir;
        private Button button1;
        private Label lblTotal;
        private Button button3;
        private Button btnLimpiar;
        private Button btnCalcular;
    }
}

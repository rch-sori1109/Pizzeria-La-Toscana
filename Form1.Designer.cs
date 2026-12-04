namespace Soriano_Rachell_LaToscona
{
    partial class FrmLaToscana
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
            lblRegistro = new Label();
            lblEncabezado = new Label();
            lblDatos = new Label();
            lblNombre = new Label();
            lblTelefono = new Label();
            lblTamaño = new Label();
            lblCantidad = new Label();
            lblTituloSubtotal = new Label();
            lblTituloDescuento = new Label();
            lblTituloRecargo = new Label();
            lblTituloTotal = new Label();
            lblSubtotal = new Label();
            lblDescuento = new Label();
            grpCliente = new GroupBox();
            nudCantidad = new NumericUpDown();
            txtTelefono = new TextBox();
            txtNombre = new TextBox();
            grpTamaño = new GroupBox();
            rdbFamiliar = new RadioButton();
            rdbMediana = new RadioButton();
            rdbPersonal = new RadioButton();
            grpExtras = new GroupBox();
            chkVegetales = new CheckBox();
            chkPeperoni = new CheckBox();
            chkQuesoExtra = new CheckBox();
            lblExtras = new Label();
            grpEntrega = new GroupBox();
            rdbLocal = new RadioButton();
            rdbDomicilio = new RadioButton();
            rdbLlevar = new RadioButton();
            lblEntrega = new Label();
            pnlResumen = new Panel();
            lblTotal = new Label();
            lblRecargo = new Label();
            pnlBotones = new Panel();
            btnSalir = new Button();
            btnLimpiar = new Button();
            btnCalcular = new Button();
            pnlEncabezado.SuspendLayout();
            grpCliente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            grpTamaño.SuspendLayout();
            grpExtras.SuspendLayout();
            grpEntrega.SuspendLayout();
            pnlResumen.SuspendLayout();
            pnlBotones.SuspendLayout();
            SuspendLayout();
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.Maroon;
            pnlEncabezado.Controls.Add(lblRegistro);
            pnlEncabezado.Controls.Add(lblEncabezado);
            pnlEncabezado.Location = new Point(25, 23);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(943, 83);
            pnlEncabezado.TabIndex = 0;
            // 
            // lblRegistro
            // 
            lblRegistro.AutoSize = true;
            lblRegistro.ForeColor = SystemColors.Window;
            lblRegistro.Location = new Point(412, 49);
            lblRegistro.Name = "lblRegistro";
            lblRegistro.Size = new Size(170, 25);
            lblRegistro.TabIndex = 1;
            lblRegistro.Text = "Registro de Pedidos";
            // 
            // lblEncabezado
            // 
            lblEncabezado.AutoSize = true;
            lblEncabezado.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEncabezado.ForeColor = SystemColors.Window;
            lblEncabezado.Location = new Point(332, 11);
            lblEncabezado.Name = "lblEncabezado";
            lblEncabezado.Size = new Size(321, 38);
            lblEncabezado.TabIndex = 0;
            lblEncabezado.Text = "PIZZERIA LA TOSCANA";
            // 
            // lblDatos
            // 
            lblDatos.AutoSize = true;
            lblDatos.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDatos.ForeColor = Color.Maroon;
            lblDatos.Location = new Point(16, 0);
            lblDatos.Name = "lblDatos";
            lblDatos.Size = new Size(156, 25);
            lblDatos.TabIndex = 1;
            lblDatos.Text = "Datos del pedido";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(16, 48);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(163, 25);
            lblNombre.TabIndex = 2;
            lblNombre.Text = "Nombre completo:";
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(16, 99);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(83, 25);
            lblTelefono.TabIndex = 3;
            lblTelefono.Text = "Teléfono:";
            // 
            // lblTamaño
            // 
            lblTamaño.AutoSize = true;
            lblTamaño.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTamaño.ForeColor = Color.Maroon;
            lblTamaño.Location = new Point(15, 0);
            lblTamaño.Name = "lblTamaño";
            lblTamaño.Size = new Size(79, 25);
            lblTamaño.TabIndex = 4;
            lblTamaño.Text = "Tamaño";
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Location = new Point(479, 99);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(87, 25);
            lblCantidad.TabIndex = 5;
            lblCantidad.Text = "Cantidad:";
            // 
            // lblTituloSubtotal
            // 
            lblTituloSubtotal.AutoSize = true;
            lblTituloSubtotal.Location = new Point(16, 20);
            lblTituloSubtotal.Name = "lblTituloSubtotal";
            lblTituloSubtotal.Size = new Size(83, 25);
            lblTituloSubtotal.TabIndex = 6;
            lblTituloSubtotal.Text = "Subtotal:";
            // 
            // lblTituloDescuento
            // 
            lblTituloDescuento.AutoSize = true;
            lblTituloDescuento.Location = new Point(16, 60);
            lblTituloDescuento.Name = "lblTituloDescuento";
            lblTituloDescuento.Size = new Size(100, 25);
            lblTituloDescuento.TabIndex = 7;
            lblTituloDescuento.Text = "Descuento:";
            // 
            // lblTituloRecargo
            // 
            lblTituloRecargo.AutoSize = true;
            lblTituloRecargo.Location = new Point(15, 99);
            lblTituloRecargo.Name = "lblTituloRecargo";
            lblTituloRecargo.Size = new Size(80, 25);
            lblTituloRecargo.TabIndex = 8;
            lblTituloRecargo.Text = "Recargo:";
            // 
            // lblTituloTotal
            // 
            lblTituloTotal.AutoSize = true;
            lblTituloTotal.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTituloTotal.ForeColor = Color.Maroon;
            lblTituloTotal.Location = new Point(16, 136);
            lblTituloTotal.Name = "lblTituloTotal";
            lblTituloTotal.Size = new Size(184, 30);
            lblTituloTotal.TabIndex = 9;
            lblTituloTotal.Text = "TOTAL A PAGAR:";
            // 
            // lblSubtotal
            // 
            lblSubtotal.AutoSize = true;
            lblSubtotal.Location = new Point(259, 20);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(80, 25);
            lblSubtotal.TabIndex = 10;
            lblSubtotal.Text = "RD$0.00";
            // 
            // lblDescuento
            // 
            lblDescuento.AutoSize = true;
            lblDescuento.Location = new Point(259, 60);
            lblDescuento.Name = "lblDescuento";
            lblDescuento.Size = new Size(80, 25);
            lblDescuento.TabIndex = 11;
            lblDescuento.Text = "RD$0.00";
            // 
            // grpCliente
            // 
            grpCliente.Controls.Add(nudCantidad);
            grpCliente.Controls.Add(txtTelefono);
            grpCliente.Controls.Add(txtNombre);
            grpCliente.Controls.Add(lblDatos);
            grpCliente.Controls.Add(lblNombre);
            grpCliente.Controls.Add(lblTelefono);
            grpCliente.Controls.Add(lblCantidad);
            grpCliente.Location = new Point(25, 123);
            grpCliente.Name = "grpCliente";
            grpCliente.Size = new Size(943, 150);
            grpCliente.TabIndex = 12;
            grpCliente.TabStop = false;
            // 
            // nudCantidad
            // 
            nudCantidad.Location = new Point(572, 96);
            nudCantidad.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            nudCantidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(180, 31);
            nudCantidad.TabIndex = 6;
            nudCantidad.Value = new decimal(new int[] { 1, 0, 0, 0 });
            nudCantidad.ValueChanged += nudCantidad_ValueChanged;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(185, 96);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(267, 31);
            txtTelefono.TabIndex = 5;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(185, 42);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(726, 31);
            txtNombre.TabIndex = 4;
            // 
            // grpTamaño
            // 
            grpTamaño.Controls.Add(rdbFamiliar);
            grpTamaño.Controls.Add(rdbMediana);
            grpTamaño.Controls.Add(rdbPersonal);
            grpTamaño.Controls.Add(lblTamaño);
            grpTamaño.Location = new Point(25, 279);
            grpTamaño.Name = "grpTamaño";
            grpTamaño.Size = new Size(303, 158);
            grpTamaño.TabIndex = 13;
            grpTamaño.TabStop = false;
            // 
            // rdbFamiliar
            // 
            rdbFamiliar.AutoSize = true;
            rdbFamiliar.Location = new Point(15, 110);
            rdbFamiliar.Name = "rdbFamiliar";
            rdbFamiliar.Size = new Size(97, 29);
            rdbFamiliar.TabIndex = 7;
            rdbFamiliar.TabStop = true;
            rdbFamiliar.Text = "Familiar";
            rdbFamiliar.UseVisualStyleBackColor = true;
            // 
            // rdbMediana
            // 
            rdbMediana.AutoSize = true;
            rdbMediana.Location = new Point(15, 75);
            rdbMediana.Name = "rdbMediana";
            rdbMediana.Size = new Size(105, 29);
            rdbMediana.TabIndex = 6;
            rdbMediana.TabStop = true;
            rdbMediana.Text = "Mediana";
            rdbMediana.UseVisualStyleBackColor = true;
            // 
            // rdbPersonal
            // 
            rdbPersonal.AutoSize = true;
            rdbPersonal.Location = new Point(15, 40);
            rdbPersonal.Name = "rdbPersonal";
            rdbPersonal.Size = new Size(103, 29);
            rdbPersonal.TabIndex = 5;
            rdbPersonal.TabStop = true;
            rdbPersonal.Text = "Personal";
            rdbPersonal.UseVisualStyleBackColor = true;
            // 
            // grpExtras
            // 
            grpExtras.Controls.Add(chkVegetales);
            grpExtras.Controls.Add(chkPeperoni);
            grpExtras.Controls.Add(chkQuesoExtra);
            grpExtras.Controls.Add(lblExtras);
            grpExtras.Enabled = false;
            grpExtras.Location = new Point(346, 279);
            grpExtras.Name = "grpExtras";
            grpExtras.Size = new Size(313, 158);
            grpExtras.TabIndex = 14;
            grpExtras.TabStop = false;
            // 
            // chkVegetales
            // 
            chkVegetales.AutoSize = true;
            chkVegetales.Location = new Point(15, 110);
            chkVegetales.Name = "chkVegetales";
            chkVegetales.Size = new Size(113, 29);
            chkVegetales.TabIndex = 10;
            chkVegetales.Text = "Vegetales";
            chkVegetales.UseVisualStyleBackColor = true;
            // 
            // chkPeperoni
            // 
            chkPeperoni.AutoSize = true;
            chkPeperoni.Location = new Point(15, 76);
            chkPeperoni.Name = "chkPeperoni";
            chkPeperoni.Size = new Size(107, 29);
            chkPeperoni.TabIndex = 9;
            chkPeperoni.Text = "Peperoni";
            chkPeperoni.UseVisualStyleBackColor = true;
            // 
            // chkQuesoExtra
            // 
            chkQuesoExtra.AutoSize = true;
            chkQuesoExtra.Location = new Point(15, 41);
            chkQuesoExtra.Name = "chkQuesoExtra";
            chkQuesoExtra.Size = new Size(133, 29);
            chkQuesoExtra.TabIndex = 8;
            chkQuesoExtra.Text = "Queso Extra";
            chkQuesoExtra.UseVisualStyleBackColor = true;
            // 
            // lblExtras
            // 
            lblExtras.AutoSize = true;
            lblExtras.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblExtras.ForeColor = Color.Maroon;
            lblExtras.Location = new Point(15, 0);
            lblExtras.Name = "lblExtras";
            lblExtras.Size = new Size(64, 25);
            lblExtras.TabIndex = 4;
            lblExtras.Text = "Extras";
            // 
            // grpEntrega
            // 
            grpEntrega.Controls.Add(rdbLocal);
            grpEntrega.Controls.Add(rdbDomicilio);
            grpEntrega.Controls.Add(rdbLlevar);
            grpEntrega.Controls.Add(lblEntrega);
            grpEntrega.Location = new Point(678, 279);
            grpEntrega.Name = "grpEntrega";
            grpEntrega.Size = new Size(290, 158);
            grpEntrega.TabIndex = 15;
            grpEntrega.TabStop = false;
            // 
            // rdbLocal
            // 
            rdbLocal.AutoSize = true;
            rdbLocal.Location = new Point(15, 110);
            rdbLocal.Name = "rdbLocal";
            rdbLocal.Size = new Size(119, 29);
            rdbLocal.TabIndex = 7;
            rdbLocal.TabStop = true;
            rdbLocal.Text = "En el Local";
            rdbLocal.UseVisualStyleBackColor = true;
            // 
            // rdbDomicilio
            // 
            rdbDomicilio.AutoSize = true;
            rdbDomicilio.Location = new Point(15, 75);
            rdbDomicilio.Name = "rdbDomicilio";
            rdbDomicilio.Size = new Size(127, 29);
            rdbDomicilio.TabIndex = 6;
            rdbDomicilio.TabStop = true;
            rdbDomicilio.Text = "A domicilio";
            rdbDomicilio.UseVisualStyleBackColor = true;
            // 
            // rdbLlevar
            // 
            rdbLlevar.AutoSize = true;
            rdbLlevar.Location = new Point(15, 40);
            rdbLlevar.Name = "rdbLlevar";
            rdbLlevar.Size = new Size(120, 29);
            rdbLlevar.TabIndex = 5;
            rdbLlevar.TabStop = true;
            rdbLlevar.Text = "Para Llevar";
            rdbLlevar.UseVisualStyleBackColor = true;
            // 
            // lblEntrega
            // 
            lblEntrega.AutoSize = true;
            lblEntrega.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEntrega.ForeColor = Color.Maroon;
            lblEntrega.Location = new Point(15, 0);
            lblEntrega.Name = "lblEntrega";
            lblEntrega.Size = new Size(78, 25);
            lblEntrega.TabIndex = 4;
            lblEntrega.Text = "Entrega";
            // 
            // pnlResumen
            // 
            pnlResumen.BackColor = Color.MistyRose;
            pnlResumen.Controls.Add(lblTotal);
            pnlResumen.Controls.Add(lblRecargo);
            pnlResumen.Controls.Add(lblTituloSubtotal);
            pnlResumen.Controls.Add(lblTituloDescuento);
            pnlResumen.Controls.Add(lblDescuento);
            pnlResumen.Controls.Add(lblTituloRecargo);
            pnlResumen.Controls.Add(lblSubtotal);
            pnlResumen.Controls.Add(lblTituloTotal);
            pnlResumen.Location = new Point(25, 468);
            pnlResumen.Name = "pnlResumen";
            pnlResumen.Size = new Size(943, 182);
            pnlResumen.TabIndex = 16;
            pnlResumen.Visible = false;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.ForeColor = Color.Maroon;
            lblTotal.Location = new Point(259, 136);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(101, 30);
            lblTotal.TabIndex = 13;
            lblTotal.Text = "RD$0.00";
            // 
            // lblRecargo
            // 
            lblRecargo.AutoSize = true;
            lblRecargo.Location = new Point(259, 99);
            lblRecargo.Name = "lblRecargo";
            lblRecargo.Size = new Size(80, 25);
            lblRecargo.TabIndex = 12;
            lblRecargo.Text = "RD$0.00";
            // 
            // pnlBotones
            // 
            pnlBotones.BackColor = Color.Bisque;
            pnlBotones.Controls.Add(btnSalir);
            pnlBotones.Controls.Add(btnLimpiar);
            pnlBotones.Controls.Add(btnCalcular);
            pnlBotones.Location = new Point(25, 670);
            pnlBotones.Name = "pnlBotones";
            pnlBotones.Size = new Size(943, 86);
            pnlBotones.TabIndex = 17;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(668, 26);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(219, 34);
            btnSalir.TabIndex = 2;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(363, 26);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(219, 34);
            btnLimpiar.TabIndex = 1;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            // 
            // btnCalcular
            // 
            btnCalcular.Location = new Point(60, 26);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(219, 34);
            btnCalcular.TabIndex = 0;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = true;
            // 
            // FrmLaToscana
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(980, 768);
            Controls.Add(pnlBotones);
            Controls.Add(grpEntrega);
            Controls.Add(grpExtras);
            Controls.Add(pnlEncabezado);
            Controls.Add(grpCliente);
            Controls.Add(grpTamaño);
            Controls.Add(pnlResumen);
            Name = "FrmLaToscana";
            Text = "La Toscana - Pedidos";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            grpCliente.ResumeLayout(false);
            grpCliente.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            grpTamaño.ResumeLayout(false);
            grpTamaño.PerformLayout();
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

        private Panel pnlEncabezado;
        private Label lblEncabezado;
        private Label lblRegistro;
        private Label lblDatos;
        private Label lblNombre;
        private Label lblTelefono;
        private Label lblTamaño;
        private Label lblCantidad;
        private Label lblTituloSubtotal;
        private Label lblTituloDescuento;
        private Label lblTituloRecargo;
        private Label lblTituloTotal;
        private Label lblSubtotal;
        private Label lblDescuento;
        private GroupBox grpCliente;
        private GroupBox grpTamaño;
        private RadioButton rdbMediana;
        private RadioButton rdbPersonal;
        private RadioButton rdbFamiliar;
        private GroupBox grpExtras;
        private Label lblExtras;
        private GroupBox grpEntrega;
        private RadioButton rdbLocal;
        private RadioButton rdbDomicilio;
        private RadioButton rdbLlevar;
        private Label lblEntrega;
        private TextBox txtTelefono;
        private TextBox txtNombre;
        private NumericUpDown nudCantidad;
        private Panel pnlResumen;
        private Label lblTotal;
        private Label lblRecargo;
        private Panel pnlBotones;
        private Button btnSalir;
        private Button btnLimpiar;
        private Button btnCalcular;
        private CheckBox chkVegetales;
        private CheckBox chkPeperoni;
        private CheckBox chkQuesoExtra;
    }
}

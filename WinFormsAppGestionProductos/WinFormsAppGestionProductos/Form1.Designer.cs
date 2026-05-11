namespace WinFormsAppGestionProductos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            lblTitulo = new Label();
            txtNombre = new TextBox();
            txtCategoria = new TextBox();
            txtPrecio = new TextBox();
            btnAgregar = new Button();
            btnFiltrar = new Button();
            btnLimpiarFiltro = new Button();
            btnEliminar = new Button();
            grpAgregar = new GroupBox();
            cmbCategoria = new ComboBox();
            dgvProductos = new DataGridView();
            lblPromedio = new Label();
            pictureBox1 = new PictureBox();
            grpAgregar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(97, 23);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(340, 38);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "App Gestión de Productos";
            lblTitulo.Click += label1_Click;
            // 
            // txtNombre
            // 
            txtNombre.ForeColor = SystemColors.InfoText;
            txtNombre.Location = new Point(6, 26);
            txtNombre.Name = "txtNombre";
            txtNombre.PlaceholderText = "Nombre";
            txtNombre.Size = new Size(286, 27);
            txtNombre.TabIndex = 1;
            // 
            // txtCategoria
            // 
            txtCategoria.ForeColor = SystemColors.InfoText;
            txtCategoria.Location = new Point(6, 92);
            txtCategoria.Name = "txtCategoria";
            txtCategoria.PlaceholderText = "Categoría";
            txtCategoria.Size = new Size(286, 27);
            txtCategoria.TabIndex = 2;
            // 
            // txtPrecio
            // 
            txtPrecio.ForeColor = SystemColors.InfoText;
            txtPrecio.Location = new Point(6, 59);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.PlaceholderText = "Precio";
            txtPrecio.Size = new Size(286, 27);
            txtPrecio.TabIndex = 3;
            // 
            // btnAgregar
            // 
            btnAgregar.BackColor = Color.White;
            btnAgregar.BackgroundImageLayout = ImageLayout.None;
            btnAgregar.FlatAppearance.BorderSize = 4;
            btnAgregar.Location = new Point(310, 26);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(94, 29);
            btnAgregar.TabIndex = 4;
            btnAgregar.Text = "+ Agregar producto";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnFiltrar
            // 
            btnFiltrar.Location = new Point(304, 229);
            btnFiltrar.Name = "btnFiltrar";
            btnFiltrar.Size = new Size(94, 29);
            btnFiltrar.TabIndex = 5;
            btnFiltrar.Text = "Filtrar";
            btnFiltrar.UseVisualStyleBackColor = true;
            btnFiltrar.Click += btnFiltrar_Click;
            // 
            // btnLimpiarFiltro
            // 
            btnLimpiarFiltro.Location = new Point(415, 229);
            btnLimpiarFiltro.Name = "btnLimpiarFiltro";
            btnLimpiarFiltro.Size = new Size(94, 29);
            btnLimpiarFiltro.TabIndex = 6;
            btnLimpiarFiltro.Text = "Limpiar";
            btnLimpiarFiltro.UseVisualStyleBackColor = true;
            btnLimpiarFiltro.Click += btnLimpiarFiltro_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(536, 261);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(94, 29);
            btnEliminar.TabIndex = 7;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // grpAgregar
            // 
            grpAgregar.Controls.Add(txtNombre);
            grpAgregar.Controls.Add(txtPrecio);
            grpAgregar.Controls.Add(txtCategoria);
            grpAgregar.Controls.Add(btnAgregar);
            grpAgregar.Location = new Point(24, 73);
            grpAgregar.Name = "grpAgregar";
            grpAgregar.Size = new Size(421, 133);
            grpAgregar.TabIndex = 8;
            grpAgregar.TabStop = false;
            grpAgregar.Text = "Agregar Producto";
            grpAgregar.Enter += grpAgregar_Enter;
            // 
            // cmbCategoria
            // 
            cmbCategoria.FormattingEnabled = true;
            cmbCategoria.Location = new Point(24, 229);
            cmbCategoria.Name = "cmbCategoria";
            cmbCategoria.Size = new Size(259, 28);
            cmbCategoria.TabIndex = 0;
            cmbCategoria.SelectedIndexChanged += cmbCategoria_SelectedIndexChanged;
            // 
            // dgvProductos
            // 
            dgvProductos.AllowUserToAddRows = false;
            dgvProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProductos.Location = new Point(24, 304);
            dgvProductos.MultiSelect = false;
            dgvProductos.Name = "dgvProductos";
            dgvProductos.ReadOnly = true;
            dgvProductos.RowHeadersVisible = false;
            dgvProductos.RowHeadersWidth = 51;
            dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductos.Size = new Size(606, 289);
            dgvProductos.TabIndex = 9;
            // 
            // lblPromedio
            // 
            lblPromedio.AutoSize = true;
            lblPromedio.Location = new Point(24, 265);
            lblPromedio.Name = "lblPromedio";
            lblPromedio.Size = new Size(154, 20);
            lblPromedio.TabIndex = 10;
            lblPromedio.Text = "Precio promedio: N/A";
            lblPromedio.Click += label1_Click_1;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = Properties.Resources.jigglypuff;
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(30, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(61, 62);
            pictureBox1.TabIndex = 11;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LavenderBlush;
            ClientSize = new Size(653, 614);
            Controls.Add(pictureBox1);
            Controls.Add(lblPromedio);
            Controls.Add(dgvProductos);
            Controls.Add(cmbCategoria);
            Controls.Add(grpAgregar);
            Controls.Add(btnEliminar);
            Controls.Add(btnLimpiarFiltro);
            Controls.Add(btnFiltrar);
            Controls.Add(lblTitulo);
            ForeColor = SystemColors.ActiveCaptionText;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "App Gestión de Productos";
            Load += Form1_Load;
            grpAgregar.ResumeLayout(false);
            grpAgregar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private TextBox txtNombre;
        private TextBox txtCategoria;
        private TextBox txtPrecio;
        private Button btnAgregar;
        private Button btnFiltrar;
        private Button btnLimpiarFiltro;
        private Button btnEliminar;
        private GroupBox grpAgregar;
        private ComboBox cmbCategoria;
        private DataGridView dgvProductos;
        private Label lblPromedio;
        private PictureBox pictureBox1;
    }
}

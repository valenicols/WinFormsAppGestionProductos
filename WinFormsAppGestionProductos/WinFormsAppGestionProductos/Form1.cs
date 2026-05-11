namespace WinFormsAppGestionProductos
{
    public partial class Form1 : Form
    {

        private readonly List<Producto> _productos = new();
        private int _nextId = 1;
        private string _filtroCategoria = string.Empty;

        public Form1()
        {
            InitializeComponent();
            RefrescarLista();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            string precioTexto = txtPrecio.Text.Trim();
            string categoria = txtCategoria.Text.Trim();

            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("El nombre no puede estar vacío", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (nombre.Length < 2 || nombre.Length > 20)
            {
                MessageBox.Show("El nombre debe tener entre 2 y 20 caracteres", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!decimal.TryParse(precioTexto, out decimal precio) || precio < 1 || precio > 1_000_000)
            {
                MessageBox.Show("El precio debe ser entre 1.00 y 1,000,000.00", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(categoria))
            {
                MessageBox.Show("La categoría no puede estar vacía", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (categoria.Length > 20)
            {
                MessageBox.Show("La categoría debe tener máximo 20 caracteres", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _productos.Add(new Producto
            {
                Id = _nextId++,
                Nombre = nombre,
                Precio = precio,
                Categoria = categoria
            });

            txtNombre.Clear();
            txtPrecio.Clear();
            txtCategoria.Clear();
            txtNombre.Focus();

            RefrescarLista();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona un producto de la lista para eliminar", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = (int)dgvProductos.SelectedRows[0].Cells["Id"].Value;
            var producto = _productos.FirstOrDefault(p => p.Id == id);
            if (producto != null)
            {
                _productos.Remove(producto);
                RefrescarLista();
            }
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            _filtroCategoria = cmbCategoria.SelectedItem?.ToString() ?? string.Empty;
            RefrescarLista();
        }

        private void btnLimpiarFiltro_Click(object sender, EventArgs e)
        {
            _filtroCategoria = string.Empty;
            cmbCategoria.SelectedIndex = -1;
            RefrescarLista();
        }

        private void RefrescarLista()
        {
            var lista = string.IsNullOrEmpty(_filtroCategoria)
                ? _productos
                : _productos.Where(p => p.Categoria == _filtroCategoria).ToList();

            dgvProductos.DataSource = null;
            dgvProductos.DataSource = lista
                .Select(p => new
                {
                    p.Id,
                    p.Nombre,
                    Precio = p.Precio.ToString("C"),
                    p.Categoria
                })
                .ToList();

            if (dgvProductos.Columns.Count > 0)
            {
                dgvProductos.Columns["Id"].FillWeight = 8;
                dgvProductos.Columns["Nombre"].FillWeight = 36;
                dgvProductos.Columns["Precio"].FillWeight = 22;
                dgvProductos.Columns["Categoria"].FillWeight = 34;
            }

            lblPromedio.Text = lista.Any()
                ? $"Precio promedio: {lista.Average(p => p.Precio):C}"
                : "Precio promedio: N/A";

            string? seleccionActual = cmbCategoria.SelectedItem?.ToString();
            cmbCategoria.Items.Clear();
            foreach (var cat in _productos.Select(p => p.Categoria).Distinct().OrderBy(c => c))
                cmbCategoria.Items.Add(cat);

            if (seleccionActual != null && cmbCategoria.Items.Contains(seleccionActual))
                cmbCategoria.SelectedItem = seleccionActual;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void cmbCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void grpAgregar_Enter(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}

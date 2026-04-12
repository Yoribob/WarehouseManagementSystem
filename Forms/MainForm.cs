using WarehouseManagementSystem.Models;
using WarehouseManagementSystem.Repositories;

namespace WarehouseManagementSystem.Forms
{
    public partial class MainForm : Form
    {
        private readonly ProductRepository _productRepo;
        private readonly SupplierRepository _supplierRepo;
        private readonly CustomerRepository _customerRepo;

        private TabControl _tabControl;

        private DataGridView _productsGrid;
        private TextBox _txtProdName, _txtProdSKU, _txtProdUnit, _txtProdMinQty, _txtProdPrice, _txtProdQty;
        private Button _btnProdAdd, _btnProdUpdate, _btnProdDelete, _btnProdClear;
        private Label _lblProdId;

        private DataGridView _suppliersGrid;
        private TextBox _txtSupName, _txtSupPhone, _txtSupEmail, _txtSupAddress;
        private Button _btnSupAdd, _btnSupUpdate, _btnSupDelete, _btnSupClear;
        private Label _lblSupId;

        private DataGridView _customersGrid;
        private TextBox _txtCustName, _txtCustPhone, _txtCustEmail;
        private Button _btnCustAdd, _btnCustUpdate, _btnCustDelete, _btnCustClear;
        private Label _lblCustId;

        public MainForm(ProductRepository productRepo, SupplierRepository supplierRepo, CustomerRepository customerRepo)
        {
            _productRepo = productRepo;
            _supplierRepo = supplierRepo;
            _customerRepo = customerRepo;

            this.Text = "Система управління складом";
            this.Size = new Size(1280, 720);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(900, 600);

            InitializeComponents();
            LoadAllData();
        }

        private void InitializeComponents()
        {
            _tabControl = new TabControl { Dock = DockStyle.Fill };

            _tabControl.TabPages.Add(CreateProductsTab());
            _tabControl.TabPages.Add(CreateSuppliersTab());
            _tabControl.TabPages.Add(CreateCustomersTab());

            this.Controls.Add(_tabControl);
        }

        private TabPage CreateProductsTab()
        {
            var tab = new TabPage("Товари");
            var splitContainer = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                SplitterDistance = 800
            };

            _productsGrid = CreateDataGridView();
            _productsGrid.Columns.Add("Id", "ID");
            _productsGrid.Columns.Add("Name", "Назва");
            _productsGrid.Columns.Add("SKU", "Артикул");
            _productsGrid.Columns.Add("Unit", "Од. вим.");
            _productsGrid.Columns.Add("Quantity", "Залишок");
            _productsGrid.Columns.Add("MinQuantity", "Мін. залишок");
            _productsGrid.Columns.Add("Price", "Ціна");
            _productsGrid.SelectionChanged += ProductsGrid_SelectionChanged;
            _productsGrid.KeyDown += ProductsGrid_KeyDown;
            splitContainer.Panel1.Controls.Add(_productsGrid);

            var panel = CreateFormPanel();
            _lblProdId = new Label { Text = "ID: (новий)", Dock = DockStyle.Top, Height = 25, ForeColor = Color.Gray };

            _txtProdName = CreateTextBox("Назва товару", panel, "Назва:");
            _txtProdSKU = CreateTextBox("Артикул", panel, "Артикул:");
            _txtProdUnit = CreateTextBox("кг", panel, "Од. вим.:");
            _txtProdMinQty = CreateTextBox("0", panel, "Мін. залишок:");
            _txtProdPrice = CreateTextBox("0.00", panel, "Ціна:");
            _txtProdQty = CreateTextBox("0", panel, "Поточний залишок:");

            var btnPanel = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 40, FlowDirection = FlowDirection.LeftToRight };
            _btnProdAdd = CreateButton("Додати", Color.FromArgb(76, 153, 76));
            _btnProdUpdate = CreateButton("Оновити", Color.FromArgb(51, 122, 183));
            _btnProdDelete = CreateButton("Видалити", Color.FromArgb(192, 57, 43));
            _btnProdClear = CreateButton("Очистити", Color.Gray);

            _btnProdAdd.Click += BtnProdAdd_Click;
            _btnProdUpdate.Click += BtnProdUpdate_Click;
            _btnProdDelete.Click += BtnProdDelete_Click;
            _btnProdClear.Click += (s, e) => ClearProductForm();

            btnPanel.Controls.AddRange(new Control[] { _btnProdAdd, _btnProdUpdate, _btnProdDelete, _btnProdClear });

            panel.Controls.Add(_lblProdId);
            panel.Controls.Add(btnPanel);

            splitContainer.Panel2.Controls.Add(panel);
            tab.Controls.Add(splitContainer);
            return tab;
        }

        private void ProductsGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (_productsGrid.SelectedRows.Count == 0) return;
            var row = _productsGrid.SelectedRows[0];
            _lblProdId.Text = $"ID: {row.Cells["Id"].Value}";
            _txtProdName.Text = row.Cells["Name"].Value?.ToString();
            _txtProdSKU.Text = row.Cells["SKU"].Value?.ToString();
            _txtProdUnit.Text = row.Cells["Unit"].Value?.ToString();
            _txtProdQty.Text = row.Cells["Quantity"].Value?.ToString();
            _txtProdMinQty.Text = row.Cells["MinQuantity"].Value?.ToString();
            _txtProdPrice.Text = row.Cells["Price"].Value?.ToString();
        }

        private void BtnProdAdd_Click(object sender, EventArgs e)
        {
            try
            {
                var products = _productRepo.GetAll();
                int newId = products.Count > 0 ? products[products.Count - 1].Id + 1 : 1;
                var product = new Product(
                    newId,
                    _txtProdName.Text.Trim(),
                    _txtProdSKU.Text.Trim(),
                    1,
                    _txtProdUnit.Text.Trim(),
                    decimal.Parse(_txtProdMinQty.Text),
                    decimal.Parse(_txtProdPrice.Text)
                );
                product.Quantity = decimal.Parse(_txtProdQty.Text);
                _productRepo.Add(product);
                RefreshProductsGrid();
                ClearProductForm();
                ShowSuccess("Товар успішно додано!");
            }
            catch (Exception ex) { ShowError(ex.Message); }
        }

        private void BtnProdUpdate_Click(object sender, EventArgs e)
        {
            if (_productsGrid.SelectedRows.Count == 0) { ShowError("Оберіть товар для оновлення."); return; }
            try
            {
                int id = (int)_productsGrid.SelectedRows[0].Cells["Id"].Value;
                var product = new Product(
                    id,
                    _txtProdName.Text.Trim(),
                    _txtProdSKU.Text.Trim(),
                    1,
                    _txtProdUnit.Text.Trim(),
                    decimal.Parse(_txtProdMinQty.Text),
                    decimal.Parse(_txtProdPrice.Text)
                );
                product.Quantity = decimal.Parse(_txtProdQty.Text);
                _productRepo.Update(product);
                RefreshProductsGrid();
                ShowSuccess("Товар успішно оновлено!");
            }
            catch (Exception ex) { ShowError(ex.Message); }
        }

        private void BtnProdDelete_Click(object sender, EventArgs e)
        {
            if (_productsGrid.SelectedRows.Count == 0) { ShowError("Оберіть товар для видалення."); return; }
            int id = (int)_productsGrid.SelectedRows[0].Cells["Id"].Value;
            var confirm = MessageBox.Show($"Видалити товар ID={id}?", "Підтвердження", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm == DialogResult.Yes)
            {
                _productRepo.Delete(id);
                RefreshProductsGrid();
                ClearProductForm();
                ShowSuccess("Товар видалено.");
            }
        }

        private void ProductsGrid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                BtnProdDelete_Click(sender, e);
                e.Handled = true;
            }
        }

        private void ClearProductForm()
        {
            _lblProdId.Text = "ID: (новий)";
            _txtProdName.Clear(); _txtProdSKU.Clear(); _txtProdUnit.Text = "кг";
            _txtProdMinQty.Text = "0"; _txtProdPrice.Text = "0.00"; _txtProdQty.Text = "0";
            _productsGrid.ClearSelection();
        }

        private void RefreshProductsGrid()
        {
            _productsGrid.Rows.Clear();
            foreach (var p in _productRepo.GetAll())
                _productsGrid.Rows.Add(p.Id, p.Name, p.SKU, p.Unit, p.Quantity, p.MinQuantity, p.Price);
        }

        private TabPage CreateSuppliersTab()
        {
            var tab = new TabPage("Постачальники");
            var splitContainer = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Vertical, SplitterDistance = 800 };

            _suppliersGrid = CreateDataGridView();
            _suppliersGrid.Columns.Add("Id", "ID");
            _suppliersGrid.Columns.Add("Name", "Назва");
            _suppliersGrid.Columns.Add("Phone", "Телефон");
            _suppliersGrid.Columns.Add("Email", "Email");
            _suppliersGrid.Columns.Add("Address", "Адреса");
            _suppliersGrid.SelectionChanged += SuppliersGrid_SelectionChanged;
            _suppliersGrid.KeyDown += SuppliersGrid_KeyDown;
            splitContainer.Panel1.Controls.Add(_suppliersGrid);

            var panel = CreateFormPanel();
            _lblSupId = new Label { Text = "ID: (новий)", Dock = DockStyle.Top, Height = 25, ForeColor = Color.Gray };
            _txtSupName = CreateTextBox("Назва постачальника", panel, "Назва:");
            _txtSupPhone = CreateTextBox("+380XXXXXXXXX", panel, "Телефон:");
            _txtSupEmail = CreateTextBox("email@example.com", panel, "Email:");
            _txtSupAddress = CreateTextBox("Адреса", panel, "Адреса:");

            var btnPanel = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 40 };
            _btnSupAdd = CreateButton("Додати", Color.FromArgb(76, 153, 76));
            _btnSupUpdate = CreateButton("Оновити", Color.FromArgb(51, 122, 183));
            _btnSupDelete = CreateButton("Видалити", Color.FromArgb(192, 57, 43));
            _btnSupClear = CreateButton("Очистити", Color.Gray);
            _btnSupAdd.Click += BtnSupAdd_Click;
            _btnSupUpdate.Click += BtnSupUpdate_Click;
            _btnSupDelete.Click += BtnSupDelete_Click;
            _btnSupClear.Click += (s, e) => ClearSupplierForm();
            btnPanel.Controls.AddRange(new Control[] { _btnSupAdd, _btnSupUpdate, _btnSupDelete, _btnSupClear });

            panel.Controls.Add(_lblSupId);
            panel.Controls.Add(btnPanel);
            splitContainer.Panel2.Controls.Add(panel);
            tab.Controls.Add(splitContainer);
            return tab;
        }

        private void SuppliersGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (_suppliersGrid.SelectedRows.Count == 0) return;
            var row = _suppliersGrid.SelectedRows[0];
            _lblSupId.Text = $"ID: {row.Cells["Id"].Value}";
            _txtSupName.Text = row.Cells["Name"].Value?.ToString();
            _txtSupPhone.Text = row.Cells["Phone"].Value?.ToString();
            _txtSupEmail.Text = row.Cells["Email"].Value?.ToString();
            _txtSupAddress.Text = row.Cells["Address"].Value?.ToString();
        }

        private void BtnSupAdd_Click(object sender, EventArgs e)
        {
            try
            {
                var list = _supplierRepo.GetAll();
                int newId = list.Count > 0 ? list[list.Count - 1].Id + 1 : 1;
                _supplierRepo.Add(new Supplier(newId, _txtSupName.Text.Trim(), _txtSupPhone.Text.Trim(), _txtSupEmail.Text.Trim(), _txtSupAddress.Text.Trim()));
                RefreshSuppliersGrid();
                ClearSupplierForm();
                ShowSuccess("Постачальника додано!");
            }
            catch (Exception ex) { ShowError(ex.Message); }
        }

        private void BtnSupUpdate_Click(object sender, EventArgs e)
        {
            if (_suppliersGrid.SelectedRows.Count == 0) { ShowError("Оберіть постачальника."); return; }
            try
            {
                int id = (int)_suppliersGrid.SelectedRows[0].Cells["Id"].Value;
                _supplierRepo.Update(new Supplier(id, _txtSupName.Text.Trim(), _txtSupPhone.Text.Trim(), _txtSupEmail.Text.Trim(), _txtSupAddress.Text.Trim()));
                RefreshSuppliersGrid();
                ShowSuccess("Постачальника оновлено!");
            }
            catch (Exception ex) { ShowError(ex.Message); }
        }

        private void BtnSupDelete_Click(object sender, EventArgs e)
        {
            if (_suppliersGrid.SelectedRows.Count == 0) { ShowError("Оберіть постачальника."); return; }
            int id = (int)_suppliersGrid.SelectedRows[0].Cells["Id"].Value;
            if (MessageBox.Show($"Видалити постачальника ID={id}?", "Підтвердження", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                _supplierRepo.Delete(id);
                RefreshSuppliersGrid();
                ClearSupplierForm();
                ShowSuccess("Постачальника видалено.");
            }
        }

        private void SuppliersGrid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                BtnSupDelete_Click(sender, e);
                e.Handled = true;
            }
        }

        private void ClearSupplierForm()
        {
            _lblSupId.Text = "ID: (новий)";
            _txtSupName.Clear(); _txtSupPhone.Clear(); _txtSupEmail.Clear(); _txtSupAddress.Clear();
            _suppliersGrid.ClearSelection();
        }

        private void RefreshSuppliersGrid()
        {
            _suppliersGrid.Rows.Clear();
            foreach (var s in _supplierRepo.GetAll())
                _suppliersGrid.Rows.Add(s.Id, s.Name, s.Phone, s.Email, s.Address);
        }

        private TabPage CreateCustomersTab()
        {
            var tab = new TabPage("Покупці");
            var splitContainer = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Vertical, SplitterDistance = 800 };

            _customersGrid = CreateDataGridView();
            _customersGrid.Columns.Add("Id", "ID");
            _customersGrid.Columns.Add("Name", "Назва");
            _customersGrid.Columns.Add("Phone", "Телефон");
            _customersGrid.Columns.Add("Email", "Email");
            _customersGrid.SelectionChanged += CustomersGrid_SelectionChanged;
            _customersGrid.KeyDown += CustomersGrid_KeyDown;
            splitContainer.Panel1.Controls.Add(_customersGrid);

            var panel = CreateFormPanel();
            _lblCustId = new Label { Text = "ID: (новий)", Dock = DockStyle.Top, Height = 25, ForeColor = Color.Gray };
            _txtCustName = CreateTextBox("Назва покупця", panel, "Назва:");
            _txtCustPhone = CreateTextBox("+380XXXXXXXXX", panel, "Телефон:");
            _txtCustEmail = CreateTextBox("email@example.com", panel, "Email:");

            var btnPanel = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 40 };
            _btnCustAdd = CreateButton("Додати", Color.FromArgb(76, 153, 76));
            _btnCustUpdate = CreateButton("Оновити", Color.FromArgb(51, 122, 183));
            _btnCustDelete = CreateButton("Видалити", Color.FromArgb(192, 57, 43));
            _btnCustClear = CreateButton("Очистити", Color.Gray);
            _btnCustAdd.Click += BtnCustAdd_Click;
            _btnCustUpdate.Click += BtnCustUpdate_Click;
            _btnCustDelete.Click += BtnCustDelete_Click;
            _btnCustClear.Click += (s, e) => ClearCustomerForm();
            btnPanel.Controls.AddRange(new Control[] { _btnCustAdd, _btnCustUpdate, _btnCustDelete, _btnCustClear });

            panel.Controls.Add(_lblCustId);
            panel.Controls.Add(btnPanel);
            splitContainer.Panel2.Controls.Add(panel);
            tab.Controls.Add(splitContainer);
            return tab;
        }

        private void CustomersGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (_customersGrid.SelectedRows.Count == 0) return;
            var row = _customersGrid.SelectedRows[0];
            _lblCustId.Text = $"ID: {row.Cells["Id"].Value}";
            _txtCustName.Text = row.Cells["Name"].Value?.ToString();
            _txtCustPhone.Text = row.Cells["Phone"].Value?.ToString();
            _txtCustEmail.Text = row.Cells["Email"].Value?.ToString();
        }

        private void BtnCustAdd_Click(object sender, EventArgs e)
        {
            try
            {
                var list = _customerRepo.GetAll();
                int newId = list.Count > 0 ? list[list.Count - 1].Id + 1 : 1;
                _customerRepo.Add(new Customer(newId, _txtCustName.Text.Trim(), _txtCustPhone.Text.Trim(), _txtCustEmail.Text.Trim()));
                RefreshCustomersGrid();
                ClearCustomerForm();
                ShowSuccess("Покупця додано!");
            }
            catch (Exception ex) { ShowError(ex.Message); }
        }

        private void BtnCustUpdate_Click(object sender, EventArgs e)
        {
            if (_customersGrid.SelectedRows.Count == 0) { ShowError("Оберіть покупця."); return; }
            try
            {
                int id = (int)_customersGrid.SelectedRows[0].Cells["Id"].Value;
                _customerRepo.Update(new Customer(id, _txtCustName.Text.Trim(), _txtCustPhone.Text.Trim(), _txtCustEmail.Text.Trim()));
                RefreshCustomersGrid();
                ShowSuccess("Покупця оновлено!");
            }
            catch (Exception ex) { ShowError(ex.Message); }
        }

        private void BtnCustDelete_Click(object sender, EventArgs e)
        {
            if (_customersGrid.SelectedRows.Count == 0) { ShowError("Оберіть покупця."); return; }
            int id = (int)_customersGrid.SelectedRows[0].Cells["Id"].Value;
            if (MessageBox.Show($"Видалити покупця ID={id}?", "Підтвердження", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                _customerRepo.Delete(id);
                RefreshCustomersGrid();
                ClearCustomerForm();
                ShowSuccess("Покупця видалено.");
            }
        }

        private void CustomersGrid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                BtnCustDelete_Click(sender, e);
                e.Handled = true;
            }
        }

        private void ClearCustomerForm()
        {
            _lblCustId.Text = "ID: (новий)";
            _txtCustName.Clear(); _txtCustPhone.Clear(); _txtCustEmail.Clear();
            _customersGrid.ClearSelection();
        }

        private void RefreshCustomersGrid()
        {
            _customersGrid.Rows.Clear();
            foreach (var c in _customerRepo.GetAll())
                _customersGrid.Rows.Add(c.Id, c.Name, c.Phone, c.Email);
        }

        private void LoadAllData()
        {
            RefreshProductsGrid();
            RefreshSuppliersGrid();
            RefreshCustomersGrid();
        }

        private DataGridView CreateDataGridView()
        {
            return new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(52, 73, 94),
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold)
                },
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("Segoe UI", 10),
                    SelectionBackColor = Color.FromArgb(52, 152, 219),
                    SelectionForeColor = Color.White
                }
            };
        }

        private Panel CreateFormPanel()
        {
            return new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10),
                BackColor = Color.FromArgb(245, 245, 245)
            };
        }

        private TextBox CreateTextBox(string placeholder, Panel parent, string labelText)
        {
            var label = new Label
            {
                Text = labelText,
                Dock = DockStyle.Top,
                Height = 20,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94)
            };
            var txt = new TextBox
            {
                Dock = DockStyle.Top,
                Height = 28,
                Font = new Font("Segoe UI", 10),
                Text = placeholder
            };
            parent.Controls.Add(label);
            parent.Controls.Add(txt);
            return txt;
        }

        private Button CreateButton(string text, Color backColor)
        {
            return new Button
            {
                Text = text,
                BackColor = backColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Width = 85,
                Height = 32,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
        }

        private void ShowSuccess(string msg) =>
            MessageBox.Show(msg, "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);

        private void ShowError(string msg) =>
            MessageBox.Show(msg, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
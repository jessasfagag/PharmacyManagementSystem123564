using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using System.Drawing;

namespace PharmacyManagementSystem
{
    public partial class Inventory : UserControl
    {
        private static List<Product> products = new List<Product>();
        private Archive archiveUC;
        private bool isArchiving = false;

        public static event Action OnProductsChanged;

        public Inventory(Archive archive)
        {
            InitializeComponent();
            archiveUC = archive;

            

            // Setup DataGridView
            productList.ColumnCount = 6;
            productList.Columns[0].HeaderText = "Medicine Name";
            productList.Columns[1].HeaderText = "Dosage";
            productList.Columns[2].HeaderText = "Quantity";
            productList.Columns[3].HeaderText = "Supplier";
            productList.Columns[4].HeaderText = "Expiration Date";
            productList.Columns[5].HeaderText = "Category";

            productList.RowPostPaint += ProductList_RowPostPaint;
            productList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            productList.MultiSelect = false;
            productList.ReadOnly = true;
            productList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Button events
            addProduct.Click += AddProduct_Click;
            editProduct.Click += EditProduct_Click;
            dltProduct.Click += DeleteProduct_Click;
            catProduct.SelectedIndexChanged += CatProduct_SelectedIndexChanged;
            arcProduct.Click += ArcProduct_Click;

            CategoriesManagement.OnCategoriesChanged += LoadCategories;
            LoadCategories();
            RefreshProductList();
        }

        private void ProductList_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            string rowNumber = (e.RowIndex + 1).ToString();
            var headerBounds = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, productList.Columns[0].Width, e.RowBounds.Height);
            TextRenderer.DrawText(e.Graphics, rowNumber, productList.Font, headerBounds, Color.Black,
                                  TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
        }

        private void LoadCategories()
        {
            catProduct.Items.Clear();
            var categories = CategoriesManagement.GetCategories();
            catProduct.Items.Add("All");
            catProduct.Items.AddRange(categories.ToArray());
            catProduct.SelectedIndex = 0;
        }

        private void RefreshProductList(string categoryFilter = null)
        {
            productList.Rows.Clear();
            IEnumerable<Product> list = products;

            if (!string.IsNullOrEmpty(categoryFilter) && categoryFilter != "All")
                list = list.Where(p => p.Category == categoryFilter);

            list = list.OrderBy(p => p.Name);

            foreach (var p in list)
                productList.Rows.Add(p.Name, p.Dosage, p.Quantity, p.Supplier, p.ExpirationDate, p.Category);

            productList.ClearSelection();

            // 🔹 Adjust stockgraph height for scroll
            int barHeight = 30;
            int spacing = 15;
            int totalHeight = spacing + list.Count() * (barHeight + spacing);
            stockgraph.Height = Math.Max(totalHeight, stockgraph.Height); // panelGraph = parent panel na may AutoScroll
            stockgraph.Invalidate(); // Refresh graph
        }

        private Product ShowProductForm(Product existing = null)
        {
            var categories = CategoriesManagement.GetCategories();
            if (categories.Count == 0)
            {
                MessageBox.Show("Please add at least one category first!", "No Category", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            Form form = new Form() { Width = 400, Height = 380, Text = existing == null ? "Add Product" : "Edit Product", StartPosition = FormStartPosition.CenterParent };

            Label lblName = new Label() { Text = "Name:", Left = 10, Top = 20 };
            TextBox txtName = new TextBox() { Left = 120, Top = 18, Width = 250 };
            Label lblDosage = new Label() { Text = "Dosage:", Left = 10, Top = 60 };
            TextBox txtDosage = new TextBox() { Left = 120, Top = 58, Width = 250 };
            Label lblQty = new Label() { Text = "Quantity:", Left = 10, Top = 100 };
            NumericUpDown numQty = new NumericUpDown() { Left = 120, Top = 98, Width = 250, Minimum = 0, Maximum = 100000 };
            Label lblSupplier = new Label() { Text = "Supplier:", Left = 10, Top = 140 };
            TextBox txtSupplier = new TextBox() { Left = 120, Top = 138, Width = 250 };
            Label lblExp = new Label() { Text = "Expiration:", Left = 10, Top = 180 };
            DateTimePicker dtExp = new DateTimePicker() { Left = 120, Top = 178, Width = 250, Format = DateTimePickerFormat.Short };
            Label lblCat = new Label() { Text = "Category:", Left = 10, Top = 220 };
            ComboBox cmbCat = new ComboBox() { Left = 120, Top = 218, Width = 250, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbCat.Items.AddRange(categories.ToArray());

            if (existing != null)
            {
                txtName.Text = existing.Name;
                txtDosage.Text = existing.Dosage;
                numQty.Value = existing.Quantity;
                txtSupplier.Text = existing.Supplier;
                dtExp.Value = DateTime.Parse(existing.ExpirationDate);
                cmbCat.SelectedItem = existing.Category;
            }
            else
            {
                cmbCat.SelectedIndex = 0;
            }

            Button btnOK = new Button() { Text = "OK", Left = 120, Width = 100, Top = 260, DialogResult = DialogResult.OK };
            Button btnCancel = new Button() { Text = "Cancel", Left = 230, Width = 100, Top = 260, DialogResult = DialogResult.Cancel };
            form.Controls.AddRange(new Control[] { lblName, txtName, lblDosage, txtDosage, lblQty, numQty,
                                                   lblSupplier, txtSupplier, lblExp, dtExp, lblCat, cmbCat,
                                                   btnOK, btnCancel });
            form.AcceptButton = btnOK;
            form.CancelButton = btnCancel;

            if (form.ShowDialog() == DialogResult.OK)
            {
                if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtDosage.Text) ||
                    string.IsNullOrWhiteSpace(txtSupplier.Text) || cmbCat.SelectedItem == null)
                {
                    MessageBox.Show("Please fill all fields!");
                    return null;
                }

                return new Product
                {
                    Name = txtName.Text.Trim(),
                    Dosage = txtDosage.Text.Trim(),
                    Quantity = (int)numQty.Value,
                    Supplier = txtSupplier.Text.Trim(),
                    ExpirationDate = dtExp.Value.ToShortDateString(),
                    Category = cmbCat.SelectedItem.ToString()
                };
            }

            return null;
        }

        private void AddProduct_Click(object sender, EventArgs e)
        {
            var product = ShowProductForm();
            if (product != null)
            {
                products.Add(product);
                products = products.OrderBy(p => p.Name).ToList();
                RefreshProductList(catProduct.SelectedItem?.ToString());
                OnProductsChanged?.Invoke();
            }
        }

        private void EditProduct_Click(object sender, EventArgs e)
        {
            if (productList.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a product to edit!");
                return;
            }

            int index = productList.SelectedRows[0].Index;
            var updated = ShowProductForm(products[index]);
            if (updated != null)
            {
                products[index] = updated;
                products = products.OrderBy(p => p.Name).ToList();
                RefreshProductList(catProduct.SelectedItem?.ToString());
                OnProductsChanged?.Invoke();
            }
        }

        private void DeleteProduct_Click(object sender, EventArgs e)
        {
            if (productList.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a product to delete!", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int index = productList.SelectedRows[0].Index;
            var product = products[index];

            var confirm = MessageBox.Show($"Are you sure you want to delete '{product.Name}'?",
                                          "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm == DialogResult.Yes)
            {
                products.RemoveAt(index);
                products = products.OrderBy(p => p.Name).ToList();
                RefreshProductList(catProduct.SelectedItem?.ToString());
                OnProductsChanged?.Invoke();
                MessageBox.Show($"'{product.Name}' has been deleted successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void CatProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshProductList(catProduct.SelectedItem?.ToString());
        }

        private void ArcProduct_Click(object sender, EventArgs e)
        {
            if (archiveUC == null || isArchiving) return;
            if (productList.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select one product to archive!", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            isArchiving = true;
            int index = productList.SelectedRows[0].Index;
            var product = products[index];

            var result = MessageBox.Show($"Do you want to move {product.Name} to Archive?", "Confirm Archive",
                                         MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                archiveUC.AddProductToArchive(product);
                products.RemoveAt(index);
                products = products.OrderBy(p => p.Name).ToList();
                RefreshProductList(catProduct.SelectedItem?.ToString());
                MessageBox.Show($"{product.Name} has been moved to Archive.", "Archived", MessageBoxButtons.OK, MessageBoxIcon.Information);
                OnProductsChanged?.Invoke();
            }

            isArchiving = false;
        }

        public static List<Product> GetProducts()
        {
            return new List<Product>(products);
        }

        // ==================== STOCK GRAPH ====================
        private void stockgraph_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.White);

            string selectedCategory = catProduct.SelectedItem?.ToString();
            var list = products.AsEnumerable();
            if (!string.IsNullOrEmpty(selectedCategory) && selectedCategory != "All")
                list = list.Where(p => p.Category == selectedCategory);

            var displayProducts = list.ToList();
            if (displayProducts.Count == 0) return;

            int barHeight = 30;
            int spacing = 15;
            int maxWidth = stockgraph.Width - 150;
            int maxQty = displayProducts.Max(p => p.Quantity);

            using (Font font = new Font("Segoe UI", 10))
            {
                for (int i = 0; i < displayProducts.Count; i++)
                {
                    Product p = displayProducts[i];
                    int barLength = maxQty == 0 ? 0 : (int)(p.Quantity / (float)maxQty * maxWidth);

                    Color barColor = p.Quantity <= 5 ? Color.Red :
                                     p.Quantity <= 15 ? Color.Orange :
                                     Color.Green;

                    int y = spacing + i * (barHeight + spacing);
                    int x = 120;

                    g.FillRectangle(new SolidBrush(barColor), x, y, barLength, barHeight);
                    g.DrawRectangle(Pens.Black, x, y, barLength, barHeight);

                    g.DrawString(p.Name, font, Brushes.Black, 10, y + 5);
                    g.DrawString(p.Quantity.ToString(), font, Brushes.Black, x + barLength + 5, y + 5);
                }
            }
        }
    }

    public class Product
    {
        public string Name { get; set; }
        public string Dosage { get; set; }
        public int Quantity { get; set; }
        public string Supplier { get; set; }
        public string ExpirationDate { get; set; }
        public string Category { get; set; }
    }
}

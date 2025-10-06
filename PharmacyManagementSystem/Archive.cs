using System;
using System.Windows.Forms;

namespace PharmacyManagementSystem
{
    public partial class Archive : UserControl
    {
        public Archive()
        {
            InitializeComponent();

            // Init DataGridView columns
            arcProd.ColumnCount = 6;
            arcProd.Columns[0].Name = "Product Name";
            arcProd.Columns[1].Name = "Dosage";
            arcProd.Columns[2].Name = "Quantity";
            arcProd.Columns[3].Name = "Supplier";
            arcProd.Columns[4].Name = "Expiration Date";
            arcProd.Columns[5].Name = "Category";

            arcProd.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            arcProd.MultiSelect = false;
            arcProd.ReadOnly = true;
            arcProd.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void Archive_Load(object sender, EventArgs e)
        {
            // Optional init code dito
        }

        // Cell click event ng DataGridView
        private void arcProd_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // MessageBox removed para hindi mag-trigger ng auto-delete
        }

        // --------------------------
        // Helper functions para sa Inventory
        // --------------------------

        // Add Product sa Archive DataGridView
        public void AddProductToArchive(Product p)
        {
            arcProd.Rows.Add(p.Name, p.Dosage, p.Quantity, p.Supplier, p.ExpirationDate, p.Category);
        }

        // Linisin ang Archive DataGridView (optional)
        public void ClearArchive()
        {
            arcProd.Rows.Clear();
        }

        // I-trigger ang cell click ng Archive DataGridView
        public void TriggerArcProdClick()
        {
            if (arcProd.Rows.Count > 0)
            {
                DataGridViewCellEventArgs args = new DataGridViewCellEventArgs(0, 0);
                arcProd_CellContentClick(arcProd, args);
            }
        }
    }
}

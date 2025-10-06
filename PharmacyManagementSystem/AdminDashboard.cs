using System;
using System.Linq;
using System.Windows.Forms;

namespace PharmacyManagementSystem
{
    public partial class AdminDashboard : UserControl
    {
        public AdminDashboard()
        {
            InitializeComponent();

            // 🔹 Subscribe sa Inventory changes
            Inventory.OnProductsChanged += UpdateTotalMedicines;

            // Optional: Initial update
            UpdateTotalMedicines();
        }

        // 🔹 Function para i-update totalMed
        private void UpdateTotalMedicines()
        {
            try
            {
                // Kumuha ng lahat ng products sa Inventory
                var allProducts = Inventory.GetProducts();

                // Total quantity ng lahat ng products
                int total = allProducts.Sum(p => p.Quantity);

                // Ipakita sa TextBox
                totalMed.Text = total.ToString();
            }
            catch
            {
                totalMed.Text = "0";
            }
        }

        private void totalMed_TextChanged(object sender, EventArgs e)
        {
            // Pwede rin dito, pero automatic na from UpdateTotalMedicines
        }
    }
}

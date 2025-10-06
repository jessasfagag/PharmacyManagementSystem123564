using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace PharmacyManagementSystem
{
    public partial class CategoriesManagement : UserControl
    {
        private static List<string> categories = new List<string>();
        public static event Action OnCategoriesChanged;

        public CategoriesManagement()
        {
            InitializeComponent();

            // Setup buttons events
            addCategory.Click += AddCategory_Click;
            ediCategory.Click += EdiCategory_Click;
            dltCategory.Click += DltCategory_Click;

            // Setup DataGridView
            catView.ColumnCount = 1;
            catView.Columns[0].Name = "Category Name"; // Column header ay walang star
            catView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            catView.MultiSelect = false;
            catView.ReadOnly = true;
            catView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Enable row header for numbering
            catView.RowHeadersVisible = true;

            // Add event for row numbering
            catView.RowPostPaint += CatView_RowPostPaint;

            RefreshCatView();
        }

        private void AddCategory_Click(object sender, EventArgs e)
        {
            string newCategory = Interaction.InputBox("Enter new category name:", "Add Category", "");
            if (string.IsNullOrWhiteSpace(newCategory)) return;

            newCategory = newCategory.Trim();
            if (categories.Contains(newCategory))
            {
                MessageBox.Show("Category already exists!");
                return;
            }

            categories.Add(newCategory);
            OnCategoriesChanged?.Invoke();
            RefreshCatView();
        }

        private void EdiCategory_Click(object sender, EventArgs e)
        {
            if (catView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a category to edit.");
                return;
            }

            int index = catView.SelectedRows[0].Index;
            string currentName = categories[index];

            string newName = Interaction.InputBox("Edit category name:", "Edit Category", currentName);
            if (string.IsNullOrWhiteSpace(newName)) return;

            newName = newName.Trim();
            if (categories.Contains(newName) && newName != currentName)
            {
                MessageBox.Show("Category already exists!");
                return;
            }

            categories[index] = newName;
            OnCategoriesChanged?.Invoke();
            RefreshCatView();
        }

        private void DltCategory_Click(object sender, EventArgs e)
        {
            if (catView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a category to delete.");
                return;
            }

            int index = catView.SelectedRows[0].Index;
            string selected = categories[index];

            if (MessageBox.Show($"Delete '{selected}'?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                categories.RemoveAt(index);
                OnCategoriesChanged?.Invoke();
                RefreshCatView();
            }
        }

        private void RefreshCatView()
        {
            catView.Rows.Clear();
            foreach (var cat in categories)
            {
                catView.Rows.Add(cat); // Category names lang sa cells
            }
        }

        // 🔹 Row numbering sa gilid
        private void CatView_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            var grid = sender as DataGridView;
            string rowNumber = (e.RowIndex + 1).ToString();

            Rectangle headerBounds = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, grid.RowHeadersWidth, e.RowBounds.Height);

            TextRenderer.DrawText(e.Graphics, rowNumber, grid.RowHeadersDefaultCellStyle.Font, headerBounds,
                                  grid.RowHeadersDefaultCellStyle.ForeColor, TextFormatFlags.VerticalCenter | TextFormatFlags.Right);
        }

        public static List<string> GetCategories() => new List<string>(categories);
    }
}

using System;
using System.Drawing;
using System.Windows.Forms;

namespace PharmacyManagementSystem
{
    public partial class User_management : UserControl
    {
        public User_management()
        {
            InitializeComponent();

            // ❌ Gawin read-only ang total TextBoxes
            totalAdmin.ReadOnly = true;
            totalStaff.ReadOnly = true;
            totalDeact.ReadOnly = true;

            // Setup DataGridView
            if (adminGrid.Columns.Count == 0)
            {
                var imgCol = new DataGridViewImageColumn
                {
                    HeaderText = "Image",
                    ImageLayout = DataGridViewImageCellLayout.Zoom,
                    ValueType = typeof(Image)
                };
                adminGrid.Columns.Add(imgCol); // index 0

                adminGrid.Columns.Add("Name", "Name");   // index 1
                adminGrid.Columns.Add("Email", "Email"); // index 2
                adminGrid.Columns.Add("Role", "Role");   // index 3
                adminGrid.Columns.Add("Status", "Status"); // index 4
            }

            adminGrid.RowTemplate.Height = 80;

            // Apply initial row colors (optional if you pre-load users)
            foreach (DataGridViewRow row in adminGrid.Rows)
            {
                UpdateRowStyle(row);
            }
        }

        // ================== ADD USER ==================
        private void addAdminUsers_Click(object sender, EventArgs e)
        {
            ShowUserForm(null); // null means add new
        }

        // ================== EDIT USER ==================
        private void editRole_Click(object sender, EventArgs e)
        {
            if (adminGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a user to edit.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow selectedRow = adminGrid.SelectedRows[0];
            ShowUserForm(selectedRow);
        }

        // ================== DEACTIVATE / ACTIVATE USER ==================
        private void decAcc_Click(object sender, EventArgs e)
        {
            if (adminGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a user to deactivate.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow selectedRow = adminGrid.SelectedRows[0];
            if (selectedRow.Cells[4].Value == null)
            {
                MessageBox.Show("Invalid user data.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string currentStatus = selectedRow.Cells[4].Value.ToString();

            // Toggle Status
            if (currentStatus == "Active")
                selectedRow.Cells[4].Value = "Inactive";
            else if (currentStatus == "Inactive")
                selectedRow.Cells[4].Value = "Active";

            // Update row color
            UpdateRowStyle(selectedRow);

            // Update totals after status change
            UpdateTotalAdmins();
            UpdateTotalStaff();
            UpdateTotalDeactivated();
        }

        // ================== DELETE USER ==================
        private void dltAcc_Click(object sender, EventArgs e)
        {
            if (adminGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a user to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow selectedRow = adminGrid.SelectedRows[0];

            DialogResult result = MessageBox.Show(
                $"Are you sure you want to delete {selectedRow.Cells[1].Value}?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                adminGrid.Rows.Remove(selectedRow);

                // Update totals after delete
                UpdateTotalAdmins();
                UpdateTotalStaff();
                UpdateTotalDeactivated();
            }
        }

        // ================== COMMON FORM (ADD / EDIT) ==================
        private void ShowUserForm(DataGridViewRow editRow)
        {
            using (Form userForm = new Form())
            {
                userForm.Text = editRow == null ? "Add New User" : "Edit User";
                userForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                userForm.StartPosition = FormStartPosition.CenterParent;
                userForm.ClientSize = new Size(350, 270);
                userForm.MaximizeBox = false;
                userForm.MinimizeBox = false;

                // Labels
                Label lblName = new Label() { Text = "Name:", Location = new Point(10, 20) };
                Label lblEmail = new Label() { Text = "Email:", Location = new Point(10, 60) };
                Label lblRole = new Label() { Text = "Role:", Location = new Point(10, 100) };
                Label lblStatus = new Label() { Text = "Status:", Location = new Point(10, 140) };
                Label lblImage = new Label() { Text = "Profile Image:", Location = new Point(10, 180) };

                // Inputs
                TextBox txtName = new TextBox() { Location = new Point(120, 20), Width = 200 };
                TextBox txtEmail = new TextBox() { Location = new Point(120, 60), Width = 200 };

                ComboBox cmbRole = new ComboBox() { Location = new Point(120, 100), Width = 200 };
                cmbRole.Items.AddRange(new string[] { "Admin", "Staff" });

                ComboBox cmbStatus = new ComboBox() { Location = new Point(120, 140), Width = 200 };
                cmbStatus.Items.AddRange(new string[] { "Active", "Inactive" });

                PictureBox picProfile = new PictureBox()
                {
                    Location = new Point(120, 180),
                    Size = new Size(60, 60),
                    BorderStyle = BorderStyle.FixedSingle,
                    SizeMode = PictureBoxSizeMode.Zoom
                };

                Button btnSelectImage = new Button()
                {
                    Text = "Select Image",
                    Location = new Point(190, 200),
                    Width = 130
                };
                btnSelectImage.Click += (s, ev) =>
                {
                    using (OpenFileDialog ofd = new OpenFileDialog())
                    {
                        ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                        if (ofd.ShowDialog() == DialogResult.OK)
                        {
                            picProfile.Image = new Bitmap(ofd.FileName);
                        }
                    }
                };

                // Pre-fill if editing
                if (editRow != null)
                {
                    txtName.Text = editRow.Cells[1].Value?.ToString();
                    txtEmail.Text = editRow.Cells[2].Value?.ToString();
                    cmbRole.SelectedItem = editRow.Cells[3].Value?.ToString();
                    cmbStatus.SelectedItem = editRow.Cells[4].Value?.ToString();
                    picProfile.Image = editRow.Cells[0].Value as Image;
                }
                else
                {
                    cmbRole.SelectedIndex = 1;   // default Staff
                    cmbStatus.SelectedIndex = 0; // default Active
                }

                Button btnSave = new Button() { Text = "Save", Location = new Point(70, 240), DialogResult = DialogResult.OK };
                Button btnCancel = new Button() { Text = "Cancel", Location = new Point(180, 240), DialogResult = DialogResult.Cancel };

                userForm.Controls.AddRange(new Control[]
                {
                    lblName, txtName, lblEmail, txtEmail,
                    lblRole, cmbRole, lblStatus, cmbStatus,
                    lblImage, picProfile, btnSelectImage,
                    btnSave, btnCancel
                });

                userForm.AcceptButton = btnSave;
                userForm.CancelButton = btnCancel;

                if (userForm.ShowDialog() == DialogResult.OK)
                {
                    if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtEmail.Text))
                    {
                        MessageBox.Show("Please fill in Name and Email.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (!txtEmail.Text.EndsWith("@gmail.com", StringComparison.OrdinalIgnoreCase))
                    {
                        MessageBox.Show("Email must be a valid Gmail address (example@gmail.com).", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (editRow == null) // ADD
                    {
                        int rowIndex = adminGrid.Rows.Add();
                        editRow = adminGrid.Rows[rowIndex];
                    }

                    // Save / Update values
                    if (picProfile.Image != null)
                    {
                        int targetHeight = adminGrid.RowTemplate.Height - 4;
                        int targetWidth = (int)((float)picProfile.Image.Width / picProfile.Image.Height * targetHeight);
                        Image resized = new Bitmap(picProfile.Image, new Size(targetWidth, targetHeight));
                        editRow.Cells[0].Value = resized;
                    }
                    else
                    {
                        editRow.Cells[0].Value = null;
                    }

                    editRow.Cells[1].Value = txtName.Text;
                    editRow.Cells[2].Value = txtEmail.Text;
                    editRow.Cells[3].Value = cmbRole.SelectedItem.ToString();
                    editRow.Cells[4].Value = cmbStatus.SelectedItem.ToString();

                    // Update row color based on status
                    UpdateRowStyle(editRow);

                    // Update totals after save
                    UpdateTotalAdmins();
                    UpdateTotalStaff();
                    UpdateTotalDeactivated();
                }
            }
        }

        // ================== UPDATE ROW COLOR ==================
        private void UpdateRowStyle(DataGridViewRow row)
        {
            if (row.Cells[4].Value != null && row.Cells[4].Value.ToString() == "Inactive")
            {
                row.DefaultCellStyle.BackColor = Color.LightGray;
                row.DefaultCellStyle.ForeColor = Color.Black;
            }
            else
            {
                row.DefaultCellStyle.BackColor = Color.White;
                row.DefaultCellStyle.ForeColor = Color.Black;
            }
        }

        // ================== COUNT ADMINS ==================
        private void UpdateTotalAdmins()
        {
            int count = 0;
            foreach (DataGridViewRow row in adminGrid.Rows)
            {
                if (row.Cells[3].Value != null && row.Cells[3].Value.ToString() == "Admin" &&
                    row.Cells[4].Value != null && row.Cells[4].Value.ToString() == "Active")
                {
                    count++;
                }
            }
            totalAdmin.Text = count.ToString();
        }

        // ================== COUNT STAFF ==================
        private void UpdateTotalStaff()
        {
            int count = 0;
            foreach (DataGridViewRow row in adminGrid.Rows)
            {
                if (row.Cells[3].Value != null && row.Cells[3].Value.ToString() == "Staff" &&
                    row.Cells[4].Value != null && row.Cells[4].Value.ToString() == "Active")
                {
                    count++;
                }
            }
            totalStaff.Text = count.ToString();
        }

        // ================== COUNT DEACTIVATED ==================
        private void UpdateTotalDeactivated()
        {
            int count = 0;
            foreach (DataGridViewRow row in adminGrid.Rows)
            {
                if (row.Cells[4].Value != null && row.Cells[4].Value.ToString() == "Inactive")
                {
                    count++;
                }
            }
            totalDeact.Text = count.ToString();
        }

        private void totalAdmin_TextChanged(object sender, EventArgs e) { }
        private void totalStaff_TextChanged(object sender, EventArgs e) { }
        private void totalDeact_TextChanged(object sender, EventArgs e) { }
    }
}

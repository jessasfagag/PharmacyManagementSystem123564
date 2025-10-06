namespace PharmacyManagementSystem
{
    partial class CategoriesManagement
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dltCategory = new System.Windows.Forms.Button();
            this.ediCategory = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.catView = new System.Windows.Forms.DataGridView();
            this.Category_Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label2 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.addCategory = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.catView)).BeginInit();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dltCategory
            // 
            this.dltCategory.BackColor = System.Drawing.Color.WhiteSmoke;
            this.dltCategory.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.dltCategory.ForeColor = System.Drawing.Color.Red;
            this.dltCategory.Location = new System.Drawing.Point(32, 142);
            this.dltCategory.Margin = new System.Windows.Forms.Padding(4);
            this.dltCategory.Name = "dltCategory";
            this.dltCategory.Size = new System.Drawing.Size(397, 60);
            this.dltCategory.TabIndex = 22;
            this.dltCategory.Text = "Delete";
            this.dltCategory.UseVisualStyleBackColor = false;
            
            // 
            // ediCategory
            // 
            this.ediCategory.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ediCategory.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.ediCategory.ForeColor = System.Drawing.Color.Green;
            this.ediCategory.Location = new System.Drawing.Point(32, 73);
            this.ediCategory.Margin = new System.Windows.Forms.Padding(4);
            this.ediCategory.Name = "ediCategory";
            this.ediCategory.Size = new System.Drawing.Size(397, 62);
            this.ediCategory.TabIndex = 18;
            this.ediCategory.Text = "Edit";
            this.ediCategory.UseVisualStyleBackColor = false;
            
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.White;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Green;
            this.label3.Location = new System.Drawing.Point(20, 18);
            this.label3.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(77, 25);
            this.label3.TabIndex = 21;
            this.label3.Text = "Actions";
            // 
            // panel3
            // 
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.dltCategory);
            this.panel3.Controls.Add(this.ediCategory);
            this.panel3.Controls.Add(this.label3);
            this.panel3.Location = new System.Drawing.Point(589, 176);
            this.panel3.Margin = new System.Windows.Forms.Padding(4);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(475, 249);
            this.panel3.TabIndex = 20;
            // 
            // catView
            // 
            this.catView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.catView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Category_Name});
            this.catView.Location = new System.Drawing.Point(28, 49);
            this.catView.Margin = new System.Windows.Forms.Padding(4);
            this.catView.Name = "catView";
            this.catView.RowHeadersWidth = 51;
            this.catView.Size = new System.Drawing.Size(553, 508);
            this.catView.TabIndex = 19;
            
            // 
            // Category_Name
            // 
            this.Category_Name.HeaderText = "Category Name";
            this.Category_Name.MinimumWidth = 6;
            this.Category_Name.Name = "Category_Name";
            this.Category_Name.Width = 125;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.White;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Green;
            this.label2.Location = new System.Drawing.Point(23, 21);
            this.label2.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(127, 25);
            this.label2.TabIndex = 18;
            this.label2.Text = "Category List";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Controls.Add(this.catView);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Location = new System.Drawing.Point(43, 118);
            this.panel2.Margin = new System.Windows.Forms.Padding(4);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1094, 580);
            this.panel2.TabIndex = 20;
            // 
            // addCategory
            // 
            this.addCategory.BackColor = System.Drawing.Color.WhiteSmoke;
            this.addCategory.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.addCategory.ForeColor = System.Drawing.Color.Green;
            this.addCategory.Location = new System.Drawing.Point(847, 23);
            this.addCategory.Margin = new System.Windows.Forms.Padding(4);
            this.addCategory.Name = "addCategory";
            this.addCategory.Size = new System.Drawing.Size(217, 28);
            this.addCategory.TabIndex = 17;
            this.addCategory.Text = "+Add Category ";
            this.addCategory.UseVisualStyleBackColor = false;
            
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Green;
            this.label1.Location = new System.Drawing.Point(21, 23);
            this.label1.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(290, 29);
            this.label1.TabIndex = 2;
            this.label1.Text = "Categories Management";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.addCategory);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(43, 28);
            this.panel1.Margin = new System.Windows.Forms.Padding(5);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1094, 82);
            this.panel1.TabIndex = 19;
            // 
            // CategoriesManagement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "CategoriesManagement";
            this.Size = new System.Drawing.Size(1168, 734);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.catView)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button dltCategory;
        private System.Windows.Forms.Button ediCategory;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.DataGridView catView;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button addCategory;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Category_Name;
    }
}

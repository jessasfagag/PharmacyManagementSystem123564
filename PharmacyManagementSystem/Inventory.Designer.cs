namespace PharmacyManagementSystem
{
    partial class Inventory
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.addProduct = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.productList = new System.Windows.Forms.DataGridView();
            this.catProduct = new System.Windows.Forms.ComboBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.arcProduct = new System.Windows.Forms.Button();
            this.dltProduct = new System.Windows.Forms.Button();
            this.editProduct = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.stockgraph = new System.Windows.Forms.Panel();
            this.panelGraph = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.productList)).BeginInit();
            this.panel3.SuspendLayout();
            this.panelGraph.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.addProduct);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(43, 28);
            this.panel1.Margin = new System.Windows.Forms.Padding(5);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1094, 82);
            this.panel1.TabIndex = 16;
            // 
            // addProduct
            // 
            this.addProduct.BackColor = System.Drawing.Color.WhiteSmoke;
            this.addProduct.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.addProduct.ForeColor = System.Drawing.Color.Green;
            this.addProduct.Location = new System.Drawing.Point(847, 23);
            this.addProduct.Margin = new System.Windows.Forms.Padding(4);
            this.addProduct.Name = "addProduct";
            this.addProduct.Size = new System.Drawing.Size(217, 28);
            this.addProduct.TabIndex = 17;
            this.addProduct.Text = "+Add Item";
            this.addProduct.UseVisualStyleBackColor = false;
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
            this.label1.Size = new System.Drawing.Size(271, 29);
            this.label1.TabIndex = 2;
            this.label1.Text = "Inventory Management";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.productList);
            this.panel2.Controls.Add(this.catProduct);
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Location = new System.Drawing.Point(43, 118);
            this.panel2.Margin = new System.Windows.Forms.Padding(4);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1094, 320);
            this.panel2.TabIndex = 17;
            // 
            // productList
            // 
            this.productList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.productList.Location = new System.Drawing.Point(26, 49);
            this.productList.Name = "productList";
            this.productList.RowHeadersWidth = 51;
            this.productList.RowTemplate.Height = 24;
            this.productList.Size = new System.Drawing.Size(844, 249);
            this.productList.TabIndex = 22;
            // 
            // catProduct
            // 
            this.catProduct.FormattingEnabled = true;
            this.catProduct.Location = new System.Drawing.Point(29, 18);
            this.catProduct.Name = "catProduct";
            this.catProduct.Size = new System.Drawing.Size(160, 24);
            this.catProduct.TabIndex = 21;
            // 
            // panel3
            // 
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.arcProduct);
            this.panel3.Controls.Add(this.dltProduct);
            this.panel3.Controls.Add(this.editProduct);
            this.panel3.Controls.Add(this.label3);
            this.panel3.Location = new System.Drawing.Point(877, 49);
            this.panel3.Margin = new System.Windows.Forms.Padding(4);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(187, 249);
            this.panel3.TabIndex = 20;
            // 
            // arcProduct
            // 
            this.arcProduct.BackColor = System.Drawing.Color.WhiteSmoke;
            this.arcProduct.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.arcProduct.ForeColor = System.Drawing.SystemColors.WindowFrame;
            this.arcProduct.Location = new System.Drawing.Point(25, 175);
            this.arcProduct.Margin = new System.Windows.Forms.Padding(4);
            this.arcProduct.Name = "arcProduct";
            this.arcProduct.Size = new System.Drawing.Size(137, 28);
            this.arcProduct.TabIndex = 23;
            this.arcProduct.Text = "Archve";
            this.arcProduct.UseVisualStyleBackColor = false;
            // 
            // dltProduct
            // 
            this.dltProduct.BackColor = System.Drawing.Color.WhiteSmoke;
            this.dltProduct.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.dltProduct.ForeColor = System.Drawing.Color.Red;
            this.dltProduct.Location = new System.Drawing.Point(25, 118);
            this.dltProduct.Margin = new System.Windows.Forms.Padding(4);
            this.dltProduct.Name = "dltProduct";
            this.dltProduct.Size = new System.Drawing.Size(137, 28);
            this.dltProduct.TabIndex = 22;
            this.dltProduct.Text = "Delete";
            this.dltProduct.UseVisualStyleBackColor = false;
            // 
            // editProduct
            // 
            this.editProduct.BackColor = System.Drawing.Color.WhiteSmoke;
            this.editProduct.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.editProduct.ForeColor = System.Drawing.Color.Green;
            this.editProduct.Location = new System.Drawing.Point(25, 63);
            this.editProduct.Margin = new System.Windows.Forms.Padding(4);
            this.editProduct.Name = "editProduct";
            this.editProduct.Size = new System.Drawing.Size(137, 28);
            this.editProduct.TabIndex = 18;
            this.editProduct.Text = "Edit";
            this.editProduct.UseVisualStyleBackColor = false;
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
            // stockgraph
            // 
            this.stockgraph.AutoScroll = true;
            this.stockgraph.BackColor = System.Drawing.Color.White;
            this.stockgraph.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.stockgraph.Location = new System.Drawing.Point(0, 4);
            this.stockgraph.Margin = new System.Windows.Forms.Padding(4);
            this.stockgraph.Name = "stockgraph";
            this.stockgraph.Size = new System.Drawing.Size(1065, 245);
            this.stockgraph.TabIndex = 18;
            this.stockgraph.Paint += new System.Windows.Forms.PaintEventHandler(this.stockgraph_Paint);
            // 
            // panelGraph
            // 
            this.panelGraph.AutoScroll = true;
            this.panelGraph.Controls.Add(this.stockgraph);
            this.panelGraph.Location = new System.Drawing.Point(43, 459);
            this.panelGraph.Name = "panelGraph";
            this.panelGraph.Size = new System.Drawing.Size(1094, 258);
            this.panelGraph.TabIndex = 19;
            // 
            // Inventory
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panelGraph);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Inventory";
            this.Size = new System.Drawing.Size(1168, 734);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.productList)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panelGraph.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button addProduct;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button arcProduct;
        private System.Windows.Forms.Button dltProduct;
        private System.Windows.Forms.Button editProduct;
        private System.Windows.Forms.Panel stockgraph;
        private System.Windows.Forms.ComboBox catProduct;
        private System.Windows.Forms.DataGridView productList;
        private System.Windows.Forms.Panel panelGraph;
    }
}

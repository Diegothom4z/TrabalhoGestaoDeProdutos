namespace GestaoPecuaria
{
    partial class FormListarProduto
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.btListar = new System.Windows.Forms.Button();
            this.dgvListarProdutos = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListarProdutos)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(10, 7);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(613, 65);
            this.label1.TabIndex = 20;
            this.label1.Text = "Listar Produtos";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btListar
            // 
            this.btListar.BackColor = System.Drawing.Color.Blue;
            this.btListar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btListar.FlatAppearance.BorderSize = 0;
            this.btListar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btListar.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btListar.ForeColor = System.Drawing.Color.Transparent;
            this.btListar.Location = new System.Drawing.Point(219, 399);
            this.btListar.Name = "btListar";
            this.btListar.Size = new System.Drawing.Size(187, 50);
            this.btListar.TabIndex = 31;
            this.btListar.Text = "Listar";
            this.btListar.UseVisualStyleBackColor = false;
            this.btListar.Click += new System.EventHandler(this.btListar_Click);
            // 
            // dgvListarProdutos
            // 
            this.dgvListarProdutos.AllowUserToOrderColumns = true;
            this.dgvListarProdutos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvListarProdutos.Location = new System.Drawing.Point(14, 75);
            this.dgvListarProdutos.Margin = new System.Windows.Forms.Padding(2);
            this.dgvListarProdutos.Name = "dgvListarProdutos";
            this.dgvListarProdutos.RowHeadersWidth = 51;
            this.dgvListarProdutos.RowTemplate.Height = 24;
            this.dgvListarProdutos.Size = new System.Drawing.Size(609, 303);
            this.dgvListarProdutos.TabIndex = 32;
            // 
            // FormListarProduto
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(634, 461);
            this.Controls.Add(this.dgvListarProdutos);
            this.Controls.Add(this.btListar);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "FormListarProduto";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Lista de Produtos";
            ((System.ComponentModel.ISupportInitialize)(this.dgvListarProdutos)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btListar;
        private System.Windows.Forms.DataGridView dgvListarProdutos;
    }
}
namespace GestaoPecuaria
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.btCadastrarProduto = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.btAtualizarProduto = new System.Windows.Forms.Button();
            this.btListarProduto = new System.Windows.Forms.Button();
            this.btExcluirProduto = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(476, 65);
            this.label1.TabIndex = 0;
            this.label1.Text = "Sistema de Gestão de Produtos";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btCadastrarProduto
            // 
            this.btCadastrarProduto.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btCadastrarProduto.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btCadastrarProduto.FlatAppearance.BorderSize = 0;
            this.btCadastrarProduto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btCadastrarProduto.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btCadastrarProduto.ForeColor = System.Drawing.Color.Transparent;
            this.btCadastrarProduto.Location = new System.Drawing.Point(68, 114);
            this.btCadastrarProduto.Name = "btCadastrarProduto";
            this.btCadastrarProduto.Size = new System.Drawing.Size(353, 54);
            this.btCadastrarProduto.TabIndex = 1;
            this.btCadastrarProduto.Text = "Cadastrar Produto";
            this.btCadastrarProduto.UseVisualStyleBackColor = false;
            this.btCadastrarProduto.Click += new System.EventHandler(this.btCadastrarProduto_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(-17, 203);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(0, 13);
            this.label2.TabIndex = 2;
            // 
            // btAtualizarProduto
            // 
            this.btAtualizarProduto.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btAtualizarProduto.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btAtualizarProduto.FlatAppearance.BorderSize = 0;
            this.btAtualizarProduto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btAtualizarProduto.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btAtualizarProduto.ForeColor = System.Drawing.Color.Transparent;
            this.btAtualizarProduto.Location = new System.Drawing.Point(294, 184);
            this.btAtualizarProduto.Name = "btAtualizarProduto";
            this.btAtualizarProduto.Size = new System.Drawing.Size(127, 54);
            this.btAtualizarProduto.TabIndex = 3;
            this.btAtualizarProduto.Text = "Atualizar Produto";
            this.btAtualizarProduto.UseVisualStyleBackColor = false;
            this.btAtualizarProduto.Click += new System.EventHandler(this.btAtualizarProduto_Click);
            // 
            // btListarProduto
            // 
            this.btListarProduto.BackColor = System.Drawing.Color.Blue;
            this.btListarProduto.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btListarProduto.FlatAppearance.BorderSize = 0;
            this.btListarProduto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btListarProduto.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btListarProduto.ForeColor = System.Drawing.Color.Transparent;
            this.btListarProduto.Location = new System.Drawing.Point(68, 184);
            this.btListarProduto.Name = "btListarProduto";
            this.btListarProduto.Size = new System.Drawing.Size(207, 54);
            this.btListarProduto.TabIndex = 4;
            this.btListarProduto.Text = "Listar Produtos";
            this.btListarProduto.UseVisualStyleBackColor = false;
            this.btListarProduto.Click += new System.EventHandler(this.btListarProduto_Click);
            // 
            // btExcluirProduto
            // 
            this.btExcluirProduto.BackColor = System.Drawing.Color.Red;
            this.btExcluirProduto.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btExcluirProduto.FlatAppearance.BorderSize = 0;
            this.btExcluirProduto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btExcluirProduto.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btExcluirProduto.ForeColor = System.Drawing.Color.Transparent;
            this.btExcluirProduto.Location = new System.Drawing.Point(68, 254);
            this.btExcluirProduto.Name = "btExcluirProduto";
            this.btExcluirProduto.Size = new System.Drawing.Size(353, 54);
            this.btExcluirProduto.TabIndex = 6;
            this.btExcluirProduto.Text = "Remover Produto";
            this.btExcluirProduto.UseVisualStyleBackColor = false;
            this.btExcluirProduto.Click += new System.EventHandler(this.btExcluirProduto_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(500, 390);
            this.Controls.Add(this.btExcluirProduto);
            this.Controls.Add(this.btListarProduto);
            this.Controls.Add(this.btAtualizarProduto);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btCadastrarProduto);
            this.Controls.Add(this.label1);
            this.Cursor = System.Windows.Forms.Cursors.Hand;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gestão de Produtos";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btCadastrarProduto;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btAtualizarProduto;
        private System.Windows.Forms.Button btListarProduto;
        private System.Windows.Forms.Button btExcluirProduto;
    }
}


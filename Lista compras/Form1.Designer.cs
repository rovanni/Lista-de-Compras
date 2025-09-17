namespace Lista_compras
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            txtProduto = new TextBox();
            numQuantidade = new NumericUpDown();
            btnAdicionar = new Button();
            dgvListaItens = new DataGridView();
            btnApagar = new Button();
            btnAtualizar = new Button();
            ((System.ComponentModel.ISupportInitialize)numQuantidade).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvListaItens).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(43, 39);
            label1.Name = "label1";
            label1.Size = new Size(65, 20);
            label1.TabIndex = 0;
            label1.Text = "Produto:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(43, 98);
            label2.Name = "label2";
            label2.Size = new Size(90, 20);
            label2.TabIndex = 1;
            label2.Text = "Quantidade:";
            // 
            // txtProduto
            // 
            txtProduto.Location = new Point(142, 36);
            txtProduto.Name = "txtProduto";
            txtProduto.Size = new Size(369, 27);
            txtProduto.TabIndex = 1;
            // 
            // numQuantidade
            // 
            numQuantidade.Location = new Point(142, 96);
            numQuantidade.Name = "numQuantidade";
            numQuantidade.Size = new Size(93, 27);
            numQuantidade.TabIndex = 2;
            // 
            // btnAdicionar
            // 
            btnAdicionar.BackColor = SystemColors.GradientActiveCaption;
            btnAdicionar.Location = new Point(43, 160);
            btnAdicionar.Name = "btnAdicionar";
            btnAdicionar.Size = new Size(137, 29);
            btnAdicionar.TabIndex = 3;
            btnAdicionar.Text = "Adicionar Item";
            btnAdicionar.UseVisualStyleBackColor = false;
            btnAdicionar.Click += btnAdicionar_Click;
            // 
            // dgvListaItens
            // 
            dgvListaItens.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvListaItens.Location = new Point(43, 219);
            dgvListaItens.Name = "dgvListaItens";
            dgvListaItens.RowHeadersWidth = 51;
            dgvListaItens.Size = new Size(465, 188);
            dgvListaItens.TabIndex = 5;
            // 
            // btnApagar
            // 
            btnApagar.BackColor = SystemColors.GradientActiveCaption;
            btnApagar.Location = new Point(204, 160);
            btnApagar.Name = "btnApagar";
            btnApagar.Size = new Size(137, 29);
            btnApagar.TabIndex = 6;
            btnApagar.Text = "Apagar";
            btnApagar.UseVisualStyleBackColor = false;
            btnApagar.Click += btnApagar_Click;
            // 
            // btnAtualizar
            // 
            btnAtualizar.BackColor = SystemColors.GradientActiveCaption;
            btnAtualizar.Location = new Point(374, 160);
            btnAtualizar.Name = "btnAtualizar";
            btnAtualizar.Size = new Size(137, 29);
            btnAtualizar.TabIndex = 7;
            btnAtualizar.Text = "Atualizar";
            btnAtualizar.UseVisualStyleBackColor = false;
            btnAtualizar.Click += btnAtualizar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(548, 443);
            Controls.Add(btnAtualizar);
            Controls.Add(btnApagar);
            Controls.Add(dgvListaItens);
            Controls.Add(btnAdicionar);
            Controls.Add(numQuantidade);
            Controls.Add(txtProduto);
            Controls.Add(label2);
            Controls.Add(label1);
            MaximizeBox = false;
            Name = "Form1";
            Text = "Lista de Compras";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)numQuantidade).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvListaItens).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtProduto;
        private NumericUpDown numQuantidade;
        private Button btnAdicionar;
        private DataGridView dgvListaItens;
        private Button btnApagar;
        private Button btnAtualizar;
    }
}

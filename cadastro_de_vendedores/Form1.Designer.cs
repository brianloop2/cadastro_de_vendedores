namespace cadastro_de_vendedores
{
    partial class CadastroVendedores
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
            this.nomeVendedor = new System.Windows.Forms.Label();
            this.telefoneVendedor = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.textBoxTelefoneVendedor = new System.Windows.Forms.TextBox();
            this.textBoxNomeVendedor = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.buttonEnviarCad = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // nomeVendedor
            // 
            this.nomeVendedor.AutoSize = true;
            this.nomeVendedor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nomeVendedor.ForeColor = System.Drawing.Color.White;
            this.nomeVendedor.Location = new System.Drawing.Point(27, 70);
            this.nomeVendedor.Name = "nomeVendedor";
            this.nomeVendedor.Size = new System.Drawing.Size(45, 15);
            this.nomeVendedor.TabIndex = 0;
            this.nomeVendedor.Text = "Nome";
            // 
            // telefoneVendedor
            // 
            this.telefoneVendedor.AutoSize = true;
            this.telefoneVendedor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.telefoneVendedor.ForeColor = System.Drawing.Color.White;
            this.telefoneVendedor.Location = new System.Drawing.Point(27, 123);
            this.telefoneVendedor.Name = "telefoneVendedor";
            this.telefoneVendedor.Size = new System.Drawing.Size(63, 15);
            this.telefoneVendedor.TabIndex = 1;
            this.telefoneVendedor.Text = "Telefone";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.SlateGray;
            this.panel1.Controls.Add(this.buttonEnviarCad);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.textBoxTelefoneVendedor);
            this.panel1.Controls.Add(this.nomeVendedor);
            this.panel1.Controls.Add(this.telefoneVendedor);
            this.panel1.Controls.Add(this.textBoxNomeVendedor);
            this.panel1.Location = new System.Drawing.Point(239, 128);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(336, 236);
            this.panel1.TabIndex = 2;
            // 
            // textBoxTelefoneVendedor
            // 
            this.textBoxTelefoneVendedor.Location = new System.Drawing.Point(30, 142);
            this.textBoxTelefoneVendedor.Name = "textBoxTelefoneVendedor";
            this.textBoxTelefoneVendedor.Size = new System.Drawing.Size(274, 20);
            this.textBoxTelefoneVendedor.TabIndex = 3;
            // 
            // textBoxNomeVendedor
            // 
            this.textBoxNomeVendedor.Location = new System.Drawing.Point(30, 89);
            this.textBoxNomeVendedor.Name = "textBoxNomeVendedor";
            this.textBoxNomeVendedor.Size = new System.Drawing.Size(274, 20);
            this.textBoxNomeVendedor.TabIndex = 2;
            this.textBoxNomeVendedor.TextChanged += new System.EventHandler(this.textBoxNomeVendedor_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(46, 33);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(239, 24);
            this.label1.TabIndex = 3;
            this.label1.Text = "Cadastro de vendedores";
            // 
            // buttonEnviarCad
            // 
            this.buttonEnviarCad.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(55)))), ((int)(((byte)(100)))));
            this.buttonEnviarCad.Location = new System.Drawing.Point(108, 182);
            this.buttonEnviarCad.Name = "buttonEnviarCad";
            this.buttonEnviarCad.Size = new System.Drawing.Size(120, 40);
            this.buttonEnviarCad.TabIndex = 4;
            this.buttonEnviarCad.Text = "Enviar";
            this.buttonEnviarCad.UseVisualStyleBackColor = false;
            this.buttonEnviarCad.Click += new System.EventHandler(this.buttonEnviarCad_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(55)))), ((int)(((byte)(100)))));
            this.panel2.Controls.Add(this.pictureBox1);
            this.panel2.Location = new System.Drawing.Point(12, 2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(776, 84);
            this.panel2.TabIndex = 3;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::cadastro_de_vendedores.Properties.Resources.Captura_de_tela_2025_09_26_114000;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(430, 83);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // CadastroVendedores
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "CadastroVendedores";
            this.Text = "Cadastro de Vendedores";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label nomeVendedor;
        private System.Windows.Forms.Label telefoneVendedor;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox textBoxTelefoneVendedor;
        private System.Windows.Forms.TextBox textBoxNomeVendedor;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button buttonEnviarCad;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}


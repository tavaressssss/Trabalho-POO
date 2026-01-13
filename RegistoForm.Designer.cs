namespace ProjetoRegisto
{
    partial class RegistoForm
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RegistoForm));
            label1 = new Label();
            label2 = new Label();
            contextMenuStrip1 = new ContextMenuStrip(components);
            txtuser = new TextBox();
            txtPassword = new TextBox();
            btnRegistar = new Button();
            btnVoltar = new Button();
            checkBox1 = new CheckBox();
            label3 = new Label();
            txtConfPaassword = new TextBox();
            checkBox2 = new CheckBox();
            listView1 = new ListView();
            colDono = new ColumnHeader();
            colNome = new ColumnHeader();
            button1 = new Button();
            lblProgresso = new Label();
            progressBar = new ProgressBar();
            button3 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(8, 80);
            label1.Name = "label1";
            label1.Size = new Size(57, 15);
            label1.TabIndex = 0;
            label1.Text = "Utilizador";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(8, 136);
            label2.Name = "label2";
            label2.Size = new Size(57, 15);
            label2.TabIndex = 1;
            label2.Text = "Password";
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // txtuser
            // 
            txtuser.Location = new Point(144, 77);
            txtuser.Name = "txtuser";
            txtuser.Size = new Size(126, 23);
            txtuser.TabIndex = 3;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(144, 133);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(126, 23);
            txtPassword.TabIndex = 4;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // btnRegistar
            // 
            btnRegistar.Image = (Image)resources.GetObject("btnRegistar.Image");
            btnRegistar.ImageAlign = ContentAlignment.MiddleLeft;
            btnRegistar.Location = new Point(18, 214);
            btnRegistar.Name = "btnRegistar";
            btnRegistar.Size = new Size(120, 47);
            btnRegistar.TabIndex = 5;
            btnRegistar.Text = "Registar ";
            btnRegistar.UseVisualStyleBackColor = true;
            btnRegistar.MouseClick += btnRegistar_Click;
            // 
            // btnVoltar
            // 
            btnVoltar.Image = (Image)resources.GetObject("btnVoltar.Image");
            btnVoltar.ImageAlign = ContentAlignment.MiddleLeft;
            btnVoltar.Location = new Point(171, 214);
            btnVoltar.Name = "btnVoltar";
            btnVoltar.Size = new Size(120, 47);
            btnVoltar.TabIndex = 6;
            btnVoltar.Text = "Voltar";
            btnVoltar.UseVisualStyleBackColor = true;
            btnVoltar.MouseClick += btnVoltar_Click;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(276, 137);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(15, 14);
            checkBox1.TabIndex = 7;
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(8, 187);
            label3.Name = "label3";
            label3.Size = new Size(114, 15);
            label3.TabIndex = 8;
            label3.Text = "Confirmar password";
            // 
            // txtConfPaassword
            // 
            txtConfPaassword.Location = new Point(144, 179);
            txtConfPaassword.Name = "txtConfPaassword";
            txtConfPaassword.Size = new Size(126, 23);
            txtConfPaassword.TabIndex = 9;
            txtConfPaassword.UseSystemPasswordChar = true;
            // 
            // checkBox2
            // 
            checkBox2.AutoSize = true;
            checkBox2.Location = new Point(276, 183);
            checkBox2.Name = "checkBox2";
            checkBox2.Size = new Size(15, 14);
            checkBox2.TabIndex = 10;
            checkBox2.UseVisualStyleBackColor = true;
            checkBox2.CheckedChanged += checkBox2_CheckedChanged;
            // 
            // listView1
            // 
            listView1.Columns.AddRange(new ColumnHeader[] { colDono, colNome });
            listView1.FullRowSelect = true;
            listView1.GridLines = true;
            listView1.Location = new Point(325, 95);
            listView1.MultiSelect = false;
            listView1.Name = "listView1";
            listView1.Size = new Size(282, 254);
            listView1.TabIndex = 11;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            // 
            // colDono
            // 
            colDono.Text = "Utilizador";
            colDono.Width = 150;
            // 
            // colNome
            // 
            colNome.Text = "Tipo";
            colNome.Width = 150;
            // 
            // button1
            // 
            button1.Image = (Image)resources.GetObject("button1.Image");
            button1.ImageAlign = ContentAlignment.MiddleLeft;
            button1.Location = new Point(96, 284);
            button1.Name = "button1";
            button1.Size = new Size(120, 47);
            button1.TabIndex = 12;
            button1.Text = "Eliminar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // lblProgresso
            // 
            lblProgresso.AutoSize = true;
            lblProgresso.Location = new Point(312, 21);
            lblProgresso.Name = "lblProgresso";
            lblProgresso.Size = new Size(23, 15);
            lblProgresso.TabIndex = 31;
            lblProgresso.Text = "0%";
            lblProgresso.Visible = false;
            // 
            // progressBar
            // 
            progressBar.Location = new Point(312, 12);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(148, 36);
            progressBar.TabIndex = 30;
            progressBar.Visible = false;
            // 
            // button3
            // 
            button3.Image = (Image)resources.GetObject("button3.Image");
            button3.ImageAlign = ContentAlignment.MiddleLeft;
            button3.Location = new Point(325, 54);
            button3.Name = "button3";
            button3.Size = new Size(120, 35);
            button3.TabIndex = 29;
            button3.Text = "Backup";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // RegistoForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(640, 376);
            Controls.Add(lblProgresso);
            Controls.Add(progressBar);
            Controls.Add(button3);
            Controls.Add(button1);
            Controls.Add(listView1);
            Controls.Add(checkBox2);
            Controls.Add(txtConfPaassword);
            Controls.Add(label3);
            Controls.Add(checkBox1);
            Controls.Add(btnVoltar);
            Controls.Add(btnRegistar);
            Controls.Add(txtPassword);
            Controls.Add(txtuser);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "RegistoForm";
            Text = "Registar Funcionário";
            FormClosing += RegistoForm_FormClosing;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private ContextMenuStrip contextMenuStrip1;
        private TextBox txtuser;
        private TextBox txtPassword;
        private Button btnRegistar;
        private Button btnVoltar;
        private CheckBox checkBox1;
        private Label label3;
        private TextBox txtConfPaassword;
        private CheckBox checkBox2;
        private ListView listView1;
        private ColumnHeader colCodigo;
        private ColumnHeader colDono;
        private ColumnHeader colNome;
        private ColumnHeader colEspecie;
        private ColumnHeader colGenero;
        private ColumnHeader colData;
        private Button button1;
        private Label lblProgresso;
        private ProgressBar progressBar;
        private Button button3;
    }
}

namespace Trabalho_Final
{
    partial class ClientesForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ClientesForm));
            groupBox1 = new GroupBox();
            Botao_Voltar = new Button();
            button2 = new Button();
            button1 = new Button();
            txtEmail = new TextBox();
            label9 = new Label();
            txtTelemovel = new TextBox();
            label8 = new Label();
            txtCodPostal = new TextBox();
            label6 = new Label();
            txtMorada = new TextBox();
            label5 = new Label();
            txtLocalidade = new TextBox();
            label4 = new Label();
            txtNIF = new TextBox();
            label3 = new Label();
            dtpDataNasc = new DateTimePicker();
            label2 = new Label();
            txtNome = new TextBox();
            label1 = new Label();
            listView1 = new ListView();
            colCodigo = new ColumnHeader();
            colNome = new ColumnHeader();
            colDataNasc = new ColumnHeader();
            colNIF = new ColumnHeader();
            colLocalidade = new ColumnHeader();
            colMorada = new ColumnHeader();
            colCP = new ColumnHeader();
            colTel = new ColumnHeader();
            colEmail = new ColumnHeader();
            txtPesquisa = new TextBox();
            button3 = new Button();
            groupBox2 = new GroupBox();
            label10 = new Label();
            progressBar = new ProgressBar();
            lblProgresso = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(Botao_Voltar);
            groupBox1.Controls.Add(button2);
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(txtEmail);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(txtTelemovel);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(txtCodPostal);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(txtMorada);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(txtLocalidade);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txtNIF);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(dtpDataNasc);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtNome);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(6, 17);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(373, 450);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Dados do Cliente";
            // 
            // Botao_Voltar
            // 
            Botao_Voltar.Image = (Image)resources.GetObject("Botao_Voltar.Image");
            Botao_Voltar.ImageAlign = ContentAlignment.MiddleLeft;
            Botao_Voltar.Location = new Point(6, 398);
            Botao_Voltar.Name = "Botao_Voltar";
            Botao_Voltar.Size = new Size(101, 35);
            Botao_Voltar.TabIndex = 28;
            Botao_Voltar.Text = "     Voltar";
            Botao_Voltar.UseVisualStyleBackColor = true;
            Botao_Voltar.Click += Botao_Voltar_Click;
            // 
            // button2
            // 
            button2.Image = (Image)resources.GetObject("button2.Image");
            button2.ImageAlign = ContentAlignment.MiddleLeft;
            button2.Location = new Point(258, 395);
            button2.Name = "button2";
            button2.Size = new Size(109, 40);
            button2.TabIndex = 17;
            button2.Text = "Atualizar";
            button2.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Image = (Image)resources.GetObject("button1.Image");
            button1.ImageAlign = ContentAlignment.MiddleLeft;
            button1.Location = new Point(130, 395);
            button1.Name = "button1";
            button1.Size = new Size(106, 40);
            button1.TabIndex = 16;
            button1.Text = "Inserir";
            button1.UseVisualStyleBackColor = true;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(116, 329);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(200, 23);
            txtEmail.TabIndex = 15;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(20, 332);
            label9.Name = "label9";
            label9.Size = new Size(39, 15);
            label9.TabIndex = 14;
            label9.Text = "Email:";
            // 
            // txtTelemovel
            // 
            txtTelemovel.Location = new Point(116, 289);
            txtTelemovel.MaxLength = 9;
            txtTelemovel.Name = "txtTelemovel";
            txtTelemovel.Size = new Size(200, 23);
            txtTelemovel.TabIndex = 13;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(20, 292);
            label8.Name = "label8";
            label8.Size = new Size(64, 15);
            label8.TabIndex = 12;
            label8.Text = "Telemóvel:";
            // 
            // txtCodPostal
            // 
            txtCodPostal.Location = new Point(116, 249);
            txtCodPostal.MaxLength = 8;
            txtCodPostal.Name = "txtCodPostal";
            txtCodPostal.Size = new Size(120, 23);
            txtCodPostal.TabIndex = 11;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(20, 252);
            label6.Name = "label6";
            label6.Size = new Size(84, 15);
            label6.TabIndex = 10;
            label6.Text = "Código Postal:";
            // 
            // txtMorada
            // 
            txtMorada.Location = new Point(116, 209);
            txtMorada.Name = "txtMorada";
            txtMorada.Size = new Size(200, 23);
            txtMorada.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(20, 212);
            label5.Name = "label5";
            label5.Size = new Size(51, 15);
            label5.TabIndex = 8;
            label5.Text = "Morada:";
            // 
            // txtLocalidade
            // 
            txtLocalidade.Location = new Point(116, 169);
            txtLocalidade.Name = "txtLocalidade";
            txtLocalidade.Size = new Size(200, 23);
            txtLocalidade.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(20, 172);
            label4.Name = "label4";
            label4.Size = new Size(67, 15);
            label4.TabIndex = 6;
            label4.Text = "Localidade:";
            // 
            // txtNIF
            // 
            txtNIF.Location = new Point(116, 129);
            txtNIF.MaxLength = 9;
            txtNIF.Name = "txtNIF";
            txtNIF.Size = new Size(200, 23);
            txtNIF.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(20, 132);
            label3.Name = "label3";
            label3.Size = new Size(28, 15);
            label3.TabIndex = 4;
            label3.Text = "NIF:";
            // 
            // dtpDataNasc
            // 
            dtpDataNasc.Format = DateTimePickerFormat.Short;
            dtpDataNasc.Location = new Point(116, 89);
            dtpDataNasc.Name = "dtpDataNasc";
            dtpDataNasc.Size = new Size(200, 23);
            dtpDataNasc.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(20, 95);
            label2.Name = "label2";
            label2.Size = new Size(63, 15);
            label2.TabIndex = 2;
            label2.Text = "Data Nasc:";
            // 
            // txtNome
            // 
            txtNome.Location = new Point(116, 49);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(200, 23);
            txtNome.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 52);
            label1.Name = "label1";
            label1.Size = new Size(43, 15);
            label1.TabIndex = 0;
            label1.Text = "Nome:";
            // 
            // listView1
            // 
            listView1.Columns.AddRange(new ColumnHeader[] { colCodigo, colNome, colDataNasc, colNIF, colLocalidade, colMorada, colCP, colTel, colEmail });
            listView1.FullRowSelect = true;
            listView1.GridLines = true;
            listView1.Location = new Point(397, 142);
            listView1.MultiSelect = false;
            listView1.Name = "listView1";
            listView1.Size = new Size(995, 401);
            listView1.TabIndex = 1;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            // 
            // colCodigo
            // 
            colCodigo.Text = "Cód.";
            colCodigo.Width = 50;
            // 
            // colNome
            // 
            colNome.Text = "Nome";
            colNome.Width = 140;
            // 
            // colDataNasc
            // 
            colDataNasc.Text = "Data Nasc";
            colDataNasc.Width = 100;
            // 
            // colNIF
            // 
            colNIF.Text = "NIF";
            colNIF.Width = 90;
            // 
            // colLocalidade
            // 
            colLocalidade.Text = "Localidade";
            colLocalidade.Width = 80;
            // 
            // colMorada
            // 
            colMorada.Text = "Morada";
            colMorada.Width = 150;
            // 
            // colCP
            // 
            colCP.Text = "C. Postal";
            colCP.Width = 95;
            // 
            // colTel
            // 
            colTel.Text = "Telemóvel";
            colTel.Width = 90;
            // 
            // colEmail
            // 
            colEmail.Text = "Email";
            colEmail.Width = 200;
            // 
            // txtPesquisa
            // 
            txtPesquisa.Location = new Point(96, 31);
            txtPesquisa.Name = "txtPesquisa";
            txtPesquisa.PlaceholderText = "Nome ou código...";
            txtPesquisa.Size = new Size(224, 23);
            txtPesquisa.TabIndex = 3;
            // 
            // button3
            // 
            button3.Image = (Image)resources.GetObject("button3.Image");
            button3.ImageAlign = ContentAlignment.MiddleLeft;
            button3.Location = new Point(397, 92);
            button3.Name = "button3";
            button3.Size = new Size(120, 35);
            button3.TabIndex = 4;
            button3.Text = "Backup";
            button3.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label10);
            groupBox2.Controls.Add(txtPesquisa);
            groupBox2.Location = new Point(6, 473);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(340, 70);
            groupBox2.TabIndex = 18;
            groupBox2.TabStop = false;
            groupBox2.Text = "Pesquisa";            
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(6, 34);
            label10.Name = "label10";
            label10.Size = new Size(84, 15);
            label10.TabIndex = 18;
            label10.Text = "Nome/Código";
            // 
            // progressBar
            // 
            progressBar.Location = new Point(385, 48);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(148, 36);
            progressBar.TabIndex = 19;
            progressBar.Visible = false;
            // 
            // lblProgresso
            // 
            lblProgresso.AutoSize = true;
            lblProgresso.Location = new Point(385, 57);
            lblProgresso.Name = "lblProgresso";
            lblProgresso.Size = new Size(23, 15);
            lblProgresso.TabIndex = 28;
            lblProgresso.Text = "0%";
            lblProgresso.Visible = false;
            // 
            // ClientesForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1398, 564);
            Controls.Add(lblProgresso);
            Controls.Add(progressBar);
            Controls.Add(groupBox2);
            Controls.Add(button3);
            Controls.Add(listView1);
            Controls.Add(groupBox1);
            Name = "ClientesForm";
            Text = "Gestão de Clientes";
            FormClosing += ClientesForm_FormClosing;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtpDataNasc;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtNIF;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtLocalidade;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtMorada;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtCodPostal;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtTelemovel;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.ListView listView1;

        // COLUNAS DA TABELA
        private System.Windows.Forms.ColumnHeader colCodigo;
        private System.Windows.Forms.ColumnHeader colNome;
        private System.Windows.Forms.ColumnHeader colDataNasc;
        private System.Windows.Forms.ColumnHeader colNIF;
        private System.Windows.Forms.ColumnHeader colLocalidade;
        private System.Windows.Forms.ColumnHeader colMorada;
        private System.Windows.Forms.ColumnHeader colCP;
        private System.Windows.Forms.ColumnHeader colTel;
        private System.Windows.Forms.ColumnHeader colEmail;
        private System.Windows.Forms.TextBox txtPesquisa;
        private System.Windows.Forms.Button button3;
        private GroupBox groupBox2;
        private Label label10;
        private ProgressBar progressBar;
        private Label lblProgresso;
        private Button Botao_Voltar;
    }
}
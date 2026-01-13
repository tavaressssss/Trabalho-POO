using System.Drawing;
using System.Windows.Forms;

namespace Trabalho_Final
{
    partial class AnimaisForm
    {
        /// <summary>
        /// Variável de componentes do designer.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Libertar recursos.
        /// </summary>
        /// <param name="disposing">true se os recursos geridos devem ser eliminados; caso contrário, false.</param>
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
        /// Método necessário para suporte do Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AnimaisForm));
            groupBox1 = new GroupBox();
            Botao_Voltar = new Button();
            button2 = new Button();
            button1 = new Button();
            cmbGenero = new ComboBox();
            dtpDataNasc = new DateTimePicker();
            label2 = new Label();
            label7 = new Label();
            txtNome = new TextBox();
            label6 = new Label();
            cmbEspecie = new ComboBox();
            label5 = new Label();
            cmbDono = new ComboBox();
            label4 = new Label();
            listView1 = new ListView();
            colCodigo = new ColumnHeader();
            colDono = new ColumnHeader();
            colNome = new ColumnHeader();
            colEspecie = new ColumnHeader();
            colGenero = new ColumnHeader();
            colData = new ColumnHeader();
            button3 = new Button();
            progressBar = new ProgressBar();
            lblProgresso = new Label();
            groupBox2 = new GroupBox();
            comboBox1 = new ComboBox();
            label10 = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(Botao_Voltar);
            groupBox1.Controls.Add(button2);
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(cmbGenero);
            groupBox1.Controls.Add(dtpDataNasc);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(txtNome);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(cmbEspecie);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(cmbDono);
            groupBox1.Controls.Add(label4);
            groupBox1.Location = new Point(12, 66);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(382, 289);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Animal";
            // 
            // Botao_Voltar
            // 
            Botao_Voltar.Image = (Image)resources.GetObject("Botao_Voltar.Image");
            Botao_Voltar.ImageAlign = ContentAlignment.MiddleLeft;
            Botao_Voltar.Location = new Point(6, 235);
            Botao_Voltar.Name = "Botao_Voltar";
            Botao_Voltar.Size = new Size(101, 35);
            Botao_Voltar.TabIndex = 27;
            Botao_Voltar.Text = "     Voltar";
            Botao_Voltar.UseVisualStyleBackColor = true;
            Botao_Voltar.Click += Botao_Voltar_Click;
            // 
            // button2
            // 
            button2.Image = (Image)resources.GetObject("button2.Image");
            button2.ImageAlign = ContentAlignment.MiddleLeft;
            button2.Location = new Point(258, 235);
            button2.Name = "button2";
            button2.Size = new Size(118, 37);
            button2.TabIndex = 26;
            button2.Text = "Atualizar";
            button2.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Image = (Image)resources.GetObject("button1.Image");
            button1.ImageAlign = ContentAlignment.MiddleLeft;
            button1.Location = new Point(130, 235);
            button1.Name = "button1";
            button1.Size = new Size(109, 37);
            button1.TabIndex = 25;
            button1.Text = "Registar";
            button1.UseVisualStyleBackColor = true;
            // 
            // cmbGenero
            // 
            cmbGenero.FormattingEnabled = true;
            cmbGenero.Location = new Point(142, 111);
            cmbGenero.Name = "cmbGenero";
            cmbGenero.Size = new Size(200, 23);
            cmbGenero.TabIndex = 24;
            // 
            // dtpDataNasc
            // 
            dtpDataNasc.Location = new Point(142, 146);
            dtpDataNasc.Name = "dtpDataNasc";
            dtpDataNasc.Size = new Size(200, 23);
            dtpDataNasc.TabIndex = 17;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 152);
            label2.Name = "label2";
            label2.Size = new Size(112, 15);
            label2.TabIndex = 16;
            label2.Text = "Data de nascimento";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(6, 114);
            label7.Name = "label7";
            label7.Size = new Size(45, 15);
            label7.TabIndex = 23;
            label7.Text = "Género";
            // 
            // txtNome
            // 
            txtNome.Location = new Point(142, 47);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(200, 23);
            txtNome.TabIndex = 22;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(6, 50);
            label6.Name = "label6";
            label6.Size = new Size(40, 15);
            label6.TabIndex = 21;
            label6.Text = "Nome";
            // 
            // cmbEspecie
            // 
            cmbEspecie.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEspecie.FormattingEnabled = true;
            cmbEspecie.Location = new Point(142, 79);
            cmbEspecie.Name = "cmbEspecie";
            cmbEspecie.Size = new Size(200, 23);
            cmbEspecie.TabIndex = 20;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 82);
            label5.Name = "label5";
            label5.Size = new Size(46, 15);
            label5.TabIndex = 19;
            label5.Text = "Espécie";
            // 
            // cmbDono
            // 
            cmbDono.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDono.FormattingEnabled = true;
            cmbDono.Location = new Point(142, 18);
            cmbDono.Name = "cmbDono";
            cmbDono.Size = new Size(200, 23);
            cmbDono.TabIndex = 18;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 21);
            label4.Name = "label4";
            label4.Size = new Size(36, 15);
            label4.TabIndex = 3;
            label4.Text = "Dono";
            // 
            // listView1
            // 
            listView1.Columns.AddRange(new ColumnHeader[] { colCodigo, colDono, colNome, colEspecie, colGenero, colData });
            listView1.FullRowSelect = true;
            listView1.GridLines = true;
            listView1.Location = new Point(410, 101);
            listView1.MultiSelect = false;
            listView1.Name = "listView1";
            listView1.Size = new Size(633, 254);
            listView1.TabIndex = 4;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            // 
            // colCodigo
            // 
            colCodigo.Text = "Código";
            // 
            // colDono
            // 
            colDono.Text = "Dono";
            colDono.Width = 180;
            // 
            // colNome
            // 
            colNome.Text = "Nome";
            colNome.Width = 100;
            // 
            // colEspecie
            // 
            colEspecie.Text = "Espécie";
            colEspecie.Width = 80;
            // 
            // colGenero
            // 
            colGenero.Text = "Género";
            colGenero.Width = 80;
            // 
            // colData
            // 
            colData.Text = "Data Nasc.";
            colData.Width = 120;
            // 
            // button3
            // 
            button3.Image = (Image)resources.GetObject("button3.Image");
            button3.ImageAlign = ContentAlignment.MiddleLeft;
            button3.Location = new Point(410, 58);
            button3.Name = "button3";
            button3.Size = new Size(118, 37);
            button3.TabIndex = 27;
            button3.Text = "Backup";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // progressBar
            // 
            progressBar.Location = new Point(398, 17);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(151, 35);
            progressBar.TabIndex = 28;
            progressBar.Visible = false;
            // 
            // lblProgresso
            // 
            lblProgresso.AutoSize = true;
            lblProgresso.Location = new Point(398, 26);
            lblProgresso.Name = "lblProgresso";
            lblProgresso.Size = new Size(23, 15);
            lblProgresso.TabIndex = 27;
            lblProgresso.Text = "0%";
            lblProgresso.Visible = false;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(comboBox1);
            groupBox2.Controls.Add(label10);
            groupBox2.Location = new Point(12, 359);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(353, 70);
            groupBox2.TabIndex = 29;
            groupBox2.TabStop = false;
            groupBox2.Text = "Pesquisa";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Cão", "Gato", "Pássaro", "Coelho", "Hamster" });
            comboBox1.Location = new Point(130, 34);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(200, 23);
            comboBox1.TabIndex = 27;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(6, 34);
            label10.Name = "label10";
            label10.Size = new Size(46, 15);
            label10.TabIndex = 18;
            label10.Text = "Espécie";
            // 
            // AnimaisForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1069, 448);
            Controls.Add(groupBox2);
            Controls.Add(lblProgresso);
            Controls.Add(progressBar);
            Controls.Add(button3);
            Controls.Add(listView1);
            Controls.Add(groupBox1);
            Name = "AnimaisForm";
            Text = "Gestão de Animais";
            FormClosing += AnimaisForm_FormClosing;
            //Load += AnimaisForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dtpDataNasc;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbEspecie;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbDono;
        private System.Windows.Forms.ComboBox cmbGenero;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;

        // Colunas da ListView (Adicionadas para garantir que a tabela funciona)
        private System.Windows.Forms.ColumnHeader colCodigo;
        private System.Windows.Forms.ColumnHeader colDono;
        private System.Windows.Forms.ColumnHeader colNome;
        private System.Windows.Forms.ColumnHeader colEspecie;
        private System.Windows.Forms.ColumnHeader colGenero;
        private System.Windows.Forms.ColumnHeader colData;
        private Button button3;
        private ProgressBar progressBar;
        private Label lblProgresso;
        private GroupBox groupBox2;
        private Label label10;
        private ComboBox comboBox1;
        private Button Botao_Voltar;
    }
}
namespace Trabalho_Final
{
    partial class AtendimentoForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AtendimentoForm));
            comboBox_Cliente = new ComboBox();
            comboBox_Animais = new ComboBox();
            comboBox_Servicos = new ComboBox();
            label_Cliente = new Label();
            label_Animal = new Label();
            label_Servico = new Label();
            Lista_Atestados = new ListView();
            Botao_Voltar = new Button();
            Botao_Atendimento = new Button();
            label_Preco = new Label();
            txt_Preco = new TextBox();
            dtpData = new DateTimePicker();
            dtpHora = new DateTimePicker();
            textBox_pesquisa = new TextBox();
            label_pesquisa = new Label();
            label_nome = new Label();
            textBox_Nome = new TextBox();
            label_data = new Label();
            Botao_Atualizar = new Button();
            lblProgresso = new Label();
            progressBar = new ProgressBar();
            button3 = new Button();
            SuspendLayout();
            // 
            // comboBox_Cliente
            // 
            comboBox_Cliente.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox_Cliente.FormattingEnabled = true;
            comboBox_Cliente.Location = new Point(13, 126);
            comboBox_Cliente.Name = "comboBox_Cliente";
            comboBox_Cliente.Size = new Size(208, 23);
            comboBox_Cliente.TabIndex = 0;
            // 
            // comboBox_Animais
            // 
            comboBox_Animais.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox_Animais.FormattingEnabled = true;
            comboBox_Animais.Location = new Point(13, 182);
            comboBox_Animais.Name = "comboBox_Animais";
            comboBox_Animais.Size = new Size(208, 23);
            comboBox_Animais.TabIndex = 1;
            // 
            // comboBox_Servicos
            // 
            comboBox_Servicos.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox_Servicos.FormattingEnabled = true;
            comboBox_Servicos.Location = new Point(11, 296);
            comboBox_Servicos.Name = "comboBox_Servicos";
            comboBox_Servicos.Size = new Size(208, 23);
            comboBox_Servicos.TabIndex = 2;
            comboBox_Servicos.SelectedIndexChanged += comboBox_Servicos_SelectedIndexChanged;
            // 
            // label_Cliente
            // 
            label_Cliente.AutoSize = true;
            label_Cliente.Location = new Point(13, 93);
            label_Cliente.Name = "label_Cliente";
            label_Cliente.Size = new Size(44, 15);
            label_Cliente.TabIndex = 3;
            label_Cliente.Text = "Cliente";
            // 
            // label_Animal
            // 
            label_Animal.AutoSize = true;
            label_Animal.Location = new Point(13, 157);
            label_Animal.Name = "label_Animal";
            label_Animal.Size = new Size(45, 15);
            label_Animal.TabIndex = 4;
            label_Animal.Text = "Animal";
            // 
            // label_Servico
            // 
            label_Servico.AutoSize = true;
            label_Servico.Location = new Point(11, 270);
            label_Servico.Name = "label_Servico";
            label_Servico.Size = new Size(45, 15);
            label_Servico.TabIndex = 5;
            label_Servico.Text = "Serviço";
            // 
            // Lista_Atestados
            // 
            Lista_Atestados.Location = new Point(230, 93);
            Lista_Atestados.Name = "Lista_Atestados";
            Lista_Atestados.Size = new Size(753, 375);
            Lista_Atestados.TabIndex = 6;
            Lista_Atestados.UseCompatibleStateImageBehavior = false;
            // 
            // Botao_Voltar
            // 
            Botao_Voltar.Image = (Image)resources.GetObject("Botao_Voltar.Image");
            Botao_Voltar.ImageAlign = ContentAlignment.MiddleLeft;
            Botao_Voltar.Location = new Point(12, 497);
            Botao_Voltar.Name = "Botao_Voltar";
            Botao_Voltar.Size = new Size(101, 35);
            Botao_Voltar.TabIndex = 7;
            Botao_Voltar.Text = "     Voltar";
            Botao_Voltar.UseVisualStyleBackColor = true;
            Botao_Voltar.Click += Botao_Voltar_Click;
            // 
            // Botao_Atendimento
            // 
            Botao_Atendimento.Image = (Image)resources.GetObject("Botao_Atendimento.Image");
            Botao_Atendimento.ImageAlign = ContentAlignment.MiddleLeft;
            Botao_Atendimento.Location = new Point(123, 497);
            Botao_Atendimento.Name = "Botao_Atendimento";
            Botao_Atendimento.Size = new Size(101, 35);
            Botao_Atendimento.TabIndex = 8;
            Botao_Atendimento.Text = "     Registar";
            Botao_Atendimento.UseVisualStyleBackColor = true;
            Botao_Atendimento.Click += Botao_Atendimento_Click;
            // 
            // label_Preco
            // 
            label_Preco.AutoSize = true;
            label_Preco.Location = new Point(12, 331);
            label_Preco.Name = "label_Preco";
            label_Preco.Size = new Size(37, 15);
            label_Preco.TabIndex = 10;
            label_Preco.Text = "Preço";
            // 
            // txt_Preco
            // 
            txt_Preco.Location = new Point(12, 355);
            txt_Preco.Name = "txt_Preco";
            txt_Preco.ReadOnly = true;
            txt_Preco.Size = new Size(207, 23);
            txt_Preco.TabIndex = 11;
            // 
            // dtpData
            // 
            dtpData.Location = new Point(12, 416);
            dtpData.MaxDate = new DateTime(2026, 12, 31, 0, 0, 0, 0);
            dtpData.MinDate = new DateTime(2025, 1, 1, 0, 0, 0, 0);
            dtpData.Name = "dtpData";
            dtpData.Size = new Size(208, 23);
            dtpData.TabIndex = 12;
            dtpData.Value = new DateTime(2025, 11, 14, 12, 28, 50, 0);
            // 
            // dtpHora
            // 
            dtpHora.Location = new Point(15, 467);
            dtpHora.Name = "dtpHora";
            dtpHora.Size = new Size(203, 23);
            dtpHora.TabIndex = 13;
            // 
            // textBox_pesquisa
            // 
            textBox_pesquisa.Location = new Point(352, 508);
            textBox_pesquisa.Name = "textBox_pesquisa";
            textBox_pesquisa.Size = new Size(192, 23);
            textBox_pesquisa.TabIndex = 14;
            textBox_pesquisa.TextChanged += textBox_pesquisa_TextChanged;
            // 
            // label_pesquisa
            // 
            label_pesquisa.AutoSize = true;
            label_pesquisa.Location = new Point(349, 487);
            label_pesquisa.Name = "label_pesquisa";
            label_pesquisa.Size = new Size(289, 15);
            label_pesquisa.TabIndex = 15;
            label_pesquisa.Text = "Pesquisa por ID de Cliente, Nome de Cliente e Animal\r\n";
            // 
            // label_nome
            // 
            label_nome.AutoSize = true;
            label_nome.Location = new Point(11, 216);
            label_nome.Name = "label_nome";
            label_nome.Size = new Size(98, 15);
            label_nome.TabIndex = 16;
            label_nome.Text = "Nome do Animal";
            // 
            // textBox_Nome
            // 
            textBox_Nome.Location = new Point(13, 239);
            textBox_Nome.Name = "textBox_Nome";
            textBox_Nome.ReadOnly = true;
            textBox_Nome.Size = new Size(207, 23);
            textBox_Nome.TabIndex = 17;
            // 
            // label_data
            // 
            label_data.AutoSize = true;
            label_data.Location = new Point(13, 393);
            label_data.Name = "label_data";
            label_data.Size = new Size(69, 15);
            label_data.TabIndex = 18;
            label_data.Text = "Data e Hora";
            // 
            // Botao_Atualizar
            // 
            Botao_Atualizar.Image = (Image)resources.GetObject("Botao_Atualizar.Image");
            Botao_Atualizar.ImageAlign = ContentAlignment.MiddleLeft;
            Botao_Atualizar.Location = new Point(230, 497);
            Botao_Atualizar.Name = "Botao_Atualizar";
            Botao_Atualizar.Size = new Size(101, 35);
            Botao_Atualizar.TabIndex = 19;
            Botao_Atualizar.Text = "     Atualizar";
            Botao_Atualizar.UseVisualStyleBackColor = true;
            Botao_Atualizar.Click += Botao_Atualizar_Click;
            // 
            // lblProgresso
            // 
            lblProgresso.AutoSize = true;
            lblProgresso.Location = new Point(242, 20);
            lblProgresso.Name = "lblProgresso";
            lblProgresso.Size = new Size(23, 15);
            lblProgresso.TabIndex = 29;
            lblProgresso.Text = "0%";
            lblProgresso.Visible = false;
            // 
            // progressBar
            // 
            progressBar.Location = new Point(230, 9);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(151, 35);
            progressBar.TabIndex = 31;
            progressBar.Visible = false;
            // 
            // button3
            // 
            button3.Image = (Image)resources.GetObject("button3.Image");
            button3.ImageAlign = ContentAlignment.MiddleLeft;
            button3.Location = new Point(230, 50);
            button3.Name = "button3";
            button3.Size = new Size(118, 37);
            button3.TabIndex = 30;
            button3.Text = "Backup";
            button3.UseVisualStyleBackColor = true;
            // 
            // AtendimentoForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 557);
            Controls.Add(lblProgresso);
            Controls.Add(progressBar);
            Controls.Add(button3);
            Controls.Add(Botao_Atualizar);
            Controls.Add(label_data);
            Controls.Add(textBox_Nome);
            Controls.Add(label_nome);
            Controls.Add(label_pesquisa);
            Controls.Add(textBox_pesquisa);
            Controls.Add(dtpHora);
            Controls.Add(dtpData);
            Controls.Add(txt_Preco);
            Controls.Add(label_Preco);
            Controls.Add(Botao_Atendimento);
            Controls.Add(Botao_Voltar);
            Controls.Add(Lista_Atestados);
            Controls.Add(label_Servico);
            Controls.Add(label_Animal);
            Controls.Add(label_Cliente);
            Controls.Add(comboBox_Servicos);
            Controls.Add(comboBox_Animais);
            Controls.Add(comboBox_Cliente);
            Name = "AtendimentoForm";
            Text = "Atendimento";
            FormClosing += AtendimentoForm_FormClosing_1;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox comboBox_Cliente;
        private ComboBox comboBox_Animais;
        private ComboBox comboBox_Servicos;
        private Label label_Cliente;
        private Label label_Animal;
        private Label label_Servico;
        private ListView Lista_Atestados;
        private Button Botao_Voltar;
        private Button Botao_Atendimento;
        private Label label_Preco;
        private TextBox txt_Preco;
        private DateTimePicker dtpData;
        private DateTimePicker dtpHora;
        private TextBox textBox_pesquisa;
        private Label label_pesquisa;
        private Label label_nome;
        private TextBox textBox_Nome;
        private Label label_data;
        private Button Botao_Atualizar;
        private Label lblProgresso;
        private ProgressBar progressBar;
        private Button button3;
    }
}
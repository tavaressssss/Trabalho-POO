namespace Trabalho_Final
{
    partial class MainForm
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
            Botao_Atendimentos = new Button();
            groupBox1 = new GroupBox();
            button1 = new Button();
            Botao_Sair = new Button();
            Botao_Animais = new Button();
            Botao_Clientes = new Button();
            labelUtilizador = new Label();
            label1 = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // Botao_Atendimentos
            // 
            Botao_Atendimentos.Location = new Point(19, 143);
            Botao_Atendimentos.Name = "Botao_Atendimentos";
            Botao_Atendimentos.Size = new Size(143, 50);
            Botao_Atendimentos.TabIndex = 5;
            Botao_Atendimentos.Text = "ATENDIMENTOS";
            Botao_Atendimentos.UseVisualStyleBackColor = true;
            Botao_Atendimentos.Click += Botao_Atendimentos_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(Botao_Sair);
            groupBox1.Controls.Add(Botao_Animais);
            groupBox1.Controls.Add(Botao_Clientes);
            groupBox1.Controls.Add(Botao_Atendimentos);
            groupBox1.Location = new Point(13, 68);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(454, 202);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            // 
            // button1
            // 
            button1.Location = new Point(156, 76);
            button1.Name = "button1";
            button1.Size = new Size(143, 50);
            button1.TabIndex = 9;
            button1.Text = "REGISTAR FUNCIONÁRIOS";
            button1.UseVisualStyleBackColor = true;
            // 
            // Botao_Sair
            // 
            Botao_Sair.Location = new Point(290, 143);
            Botao_Sair.Name = "Botao_Sair";
            Botao_Sair.Size = new Size(143, 50);
            Botao_Sair.TabIndex = 8;
            Botao_Sair.Text = "VOLTAR";
            Botao_Sair.UseVisualStyleBackColor = true;
            Botao_Sair.Click += Botao_Sair_Click;
            // 
            // Botao_Animais
            // 
            Botao_Animais.Location = new Point(290, 22);
            Botao_Animais.Name = "Botao_Animais";
            Botao_Animais.Size = new Size(143, 50);
            Botao_Animais.TabIndex = 7;
            Botao_Animais.Text = "ANIMAIS";
            Botao_Animais.UseVisualStyleBackColor = true;
            Botao_Animais.Click += Botao_Animais_Click;
            // 
            // Botao_Clientes
            // 
            Botao_Clientes.Location = new Point(19, 22);
            Botao_Clientes.Name = "Botao_Clientes";
            Botao_Clientes.Size = new Size(143, 50);
            Botao_Clientes.TabIndex = 6;
            Botao_Clientes.Text = "CLIENTES";
            Botao_Clientes.UseVisualStyleBackColor = true;
            Botao_Clientes.Click += Botao_Clientes_Click;
            // 
            // labelUtilizador
            // 
            labelUtilizador.AutoSize = true;
            labelUtilizador.Location = new Point(12, 9);
            labelUtilizador.Name = "labelUtilizador";
            labelUtilizador.RightToLeft = RightToLeft.Yes;
            labelUtilizador.Size = new Size(57, 15);
            labelUtilizador.TabIndex = 7;
            labelUtilizador.Text = "Utilizador";            
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(13, 41);
            label1.Name = "label1";
            label1.RightToLeft = RightToLeft.Yes;
            label1.Size = new Size(39, 15);
            label1.TabIndex = 8;
            label1.Text = "Cargo";            
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(497, 282);
            Controls.Add(label1);
            Controls.Add(labelUtilizador);
            Controls.Add(groupBox1);
            Name = "MainForm";
            Text = "Main";
            FormClosing += Form1_FormClosing;
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button Botao_Atendimentos;
        private GroupBox groupBox1;
        private Button Botao_Sair;
        private Button Botao_Animais;
        private Button Botao_Clientes;
        private Button button1;
        private Label labelUtilizador;
        private Label label1;
    }
}

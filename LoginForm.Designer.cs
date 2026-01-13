namespace ProjetoLogin
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtUtilizador;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnLogin;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            txtUtilizador = new TextBox();
            txtPassword = new TextBox();
            btnLogin = new Button();
            labelUtilizador = new Label();
            labelPassword = new Label();
            btnSair = new Button();
            checkBox1 = new CheckBox();
            SuspendLayout();
            // 
            // txtUtilizador
            // 
            txtUtilizador.Location = new Point(110, 18);
            txtUtilizador.Name = "txtUtilizador";
            txtUtilizador.Size = new Size(200, 23);
            txtUtilizador.TabIndex = 0;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(110, 70);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(200, 23);
            txtPassword.TabIndex = 1;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // btnLogin
            // 
            btnLogin.Image = (Image)resources.GetObject("btnLogin.Image");
            btnLogin.ImageAlign = ContentAlignment.MiddleLeft;
            btnLogin.Location = new Point(12, 116);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(101, 46);
            btnLogin.TabIndex = 2;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // labelUtilizador
            // 
            labelUtilizador.AutoSize = true;
            labelUtilizador.Location = new Point(12, 22);
            labelUtilizador.Name = "labelUtilizador";
            labelUtilizador.RightToLeft = RightToLeft.Yes;
            labelUtilizador.Size = new Size(57, 15);
            labelUtilizador.TabIndex = 3;
            labelUtilizador.Text = "Utilizador";
            // 
            // labelPassword
            // 
            labelPassword.AutoSize = true;
            labelPassword.Location = new Point(12, 73);
            labelPassword.Name = "labelPassword";
            labelPassword.RightToLeft = RightToLeft.Yes;
            labelPassword.Size = new Size(57, 15);
            labelPassword.TabIndex = 4;
            labelPassword.Text = "Password";
            // 
            // btnSair
            // 
            btnSair.Image = (Image)resources.GetObject("btnSair.Image");
            btnSair.ImageAlign = ContentAlignment.MiddleLeft;
            btnSair.Location = new Point(198, 116);
            btnSair.Name = "btnSair";
            btnSair.Size = new Size(112, 46);
            btnSair.TabIndex = 5;
            btnSair.Text = "Sair";
            btnSair.UseVisualStyleBackColor = true;
            btnSair.Click += btnSair_Click;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(316, 74);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(15, 14);
            checkBox1.TabIndex = 6;
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // LoginForm
            // 
            ClientSize = new Size(345, 185);
            Controls.Add(checkBox1);
            Controls.Add(btnSair);
            Controls.Add(labelPassword);
            Controls.Add(labelUtilizador);
            Controls.Add(txtUtilizador);
            Controls.Add(txtPassword);
            Controls.Add(btnLogin);
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            Shown += LoginForm_Shown;
            ResumeLayout(false);
            PerformLayout();
        }

        private Label labelUtilizador;
        private Label labelPassword;
        private Button btnSair;
        private CheckBox checkBox1;
    }
}

using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using Trabalho_Final;

namespace ProjetoLogin
{
    public partial class LoginForm : Form
    {
        // Esta variável garante que a mensagem RGPD só aparece uma vez.
        private bool _rgpdMostrado = false;

        public LoginForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;

            // Cria o administrador padrão caso o ficheiro não exista.
            // Isto garante que há sempre pelo menos um login válido.
            CriarAdminPadraoSeNaoExistir();

            this.Shown += LoginForm_Shown;

            // Oculta os caracteres da password
            txtPassword.UseSystemPasswordChar = true;
        }

        // =====================================================
        //                LÓGICA DO RGPD
        // =====================================================

        private void LoginForm_Shown(object sender, EventArgs e)
        {
            // Se o RGPD já foi mostrado antes, não volta a aparecer.
            if (_rgpdMostrado == true) return;

            // Mensagem apresentada ao utilizador segundo as normas RGPD
            string mensagemRGPD =
                "AVISO DE PROTEÇÃO DE DADOS (RGPD)\n\n" +
                "Esta aplicação recolhe e processa dados pessoais (Nome, NIF, Contactos) " +
                "estritamente para a gestão da Clínica Veterinária.\n\n" +
                "Ao prosseguir, declara que compreende que os dados serão usados de forma " +
                "responsável, segura e apenas para fins profissionais.\n\n" +
                "Aceita o uso destes dados para continuar?";

            DialogResult resultado = MessageBox.Show(
                mensagemRGPD,
                "Consentimento RGPD",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information
            );

            // Se o utilizador não aceitar, a aplicação encerra imediatamente.
            if (resultado == DialogResult.No)
            {
                Application.Exit();
            }
            else
            {
                // Marca que o aviso já foi mostrado.
                _rgpdMostrado = true;
            }
        }

        // =====================================================
        //     MÉTODOS AUXILIARES – GESTÃO DO FICHEIRO
        // =====================================================

        private void CriarAdminPadraoSeNaoExistir()
        {
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "funcionarios.csv");

            // Se o ficheiro não existir, cria-o com um utilizador administrador base.
            if (!File.Exists(filePath))
            {
                // Username: admin | Password: Admin20#0 (será guardada encriptada)
                string passHash = HashPassword("Admin20#0");

                try
                {
                    using (StreamWriter sw = new StreamWriter(filePath, false, Encoding.UTF8))
                    {
                        // Cabeçalho do ficheiro CSV
                        sw.WriteLine("Utilizador;Password;Cargo");

                        // Registo do administrador
                        sw.WriteLine($"admin;{passHash};Admin");
                    }
                }
                catch
                {
                    // Ignora erros silenciosamente
                }
            }
        }

        // Encripta (hash SHA256) a password recebida.
        // Importante: o hash não pode ser revertido.
        private string HashPassword(string password)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();

                // Converte os bytes para texto hexadecimal
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }

                return builder.ToString();
            }
        }

        // Verifica se a password introduzida corresponde ao hash guardado no ficheiro.
        private bool VerificarPassword(string enteredPassword, string storedHash)
        {
            string enteredHash = HashPassword(enteredPassword);
            return enteredHash.Equals(storedHash, StringComparison.OrdinalIgnoreCase);
        }

        // Verifica se o utilizador existe no ficheiro e devolve o cargo.
        private string VerificarLoginECargo(string username, string password, out string erro)
        {
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "funcionarios.csv");
            erro = "Erro desconhecido.";

            // Verifica se o ficheiro existe
            if (!File.Exists(filePath))
            {
                erro = "Ficheiro de funcionários não encontrado.";
                return null;
            }

            try
            {
                // Lê todas as linhas exceto o cabeçalho
                var lines = File.ReadAllLines(filePath, Encoding.UTF8).Skip(1);
                bool utilizadorEncontrado = false;

                // Percorre cada linha do ficheiro
                foreach (var line in lines)
                {
                    // Divide os campos separados por ponto e vírgula
                    var parts = line.Split(';');

                    if (parts.Length >= 3)
                    {
                        string fileUser = parts[0].Trim();
                        string filePass = parts[1].Trim();
                        string fileRole = parts[2].Trim();

                        // Verifica se o nome de utilizador coincide
                        if (username.Equals(fileUser, StringComparison.OrdinalIgnoreCase))
                        {
                            utilizadorEncontrado = true;

                            // Verifica a password
                            if (VerificarPassword(password, filePass))
                            {
                                erro = "";
                                return fileRole; // Login bem-sucedido → devolve cargo
                            }
                            else
                            {
                                erro = "A password está incorreta.";
                                return null;
                            }
                        }
                    }
                }

                // Se não encontrou o utilizador
                if (!utilizadorEncontrado)
                    erro = "O utilizador não existe.";
            }
            catch
            {
                erro = "Erro ao ler ficheiro de dados.";
            }

            return null;
        }

        // =====================================================
        //                  BOTÕES E EVENTOS
        // =====================================================

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUtilizador.Text.Trim();
            string password = txtPassword.Text.Trim();

            // Valida campos vazios
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Preencha todos os campos.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Verifica o login
            string mensagemDeErro;
            string cargo = VerificarLoginECargo(username, password, out mensagemDeErro);

            if (cargo != null)
            {
                // Login correto → abre o formulário principal
                this.Hide();

                // Envia também o cargo para controlo de permissões no menu principal
                MainForm main = new MainForm(username, cargo);
                main.ShowDialog();

                // Ao sair do MainForm, regressa ao ecrã de login
                this.Show();
                txtUtilizador.Clear();
                txtPassword.Clear();
                txtUtilizador.Focus();
            }
            else
            {
                // Mostra mensagem de erro detalhada
                MessageBox.Show(mensagemDeErro, "Erro de Login", MessageBoxButtons.OK, MessageBoxIcon.Error);

                // Decide qual campo limpar dependendo do erro
                if (mensagemDeErro.Contains("password"))
                {
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
                else
                {
                    txtUtilizador.Clear();
                    txtPassword.Clear();
                    txtUtilizador.Focus();
                }
            }
        }

        // Botão "Sair da aplicação"
        private void btnSair_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Deseja sair da aplicação?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        // Mostra/oculta password
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !checkBox1.Checked;
        }

        private void LoginForm_Load(object sender, EventArgs e) { }
    }
}
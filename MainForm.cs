// Diogo Soares 02/12/2025 + Gonçalo Santos 02/12/2025 + Maria Pereira 02/12/2025 + Moisés Dal´Col 02/12/2025
// Programa de Gestão Veterinária - Trabalho Final de Programação
using ProjetoLogin;
using ProjetoRegisto;
using System;
using System.Windows.Forms;

namespace Trabalho_Final
{
    public partial class MainForm : Form
    {
        // Variável para guardar o cargo do utilizador (Admin ou Funcionario)
        private string _cargoAtual;
        private string _utilizadorAtual;
        // Variável para saber se o fecho da janela é logout ou sair da app
        private bool _isLogout = false;

        // Construtor: O código que corre ao abrir o menu
        public MainForm(string user, string cargo)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Menu Principal";

            _cargoAtual = cargo;
            _utilizadorAtual = user;

            // --- MOSTRAR NA TELA ---
            // Verifica se as labels existem antes de mudar o texto
            if (labelUtilizador != null) labelUtilizador.Text = "Utilizador: " + _utilizadorAtual;
            if (label1 != null) label1.Text = "Cargo: " + _cargoAtual;
            // -----------------------

            // --- GARANTE QUE OS BOTÕES FUNCIONAM ---
            button1.Click += button1_Click;            

            ConfigurarPermissoes();
        }

        // Função que esconde ou mostra botões dependendo se é Admin ou não
        private void ConfigurarPermissoes()
        {
            string cargoLower = _cargoAtual.Trim().ToLower();

            // 1. Botões visíveis para todos
            Botao_Sair.Visible = true;
            Botao_Atendimentos.Visible = true;
            Botao_Clientes.Visible = true;
            Botao_Animais.Visible = true;

            // 2. Botão Registar apenas para Admin
            if (cargoLower == "admin")
            {
                button1.Visible = true;
                button1.Enabled = true;
            }
            else
            {
                button1.Visible = false;
                button1.Enabled = false;
            }
        }

        // --- BOTÃO VOLTAR / SAIR (LOGOUT) ---
        private void Botao_Sair_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Deseja voltar ao login?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _isLogout = true;
                this.Close();
            }
        }

        // --- EVENTO DE FECHO DA JANELA (X ou Alt+F4) ---
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.ApplicationExitCall || _isLogout) return;

            if (MessageBox.Show("Deseja fechar a aplicação?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                e.Cancel = true;
            }
            else
            {
                Environment.Exit(0);
            }
        }

        // --- BOTÕES DE NAVEGAÇÃO ---

        // 1. Registar Funcionários
        private void button1_Click(object sender, EventArgs e)
        {
            RegistoForm registo = new RegistoForm(_cargoAtual);
            this.Hide();
            registo.ShowDialog();
            this.Show();
        }

        // 2. Atendimentos
        private void Botao_Atendimentos_Click(object sender, EventArgs e)
        {
            AtendimentoForm atendimentoForm = new AtendimentoForm();
            this.Hide();
            atendimentoForm.ShowDialog();
            this.Show();
        }

        // 3. Clientes
        private void Botao_Clientes_Click(object sender, EventArgs e)
        {
            ClientesForm ClientesForm = new ClientesForm();
            this.Hide();
            ClientesForm.ShowDialog();
            this.Show();
        }

        // 4. Animais
        private void Botao_Animais_Click(object sender, EventArgs e)
        {
            AnimaisForm AnimaisForm = new AnimaisForm();
            this.Hide();
            AnimaisForm.ShowDialog();
            this.Show();
        }

        // Botão redundante (caso o designer ainda use o button2_Click)
        private void button2_Click(object sender, EventArgs e)
        {
            Botao_Atendimentos_Click(sender, e);
        }       
    }
}
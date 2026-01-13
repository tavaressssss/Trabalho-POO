using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace ProjetoRegisto
{
    // Formulário responsável pela gestão de registos de utilizadores/funcionários.
    // Permite criar, listar, eliminar e fazer backup de utilizadores persistidos em CSV.
    public partial class RegistoForm : Form
    {
        // Guarda o cargo do utilizador que abriu o formulário (ex: Admin, Funcionario)
        private string _cargoAtual;
        // Caminhos para o ficheiro principal e backup dos funcionários
        private const string FilePath = "funcionarios.csv";
        private const string BackupPath = "funcionarios_backup.csv";
        // Flag para indicar se o utilizador clicou no botão voltar (evita pedir confirmação no FormClosing)
        private bool clicouVoltar = false;

        // Construtor do formulário: recebe o cargo e inicializa a UI
        public RegistoForm(string cargo)
        {
            InitializeComponent(); // Método gerado pelo designer que cria os controlos
            this.StartPosition = FormStartPosition.CenterScreen; // Centraliza a janela
            _cargoAtual = cargo; // Guarda o cargo passado

            // Define que os campos de password mostrem caracteres mascarados
            txtPassword.UseSystemPasswordChar = true;
            txtConfPaassword.UseSystemPasswordChar = true;

            // Configura a ListView e carrega os dados existentes (se houver)
            ConfigurarListView();
            VerificarRestauroInicial(); // Se o ficheiro principal estiver ausente, tenta restaurar do backup
            CarregarDadosListView(); // Carrega utilizadores para a ListView

            // Regista o evento de FormClosing para perguntar confirmação ao fechar
            this.FormClosing += RegistoForm_FormClosing;
        }

        // Configura colunas e propriedades da ListView
        private void ConfigurarListView()
        {
            listView1.View = View.Details; // Modo detalhes, com colunas
            listView1.FullRowSelect = true; // Seleciona a linha inteira quando clicada
            listView1.GridLines = true; // Mostra linhas de grelha
            listView1.Columns.Clear(); // Limpa colunas existentes
            listView1.Columns.Add("Utilizador", 150); // Coluna de utilizador
            listView1.Columns.Add("Tipo", 100); // Coluna de tipo/cargo
        }

        // Se o ficheiro principal não existir e existir backup, restaura o backup para o ficheiro principal
        private void VerificarRestauroInicial()
        {
            if (!File.Exists(FilePath) && File.Exists(BackupPath))
            {
                try
                {
                    File.Copy(BackupPath, FilePath, true); // Copia sempre substituindo
                    MessageBox.Show("Ficheiro principal restaurado do Backup.", "Restauro", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (IOException)
                {
                    // Informa se houver problema (ficheiro aberto por outro processo)
                    MessageBox.Show("Erro: Os ficheiros estão abertos.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Lê o CSV e popula a ListView com utilizadores, ignorando o Admin
        private void CarregarDadosListView()
        {
            listView1.Items.Clear(); // Limpa a listview antes de carregar
            if (!File.Exists(FilePath)) return; // Se não existir ficheiro, nada a fazer

            try
            {
                var linhas = File.ReadAllLines(FilePath, Encoding.UTF8); // Lê todas as linhas do CSV
                for (int i = 1; i < linhas.Length; i++) // Começa em 1 para ignorar cabeçalho
                {
                    string linha = linhas[i];
                    if (string.IsNullOrWhiteSpace(linha)) continue; // Ignora linhas vazias

                    string[] colunas;

                    // Tenta dividir por ponto e vírgula (formato novo)
                    if (linha.Contains(";"))
                    {
                        colunas = linha.Split(';');
                    }
                    else // Se não tiver ; tenta vírgula (formato antigo)
                    {
                        colunas = linha.Split(',');
                    }

                    if (colunas.Length >= 3)
                    {
                        string username = colunas[0]; // Nome de utilizador
                        string cargo = colunas[2].Trim(); // Cargo/Tipo

                        // Não mostra Admin na lista por razões de segurança/interface
                        if (cargo.Equals("Admin", StringComparison.OrdinalIgnoreCase) ||
                            username.Equals("admin", StringComparison.OrdinalIgnoreCase))
                        {
                            continue; // Pula
                        }

                        // Cria item e adiciona à listview
                        ListViewItem item = new ListViewItem(username);
                        item.SubItems.Add(cargo);
                        listView1.Items.Add(item);
                    }
                }
            }
            catch { /* Ignora erros de leitura para não bloquear a UI */ }
        }

        // Evento do botão Registar: valida e persiste um novo utilizador
        private void btnRegistar_Click(object sender, EventArgs e)
        {
            string user = txtuser.Text.Trim(); // Le o username do textbox
            string pass = txtPassword.Text.Trim(); // Le a password
            string conf = txtConfPaassword.Text.Trim(); // Le confirmação da password

            if (!ValidarRegisto(user, pass, conf)) return; // Valida o registo antes de gravar

            if (SaveUserToCsv(user, pass)) // Grava no CSV se válido
            {
                MessageBox.Show("Registado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtuser.Clear(); // Limpa campos
                txtPassword.Clear();
                txtConfPaassword.Clear();
                CarregarDadosListView(); // Atualiza listview com novo utilizador
            }
        }

        // Grava o utilizador no ficheiro CSV, guardando o hash da password
        private bool SaveUserToCsv(string username, string password)
        {
            string hash = HashPassword(password); // Calcula hash SHA256 da password

            // Constrói a linha em formato com ponto e vírgula para compatibilidade com Excel
            string linha = $"{username};{hash};Funcionario";

            try
            {
                // Se o ficheiro não existir, cria e escreve cabeçalho
                if (!File.Exists(FilePath))
                {
                    using (StreamWriter sw = new StreamWriter(FilePath, false, Encoding.UTF8))
                    {
                        sw.WriteLine("Utilizador;Password;Cargo"); // Cabeçalho separado por ;
                    }
                }

                // Abre em modo append e escreve a nova linha
                using (StreamWriter sw = new StreamWriter(FilePath, true, Encoding.UTF8))
                {
                    sw.WriteLine(linha);
                }

                return true; // Sucesso
            }
            catch (IOException)
            {
                // Trata caso em que o ficheiro esteja aberto por outro processo
                MessageBox.Show("Erro: Ficheiro aberto noutro programa.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Botão Voltar: confirma e fecha o formulário retornando ao menu
        private void btnVoltar_Click(object sender, EventArgs e)
        {
            // Pergunta de confirmação para voltar ao menu
            if (MessageBox.Show("Deseja voltar ao menu?", "Voltar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                clicouVoltar = true; // Marca que o close veio do botão voltar
                this.Close(); // Fecha o formulário
            }
        }

        // Evento de fecho do formulário: pede confirmação ao utilizador, exceto se veio do voltar
        private void RegistoForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (clicouVoltar) return; // Se já veio do botão voltar não pede confirmação

            if (MessageBox.Show("Deseja fechar a aplicação?", "Sair", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                e.Cancel = true; // Cancela o fecho
            else
                Environment.Exit(0); // Sai da aplicação
        }

        // Eliminar utilizador: remove a linha correspondente do CSV e adiciona ao backup
        private void button1_Click(object sender, EventArgs e) // Eliminar
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Selecione um funcionário.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string userParaEliminar = listView1.SelectedItems[0].Text;

            if (userParaEliminar.Equals("admin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Não pode eliminar o Administrador.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show($"Eliminar '{userParaEliminar}'?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    List<string> linhas = File.ReadAllLines(FilePath, Encoding.UTF8).ToList();
                    List<string> novasLinhas = new List<string>();
                    string linhaBackup = "";
                    bool apagou = false;

                    for (int i = 0; i < linhas.Count; i++)
                    {
                        if (i == 0) { novasLinhas.Add(linhas[i]); continue; } // Cabeçalho

                        string linhaAtual = linhas[i];
                        if (string.IsNullOrWhiteSpace(linhaAtual)) continue;

                        // Deteta separador (; ou ,)
                        char separador = linhaAtual.Contains(';') ? ';' : ',';
                        string[] p = linhaAtual.Split(separador);

                        if (p.Length > 0 && p[0].Trim().Equals(userParaEliminar, StringComparison.OrdinalIgnoreCase))
                        {
                            linhaBackup = linhaAtual; // Guarda a linha para o backup
                            apagou = true;
                        }
                        else
                        {
                            novasLinhas.Add(linhaAtual);
                        }
                    }

                    if (apagou)
                    {
                        // 1. Atualiza o ficheiro PRINCIPAL (remove o user)
                        File.WriteAllLines(FilePath, novasLinhas, Encoding.UTF8);

                        // 2. Lógica de BACKUP sem duplicar
                        bool jaExisteNoBackup = false;

                        // Verifica se o ficheiro de backup existe
                        if (File.Exists(BackupPath))
                        {
                            // Lê o backup para ver se este user já lá está
                            var linhasBackup = File.ReadAllLines(BackupPath, Encoding.UTF8);
                            foreach (var l in linhasBackup)
                            {
                                char sep = l.Contains(';') ? ';' : ',';
                                var parts = l.Split(sep);
                                if (parts.Length > 0 && parts[0].Trim().Equals(userParaEliminar, StringComparison.OrdinalIgnoreCase))
                                {
                                    jaExisteNoBackup = true;
                                    break;
                                }
                            }
                        }
                        else
                        {
                            // Se não existe backup, cria com cabeçalho
                            File.WriteAllText(BackupPath, "Utilizador;Password;Cargo" + Environment.NewLine, Encoding.UTF8);
                        }

                        // SÓ adiciona ao backup se NÃO existir lá
                        if (!jaExisteNoBackup)
                        {
                            File.AppendAllText(BackupPath, linhaBackup + Environment.NewLine, Encoding.UTF8);
                        }

                        MessageBox.Show("Utilizador eliminado.", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CarregarDadosListView();
                    }
                }
                catch (IOException)
                {
                    MessageBox.Show("Erro: Ficheiro aberto.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Backup: mostra barra de progresso simulada e copia ficheiro para backup
        private async void button3_Click(object sender, EventArgs e) // Backup
        {
            try
            {
                if (!File.Exists(FilePath)) return; // Se não existe ficheiro, sai

                if (progressBar != null)
                {
                    // Mostra progress bar e texto de progresso
                    progressBar.Visible = true; lblProgresso.Visible = true; lblProgresso.BringToFront();
                    progressBar.Value = 0; lblProgresso.Text = "0%";
                }

                button1.Enabled = false; // Desativa botão eliminar durante backup

                // Simula progresso para efeito visual
                for (int i = 0; i <= 100; i += 10)
                {
                    if (progressBar != null) progressBar.Value = i;
                    if (lblProgresso != null) { lblProgresso.Text = i + "%"; lblProgresso.Refresh(); }
                    await Task.Delay(20);
                }

                File.Copy(FilePath, BackupPath, true); // Copia ficheiro para backup
                MessageBox.Show("Backup realizado!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch { }
            finally
            {
                // Esconde controles e reativa botões
                if (progressBar != null) progressBar.Visible = false;
                if (lblProgresso != null) lblProgresso.Visible = false;
                button1.Enabled = true;
            }
        }

        // Calcula hash SHA256 da password para persistência segura
        private string HashPassword(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes) sb.Append(b.ToString("x2")); // Converte cada byte para hex
                return sb.ToString();
            }
        }

        // Valida o registo: campos obrigatórios, pattern do username e força da password
        private bool ValidarRegisto(string u, string p, string c)
        {
            // Verifica se os campos estão preenchidos
            if (string.IsNullOrWhiteSpace(u) || string.IsNullOrWhiteSpace(p)) { MessageBox.Show("Preencha tudo.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }

            // Verifica se as passwords coincidem
            if (p != c) { MessageBox.Show("Passwords não coincidem.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); return false; }

            // Valida o formato do username (entre 3 a 15 caracteres, apenas letras)
            // Nota: Para usar Regex, certifique-se de ter 'using System.Text.RegularExpressions;' no topo
            if (!System.Text.RegularExpressions.Regex.IsMatch(u, @"^[\p{L}]{3,15}$")) { MessageBox.Show("Utilizador inválido (3-15 letras).", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }

            // Verifica se o utilizador já existe no sistema
            if (UserExists(u)) { MessageBox.Show("Utilizador já existe.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); return false; }

            List<string> erros = new List<string>();

            // Regras de complexidade da password
            if (p.Length < 8) erros.Add("Mínimo 8 caracteres");
            if (!p.Any(char.IsUpper)) erros.Add("1 Maiúscula");
            if (!p.Any(char.IsLower)) erros.Add("1 Minúscula");
            if (!p.Any(char.IsDigit)) erros.Add("1 Número");

            // --- NOVA REGRA: CARACTER ESPECIAL ---
            // Verifica se existe algum caracter que NÃO seja letra nem dígito
            if (!p.Any(ch => !char.IsLetterOrDigit(ch))) erros.Add("1 Caracter especial");

            if (erros.Count > 0) { MessageBox.Show("Password fraca:\n" + string.Join("\n", erros), "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }

            return true; // Tudo válido
        }

        // Verifica se já existe um utilizador com o mesmo username no ficheiro
        private bool UserExists(string username)
        {
            if (!File.Exists(FilePath)) return false;
            try
            {
                foreach (string line in File.ReadAllLines(FilePath, Encoding.UTF8))
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    // Deteta o separador correto
                    char separador = line.Contains(';') ? ';' : ',';
                    var parts = line.Split(separador);

                    if (parts.Length > 0 && parts[0].Trim().Equals(username, StringComparison.OrdinalIgnoreCase))
                        return true;
                }
            }
            catch { }
            return false;
        }

        // Alterna visibilidade das passwords quando checks mudam
        private void checkBox1_CheckedChanged(object sender, EventArgs e) { txtPassword.UseSystemPasswordChar = !checkBox1.Checked; }
        private void checkBox2_CheckedChanged(object sender, EventArgs e) { txtConfPaassword.UseSystemPasswordChar = !checkBox2.Checked; }
    }
}
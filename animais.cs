using System;
using System.Drawing;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Trabalho_Final
{
    // Formulário responsável pela gestão de animais associados a clientes
    // Permite inserir, atualizar, listar e fazer backup dos animais no disco.
    public partial class AnimaisForm : Form
    {
        // =====================================================
        //              VARIÁVEIS GLOBAIS E CAMINHOS
        // =====================================================

        // Caminho base para os ficheiros CSV (diretoria onde o executável corre)
        private readonly string pastaDestinoCsv = AppDomain.CurrentDomain.BaseDirectory;

        // Nomes dos ficheiros para clientes e animais
        private readonly string nomeFicheiroClientes = "clientes.csv";
        private readonly string nomeFicheiroAnimais = "animais.csv";

        // --- GESTÃO DE MEMÓRIA (ARRAYS) ---
        // Estrutura interna para armazenar animais em memória.
        // Inicia com capacidade para 100, mas será redimensionado se necessário.
        private AnimalExp[] arrayAnimais = new AnimalExp[100];

        // Contador para saber quantos animais válidos existem no array
        private int totalAnimais = 0;

        // Controla o estado da edição: -1 significa modo de "Inserção", outro valor é o ID a editar
        private int _idAnimalEmEdicao = -1;

        // =====================================================
        //              CLASSES AUXILIARES
        // =====================================================

        // Classe auxiliar que estende a classe base 'Animal' para incluir dados específicos deste formulário
        public class AnimalExp : Animal
        {
            public int Id { get; set; }
            public string Genero { get; set; }
            public DateTime DataNascimento { get; set; }

            public AnimalExp(int id, string dono, string nome, string especie, string genero, DateTime data)
                : base(dono, nome, especie)
            {
                Id = id; Genero = genero; DataNascimento = data;
            }
        }

        // =====================================================
        //              INICIALIZAÇÃO
        // =====================================================

        // Construtor: inicializa UI, liga eventos e configura estados iniciais
        public AnimaisForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;

            // Ligação de Eventos (Triggers)
            this.Load += animal_Load;

            button1.Click += button1_Click;
            button2.Click += button2_Click;

            // É importante ligar o evento do botão de backup (button3) se ele existir no designer
            if (button3 != null) button3.Click += button3_Click;

            listView1.SelectedIndexChanged += listView1_SelectedIndexChanged;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
        }

        // Evento de Load: corre quando a janela abre
        private void animal_Load(object sender, EventArgs e)
        {
            // Configuração visual da data (apenas dia/mês/ano)
            dtpDataNasc.Format = DateTimePickerFormat.Short;

            ConfigurarTabela();

            // Esconder elementos de progresso (usados apenas no backup)
            if (progressBar != null) progressBar.Visible = false;
            if (lblProgresso != null) lblProgresso.Visible = false;

            // Configuração das ComboBoxes para impedir escrita manual (apenas seleção)
            cmbDono.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEspecie.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGenero.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;

            // Configura o filtro de pesquisa
            comboBox1.Items.Clear();
            comboBox1.Items.Add("Todas");
            comboBox1.Items.AddRange(new object[] { "Cão", "Gato", "Pássaro", "Coelho", "Hamster" });
            comboBox1.SelectedIndex = 0;

            // Carregamento de dados
            PreencherCombosFixos();
            RestaurarBackupSeNecessario();       // Recupera dados se o ficheiro principal tiver sido apagado
            CarregarAnimaisDoDiscoParaArray();   // Lê o CSV para a memória RAM (Array)
            CarregarDonosDeFicheiroClientes();   // Lê os clientes para preencher a combobox de donos
            AtualizarListViewPeloArray();        // Desenha a tabela no ecrã

            ConfigurarBotoes(false); // Estado inicial: modo de inserção
            LimparCampos();
        }

        // =====================================================
        //              GESTÃO DE FICHEIROS (I/O)
        // =====================================================

        // Restaura ficheiro de animais a partir do backup se o principal não existir
        private void RestaurarBackupSeNecessario()
        {
            string ficheiroPrincipal = Path.Combine(pastaDestinoCsv, nomeFicheiroAnimais);
            string ficheiroBackup = Path.Combine(pastaDestinoCsv, "animais_backup.csv");

            // Se perdemos o ficheiro principal mas temos cópia de segurança, restauramos a cópia
            if (!File.Exists(ficheiroPrincipal) && File.Exists(ficheiroBackup))
            {
                File.Copy(ficheiroBackup, ficheiroPrincipal, true);
            }
        }

        // Lê o ficheiro de clientes para popular a combo de donos
        private void CarregarDonosDeFicheiroClientes()
        {
            cmbDono.Items.Clear();

            string caminhoClientes = Path.Combine(pastaDestinoCsv, nomeFicheiroClientes);

            if (!File.Exists(caminhoClientes)) return;

            try
            {
                // Uso de 'using' garante que o ficheiro é fechado mesmo se houver erro
                using (var sr = new StreamReader(caminhoClientes, Encoding.UTF8))
                {
                    string linha;
                    bool primeira = true;

                    while ((linha = sr.ReadLine()) != null)
                    {
                        if (primeira) { primeira = false; continue; } // Salta o cabeçalho
                        if (string.IsNullOrWhiteSpace(linha)) continue;

                        string[] p = linha.Split(';');

                        if (p.Length >= 2)
                        {
                            string id = p[0].Trim();
                            string nome = p[1].Trim().Replace("\"", ""); // Remove aspas do CSV

                            // Adiciona no formato "ID - Nome" para fácil identificação visual
                            cmbDono.Items.Add($"{id} - {nome}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar clientes: " + ex.Message,
                                "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            if (cmbDono.Items.Count > 0)
                cmbDono.SelectedIndex = 0;
        }

        // Carrega animais do ficheiro para o array em memória
        private void CarregarAnimaisDoDiscoParaArray()
        {
            // Reinicia o array
            arrayAnimais = new AnimalExp[100];
            totalAnimais = 0;
            string caminho = Path.Combine(pastaDestinoCsv, nomeFicheiroAnimais);

            if (!File.Exists(caminho)) return;

            try
            {
                string[] linhas = File.ReadAllLines(caminho, Encoding.UTF8);

                // Lógica de Redimensionamento do Array:
                // Se o ficheiro tiver mais linhas do que o array suporta, aumentamos o array.
                if (linhas.Length > arrayAnimais.Length) Array.Resize(ref arrayAnimais, linhas.Length + 50);

                // Começa em 1 para saltar o cabeçalho
                for (int i = 1; i < linhas.Length; i++)
                {
                    string linha = linhas[i];
                    if (string.IsNullOrWhiteSpace(linha)) continue;

                    string[] p = linha.Split(';');
                    if (p.Length >= 6)
                    {
                        // Parsing (conversão) dos dados lidos
                        int id = int.Parse(p[0].Trim());
                        string dono = p[1].Replace("\"", "").Trim();
                        string nome = p[2].Replace("\"", "").Trim();
                        string esp = p[3].Replace("\"", "").Trim();
                        string gen = p[4].Replace("\"", "").Trim();
                        DateTime data = DateTime.Parse(p[5].Trim());

                        // Guarda no array na posição 'totalAnimais' e incrementa o contador
                        arrayAnimais[totalAnimais] = new AnimalExp(id, dono, nome, esp, gen, data);
                        totalAnimais++;
                    }
                }
            }
            catch { }
        }

        // Persiste o array de animais no ficheiro CSV com cabeçalho
        private void SalvarArrayNoDisco()
        {
            string caminho = Path.Combine(pastaDestinoCsv, nomeFicheiroAnimais);
            try
            {
                // Abre o ficheiro em modo de escrita (false = sobrescrever o ficheiro todo)
                using (StreamWriter sw = new StreamWriter(caminho, false, Encoding.UTF8))
                {
                    sw.WriteLine("Código;Dono;Nome;Espécie;Género;Data de nascimento");

                    // Percorre o array apenas até 'totalAnimais' (ignora posições vazias)
                    for (int i = 0; i < totalAnimais; i++)
                    {
                        AnimalExp a = arrayAnimais[i];
                        // Formatação CSV com aspas triplas para garantir compatibilidade com Excel
                        string linha = string.Format("{0};\"\"\"{1}\"\"\";\"\"\"{2}\"\"\";\"\"\"{3}\"\"\";\"\"\"{4}\"\"\";{5}",
                            a.Id, a.Dono, a.Nome, a.Especie, a.Genero, a.DataNascimento.ToString("dd/MM/yyyy"));
                        sw.WriteLine(linha);
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Erro ao gravar: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        // =====================================================
        //              MÉTODOS DE UI E LÓGICA
        // =====================================================

        // Configura colunas e estilo da ListView que mostra os animais
        private void ConfigurarTabela()
        {
            listView1.View = View.Details;
            listView1.GridLines = true;
            listView1.FullRowSelect = true; // Permite selecionar a linha toda clicando em qualquer coluna
            listView1.Columns.Clear();
            listView1.Columns.Add("Cód", 50);
            listView1.Columns.Add("Dono", 200);
            listView1.Columns.Add("Nome", 100);
            listView1.Columns.Add("Espécie", 80);
            listView1.Columns.Add("Género", 80);
            listView1.Columns.Add("Data Nasc.", 100);
        }

        private void PreencherCombosFixos()
        {
            cmbEspecie.Items.Clear();
            cmbEspecie.Items.AddRange(new object[] { "Cão", "Gato", "Pássaro", "Coelho", "Hamster" });
            if (cmbEspecie.Items.Count > 0) cmbEspecie.SelectedIndex = 0;

            cmbGenero.Items.Clear();
            cmbGenero.Items.AddRange(new object[] { "Macho", "Fêmea" });
            if (cmbGenero.Items.Count > 0) cmbGenero.SelectedIndex = 0;
        }

        // Atualiza a ListView com base no array em memória e num filtro opcional de espécie
        private void AtualizarListViewPeloArray(string filtroEspecie = "Todas")
        {
            listView1.Items.Clear();
            for (int i = 0; i < totalAnimais; i++)
            {
                AnimalExp a = arrayAnimais[i];
                // Aplica filtro se não for "Todas"
                if (filtroEspecie != "Todas" && !a.Especie.Equals(filtroEspecie, StringComparison.OrdinalIgnoreCase)) continue;

                var item = new ListViewItem(a.Id.ToString());
                item.SubItems.Add(a.Dono);
                item.SubItems.Add(a.Nome);
                item.SubItems.Add(a.Especie);
                item.SubItems.Add(a.Genero);
                item.SubItems.Add(a.DataNascimento.ToShortDateString());
                listView1.Items.Add(item);
            }
            if (listView1.Items.Count == 0) listView1.Items.Add(new ListViewItem("Sem registos encontrados"));
        }

        // Adiciona um novo animal ao array e guarda no disco
        private void AdicionarNovoAnimal(int codigo)
        {
            AnimalExp novo = new AnimalExp(
                codigo, cmbDono.Text.Trim(), txtNome.Text.Trim(),
                cmbEspecie.Text, cmbGenero.Text, dtpDataNasc.Value
            );

            // Verifica se o array está cheio antes de adicionar. Se estiver, duplica o tamanho.
            if (totalAnimais >= arrayAnimais.Length) Array.Resize(ref arrayAnimais, arrayAnimais.Length * 2);

            arrayAnimais[totalAnimais] = novo;
            totalAnimais++;

            SalvarArrayNoDisco(); // Persistência imediata
        }

        // Atualiza um animal existente no array e guarda as alterações
        private void AtualizarAnimalNoArray(int id)
        {
            // Procura linearmente o animal pelo ID
            for (int i = 0; i < totalAnimais; i++)
            {
                if (arrayAnimais[i].Id == id)
                {
                    // Atualiza os dados em memória
                    arrayAnimais[i].Dono = cmbDono.Text.Trim();
                    arrayAnimais[i].Nome = txtNome.Text.Trim();
                    arrayAnimais[i].Especie = cmbEspecie.Text;
                    arrayAnimais[i].Genero = cmbGenero.Text;
                    arrayAnimais[i].DataNascimento = dtpDataNasc.Value;
                    break;
                }
            }
            SalvarArrayNoDisco(); // Grava tudo de novo no disco
        }

        // Gera um ID automático (Autoincremento simples baseado no maior ID existente)
        private int ObterProximoCodigoAnimal()
        {
            int max = 0;
            for (int i = 0; i < totalAnimais; i++) { if (arrayAnimais[i].Id > max) max = arrayAnimais[i].Id; }
            return max + 1;
        }

        // Ao selecionar um item na ListView, preenche os campos para edição
        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                LimparCampos();
                _idAnimalEmEdicao = -1;
                ConfigurarBotoes(false); // Volta ao modo de inserção
                return;
            }

            ListViewItem item = listView1.SelectedItems[0];
            if (item.Text == "Sem registos encontrados") return;

            if (int.TryParse(item.SubItems[0].Text, out int id))
            {
                _idAnimalEmEdicao = id;
                AnimalExp sel = null;
                // Encontra o objeto original no array
                for (int i = 0; i < totalAnimais; i++) { if (arrayAnimais[i].Id == id) { sel = arrayAnimais[i]; break; } }

                if (sel != null)
                {
                    // Lógica para selecionar o dono correto na ComboBox
                    string nomeDono = sel.Dono.Trim();
                    int idx = cmbDono.FindStringExact(nomeDono);
                    if (idx != -1) cmbDono.SelectedIndex = idx; else { cmbDono.Items.Add(nomeDono); cmbDono.SelectedItem = nomeDono; }

                    cmbDono.Enabled = true;
                    txtNome.Text = sel.Nome;
                    cmbEspecie.Text = sel.Especie;
                    cmbGenero.Text = sel.Genero;
                    dtpDataNasc.Value = sel.DataNascimento;
                }
                ConfigurarBotoes(true); // Ativa modo de edição (botão Atualizar)
            }
        }

        // =====================================================
        //              BOTÕES E EVENTOS DE AÇÃO
        // =====================================================

        // Botão INSERIR
        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cmbDono.Text) || string.IsNullOrWhiteSpace(txtNome.Text))
            { MessageBox.Show("Preencha Dono e Nome.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            try
            {
                int codigo = ObterProximoCodigoAnimal();
                AdicionarNovoAnimal(codigo);
                AtualizarListViewPeloArray(comboBox1.SelectedItem?.ToString());
                MessageBox.Show("Inserido!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimparCampos();
            }
            catch (Exception ex) { MessageBox.Show("Erro: " + ex.Message); }
        }

        // Botão ATUALIZAR
        private void button2_Click(object sender, EventArgs e)
        {
            if (_idAnimalEmEdicao == -1 || string.IsNullOrWhiteSpace(txtNome.Text)) return;

            try
            {
                AtualizarAnimalNoArray(_idAnimalEmEdicao);
                MessageBox.Show("Atualizado!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                AtualizarListViewPeloArray(comboBox1.SelectedItem?.ToString());
                LimparCampos();
                _idAnimalEmEdicao = -1;
                ConfigurarBotoes(false);
            }
            catch (Exception ex) { MessageBox.Show("Erro: " + ex.Message); }
        }

        // Botão BACKUP (Lógica Assíncrona)
        private async void button3_Click(object sender, EventArgs e)
        {
            try
            {
                string origem = Path.Combine(pastaDestinoCsv, nomeFicheiroAnimais);
                string destino = Path.Combine(pastaDestinoCsv, "animais_backup.csv");
                if (!File.Exists(origem)) { MessageBox.Show("Sem dados.", "Aviso"); return; }

                // Prepara a UI para o backup
                if (progressBar != null) { progressBar.Visible = true; progressBar.Value = 0; }
                if (lblProgresso != null) { lblProgresso.Visible = true; lblProgresso.BringToFront(); lblProgresso.Text = "0%"; }

                // Desativa botões para evitar conflitos durante a cópia
                button1.Enabled = false; button2.Enabled = false; if (button3 != null) button3.Enabled = false;

                // Simulação de progresso (Async/Await evita congelar o ecrã)
                for (int i = 0; i <= 100; i += 10)
                {
                    if (progressBar != null) progressBar.Value = i;
                    if (lblProgresso != null) { lblProgresso.Text = i + "%"; lblProgresso.Refresh(); }
                    await Task.Delay(20); // Pausa não bloqueante
                }

                // Cópia física do ficheiro
                File.Copy(origem, destino, true);
                MessageBox.Show("Backup OK!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch { }
            finally
            {
                // Restaura estado original da UI
                if (progressBar != null) progressBar.Visible = false;
                if (lblProgresso != null) lblProgresso.Visible = false;
                if (button3 != null) button3.Enabled = true;
                ConfigurarBotoes(_idAnimalEmEdicao != -1);
            }
        }

        // Atualiza filtro de espécie quando a combobox muda
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            AtualizarListViewPeloArray(comboBox1.SelectedItem?.ToString());
        }

        private void LimparCampos()
        {
            txtNome.Clear();
            if (cmbEspecie.Items.Count > 0) cmbEspecie.SelectedIndex = 0;
            if (cmbGenero.Items.Count > 0) cmbGenero.SelectedIndex = 0;
            dtpDataNasc.Value = DateTime.Today;
            if (cmbDono.Items.Count > 0) cmbDono.SelectedIndex = 0;
        }

        private void ConfigurarBotoes(bool modoEdicao)
        {
            button1.Enabled = !modoEdicao; // Habilita Inserir se NÃO estiver em edição
            button2.Enabled = modoEdicao;  // Habilita Atualizar se ESTIVER em edição
        }

        private bool clicouVoltar = false;

        private void Botao_Voltar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Voltar ao menu?", "Voltar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            { clicouVoltar = true; this.Close(); }
        }

        private void AnimaisForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (clicouVoltar) return;
            if (MessageBox.Show("Sair da aplicação?", "Sair", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No) e.Cancel = true;
            else Environment.Exit(0);
        }
    }
}
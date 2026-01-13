using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks; // Necessário para o Backup
using System.Windows.Forms;

namespace Trabalho_Final
{
    public partial class AtendimentoForm : Form
    {
        // =====================================================
        //              CLASSES AUXILIARES
        // =====================================================

        // Classe auxiliar para exibir o Nome e a Espécie do animal corretamente na ComboBox
        public class AnimalComboItem
        {
            public Animal AnimalReal { get; private set; }

            public AnimalComboItem(Animal animal)
            {
                AnimalReal = animal;
            }

            // O método ToString define o que aparece visualmente na lista
            public override string ToString()
            {
                return $"{AnimalReal.Nome} ({AnimalReal.Especie})";
            }
        }

        // =====================================================
        //              VARIÁVEIS GLOBAIS
        // =====================================================

        // --- ARRAYS E GESTÃO DE MEMÓRIA ---
        // Array fixo para armazenar os atendimentos carregados do ficheiro (limite inicial de 100)
        private Atendimento[] arrayAtendimentos = new Atendimento[100];
        // Contador para saber quantos atendimentos válidos existem no array
        private int totalAtendimentos = 0;

        // Array para armazenar os animais carregados do ficheiro 'animais.csv'
        private Animal[] arrayAnimais = new Animal[100];
        // Contador para saber quantos animais válidos existem no array
        private int totalAnimais = 0;

        // Variáveis para guardar os caminhos completos dos ficheiros CSV
        private string caminhoFicheiroRegistos;
        private string caminhoFicheiroAnimais;

        public AtendimentoForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Gestão de Atendimentos";

            this.Load += AtendimentoForm_Load;

            // Define o caminho dinâmico para os ficheiros baseados na pasta de execução do programa
            string pasta = AppDomain.CurrentDomain.BaseDirectory;
            caminhoFicheiroRegistos = Path.Combine(pasta, "registos.csv");
            caminhoFicheiroAnimais = Path.Combine(pasta, "animais.csv");

            // Ligar evento do botão de backup (se existir no designer)
            if (button3 != null) button3.Click += button3_Click;
        }

        private void AtendimentoForm_Load(object sender, EventArgs e)
        {
            // 1. Configurações Visuais Iniciais
            dtpData.Value = DateTime.Now;
            dtpHora.Value = DateTime.Now;

            // Bloqueia campos que não devem ser editados manualmente
            if (txt_Preco != null) txt_Preco.ReadOnly = true;
            if (textBox_Nome != null) textBox_Nome.ReadOnly = true;

            // Esconder barra de progresso (será usada apenas no Backup)
            if (progressBar != null) progressBar.Visible = false;
            if (lblProgresso != null) lblProgresso.Visible = false;

            // Configurar ComboBoxes (impedir escrita manual, apenas seleção)
            if (comboBox_Cliente != null) comboBox_Cliente.DropDownStyle = ComboBoxStyle.DropDownList;
            if (comboBox_Animais != null) comboBox_Animais.DropDownStyle = ComboBoxStyle.DropDownList;
            if (comboBox_Servicos != null)
            {
                comboBox_Servicos.DropDownStyle = ComboBoxStyle.DropDownList;
                comboBox_Servicos.Items.Clear();
                // Carrega os serviços disponíveis
                comboBox_Servicos.Items.AddRange(new string[] { "Vacinação", "Castração", "Checkup", "Cirurgia" });
                if (comboBox_Servicos.Items.Count > 0) comboBox_Servicos.SelectedIndex = 0;
            }

            ConfigurarDatePickers();
            ConfigurarListView();

            // 2. Carregar Dados dos Ficheiros CSV para os Arrays
            CarregarAnimaisParaArray();
            CarregarClientesDosAnimais(); // Deduz os clientes a partir da lista de animais
            CarregarAtendimentosParaArray();

            // 3. Mostrar Dados na Interface (ListView)
            AtualizarListViewComArray();

            // 4. Ligar Eventos (Triggers para mudanças na interface)
            if (comboBox_Cliente != null) comboBox_Cliente.SelectedIndexChanged += comboBox_Cliente_SelectedIndexChanged;
            if (comboBox_Animais != null) comboBox_Animais.SelectedIndexChanged += comboBox_Animais_SelectedIndexChanged;
            if (comboBox_Servicos != null) comboBox_Servicos.SelectedIndexChanged += comboBox_Servicos_SelectedIndexChanged;
            if (textBox_pesquisa != null) textBox_pesquisa.TextChanged += textBox_pesquisa_TextChanged;

            if (Lista_Atestados != null)
            {
                Lista_Atestados.SelectedIndexChanged += Lista_Atestados_SelectedIndexChanged;
                Lista_Atestados.MouseClick += Lista_Atestados_MouseClick;
            }

            // 5. Estado Inicial: VAZIO (Limpa seleção para novo registo)
            if (comboBox_Cliente != null) comboBox_Cliente.SelectedIndex = -1;
            if (comboBox_Animais != null)
            {
                comboBox_Animais.Items.Clear();
                comboBox_Animais.Text = "";
            }
            if (textBox_Nome != null) textBox_Nome.Clear();

            // Garante que a lista não tem seleção inicial
            if (Lista_Atestados != null) Lista_Atestados.SelectedItems.Clear();

            // Configura o estado dos botões (Adicionar ativo / Atualizar inativo)
            ConfigurarBotoes(false);
        }

        private void ConfigurarDatePickers()
        {
            if (dtpData != null) dtpData.Format = DateTimePickerFormat.Short;
            if (dtpHora != null)
            {
                dtpHora.Format = DateTimePickerFormat.Time;
                dtpHora.ShowUpDown = true; // Mostra setas para subir/descer horas
            }
        }

        private void ConfigurarListView()
        {
            // Configuração das colunas da tabela de visualização
            if (Lista_Atestados == null) return;
            Lista_Atestados.View = View.Details;
            Lista_Atestados.FullRowSelect = true;
            Lista_Atestados.GridLines = true;
            Lista_Atestados.MultiSelect = false;
            Lista_Atestados.Columns.Clear();
            Lista_Atestados.Columns.Add("Cód", 50);
            Lista_Atestados.Columns.Add("Cliente", 200);
            Lista_Atestados.Columns.Add("Animal", 150);
            Lista_Atestados.Columns.Add("Serviço", 100);
            Lista_Atestados.Columns.Add("Data", 100);
            Lista_Atestados.Columns.Add("Hora", 80);
            Lista_Atestados.Columns.Add("Preço", 100);
        }

        // =====================================================
        //              CARREGAMENTO DE DADOS
        // =====================================================

        private void CarregarAnimaisParaArray()
        {
            // Reinicia o array e o contador
            arrayAnimais = new Animal[100];
            totalAnimais = 0;
            if (!File.Exists(caminhoFicheiroAnimais)) return;

            try
            {
                // Lê todas as linhas do ficheiro CSV
                string[] linhas = File.ReadAllLines(caminhoFicheiroAnimais);

                // Redimensiona o array se o ficheiro tiver mais linhas que a capacidade atual
                if (linhas.Length > arrayAnimais.Length) Array.Resize(ref arrayAnimais, linhas.Length + 50);

                // Começa em i=1 para ignorar o cabeçalho
                for (int i = 1; i < linhas.Length; i++)
                {
                    string linha = linhas[i];
                    if (string.IsNullOrWhiteSpace(linha)) continue;

                    string[] partes = linha.Split(';'); // Separação por ponto e vírgula
                    if (partes.Length >= 4)
                    {
                        // Limpa aspas e espaços extra
                        string dono = partes[1].Replace("\"", "").Trim();
                        string nome = partes[2].Replace("\"", "").Trim();
                        string especie = partes[3].Replace("\"", "").Trim();

                        // Cria o objeto e guarda no array
                        arrayAnimais[totalAnimais] = new Animal(dono, nome, especie);
                        totalAnimais++;
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Erro ao carregar animais: " + ex.Message); }
        }

        private void CarregarClientesDosAnimais()
        {
            if (comboBox_Cliente == null) return;
            comboBox_Cliente.Items.Clear();
            HashSet<string> donosUnicos = new HashSet<string>(); // HashSet evita duplicados automaticamente

            // Percorre o array de animais para encontrar todos os donos
            for (int i = 0; i < totalAnimais; i++)
            {
                string donoString = arrayAnimais[i].Dono;
                if (!string.IsNullOrWhiteSpace(donoString) && !donosUnicos.Contains(donoString))
                {
                    donosUnicos.Add(donoString);
                    string cod = "0"; string nome = donoString;

                    // Lógica para separar ID e Nome (ex: "1 - João")
                    string[] partes = donoString.Split(new string[] { " - " }, StringSplitOptions.None);
                    if (partes.Length >= 2) { cod = partes[0]; nome = partes[1]; }
                    else
                    {
                        string[] p2 = donoString.Split('-');
                        if (p2.Length >= 2) { cod = p2[0].Trim(); nome = p2[1].Trim(); }
                    }
                    comboBox_Cliente.Items.Add(new Cliente(cod, nome));
                }
            }
        }

        private void CarregarAtendimentosParaArray()
        {
            // Reinicia o array de atendimentos
            arrayAtendimentos = new Atendimento[100];
            totalAtendimentos = 0;
            if (!File.Exists(caminhoFicheiroRegistos)) return;

            try
            {
                string[] linhas = File.ReadAllLines(caminhoFicheiroRegistos);
                // Verifica necessidade de redimensionar o array
                if (linhas.Length > arrayAtendimentos.Length) Array.Resize(ref arrayAtendimentos, linhas.Length + 50);

                for (int i = 1; i < linhas.Length; i++)
                {
                    string linha = linhas[i];
                    if (string.IsNullOrWhiteSpace(linha)) continue;

                    string[] p = linha.Split(';');
                    if (p.Length >= 7)
                    {
                        // Converte string para DateTime e Decimal
                        DateTime.TryParse($"{p[2]} {p[3]}", out DateTime dh);
                        decimal.TryParse(p[6].Replace("€", "").Trim(), out decimal pr);

                        // Guarda o atendimento no array
                        arrayAtendimentos[totalAtendimentos] = new Atendimento(p[0], p[1], dh, p[4], p[5], pr);
                        totalAtendimentos++;
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Erro registos: " + ex.Message); }
        }

        // =====================================================
        //              LÓGICA DE INTERFACE
        // =====================================================

        private void AtualizarAnimaisPorCliente()
        {
            if (comboBox_Animais == null || comboBox_Cliente == null) return;
            comboBox_Animais.Items.Clear();
            comboBox_Animais.Text = "";
            if (textBox_Nome != null) textBox_Nome.Clear();

            Cliente clienteSelecionado = comboBox_Cliente.SelectedItem as Cliente;
            if (clienteSelecionado == null) return;

            string donoStr = clienteSelecionado.ToString();

            // Filtra os animais do array que pertencem ao cliente selecionado
            for (int i = 0; i < totalAnimais; i++)
            {
                if (arrayAnimais[i].Dono == donoStr)
                {
                    comboBox_Animais.Items.Add(new AnimalComboItem(arrayAnimais[i]));
                }
            }
            if (comboBox_Animais.Items.Count > 0) comboBox_Animais.SelectedIndex = 0;
        }

        private void AtualizarListViewComArray()
        {
            if (Lista_Atestados == null) return;
            Lista_Atestados.Items.Clear();
            string termo = "";
            if (textBox_pesquisa != null) termo = textBox_pesquisa.Text.Trim().ToLower();

            // --- LÓGICA LINQ PARA FILTRAR E ORDENAR ---
            // 1. Filtra pelo termo de pesquisa (Cliente ou Animal)
            // 2. Ordena: Datas futuras primeiro, depois data cronológica
            var listaOrdenada = arrayAtendimentos.Take(totalAtendimentos)
                .Where(a => string.IsNullOrEmpty(termo) ||
                            a.NomeCliente.ToLower().Contains(termo) ||
                            a.CodCliente.ToLower().Contains(termo) ||
                            a.NomeAnimal.ToLower().Contains(termo))
                .OrderBy(a => a.DataHora >= DateTime.Now ? 0 : 1)
                .ThenBy(a => a.DataHora)
                .ToArray();

            foreach (var at in listaOrdenada)
            {
                ListViewItem item = new ListViewItem(at.CodCliente);
                item.SubItems.Add(at.NomeCliente);
                item.SubItems.Add(at.NomeAnimal);
                item.SubItems.Add(at.Servico);
                item.SubItems.Add(at.DataHora.ToString("dd/MM/yyyy"));
                item.SubItems.Add(at.DataHora.ToString("HH:mm"));
                item.SubItems.Add(at.Preco.ToString("C2"));

                // Marca atendimentos passados a cinzento
                if (at.DataHora < DateTime.Now) item.ForeColor = Color.Gray;

                // Guarda o objeto completo na Tag para uso posterior (Edição)
                item.Tag = at;
                Lista_Atestados.Items.Add(item);
            }
        }

        private void ConfigurarBotoes(bool modoEdicao)
        {
            // Alterna a disponibilidade dos botões dependendo se estamos a criar ou a editar
            if (Botao_Atendimento != null) Botao_Atendimento.Enabled = !modoEdicao; // Botão Criar
            if (Botao_Atualizar != null) Botao_Atualizar.Enabled = modoEdicao;       // Botão Editar
        }

        private decimal ObterPrecoServico(string servico)
        {
            // Tabela de preços fixa
            switch (servico)
            {
                case "Vacinação": return 20m;
                case "Castração": return 60m;
                case "Checkup": return 40m;
                case "Cirurgia": return 150m;
                default: return 0m;
            }
        }

        // =====================================================
        //              EVENTOS
        // =====================================================

        private void comboBox_Cliente_SelectedIndexChanged(object sender, EventArgs e) { AtualizarAnimaisPorCliente(); }

        private void comboBox_Animais_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox_Animais.SelectedItem is AnimalComboItem item && textBox_Nome != null)
            {
                textBox_Nome.Text = item.AnimalReal.Nome;
            }
        }

        private void comboBox_Servicos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (txt_Preco != null && comboBox_Servicos != null)
                txt_Preco.Text = ObterPrecoServico(comboBox_Servicos.Text).ToString("C2");
        }

        private void textBox_pesquisa_TextChanged(object sender, EventArgs e) { AtualizarListViewComArray(); }

        private void Lista_Atestados_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Se não houver seleção, limpa/reseta botões
            if (Lista_Atestados.SelectedItems.Count == 0)
            {
                ConfigurarBotoes(false);
                return;
            }

            // Recupera o objeto Atendimento armazenado na Tag da linha
            Atendimento at = Lista_Atestados.SelectedItems[0].Tag as Atendimento;
            if (at != null)
            {
                ConfigurarBotoes(true); // Ativa modo edição
                if (dtpData != null) dtpData.Value = at.DataHora.Date;
                if (dtpHora != null) dtpHora.Value = at.DataHora;
                if (comboBox_Servicos != null) comboBox_Servicos.Text = at.Servico;

                // Tenta selecionar o Cliente correspondente na ComboBox
                if (comboBox_Cliente != null)
                {
                    foreach (var item in comboBox_Cliente.Items)
                    {
                        Cliente c = item as Cliente;
                        if (c != null && (c.Codigo == at.CodCliente || c.Nome == at.NomeCliente))
                        {
                            comboBox_Cliente.SelectedItem = item;
                            break;
                        }
                    }
                }

                // Atualização forçada da UI para garantir que a combo de animais carrega os dados do cliente
                Application.DoEvents();

                // Tenta selecionar o Animal correspondente na ComboBox
                if (comboBox_Animais != null)
                {
                    string animalDoRegisto = at.NomeAnimal;
                    foreach (var item in comboBox_Animais.Items)
                    {
                        AnimalComboItem comboItem = item as AnimalComboItem;
                        if (comboItem != null)
                        {
                            if (animalDoRegisto.Equals(comboItem.ToString(), StringComparison.OrdinalIgnoreCase) ||
                                animalDoRegisto.Contains(comboItem.AnimalReal.Nome))
                            {
                                comboBox_Animais.SelectedItem = item;
                                break;
                            }
                        }
                    }
                }
                if (textBox_Nome != null) textBox_Nome.Text = at.NomeAnimal;
            }
        }

        private void Lista_Atestados_MouseClick(object sender, MouseEventArgs e)
        {
            // Verifica se o clique foi numa área vazia para desselecionar
            ListViewHitTestInfo info = Lista_Atestados.HitTest(e.X, e.Y);
            if (info.Item == null)
            {
                Lista_Atestados.SelectedItems.Clear();
                ConfigurarBotoes(false);
            }
        }

        // =====================================================
        //              BOTÕES E BACKUP
        // =====================================================

        private void Botao_Atendimento_Click(object sender, EventArgs e)
        {
            // Validações básicas
            if (comboBox_Cliente.SelectedItem == null || comboBox_Animais.SelectedItem == null)
            {
                MessageBox.Show("Selecione cliente e animal.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DateTime data = dtpData.Value.Date + dtpHora.Value.TimeOfDay;
            if (data < DateTime.Now) { MessageBox.Show("Data no passado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            // Verifica conflito de horário
            if (ExisteConflito(data)) return;

            Cliente c = (Cliente)comboBox_Cliente.SelectedItem;
            AnimalComboItem itemSelecionado = (AnimalComboItem)comboBox_Animais.SelectedItem;
            Atendimento novo = new Atendimento(c.Codigo, c.Nome, data, itemSelecionado.ToString(), comboBox_Servicos.Text, ObterPrecoServico(comboBox_Servicos.Text));

            // Adiciona ao array (redimensiona se estiver cheio)
            if (totalAtendimentos >= arrayAtendimentos.Length) Array.Resize(ref arrayAtendimentos, arrayAtendimentos.Length * 2);
            arrayAtendimentos[totalAtendimentos] = novo;
            totalAtendimentos++;

            // Guarda permanentemente no ficheiro CSV
            GuardarNoCSV(novo);

            AtualizarListViewComArray();
            MessageBox.Show("Agendado!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Limpa a seleção
            Lista_Atestados.SelectedItems.Clear();
            ConfigurarBotoes(false);
        }

        private void Botao_Atualizar_Click(object sender, EventArgs e)
        {
            // 1. Verificar se há registo selecionado
            if (Lista_Atestados.SelectedItems.Count == 0) return;

            Atendimento at = Lista_Atestados.SelectedItems[0].Tag as Atendimento;
            if (at == null) return;

            // 2. Verificar se há cliente e animal selecionados
            if (comboBox_Cliente.SelectedItem == null || comboBox_Animais.SelectedItem == null)
            {
                MessageBox.Show("Verifique as seleções.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. Calcular a nova data escolhida
            DateTime novaData = dtpData.Value.Date + dtpHora.Value.TimeOfDay;

            // --- NOVO: Bloquear datas passadas ---
            if (novaData < DateTime.Now)
            {
                MessageBox.Show("Não é possível atualizar para uma data no passado.", "Data Inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Sai da função e não grava
            }
            // -------------------------------------

            // 4. Verificar conflitos (ignorando o próprio registo que está a ser editado)
            if (ExisteConflito(novaData, at)) return;

            // 5. Atualizar dados em memória (no objeto referenciado no array)
            Cliente c = (Cliente)comboBox_Cliente.SelectedItem;
            AnimalComboItem itemAnimal = (AnimalComboItem)comboBox_Animais.SelectedItem;

            at.CodCliente = c.Codigo;
            at.NomeCliente = c.Nome;
            at.NomeAnimal = itemAnimal.ToString();
            at.Servico = comboBox_Servicos.Text;
            at.Preco = ObterPrecoServico(comboBox_Servicos.Text);
            at.DataHora = novaData;

            // 6. Gravar (Reescreve tudo) e Atualizar Ecrã
            ReescreverFicheiroCompleto();
            AtualizarListViewComArray();

            MessageBox.Show("Atualizado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Lista_Atestados.SelectedItems.Clear();
            ConfigurarBotoes(false);
        }

        private async void button3_Click(object sender, EventArgs e)
        {
            // --- LÓGICA DE BACKUP ASSÍNCRONO ---
            // Usa 'async' e 'await' para não bloquear o ecrã enquanto copia
            try
            {
                string origem = caminhoFicheiroRegistos;
                string destino = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "registos_backup.csv");

                if (!File.Exists(origem)) { MessageBox.Show("Sem dados.", "Aviso"); return; }

                // Configura barra de progresso
                if (progressBar != null) { progressBar.Visible = true; progressBar.Value = 0; }
                if (lblProgresso != null) { lblProgresso.Visible = true; lblProgresso.BringToFront(); lblProgresso.Text = "0%"; }

                // Desativa botões durante o processo para evitar erros
                if (Botao_Atendimento != null) Botao_Atendimento.Enabled = false;
                if (Botao_Atualizar != null) Botao_Atualizar.Enabled = false;
                if (button3 != null) button3.Enabled = false;

                // Simulação visual de progresso (0 a 100%)
                for (int i = 0; i <= 100; i += 10)
                {
                    if (progressBar != null) progressBar.Value = i;
                    if (lblProgresso != null) { lblProgresso.Text = i + "%"; lblProgresso.Refresh(); }
                    await Task.Delay(20); // Pequena pausa para ver a animação
                }

                // Cópia real do ficheiro (substitui se existir)
                File.Copy(origem, destino, true);
                MessageBox.Show("Backup OK!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show("Erro: " + ex.Message); }
            finally
            {
                // Restaura o estado da interface
                if (progressBar != null) progressBar.Visible = false;
                if (lblProgresso != null) lblProgresso.Visible = false;
                if (button3 != null) button3.Enabled = true;
                ConfigurarBotoes(Lista_Atestados.SelectedItems.Count > 0);
            }
        }

        // =====================================================
        //              MÉTODOS AUXILIARES
        // =====================================================

        private bool ExisteConflito(DateTime novaData, Atendimento ignorar = null)
        {
            // Percorre o array para verificar sobreposição de horários (intervalo de 30 min)
            for (int i = 0; i < totalAtendimentos; i++)
            {
                Atendimento at = arrayAtendimentos[i];
                if (ignorar != null && at == ignorar) continue; // Ignora a si mesmo na edição

                if (Math.Abs((novaData - at.DataHora).TotalMinutes) < 30)
                {
                    MessageBox.Show($"Conflito com {at.DataHora:HH:mm}!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return true;
                }
            }
            return false;
        }

        private void GuardarNoCSV(Atendimento at)
        {
            // Cria o ficheiro com cabeçalho se não existir (com Encoding UTF-8)
            if (!File.Exists(caminhoFicheiroRegistos))
            {
                File.WriteAllText(caminhoFicheiroRegistos, "CodCliente;Cliente;Data;Hora;Animal;Serviço;Preço" + Environment.NewLine, Encoding.UTF8);
            }

            // Adiciona a nova linha ao final do ficheiro (com Encoding UTF-8)
            string linha = $"{at.CodCliente};{at.NomeCliente};{at.DataHora:dd/MM/yyyy};{at.DataHora:HH:mm};{at.NomeAnimal};{at.Servico};{at.Preco}";
            File.AppendAllText(caminhoFicheiroRegistos, linha + Environment.NewLine, Encoding.UTF8);
        }

        private void ReescreverFicheiroCompleto()
        {
            // Reescreve todo o ficheiro CSV com base no array atual (usado quando se edita um registo)
            try
            {
                using (StreamWriter sw = new StreamWriter(caminhoFicheiroRegistos, false))
                {
                    sw.WriteLine("CodCliente;Cliente;Data;Hora;Animal;Serviço;Preço");
                    for (int i = 0; i < totalAtendimentos; i++)
                    {
                        Atendimento at = arrayAtendimentos[i];
                        sw.WriteLine($"{at.CodCliente};{at.NomeCliente};{at.DataHora:dd/MM/yyyy};{at.DataHora:HH:mm};{at.NomeAnimal};{at.Servico};{at.Preco}");
                    }
                }
            }
            catch { }
        }

        private bool clicouVoltar = false;

        private void Botao_Voltar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Voltar ao menu?", "Voltar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            { clicouVoltar = true; this.Close(); }
        }

        private void AtendimentoForm_FormClosing_1(object sender, FormClosingEventArgs e)
        {
            if (clicouVoltar) return;
            if (MessageBox.Show("Sair da aplicação?", "Sair", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No) e.Cancel = true;
            else Environment.Exit(0);
        }

    }
}
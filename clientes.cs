using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Trabalho_Final
{
    // Formulário para gerir clientes: UI, validações e persistência em CSV.
    public partial class ClientesForm : Form
    {
        // =====================================================
        //                VARIÁVEIS GLOBAIS
        // =====================================================
        // Diretório base onde o ficheiro CSV será lido/grava (pasta da aplicação)
        private readonly string pastaDestinoCsv = AppDomain.CurrentDomain.BaseDirectory;
        // Nome do ficheiro CSV que guarda os clientes
        private readonly string nomeFicheiroCsv = "clientes.csv";
        // ID do cliente atualmente em edição (-1 se nenhum)
        private int _idClienteEmEdicao = -1;
        // Flag para indicar que o utilizador clicou no botão voltar (para suprimir confirmação de fecho)
        private bool clicouVoltar = false;

        // Construtor do formulário: inicializa componentes e liga eventos
        public ClientesForm()
        {
            InitializeComponent(); // Inicializa componentes gerados pelo designer
            this.StartPosition = FormStartPosition.CenterScreen; // Posiciona o formulário ao centro

            // Ligar Eventos de Teclas (validações durante a escrita)
            txtNIF.KeyPress += ApenasDigitos_KeyPress; // Permite apenas dígitos para NIF
            txtTelemovel.KeyPress += ApenasDigitos_KeyPress; // Permite apenas dígitos para telemóvel
            txtCodPostal.KeyPress += CodPostal_KeyPress; // Permite dígitos e '-' para código postal
            txtNome.KeyPress += BloquearDigitos_KeyPress; // Bloqueia dígitos no nome
            txtLocalidade.KeyPress += BloquearDigitos_KeyPress; // Bloqueia dígitos na localidade

            // Ligar Pesquisa: atualiza a listview quando o texto muda
            txtPesquisa.TextChanged += txtPesquisa_TextChanged;

            // Ligar Botões: associa os eventos de clique aos métodos
            if (button1 != null) button1.Click += button1_Click; // Inserir
            if (button2 != null) button2.Click += button2_Click; // Atualizar
            if (button3 != null) button3.Click += button3_Click; // Backup

            // Verifica se o botão voltar existe antes de ligar
            // (Removida ligação manual ao evento 'Click' do Botao_Voltar porque o designer já o associa,
            //  evitando que o handler seja executado duas vezes ao clicar.)
            // if (Botao_Voltar != null) Botao_Voltar.Click += Botao_Voltar_Click;

            // Ligar eventos do formulário e da listview
            this.Load += ClientesForm_Load; // Evento de load do formulário
            //this.FormClosing += ClientesForm_FormClosing; // Evento chamado ao fechar o formulário
            listView1.SelectedIndexChanged += listView1_SelectedIndexChanged; // Quando muda seleção
        }

        // =====================================================
        //            CARREGAMENTO INICIAL (LOAD)
        // =====================================================
        // Manipulador do evento Load: configura cultura, UI e carrega dados
        private void ClientesForm_Load(object sender, EventArgs e)
        {
            // Define a cultura para pt-PT para formatação de datas
            CultureInfo cultura = new CultureInfo("pt-PT");
            dtpDataNasc.Format = DateTimePickerFormat.Custom; // Usa formato customizado
            dtpDataNasc.CustomFormat = cultura.DateTimeFormat.ShortDatePattern; // Define o padrão de data curto
            System.Threading.Thread.CurrentThread.CurrentCulture = cultura; // Aplica cultura na thread
            System.Threading.Thread.CurrentThread.CurrentUICulture = cultura; // Aplica cultura UI

            ConfigurarListView(); // Configura colunas e estilo da listview

            // Esconde elementos de progresso se existirem
            if (progressBar != null) progressBar.Visible = false;
            if (lblProgresso != null) lblProgresso.Visible = false;

            CarregarClientesDeCsv(); // Carrega clientes do ficheiro CSV
            ConfigurarBotoes(modoEdicao: false); // Coloca botões no modo padrão (não edição)
        }

        // Configura propriedades e colunas da ListView
        private void ConfigurarListView()
        {
            listView1.View = View.Details; // Modo detalhes com colunas
            listView1.FullRowSelect = true; // Seleciona a linha inteira
            listView1.GridLines = true; // Mostra linhas de grelha
            listView1.Columns.Clear(); // Limpa colunas existentes
            // Adiciona colunas com largura definida
            listView1.Columns.Add("Cód", 50);
            listView1.Columns.Add("Nome", 150);
            listView1.Columns.Add("Data Nasc.", 100);
            listView1.Columns.Add("NIF", 90);
            listView1.Columns.Add("Localidade", 100);
            listView1.Columns.Add("Morada", 150);
            listView1.Columns.Add("C. Postal", 80);
            listView1.Columns.Add("Telemóvel", 90);
            listView1.Columns.Add("Email", 150);
        }

        // =====================================================
        //        MÉTODOS DE LEITURA E ESCRITA (CSV)
        // =====================================================

        // Lê o ficheiro CSV e popula a listview, com opção de filtro por texto
        private void CarregarClientesDeCsv(string filtro = "")
        {
            listView1.Items.Clear(); // Limpa itens atuais
            string caminho = Path.Combine(pastaDestinoCsv, nomeFicheiroCsv); // Caminho do ficheiro clientes.csv
            string caminhoBackup = Path.Combine(pastaDestinoCsv, "clientes_backup.csv"); // Caminho do backup

            // Recuperação automática: se ficheiro principal não existir e backup existir, copia o backup
            if (!File.Exists(caminho) && File.Exists(caminhoBackup))
            {
                try { File.Copy(caminhoBackup, caminho); } catch { }
            }

            // Se ficheiro não existir, cria um com cabeçalho
            if (!File.Exists(caminho))
            {
                try
                {
                    using (StreamWriter sw = new StreamWriter(caminho, false, Encoding.UTF8))
                        sw.WriteLine("Código;Nome;Data de nascimento;NIF;Localidade;Morada;Código Postal;Telemovel;Email");
                }
                catch { }
            }

            // Se agora existir, lê o ficheiro e popula a listview
            if (File.Exists(caminho))
            {
                string filtroLower = (filtro ?? "").Trim().ToLower(); // Normaliza filtro para minúsculas
                bool temFiltro = filtroLower.Length > 0; // Determina se há filtro

                try
                {
                    using (var sr = new StreamReader(caminho, Encoding.UTF8))
                    {
                        string linha; bool primeira = true; // Marca a primeira linha (cabeçalho)
                        while ((linha = sr.ReadLine()) != null)
                        {
                            if (primeira) { primeira = false; continue; } // Pula cabeçalho
                            if (string.IsNullOrWhiteSpace(linha)) continue; // Pula linhas vazias

                            // Divide a linha usando ponto e vírgula como separador
                            string[] partes = linha.Split(';');
                            if (partes.Length < 9) continue; // Espera 9 colunas no formato

                            string codigo = partes[0]; // Código (ID) do cliente
                            string nome = partes[1].Trim().Trim('"'); // Nome (remove aspas se presentes)

                            // Se houver filtro, verifica se o código ou nome contém o texto do filtro
                            if (temFiltro)
                            {
                                if (!codigo.ToLower().Contains(filtroLower) &&
                                    !nome.ToLower().Contains(filtroLower)) continue; // Não corresponde ao filtro
                            }

                            string dataTexto = partes[2]; // Data em texto
                            if (DateTime.TryParse(dataTexto, out DateTime dt)) dataTexto = dt.ToShortDateString(); // Formata data

                            // Monta array das colunas a apresentar na ListView, removendo aspas extras
                            string[] colunas = {
                                codigo, nome, dataTexto,
                                partes[3].Trim().Trim('"'), partes[4].Trim().Trim('"'),
                                partes[5].Trim().Trim('"'), partes[6].Trim().Trim('"'),
                                partes[7].Trim().Trim('"'), partes[8].Trim().Trim('"')
                            };
                            // Adiciona o item à ListView
                            listView1.Items.Add(new ListViewItem(colunas));
                        }
                    }
                }
                catch (Exception ex) { MessageBox.Show("Erro ao ler: " + ex.Message); }
            }

            // Se não houver registos e não foi aplicado filtro, adiciona um item indicativo
            if (listView1.Items.Count == 0 && string.IsNullOrEmpty(filtro))
                listView1.Items.Add(new ListViewItem("Sem registos adicionados"));
        }

        // Grava um cliente no ficheiro CSV (append). Recebe o código gerado externamente.
        private void GuardarClienteEmCsv(int codigo)
        {
            string caminho = Path.Combine(pastaDestinoCsv, nomeFicheiroCsv);
            bool existe = File.Exists(caminho); // Verifica existência do ficheiro

            using (var sw = new StreamWriter(caminho, append: true, Encoding.UTF8))
            {
                if (!existe) sw.WriteLine("Código;Nome;Data de nascimento;NIF;Localidade;Morada;Código Postal;Telemovel;Email"); // Cabeçalho se novo

                // Constroi a linha usando ponto e vírgula como separador e aspas para campos que possam conter ;
                string linha = string.Join(";", new[] {
                    codigo.ToString(), $"\"{txtNome.Text.Trim()}\"", dtpDataNasc.Value.ToString("yyyy-MM-dd"),
                    $"\"{txtNIF.Text.Trim()}\"", $"\"{txtLocalidade.Text.Trim()}\"", $"\"{txtMorada.Text.Trim()}\"",
                    $"\"{txtCodPostal.Text.Trim()}\"", $"\"{txtTelemovel.Text.Trim()}\"", $"\"{txtEmail.Text.Trim()}\""
                });
                sw.WriteLine(linha); // Escreve a linha no ficheiro
            }
        }

        // Lê o CSV para encontrar o maior ID e retorna o próximo disponível
        private int ObterProximoCodigo()
        {
            string caminho = Path.Combine(pastaDestinoCsv, nomeFicheiroCsv);
            if (!File.Exists(caminho)) return 1; // Se não existe, começa em 1
            int max = 0;
            try
            {
                using (var sr = new StreamReader(caminho, Encoding.UTF8))
                {
                    string l; bool f = true; // f para pular cabeçalho
                    while ((l = sr.ReadLine()) != null)
                    {
                        if (f) { f = false; continue; } // Pula cabeçalho
                        string[] p = l.Split(';'); // Divide por ;
                        if (p.Length > 0 && int.TryParse(p[0], out int id)) if (id > max) max = id; // Atualiza max
                    }
                }
            }
            catch { return 1; }
            return max + 1; // Próximo código disponível
        }

        // =====================================================
        //                  BOTÕES (CLIQUES)
        // =====================================================

        // Método chamado ao clicar "Inserir"
        private void button1_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return; // Valida os campos do formulário antes de inserir

            string nif = txtNIF.Text.Trim(); // Obtém NIF sem espaços
            string tel = txtTelemovel.Text.Trim(); // Obtém telemóvel
            string mail = txtEmail.Text.Trim(); // Obtém email

            // Verifica duplicados no ficheiro (NIF, telemóvel e email)
            var (d1, d2, d3) = VerificarDuplicados(nif, tel, mail);

            if (d1 || d2 || d3)
            {
                // Se todos os três campos estão duplicados, notifica e limpa-os
                if (d1 && d2 && d3)
                {
                    MessageBox.Show("NIF, Telemóvel e Email já existem noutro cliente!", "Duplicados", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNIF.Clear(); txtTelemovel.Clear(); txtEmail.Clear();
                }
                else
                {
                    // Constrói mensagem detalhada de quais campos são duplicados
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine("Dados duplicados encontrados:\n");
                    if (d1) { sb.AppendLine("- NIF já existe."); txtNIF.Clear(); }
                    if (d2) { sb.AppendLine("- Telemóvel já existe."); txtTelemovel.Clear(); }
                    if (d3) { sb.AppendLine("- Email já existe."); txtEmail.Clear(); }

                    MessageBox.Show(sb.ToString(), "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                return; // Sai sem inserir
            }

            try
            {
                int codigo = ObterProximoCodigo(); // Calcula próximo código
                GuardarClienteEmCsv(codigo); // Grava no CSV

                // Atualização visual imediata na listview para refletir a adição
                if (listView1.Items.Count == 1 && listView1.Items[0].Text == "Sem registos adicionados") listView1.Items.Clear();
                string[] c = {
                    codigo.ToString(), txtNome.Text.Trim(), dtpDataNasc.Value.ToShortDateString(),
                    txtNIF.Text.Trim(), txtLocalidade.Text.Trim(), txtMorada.Text.Trim(),
                    txtCodPostal.Text.Trim(), txtTelemovel.Text.Trim(), txtEmail.Text.Trim()
                };
                listView1.Items.Add(new ListViewItem(c)); // Adiciona item na UI

                MessageBox.Show("Cliente inserido!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimparCampos(); // Limpa campos para nova entrada
            }
            catch (Exception ex) { MessageBox.Show("Erro: " + ex.Message); }
        }

        // Método chamado ao clicar "Atualizar"
        private void button2_Click(object sender, EventArgs e)
        {
            if (_idClienteEmEdicao == -1) { MessageBox.Show("Selecione um cliente."); return; } // Garante que há seleção
            if (!ValidarCampos()) return; // Valida campos

            // Verifica duplicados ignorando o registo que está a ser editado
            var (d1, d2, d3) = VerificarDuplicados(txtNIF.Text, txtTelemovel.Text, txtEmail.Text, _idClienteEmEdicao);

            if (d1 || d2 || d3)
            {
                // Se existir conflito, notifica e limpa os campos em conflito
                if (d1 && d2 && d3)
                {
                    MessageBox.Show("Impossível atualizar: NIF, Telemóvel e Email já pertencem a outro cliente!", "Duplicados", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNIF.Clear(); txtTelemovel.Clear(); txtEmail.Clear();
                }
                else
                {
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine("Conflito com outro cliente:\n");
                    if (d1) { sb.AppendLine("- NIF já existe."); txtNIF.Clear(); }
                    if (d2) { sb.AppendLine("- Telemóvel já existe."); txtTelemovel.Clear(); }
                    if (d3) { sb.AppendLine("- Email já existe."); txtEmail.Clear(); }

                    MessageBox.Show(sb.ToString(), "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                return; // Sai sem atualizar
            }

            string caminho = Path.Combine(pastaDestinoCsv, nomeFicheiroCsv); // Caminho para o CSV
            var linhas = new List<string>(); // Coleção para reconstruir o ficheiro
            bool encontrou = false; // Indica se encontrou o registo a atualizar

            try
            {
                string[] todasAsLinhas = File.ReadAllLines(caminho, Encoding.UTF8); // Lê todas as linhas
                for (int i = 0; i < todasAsLinhas.Length; i++)
                {
                    // Mantém cabeçalho e linhas vazias sem alteração
                    if (i == 0 || string.IsNullOrWhiteSpace(todasAsLinhas[i])) { linhas.Add(todasAsLinhas[i]); continue; }

                    // Divide a linha atual
                    string[] p = todasAsLinhas[i].Split(';');

                    // Se o ID da linha corresponde ao ID em edição, substitui a linha por uma nova
                    if (p.Length > 0 && p[0] == _idClienteEmEdicao.ToString())
                    {
                        string novaLinha = string.Join(";", new[] {
                            _idClienteEmEdicao.ToString(), $"\"{txtNome.Text.Trim()}\"", dtpDataNasc.Value.ToString("yyyy-MM-dd"),
                            $"\"{txtNIF.Text.Trim()}\"", $"\"{txtLocalidade.Text.Trim()}\"", $"\"{txtMorada.Text.Trim()}\"",
                            $"\"{txtCodPostal.Text.Trim()}\"", $"\"{txtTelemovel.Text.Trim()}\"", $"\"{txtEmail.Text.Trim()}\""
                        });
                        linhas.Add(novaLinha);
                        encontrou = true; // Marca que encontrou e atualizou
                    }
                    else linhas.Add(todasAsLinhas[i]); // Mantém a linha original
                }

                if (encontrou)
                {
                    File.WriteAllLines(caminho, linhas, Encoding.UTF8); // Regrava o ficheiro com a alteração
                    MessageBox.Show("Atualizado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CarregarClientesDeCsv(); // Recarrega a listview com os dados atualizados
                    LimparCampos();
                    listView1.SelectedItems.Clear();
                }
            }
            catch (Exception ex) { MessageBox.Show("Erro: " + ex.Message); }
        }

        // BOTÃO 3: BACKUP - cria uma cópia do CSV com indicação de progresso
        private async void button3_Click(object sender, EventArgs e)
        {
            try
            {
                string origem = Path.Combine(pastaDestinoCsv, nomeFicheiroCsv); // Ficheiro de origem
                string destino = Path.Combine(pastaDestinoCsv, "clientes_backup.csv"); // Ficheiro de destino

                if (!File.Exists(origem)) { MessageBox.Show("Sem dados.", "Aviso"); return; } // Se não há dados, avisa

                // Mostra progress bar e label se existirem
                if (progressBar != null) { progressBar.Visible = true; progressBar.Value = 0; }
                if (lblProgresso != null) { lblProgresso.Visible = true; lblProgresso.BringToFront(); lblProgresso.Text = "0%"; }

                // Desabilita botões durante o backup para evitar interações
                button1.Enabled = false; button2.Enabled = false; if (button3 != null) button3.Enabled = false;

                // Simula progresso para dar feedback visual
                for (int i = 0; i <= 100; i += 5)
                {
                    if (progressBar != null) progressBar.Value = i;
                    if (lblProgresso != null) { lblProgresso.Text = i + "%"; lblProgresso.Refresh(); }
                    await Task.Delay(20); // Pequena pausa para animação
                }
                File.Copy(origem, destino, true); // Copia arquivo sobrescrevendo
                MessageBox.Show("Backup OK!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch { }
            finally
            {
                // Restaura a UI ao estado anterior
                if (progressBar != null) progressBar.Visible = false;
                if (lblProgresso != null) lblProgresso.Visible = false;
                if (button3 != null) button3.Enabled = true;
                ConfigurarBotoes(_idClienteEmEdicao != -1); // Atualiza botões conforme modo de edição
            }
        }

        // Maneja o clique do botão voltar: pede confirmação e fecha para o menu principal
        private void Botao_Voltar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Deseja voltar ao menu principal?", "Voltar ao Menu", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                clicouVoltar = true; // Indica origem do fecho
                this.Close(); // Fecha o formulário
            }
        }

        // =====================================================
        //          VALIDAÇÕES E INTERAÇÃO
        // =====================================================

        // Evento executado quando a seleção na listview muda; preenche campos para edição
        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                LimparCampos(); // Se nada selecionado, limpa os campos
                _idClienteEmEdicao = -1; // Reseta ID de edição
                ConfigurarBotoes(false); // Ajusta botões
                return;
            }

            ListViewItem item = listView1.SelectedItems[0]; // Pega item selecionado
            if (item.Text == "Sem registos adicionados") return; // Ignora item indicador

            // Tenta obter o ID da primeira subcoluna e preencher o formulário
            if (int.TryParse(item.SubItems[0].Text, out int id))
            {
                _idClienteEmEdicao = id; // Define ID em edição
                txtNome.Text = item.SubItems[1].Text; // Preenche nome
                if (DateTime.TryParse(item.SubItems[2].Text, out DateTime dt)) dtpDataNasc.Value = dt; // Preenche data se válida
                txtNIF.Text = item.SubItems[3].Text; // Preenche NIF
                txtLocalidade.Text = item.SubItems[4].Text; // Preenche Localidade
                txtMorada.Text = item.SubItems[5].Text; // Preenche Morada
                txtCodPostal.Text = item.SubItems[6].Text; // Preenche Código Postal
                txtTelemovel.Text = item.SubItems[7].Text; // Preenche Telemóvel
                txtEmail.Text = item.SubItems[8].Text; // Preenche Email
                ConfigurarBotoes(true); // Ativa modo edição
            }
        }

        // Validação dos campos do formulário: requisitos mínimos e formatos
        private bool ValidarCampos()
        {
            var erros = new List<string>();

            
            // O .Trim() remove espaços vazios antes e depois, garantindo que "   " não é válido.
            if (txtNome.Text.Trim().Length < 3)
                erros.Add("Nome deve ter pelo menos 3 caracteres.");

            // Validação do NIF
            if (txtNIF.Text.Length != 9 || !long.TryParse(txtNIF.Text, out _))
                erros.Add("NIF inválido.");

            
            if (txtLocalidade.Text.Trim().Length < 3)
                erros.Add("Localidade deve ter pelo menos 3 caracteres.");

            
            if (txtMorada.Text.Trim().Length < 5)
                erros.Add("Morada deve ter pelo menos 5 caracteres.");

            // Código Postal: formato 0000-000
            if (!Regex.IsMatch(txtCodPostal.Text, @"^\d{4}-\d{3}$"))
                erros.Add("CP inválido.");

            // Telemóvel: Apenas portugueses (91, 92, 93, 96)
            if (!Regex.IsMatch(txtTelemovel.Text, @"^9[1236]\d{7}$"))
            {
                erros.Add("Telemóvel inválido (apenas 91, 92, 93 ou 96).");
            }

            // Valida data de nascimento: não futura e >= 18 anos
            DateTime dt = dtpDataNasc.Value.Date;
            if (dt > DateTime.Today) erros.Add("Data futura.");
            else
            {
                int idade = DateTime.Today.Year - dt.Year;
                if (dt.Date > DateTime.Today.AddYears(-idade)) idade--;
                if (idade < 18) erros.Add($"Menor de idade ({idade}).");
            }

            // Validação básica de email
            try
            {
                var a = new System.Net.Mail.MailAddress(txtEmail.Text);
                if (!a.Host.Contains(".")) throw new Exception();
            }
            catch { erros.Add("Email inválido."); }

            // Se houver erros, mostra-os e retorna falso
            if (erros.Count > 0)
            {
                MessageBox.Show(string.Join("\n", erros), "Erros", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true; // Todos os checks passaram
        }

        // Procura no ficheiro CSV por duplicados de NIF, telemóvel e email
        private (bool, bool, bool) VerificarDuplicados(string nif, string tel, string email, int idIgnorar = -1)
        {
            string caminho = Path.Combine(pastaDestinoCsv, nomeFicheiroCsv);
            if (!File.Exists(caminho)) return (false, false, false); // Se no ficheiro, não há duplicados

            bool n = false, t = false, e = false; // Flags para indicar duplicados

            try
            {
                using (var sr = new StreamReader(caminho, Encoding.UTF8))
                {
                    string l; bool f = true; // f para pular cabeçalho
                    while ((l = sr.ReadLine()) != null)
                    {
                        if (f) { f = false; continue; } // Pula cabeçalho
                        if (string.IsNullOrWhiteSpace(l)) continue; // Pula linhas vazias

                        string[] p = l.Split(';'); // Faz split por ;
                        if (p.Length < 9) continue; // Linha inválida

                        // Se vier um id a ignorar, pula a linha com esse id
                        if (idIgnorar != -1 && int.TryParse(p[0], out int id) && id == idIgnorar) continue;

                        // Remove aspas e espaços para comparar
                        string nifLido = p[3].Replace("\"", "").Trim();
                        string telLido = p[7].Replace("\"", "").Trim();
                        string emailLido = p[8].Replace("\"", "").Trim();

                        if (nifLido == nif) n = true; // NIF duplicado
                        if (telLido == tel) t = true; // Telemóvel duplicado
                        if (emailLido.Equals(email, StringComparison.OrdinalIgnoreCase)) e = true; // Email duplicado (case-insensitive)
                    }
                }
            }
            catch { return (false, false, false); } // Em caso de erro, assume sem duplicados
            return (n, t, e); // Retorna tuplo com resultados
        }

        // Limpa os campos do formulário e reseta estado de edição
        private void LimparCampos()
        {
            txtNome.Clear(); dtpDataNasc.Value = DateTime.Today; txtNIF.Clear();
            txtLocalidade.Clear(); txtMorada.Clear(); txtCodPostal.Clear();
            txtTelemovel.Clear(); txtEmail.Clear();
            _idClienteEmEdicao = -1; // Reseta ID de edição
            ConfigurarBotoes(false); // Ajusta botões para modo normal
        }

        // Ativa/desativa botões conforme o modo de edição
        private void ConfigurarBotoes(bool modoEdicao)
        {
            button1.Enabled = !modoEdicao; // Inserir habilitado apenas quando não em edição
            button2.Enabled = modoEdicao; // Atualizar habilitado apenas em edição
        }

        // Evento disparado quando o formulário está a fechar: pede confirmação salvo se veio do botão voltar
        private void ClientesForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (clicouVoltar) return; // Se veio do botão voltar, não pergunta
            if (MessageBox.Show("Tem a certeza que deseja fechar a aplicação?", "Confirmar Saída", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                e.Cancel = true; // Cancela o fecho
            else
                Environment.Exit(0); // Sai da aplicação
        }

        // Evento ligado ao textbox de pesquisa que chama a carga com o texto atual
        private void txtPesquisa_TextChanged(object sender, EventArgs e) => CarregarClientesDeCsv(txtPesquisa.Text);
        // Métodos de validação para keypress: controlam os caracteres permitidos em cada campo
        private void ApenasDigitos_KeyPress(object sender, KeyPressEventArgs e) { if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true; }
        private void CodPostal_KeyPress(object sender, KeyPressEventArgs e) { if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '-') e.Handled = true; }
        private void BloquearDigitos_KeyPress(object sender, KeyPressEventArgs e) { if (char.IsDigit(e.KeyChar)) e.Handled = true; }
        // Método usado pelo designer para adicionar cliente externamente: recarrega a listview
        private void AdicionarClienteNaListView(int codigo) { CarregarClientesDeCsv(); }
    }
}
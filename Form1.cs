using System;
using System.IO; // Necessário para manipulação de arquivos
using System.Windows.Forms;
namespace AgendaContatos
{
    public partial class Form1 : Form
    {
        // Nome do arquivo onde os dados serão salvos
        private const string NomeArquivo = "contatos.txt";
        public Form1()
        {
            InitializeComponent();
        }
        // Evento que ocorre quando o formulário é carregado
        private void Form1_Load(object sender, EventArgs e)
        {
            CarregarContatos();
        }
        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text) || string.IsNullOrWhiteSpace(txtTelefone.Text))
            {
                MessageBox.Show("Por favor, preencha o Nome e o Telefone.");
                return;
            }

            // Formata a linha que será adicionada
            string contatoFormatted = $"{txtNome.Text} - {txtTelefone.Text}";
            // Adiciona na ListBox (visual)
            lstContatos.Items.Add(contatoFormatted);
            // Salva a lista atualizada no arquivo (persistência)
            SalvarContatos();
            // Limpa os campos
            txtNome.Clear();
            txtTelefone.Clear();
            txtNome.Focus();
        }
        private void btnRemover_Click(object sender, EventArgs e)
        {
            if (lstContatos.SelectedIndex != -1) // Verifica se algo está selecionado
            {
                // Remove da ListBox
                lstContatos.Items.RemoveAt(lstContatos.SelectedIndex);
                // Salva a lista atualizada no arquivo
                SalvarContatos();
            }
            else
            {
                MessageBox.Show("Selecione um contato para remover.");
            }
        }
        // --- MÉTODOS AUXILIARES PARA ARQUIVO ---
        private void SalvarContatos()
        {
            // Cria uma lista de strings a partir dos itens da ListBox
            var linhas = new string[lstContatos.Items.Count];
            for (int i = 0; i < lstContatos.Items.Count; i++)
            {
                linhas[i] = lstContatos.Items[i].ToString();
            }

            // Escreve todas as linhas no arquivo, sobrescrevendo o arquivo anterior
            File.WriteAllLines(NomeArquivo, linhas);
        }
        private void CarregarContatos()
        {
            // Verifica se o arquivo existe antes de tentar ler
            if (File.Exists(NomeArquivo))
            {
                // Lê todas as linhas do arquivo
                string[] linhas = File.ReadAllLines(NomeArquivo);
                // Limpa a ListBox e adiciona as linhas lidas
                lstContatos.Items.Clear();
                foreach (string linha in linhas)
                {
                    lstContatos.Items.Add(linha);
                }
            }
        }
    }
}
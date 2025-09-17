using MySqlConnector;
using System.Data;

namespace Lista_compras
{
    public partial class Form1 : Form
    {
        // ATENÇÃO: Substitua "sua_senha_aqui" pela senha do seu MySQL.
        // Se não tiver senha, use Pwd=;
        private string connectionString = "Server=localhost;Database=db_lista_compras;Uid=root;Pwd=;";

        public Form1()
        {
            InitializeComponent();
            this.AcceptButton = btnAdicionar;
        }

        // --- MÉTODOS PERSONALIZADOS ---

        // Método responsável por buscar os dados da tabela 'itens' no banco de dados e exibi-los no DataGridView.
        private void CarregarDados()
        {
            try
            {
                using (MySqlConnection conexao = new MySqlConnection(connectionString))
                {
                    conexao.Open();

                    // Comando SQL para selecionar todas as colunas da tabela 'itens'.
                    // É importante trazer o 'id' mesmo que ele não seja exibido, pois será útil para futuras operações de editar/deletar.
                    string query = "SELECT id, produto, quantidade, comprado FROM itens;";

                    // O 'MySqlDataAdapter' é um componente que serve como uma ponte entre o banco de dados e um objeto de dados em memória.
                    MySqlDataAdapter da = new MySqlDataAdapter(query, conexao);

                    // O 'DataTable' é como uma tabela de planilha (linhas e colunas) que fica armazenada na memória do computador.
                    DataTable dt = new DataTable();

                    // O método 'Fill' executa a consulta SQL e preenche o nosso DataTable ('dt') com os resultados.
                    da.Fill(dt);

                    // Define a origem dos dados do nosso componente visual 'dgvListaItens' como sendo o DataTable preenchido.
                    // O DataGridView irá automaticamente criar as colunas e exibir os dados.
                    dgvListaItens.DataSource = dt;

                    // --- PERSONALIZAÇÃO VISUAL DO DATAGRIDVIEW ---
                    // Após carregar os dados, podemos customizar a aparência da grade.

                    // Altera o texto do cabeçalho das colunas para nomes mais amigáveis.
                    dgvListaItens.Columns["produto"].HeaderText = "Produto";
                    dgvListaItens.Columns["quantidade"].HeaderText = "Quantidade";
                    dgvListaItens.Columns["comprado"].HeaderText = "Comprado";

                    // Oculta a coluna 'id' da visão do usuário, pois é um dado de controle interno do sistema.
                    dgvListaItens.Columns["id"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar dados: " + ex.Message);
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            CarregarDados();
        }

        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProduto.Text))
            {
                MessageBox.Show("Por favor, informe o nome do produto.");
                return;
            }
            if (numQuantidade.Value <= 0)
            {
                MessageBox.Show("Por favor, informe a quantidade de produtos.");
                return;
            }

            try
            {
                using (MySqlConnection conexao = new MySqlConnection(connectionString))
                {
                    conexao.Open();

                    // Usar parâmetros (@) é crucial para evitar SQL Injection!
                    string query = "INSERT INTO itens (produto, quantidade) VALUES (@produto, @quantidade);";

                    MySqlCommand cmd = new MySqlCommand(query, conexao);

                    cmd.Parameters.AddWithValue("@produto", txtProduto.Text);
                    cmd.Parameters.AddWithValue("@quantidade", numQuantidade.Value);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Item adicionado com sucesso!");

                    // Limpa os campos e atualiza a lista na tela
                    txtProduto.Clear();
                    numQuantidade.Value = 0;
                    CarregarDados();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao adicionar item: " + ex.Message);
            }
        }

        private void btnApagar_Click(object sender, EventArgs e)
        {
            if (dgvListaItens.SelectedRows.Count > 0) // Verifica se alguma linha está selecionada
            {
                // Pega o ID da linha selecionada
                int id = Convert.ToInt32(dgvListaItens.SelectedRows[0].Cells["id"].Value);

                try
                {
                    using (MySqlConnection conexao = new MySqlConnection(connectionString))
                    {
                        conexao.Open();
                        string query = "DELETE FROM itens WHERE id = @id;";
                        MySqlCommand cmd = new MySqlCommand(query, conexao);
                        cmd.Parameters.AddWithValue("@id", id);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Item apagado com sucesso!");

                        // Atualiza a lista
                        CarregarDados();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao apagar item: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Selecione um item para apagar.");
            }
        }

            private void btnAtualizar_Click(object sender, EventArgs e)
            {
                try
                {
                    using (MySqlConnection conexao = new MySqlConnection(connectionString))
                    {
                        conexao.Open();

                        foreach (DataGridViewRow row in dgvListaItens.Rows)
                        {
                            if (row.IsNewRow) continue; // Pula a linha de inserção automática

                            int id = Convert.ToInt32(row.Cells["id"].Value);
                            string produto = row.Cells["produto"].Value.ToString();
                            int quantidade = Convert.ToInt32(row.Cells["quantidade"].Value);
                            bool comprado = Convert.ToBoolean(row.Cells["comprado"].Value);

                            string query = "UPDATE itens SET produto=@produto, quantidade=@quantidade, comprado=@comprado WHERE id=@id;";
                            MySqlCommand cmd = new MySqlCommand(query, conexao);

                            cmd.Parameters.AddWithValue("@produto", produto);
                            cmd.Parameters.AddWithValue("@quantidade", quantidade);
                            cmd.Parameters.AddWithValue("@comprado", comprado);
                            cmd.Parameters.AddWithValue("@id", id);

                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Itens atualizados com sucesso!");
                    CarregarDados(); // Recarrega os dados para confirmar
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao atualizar itens: " + ex.Message);
                }
            }
    }
}
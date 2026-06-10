using System.Data;
using Npgsql;

namespace Coworking;

public class SalaForm : Form
{
    private readonly TextBox txtNome = new() { Left = 60, Top = 15, Width = 300 };
    private readonly DataGridView grid = new();
    private int? idSelecionada;

    public SalaForm()
    {
        Text = "Cadastro de Salas";
        Width = 540;
        Height = 470;
        StartPosition = FormStartPosition.CenterParent;

        var lbl = new Label { Text = "Nome:", Left = 15, Top = 18, Width = 45 };

        var btnSalvar = new Button { Text = "Salvar", Left = 60, Top = 50, Width = 90 };
        btnSalvar.Click += (_, _) => Salvar();

        var btnLimpar = new Button { Text = "Limpar", Left = 160, Top = 50, Width = 90 };
        btnLimpar.Click += (_, _) => Limpar();

        var btnExcluir = new Button { Text = "Excluir", Left = 260, Top = 50, Width = 90 };
        btnExcluir.Click += (_, _) => Excluir();

        grid.Left = 15;
        grid.Top = 95;
        grid.Width = 500;
        grid.Height = 320;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        grid.CellClick += (_, e) =>
        {
            if (e.RowIndex >= 0)
            {
                PreencherSelecao();
            }
        };

        Controls.AddRange(new Control[] { lbl, txtNome, btnSalvar, btnLimpar, btnExcluir, grid });

        Carregar();
    }

    private void Carregar()
    {
        try
        {
            using var conexao = Db.Abrir();
            using var adaptador = new NpgsqlDataAdapter(
                "SELECT id, nome FROM sala ORDER BY nome", conexao);
            var tabela = new DataTable();
            adaptador.Fill(tabela);
            grid.DataSource = tabela;
            if (grid.Columns.Contains("id"))
            {
                grid.Columns["id"]!.HeaderText = "Codigo";
                grid.Columns["id"]!.FillWeight = 30;
            }
            if (grid.Columns.Contains("nome"))
            {
                grid.Columns["nome"]!.HeaderText = "Nome";
            }
        }
        catch (Exception ex)
        {
            Erro(ex);
        }
    }

    private void Salvar()
    {
        try
        {
            using var conexao = Db.Abrir();
            if (idSelecionada is null)
            {
                using var cmd = new NpgsqlCommand(
                    "INSERT INTO sala (nome) VALUES (@nome)", conexao);
                cmd.Parameters.AddWithValue("nome", txtNome.Text);
                cmd.ExecuteNonQuery();
            }
            else
            {
                using var cmd = new NpgsqlCommand(
                    "UPDATE sala SET nome = @nome WHERE id = @id", conexao);
                cmd.Parameters.AddWithValue("nome", txtNome.Text);
                cmd.Parameters.AddWithValue("id", idSelecionada.Value);
                cmd.ExecuteNonQuery();
            }
            Carregar();
            Limpar();
        }
        catch (Exception ex)
        {
            Erro(ex);
        }
    }

    private void Excluir()
    {
        if (idSelecionada is null)
        {
            return;
        }

        try
        {
            using var conexao = Db.Abrir();
            using var cmd = new NpgsqlCommand("DELETE FROM sala WHERE id = @id", conexao);
            cmd.Parameters.AddWithValue("id", idSelecionada.Value);
            cmd.ExecuteNonQuery();
            Carregar();
            Limpar();
        }
        catch (Exception ex)
        {
            Erro(ex);
        }
    }

    private void PreencherSelecao()
    {
        if (grid.CurrentRow?.DataBoundItem is DataRowView linha)
        {
            idSelecionada = Convert.ToInt32(linha["id"]);
            txtNome.Text = linha["nome"].ToString();
        }
    }

    private void Limpar()
    {
        idSelecionada = null;
        txtNome.Clear();
        grid.ClearSelection();
        txtNome.Focus();
    }

    private static void Erro(Exception ex)
    {
        MessageBox.Show(MensagemErro.Traduzir(ex), "Aviso",
            MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}

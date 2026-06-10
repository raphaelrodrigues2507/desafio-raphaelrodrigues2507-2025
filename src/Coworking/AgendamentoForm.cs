using System.Data;
using Npgsql;
using NpgsqlTypes;

namespace Coworking;

public class AgendamentoForm : Form
{
    private readonly ComboBox cboSala = new()
    {
        Left = 70, Top = 15, Width = 250,
        DropDownStyle = ComboBoxStyle.DropDownList
    };
    private readonly DateTimePicker dtpInicio = NovoSeletor(70, 50);
    private readonly DateTimePicker dtpFim = NovoSeletor(70, 85);
    private readonly DataGridView grid = new();
    private int? idSelecionado;

    public AgendamentoForm()
    {
        Text = "Cadastro de Agendamentos";
        Width = 720;
        Height = 500;
        StartPosition = FormStartPosition.CenterParent;

        var lblSala = new Label { Text = "Sala:", Left = 15, Top = 18, Width = 50 };
        var lblInicio = new Label { Text = "Inicio:", Left = 15, Top = 53, Width = 50 };
        var lblFim = new Label { Text = "Fim:", Left = 15, Top = 88, Width = 50 };

        var btnAgendar = new Button { Text = "Agendar", Left = 350, Top = 14, Width = 100 };
        btnAgendar.Click += (_, _) => Agendar();

        var btnExcluir = new Button { Text = "Excluir", Left = 350, Top = 50, Width = 100 };
        btnExcluir.Click += (_, _) => Excluir();

        grid.Left = 15;
        grid.Top = 130;
        grid.Width = 680;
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

        Controls.AddRange(new Control[]
        {
            lblSala, cboSala, lblInicio, dtpInicio, lblFim, dtpFim,
            btnAgendar, btnExcluir, grid
        });

        CarregarSalas();
        Carregar();
    }

    private static DateTimePicker NovoSeletor(int left, int top) => new()
    {
        Left = left,
        Top = top,
        Width = 250,
        Format = DateTimePickerFormat.Custom,
        CustomFormat = "dd/MM/yyyy HH:mm"
    };

    private void CarregarSalas()
    {
        try
        {
            using var conexao = Db.Abrir();
            using var adaptador = new NpgsqlDataAdapter(
                "SELECT id, nome FROM sala ORDER BY nome", conexao);
            var tabela = new DataTable();
            adaptador.Fill(tabela);
            cboSala.DataSource = tabela;
            cboSala.DisplayMember = "nome";
            cboSala.ValueMember = "id";
            cboSala.SelectedIndex = -1;
        }
        catch (Exception ex)
        {
            Erro(ex);
        }
    }

    private void Carregar()
    {
        try
        {
            using var conexao = Db.Abrir();
            using var adaptador = new NpgsqlDataAdapter(
                @"SELECT a.id,
                         s.nome AS sala,
                         a.data_hora_inicio AS inicio,
                         a.data_hora_fim AS fim
                  FROM agendamento a
                  JOIN sala s ON s.id = a.sala_id
                  ORDER BY a.data_hora_inicio", conexao);
            var tabela = new DataTable();
            adaptador.Fill(tabela);
            grid.DataSource = tabela;
            if (grid.Columns.Contains("id"))
            {
                grid.Columns["id"]!.HeaderText = "Codigo";
                grid.Columns["id"]!.FillWeight = 25;
            }
            if (grid.Columns.Contains("sala"))
            {
                grid.Columns["sala"]!.HeaderText = "Sala";
            }
            if (grid.Columns.Contains("inicio"))
            {
                grid.Columns["inicio"]!.HeaderText = "Inicio";
            }
            if (grid.Columns.Contains("fim"))
            {
                grid.Columns["fim"]!.HeaderText = "Fim";
            }
            grid.ClearSelection();
            idSelecionado = null;
        }
        catch (Exception ex)
        {
            Erro(ex);
        }
    }

    private void Agendar()
    {
        try
        {
            using var conexao = Db.Abrir();
            using var cmd = new NpgsqlCommand(
                @"INSERT INTO agendamento (sala_id, data_hora_inicio, data_hora_fim)
                  VALUES (@sala, @inicio, @fim)", conexao);
            cmd.Parameters.AddWithValue("sala", LerSalaSelecionada());
            cmd.Parameters.AddWithValue("inicio", NpgsqlDbType.Timestamp, SemFuso(dtpInicio.Value));
            cmd.Parameters.AddWithValue("fim", NpgsqlDbType.Timestamp, SemFuso(dtpFim.Value));
            cmd.ExecuteNonQuery();
            Carregar();
        }
        catch (Exception ex)
        {
            Erro(ex);
        }
    }

    private void Excluir()
    {
        if (idSelecionado is null)
        {
            return;
        }

        try
        {
            using var conexao = Db.Abrir();
            using var cmd = new NpgsqlCommand("DELETE FROM agendamento WHERE id = @id", conexao);
            cmd.Parameters.AddWithValue("id", idSelecionado.Value);
            cmd.ExecuteNonQuery();
            Carregar();
        }
        catch (Exception ex)
        {
            Erro(ex);
        }
    }

    private static DateTime SemFuso(DateTime valor) =>
        DateTime.SpecifyKind(valor, DateTimeKind.Unspecified);

    private object LerSalaSelecionada()
    {
        if (cboSala.SelectedValue is int id)
        {
            return id;
        }
        return DBNull.Value;
    }

    private void PreencherSelecao()
    {
        if (grid.CurrentRow?.DataBoundItem is DataRowView linha)
        {
            idSelecionado = Convert.ToInt32(linha["id"]);
        }
    }

    private static void Erro(Exception ex)
    {
        MessageBox.Show(MensagemErro.Traduzir(ex), "Aviso",
            MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}

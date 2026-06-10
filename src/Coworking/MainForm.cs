namespace Coworking;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Agendamento de Salas - Coworking";
        Width = 420;
        Height = 260;
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        var btnSalas = new Button
        {
            Text = "Salas",
            Width = 180,
            Height = 50,
            Left = 110,
            Top = 40
        };
        btnSalas.Click += (_, _) => new SalaForm().ShowDialog(this);

        var btnAgendamentos = new Button
        {
            Text = "Agendamentos",
            Width = 180,
            Height = 50,
            Left = 110,
            Top = 110
        };
        btnAgendamentos.Click += (_, _) => new AgendamentoForm().ShowDialog(this);

        Controls.Add(btnSalas);
        Controls.Add(btnAgendamentos);
    }
}

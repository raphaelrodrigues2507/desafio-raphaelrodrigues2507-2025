using Npgsql;

namespace Coworking;

internal static class MensagemErro
{
    public static string Traduzir(Exception ex)
    {
        if (ex is not PostgresException pg)
        {
            return ex.Message;
        }

        return pg.SqlState switch
        {
            PostgresErrorCodes.UniqueViolation =>
                "Já existe uma sala com esse nome.",
            PostgresErrorCodes.ExclusionViolation =>
                "Já existe um agendamento nesse horário para a sala.",
            PostgresErrorCodes.NotNullViolation =>
                "Preencha todos os campos.",
            PostgresErrorCodes.ForeignKeyViolation =>
                "Selecione uma sala válida.",
            PostgresErrorCodes.CheckViolation when pg.ConstraintName == "chk_agendamento_periodo" =>
                "A data e hora final deve ser maior que a inicial.",
            PostgresErrorCodes.CheckViolation when pg.ConstraintName == "chk_sala_nome_nao_vazio" =>
                "O nome da sala é obrigatório.",
            PostgresErrorCodes.RaiseException =>
                "Não é possível excluir a sala: existe agendamento futuro vinculado.",
            _ => pg.MessageText
        };
    }
}

-- Banco de dados - Sistema de agendamento de salas coworking
-- Rodar como superusuario: psql -U postgres -f script.sql

DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM pg_roles WHERE rolname = 'coworking_app') THEN
        CREATE ROLE coworking_app LOGIN PASSWORD 'coworking';
    END IF;
END
$$;

SELECT 'CREATE DATABASE coworking OWNER coworking_app'
WHERE NOT EXISTS (SELECT 1 FROM pg_database WHERE datname = 'coworking')\gexec

\connect coworking

CREATE EXTENSION IF NOT EXISTS btree_gist;

CREATE TABLE sala (
    id   SERIAL PRIMARY KEY,
    nome VARCHAR(100) NOT NULL UNIQUE,
    CONSTRAINT chk_sala_nome_nao_vazio CHECK (btrim(nome) <> '')
);

CREATE TABLE agendamento (
    id               SERIAL PRIMARY KEY,
    sala_id          INTEGER   NOT NULL REFERENCES sala (id) ON DELETE CASCADE,
    data_hora_inicio TIMESTAMP NOT NULL,
    data_hora_fim    TIMESTAMP NOT NULL,
    CONSTRAINT chk_agendamento_periodo CHECK (data_hora_fim > data_hora_inicio),
    CONSTRAINT uq_agendamento_sem_sobreposicao
        EXCLUDE USING gist (
            sala_id WITH =,
            tsrange(data_hora_inicio, data_hora_fim) WITH &&
        )
);

CREATE TABLE log_operacao (
    id                 SERIAL PRIMARY KEY,
    nome_tabela        VARCHAR(50) NOT NULL,
    tipo_operacao      VARCHAR(10) NOT NULL,
    data_hora_operacao TIMESTAMP   NOT NULL DEFAULT now()
);

-- Log de Insert/Update/Delete das tabelas principais

CREATE OR REPLACE FUNCTION fn_registra_log()
RETURNS trigger AS $$
BEGIN
    INSERT INTO log_operacao (nome_tabela, tipo_operacao)
    VALUES (TG_TABLE_NAME, TG_OP);

    IF TG_OP = 'DELETE' THEN
        RETURN OLD;
    END IF;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_log_sala
    AFTER INSERT OR UPDATE OR DELETE ON sala
    FOR EACH ROW EXECUTE FUNCTION fn_registra_log();

CREATE TRIGGER trg_log_agendamento
    AFTER INSERT OR UPDATE OR DELETE ON agendamento
    FOR EACH ROW EXECUTE FUNCTION fn_registra_log();

-- Bloqueia excluir sala com agendamento futuro

CREATE OR REPLACE FUNCTION fn_bloqueia_exclusao_sala_com_agendamento_futuro()
RETURNS trigger AS $$
BEGIN
    IF EXISTS (
        SELECT 1 FROM agendamento
        WHERE sala_id = OLD.id AND data_hora_fim > now()
    ) THEN
        RAISE EXCEPTION 'Nao e possivel excluir a sala: existe agendamento futuro vinculado.';
    END IF;
    RETURN OLD;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_bloqueia_exclusao_sala
    BEFORE DELETE ON sala
    FOR EACH ROW EXECUTE FUNCTION fn_bloqueia_exclusao_sala_com_agendamento_futuro();

GRANT ALL PRIVILEGES ON ALL TABLES IN SCHEMA public TO coworking_app;
GRANT USAGE, SELECT ON ALL SEQUENCES IN SCHEMA public TO coworking_app;

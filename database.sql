-- MODELAGEM DO BANCO DE DADOS:
-- 1� PASSO: CRIAR O USU�RIO (CASO N�O QUEIRA CRIAR ESTE USUARIO BASTA ALTERAR A STRING DE CONEXAO NO ARQUIVO 'database.cs'

CREATE USER usercervantes WITH PASSWORD '010203';

-- 2� PASSO: CRIAR O DATABASE
-- Obs: Caso n�o tenha criado o usuario, utilizar somente a query "CREATE DATABASE database_cervantes01";

CREATE DATABASE database_cervantes01 OWNER usercervantes;

-- 3� PASSO: DENTRO DO DATABASE, EXECUTAR A QUERY PARA CRIAR AS TABELAS

CREATE TABLE cadastro (
    id SERIAL PRIMARY KEY,
    campo_texto VARCHAR NOT NULL,
    campo_numerico INT NOT NULL UNIQUE CHECK (campo_numerico > 0),
    CONSTRAINT campo_texto_nao_vazio CHECK (trim(campo_texto) <> '')
);

CREATE TABLE log_operacoes (
    id SERIAL PRIMARY KEY,
    operacao VARCHAR NOT NULL,
    data_hora TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

--CASO NÃO TENHA CRIADO O USUARIO usercervantes, ignorar essas duas querys 
ALTER TABLE cadastro OWNER TO usercervantes;
ALTER TABLE log_operacoes OWNER TO usercervantes;

CREATE FUNCTION registrar_log()
RETURNS TRIGGER AS $$
BEGIN
    INSERT INTO log_operacoes (operacao, data_hora)
    VALUES (TG_OP, CURRENT_TIMESTAMP);
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER registrar_log_cadastro
AFTER INSERT OR UPDATE OR DELETE
ON cadastro
FOR EACH ROW
EXECUTE FUNCTION registrar_log();
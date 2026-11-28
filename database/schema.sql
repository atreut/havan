-- Estrutura do banco SQLite da aplicação.
-- O arquivo database/clientes.db (versionado) foi gerado a partir deste script:
--   sqlite3 database/clientes.db < database/schema.sql
-- Mantenha-o igual ao mapeamento em
--   backend/src/Havan.Clientes.Infrastructure/Persistencia/ClienteConfiguration.cs

CREATE TABLE IF NOT EXISTS "Clientes" (
    "Id"          INTEGER NOT NULL CONSTRAINT "PK_Clientes" PRIMARY KEY AUTOINCREMENT,
    "Nome"        TEXT    NOT NULL,                 -- até 100 caracteres
    "Telefone"    TEXT    NOT NULL,                 -- somente dígitos: DDD + número (10 ou 11)
    "Cep"         TEXT    NOT NULL,                 -- somente dígitos (8)
    "Logradouro"  TEXT    NOT NULL,
    "Numero"      TEXT    NOT NULL,                 -- texto para aceitar "S/N", "120A" etc.
    "Complemento" TEXT    NULL,
    "Bairro"      TEXT    NOT NULL,
    "Cidade"      TEXT    NOT NULL,
    "Uf"          TEXT    NOT NULL,                 -- sigla com 2 letras
    "CriadoEm"    TEXT    NOT NULL                  -- data/hora em UTC
);

CREATE INDEX IF NOT EXISTS "IX_Clientes_Nome" ON "Clientes" ("Nome");

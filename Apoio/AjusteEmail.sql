SELECT TOP (1000) [Id]
      ,[Code]
      ,[Endereco_Eletronico]
      ,[Note]
      ,[IsPrimary]
      ,[AccountId]
      ,[AccountName]
      ,[CreationDate]
      ,[CreationUserId]
      ,[CreationUserName]
      ,[ChangeDate]
      ,[ChangeUserId]
      ,[ChangeUserName]
      ,[ExclusionDate]
      ,[ExclusionUserId]
      ,[ExclusionUserName]
      ,[RecordStatus]
  FROM [JaytechAppDB].[dbo].[Email_New]


  -- 1. Backup da tabela original
SELECT * INTO #Email_Backup 
FROM [JaytechAppDB].[dbo].[Email];

-- 2. Renomear tabela antiga
EXEC sp_rename 'JaytechAppDB.dbo.Email', 'Email_Old';

-- 3. Criar nova tabela SEM BrokerId
CREATE TABLE [JaytechAppDB].[dbo].[Email] (
    [Id] UNIQUEIDENTIFIER DEFAULT NEWID() PRIMARY KEY,
    [Code] VARCHAR(100),
    [Endereco_Eletronico] VARCHAR(255),
    [Note] VARCHAR(MAX),
    [IsPrimary] BIT,
    [AccountId] UNIQUEIDENTIFIER,
    [AccountName] VARCHAR(255),
    -- Campos COMPLETOS de auditoria
    [CreationDate] DATETIME DEFAULT GETDATE(),
    [CreationUserId] UNIQUEIDENTIFIER,
    [CreationUserName] VARCHAR(255),
    [ChangeDate] DATETIME,
    [ChangeUserId] UNIQUEIDENTIFIER,
    [ChangeUserName] VARCHAR(255),
    [ExclusionDate] DATETIME,
    [ExclusionUserId] UNIQUEIDENTIFIER,
    [ExclusionUserName] VARCHAR(255),
    [RecordStatus] BIT DEFAULT 1
);

-- 4. Migrar dados com auditoria completa
INSERT INTO [JaytechAppDB].[dbo].[Email] (
    [Id],
    [Code],
    [Endereco_Eletronico],
    [Note],
    [IsPrimary],
    [AccountId],
    [AccountName],
    [CreationDate],
    [CreationUserId],
    [CreationUserName],
    [ChangeDate],
    [ChangeUserId],
    [ChangeUserName],
    [ExclusionDate],
    [ExclusionUserId],
    [ExclusionUserName],
    [RecordStatus]
)
SELECT 
    -- ID
    TRY_CAST([Id] AS UNIQUEIDENTIFIER) AS Id,
    
    -- Dados principais
    [Code],
    [Endereco_Eletronico],
    [Note],
    [IsPrimary],
    
    -- Account (BrokerId REMOVIDO)
    TRY_CAST([AccountId] AS UNIQUEIDENTIFIER) AS AccountId,
    [AccountName],
    
    -- AUDITORIA:
    -- Criação
    GETDATE(),
    TRY_CAST([UserId] AS UNIQUEIDENTIFIER),
    [UserName],
    
    -- Alteração (preenche se ativo)
    CASE WHEN [RecordStatus] = 1 THEN GETDATE() ELSE NULL END,
    CASE WHEN [RecordStatus] = 1 THEN TRY_CAST([UserId] AS UNIQUEIDENTIFIER) ELSE NULL END,
    CASE WHEN [RecordStatus] = 1 THEN [UserName] ELSE NULL END,
    
    -- Exclusão (preenche se inativo)
    CASE WHEN [RecordStatus] = 0 THEN GETDATE() ELSE NULL END,
    CASE WHEN [RecordStatus] = 0 THEN TRY_CAST([UserId] AS UNIQUEIDENTIFIER) ELSE NULL END,
    CASE WHEN [RecordStatus] = 0 THEN [UserName] ELSE NULL END,
    
    -- Status
    [RecordStatus]
FROM #Email_Backup
WHERE TRY_CAST([Id] AS UNIQUEIDENTIFIER) IS NOT NULL;

-- 5. Estatísticas da migração
DECLARE @TotalOriginal INT, @TotalInserido INT;

SELECT @TotalOriginal = COUNT(*) FROM #Email_Backup;
SELECT @TotalInserido = COUNT(*) FROM [JaytechAppDB].[dbo].[Email];

SELECT 
    'Estatísticas da Migração' AS Descricao,
    @TotalOriginal AS 'Total Original',
    @TotalInserido AS 'Total Migrado',
    @TotalOriginal - @TotalInserido AS 'Registros com ID Inválido';

-- 6. Limpeza
DROP TABLE #Email_Backup;

-- 7. Verificar estrutura final
SELECT 'Estrutura da nova tabela Email:' AS Info;
SELECT 
    COLUMN_NAME AS Coluna,
    DATA_TYPE AS Tipo,
    IS_NULLABLE AS Nulo
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Email' 
AND TABLE_SCHEMA = 'dbo'
ORDER BY ORDINAL_POSITION;
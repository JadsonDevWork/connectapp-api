-- 1. Backup da tabela original
SELECT * INTO #Address_Backup 
FROM [JaytechAppDB].[dbo].[Address];

-- 2. Renomear tabela antiga
EXEC sp_rename 'JaytechAppDB.dbo.Address', 'Address_Old';

-- 3. Criar nova tabela
CREATE TABLE [JaytechAppDB].[dbo].[Address] (
    [Id] UNIQUEIDENTIFIER DEFAULT NEWID() PRIMARY KEY,
    [Code] VARCHAR(100),
    [EnderecoCompleto] VARCHAR(MAX),
    [Type] VARCHAR(50),
    [Street] VARCHAR(255),
    [Number] VARCHAR(20),
    [Complement] VARCHAR(255),
    [District] VARCHAR(100),
    [City] VARCHAR(100),
    [State] VARCHAR(50),
    [Country] VARCHAR(50),
    [ZipCode] VARCHAR(20),
    [IsPrimary] BIT,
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
    [RecordStatus] BIT DEFAULT 1,
    [AccountId] UNIQUEIDENTIFIER,
    [AccountName] VARCHAR(255)
);

-- 4. Migrar dados com JOIN na tabela User
INSERT INTO [JaytechAppDB].[dbo].[Address] (
    [Id],
    [Code],
    [EnderecoCompleto],
    [Type],
    [Street],
    [Number],
    [Complement],
    [District],
    [City],
    [State],
    [Country],
    [ZipCode],
    [IsPrimary],
    [CreationDate],
    [CreationUserId],
    [CreationUserName],
    [ChangeDate],
    [ChangeUserId],
    [ChangeUserName],
    [ExclusionDate],
    [ExclusionUserId],
    [ExclusionUserName],
    [RecordStatus],
    [AccountId],
    [AccountName]
)
SELECT 
    -- ID do Address
    TRY_CAST(a.[Id] AS UNIQUEIDENTIFIER),
    
    -- Dados do endereço
    a.[Code],
    a.[EnderecoCompleto],
    a.[Type],
    a.[Street],
    a.[Number],
    a.[Complement],
    a.[District],
    a.[City],
    a.[State],
    a.[Country],
    a.[ZipCode],
    a.[IsPrimary],
    
    -- Auditoria com dados da tabela User
    GETDATE(),
    TRY_CAST(a.[UserId] AS UNIQUEIDENTIFIER),
    COALESCE(u.[Name], ''),
    
    CASE WHEN a.[RecordStatus] = 1 THEN GETDATE() ELSE NULL END,
    CASE WHEN a.[RecordStatus] = 1 THEN TRY_CAST(a.[UserId] AS UNIQUEIDENTIFIER) ELSE NULL END,
    CASE WHEN a.[RecordStatus] = 1 THEN COALESCE(u.[Name], '') ELSE NULL END,
    
    CASE WHEN a.[RecordStatus] = 0 THEN GETDATE() ELSE NULL END,
    CASE WHEN a.[RecordStatus] = 0 THEN TRY_CAST(a.[UserId] AS UNIQUEIDENTIFIER) ELSE NULL END,
    CASE WHEN a.[RecordStatus] = 0 THEN COALESCE(u.[Name], '') ELSE NULL END,
    
    a.[RecordStatus],
    
    -- Account data
    TRY_CAST(a.[AccountId] AS UNIQUEIDENTIFIER),
    COALESCE(u.[AccountName], '')
FROM #Address_Backup a
LEFT JOIN [JaytechAppDB].[dbo].[User] u 
    ON TRY_CAST(a.[UserId] AS UNIQUEIDENTIFIER) = u.[Id]
WHERE TRY_CAST(a.[Id] AS UNIQUEIDENTIFIER) IS NOT NULL;

-- 5. Estatísticas da migração
DECLARE @TotalOriginal INT, @TotalInserido INT, @ComUserName INT, @ComAccountName INT;

SELECT @TotalOriginal = COUNT(*) FROM #Address_Backup;
SELECT @TotalInserido = COUNT(*) FROM [JaytechAppDB].[dbo].[Address];
SELECT @ComUserName = COUNT(*) FROM [JaytechAppDB].[dbo].[Address] WHERE [CreationUserName] IS NOT NULL AND [CreationUserName] != '';
SELECT @ComAccountName = COUNT(*) FROM [JaytechAppDB].[dbo].[Address] WHERE [AccountName] IS NOT NULL AND [AccountName] != '';

SELECT 
    'Estatísticas da Migração Address:' AS Descricao,
    @TotalOriginal AS 'Total Original',
    @TotalInserido AS 'Total Migrado',
    @TotalOriginal - @TotalInserido AS 'Registros com ID Inválido',
    @ComUserName AS 'Com UserName Preenchido',
    @ComAccountName AS 'Com AccountName Preenchido';

-- 6. Limpeza
DROP TABLE #Address_Backup;

-- 7. Exemplo dos dados preenchidos
SELECT TOP (10)
    a.[Id],
    a.[Code],
    a.[CreationUserId],
    a.[CreationUserName],
    a.[AccountName],
    u.[Id] AS UserId_From_UserTable,
    u.[Name] AS UserName_From_UserTable,
    u.[AccountName] AS AccountName_From_UserTable
FROM [JaytechAppDB].[dbo].[Address] a
LEFT JOIN [JaytechAppDB].[dbo].[User] u 
    ON a.[CreationUserId] = u.[Id];
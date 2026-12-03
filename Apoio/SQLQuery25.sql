-- 1. Backup da tabela original
SELECT * INTO #Address_Backup2 
FROM [JaytechAppDB].[dbo].[Address];

-- 2. Verificar estrutura da tabela backup
SELECT COLUMN_NAME, DATA_TYPE 
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'Address' 
ORDER BY ORDINAL_POSITION;

-- 3. Criar nova tabela
CREATE TABLE [JaytechAppDB].[dbo].[Address_New2] (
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

-- 4. Inserir dados (versão simples sem JOIN primeiro para testar)
INSERT INTO [JaytechAppDB].[dbo].[Address_New2] (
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
    TRY_CAST([Id] AS UNIQUEIDENTIFIER),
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
    GETDATE(),
    TRY_CAST([UserId] AS UNIQUEIDENTIFIER), -- COLUNA CORRETA: UserId
    [UserName], -- COLUNA CORRETA: UserName (está vazia)
    CASE WHEN [RecordStatus] = 1 THEN GETDATE() ELSE NULL END,
    CASE WHEN [RecordStatus] = 1 THEN TRY_CAST([UserId] AS UNIQUEIDENTIFIER) ELSE NULL END,
    CASE WHEN [RecordStatus] = 1 THEN [UserName] ELSE NULL END,
    CASE WHEN [RecordStatus] = 0 THEN GETDATE() ELSE NULL END,
    CASE WHEN [RecordStatus] = 0 THEN TRY_CAST([UserId] AS UNIQUEIDENTIFIER) ELSE NULL END,
    CASE WHEN [RecordStatus] = 0 THEN [UserName] ELSE NULL END,
    [RecordStatus],
    TRY_CAST([AccountId] AS UNIQUEIDENTIFIER),
    [AccountName]
FROM #Address_Backup2
WHERE TRY_CAST([Id] AS UNIQUEIDENTIFIER) IS NOT NULL;

-- 5. Agora atualizar os dados com JOIN na tabela User
UPDATE an
SET 
    an.[CreationUserName] = COALESCE(u.[Name], an.[CreationUserName], ''),
    an.[ChangeUserName] = COALESCE(u.[Name], an.[ChangeUserName], ''),
    an.[ExclusionUserName] = COALESCE(u.[Name], an.[ExclusionUserName], ''),
    an.[AccountName] = COALESCE(u.[AccountName], an.[AccountName], '')
FROM [JaytechAppDB].[dbo].[Address_New2] an
LEFT JOIN [JaytechAppDB].[dbo].[User] u 
    ON an.[CreationUserId] = u.[Id];

-- 6. Verificar resultados
SELECT 
    'Estatísticas Address_New2:' AS Descricao,
    COUNT(*) AS Total,
    SUM(CASE WHEN [CreationUserName] IS NOT NULL AND [CreationUserName] != '' THEN 1 ELSE 0 END) AS ComUserName,
    SUM(CASE WHEN [AccountName] IS NOT NULL AND [AccountName] != '' THEN 1 ELSE 0 END) AS ComAccountName,
    SUM(CASE WHEN [RecordStatus] = 1 THEN 1 ELSE 0 END) AS Ativos,
    SUM(CASE WHEN [RecordStatus] = 0 THEN 1 ELSE 0 END) AS Inativos
FROM [JaytechAppDB].[dbo].[Address_New2];

-- 7. Exibir amostra dos dados
SELECT TOP (5) 
    [Code],
    [CreationUserId],
    [CreationUserName],
    [AccountName],
    [RecordStatus],
    [ChangeDate],
    [ChangeUserName]
FROM [JaytechAppDB].[dbo].[Address_New2];
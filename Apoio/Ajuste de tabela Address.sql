drop table Address_New2

-- Criar nova tabela SEM BrokerId e com todos campos de auditoria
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

-- Inserir dados com JOIN na tabela User para buscar dados faltantes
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
    -- Campos COMPLETOS de auditoria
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
    -- ID principal do Address
    TRY_CAST(a.[Id] AS UNIQUEIDENTIFIER) AS Id,
    
    -- Dados principais do endereço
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
    
    -- AUDITORIA COMPLETA com dados da tabela User:
    -- Criação: data atual e dados do User
    GETDATE() AS CreationDate,
    TRY_CAST(a.[UserId] AS UNIQUEIDENTIFIER) AS CreationUserId,
    COALESCE(u.[Name], a.[UserName], '') AS CreationUserName, -- Busca Name da tabela User
    
    -- Alteração: se RecordStatus = 1 e tem dados, copia igual criação
    CASE 
        WHEN a.[RecordStatus] = 1 AND a.[UserId] IS NOT NULL 
        THEN GETDATE() 
        ELSE NULL 
    END AS ChangeDate,
    TRY_CAST(a.[UserId] AS UNIQUEIDENTIFIER) AS ChangeUserId,
    COALESCE(u.[Name], a.[UserName], '') AS ChangeUserName,
    
    -- Exclusão: se RecordStatus = 0, preenche dados
    CASE 
        WHEN a.[RecordStatus] = 0 
        THEN GETDATE() 
        ELSE NULL 
    END AS ExclusionDate,
    CASE 
        WHEN a.[RecordStatus] = 0 
        THEN TRY_CAST(a.[UserId] AS UNIQUEIDENTIFIER) 
        ELSE NULL 
    END AS ExclusionUserId,
    CASE 
        WHEN a.[RecordStatus] = 0 
        THEN COALESCE(u.[Name], a.[UserName], '') 
        ELSE NULL 
    END AS ExclusionUserName,
    
    -- Status
    a.[RecordStatus],
    
    -- Dados da conta: busca AccountName da tabela User
    TRY_CAST(a.[AccountId] AS UNIQUEIDENTIFIER) AS AccountId,
    COALESCE(u.[AccountName], a.[AccountName], '') AS AccountName
FROM [JaytechAppDB].[dbo].[Address] a
LEFT JOIN [JaytechAppDB].[dbo].[User] u 
    ON TRY_CAST(a.[UserId] AS UNIQUEIDENTIFIER) = u.[Id]
WHERE TRY_CAST(a.[Id] AS UNIQUEIDENTIFIER) IS NOT NULL;





-- Verificar os dados inseridos (com foco nos campos que foram preenchidos)
SELECT TOP (1000) 
    [Id],
    [Code],
    [CreationUserId],
    [CreationUserName], -- Agora deve ter o Name do usuário
    [AccountName], -- Agora deve ter o AccountName da tabela User
    [RecordStatus]
FROM [JaytechAppDB].[dbo].[Address_New2];


-- Verificar também os dados mais importantes
SELECT 
    COUNT(*) AS TotalRegistros,
    SUM(CASE WHEN [CreationUserName] IS NOT NULL AND [CreationUserName] != '' THEN 1 ELSE 0 END) AS ComUserName,
    SUM(CASE WHEN [AccountName] IS NOT NULL AND [AccountName] != '' THEN 1 ELSE 0 END) AS ComAccountName
FROM [JaytechAppDB].[dbo].[Address_New2];



-- Inserir dados com JOIN na tabela User para buscar dados faltantes
-- USANDO OS NOMES CORRETOS DAS COLUNAS ORIGINAIS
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
    -- Campos COMPLETOS de auditoria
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
    -- ID principal do Address
    TRY_CAST(a.[Id] AS UNIQUEIDENTIFIER) AS Id,
    
    -- Dados principais do endereço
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
    
    -- AUDITORIA COMPLETA com dados da tabela User:
    -- Criação: data atual e dados do User
    GETDATE() AS CreationDate,
    TRY_CAST(a.[UserId] AS UNIQUEIDENTIFIER) AS CreationUserId, -- COLUNA ORIGINAL: UserId
    COALESCE(u.[Name], a.[UserName], '') AS CreationUserName, -- COLUNA ORIGINAL: UserName (está vazia)
    
    -- Alteração: se RecordStatus = 1 e tem dados, copia igual criação
    CASE 
        WHEN a.[RecordStatus] = 1 AND a.[UserId] IS NOT NULL 
        THEN GETDATE() 
        ELSE NULL 
    END AS ChangeDate,
    CASE 
        WHEN a.[RecordStatus] = 1 AND a.[UserId] IS NOT NULL
        THEN TRY_CAST(a.[UserId] AS UNIQUEIDENTIFIER)
        ELSE NULL
    END AS ChangeUserId,
    CASE 
        WHEN a.[RecordStatus] = 1 AND a.[UserId] IS NOT NULL
        THEN COALESCE(u.[Name], a.[UserName], '')
        ELSE NULL
    END AS ChangeUserName,
    
    -- Exclusão: se RecordStatus = 0, preenche dados
    CASE 
        WHEN a.[RecordStatus] = 0 
        THEN GETDATE() 
        ELSE NULL 
    END AS ExclusionDate,
    CASE 
        WHEN a.[RecordStatus] = 0 
        THEN TRY_CAST(a.[UserId] AS UNIQUEIDENTIFIER) 
        ELSE NULL 
    END AS ExclusionUserId,
    CASE 
        WHEN a.[RecordStatus] = 0 
        THEN COALESCE(u.[Name], a.[UserName], '') 
        ELSE NULL 
    END AS ExclusionUserName,
    
    -- Status
    a.[RecordStatus],
    
    -- Dados da conta: busca AccountName da tabela User
    TRY_CAST(a.[AccountId] AS UNIQUEIDENTIFIER) AS AccountId,
    COALESCE(u.[AccountName], a.[AccountName], '') AS AccountName
FROM [JaytechAppDB].[dbo].[Address] a
LEFT JOIN [JaytechAppDB].[dbo].[User] u 
    ON TRY_CAST(a.[UserId] AS UNIQUEIDENTIFIER) = u.[Id]
WHERE TRY_CAST(a.[Id] AS UNIQUEIDENTIFIER) IS NOT NULL;

-- Verificar os dados inseridos
SELECT TOP (10) 
    [Id],
    [Code],
    [CreationUserId],
    [CreationUserName], -- Agora deve ter o Name do usuário
    [AccountName], -- Agora deve ter o AccountName da tabela User
    [RecordStatus],
    [ChangeDate],
    [ChangeUserId],
    [ChangeUserName],
    [ExclusionDate],
    [ExclusionUserId],
    [ExclusionUserName]
FROM [JaytechAppDB].[dbo].[Address_New2];
-- Criar nova tabela com GUID e tipos VARCHAR
DROP TABLE Email_New;
CREATE TABLE [JaytechAppDB].[dbo].[Email_New] (
    [Id] UNIQUEIDENTIFIER DEFAULT NEWID() PRIMARY KEY,
    [Code] VARCHAR(100),
    [Endereco_Eletronico] VARCHAR(255),
    [Note] VARCHAR(MAX),
    [IsPrimary] BIT,
    [BrokerId] UNIQUEIDENTIFIER,
    [AccountId] UNIQUEIDENTIFIER,
    [AccountName] VARCHAR(255),
    -- Campos de auditoria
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

-- Criar nova tabela SEM BrokerId e com todos campos de auditoria
CREATE TABLE [JaytechAppDB].[dbo].[Email_New] (
    [Id] UNIQUEIDENTIFIER DEFAULT NEWID() PRIMARY KEY,
    [Code] VARCHAR(100),
    [Endereco_Eletronico] VARCHAR(255),
    [Note] VARCHAR(MAX),
    [IsPrimary] BIT,
    -- BrokerId REMOVIDO conforme solicitado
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


INSERT INTO [JaytechAppDB].[dbo].[Email_New] (
    [Id],
    [Code],
    [Endereco_Eletronico],
    [Note],
    [IsPrimary],
    [AccountId],
    [AccountName],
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
    [RecordStatus]
)
SELECT 
    -- ID principal
    TRY_CAST([Id] AS UNIQUEIDENTIFIER) AS Id,
    
    -- Dados principais
    [Code],
    [Endereco_Eletronico],
    [Note],
    [IsPrimary],
    
    -- Account (BrokerId foi removido)
    TRY_CAST([AccountId] AS UNIQUEIDENTIFIER) AS AccountId,
    [AccountName],
    
    -- AUDITORIA COMPLETA:
    -- Criação: data atual e dados do User
    GETDATE() AS CreationDate,
    TRY_CAST([UserId] AS UNIQUEIDENTIFIER) AS CreationUserId,
    [UserName] AS CreationUserName,
    
    -- Alteração: se RecordStatus = 1 e tem dados, copia igual criação
    CASE 
        WHEN [RecordStatus] = 1 AND [UserId] IS NOT NULL 
        THEN GETDATE() 
        ELSE NULL 
    END AS ChangeDate,
    TRY_CAST([UserId] AS UNIQUEIDENTIFIER) AS ChangeUserId,
    [UserName] AS ChangeUserName,
    
    -- Exclusão: se RecordStatus = 0, preenche dados
    CASE 
        WHEN [RecordStatus] = 0 
        THEN GETDATE() 
        ELSE NULL 
    END AS ExclusionDate,
    CASE 
        WHEN [RecordStatus] = 0 
        THEN TRY_CAST([UserId] AS UNIQUEIDENTIFIER) 
        ELSE NULL 
    END AS ExclusionUserId,
    CASE 
        WHEN [RecordStatus] = 0 
        THEN [UserName] 
        ELSE NULL 
    END AS ExclusionUserName,
    
    -- Status
    [RecordStatus]
FROM [JaytechAppDB].[dbo].[Email]
WHERE TRY_CAST([Id] AS UNIQUEIDENTIFIER) IS NOT NULL;

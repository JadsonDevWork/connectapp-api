-- Primeiro, crie a nova tabela com os campos de auditoria (se ainda não existir)
CREATE TABLE [JaytechAppDB].[dbo].[Email_New] (
    [Id] uniqueidentifier not null ,
    [Code] int identity(1,1),
    [Endereco_Eletronico] NVARCHAR(255),
    [Note] NVARCHAR(MAX),
    [IsPrimary] BIT,
   
    [AccountId] INT,
    [AccountName] NVARCHAR(255),
    -- Campos de auditoria
    [CreationDate] DATETIME DEFAULT GETDATE(),
    [CreationUserId] uniqueidentifier not null,
    [CreationUserName] VARCHAR(255),
    [ChangeDate] DATETIME,
    [ChangeUserId] uniqueidentifier,
    [ChangeUserName] VARCHAR(255),
    [ExclusionDate] DATETIME,
    [ExclusionUserId] uniqueidentifier,
    [ExclusionUserName] VARCHAR(255),
    [RecordStatus] BIT DEFAULT 1
);

-- Inserir os dados da tabela antiga para a nova
INSERT INTO [JaytechAppDB].[dbo].[Email_New] (
    [Code],
    [Endereco_Eletronico],
    [Note],
    [IsPrimary],
    
    [AccountId],
    [AccountName],
    -- Campos de auditoria
    [CreationUserId],
    [CreationUserName],
    [RecordStatus]
)
SELECT 
    [Code],
    [Endereco_Eletronico],
    [Note],
    [IsPrimary],
    [BrokerId],
    [AccountId],
    [AccountName],
    
    [UserId] AS CreationUserId,
    [UserName] AS CreationUserName,

    [RecordStatus]
FROM [JaytechAppDB].[dbo].[Email];

-- Opcional: Verificar os dados inseridos
SELECT TOP (1000) 
    [Id],
    [Code],
    [Endereco_Eletronico],
    [Note],
    [IsPrimary],
    [BrokerId],
    [AccountId],
    [AccountName],
    -- Campos de auditoria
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
FROM [JaytechAppDB].[dbo].[Email_New];
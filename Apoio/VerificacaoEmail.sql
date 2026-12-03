
DECLARE @Id UNIQUEIDENTIFIER = 'D36AE06D-3A7F-471B-BFE6-0B3197DE20A7'; -- Ou INT, dependendo do tipo do seu campo
DECLARE @Id2 UNIQUEIDENTIFIER = '64105796-ff4e-49ca-86df-571bb50f1a65';
SELECT
    -- ================= USER =================
     u.[Id]
    ,u.[Code]
    ,u.[Name]
    ,u.[CPF]
    ,u.[AccessKey]
    ,u.[Password]
    ,u.[TypeCode]
    ,u.[TypeName]
    ,u.[ProfileCode]
    ,u.[ProfileName]
    ,u.[StatusCode]
    ,u.[StatusName]
    ,u.[LastAccess]
    ,u.[AccessCount]
    ,u.[Avatar]
    ,u.[Note]
    ,u.[BrokerId]
    ,u.[AccountId]
    ,u.[AccountName]
    ,u.[CreationDate]
    ,u.[CreationUserId]
    ,u.[CreationUserName]
    ,u.[ChangeDate]
    ,u.[ChangeUserId]
    ,u.[ChangeUserName]
    ,u.[ExclusionDate]
    ,u.[ExclusionUserId]
    ,u.[ExclusionUserName]
    ,u.[RecordStatus]

    -- ================= EMAIL =================
    ,e.[Id] AS EmailId
    ,e.[Endereco_Eletronico] AS EmailAddress
    ,e.[IsPrimary] AS EmailIsPrimary

    -- ================= PHONE =================
    ,p.[Id]  AS PhoneId
    ,p.[DDD] AS PhoneDDD
    ,p.[Telefone] AS PhoneNumber
    ,p.[IsPrimary] AS PhoneIsPrimary
    ,p.[IsWhatsApp] AS PhoneIsWhatsApp

    -- ================= ADDRESS =================
    ,a.[Id]  AS AddressId
    ,a.[Type] AS AddressType
    ,a.[Street]
    ,a.[Number]
    ,a.[Complement]
    ,a.[District]
    ,a.[City]
    ,a.[State]
    ,a.[Country]
    ,a.[ZipCode]
    ,a.[IsPrimary] AS AddressIsPrimary
    ,a.[EnderecoCompleto]

FROM [JAYTECHAPPDB].[DBO].[User] u

-- LEFT JOINS
LEFT JOIN [JAYTECHAPPDB].[DBO].[Email]   e ON e.[UserId] = u.[Id] AND e.[RecordStatus] = 1
LEFT JOIN [JAYTECHAPPDB].[DBO].[Phone]   p ON p.[UserId] = u.[Id] AND p.[RecordStatus] = 1
LEFT JOIN [JAYTECHAPPDB].[DBO].[Address] a ON a.[UserId] = u.[Id] AND a.[RecordStatus] = 1

WHERE u.[Id] = @Id;
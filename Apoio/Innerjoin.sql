SELECT
    -- USER
    u.Id              AS UserId,
    u.Code            AS UserCode,
    u.Name            AS UserName,
    u.CPF,
    u.AccessKey,
    u.TypeCode,
    u.TypeName,
    u.ProfileCode,
    u.ProfileName,
    u.StatusCode,
    u.StatusName,
    u.LastAccess,
    u.AccessCount,
    u.Avatar,
    u.Note            AS UserNote,
    u.RecordStatus    AS UserRecordStatus,

    u.AccountId       AS UserAccountId,
    u.AccountName     AS UserAccountName,

    u.CreationDate    AS UserCreationDate,
    u.CreationUserId  AS UserCreationUserId,
    u.CreationUserName AS UserCreationUserName,

    -- PHONE
    p.Id              AS PhoneId,
    p.Code            AS PhoneCode,
    p.DDD,
    p.Telefone,
    p.Note            AS PhoneNote,
    p.IsPrimary       AS PhoneIsPrimary,
    p.IsWhatsApp,
    p.RecordStatus    AS PhoneRecordStatus,

    -- EMAIL
    e.Id              AS EmailId,
    e.Code            AS EmailCode,
    e.Endereco_Eletronico,
    e.Note            AS EmailNote,
    e.IsPrimary       AS EmailIsPrimary,
    e.RecordStatus    AS EmailRecordStatus,

    -- ADDRESS
    a.Id              AS AddressId,
    a.Code            AS AddressCode,
    a.EnderecoCompleto,
    a.Type,
    a.Street,
    a.Number,
    a.Complement,
    a.District,
    a.City,
    a.State,
    a.Country,
    a.ZipCode,
    a.IsPrimary       AS AddressIsPrimary,
    a.RecordStatus    AS AddressRecordStatus

FROM [JaytechAppDB].[dbo].[User] u
LEFT JOIN [JaytechAppDB].[dbo].[Phone]   p ON p.CreationUserId = u.Id AND p.ExclusionDate IS NULL
LEFT JOIN [JaytechAppDB].[dbo].[Email]   e ON e.CreationUserId = u.Id AND e.ExclusionDate IS NULL
LEFT JOIN [JaytechAppDB].[dbo].[Address] a ON a.CreationUserId = u.Id AND a.ExclusionDate IS NULL

WHERE u.ExclusionDate IS NULL
ORDER BY u.CreationDate DESC;

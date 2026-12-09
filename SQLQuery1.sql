DECLARE @Email NVARCHAR(256) = 'mecanico@gmail.com';
DECLARE @UserId NVARCHAR(450);
DECLARE @RoleId NVARCHAR(450);

SELECT @UserId = Id
FROM AspNetUsers
WHERE Email = @Email;

SELECT @RoleId = Id
FROM AspNetRoles
WHERE Name = 'Operador/Mecânico';

IF @UserId IS NULL
    THROW 50001, 'Usuário não encontrado.', 1;

IF @RoleId IS NULL
    THROW 50002, 'Função Operador/Mecânico não encontrada.', 1;

IF NOT EXISTS (
    SELECT 1 FROM AspNetUserRoles
    WHERE UserId = @UserId AND RoleId = @RoleId
)
    INSERT INTO AspNetUserRoles (UserId, RoleId)
    VALUES (@UserId, @RoleId);
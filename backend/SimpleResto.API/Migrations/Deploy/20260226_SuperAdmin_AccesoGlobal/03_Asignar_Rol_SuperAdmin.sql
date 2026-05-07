SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @Usuario SYSNAME = 'admin';
DECLARE @IdUsuario INT;
DECLARE @IdRolSuper INT;

SELECT TOP 1 @IdUsuario = u.ID
FROM dbo.USUARIOS u
WHERE u.USUARIO = @Usuario
ORDER BY u.ID DESC;

SELECT TOP 1 @IdRolSuper = r.IdRol
FROM dbo.ROLES_SISTEMA r
WHERE r.Codigo = 'SUPERADMIN_SISTEMA'
  AND r.Activo = 1;

IF @IdUsuario IS NULL
BEGIN
    RAISERROR('No existe el usuario objetivo.', 16, 1);
    RETURN;
END

IF @IdRolSuper IS NULL
BEGIN
    RAISERROR('No existe rol activo SUPERADMIN_SISTEMA.', 16, 1);
    RETURN;
END

BEGIN TRY
    BEGIN TRAN;

    INSERT INTO dbo.USUARIOS_ROLES (IdUsuario, IdRol, IdEmpresa, IdSucursal, Activo)
    SELECT @IdUsuario, @IdRolSuper, NULL, NULL, 1
    WHERE NOT EXISTS (
        SELECT 1
        FROM dbo.USUARIOS_ROLES ur
        WHERE ur.IdUsuario = @IdUsuario
          AND ur.IdRol = @IdRolSuper
          AND ur.Activo = 1
    );

    COMMIT TRAN;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRAN;
    THROW;
END CATCH;

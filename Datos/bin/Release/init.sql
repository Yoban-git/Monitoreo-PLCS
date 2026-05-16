-- Plcs
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'plcs')
BEGIN
    CREATE TABLE [plcs] (
      [id] INT IDENTITY(1,1) PRIMARY KEY,
      [nombre] NVARCHAR(100) NOT NULL,
      [direccionip] NVARCHAR(45) UNIQUE NOT NULL,
      [descripcion] NVARCHAR(255),
      [n_registros] INT NOT NULL,
      [estado] NVARCHAR(50) DEFAULT 'Sin conexion',
      [created_at] datetime NULL,
	  [updated_at] datetime NULL,
    );
END
GO

--Configuraciones
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'configurations')
BEGIN
    CREATE TABLE [configurations] (
      [id] INT IDENTITY(1,1) PRIMARY KEY,
      [clave] NVARCHAR(100) UNIQUE NOT NULL,
      [valor] NVARCHAR(500) NOT NULL,
      [descripcion] NVARCHAR(255),
      [tipovalor] NVARCHAR(20) DEFAULT 'String',
      [created_at] DATETIME2(0) NOT NULL DEFAULT (GETDATE()),
      [updated_at] DATETIME2(0) NOT NULL DEFAULT (GETDATE())
    );
END
GO


--Lectuars
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'lecturas')
BEGIN
    CREATE TABLE [lecturas] (
      [id] BIGINT IDENTITY(1,1) PRIMARY KEY,
      [plcid] INT NOT NULL,
      [direccionregistro] INT NOT NULL,
      [valorentero] INT NOT NULL,
      [created_at] DATETIME2(0) NOT NULL DEFAULT (GETDATE()),
      CONSTRAINT [FK_Lecturas_Plc] FOREIGN KEY ([plcid]) REFERENCES [plcs] ([id])
    );
END
GO

IF NOT EXISTS (SELECT * FROM sys.types WHERE is_table_type = 1 AND name = 'TipoLecturasPLC')
BEGIN
    CREATE TYPE dbo.TipoLecturasPLC AS TABLE
    (
        PlcId             INT,
        DireccionRegistro INT,
        ValorEntero       INT
    );
END
GO

--Usuarios
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'users')
BEGIN
    CREATE TABLE [users] (
      [id] BIGINT IDENTITY(1,1) PRIMARY KEY,
      [name] NVARCHAR(255) NOT NULL,
      [email] NVARCHAR(255) UNIQUE NOT NULL,
      [email_verified_at] DATETIME,
      [password] NVARCHAR(255) NOT NULL,
      [remember_token] NVARCHAR(100),
      [created_at] DATETIME,
      [updated_at] DATETIME
    );
END
GO

--Roles
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'roles')
BEGIN
    CREATE TABLE [roles] (
      [id] BIGINT IDENTITY(1,1) PRIMARY KEY,
      [name] NVARCHAR(255) NOT NULL,
      [guard_name] NVARCHAR(255) NOT NULL,
      [created_at] DATETIME,
      [updated_at] DATETIME
    );
END
GO

--Relacion Usuarios-roles
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'model_has_roles')
BEGIN
    CREATE TABLE [model_has_roles] (
      [role_id] BIGINT NOT NULL,
      [model_type] NVARCHAR(255) NOT NULL,
      [model_id] BIGINT NOT NULL,
      PRIMARY KEY ([role_id], [model_id], [model_type]),
      CONSTRAINT [FK_model_has_roles_role] FOREIGN KEY ([role_id]) REFERENCES [roles] ([id]) ON DELETE CASCADE
    );
END
GO

---PROCEDIMIENTOS ALMECENADOS
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'p' AND name = 'sp_ListarPLCs')
BEGIN
    EXEC('CREATE PROCEDURE sp_ListarPLCs
        AS
        BEGIN
            SELECT id, direccionip, estado, n_registros
            FROM plcs
        END');
END
GO

--SP para guardar datos de un Plc
--IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'p' AND name = 'sp_GuardarDato')
--BEGIN
--    EXEC('CREATE PROCEDURE sp_GuardarDato
--            @plcid INT,
--            @direccionregistro INT,
--            @valorentero INT
--        AS
--        BEGIN
--            INSERT INTO lecturas (plcid, direccionregistro, valorentero)
--            VALUES (@plcid, @direccionregistro, @valorentero);
--        END
--    ');
--END
--GO
--Nuevo
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'p' AND name = 'sp_GuardarLecturas')
BEGIN
    EXEC('CREATE PROCEDURE sp_GuardarLecturas
            @Lecturas dbo.TipoLecturasPLC READONLY
        AS
        BEGIN
            INSERT INTO lecturas (plcid, direccionregistro, valorentero)
            SELECT PlcId, DireccionRegistro, ValorEntero
            FROM @Lecturas;
        END
    ')
END
GO


--SP para actualziar el campo de Estado
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'p' AND name = 'sp_ActualizarEstado')
BEGIN
    EXEC('CREATE PROCEDURE sp_ActualizarEstado
            @id INT,
            @estado NVARCHAR(50)
        AS
        BEGIN
            UPDATE plcs
            SET estado = @estado
            WHERE id = @id;
        END')
END
GO

--Configuraciones
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'p' AND name = 'sp_Configuraciones')
BEGIN
    EXEC('CREATE PROCEDURE sp_Configuraciones
        AS
        BEGIN
            SELECT id, clave, valor, tipoValor
            FROM configuraciones
        END')
END
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'p' AND name = 'sp_ValidarUsuarioCierre')
BEGIN
    EXEC('CREATE PROCEDURE dbo.sp_ValidarUsuarioCierre
            @UserInput NVARCHAR(255)
        AS
        BEGIN
            SET NOCOUNT ON;

            SELECT 
                u.id,
                u.name,
                u.email,
                u.password,
                r.name AS NombreRol
            FROM users u
            INNER JOIN model_has_roles mhr 
                ON mhr.model_id = u.id
               AND mhr.model_type = ''App\Models\User''
            INNER JOIN roles r 
                ON r.id = mhr.role_id
            WHERE u.email = @UserInput
               OR u.name  = @UserInput;
        END'
        )
END
GO
--CREATE PROCEDURE sp_ValidarUsuarioCierre
--    @UserInput NVARCHAR(255)
--AS
--BEGIN
--    SET NOCOUNT ON;

--    SELECT 
--        u.id,
--        u.name,
--        u.email,
--        u.password,
--        r.name AS NombreRol
--    FROM users u
--    INNER JOIN model_has_roles mhr ON mhr.model_id = u.id
--                                   AND mhr.model_type = 'App\Models\User'
--    INNER JOIN roles r ON r.id = mhr.role_id
--    WHERE u.email = @UserInput
--       OR u.name  = @UserInput
--END
--GO
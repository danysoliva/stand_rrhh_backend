/*
  Tabla genérica de auditoría / historial de cambios.
  - FechaHora: hora local de negocio (mismo criterio que el resto de tablas operativas).
  - TipoEntidad + IdEntidad: identifican el registro origen (quejas, vacaciones, constancia, etc.).
  - Detalle: JSON o texto libre según convenga por módulo.
*/
IF NOT EXISTS (
    SELECT 1
    FROM sys.tables t
    INNER JOIN sys.schemas s ON t.schema_id = s.schema_id
    WHERE s.name = N'rrhh_web' AND t.name = N'audit_log'
)
BEGIN
    CREATE TABLE [rrhh_web].[audit_log]
    (
        [Id]                BIGINT         NOT NULL IDENTITY(1, 1),
        [TipoEntidad]       VARCHAR(50)    NOT NULL,
        [IdEntidad]         BIGINT         NOT NULL,
        [FechaHora]         DATETIME2(3)   NOT NULL,
        [Accion]            VARCHAR(50)    NOT NULL,
        [IdUser]            INT            NULL,
        [EstadoAnteriorId]  INT            NULL,
        [EstadoNuevoId]     INT            NULL,
        [Detalle]           NVARCHAR(MAX)  NULL,
        CONSTRAINT [PK_rrhh_web_audit_log] PRIMARY KEY CLUSTERED ([Id] ASC)
    );

    CREATE NONCLUSTERED INDEX [IX_rrhh_web_audit_log_TipoEntidad_IdEntidad_FechaHora]
        ON [rrhh_web].[audit_log] ([TipoEntidad] ASC, [IdEntidad] ASC, [FechaHora] DESC);

    CREATE NONCLUSTERED INDEX [IX_rrhh_web_audit_log_IdUser_FechaHora]
        ON [rrhh_web].[audit_log] ([IdUser] ASC, [FechaHora] DESC)
        WHERE [IdUser] IS NOT NULL;
END
GO

/*
  Valores sugeridos para TipoEntidad (constantes en código):
    QUEJA_SUGERENCIA_DENUNCIA
    REQUEST_VACACIONES
    REQUEST_CONSTANCIA

  IdEntidad: Id de la tabla origen (int cabe en bigint).
*/

-- TC4: FA 2.1. No hay impresoras disponibles

SET XACT_ABORT ON;

BEGIN TRANSACTION;

DECLARE @ReservaId INT;

INSERT INTO dbo.ReservaImpresoras
    (FechaReserva, NombreCliente, ApellidosCliente,
     DireccionFacturacion, PrecioTotal, MetodoPago)
SELECT
    GETDATE(),
    N'Pedro',
    N'García López',
    N'Prueba TC4 (UIT-98)',
    SUM(PrecioReserva),
    1
FROM dbo.Impresora3Ds;

SET @ReservaId = SCOPE_IDENTITY();

INSERT INTO dbo.LineaReservas
    (Impresora3DId, ReservaImpresoraId,
     TiempoReserva, PrecioSubtotal)
SELECT
    Id,
    @ReservaId,
    0,
    PrecioReserva
FROM dbo.Impresora3Ds;

COMMIT TRANSACTION;
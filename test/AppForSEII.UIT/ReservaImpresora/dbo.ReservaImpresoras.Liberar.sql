-- Liberar las impresoras utilizadas en las pruebas de reserva

UPDATE dbo.ReservaImpresoras
SET FechaReserva = DATEADD(DAY, -7, GETDATE())
WHERE FechaReserva > DATEADD(DAY, -2, GETDATE())
AND (
    DireccionFacturacion IN (
        N'Calle Mayor 25, Albacete (UIT-98)',
        N'Calle Mayor 10 (UIT-98)',
        N'Prueba TC4 (UIT-98)'
    )
    OR (
        NombreCliente = N'Peter'
        AND ApellidosCliente = N'Jackson'
        AND DireccionFacturacion =
            N'Calle de la Universidad, 1, 13071 Ciudad Real, España'
        AND Id = 1
    )
);
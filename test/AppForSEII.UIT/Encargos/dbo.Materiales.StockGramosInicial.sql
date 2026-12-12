-- Deja el stock de los materiales como en SeedData (datos M del documento de casos de prueba).
-- Ejecutar antes de las pruebas funcionales de Encargar impresión de piezas 3D (UCEncargos_UIT).
UPDATE dbo.Materiales SET StockGramos = 10 WHERE Nombre = 'PLA Blanco';
UPDATE dbo.Materiales SET StockGramos = 50 WHERE Nombre = 'PETG Negro';
UPDATE dbo.Materiales SET StockGramos = 50 WHERE Nombre = 'ABS Rojo';

SELECT Id, Nombre, PrecioPorGramo, StockGramos FROM dbo.Materiales;

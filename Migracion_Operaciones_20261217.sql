/*
  Migración aditiva para el gasto de cierre financiado.
  No elimina ni modifica movimientos históricos. Ejecutar primero en
  GestionPrestamos_Test y validar antes de aplicar en producción.
*/
SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF COL_LENGTH('dbo.PrestamosCuotas', 'gastoCierrePagado') IS NULL
BEGIN
    ALTER TABLE dbo.PrestamosCuotas
        ADD gastoCierrePagado decimal(12,2) NOT NULL
        CONSTRAINT DF_PrestamosCuotas_gastoCierrePagado DEFAULT (0);
END;

IF COL_LENGTH('dbo.RecibosIngreso', 'totalGastoCierre') IS NULL
BEGIN
    ALTER TABLE dbo.RecibosIngreso
        ADD totalGastoCierre decimal(12,2) NOT NULL
        CONSTRAINT DF_RecibosIngreso_totalGastoCierre DEFAULT (0);
END;

IF COL_LENGTH('dbo.RecibosIngresoDetalle', 'gastoCierreAplicado') IS NULL
BEGIN
    ALTER TABLE dbo.RecibosIngresoDetalle
        ADD gastoCierreAplicado decimal(12,2) NOT NULL
        CONSTRAINT DF_RecibosIngresoDetalle_gastoCierreAplicado DEFAULT (0);
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_RenovacionesDetalle_PrestamoAnterior')
BEGIN
    CREATE UNIQUE INDEX UX_RenovacionesDetalle_PrestamoAnterior
        ON dbo.RenovacionesDetalle (idPrestamoAnterior);
END;

COMMIT;

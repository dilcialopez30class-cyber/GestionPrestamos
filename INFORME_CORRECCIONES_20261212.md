# Informe de correcciones — GestionPrestamos

**Fecha:** 12/12/2026 23:10 (hora local)
**Proyecto:** `C:\Users\Computer\Documents\GitHub\GestionPrestamos`
**Base de datos de producción:** `GestionPrestamos`
**Base de datos de pruebas:** `GestionPrestamos_Test` (copia restaurada de producción)
**Compilación final:** 0 errores, 0 advertencias
**Pruebas automatizadas:** 130 correctas, 0 fallidas

---

## 1. Resumen ejecutivo

Se corrigieron los 8 frentes críticos solicitados, trabajando directamente sobre el código y sobre la base de datos. No se eliminó ninguna tabla, columna, cuota, recibo ni historial financiero. Las operaciones que afectan varias tablas se ejecutan dentro de transacciones SQL con `COMMIT`/`ROLLBACK`.

La base de datos de producción solo recibió la migración planificada:

- `PrestamosCuotas.moraPeriodos INT NOT NULL DEFAULT 0`
- `Prestamo.seguroRepartido BIT NOT NULL DEFAULT 0`

También se recalcularon los balances y estados de las cuotas existentes con la fórmula financiera corregida. **No se borraron registros de producción.** Las pruebas financieras se ejecutaron exclusivamente contra `GestionPrestamos_Test`.

---

## 2. Los 8 puntos corregidos

### Punto 1 — Apertura de préstamo, mora y seguro

**Estado:** corregido y probado.

**Problema atendido:** la apertura no persistía correctamente el tipo/valor de mora ni la forma de aplicar el seguro; además no dejaba auditoría del usuario que creaba el préstamo.

**Cambios:**

- Se creó `PrestamoService.cs` para centralizar la creación del préstamo y sus cuotas dentro de una transacción.
- `FrmAperturaPrestamo` ahora captura y guarda:
  - tipo de mora (`Fijo`, `Porcentaje`, etc.),
  - valor de mora,
  - tipo de seguro,
  - indicador `seguroRepartido`,
  - usuario creador.
- El seguro se reparte por cuota cuando corresponde y se refleja en `PrestamosCuotas.seguro`.
- Se guarda `idUsuarioCreacion` en `Prestamo`.

**Archivos:** `PrestamoService.cs` (nuevo), `FrmAperturaPrestamo.cs`, `FrmAperturaPrestamo.Designer.cs`, `AmortizacionService.cs`, `script.sql`.

**Prueba:** `Test01_Apertura` y `Test19_Formularios`.

**Resultado:** 3 cuotas generadas, mora y seguro persistidos, `idUsuarioCreacion` correcto, `seguroRepartido` correcto, balance inicial igual a capital + interés + seguro.

---

### Punto 2 — Pagos parciales y pagos totales de cuota

**Estado:** corregido y probado.

**Problema atendido:** los pagos parciales no siempre descontaban el balance real ni dejaban trazabilidad correcta; existía riesgo de alterar cuotas ya pagadas o de generar descuadres.

**Cambios:**

- Se creó `FinanzasService.cs` con una única regla de saldo:

  `balance = (capital - capitalPagado) + (interés - interésPagado) + (seguro - seguroPagado) + (moraAcumulada - moraPagada)`

- El pago normal aplica el monto en este orden: seguro, mora, interés y capital, cuota por cuota, hasta agotar el monto.
- Cada aplicación actualiza `RecibosIngreso` y `RecibosIngresoDetalle` con el usuario de la sesión.
- No se eliminan cuotas ni se crean cuotas nuevas para un pago normal.
- El estado de la cuota se recalcula automáticamente: `Pendiente`, `Parcial`, `Vencida` o `Pagada`.

**Archivos:** `FinanzasService.cs` (nuevo), `FormRecibosIngreso.cs`, `FormRecibosIngreso.Designer.cs`, `Sesion.cs`.

**Pruebas:** `Test02_PagoParcial` y `Test03_PagoTotalCuota`.

**Resultado:** pago parcial de 100 sobre cuota de 355: seguro 10, interés 45, capital 45, balance 255, estado `Parcial`; pago total: cuota `Pagada`, balance 0, las demás cuotas intactas.

---

### Punto 3 — Historial vencido y mora sin duplicación

**Estado:** corregido y probado.

**Problema atendido:** la mora se generaba al abrir el historial de pagos, lo que duplicaba deuda y ensuciaba el historial. Además, el cálculo no recordaba cuántos períodos de mora ya se habían cobrado.

**Cambios:**

- Se eliminó la generación automática de mora desde `CargarCuotas` y desde `FrmMenuPrincipal.GenerarMoraAlInicio`.
- La mora solo se genera dentro de una operación financiera real: pago normal, pago solo de mora, abono a capital o renovación.
- Se agregó `PrestamosCuotas.moraPeriodos` para recordar los períodos ya aplicados.
- `AmortizacionService.GenerarMoraPendiente` calcula los períodos vencidos y aplica únicamente los que faltan.
- La cuadrícula muestra el estado con un `CASE` calculado y no escribe en la base de datos al cargar.
- Las cuotas vencidas, parciales, pagadas y canceladas se conservan; nunca se eliminan.

**Archivos:** `AmortizacionService.cs`, `FinanzasService.cs`, `FormRecibosIngreso.cs`, `FrmMenuPrincipal.cs`, `script.sql`.

**Pruebas:** `Test04_HistorialVencido` y `Test05_PagoSoloMoraYPersistencia`.

**Resultado:** con 40 días de atraso y período de 30 días, la mora es 2 × 10 = 20; una segunda ejecución no duplica ni la mora ni `moraPeriodos`. El pago solo de mora conserva la mora acumulada y descuenta únicamente la mora pagada.

---

### Punto 4 — Abonos a capital en sus dos modalidades

**Estado:** corregido y probado.

**Problema atendido:** los abonos podían tocar cuotas vencidas o parciales, o eliminar cuotas, perdiendo historial. No estaban claramente separadas las modalidades “reducir cuota” y “reducir plazo”.

**Cambios:**

- `AplicarAbonoCapital` solo considera cuotas estrictamente futuras: estado `Pendiente`, fecha de pago mayor o igual a hoy y todos los componentes pagados en cero.
- Nunca modifica cuotas vencidas, parciales, pagadas ni canceladas.
- Si existe mora pendiente, el abono se rechaza con un mensaje claro.
- El monto no puede superar el capital pendiente ni el capital de las cuotas futuras elegibles.
- **Reducir cuota:** mantiene la cantidad de cuotas y recalcula el valor de cada una.
- **Reducir plazo:** recalcula el número de cuotas necesarias y marca las sobrantes como `Cancelada` con balance 0. **No se usa `DELETE`.**
- Cada abono genera un recibo y su detalle.

**Archivos:** `FinanzasService.cs`, `AmortizacionService.cs`, `FormRecibosIngreso.cs`.

**Pruebas:** `Test06_AbonoReduceCuotaNoTocaParcial`, `Test07_AbonoRechazadoConMoraPendiente`, `Test08_AbonoReducePlazo`.

**Resultado:** una cuota parcial conserva estado, balance y valores pagados; un abono con mora pendiente se rechaza sin generar recibo; en “reducir plazo” se conservan las 6 filas y las sobrantes quedan `Cancelada`.

---

### Punto 5 — Renovación de préstamos

**Estado:** corregido y probado.

**Problema atendido:** la renovación permitía mezclar préstamos de otros clientes, no validaba el descuento ni el monto, y podía dejar saldos pendientes en préstamos cerrados. Tampoco copiaba correctamente la configuración de mora/seguro.

**Cambios:**

- Se creó `RenovacionService.cs` con toda la operación en una sola transacción.
- Se valida que todos los préstamos pertenezcan al mismo cliente.
- Se rechazan préstamos ya cerrados (`Renovado`, `Cancelado`, `Saldado`).
- Se agregó el campo de descuento en el formulario.
- Se valida:
  - descuento no negativo,
  - descuento no mayor al saldo total,
  - nuevo monto mayor o igual al saldo neto,
  - desembolso final no negativo.
- Se copian al nuevo préstamo: tasa, plazo, tipo de amortización, mora, seguro, `seguroRepartido`, gasto de cierre, días y usuario.
- Las cuotas pendientes del préstamo anterior se marcan `Cancelada`; las pagadas se conservan.
- El préstamo anterior queda `Renovado` con `capitalPendiente = 0`.
- Se registra `Renovaciones`, `RenovacionesDetalle` y el recibo de renovación con auditoría.

**Archivos:** `RenovacionService.cs` (nuevo), `FormRenovacionPrestamo.cs`, `FormRenovacionPrestamo.Designer.cs`, `PrestamoService.cs`.

**Pruebas:** `Test11_RenovacionRechazos` y `Test12_RenovacionExitosa`.

**Resultado:** se rechazan préstamo de otro cliente, monto menor al saldo y descuento mayor al saldo. Renovación exitosa de 2 préstamos por 1.500 con descuento de 100: total cancelado 1.400, desembolso 100, nuevo préstamo activo, anteriores `Renovado`, 2 detalles y descuento repartido.

---

### Punto 6 — Saldado, balance real y rechazo de sobrepago

**Estado:** corregido y probado.

**Problema atendido:** el estado del préstamo no cambiaba a `Saldado` de forma confiable y se permitían montos superiores a la deuda.

**Cambios:**

- `FinanzasService.ObtenerPendienteTotal` calcula el pendiente real de todos los conceptos, excluyendo cuotas `Cancelada` y el gasto de cierre.
- `ActualizarEstadoPrestamo` recalcula el capital pendiente y cambia a `Saldado` cuando no queda pendiente.
- Un pago mayor al total adeudado se rechaza antes de escribir, con mensaje que indica el monto máximo.
- El sobrepago no genera recibo ni modifica cuotas.

**Archivos:** `FinanzasService.cs`.

**Pruebas:** `Test09_Saldado` y `Test10_SobrePagoRechazado`.

**Resultado:** préstamo de 1.000 pagado en su totalidad queda `Saldado`, capital pendiente 0 y balance 0. Un pago de pendiente + 1 se rechaza sin cambios ni recibo.

---

### Punto 7 — Impresión 80 mm/A4, PDF, correo y compartir

**Estado:** implementado y probado en su generación; la impresión física y los diálogos requieren interacción manual.

**Cambios:**

- Se agregaron los botones **Imprimir 80 mm**, **Imprimir A4**, **Guardar PDF**, **Enviar por correo** y **Compartir / guardar copia** en `FormConsultaRecibos`.
- Se creó `ReciboDocumento.cs` con:
  - carga de datos del recibo,
  - construcción de líneas para 80 mm y A4,
  - vista previa con `PrintDocument` y `PrintPreviewDialog`,
  - generador de PDF 1.4 sin dependencias externas,
  - envío por SMTP con adjunto PDF,
  - guardado de PDF y copia del texto al portapapeles para compartir.
- El correo valida la dirección y muestra un error claro si no hay configuración SMTP.
- **No hay credenciales hardcodeadas.** La configuración se toma de variables de entorno `GP_*` o de `App.config`; la contraseña solo se lee de `GP_SMTPPASSWORD`.
- Se agregó la referencia `Microsoft.VisualBasic` para el cuadro de entrada del correo.

**Archivos:** `ReciboDocumento.cs` (nuevo), `FormConsultaRecibos.cs`, `FormConsultaRecibos.Designer.cs`, `App.config`, `GestionPrestamos.csproj`.

**Pruebas:** `Test13_Recibo80yA4`, `Test14_Pdf`, `Test15_CorreoInvalidoYValido`, `Test16_CompartirGuardar`.

**Resultado:** se generan 25 líneas para 80 mm y 26 para A4; los PDF tienen cabecera `%PDF-1.4`, objeto `/Type /Page` y cierre `%%EOF`; un correo sin `@` se rechaza; un SMTP local de prueba recibe el mensaje con adjunto; sin configuración SMTP se informa claramente; el PDF de compartir se guarda y el texto se copia al portapapeles.

---

### Punto 8 — Login, usuarios y auditoría

**Estado:** corregido y probado.

**Problema atendido:** la autenticación estaba acoplada al formulario y no se probaba; los módulos no siempre registraban el usuario real.

**Cambios:**

- Se creó `AutenticacionService.cs` con autenticación verificable:
  - valida usuario activo,
  - verifica contraseña PBKDF2,
  - acepta y migra contraseñas heredadas en texto plano en el primer login correcto,
  - devuelve id, nombre y rol.
- Se creó `Sesion.cs` para mantener el usuario autenticado.
- `FrmLogin` usa el servicio, llena `Sesion` y la cierra al salir.
- Los módulos usan `Sesion.IdUsuarioActual` para auditoría.
- Se registran `idUsuarioCreacion`, `idUsuarioModificacion`, `RecibosIngreso.idUsuario` y `Renovaciones.idUsuario`.

**Archivos:** `AutenticacionService.cs` (nuevo), `Sesion.cs` (nuevo), `FrmLogin.cs`, `FrmMenuPrincipal.cs`, `FrmClientes.cs`, `PrestamoService.cs`, `FinanzasService.cs`, `RenovacionService.cs`.

**Pruebas:** `Test17_LoginUsuarioDelModulo` y `Test18_AuditoriaUsuario`.

**Resultado:** login PBKDF2 correcto, contraseña incorrecta rechazada, usuario inactivo rechazado, contraseña heredada aceptada y migrada a PBKDF2, login posterior correcto; auditoría presente en préstamos, recibos, renovaciones y clientes.

---

## 3. Pruebas ejecutadas

Se creó el arnés `Tests\GestionPrestamos.Tests.exe`, que se ejecuta **siempre** contra `GestionPrestamos_Test`.

**Resultado final:** **130 correctas, 0 fallidas.**

Cobertura por prueba:

| Prueba | Qué valida |
|---|---|
| Test01 | Apertura, cuotas, mora, seguro, auditoría, balance |
| Test02 | Pago parcial, aplicación por concepto, recibo y detalle |
| Test03 | Pago total de cuota, estado `Pagada`, cuotas restantes |
| Test04 | Historial vencido, mora por períodos, no duplicación |
| Test05 | Pago solo de mora y persistencia |
| Test06 | Abono “reducir cuota” sin tocar cuotas parciales |
| Test07 | Abono rechazado con mora pendiente |
| Test08 | Abono “reducir plazo” sin `DELETE`, cuotas `Cancelada` |
| Test09 | Préstamo `Saldado`, capital y balance en cero |
| Test10 | Sobrepago rechazado sin cambios |
| Test11 | Renovación: otro cliente, monto insuficiente, descuento excesivo |
| Test12 | Renovación exitosa, descuento, cierre, auditoría, copia de mora/seguro |
| Test13 | Formatos 80 mm y A4, suma del detalle |
| Test14 | PDF 80 mm y A4, estructura válida |
| Test15 | Correo inválido, SMTP local, falta de configuración |
| Test16 | PDF para compartir y texto en portapapeles |
| Test17 | Login PBKDF2, inactivo, migración de texto plano |
| Test18 | Auditoría en préstamos, recibos, renovaciones y clientes |
| Test19 | Construcción de 12 formularios del sistema |

Además se ejecutó la aplicación real: el proceso inició, se mantuvo vivo mostrando el login y cerró con código 0.

**Log completo:** `ResultadoPruebas_20261212.txt`
**Log de compilación:** `BuildFinal.log`

---

## 4. Archivos modificados y nuevos

### Nuevos

- `Sesion.cs`
- `FinanzasService.cs`
- `PrestamoService.cs`
- `RenovacionService.cs`
- `ReciboDocumento.cs`
- `AutenticacionService.cs`
- `Tests\GestionPrestamos.Tests.csproj`
- `Tests\Program.cs`
- `Tests\App.config`

### Modificados

- `AmortizacionService.cs`
- `App.config`
- `FormConsultaRecibos.cs`
- `FormConsultaRecibos.Designer.cs`
- `FormRecibosIngreso.cs`
- `FormRenovacionPrestamo.cs`
- `FormRenovacionPrestamo.Designer.cs`
- `FrmAperturaPrestamo.cs`
- `FrmAperturaPrestamo.Designer.cs`
- `FrmClientes.cs`
- `FrmLogin.cs`
- `FrmMenuPrincipal.cs`
- `GestionPrestamos.csproj`
- `script.sql`

No se modificó el diseño visual salvo los controles indispensables: campos de mora/seguro en apertura, campo de descuento en renovación y botones de impresión/PDF/correo/compartir.

---

## 5. Base de datos

### Producción (`GestionPrestamos`)

- Se agregaron las dos columnas planificadas.
- Se recalcularon balances y estados de las cuotas existentes.
- No se eliminaron tablas, columnas, cuotas, recibos ni historial.
- Estado verificado: 2 préstamos, 1 cuota, 1 recibo, 1 usuario, 2 clientes, balance total 2.850,00.

### Pruebas (`GestionPrestamos_Test`)

- Copia restaurada de producción.
- Allí se crean y limpian clientes/usuarios/préstamos de prueba con prefijo `QA-`.
- Los datos de prueba no se escriben en producción.

### Script

- `script.sql` incluye `moraPeriodos` y `seguroRepartido` con sus valores por defecto.

---

## 6. Compilación final

```text
GestionPrestamos -> bin\Debug\GestionPrestamos.exe
0 Advertencia(s)
0 Errores
```

Se mantiene:

- .NET Framework 4.7.2
- WinForms
- separación `.cs` / `.Designer.cs`
- `Microsoft.Data.SqlClient`
- dependencias existentes

---

## 7. Requisitos no implementados o con alcance limitado

1. **Envío real de correo con un proveedor externo:** implementado por SMTP configurable, pero no se envió a un proveedor real porque no se proporcionaron credenciales. Se probó con un servidor SMTP local que recibió el mensaje y el adjunto. Para usarlo en producción hay que definir `SmtpHost`, `SmtpFrom`, `SmtpPort`, `SmtpEnableSsl`, `SmtpUser` y `GP_SMTPPASSWORD`.
2. **Impresión física en impresora térmica de 80 mm:** no hay impresora física en el entorno de pruebas. Se validaron el contenido, la vista previa y el PDF con formato de 80 mm; la impresión final depende del controlador instalado.
3. **Envío directo a WhatsApp:** no se implementó un envío automático a WhatsApp. El botón “Compartir / guardar copia” guarda el PDF y copia el texto del recibo al portapapeles, indicando expresamente que el envío a WhatsApp es manual. Esto evita depender de APIs no configuradas o credenciales inexistentes.
4. **Pruebas de clic manual en todos los formularios:** se validó la construcción de los 12 formularios, la lógica financiera completa, la generación de documentos y el arranque real de la aplicación. Los diálogos interactivos de vista previa, guardado y correo requieren interacción humana y no se automatizaron.

---

## 8. Entregables

- Código corregido en `C:\Users\Computer\Documents\GitHub\GestionPrestamos`.
- Arnés de pruebas en `Tests\`.
- Log de pruebas: `ResultadoPruebas_20261212.txt`.
- Log de compilación: `BuildFinal.log`.
- Respaldo previo intacto: `C:\Users\Computer\Documents\GitHub\GestionPrestamos_Backup_20261212_224420.zip`.
- Nuevo ZIP de entrega: `C:\Users\Computer\Documents\GitHub\GestionPrestamos_Corregido_20261212_231122.zip` (no sobrescribe el respaldo anterior).

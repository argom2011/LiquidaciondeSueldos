---

# 📘 Liquidación de Sueldos – README

## 🧾 Descripción General

Este proyecto implementa un **sistema de Liquidación de Sueldos** desarrollado en **ASP.NET Core MVC**, orientado a la gestión de empleados, novedades, liquidaciones mensuales y visualización de 
recibos de sueldo.

El cálculo de las liquidaciones se realiza **en base de datos mediante Stored Procedures**, garantizando:

* Consistencia transaccional
* Mejor performance
* Menor acoplamiento en la capa API/MVC

La aplicación permite:

* Generar liquidaciones por período
* Consultar recibos de sueldo
* Visualizar el detalle de haberes y descuentos por empleado

---

## 🏗️ Arquitectura

* **Frontend**: ASP.NET Core MVC (Razor Views)
* **Backend**: Controllers MVC + EF Core
* **Base de Datos**: SQL Server
* **Cálculo de liquidaciones**: Stored Procedure (`SP_GenerarLiquidacion`)
* **ORM**: Entity Framework Core
* **Patrón**: MVC + ViewModels

---

## 🗂️ Estructura del Proyecto

```
/Controllers
   RecibosMvcController.cs

/Models
   Empleado.cs
   Liquidacion.cs
   LiquidacionDetalle.cs
   ReciboViewModel.cs

/Data
   LiquidacionesContext.cs

/Views
   /RecibosMvc
      Index.cshtml
      Ver.cshtml

/Scripts
   01_Tablas.sql
   02_DatosIniciales.sql
   03_StoredProcedures.sql
```

---

## 🛠️ Scripts de Base de Datos

En la carpeta **/Scripts** se encuentran los scripts necesarios para dejar la base de datos operativa desde cero.

### 🔹 Orden de Ejecución (OBLIGATORIO)

Ejecutar los scripts **en este orden** sobre SQL Server:

### 1️⃣ Creación de Tablas

📄 `01_Tablas.sql`

Crea las tablas principales del sistema:

* `Empleados`
* `ConceptosHaberes`
* `ReglasCalculo`
* `Novedades`
* `Liquidaciones`
* `LiquidacionDetalle`

Incluye:

* Claves primarias
* Claves foráneas
* Tipos de datos alineados al modelo EF

---

### 2️⃣ Datos Iniciales

📄 `02_DatosIniciales.sql`

Carga información base necesaria para operar el sistema:

* Conceptos de haberes y descuentos
* Reglas de cálculo
* Datos de prueba (opcional)

⚠️ **Sin estos datos la liquidación no puede generarse.**

---

### 3️⃣ Stored Procedures

📄 `03_StoredProcedures.sql`

Contiene el procedimiento principal del sistema:

#### `SP_GenerarLiquidacion`

Responsabilidades:

* Generar el encabezado de liquidación
* Calcular haberes y descuentos por empleado
* Insertar el detalle de conceptos
* Actualizar totales y neto a cobrar
* Manejar transacciones (`BEGIN TRAN / COMMIT / ROLLBACK`)

Este SP es invocado desde la aplicación o puede ejecutarse de forma automática (ETL / Job SQL).

---

## ▶️ Ejecución del Proyecto

1. Crear la base de datos en SQL Server
2. Ejecutar los scripts en el orden indicado
3. Configurar el `DefaultConnection` en `appsettings.json`
4. Ejecutar la aplicación desde Visual Studio
5. Acceder al módulo **Recibos y Reportes**

---

## 📌 Consideraciones Técnicas

* Las liquidaciones **no se recalculan** automáticamente si cambian novedades
* El cálculo está centralizado en SQL para evitar inconsistencias
* El sistema está preparado para:

  * Automatización mensual
  * Ejecución por lote
  * Escalabilidad

---

## 👤 Autor

Proyecto desarrollado como ejercicio práctico de **Liquidación de Sueldos**, siguiendo buenas prácticas de arquitectura, transacciones y separación de responsabilidades.



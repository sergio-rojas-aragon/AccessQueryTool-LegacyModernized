# AccessQueryTool-LegacyModernized

AccessQueryTool-LegacyModernized es una herramienta creada originalmente para una empresa que necesitaba consultar bases de datos Access (`*.mdb`) y visualizar sus datos rápidamente. 
En ese momento no existían herramientas sencillas para ejecutar consultas SQL sobre archivos Access protegidos, por lo que esta aplicación se desarrolló para facilitar el análisis y el trabajo operativo.

Este repositorio contiene dos versiones:

* version legacy que modifique para no mostrar datos de la empresa para cual realice la aplicacion.
* Version modernizada en C# y .NET 8, que actualiza la funcionalidad original manteniendo su esencia.


# Objetivo del Proyecto

El objetivo principal de esta herramienta es permitir:

* Abrir y leer archivos Access `*.mdb` y con el nuevo tambien soporta `*.accdb`.
* Acceder a bases de datos Access protegidas con contraseña.
* Ejecutar consultas SQL directamente sobre archivos Access 2000 y 2003.
* Visualizar los resultados mediante un DataGridView.
* Contar con un entorno simple para análisis de datos legacy.

# Tecnologías Utilizadas

## Versión Original (Legacy)

* Visual Basic .NET
* .NET Framework 3.5
* Windows Forms
* OLEDB 4.0

## Versión Modernizada

* C#
* .NET 8.0
* Windows Forms (.NET 8)
* OLEDB 12.0


# Archivos de Base de Datos Incluidos

El repositorio incluye bases MDB de prueba:

* Access 2000 *.mdb
* Access 2006 `*.accdb` Northwind

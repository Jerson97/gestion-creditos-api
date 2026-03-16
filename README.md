# Gestión de Créditos API

Este proyecto es una **API REST desarrollada en .NET** para gestionar clientes y créditos financieros.
Permite registrar préstamos, calcular la cuota mensual y generar la tabla de amortización de un crédito.

La idea del proyecto fue practicar el desarrollo de APIs con .NET, el uso de Dapper y la implementación de una lógica financiera básica.

## Tecnologías utilizadas

* .NET Web API
* C#
* SQL Server
* Dapper
* Stored Procedures

## Funcionalidades

Actualmente la API permite:

* Registrar clientes
* Registrar créditos
* Calcular la cuota mensual de un crédito
* Generar la tabla de amortización
* Consultar créditos por cliente
* Obtener el detalle de un crédito

## Estructura del proyecto

El proyecto está organizado en capas para separar responsabilidades:

* **Controllers:** exponen los endpoints de la API
* **Services:** contienen la lógica de negocio
* **Repositories:** acceso a datos usando Dapper
* **Base de datos:** SQL Server con stored procedures

## Endpoints principales

### Clientes

POST /api/clientes
GET /api/clientes
GET /api/clientes/{id}

### Créditos

POST /api/creditos
GET /api/creditos
GET /api/creditos/{codigoCredito}
GET /api/creditos/cliente/{clienteId}
GET /api/creditos/{codigoCredito}/amortizacion

## Cálculo de la cuota

La cuota mensual se calcula usando la fórmula de anualidad para préstamos:

Cuota = Monto * (tasa / (1 - (1 + tasa)^(-meses)))

A partir de esta cuota se genera la tabla de amortización, donde cada mes se calcula:

* interés del periodo
* amortización del capital
* saldo restante del préstamo

## Objetivo

Este proyecto fue desarrollado como práctica para reforzar conocimientos en:

* desarrollo de APIs con .NET
* arquitectura por capas
* acceso a datos con Dapper
* lógica financiera básica (cuota y amortización)


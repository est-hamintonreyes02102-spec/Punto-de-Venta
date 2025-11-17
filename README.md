# Sistema de Punto de Venta (POS) para Tienda de Electrónica y Electrodomésticos

Este es un sistema de Punto de Venta (POS) completo desarrollado en C# con .NET 7, Windows Presentation Foundation (WPF) y una base de datos SQL Server. El sistema está diseñado para gestionar el inventario, las ventas, los clientes y los proveedores de una tienda de electrónica y electrodomésticos.

## Tecnologías Utilizadas

*   **Backend y Lógica de Negocio:** C# con .NET 7
*   **Interfaz de Usuario (UI):** Windows Presentation Foundation (WPF)
*   **Base de Datos:** SQL Server
*   **ORM:** Entity Framework Core
*   **Arquitectura:** Arquitectura Limpia (Clean Architecture) con el patrón Repository

## Estructura del Proyecto

El proyecto sigue los principios de la Arquitectura Limpia para separar las responsabilidades y promover un código mantenible y escalable. La solución está dividida en cuatro proyectos principales:

### `POS.Core`

Este proyecto es el núcleo de la aplicación. Contiene las entidades del dominio y la lógica de negocio central que es independiente de cualquier otra capa.

*   **`Entities`**: Contiene las clases POCO (Plain Old CLR Object) que representan los objetos del dominio, como `Product`, `Sale`, `Customer`, etc.

### `POS.Application`

Esta capa contiene la lógica de la aplicación. Define las interfaces que son implementadas por las capas externas (como la de infraestructura) y coordina las entidades del dominio para realizar las tareas de negocio.

*   **`Interfaces/Repositories`**: Contiene las interfaces para los repositorios de datos (por ejemplo, `IProductRepository`), que definen los contratos para las operaciones de acceso a datos.

### `POS.Infrastructure`

Esta capa contiene las implementaciones de las interfaces definidas en la capa de aplicación. Se encarga de los detalles técnicos, como el acceso a la base de datos, la comunicación con servicios externos, etc.

*   **`Persistence/Contexts`**: Contiene la implementación del `DbContext` de Entity Framework Core, que gestiona la conexión a la base de datos y el mapeo de las entidades.
*   **`Repositories`**: (Aún no implementado) Contendrá las implementaciones concretas de las interfaces de repositorio.

### `POS.Presentation`

Esta es la capa de la interfaz de usuario. En este caso, es una aplicación de escritorio desarrollada con WPF. Es responsable de presentar los datos al usuario y de capturar sus interacciones.

## Script de la Base de Datos

El script SQL para crear la estructura inicial de la base de datos se encuentra en el archivo `initial_schema.sql` en la raíz del proyecto.


# 🏧 ATM Console

Aplicación de cajero automático desarrollada con **C# y .NET 8**, utilizando Spectre.Console para construir una experiencia interactiva desde la terminal.

Este proyecto tiene como objetivo demostrar la aplicación de programación orientada a objetos, principios SOLID, patrones de diseño, inyección de dependencias y persistencia de información mediante archivos JSON.

---

## 🚀 Características principales

- 🔐 **Autenticación:** acceso mediante NIP con un máximo de 3 intentos.
- 💰 **Consulta de saldo:** visualización del saldo disponible.
- 💵 **Depósitos:** registro de depósitos y actualización del saldo.
- 🏧 **Retiros:** validación de saldo, límite diario y disponibilidad de efectivo.
- 💳 **Dispensador de billetes:** cálculo de combinaciones según las denominaciones disponibles.
- 📋 **Historial de movimientos:** consulta de depósitos y retiros.
- 🧾 **Comprobantes:** generación de comprobantes por operación.
- 🔑 **Cambio de NIP:** actualización de credenciales.
- 📁 **Persistencia JSON:** almacenamiento de movimientos y configuración de seguridad.
- 🎨 **Interfaz interactiva:** menús, tablas, paneles y mensajes mediante Spectre.Console.

---

## 🛠️ Tecnologías utilizadas

| Tecnología | Uso |
|---|---|
| C# | Lenguaje de programación |
| .NET 8 | Plataforma de desarrollo |
| Spectre.Console | Interfaz interactiva de consola |
| Microsoft.Extensions.DependencyInjection | Inyección de dependencias |
| System.Text.Json | Serialización y persistencia JSON |
| PBKDF2 / SHA-256 | Protección del NIP |

---

## 🏗️ Arquitectura del proyecto

El proyecto está organizado por capas para separar responsabilidades y facilitar su mantenimiento y evolución.

```text
ATMConsole/
│
├── Domain/
│   ├── Models/
│   │   ├── Cuenta.cs
│   │   ├── Movimiento.cs
│   │   ├── Billete.cs
│   │   └── ConfiguracionSeguridad.cs
│   │
│   └── Enums/
│       └── TipoMovimiento.cs
│
├── Application/
│   ├── Interfaces/
│   ├── Services/
│   │   ├── CajeroService.cs
│   │   ├── AutenticacionService.cs
│   │   └── MovimientoService.cs
│   │
│   └── Strategies/
│       └── DispensadorEfectivoStrategy.cs
│
├── Infrastructure/
│   ├── Persistence/
│   │   ├── JsonMovimientoRepository.cs
│   │   └── JsonConfiguracionSeguridadRepository.cs
│   │
│   └── Security/
│       └── PasswordHasher.cs
│
├── Presentation/
│   ├── Menus/
│   │   └── MenuPrincipal.cs
│   │
│   ├── Screens/
│   │   ├── PantallaLogin.cs
│   │   ├── PantallaCuenta.cs
│   │   ├── PantallaMovimientos.cs
│   │   └── PantallaComprobante.cs
│   │
│   └── Helpers/
│       └── ConsolaHelper.cs
│
└── Program.cs
```

### Responsabilidades de las capas

- **Domain:** contiene las entidades y modelos principales del negocio.
- **Application:** implementa los servicios, contratos y reglas de aplicación.
- **Infrastructure:** administra la persistencia de datos y los mecanismos de seguridad.
- **Presentation:** controla la interacción con el usuario y la presentación de información.

---

## 🧩 Principios y patrones aplicados

### Principios SOLID

- **SRP:** cada clase tiene una responsabilidad específica.
- **OCP:** permite extender funcionalidades mediante abstracciones.
- **DIP:** los servicios dependen de interfaces y no de implementaciones concretas.

### Patrones de diseño

- **Repository:** abstrae el acceso a los archivos JSON.
- **Strategy:** encapsula la lógica para calcular la combinación de billetes.
- **Dependency Injection:** permite resolver y administrar las dependencias de la aplicación.

---

## ⚙️ Configuración e instalación

### Requisitos previos

- .NET 8 SDK.
- Visual Studio 2022, Visual Studio Code o cualquier editor compatible.
- Terminal compatible con UTF-8.

### 1. Clonar el repositorio

```bash
git clone https://github.com/USUARIO/ATMConsole.git
```

### 2. Acceder al proyecto

```bash
cd ATMConsole
```

### 3. Restaurar dependencias

```bash
dotnet restore
```

### 4. Ejecutar la aplicación

```bash
dotnet run
```

---

## 🔐 Credenciales iniciales

La primera ejecución genera automáticamente la configuración de seguridad.

| Parámetro | Valor |
|---|---|
| NIP inicial | `1234` |
| Cuenta | `**** **** **** 4521` |
| Titular | CLIENTE DEMOSTRACIÓN |
| Saldo inicial | $5,000.00 MXN |
| Límite diario de retiro | $6,000.00 MXN |

**Importante:** el NIP se almacena mediante un hash derivado con PBKDF2 y una sal aleatoria. No se guarda en texto plano.

---

## 📂 Persistencia de información

La aplicación utiliza archivos JSON para almacenar información localmente.

```text
Data/
├── movimientos.json
└── seguridad.json
```

Los archivos se generan en el directorio de ejecución de la aplicación.

- `movimientos.json`: almacena el historial de operaciones.
- `seguridad.json`: almacena la sal y el hash del NIP.

---

## 🎯 Objetivo educativo

Este proyecto forma parte de las actividades prácticas de **Café Virtual**, una comunidad enfocada en el aprendizaje y desarrollo de software.

Su propósito es demostrar cómo construir una aplicación funcional utilizando buenas prácticas de programación, separación de responsabilidades y patrones de diseño con tecnologías .NET.

---

## 🔮 Posibles mejoras

- Integración con SQL Server.
- Persistencia del inventario de billetes.
- Implementación de pruebas unitarias.
- Manejo transaccional de operaciones.
- Soporte para múltiples cuentas.
- Registro de auditoría.
- Implementación de diferentes estrategias de dispensación.

---

## ☕ Café Virtual

**Aprende, desarrolla y comparte conocimiento.**

Comunidad de desarrollo de software enfocada en C#, .NET, SQL Server, JavaScript, Azure y tecnologías relacionadas.

💻 ¡El conocimiento crece cuando se comparte!

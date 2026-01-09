# Servicio SOA - Documentación para Generación de Cliente Angular

## 📋 Descripción General

Este proyecto es un **Servicio Web orientado a servicios (SOA)** construido con **.NET 10** utilizando **CoreWCF** (SOAP) y **Entity Framework Core** con **PostgreSQL**. Expone servicios SOAP para la gestión de productos y tipos de productos.

El presente documento proporciona la información necesaria para que un agente de IA genere automáticamente un cliente Angular que consuma estos servicios.

---

## 🏗️ Arquitectura del Backend

### Stack Tecnológico
- **Framework**: .NET 10 (ASP.NET Core)
- **Arquitectura de Servicios**: CoreWCF (Windows Communication Foundation moderno)
- **Protocolo**: SOAP/HTTP
- **Base de Datos**: PostgreSQL
- **ORM**: Entity Framework Core 10.0.1
- **Control de Acceso**: CORS habilitado

### Configuración CORS
```csharp
AllowAnyOrigin()
AllowAnyHeader()
AllowAnyMethod()
```
El backend acepta peticiones desde cualquier origen (recomendado configurar en producción).

---

## 📊 Modelos de Datos

### 1. Cliente
```csharp
public class Cliente
{
    public int Id { get; set; }
    public string Cedula { get; set; }
    public string Nombres { get; set; }
    public string Apellidos { get; set; }
    public string Email { get; set; }
}
```

### 2. TipoProducto
```csharp
public class TipoProducto
{
    public int Id { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public ICollection<Producto>? Productos { get; set; }
}
```

### 3. Producto
```csharp
public class Producto
{
    public int Id { get; set; }
    public int IdTipo { get; set; }           // Clave foránea a TipoProducto
    public string Descripcion { get; set; } = string.Empty;
    public double Valor { get; set; }         // Precio de venta
    public double Costo { get; set; }         // Costo del producto
    public TipoProducto? TipoProducto { get; set; }  // Relación con TipoProducto
}
```

---

## 🔌 Servicios SOAP Disponibles

### 1. ProductoService
**Endpoint**: `http://localhost:5000/ProductoService.svc`

#### Operaciones:
- **ListarProductos()** → `List<Producto>`
  - Retorna todos los productos registrados
  
- **InsertarProducto(Producto producto)** → `void`
  - Crea un nuevo producto
  - Parámetro: Objeto Producto con IdTipo, Descripcion, Valor, Costo
  
- **ActualizarProducto(Producto producto)** → `void`
  - Actualiza un producto existente
  - Parámetro: Objeto Producto con Id y campos a actualizar
  
- **EliminarProducto(int id)** → `void`
  - Elimina un producto por Id

---

### 2. TipoProductoService
**Endpoint**: `http://localhost:5000/TipoProductoService.svc`

#### Operaciones:
- **ListarTipos()** → `List<TipoProducto>`
  - Retorna todos los tipos de productos
  
- **InsertarTipo(TipoProducto tipo)** → `void`
  - Crea un nuevo tipo de producto
  - Parámetro: Objeto TipoProducto con Tipo
  
- **ActualizarTipo(TipoProducto tipo)** → `void`
  - Actualiza un tipo de producto existente
  - Parámetro: Objeto TipoProducto con Id y Tipo
  
- **EliminarTipo(int id)** → `void`
  - Elimina un tipo de producto por Id

---

## 🌐 Información de Conexión

| Parámetro | Valor |
|-----------|-------|
| **Base URL** | `http://localhost:5000` |
| **Protocolo** | SOAP/HTTP (BasicHttpBinding) |
| **WSDL ProductoService** | `http://localhost:5000/ProductoService.svc?wsdl` |
| **WSDL TipoProductoService** | `http://localhost:5000/TipoProductoService.svc?wsdl` |
| **Tipo de Autenticación** | Ninguna (abierta) |

### Configuración del Servidor
```csharp
// Base de datos PostgreSQL
Host: localhost
Port: 5432
Database: SOA
Username: postgres
Password: P@ssw0rd

// Servidor backend
Puerto: 5000
```

---

## 📝 Instrucciones para Generar Cliente Angular

### Requisitos Previos
1. **Node.js** 18+ instalado
2. **Angular CLI** 18+ instalado (`npm install -g @angular/cli`)
3. Backend ejecutándose en `http://localhost:5000`

### Paso 1: Crear Proyecto Angular
```bash
ng new ServicioProductoSOA-Angular
cd ServicioProductoSOA-Angular
```

### Paso 2: Generar Clientes SOAP desde WSDL
```bash
# Instalar herramientas para generar código desde WSDL
npm install --save-dev soap

# Opcionalmente, usar xsd2ts para generar tipos TypeScript
npm install --save-dev xsd2ts
```

### Paso 3: Estructura de Carpetas Recomendada
```
src/
├── app/
│   ├── models/
│   │   ├── cliente.model.ts
│   │   ├── producto.model.ts
│   │   └── tipo-producto.model.ts
│   ├── services/
│   │   ├── producto.service.ts
│   │   ├── tipo-producto.service.ts
│   │   └── soap-client.service.ts (wrapper SOAP)
│   ├── components/
│   │   ├── producto/
│   │   │   ├── producto-list.component.ts
│   │   │   ├── producto-form.component.ts
│   │   │   └── producto-list.component.html
│   │   └── tipo-producto/
│   │       ├── tipo-producto-list.component.ts
│   │       ├── tipo-producto-form.component.ts
│   │       └── tipo-producto-list.component.html
│   └── app.module.ts
└── assets/
    └── wsdl/
        ├── ProductoService.wsdl
        └── TipoProductoService.wsdl
```

### Paso 4: Modelos TypeScript

**src/app/models/tipo-producto.model.ts**
```typescript
export interface TipoProducto {
  id: number;
  tipo: string;
  productos?: Producto[];
}
```

**src/app/models/producto.model.ts**
```typescript
import { TipoProducto } from './tipo-producto.model';

export interface Producto {
  id: number;
  idTipo: number;
  descripcion: string;
  valor: number;
  costo: number;
  tipoProducto?: TipoProducto;
}
```

**src/app/models/cliente.model.ts**
```typescript
export interface Cliente {
  id: number;
  cedula: string;
  nombres: string;
  apellidos: string;
  email: string;
}
```

### Paso 5: Servicios SOAP

**src/app/services/soap-client.service.ts**
```typescript
import { Injectable } from '@angular/core';
import * as soap from 'soap';

@Injectable({
  providedIn: 'root'
})
export class SoapClientService {
  private baseUrl = 'http://localhost:5000';

  constructor() { }

  async createSoapClient(wsdlUrl: string) {
    return new Promise((resolve, reject) => {
      soap.createClient(wsdlUrl, (err, client) => {
        if (err) {
          reject(err);
        } else {
          resolve(client);
        }
      });
    });
  }

  async callSoapMethod(client: any, serviceName: string, methodName: string, args: any = {}) {
    return new Promise((resolve, reject) => {
      client[serviceName][methodName](args, (err: any, result: any) => {
        if (err) {
          reject(err);
        } else {
          resolve(result);
        }
      });
    });
  }
}
```

**src/app/services/tipo-producto.service.ts**
```typescript
import { Injectable } from '@angular/core';
import { SoapClientService } from './soap-client.service';
import { TipoProducto } from '../models/tipo-producto.model';

@Injectable({
  providedIn: 'root'
})
export class TipoProductoService {
  private wsdlUrl = 'http://localhost:5000/TipoProductoService.svc?wsdl';
  private client: any;

  constructor(private soapClient: SoapClientService) {
    this.initializeClient();
  }

  private async initializeClient() {
    try {
      this.client = await this.soapClient.createSoapClient(this.wsdlUrl);
    } catch (error) {
      console.error('Error inicializando cliente SOAP:', error);
    }
  }

  async listarTipos(): Promise<TipoProducto[]> {
    return this.soapClient.callSoapMethod(
      this.client,
      'ITipoProductoService',
      'ListarTipos'
    );
  }

  async insertarTipo(tipo: TipoProducto): Promise<void> {
    return this.soapClient.callSoapMethod(
      this.client,
      'ITipoProductoService',
      'InsertarTipo',
      { tipo }
    );
  }

  async actualizarTipo(tipo: TipoProducto): Promise<void> {
    return this.soapClient.callSoapMethod(
      this.client,
      'ITipoProductoService',
      'ActualizarTipo',
      { tipo }
    );
  }

  async eliminarTipo(id: number): Promise<void> {
    return this.soapClient.callSoapMethod(
      this.client,
      'ITipoProductoService',
      'EliminarTipo',
      { id }
    );
  }
}
```

**src/app/services/producto.service.ts**
```typescript
import { Injectable } from '@angular/core';
import { SoapClientService } from './soap-client.service';
import { Producto } from '../models/producto.model';

@Injectable({
  providedIn: 'root'
})
export class ProductoService {
  private wsdlUrl = 'http://localhost:5000/ProductoService.svc?wsdl';
  private client: any;

  constructor(private soapClient: SoapClientService) {
    this.initializeClient();
  }

  private async initializeClient() {
    try {
      this.client = await this.soapClient.createSoapClient(this.wsdlUrl);
    } catch (error) {
      console.error('Error inicializando cliente SOAP:', error);
    }
  }

  async listarProductos(): Promise<Producto[]> {
    return this.soapClient.callSoapMethod(
      this.client,
      'IProductoService',
      'ListarProductos'
    );
  }

  async insertarProducto(producto: Producto): Promise<void> {
    return this.soapClient.callSoapMethod(
      this.client,
      'IProductoService',
      'InsertarProducto',
      { producto }
    );
  }

  async actualizarProducto(producto: Producto): Promise<void> {
    return this.soapClient.callSoapMethod(
      this.client,
      'IProductoService',
      'ActualizarProducto',
      { producto }
    );
  }

  async eliminarProducto(id: number): Promise<void> {
    return this.soapClient.callSoapMethod(
      this.client,
      'IProductoService',
      'EliminarProducto',
      { id }
    );
  }
}
```

### Paso 6: Instalación de Dependencias
```bash
npm install soap --save
npm install --save-dev @types/soap
```

### Paso 7: Configuración en app.module.ts
```typescript
import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { HttpClientModule } from '@angular/common/http';
import { FormsModule } from '@angular/forms';

import { AppComponent } from './app.component';
import { ProductoService } from './services/producto.service';
import { TipoProductoService } from './services/tipo-producto.service';

@NgModule({
  declarations: [
    AppComponent,
    // Agregar componentes aquí
  ],
  imports: [
    BrowserModule,
    HttpClientModule,
    FormsModule
  ],
  providers: [ProductoService, TipoProductoService],
  bootstrap: [AppComponent]
})
export class AppModule { }
```

### Paso 8: Componentes de Ejemplo

**src/app/components/tipo-producto/tipo-producto-list.component.ts**
```typescript
import { Component, OnInit } from '@angular/core';
import { TipoProductoService } from '../../services/tipo-producto.service';
import { TipoProducto } from '../../models/tipo-producto.model';

@Component({
  selector: 'app-tipo-producto-list',
  templateUrl: './tipo-producto-list.component.html',
  styleUrls: ['./tipo-producto-list.component.css']
})
export class TipoProductoListComponent implements OnInit {
  tiposProducto: TipoProducto[] = [];
  loading = false;
  error: string | null = null;

  constructor(private tipoProductoService: TipoProductoService) { }

  ngOnInit(): void {
    this.cargarTipos();
  }

  async cargarTipos() {
    this.loading = true;
    this.error = null;
    try {
      this.tiposProducto = await this.tipoProductoService.listarTipos();
    } catch (err) {
      this.error = 'Error al cargar los tipos de productos';
      console.error(err);
    } finally {
      this.loading = false;
    }
  }

  async eliminar(id: number) {
    if (confirm('¿Estás seguro de que deseas eliminar este tipo de producto?')) {
      try {
        await this.tipoProductoService.eliminarTipo(id);
        this.cargarTipos();
      } catch (err) {
        this.error = 'Error al eliminar el tipo de producto';
        console.error(err);
      }
    }
  }
}
```

---

## 🚀 Ejecución del Proyecto

### Backend
```bash
cd ServicioProductoSOA
dotnet run
# El servidor estará disponible en http://localhost:5000
```

### Frontend (Angular)
```bash
cd ServicioProductoSOA-Angular
ng serve
# La aplicación estará disponible en http://localhost:4200
```

---

## 🔍 Verificación de Servicios

### Verificar disponibilidad de WSDL
```bash
# En una terminal, accede a:
http://localhost:5000/ProductoService.svc?wsdl
http://localhost:5000/TipoProductoService.svc?wsdl

# Deberías ver los metadatos SOAP en XML
```

---

## 📦 Dependencias del Proyecto

### Backend (.csproj)
- CoreWCF.Http 1.8.0
- CoreWCF.Primitives 1.8.0
- Microsoft.EntityFrameworkCore 10.0.1
- Microsoft.EntityFrameworkCore.Design 10.0.1
- Microsoft.EntityFrameworkCore.Tools 10.0.1
- Npgsql.EntityFrameworkCore.PostgreSQL 10.0.0

### Frontend (package.json recomendado)
```json
{
  "dependencies": {
    "@angular/common": "^18.0.0",
    "@angular/compiler": "^18.0.0",
    "@angular/core": "^18.0.0",
    "@angular/forms": "^18.0.0",
    "@angular/platform-browser": "^18.0.0",
    "@angular/platform-browser-dynamic": "^18.0.0",
    "@angular/router": "^18.0.0",
    "rxjs": "~7.8.0",
    "soap": "^1.0.0",
    "tslib": "^2.3.0",
    "zone.js": "~0.14.0"
  },
  "devDependencies": {
    "@angular-devkit/build-angular": "^18.0.0",
    "@angular/cli": "^18.0.0",
    "@angular/compiler-cli": "^18.0.0",
    "@types/node": "^20.0.0",
    "@types/soap": "^1.0.0",
    "typescript": "~5.4.0"
  }
}
```

---

## 🔐 Consideraciones de Seguridad

1. **CORS**: Actualmente configurado para aceptar cualquier origen. En producción, especificar orígenes permitidos.
2. **Autenticación**: El backend no implementa autenticación. Considerar agregar JWT o similar.
3. **HTTPS**: En producción, utilizar HTTPS en lugar de HTTP.
4. **Base de Datos**: Las credenciales están en el código. Usar variables de entorno.

---

## 📞 Contacto y Soporte

Para problemas con la generación del cliente Angular o integración SOAP, consultar:
- Documentación de CoreWCF: https://github.com/CoreWCF/CoreWCF
- Documentación de soap.js: https://www.npmjs.com/package/soap
- Documentación de Angular: https://angular.io

---

## 📄 Licencia

[Especificar licencia del proyecto]

---

**Última actualización**: 8 de enero de 2026
**Versión**: 1.0
**Estado**: Producción

# Practica-LINQ-CI

Práctica 4 – Unidad 4 | Aplicación de consola en **C#** que utiliza **LINQ** para realizar consultas sobre una colección de 55 productos.

---

## 📁 Estructura del proyecto

```
Practica-LINQ-CI/
├── Models/
│   └── Producto.cs          # Clase modelo con las propiedades del producto
├── Data/
│   └── ProductoData.cs      # Colección de 55 productos de prueba
├── Helpers/
│   └── MathHelper.cs        # Utilidades matemáticas (ej: números primos)
├── Queries/
│   └── ProductoQueries.cs   # Los 40 ejercicios resueltos con LINQ
└── Program.cs               # Punto de entrada y menú interactivo
```

---

## 🚀 ¿Cómo ejecutar?

1. Clona el repositorio:
   ```bash
   git clone https://github.com/TU_USUARIO/Practica-LINQ-CI.git
   ```
2. Abre la solución en **Visual Studio 2022**
3. Presiona `F5` o `Ctrl + F5` para ejecutar
4. Usa el menú interactivo:
   - Escribe un número del `1` al `40` para ejecutar ese ejercicio
   - Escribe `0` para ejecutar **todos** los ejercicios
   - Escribe `q` para salir

---

## 🧩 Clase Producto

```csharp
public class Producto
{
    public int      Id            { get; set; }
    public string   Nombre        { get; set; }
    public string   Descripcion   { get; set; }
    public decimal  Precio        { get; set; }
    public int      Stock         { get; set; }
    public string   Categoria     { get; set; }
    public DateTime FechaCreacion { get; set; }
}
```

---

## 📋 Ejercicios implementados

| # | Descripción | Método LINQ usado |
|---|---|---|
| 1 | Todos los productos | `ToList()` |
| 2 | Nombres de todos los productos | `Select()` |
| 3 | Precio mayor a 500 | `Where()` |
| 4 | Stock menor a 10 | `Where()` |
| 5 | Categoría "Electrónica" | `Where()` |
| 6 | Nombre empieza con 'L' | `Where()` + `StartsWith()` |
| 7 | Precio entre 100 y 500 | `Where()` |
| 8 | Ordenados por precio ASC | `OrderBy()` |
| 9 | Ordenados por precio DESC | `OrderByDescending()` |
| 10 | Ordenados por nombre A-Z | `OrderBy()` |
| 11 | Ordenados por stock mayor a menor | `OrderByDescending()` |
| 12 | Top 5 productos más caros | `OrderByDescending()` + `Take()` |
| 13 | Top 10 con menor stock | `OrderBy()` + `Take()` |
| 14 | Cantidad total de productos | `Count()` |
| 15 | Suma de todos los precios | `Sum()` |
| 16 | Precio promedio | `Average()` |
| 17 | Producto más caro | `MaxBy()` |
| 18 | Producto más barato | `MinBy()` |
| 19 | ¿Algún precio mayor a 1000? | `Any()` |
| 20 | ¿Todos con stock mayor a 5? | `All()` |
| 21 | Cantidad en categoría "Audio" | `Count()` |
| 22 | Agrupar por categoría | `GroupBy()` |
| 23 | Categoría con más productos | `GroupBy()` + `OrderByDescending()` |
| 24 | Stock total de todos | `Sum()` |
| 25 | Producto con nombre más largo | `MaxBy()` |
| 26 | Producto con descripción más corta | `MinBy()` |
| 27 | Descripción contiene "pantalla" | `Where()` + `Contains()` |
| 28 | Promedio de stock en "Almacenamiento" | `Where()` + `Average()` |
| 29 | Creados el 20/12/2022 | `Where()` |
| 30 | ID par | `Where()` |
| 31 | ID impar | `Where()` |
| 32 | Precio con decimal mayor a .50 | `Where()` + `Math.Floor()` |
| 33 | Nombre con más de 10 caracteres | `Where()` + `Length` |
| 34 | Stock es número primo | `Where()` + `MathHelper.EsPrimo()` |
| 35 | Nombre contiene "Pro" | `Where()` + `Contains()` |
| 36 | Stock múltiplo de 5 | `Where()` |
| 37 | Descripción con más de 20 caracteres | `Where()` + `Length` |
| 38 | Precio redondo (sin decimales) | `Where()` + `Math.Floor()` |
| 39 | Nombre con exactamente 2 palabras | `Where()` + `Split()` |
| 40 | No pertenecen a categoría "General" | `Count()` |

---

## 🏗️ Principios SOLID aplicados

| Principio | Cómo se aplica |
|---|---|
| **SRP** – Single Responsibility | Cada clase tiene una única responsabilidad |
| **OCP** – Open/Closed | Se pueden agregar ejercicios sin modificar los existentes |
| **DIP** – Dependency Inversion | `ProductoQueries` recibe la lista inyectada, no la crea |

---

## 🛠️ Tecnologías

- **Lenguaje:** C# 12
- **Framework:** .NET 10
- **Tipo de app:** Aplicación de Consola
- **Consultas:** LINQ (Language Integrated Query)

---

## 👤 Autor

Wirkin Alexi Montero Vasquez  
Matrícula: XXXXXXXX  
Asignatura: C# .NET iNTERMEDIO
Profesor: [ Perfil:Yunior Alexander Moreta Carreras]
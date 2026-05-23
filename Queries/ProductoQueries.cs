using Practica_LINQ_CI.Helpers;
using Practica_LINQ_CI.Models;

namespace Practica_LINQ_CI.Queries
{
    /// <summary>
    /// Contiene todos los ejercicios LINQ sobre la colección de Productos.
    /// SRP: Su única responsabilidad es ejecutar y mostrar las consultas LINQ.
    /// OCP: Se pueden agregar nuevos ejercicios sin modificar los existentes.
    /// </summary>
    public class ProductoQueries
    {
        private readonly List<Producto> _productos;

        public ProductoQueries(List<Producto> productos)
        {
            _productos = productos;
        }

        // ─────────────────────────────────────────────────────────────────────────
        // Método auxiliar para imprimir resultados de forma uniforme
        // ─────────────────────────────────────────────────────────────────────────
        private static void Imprimir(string titulo, IEnumerable<object> items)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\n── {titulo} ──────────────────────────────");
            Console.ResetColor();
            foreach (var item in items)
                Console.WriteLine($"   {item}");
        }

        private static void ImprimirValor(string titulo, object valor)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write($"\n── {titulo}: ");
            Console.ResetColor();
            Console.WriteLine(valor);
        }

        // ═════════════════════════════════════════════════════════════════════════
        // 1. Obtener todos los productos de la lista.
        // ═════════════════════════════════════════════════════════════════════════
        public void Ejercicio01_TodosLosProductos()
        {
            var resultado = _productos.ToList();
            Imprimir("Ej.01 – Todos los productos", resultado.Cast<object>());
        }

        // ═════════════════════════════════════════════════════════════════════════
        // 2. Obtener los nombres de todos los productos.
        // ═════════════════════════════════════════════════════════════════════════
        public void Ejercicio02_NombresDeProductos()
        {
            var resultado = _productos.Select(p => p.Nombre);
            Imprimir("Ej.02 – Nombres de productos", resultado.Cast<object>());
        }

        // ═════════════════════════════════════════════════════════════════════════
        // 3. Obtener los productos cuyo precio sea mayor a 500.
        // ═════════════════════════════════════════════════════════════════════════
        public void Ejercicio03_PrecioMayorA500()
        {
            var resultado = _productos.Where(p => p.Precio > 500);
            Imprimir("Ej.03 – Precio > 500", resultado.Cast<object>());
        }

        // ═════════════════════════════════════════════════════════════════════════
        // 4. Obtener los productos con stock menor a 10.
        // ═════════════════════════════════════════════════════════════════════════
        public void Ejercicio04_StockMenorA10()
        {
            var resultado = _productos.Where(p => p.Stock < 10);
            Imprimir("Ej.04 – Stock < 10", resultado.Cast<object>());
        }

        // ═════════════════════════════════════════════════════════════════════════
        // 5. Obtener los productos de la categoría "Electrónica".
        // ═════════════════════════════════════════════════════════════════════════
        public void Ejercicio05_CategoriaElectronica()
        {
            var resultado = _productos.Where(p => p.Categoria == "Electrónica");
            Imprimir("Ej.05 – Categoría Electrónica", resultado.Cast<object>());
        }

        // ═════════════════════════════════════════════════════════════════════════
        // 6. Obtener los productos cuyo nombre comience con la letra 'L'.
        // ═════════════════════════════════════════════════════════════════════════
        public void Ejercicio06_NombreIniciaConL()
        {
            var resultado = _productos.Where(p => p.Nombre.StartsWith("L"));
            Imprimir("Ej.06 – Nombre empieza con 'L'", resultado.Cast<object>());
        }

        // ═════════════════════════════════════════════════════════════════════════
        // 7. Obtener los productos cuyo precio esté entre 100 y 500.
        // ═════════════════════════════════════════════════════════════════════════
        public void Ejercicio07_PrecioEntre100Y500()
        {
            var resultado = _productos.Where(p => p.Precio >= 100 && p.Precio <= 500);
            Imprimir("Ej.07 – Precio entre 100 y 500", resultado.Cast<object>());
        }

        // ═════════════════════════════════════════════════════════════════════════
        // 8. Obtener los productos ordenados por precio ascendente.
        // ═════════════════════════════════════════════════════════════════════════
        public void Ejercicio08_OrdenadosPorPrecioAsc()
        {
            var resultado = _productos.OrderBy(p => p.Precio);
            Imprimir("Ej.08 – Ordenados por precio ASC", resultado.Cast<object>());
        }

        // ═════════════════════════════════════════════════════════════════════════
        // 9. Obtener los productos ordenados por precio descendente.
        // ═════════════════════════════════════════════════════════════════════════
        public void Ejercicio09_OrdenadosPorPrecioDesc()
        {
            var resultado = _productos.OrderByDescending(p => p.Precio);
            Imprimir("Ej.09 – Ordenados por precio DESC", resultado.Cast<object>());
        }

        // ═════════════════════════════════════════════════════════════════════════
        // 10. Obtener los productos ordenados por nombre en orden alfabético.
        // ═════════════════════════════════════════════════════════════════════════
        public void Ejercicio10_OrdenadosPorNombreAlfabetico()
        {
            var resultado = _productos.OrderBy(p => p.Nombre);
            Imprimir("Ej.10 – Ordenados por nombre A-Z", resultado.Cast<object>());
        }

        // ═════════════════════════════════════════════════════════════════════════
        // 11. Obtener los productos ordenados por stock de mayor a menor.
        // ═════════════════════════════════════════════════════════════════════════
        public void Ejercicio11_OrdenadosPorStockDesc()
        {
            var resultado = _productos.OrderByDescending(p => p.Stock);
            Imprimir("Ej.11 – Ordenados por stock DESC", resultado.Cast<object>());
        }

        // ═════════════════════════════════════════════════════════════════════════
        // 12. Obtener los primeros 5 productos más caros.
        // ═════════════════════════════════════════════════════════════════════════
        public void Ejercicio12_Top5MasCaros()
        {
            var resultado = _productos.OrderByDescending(p => p.Precio).Take(5);
            Imprimir("Ej.12 – Top 5 más caros", resultado.Cast<object>());
        }

        // ═════════════════════════════════════════════════════════════════════════
        // 13. Obtener los 10 productos con menor stock.
        // ═════════════════════════════════════════════════════════════════════════
        public void Ejercicio13_Top10MenorStock()
        {
            var resultado = _productos.OrderBy(p => p.Stock).Take(10);
            Imprimir("Ej.13 – Top 10 menor stock", resultado.Cast<object>());
        }

        // ═════════════════════════════════════════════════════════════════════════
        // 14. Obtener la cantidad total de productos en la lista.
        // ═════════════════════════════════════════════════════════════════════════
        public void Ejercicio14_CantidadTotalDeProductos()
        {
            int total = _productos.Count();
            ImprimirValor("Ej.14 – Total de productos", total);
        }

        // ═════════════════════════════════════════════════════════════════════════
        // 15. Obtener la suma de todos los precios.
        // ═════════════════════════════════════════════════════════════════════════
        public void Ejercicio15_SumaDeTodosLosPrecios()
        {
            decimal suma = _productos.Sum(p => p.Precio);
            ImprimirValor("Ej.15 – Suma de precios", $"${suma:F2}");
        }

        // ═════════════════════════════════════════════════════════════════════════
        // 16. Obtener el precio promedio de los productos.
        // ═════════════════════════════════════════════════════════════════════════
        public void Ejercicio16_PrecioPromedio()
        {
            decimal promedio = _productos.Average(p => p.Precio);
            ImprimirValor("Ej.16 – Precio promedio", $"${promedio:F2}");
        }

        // ═════════════════════════════════════════════════════════════════════════
        // 17. Obtener el producto más caro.
        // ═════════════════════════════════════════════════════════════════════════
        public void Ejercicio17_ProductoMasCaro()
        {
            var resultado = _productos.MaxBy(p => p.Precio);
            ImprimirValor("Ej.17 – Producto más caro", resultado);
        }

        // ═════════════════════════════════════════════════════════════════════════
        // 18. Obtener el producto más barato.
        // ═════════════════════════════════════════════════════════════════════════
        public void Ejercicio18_ProductoMasBarato()
        {
            var resultado = _productos.MinBy(p => p.Precio);
            ImprimirValor("Ej.18 – Producto más barato", resultado);
        }

        // ═════════════════════════════════════════════════════════════════════════
        // 19. Verificar si hay algún producto con precio mayor a 1000.
        // ═════════════════════════════════════════════════════════════════════════
        public void Ejercicio19_AlgunPrecioMayorA1000()
        {
            bool hayAlguno = _productos.Any(p => p.Precio > 1000);
            ImprimirValor("Ej.19 – ¿Algún precio > 1000?", hayAlguno ? "Sí" : "No");
        }

        // ═════════════════════════════════════════════════════════════════════════
        // 20. Verificar si todos los productos tienen stock mayor a 5.
        // ═════════════════════════════════════════════════════════════════════════
        public void Ejercicio20_TodosConStockMayorA5()
        {
            bool todos = _productos.All(p => p.Stock > 5);
            ImprimirValor("Ej.20 – ¿Todos con stock > 5?", todos ? "Sí" : "No");
        }

        // ═════════════════════════════════════════════════════════════════════════
        // 21. Contar cuántos productos hay en la categoría "Audio".
        // ═════════════════════════════════════════════════════════════════════════
        public void Ejercicio21_ContarCategoriаAudio()
        {
            int cantidad = _productos.Count(p => p.Categoria == "Audio");
            ImprimirValor("Ej.21 – Cantidad en categoría Audio", cantidad);
        }

        // ═════════════════════════════════════════════════════════════════════════
        // 22. Agrupar los productos por categoría.
        // ═════════════════════════════════════════════════════════════════════════
        public void Ejercicio22_AgruparPorCategoria()
        {
            var grupos = _productos.GroupBy(p => p.Categoria);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n── Ej.22 – Agrupados por categoría ──────────────────────────────");
            Console.ResetColor();
            foreach (var grupo in grupos)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"   [{grupo.Key}] ({grupo.Count()} productos)");
                Console.ResetColor();
                foreach (var p in grupo)
                    Console.WriteLine($"      • {p.Nombre}");
            }
        }

        // ═════════════════════════════════════════════════════════════════════════
        // 23. Obtener la categoría con más productos.
        // ═════════════════════════════════════════════════════════════════════════
        public void Ejercicio23_CategoriаConMasProductos()
        {
            var categoria = _productos
                .GroupBy(p => p.Categoria)
                .OrderByDescending(g => g.Count())
                .First();
            ImprimirValor("Ej.23 – Categoría con más productos", $"{categoria.Key} ({categoria.Count()} productos)");
        }

        // ═════════════════════════════════════════════════════════════════════════
        // 24. Obtener el stock total de todos los productos.
        // ═════════════════════════════════════════════════════════════════════════
        public void Ejercicio24_StockTotal()
        {
            int stockTotal = _productos.Sum(p => p.Stock);
            ImprimirValor("Ej.24 – Stock total", stockTotal);
        }

        // ═════════════════════════════════════════════════════════════════════════
        // 25. Obtener el producto con el nombre más largo.
        // ═════════════════════════════════════════════════════════════════════════
        public void Ejercicio25_ProductoNombreMasLargo()
        {
            var resultado = _productos.MaxBy(p => p.Nombre.Length);
            ImprimirValor("Ej.25 – Nombre más largo", $"{resultado?.Nombre} ({resultado?.Nombre.Length} chars)");
        }

        // ═════════════════════════════════════════════════════════════════════════
        // 26. Obtener el producto con la descripción más corta.
        // ═════════════════════════════════════════════════════════════════════════
        public void Ejercicio26_ProductoDescripcionMasCorta()
        {
            var resultado = _productos.MinBy(p => p.Descripcion.Length);
            ImprimirValor("Ej.26 – Descripción más corta", $"{resultado?.Nombre} – \"{resultado?.Descripcion}\"");
        }

        // ═════════════════════════════════════════════════════════════════════════
        // 27. Filtrar productos cuya descripción contenga la palabra "pantalla".
        // ═════════════════════════════════════════════════════════════════════════
        public void Ejercicio27_DescripcionContienePantalla()
        {
            var resultado = _productos.Where(p => p.Descripcion.Contains("pantalla", StringComparison.OrdinalIgnoreCase));
            Imprimir("Ej.27 – Descripción contiene 'pantalla'", resultado.Cast<object>());
        }

        // ═════════════════════════════════════════════════════════════════════════
        // 28. Obtener el promedio de stock de la categoría "Almacenamiento".
        // ═════════════════════════════════════════════════════════════════════════
        public void Ejercicio28_PromedioStockAlmacenamiento()
        {
            double promedio = _productos
                .Where(p => p.Categoria == "Almacenamiento")
                .Average(p => p.Stock);
            ImprimirValor("Ej.28 – Promedio de stock en Almacenamiento", $"{promedio:F2}");
        }

        // ═════════════════════════════════════════════════════════════════════════
        // 29. Obtener los productos creados el 20/12/2022.
        // ═════════════════════════════════════════════════════════════════════════
        public void Ejercicio29_CreadosEl20Dic2022()
        {
            DateTime fechaFiltro = new DateTime(2022, 12, 20);
            var resultado = _productos.Where(p => p.FechaCreacion.Date == fechaFiltro.Date);
            Imprimir("Ej.29 – Creados el 20/12/2022", resultado.Cast<object>());
        }

        // ═════════════════════════════════════════════════════════════════════════
        // 30. Obtener los productos cuya ID sea par.
        // ═════════════════════════════════════════════════════════════════════════
        public void Ejercicio30_IdPar()
        {
            var resultado = _productos.Where(p => p.Id % 2 == 0);
            Imprimir("Ej.30 – ID par", resultado.Cast<object>());
        }

        // ═════════════════════════════════════════════════════════════════════════
        // 31. Obtener los productos cuya ID sea impar.
        // ═════════════════════════════════════════════════════════════════════════
        public void Ejercicio31_IdImpar()
        {
            var resultado = _productos.Where(p => p.Id % 2 != 0);
            Imprimir("Ej.31 – ID impar", resultado.Cast<object>());
        }

        // ═════════════════════════════════════════════════════════════════════════
        // 32. Obtener los productos cuyo precio tenga un decimal mayor a .50.
        // ═════════════════════════════════════════════════════════════════════════
        public void Ejercicio32_PrecioDecimalMayorA50()
        {
            var resultado = _productos.Where(p => (p.Precio - Math.Floor(p.Precio)) > 0.50m);
            Imprimir("Ej.32 – Precio con decimal > .50", resultado.Cast<object>());
        }

        // ═════════════════════════════════════════════════════════════════════════
        // 33. Obtener los productos cuyo nombre tenga más de 10 caracteres.
        // ═════════════════════════════════════════════════════════════════════════
        public void Ejercicio33_NombreMasDe10Caracteres()
        {
            var resultado = _productos.Where(p => p.Nombre.Length > 10);
            Imprimir("Ej.33 – Nombre con más de 10 chars", resultado.Cast<object>());
        }

        // ═════════════════════════════════════════════════════════════════════════
        // 34. Obtener los productos cuyo stock sea un número primo.
        // ═════════════════════════════════════════════════════════════════════════
        public void Ejercicio34_StockEsPrimo()
        {
            var resultado = _productos.Where(p => MathHelper.EsPrimo(p.Stock));
            Imprimir("Ej.34 – Stock es número primo", resultado.Cast<object>());
        }

        // ═════════════════════════════════════════════════════════════════════════
        // 35. Obtener los productos cuyo nombre contenga la palabra "Pro".
        // ═════════════════════════════════════════════════════════════════════════
        public void Ejercicio35_NombreContienePro()
        {
            var resultado = _productos.Where(p => p.Nombre.Contains("Pro"));
            Imprimir("Ej.35 – Nombre contiene 'Pro'", resultado.Cast<object>());
        }

        // ═════════════════════════════════════════════════════════════════════════
        // 36. Obtener los productos cuyo stock sea múltiplo de 5.
        // ═════════════════════════════════════════════════════════════════════════
        public void Ejercicio36_StockMultiploDe5()
        {
            var resultado = _productos.Where(p => p.Stock % 5 == 0);
            Imprimir("Ej.36 – Stock múltiplo de 5", resultado.Cast<object>());
        }

        // ═════════════════════════════════════════════════════════════════════════
        // 37. Obtener los productos cuya descripción tenga más de 20 caracteres.
        // ═════════════════════════════════════════════════════════════════════════
        public void Ejercicio37_DescripcionMasDe20Chars()
        {
            var resultado = _productos.Where(p => p.Descripcion.Length > 20);
            Imprimir("Ej.37 – Descripción > 20 chars", resultado.Cast<object>());
        }

        // ═════════════════════════════════════════════════════════════════════════
        // 38. Obtener los productos cuyo precio sea un número redondo (sin decimales).
        // ═════════════════════════════════════════════════════════════════════════
        public void Ejercicio38_PrecioRedondo()
        {
            var resultado = _productos.Where(p => p.Precio == Math.Floor(p.Precio));
            Imprimir("Ej.38 – Precio redondo (sin decimales)", resultado.Cast<object>());
        }

        // ═════════════════════════════════════════════════════════════════════════
        // 39. Obtener los productos que tengan exactamente dos palabras en su nombre.
        // ═════════════════════════════════════════════════════════════════════════
        public void Ejercicio39_NombreConDosPalabras()
        {
            var resultado = _productos.Where(p =>
                p.Nombre.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length == 2);
            Imprimir("Ej.39 – Nombre con exactamente 2 palabras", resultado.Cast<object>());
        }

        // ═════════════════════════════════════════════════════════════════════════
        // 40. Obtener la cantidad de productos que no pertenecen a "General".
        // ═════════════════════════════════════════════════════════════════════════
        public void Ejercicio40_NoPertenecenAGeneral()
        {
            int cantidad = _productos.Count(p => p.Categoria != "General");
            ImprimirValor("Ej.40 – Cantidad fuera de categoría General", cantidad);
        }

        // ─────────────────────────────────────────────────────────────────────────
        // Método que ejecuta todos los ejercicios en secuencia
        // ─────────────────────────────────────────────────────────────────────────
        public void EjecutarTodos()
        {
            Ejercicio01_TodosLosProductos();
            Ejercicio02_NombresDeProductos();
            Ejercicio03_PrecioMayorA500();
            Ejercicio04_StockMenorA10();
            Ejercicio05_CategoriaElectronica();
            Ejercicio06_NombreIniciaConL();
            Ejercicio07_PrecioEntre100Y500();
            Ejercicio08_OrdenadosPorPrecioAsc();
            Ejercicio09_OrdenadosPorPrecioDesc();
            Ejercicio10_OrdenadosPorNombreAlfabetico();
            Ejercicio11_OrdenadosPorStockDesc();
            Ejercicio12_Top5MasCaros();
            Ejercicio13_Top10MenorStock();
            Ejercicio14_CantidadTotalDeProductos();
            Ejercicio15_SumaDeTodosLosPrecios();
            Ejercicio16_PrecioPromedio();
            Ejercicio17_ProductoMasCaro();
            Ejercicio18_ProductoMasBarato();
            Ejercicio19_AlgunPrecioMayorA1000();
            Ejercicio20_TodosConStockMayorA5();
            Ejercicio21_ContarCategoriаAudio();
            Ejercicio22_AgruparPorCategoria();
            Ejercicio23_CategoriаConMasProductos();
            Ejercicio24_StockTotal();
            Ejercicio25_ProductoNombreMasLargo();
            Ejercicio26_ProductoDescripcionMasCorta();
            Ejercicio27_DescripcionContienePantalla();
            Ejercicio28_PromedioStockAlmacenamiento();
            Ejercicio29_CreadosEl20Dic2022();
            Ejercicio30_IdPar();
            Ejercicio31_IdImpar();
            Ejercicio32_PrecioDecimalMayorA50();
            Ejercicio33_NombreMasDe10Caracteres();
            Ejercicio34_StockEsPrimo();
            Ejercicio35_NombreContienePro();
            Ejercicio36_StockMultiploDe5();
            Ejercicio37_DescripcionMasDe20Chars();
            Ejercicio38_PrecioRedondo();
            Ejercicio39_NombreConDosPalabras();
            Ejercicio40_NoPertenecenAGeneral();
        }
    }
}
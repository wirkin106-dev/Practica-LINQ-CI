using Practica_LINQ_CI.Data;
using Practica_LINQ_CI.Queries;

// ─────────────────────────────────────────────────────────────────────────────
// Practica-LINQ-CI  |  Unidad 4 – LINQ con colección de Productos
// ─────────────────────────────────────────────────────────────────────────────

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("╔══════════════════════════════════════════════════╗");
Console.WriteLine("║        Practica 4 – LINQ  |  Unidad 4           ║");
Console.WriteLine("╚══════════════════════════════════════════════════╝");
Console.ResetColor();

// DIP: ProductoQueries depende de la lista inyectada, no la crea ella misma
var productos = ProductoData.ObtenerProductos();
var consultas = new ProductoQueries(productos);

// Menú interactivo para correr ejercicios individualmente o todos a la vez
bool salir = false;
while (!salir)
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("\n┌─ MENÚ ─────────────────────────────────────────┐");
    Console.WriteLine("│  [1-40]  Ejecutar ejercicio específico          │");
    Console.WriteLine("│  [0]     Ejecutar TODOS los ejercicios          │");
    Console.WriteLine("│  [q]     Salir                                  │");
    Console.WriteLine("└────────────────────────────────────────────────┘");
    Console.ResetColor();
    Console.Write("Opción: ");

    string? opcion = Console.ReadLine()?.Trim().ToLower();

    if (opcion == "q") { salir = true; break; }
    if (opcion == "0") { consultas.EjecutarTodos(); continue; }

    if (int.TryParse(opcion, out int num))
    {
        switch (num)
        {
            case 1: consultas.Ejercicio01_TodosLosProductos(); break;
            case 2: consultas.Ejercicio02_NombresDeProductos(); break;
            case 3: consultas.Ejercicio03_PrecioMayorA500(); break;
            case 4: consultas.Ejercicio04_StockMenorA10(); break;
            case 5: consultas.Ejercicio05_CategoriaElectronica(); break;
            case 6: consultas.Ejercicio06_NombreIniciaConL(); break;
            case 7: consultas.Ejercicio07_PrecioEntre100Y500(); break;
            case 8: consultas.Ejercicio08_OrdenadosPorPrecioAsc(); break;
            case 9: consultas.Ejercicio09_OrdenadosPorPrecioDesc(); break;
            case 10: consultas.Ejercicio10_OrdenadosPorNombreAlfabetico(); break;
            case 11: consultas.Ejercicio11_OrdenadosPorStockDesc(); break;
            case 12: consultas.Ejercicio12_Top5MasCaros(); break;
            case 13: consultas.Ejercicio13_Top10MenorStock(); break;
            case 14: consultas.Ejercicio14_CantidadTotalDeProductos(); break;
            case 15: consultas.Ejercicio15_SumaDeTodosLosPrecios(); break;
            case 16: consultas.Ejercicio16_PrecioPromedio(); break;
            case 17: consultas.Ejercicio17_ProductoMasCaro(); break;
            case 18: consultas.Ejercicio18_ProductoMasBarato(); break;
            case 19: consultas.Ejercicio19_AlgunPrecioMayorA1000(); break;
            case 20: consultas.Ejercicio20_TodosConStockMayorA5(); break;
            case 21: consultas.Ejercicio21_ContarCategoriаAudio(); break;
            case 22: consultas.Ejercicio22_AgruparPorCategoria(); break;
            case 23: consultas.Ejercicio23_CategoriаConMasProductos(); break;
            case 24: consultas.Ejercicio24_StockTotal(); break;
            case 25: consultas.Ejercicio25_ProductoNombreMasLargo(); break;
            case 26: consultas.Ejercicio26_ProductoDescripcionMasCorta(); break;
            case 27: consultas.Ejercicio27_DescripcionContienePantalla(); break;
            case 28: consultas.Ejercicio28_PromedioStockAlmacenamiento(); break;
            case 29: consultas.Ejercicio29_CreadosEl20Dic2022(); break;
            case 30: consultas.Ejercicio30_IdPar(); break;
            case 31: consultas.Ejercicio31_IdImpar(); break;
            case 32: consultas.Ejercicio32_PrecioDecimalMayorA50(); break;
            case 33: consultas.Ejercicio33_NombreMasDe10Caracteres(); break;
            case 34: consultas.Ejercicio34_StockEsPrimo(); break;
            case 35: consultas.Ejercicio35_NombreContienePro(); break;
            case 36: consultas.Ejercicio36_StockMultiploDe5(); break;
            case 37: consultas.Ejercicio37_DescripcionMasDe20Chars(); break;
            case 38: consultas.Ejercicio38_PrecioRedondo(); break;
            case 39: consultas.Ejercicio39_NombreConDosPalabras(); break;
            case 40: consultas.Ejercicio40_NoPertenecenAGeneral(); break;
            default: Console.WriteLine("Número fuera de rango (1-40)."); break;
        }
    }
    else
    {
        Console.WriteLine("Opción no válida.");
    }
}

Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("\n¡Hasta luego!");
Console.ResetColor();
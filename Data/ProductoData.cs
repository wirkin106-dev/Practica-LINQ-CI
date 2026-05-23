using Practica_LINQ_CI.Models;

namespace Practica_LINQ_CI.Data
{
    /// <summary>
    /// Provee la colección de datos de productos para la práctica.
    /// SRP: Esta clase solo tiene la responsabilidad de suministrar los datos de prueba.
    /// </summary>
    public static class ProductoData
    {
        public static List<Producto> ObtenerProductos()
        {
            return new List<Producto>
            {
                // ── Electrónica ──────────────────────────────────────────────────────────
                new Producto { Id = 1,  Nombre = "Laptop Pro",             Descripcion = "Laptop de alto rendimiento con pantalla 4K",      Precio = 1299.99m, Stock = 8,  Categoria = "Electrónica",    FechaCreacion = new DateTime(2022, 12, 20) },
                new Producto { Id = 2,  Nombre = "Monitor Ultra",          Descripcion = "Monitor con pantalla curva 32 pulgadas",          Precio = 749.50m,  Stock = 15, Categoria = "Electrónica",    FechaCreacion = new DateTime(2023, 1, 10) },
                new Producto { Id = 3,  Nombre = "Teclado Mecánico Pro",   Descripcion = "Teclado mecánico retroiluminado RGB",             Precio = 149.99m,  Stock = 30, Categoria = "Electrónica",    FechaCreacion = new DateTime(2023, 3, 5) },
                new Producto { Id = 4,  Nombre = "Mouse Inalámbrico",      Descripcion = "Mouse ergonómico con sensor de alta precisión",   Precio = 59.99m,   Stock = 45, Categoria = "Electrónica",    FechaCreacion = new DateTime(2023, 2, 14) },
                new Producto { Id = 5,  Nombre = "Tablet Surface Pro",     Descripcion = "Tablet con pantalla táctil y stylus incluido",    Precio = 899.00m,  Stock = 12, Categoria = "Electrónica",    FechaCreacion = new DateTime(2022, 12, 20) },
                new Producto { Id = 6,  Nombre = "Laptop Gamer",           Descripcion = "Laptop con GPU dedicada para gaming de alto nivel",Precio = 1799.99m, Stock = 5,  Categoria = "Electrónica",    FechaCreacion = new DateTime(2023, 4, 18) },
                new Producto { Id = 7,  Nombre = "Webcam HD",              Descripcion = "Cámara web 1080p con micrófono incorporado",      Precio = 89.99m,   Stock = 20, Categoria = "Electrónica",    FechaCreacion = new DateTime(2023, 6, 1) },
                new Producto { Id = 8,  Nombre = "Smartphone Pro Max",     Descripcion = "Teléfono con pantalla AMOLED y cámara 200MP",     Precio = 1099.75m, Stock = 25, Categoria = "Electrónica",    FechaCreacion = new DateTime(2023, 7, 22) },
                new Producto { Id = 9,  Nombre = "Laptop Ultrabook",       Descripcion = "Ultrabook ligero con pantalla IPS de 14 pulgadas",Precio = 999.99m,  Stock = 7,  Categoria = "Electrónica",    FechaCreacion = new DateTime(2023, 8, 15) },
                new Producto { Id = 10, Nombre = "Router Wi-Fi 6",         Descripcion = "Router de última generación con cobertura amplia", Precio = 199.00m,  Stock = 18, Categoria = "Electrónica",    FechaCreacion = new DateTime(2023, 5, 30) },

                // ── Audio ────────────────────────────────────────────────────────────────
                new Producto { Id = 11, Nombre = "Auriculares Pro",        Descripcion = "Auriculares inalámbricos con cancelación de ruido",Precio = 299.99m,  Stock = 22, Categoria = "Audio",          FechaCreacion = new DateTime(2023, 1, 20) },
                new Producto { Id = 12, Nombre = "Bocina Bluetooth",       Descripcion = "Bocina portátil resistente al agua",              Precio = 79.99m,   Stock = 3,  Categoria = "Audio",          FechaCreacion = new DateTime(2023, 2, 28) },
                new Producto { Id = 13, Nombre = "Micrófono Condensador",  Descripcion = "Micrófono profesional para grabación en estudio", Precio = 189.50m,  Stock = 11, Categoria = "Audio",          FechaCreacion = new DateTime(2022, 11, 10) },
                new Producto { Id = 14, Nombre = "Amplificador Stereo",    Descripcion = "Amplificador de audio para uso doméstico",        Precio = 350.00m,  Stock = 9,  Categoria = "Audio",          FechaCreacion = new DateTime(2023, 3, 17) },
                new Producto { Id = 15, Nombre = "Auriculares Gamer",      Descripcion = "Auriculares con sonido surround 7.1 virtual",     Precio = 129.99m,  Stock = 2,  Categoria = "Audio",          FechaCreacion = new DateTime(2023, 9, 5) },
                new Producto { Id = 16, Nombre = "Bocina de Escritorio",   Descripcion = "Par de bocinas compactas para PC",               Precio = 49.99m,   Stock = 35, Categoria = "Audio",          FechaCreacion = new DateTime(2022, 12, 20) },
                new Producto { Id = 17, Nombre = "Soundbar Pro",           Descripcion = "Barra de sonido con subwoofer inalámbrico",       Precio = 459.75m,  Stock = 6,  Categoria = "Audio",          FechaCreacion = new DateTime(2023, 10, 3) },
                new Producto { Id = 18, Nombre = "Interface de Audio",     Descripcion = "Interface USB de 2 entradas para grabación",     Precio = 119.00m,  Stock = 13, Categoria = "Audio",          FechaCreacion = new DateTime(2023, 4, 25) },

                // ── Almacenamiento ───────────────────────────────────────────────────────
                new Producto { Id = 19, Nombre = "SSD NVMe 1TB",           Descripcion = "Unidad de estado sólido de alta velocidad",      Precio = 139.99m,  Stock = 40, Categoria = "Almacenamiento", FechaCreacion = new DateTime(2023, 1, 5) },
                new Producto { Id = 20, Nombre = "Disco Duro Externo",     Descripcion = "HDD portátil de 2TB con USB-C",                 Precio = 89.00m,   Stock = 50, Categoria = "Almacenamiento", FechaCreacion = new DateTime(2023, 2, 10) },
                new Producto { Id = 21, Nombre = "Memoria USB 128GB",      Descripcion = "Memoria flash USB 3.0 compacta",                Precio = 24.99m,   Stock = 100,Categoria = "Almacenamiento", FechaCreacion = new DateTime(2023, 6, 18) },
                new Producto { Id = 22, Nombre = "SSD SATA 500GB",         Descripcion = "Disco SSD para actualización de laptop",        Precio = 69.99m,   Stock = 60, Categoria = "Almacenamiento", FechaCreacion = new DateTime(2023, 3, 22) },
                new Producto { Id = 23, Nombre = "Disco Duro 4TB",         Descripcion = "HDD interno de alta capacidad para NAS",        Precio = 109.50m,  Stock = 25, Categoria = "Almacenamiento", FechaCreacion = new DateTime(2022, 12, 20) },
                new Producto { Id = 24, Nombre = "Tarjeta SD 256GB",       Descripcion = "Tarjeta de memoria UHS-II para cámaras",        Precio = 44.99m,   Stock = 75, Categoria = "Almacenamiento", FechaCreacion = new DateTime(2023, 7, 8) },
                new Producto { Id = 25, Nombre = "NAS de Red",             Descripcion = "Servidor de almacenamiento en red de 4 bahías", Precio = 599.00m,  Stock = 4,  Categoria = "Almacenamiento", FechaCreacion = new DateTime(2023, 5, 14) },

                // ── Periféricos ──────────────────────────────────────────────────────────
                new Producto { Id = 26, Nombre = "Impresora Láser",        Descripcion = "Impresora monocromática de alta velocidad",      Precio = 259.00m,  Stock = 10, Categoria = "Periféricos",    FechaCreacion = new DateTime(2023, 1, 30) },
                new Producto { Id = 27, Nombre = "Escáner Portátil",       Descripcion = "Escáner de documentos compacto y liviano",      Precio = 149.75m,  Stock = 14, Categoria = "Periféricos",    FechaCreacion = new DateTime(2023, 4, 12) },
                new Producto { Id = 28, Nombre = "Hub USB-C Pro",          Descripcion = "Concentrador USB-C con 7 puertos y HDMI",       Precio = 59.99m,   Stock = 55, Categoria = "Periféricos",    FechaCreacion = new DateTime(2023, 6, 28) },
                new Producto { Id = 29, Nombre = "Pad de Carga Inalámbrico",Descripcion="Base de carga rápida Qi compatible con varios dispositivos",Precio=34.99m, Stock=70,Categoria = "Periféricos",    FechaCreacion = new DateTime(2023, 8, 3) },
                new Producto { Id = 30, Nombre = "Control de Juego",       Descripcion = "Gamepad inalámbrico compatible con PC y consola",Precio = 69.00m,   Stock = 17, Categoria = "Periféricos",    FechaCreacion = new DateTime(2023, 9, 20) },

                // ── Redes ────────────────────────────────────────────────────────────────
                new Producto { Id = 31, Nombre = "Switch de Red",          Descripcion = "Switch Ethernet de 8 puertos Gigabit",          Precio = 45.00m,   Stock = 20, Categoria = "Redes",          FechaCreacion = new DateTime(2023, 2, 5) },
                new Producto { Id = 32, Nombre = "Punto de Acceso Wi-Fi",  Descripcion = "AP de doble banda para cobertura extendida",    Precio = 129.00m,  Stock = 15, Categoria = "Redes",          FechaCreacion = new DateTime(2023, 3, 10) },
                new Producto { Id = 33, Nombre = "Repetidor Wi-Fi",        Descripcion = "Extensor de señal Wi-Fi para áreas grandes",    Precio = 39.99m,   Stock = 30, Categoria = "Redes",          FechaCreacion = new DateTime(2023, 7, 15) },
                new Producto { Id = 34, Nombre = "Tarjeta de Red PCIe",    Descripcion = "Adaptador de red Gigabit interno para PC",      Precio = 29.99m,   Stock = 25, Categoria = "Redes",          FechaCreacion = new DateTime(2023, 5, 8) },
                new Producto { Id = 35, Nombre = "Firewall Empresarial",   Descripcion = "Dispositivo de seguridad perimetral avanzado",  Precio = 1450.00m, Stock = 2,  Categoria = "Redes",          FechaCreacion = new DateTime(2023, 10, 1) },

                // ── General ──────────────────────────────────────────────────────────────
                new Producto { Id = 36, Nombre = "Lámpara LED de Escritorio",Descripcion="Lámpara ajustable con puerto USB de carga",      Precio = 35.00m,   Stock = 50, Categoria = "General",        FechaCreacion = new DateTime(2023, 4, 7) },
                new Producto { Id = 37, Nombre = "Silla Ergonómica Pro",   Descripcion = "Silla de oficina con soporte lumbar ajustable", Precio = 399.99m,  Stock = 8,  Categoria = "General",        FechaCreacion = new DateTime(2023, 1, 15) },
                new Producto { Id = 38, Nombre = "Escritorio",             Descripcion = "Mesa de trabajo amplia para home office",       Precio = 220.00m,  Stock = 6,  Categoria = "General",        FechaCreacion = new DateTime(2023, 2, 20) },
                new Producto { Id = 39, Nombre = "Organizador de Cables",  Descripcion = "Kit de gestión de cables para escritorio",     Precio = 19.99m,   Stock = 90, Categoria = "General",        FechaCreacion = new DateTime(2023, 3, 25) },
                new Producto { Id = 40, Nombre = "Soporte para Monitor",   Descripcion = "Brazo articulado para monitor de hasta 32 pulg",Precio = 79.99m,   Stock = 22, Categoria = "General",        FechaCreacion = new DateTime(2023, 6, 11) },

                // ── Fotografía ───────────────────────────────────────────────────────────
                new Producto { Id = 41, Nombre = "Lente 50mm Pro",         Descripcion = "Lente fijo de apertura f/1.8 para retratos",   Precio = 349.00m,  Stock = 11, Categoria = "Fotografía",     FechaCreacion = new DateTime(2023, 5, 20) },
                new Producto { Id = 42, Nombre = "Trípode Profesional",    Descripcion = "Trípode de aluminio con cabezal panorámico",   Precio = 99.50m,   Stock = 19, Categoria = "Fotografía",     FechaCreacion = new DateTime(2023, 7, 28) },
                new Producto { Id = 43, Nombre = "Flash Externo",          Descripcion = "Flash de estudio con pantalla de control",     Precio = 179.99m,  Stock = 7,  Categoria = "Fotografía",     FechaCreacion = new DateTime(2023, 9, 14) },
                new Producto { Id = 44, Nombre = "Cámara Mirrorless Pro",  Descripcion = "Cámara con pantalla abatible y 4K a 60fps",    Precio = 1599.00m, Stock = 3,  Categoria = "Fotografía",     FechaCreacion = new DateTime(2023, 10, 5) },
                new Producto { Id = 45, Nombre = "Mochila para Cámara",    Descripcion = "Bolso impermeable con compartimentos acolchados",Precio = 89.99m,  Stock = 28, Categoria = "Fotografía",     FechaCreacion = new DateTime(2022, 12, 20) },

                // ── Energía ──────────────────────────────────────────────────────────────
                new Producto { Id = 46, Nombre = "UPS 1200VA",             Descripcion = "Sistema de alimentación ininterrumpida para PC", Precio = 180.00m,  Stock = 10, Categoria = "Energía",        FechaCreacion = new DateTime(2023, 3, 3) },
                new Producto { Id = 47, Nombre = "Power Bank 20000mAh",    Descripcion = "Batería externa de carga rápida PD 45W",        Precio = 59.75m,   Stock = 40, Categoria = "Energía",        FechaCreacion = new DateTime(2023, 4, 30) },
                new Producto { Id = 48, Nombre = "Regleta Inteligente",    Descripcion = "Regleta con protección y control por app",      Precio = 44.99m,   Stock = 33, Categoria = "Energía",        FechaCreacion = new DateTime(2023, 8, 22) },
                new Producto { Id = 49, Nombre = "Cargador Multipuerto",   Descripcion = "Cargador de pared con 4 puertos USB",           Precio = 29.00m,   Stock = 65, Categoria = "Energía",        FechaCreacion = new DateTime(2023, 6, 6) },
                new Producto { Id = 50, Nombre = "Batería para Laptop",    Descripcion = "Batería de repuesto compatible con varias marcas",Precio = 75.51m,  Stock = 15, Categoria = "Energía",        FechaCreacion = new DateTime(2023, 9, 9) },

                // ── Extras para cubrir casos edge ────────────────────────────────────────
                new Producto { Id = 51, Nombre = "Limpiador de Pantalla",  Descripcion = "Kit de limpieza para pantalla y teclado",       Precio = 12.00m,   Stock = 5,  Categoria = "General",        FechaCreacion = new DateTime(2023, 2, 2) },
                new Producto { Id = 52, Nombre = "Alfombrilla XL",         Descripcion = "Alfombrilla de escritorio tamaño extendido",    Precio = 25.51m,   Stock = 42, Categoria = "General",        FechaCreacion = new DateTime(2023, 7, 7) },
                new Producto { Id = 53, Nombre = "Lector de Tarjetas",     Descripcion = "Lector multiformato SD, MicroSD y CF",          Precio = 18.99m,   Stock = 37, Categoria = "Periféricos",    FechaCreacion = new DateTime(2023, 5, 5) },
                new Producto { Id = 54, Nombre = "Convertidor HDMI",       Descripcion = "Adaptador HDMI a VGA con audio incorporado",    Precio = 15.00m,   Stock = 55, Categoria = "Periféricos",    FechaCreacion = new DateTime(2023, 10, 10) },
                new Producto { Id = 55, Nombre = "Laptop Stand Pro",       Descripcion = "Soporte plegable de aluminio para laptops",     Precio = 49.00m,   Stock = 48, Categoria = "General",        FechaCreacion = new DateTime(2022, 12, 20) }
            };
        }
    }
}
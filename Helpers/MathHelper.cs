namespace Practica_LINQ_CI.Helpers
{
    /// <summary>
    /// Contiene utilidades matemáticas auxiliares.
    /// SRP: Esta clase solo se encarga de operaciones matemáticas de apoyo.
    /// </summary>
    public static class MathHelper
    {
        /// <summary>
        /// Determina si un número entero es primo.
        /// </summary>
        public static bool EsPrimo(int numero)
        {
            if (numero < 2) return false;
            if (numero == 2) return true;
            if (numero % 2 == 0) return false;

            for (int i = 3; i <= Math.Sqrt(numero); i += 2)
            {
                if (numero % i == 0) return false;
            }

            return true;
        }
    }
}
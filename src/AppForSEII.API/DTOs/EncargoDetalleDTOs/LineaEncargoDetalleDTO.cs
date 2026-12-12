using System;
using AppForSEII.API.Models;

namespace AppForSEII.API.DTOs.EncargoDetalleDTOs
{
    // DTO de salida con los datos de una línea del encargo realizado (paso 7 del caso de uso):
    // qué pieza se encargó, con qué material, cuántas unidades y a qué precio.
    public class LineaEncargoDetalleDTO
    {
        public string NombrePieza { get; set; }

        public CategoriaPieza Categoria { get; set; }

        // Peso en gramos de una unidad de la pieza
        public decimal Peso { get; set; }

        public string Material { get; set; }

        public int Cantidad { get; set; }

        public decimal PrecioUnidad { get; set; }

        public decimal Subtotal { get; set; }

        // Constructor parametrizado obligatorio según la rúbrica (se usa en la proyección .Select del GET y en las pruebas)
        public LineaEncargoDetalleDTO(string nombrePieza, CategoriaPieza categoria, decimal peso, string material,
            int cantidad, decimal precioUnidad, decimal subtotal)
        {
            NombrePieza = nombrePieza;
            Categoria = categoria;
            Peso = peso;
            Material = material;
            Cantidad = cantidad;
            PrecioUnidad = precioUnidad;
            Subtotal = subtotal;
        }

        // Equals obligatorio según la rúbrica: compara dos líneas por el valor de sus propiedades
        public override bool Equals(object? obj)
        {
            return obj is LineaEncargoDetalleDTO dTO &&
                   NombrePieza == dTO.NombrePieza &&
                   Categoria == dTO.Categoria &&
                   Peso == dTO.Peso &&
                   Material == dTO.Material &&
                   Cantidad == dTO.Cantidad &&
                   PrecioUnidad == dTO.PrecioUnidad &&
                   Subtotal == dTO.Subtotal;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(NombrePieza, Categoria, Peso, Material, Cantidad, PrecioUnidad, Subtotal);
        }
    }
}

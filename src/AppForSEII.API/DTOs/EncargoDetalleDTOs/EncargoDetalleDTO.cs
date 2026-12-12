using System;
using System.Collections.Generic;
using System.Linq;
using AppForSEII.API.Models;

namespace AppForSEII.API.DTOs.EncargoDetalleDTOs
{
    // DTO de salida del método GET GetEncargo: datos del encargo realizado que se muestran en el paso 7
    // (datos del cliente, método de pago, fecha, piezas encargadas con su material y precios, y precio total).
    public class EncargoDetalleDTO
    {
        public int Id { get; set; }

        public string NombreCliente { get; set; }

        public string ApellidosCliente { get; set; }

        public string DireccionEnvio { get; set; }

        public string NumeroTelefono { get; set; }

        public string Descripcion { get; set; }

        public MetodoPago MetodoPago { get; set; }

        public DateTime FechaEncargo { get; set; }

        public decimal PrecioTotal { get; set; }

        public IList<LineaEncargoDetalleDTO> LineasEncargo { get; set; }

        // Constructor parametrizado obligatorio según la rúbrica (se usa en la proyección .Select del GET y en las pruebas)
        public EncargoDetalleDTO(int id, string nombreCliente, string apellidosCliente, string direccionEnvio,
            string numeroTelefono, string descripcion, MetodoPago metodoPago, DateTime fechaEncargo,
            decimal precioTotal, IList<LineaEncargoDetalleDTO> lineasEncargo)
        {
            Id = id;
            NombreCliente = nombreCliente;
            ApellidosCliente = apellidosCliente;
            DireccionEnvio = direccionEnvio;
            NumeroTelefono = numeroTelefono;
            Descripcion = descripcion;
            MetodoPago = metodoPago;
            FechaEncargo = fechaEncargo;
            PrecioTotal = precioTotal;
            LineasEncargo = lineasEncargo;
        }

        // Equals obligatorio según la rúbrica. Las líneas se comparan elemento a elemento con SequenceEqual.
        public override bool Equals(object? obj)
        {
            return obj is EncargoDetalleDTO dTO &&
                   Id == dTO.Id &&
                   NombreCliente == dTO.NombreCliente &&
                   ApellidosCliente == dTO.ApellidosCliente &&
                   DireccionEnvio == dTO.DireccionEnvio &&
                   NumeroTelefono == dTO.NumeroTelefono &&
                   Descripcion == dTO.Descripcion &&
                   MetodoPago == dTO.MetodoPago &&
                   FechaEncargo == dTO.FechaEncargo &&
                   PrecioTotal == dTO.PrecioTotal &&
                   LineasEncargo.SequenceEqual(dTO.LineasEncargo);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, NombreCliente, ApellidosCliente, DireccionEnvio, NumeroTelefono, MetodoPago, FechaEncargo, PrecioTotal);
        }
    }
}

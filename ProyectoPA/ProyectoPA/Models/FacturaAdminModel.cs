using System;
namespace ProyectoPA.Models { public class FacturaAdminModel {
public int Id { get; set; }
public DateTime Fecha { get; set; }
public string Detalle { get; set; }
public decimal Subtotal { get; set; }
public decimal Impuestos { get; set; }
public decimal Total { get; set; }
public int IdEstado { get; set; }
} }
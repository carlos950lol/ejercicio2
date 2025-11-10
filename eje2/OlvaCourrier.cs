using System;

namespace eje2
{
    internal class OlvaCourier : IProveedorEnvio
    {
        public void SolicitarRecojo(string datosPaquete)
        {
            Console.WriteLine($"[Olva API] Petición de recojo generada: {datosPaquete}");
        }
    }
}
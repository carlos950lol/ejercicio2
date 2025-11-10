using System;

namespace eje2
{
    internal class RappiEnvios : IProveedorEnvio
    {
        public void SolicitarRecojo(string datosPaquete)
        {
            Console.WriteLine($"[Rappi API] Solicitud enviada con datos: {datosPaquete}");
        }
    }
}
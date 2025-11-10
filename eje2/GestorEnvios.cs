namespace eje2
{
    internal abstract class GestorEnvios
    {
        public abstract IProveedorEnvio CrearProveedor();
        public void ProcesarEnvio(string datosInternos)
        {
            Console.WriteLine("Procesando envío en el sistema...");
            IProveedorEnvio proveedor = CrearProveedor();
            proveedor.SolicitarRecojo(datosInternos);
        }
    }
}
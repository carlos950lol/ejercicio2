namespace eje2
{
    internal class GestorOlva : GestorEnvios
    {
        public override IProveedorEnvio CrearProveedor()
        {
            return new OlvaCourier();
        }
    }
}
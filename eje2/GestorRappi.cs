namespace eje2
{
    internal class GestorRappi : GestorEnvios
    {
        public override IProveedorEnvio CrearProveedor()
        {
            return new RappiEnvios();
        }
    }
}
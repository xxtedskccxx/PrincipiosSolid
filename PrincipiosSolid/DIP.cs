namespace PrincipiosSolid
{
    public interface IServicioDeCorreo
    {
        void Enviar(string destino, string mensaje);
    }

    public class SmtpCliente : IServicioDeCorreo
    {
        public void Enviar(string destino, string mensaje)
        {
            // Lógica para enviar correo
        }
    }

    public class EnvioDeCorreo
    {
        private IServicioDeCorreo _servicioCorreo;

        public EnvioDeCorreo(IServicioDeCorreo servicioCorreo)
        {
            _servicioCorreo = servicioCorreo;
        }

        public void EnviarCorreo(string destino, string mensaje)
        {
            _servicioCorreo.Enviar(destino, mensaje);
        }
    }
}
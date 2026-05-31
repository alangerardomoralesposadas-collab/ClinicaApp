namespace ClinicaApp
{

    public interface IAgendable
    {
        void Agendar(Cita cita);
        void Cancelar(string idCita);
    }
}

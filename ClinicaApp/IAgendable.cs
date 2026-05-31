namespace ClinicaApp
{
    // Interfaz que deben implementar las clases que pueden agendar citas
    public interface IAgendable
    {
        void Agendar(Cita cita);
        void Cancelar(string idCita);
    }
}

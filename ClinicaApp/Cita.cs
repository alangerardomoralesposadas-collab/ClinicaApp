namespace ClinicaApp
{
    // Representa una cita médica entre un paciente y un doctor
    public class Cita
    {
        private string idCita;
        private DateTime fechaHora;
        private string motivo;
        private EstadoCita estado;
        private Paciente paciente;
        private Doctor doctor;

        public Cita(DateTime fechaHora, string motivo, Paciente paciente, Doctor doctor)
        {
            if (fechaHora < DateTime.Now)
                throw new ArgumentException("No puedes agendar citas en el pasado.");
            if (string.IsNullOrWhiteSpace(motivo))
                throw new ArgumentException("El motivo de la cita no puede estar vacío.");

            this.idCita    = Guid.NewGuid().ToString().Substring(0, 8).ToUpper();
            this.fechaHora = fechaHora;
            this.motivo    = motivo;
            this.paciente  = paciente;
            this.doctor    = doctor;
            this.estado    = EstadoCita.Pendiente;
        }

        // Propiedades de solo lectura
        public string    IdCita    => idCita;
        public DateTime  FechaHora => fechaHora;
        public string    Motivo    => motivo;
        public EstadoCita Estado   => estado;
        public Paciente  Paciente  => paciente;
        public Doctor    Doctor    => doctor;

        // Cambia el estado de la cita
        public void Confirmar()
        {
            if (estado != EstadoCita.Pendiente)
                throw new InvalidOperationException("Solo se pueden confirmar citas pendientes.");
            estado = EstadoCita.Confirmada;
            Console.WriteLine($"Cita {idCita} confirmada.");
        }

        public void Cancelar()
        {
            if (estado == EstadoCita.Completada)
                throw new InvalidOperationException("No puedes cancelar una cita ya completada.");
            estado = EstadoCita.Cancelada;
            Console.WriteLine($"Cita {idCita} cancelada.");
        }

        public void Completar()
        {
            estado = EstadoCita.Completada;
            Console.WriteLine($"Cita {idCita} marcada como completada.");
        }

        // Muestra la información de la cita en consola
        public void MostrarInfo()
        {
            Console.WriteLine($"ID      : {idCita}");
            Console.WriteLine($"Fecha   : {fechaHora:dd/MM/yyyy HH:mm}");
            Console.WriteLine($"Motivo  : {motivo}");
            Console.WriteLine($"Estado  : {estado}");
            Console.WriteLine($"Paciente: {paciente.Nombre}");
            Console.WriteLine($"Doctor  : {doctor.Nombre} ({doctor.Especialidad})");
        }
    }
}

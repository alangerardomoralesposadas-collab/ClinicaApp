namespace ClinicaApp
{

    public class GestorCitas
    {

        private static GestorCitas instancia;
        private List<Cita> listaCitas;

   
        private GestorCitas()
        {
            listaCitas = new List<Cita>();
        }

 
        public static GestorCitas GetInstancia()
        {
            if (instancia == null)
                instancia = new GestorCitas();
            return instancia;
        }


        public void AgendarCita(Cita nuevaCita)
        {
            foreach (var cita in listaCitas)
            {
                bool mismoDr   = cita.Doctor.Nombre == nuevaCita.Doctor.Nombre;
                bool mismaHora = cita.FechaHora == nuevaCita.FechaHora;
                bool activa    = cita.Estado != EstadoCita.Cancelada;

                if (mismoDr && mismaHora && activa)
                    throw new CitaDuplicadaException(
                        $"El doctor {nuevaCita.Doctor.Nombre} ya tiene una cita a las {nuevaCita.FechaHora:HH:mm}.",
                        cita.IdCita);
            }

            listaCitas.Add(nuevaCita);
            nuevaCita.Doctor.Agendar(nuevaCita);
            Console.WriteLine($"Cita {nuevaCita.IdCita} agendada correctamente.");
        }

 
        public void CancelarCita(string idCita)
        {
            var cita = BuscarPorId(idCita);
            if (cita == null)
            {
                Console.WriteLine($"No se encontró la cita {idCita}.");
                return;
            }
            cita.Cancelar();
        }


        public List<Cita> ObtenerCitasPorPaciente(string nombrePaciente)
        {
            return listaCitas.FindAll(c =>
                c.Paciente.Nombre.ToLower().Contains(nombrePaciente.ToLower()));
        }


        public void MostrarTodasLasCitas()
        {
            if (listaCitas.Count == 0)
            {
                Console.WriteLine("No hay citas registradas.");
                return;
            }
            Console.WriteLine($"=== Total de citas: {listaCitas.Count} ===");
            foreach (var cita in listaCitas)
            {
                Console.WriteLine($"  [{cita.Estado}] {cita.FechaHora:dd/MM/yyyy HH:mm} — {cita.Paciente.Nombre} con Dr. {cita.Doctor.Nombre}");
            }
        }


        private Cita BuscarPorId(string idCita)
        {
            return listaCitas.Find(c => c.IdCita == idCita);
        }


        public IReadOnlyList<Cita> Citas => listaCitas.AsReadOnly();
    }
}

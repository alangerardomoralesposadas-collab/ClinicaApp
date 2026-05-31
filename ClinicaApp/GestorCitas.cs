namespace ClinicaApp
{
    // GestorCitas es un Singleton: solo puede existir UNA instancia en todo el sistema
    public class GestorCitas
    {
        // Instancia única (patrón Singleton)
        private static GestorCitas instancia;
        private List<Cita> listaCitas;

        // Constructor privado: nadie puede hacer "new GestorCitas()" desde fuera
        private GestorCitas()
        {
            listaCitas = new List<Cita>();
        }

        // Método estático que retorna siempre la misma instancia
        public static GestorCitas GetInstancia()
        {
            if (instancia == null)
                instancia = new GestorCitas();
            return instancia;
        }

        // Agrega una cita validando que no esté duplicada (mismo doctor, misma hora)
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

        // Cancela una cita por su ID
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

        // Devuelve todas las citas de un paciente específico
        public List<Cita> ObtenerCitasPorPaciente(string nombrePaciente)
        {
            return listaCitas.FindAll(c =>
                c.Paciente.Nombre.ToLower().Contains(nombrePaciente.ToLower()));
        }

        // Muestra todas las citas registradas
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

        // Búsqueda interna por ID
        private Cita BuscarPorId(string idCita)
        {
            return listaCitas.Find(c => c.IdCita == idCita);
        }

        // Propiedad para ver la lista (solo lectura desde fuera)
        public IReadOnlyList<Cita> Citas => listaCitas.AsReadOnly();
    }
}

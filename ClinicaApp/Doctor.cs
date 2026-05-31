namespace ClinicaApp
{
    // Doctor hereda de Persona y tiene su propia agenda de citas
    public class Doctor : Persona
    {
        private string especialidad;
        private string cedulaProfesional;
        private List<Cita> citasAsignadas;

        public Doctor(string nombre, string curp, int edad, string especialidad, string cedula)
            : base(nombre, curp, edad)
        {
            this.especialidad      = especialidad;
            this.cedulaProfesional = cedula;
            this.citasAsignadas    = new List<Cita>();
        }

        // Propiedades
        public string Especialidad
        {
            get { return especialidad; }
            set { especialidad = value; }
        }
        public string CedulaProfesional => cedulaProfesional;
        public List<Cita> CitasAsignadas => citasAsignadas;

        // Polimorfismo: implementación propia de MostrarInfo
        public override void MostrarInfo()
        {
            Console.WriteLine("===== DOCTOR =====");
            Console.WriteLine($"Nombre       : {nombre}");
            Console.WriteLine($"Especialidad : {especialidad}");
            Console.WriteLine($"Cédula       : {cedulaProfesional}");
            Console.WriteLine($"Citas hoy    : {citasAsignadas.Count}");
            Console.WriteLine("==================");
        }

        // Agrega una cita a la agenda del doctor
        public override void Agendar(Cita cita)
        {
            citasAsignadas.Add(cita);
            Console.WriteLine($"Dr. {nombre}: cita {cita.IdCita} añadida a su agenda.");
        }

        // Muestra la agenda del doctor
        public void VerAgenda()
        {
            if (citasAsignadas.Count == 0)
            {
                Console.WriteLine($"Dr. {nombre} no tiene citas asignadas.");
                return;
            }
            Console.WriteLine($"=== Agenda de Dr. {nombre} ===");
            foreach (var cita in citasAsignadas)
            {
                Console.WriteLine($"  [{cita.Estado}] {cita.FechaHora:dd/MM/yyyy HH:mm} — {cita.Motivo}");
            }
        }
    }
}

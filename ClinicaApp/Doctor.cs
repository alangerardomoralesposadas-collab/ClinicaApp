namespace ClinicaApp
{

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


        public string Especialidad
        {
            get { return especialidad; }
            set { especialidad = value; }
        }
        public string CedulaProfesional => cedulaProfesional;
        public List<Cita> CitasAsignadas => citasAsignadas;


        public override void MostrarInfo()
        {
            Console.WriteLine("===== DOCTOR =====");
            Console.WriteLine($"Nombre       : {nombre}");
            Console.WriteLine($"Especialidad : {especialidad}");
            Console.WriteLine($"Cédula       : {cedulaProfesional}");
            Console.WriteLine($"Citas hoy    : {citasAsignadas.Count}");
            Console.WriteLine("==================");
        }


        public override void Agendar(Cita cita)
        {
            citasAsignadas.Add(cita);
            Console.WriteLine($"Dr. {nombre}: cita {cita.IdCita} añadida a su agenda.");
        }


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

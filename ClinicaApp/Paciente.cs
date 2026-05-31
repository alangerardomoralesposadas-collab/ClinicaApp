namespace ClinicaApp
{
    // Paciente hereda todo de Persona y agrega su propia lógica
    public class Paciente : Persona
    {
        private string idPaciente;
        private string seguro;
        private List<Expediente> historialMedico;

        public Paciente(string nombre, string curp, int edad, string seguro)
            : base(nombre, curp, edad)
        {
            this.idPaciente      = Guid.NewGuid().ToString().Substring(0, 8).ToUpper();
            this.seguro          = seguro;
            this.historialMedico = new List<Expediente>();
        }

        // Propiedades
        public string IdPaciente  => idPaciente;
        public string Seguro
        {
            get { return seguro; }
            set { seguro = value; }
        }
        public List<Expediente> HistorialMedico => historialMedico;

        // Polimorfismo: implementación propia de MostrarInfo
        public override void MostrarInfo()
        {
            Console.WriteLine("===== PACIENTE =====");
            Console.WriteLine($"ID       : {idPaciente}");
            Console.WriteLine($"Nombre   : {nombre}");
            Console.WriteLine($"CURP     : {curp}");
            Console.WriteLine($"Edad     : {edad} años");
            Console.WriteLine($"Seguro   : {seguro}");
            Console.WriteLine($"Expedientes: {historialMedico.Count}");
            Console.WriteLine("====================");
        }

        // Agrega un expediente al historial del paciente
        public void AgregarExpediente(Expediente expediente)
        {
            if (expediente == null)
                throw new ArgumentNullException("El expediente no puede ser nulo.");

            historialMedico.Add(expediente);
            Console.WriteLine($"Expediente {expediente.IdExpediente} agregado al paciente {nombre}.");
        }

        // Muestra todo el historial médico
        public void VerHistorial()
        {
            if (historialMedico.Count == 0)
            {
                Console.WriteLine($"{nombre} no tiene expedientes registrados.");
                return;
            }
            foreach (var exp in historialMedico)
            {
                Console.WriteLine(exp.GenerarResumen());
            }
        }
    }
}

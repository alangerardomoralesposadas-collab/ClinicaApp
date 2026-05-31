namespace ClinicaApp
{
    // Clase base abstracta — nadie puede instanciar "Persona" directamente
    public abstract class Persona : IAgendable, IReportable
    {
        // Encapsulamiento: atributos protegidos, accesibles solo en clases hijas
        protected string nombre;
        protected string curp;
        protected int edad;

        // Constructor
        protected Persona(string nombre, string curp, int edad)
        {
            this.nombre = nombre;
            this.curp   = curp;
            this.edad   = edad;
        }

        // Propiedades públicas (getters y setters)
        public string Nombre
        {
            get { return nombre; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El nombre no puede estar vacío.");
                nombre = value;
            }
        }

        public string Curp
        {
            get { return curp; }
            set { curp = value; }
        }

        public int Edad
        {
            get { return edad; }
            set
            {
                if (value < 0 || value > 120)
                    throw new ArgumentException("Edad no válida.");
                edad = value;
            }
        }

        // Método abstracto: cada subclase DEBE implementarlo (polimorfismo)
        public abstract void MostrarInfo();

        // Implementación de IAgendable — las subclases pueden sobreescribir
        public virtual void Agendar(Cita cita)
        {
            Console.WriteLine($"{nombre} agendó la cita: {cita.IdCita}");
        }

        public virtual void Cancelar(string idCita)
        {
            Console.WriteLine($"{nombre} canceló la cita: {idCita}");
        }

        // Implementación de IReportable
        public virtual string GenerarReporte()
        {
            return $"Persona: {nombre} | CURP: {curp} | Edad: {edad}";
        }

        public virtual void ExportarDatos(string rutaArchivo)
        {
            // TODO: implementar exportación
            Console.WriteLine($"Exportando datos de {nombre} a {rutaArchivo}...");
        }
    }
}

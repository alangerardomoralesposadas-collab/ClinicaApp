namespace ClinicaApp
{

    public class Recepcionista : Persona
    {
        private string turno;          
        private string nombreUsuario;
        private string contrasena;

        public Recepcionista(string nombre, string curp, int edad, string turno, string usuario, string contrasena)
            : base(nombre, curp, edad)
        {
            this.turno         = turno;
            this.nombreUsuario = usuario;
            this.contrasena    = contrasena;
        }


        public string Turno         => turno;
        public string NombreUsuario => nombreUsuario;

 
        public override void MostrarInfo()
        {
            Console.WriteLine("===== RECEPCIONISTA =====");
            Console.WriteLine($"Nombre  : {nombre}");
            Console.WriteLine($"Turno   : {turno}");
            Console.WriteLine($"Usuario : {nombreUsuario}");
            Console.WriteLine("=========================");
        }


        public Paciente RegistrarPaciente(string nombre, string curp, int edad, string seguro)
        {
            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(curp))
                throw new ArgumentException("Datos del paciente incompletos.");

            var paciente = new Paciente(nombre, curp, edad, seguro);
            Console.WriteLine($"Recepcionista {this.nombre} registró al paciente {nombre} (ID: {paciente.IdPaciente}).");
            return paciente;
        }


        public bool ValidarAcceso(string usuario, string pass)
        {
            return this.nombreUsuario == usuario && this.contrasena == pass;
        }
    }
}

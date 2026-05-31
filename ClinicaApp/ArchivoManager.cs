namespace ClinicaApp
{
    public class ArchivoManager
    {
        private string rutaBase;
        private string formato;

        public ArchivoManager(string rutaBase, string formato = "txt")
        {
            this.rutaBase = rutaBase;
            this.formato  = formato;

            if (!Directory.Exists(rutaBase))
                Directory.CreateDirectory(rutaBase);
        }
        public void GuardarPacientes(List<Paciente> pacientes)
        {
            string ruta = Path.Combine(rutaBase, $"pacientes.{formato}");
            try
            {
                var lineas = new List<string>();
                foreach (var p in pacientes)
                    lineas.Add($"{p.IdPaciente}|{p.Nombre}|{p.Curp}|{p.Edad}|{p.Seguro}");

                File.WriteAllLines(ruta, lineas);
                Console.WriteLine($"Pacientes guardados en {ruta}.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al guardar pacientes: {ex.Message}");
            }
        }
        public List<Paciente> CargarPacientes()
        {
            string ruta   = Path.Combine(rutaBase, $"pacientes.{formato}");
            var pacientes = new List<Paciente>();

            if (!File.Exists(ruta))
            {
                Console.WriteLine("No se encontró el archivo de pacientes.");
                return pacientes;
            }

            try
            {
                foreach (var linea in File.ReadAllLines(ruta))
                {
                    var partes = linea.Split('|');
                    if (partes.Length < 5) continue;

                    var p = new Paciente(
                        nombre: partes[1],
                        curp:   partes[2],
                        edad:   int.Parse(partes[3]),
                        seguro: partes[4]);

                    pacientes.Add(p);
                }
                Console.WriteLine($"{pacientes.Count} pacientes cargados.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al cargar pacientes: {ex.Message}");
            }

            return pacientes;
        }
        public void GuardarLogCitas(IReadOnlyList<Cita> citas)
        {
            string ruta = Path.Combine(rutaBase, $"citas_log.{formato}");
            try
            {
                var lineas = new List<string>();
                foreach (var c in citas)
                    lineas.Add($"{c.IdCita}|{c.FechaHora:yyyy-MM-dd HH:mm}|{c.Estado}|{c.Paciente.Nombre}|{c.Doctor.Nombre}|{c.Motivo}");

                File.WriteAllLines(ruta, lineas);
                Console.WriteLine($"Log de citas guardado en {ruta}.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al guardar log de citas: {ex.Message}");
            }
        }
    }
}

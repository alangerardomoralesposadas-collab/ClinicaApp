namespace ClinicaApp
{
    // Expediente médico de un paciente (generado tras una consulta)
    public class Expediente
    {
        private string idExpediente;
        private string diagnostico;
        private string tratamiento;
        private DateTime fechaCreacion;
        private string archivoPDF;   // Ruta donde se guarda el archivo

        public Expediente(string diagnostico, string tratamiento)
        {
            if (string.IsNullOrWhiteSpace(diagnostico))
                throw new ArgumentException("El diagnóstico no puede estar vacío.");

            this.idExpediente  = Guid.NewGuid().ToString().Substring(0, 8).ToUpper();
            this.diagnostico   = diagnostico;
            this.tratamiento   = tratamiento;
            this.fechaCreacion = DateTime.Now;
            this.archivoPDF    = string.Empty;
        }

        // Propiedades
        public string   IdExpediente  => idExpediente;
        public string   Diagnostico   => diagnostico;
        public string   Tratamiento   => tratamiento;
        public DateTime FechaCreacion => fechaCreacion;
        public string   ArchivoPDF
        {
            get { return archivoPDF; }
            set { archivoPDF = value; }
        }

        // Genera un resumen breve del expediente
        public string GenerarResumen()
        {
            return $"[{idExpediente}] {fechaCreacion:dd/MM/yyyy} — Dx: {diagnostico} | Tx: {tratamiento}";
        }

        // Guarda el expediente como archivo de texto
        public void GuardarArchivo(string rutaBase)
        {
            archivoPDF = Path.Combine(rutaBase, $"Expediente_{idExpediente}.txt");
            try
            {
                File.WriteAllText(archivoPDF,
                    $"ID Expediente : {idExpediente}\n" +
                    $"Fecha         : {fechaCreacion:dd/MM/yyyy HH:mm}\n" +
                    $"Diagnóstico   : {diagnostico}\n" +
                    $"Tratamiento   : {tratamiento}\n");
                Console.WriteLine($"Expediente guardado en: {archivoPDF}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al guardar expediente: {ex.Message}");
            }
        }
    }
}

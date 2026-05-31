namespace ClinicaApp
{
    // Excepción personalizada: se lanza cuando se intenta registrar una cita duplicada
    public class CitaDuplicadaException : Exception
    {
        private string idCitaConflicto;

        public CitaDuplicadaException(string mensaje, string idCitaConflicto)
            : base(mensaje)
        {
            this.idCitaConflicto = idCitaConflicto;
        }

        public string IdCitaConflicto => idCitaConflicto;

        // Override de ToString para mostrar más contexto al capturar la excepción
        public override string ToString()
        {
            return $"[CitaDuplicadaException] {Message} — Conflicto con cita ID: {idCitaConflicto}";
        }
    }
}

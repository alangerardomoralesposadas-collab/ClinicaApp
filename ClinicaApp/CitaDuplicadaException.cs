namespace ClinicaApp
{

    public class CitaDuplicadaException : Exception
    {
        private string idCitaConflicto;

        public CitaDuplicadaException(string mensaje, string idCitaConflicto)
            : base(mensaje)
        {
            this.idCitaConflicto = idCitaConflicto;
        }

        public string IdCitaConflicto => idCitaConflicto;


        public override string ToString()
        {
            return $"[CitaDuplicadaException] {Message} — Conflicto con cita ID: {idCitaConflicto}";
        }
    }
}

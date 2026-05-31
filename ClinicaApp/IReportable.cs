namespace ClinicaApp
{

    public interface IReportable
    {
        string GenerarReporte();
        void ExportarDatos(string rutaArchivo);
    }
}

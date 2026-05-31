namespace ClinicaApp
{
    // Interfaz para clases que pueden generar reportes o exportar datos
    public interface IReportable
    {
        string GenerarReporte();
        void ExportarDatos(string rutaArchivo);
    }
}

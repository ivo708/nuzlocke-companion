using System;
using System.Threading;
using System.Windows.Forms;

namespace BxnnyLocke
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Captura cualquier excepci�n no controlada (hilo de UI y otros hilos) y la deja
            // registrada en bxnnylocke_log.txt en vez de perderse en silencio.
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);

            Application.ThreadException += (s, e) =>
            {
                Logger.LogException("Excepcion no controlada (hilo de UI)", e.Exception);
            };

            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
            {
                if (e.ExceptionObject is Exception ex)
                    Logger.LogException("Excepcion no controlada (fuera del hilo de UI)", ex);
            };

            // Nombre �nico para la aplicaci�n
            using (Mutex mutex = new Mutex(true, "BxnnyLocke_UnicaInstancia"))
            {
                if (!mutex.WaitOne(TimeSpan.Zero, true))
                {
                    MessageBox.Show("La aplicaci�n ya est� en ejecuci�n.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return; // Sale si ya hay otra instancia
                }

                ApplicationConfiguration.Initialize();
                Application.Run(new VistaPrograma());

                // No hace falta ReleaseMutex si usamos 'using', se libera autom�ticamente
            }
        }
    }
}

using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BxnnyLocke
{
    public static class UpdateChecker
    {
        private const string LOCAL_VERSION_FILE = "version.json";
        private const string ERROR_LOG_FILE = "update_error.txt";

        private class VersionInfo
        {
            public string version { get; set; }
            public string fecha { get; set; }
            public string url_descarga { get; set; }
        }

        /// <summary>
        /// Punto de entrada único. Llama a esto desde el Form principal.
        /// </summary>
        public static async Task<bool> Check(VistaPrograma main)
        {
            if (string.IsNullOrWhiteSpace(AppConfig.Current.UpdateUrl))
                return false;

            main.Enabled = false;

            var progressForm = new ProgressPopup();
            progressForm.Show();

            try
            {
                bool actualizando = await Task.Run(() => CheckAndUpdateAsync((etapa, pct) =>
                {
                    progressForm.ReportProgress(etapa, pct);
                }));

                progressForm.Close();

                if (!actualizando)
                    main.Enabled = true;

                return actualizando; // true = se está actualizando y el proceso va a morir
            }
            catch (Exception ex)
            {
                progressForm.Close();
                main.Enabled = true;
                LogError(ex);

                MessageBox.Show(
                    $"No se pudo comprobar actualizaciones:\n{ex.Message}\n\n" +
                    $"Se ha guardado el detalle en {ERROR_LOG_FILE} junto al programa.",
                    "Error de actualización",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false; // fallo al comprobar -> tratamos como "no hay actualización", seguimos normal
            }
        }

        private static void LogError(Exception ex)
        {
            try
            {
                string logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ERROR_LOG_FILE);
                string contenido =
                    $"=== Error de actualización ===\n" +
                    $"Fecha: {DateTime.Now:yyyy-MM-dd HH:mm:ss}\n\n" +
                    ex.ToString() + "\n";

                File.WriteAllText(logPath, contenido);
            }
            catch
            {
                // Si ni siquiera se puede escribir el log (p.ej. carpeta sin permisos de escritura),
                // no queremos que esto provoque un segundo error; simplemente lo ignoramos.
            }
        }

        private static async Task<bool> CheckAndUpdateAsync(Action<string, double> onProgress)
        {
            string appDir = AppDomain.CurrentDomain.BaseDirectory;
            string localVersionPath = Path.Combine(appDir, LOCAL_VERSION_FILE);

            VersionInfo localInfo = ReadLocalVersion(localVersionPath);

            using var http = new HttpClient();
            string json = await http.GetStringAsync(AppConfig.Current.UpdateUrl);
            var remoteInfo = JsonSerializer.Deserialize<VersionInfo>(json);

            if (remoteInfo == null)
                throw new InvalidOperationException(
                    $"El JSON remoto no se pudo interpretar como VersionInfo. Contenido recibido:\n{json}");

            if (string.IsNullOrWhiteSpace(remoteInfo.version))
                throw new InvalidOperationException(
                    $"El JSON remoto no contiene un campo 'version' válido. Contenido recibido:\n{json}");

            if (new Version(remoteInfo.version) <= new Version(localInfo.version))
                return false;

            if (string.IsNullOrWhiteSpace(remoteInfo.url_descarga) ||
                !Uri.TryCreate(remoteInfo.url_descarga, UriKind.Absolute, out _))
            {
                throw new InvalidOperationException(
                    $"url_descarga no es una URL absoluta válida: '{remoteInfo.url_descarga ?? "(null)"}'");
            }

            string tempDir = Path.Combine(Path.GetTempPath(), "update_" + Guid.NewGuid());
            Directory.CreateDirectory(tempDir);
            string zipPath = Path.Combine(tempDir, "parche.zip");

            await DownloadWithProgressAsync(http, remoteInfo.url_descarga, zipPath, onProgress);

            string extractDir = Path.Combine(tempDir, "extracted");
            ExtractWithProgress(zipPath, extractDir, onProgress);

            string newLocalVersionJson = JsonSerializer.Serialize(new VersionInfo
            {
                version = remoteInfo.version,
                fecha = remoteInfo.fecha
            }, new JsonSerializerOptions { WriteIndented = true });

            File.WriteAllText(Path.Combine(extractDir, LOCAL_VERSION_FILE), newLocalVersionJson);

            onProgress?.Invoke("Reiniciando aplicación...", 100);

            string exeName = Process.GetCurrentProcess().MainModule?.ModuleName;
            if (string.IsNullOrWhiteSpace(exeName))
            {
                // Fallback por si MainModule viene null en este entorno concreto.
                exeName = Path.GetFileName(System.Reflection.Assembly.GetExecutingAssembly().Location);
            }

            if (string.IsNullOrWhiteSpace(exeName))
                throw new InvalidOperationException(
                    "No se pudo determinar el nombre del ejecutable (MainModule y Assembly.Location vinieron vacíos).");

            LaunchUpdaterScript(extractDir, appDir, exeName);

            Environment.Exit(0);
            return true;
        }

        private static async Task DownloadWithProgressAsync(
            HttpClient http, string url, string destPath, Action<string, double> onProgress)
        {
            using var response = await http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);
            response.EnsureSuccessStatusCode();

            long? totalBytes = response.Content.Headers.ContentLength;
            using var stream = await response.Content.ReadAsStreamAsync();
            using var fileStream = new FileStream(destPath, FileMode.Create, FileAccess.Write, FileShare.None);

            var buffer = new byte[81920];
            long totalRead = 0;
            int bytesRead;

            while ((bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length)) > 0)
            {
                await fileStream.WriteAsync(buffer, 0, bytesRead);
                totalRead += bytesRead;

                if (totalBytes.HasValue)
                {
                    double pct = (double)totalRead / totalBytes.Value * 100;
                    onProgress?.Invoke("Descargando actualización...", pct);
                }
                else
                {
                    onProgress?.Invoke($"Descargando... {totalRead / 1024 / 1024} MB", -1);
                }
            }
        }

        private static void ExtractWithProgress(
            string zipPath, string extractDir, Action<string, double> onProgress)
        {
            Directory.CreateDirectory(extractDir);

            using var archive = ZipFile.OpenRead(zipPath);
            int totalEntries = archive.Entries.Count;
            int processed = 0;

            foreach (var entry in archive.Entries)
            {
                string destPath = Path.Combine(extractDir, entry.FullName);

                if (string.IsNullOrEmpty(entry.Name))
                {
                    Directory.CreateDirectory(destPath);
                    continue;
                }

                string destDirName = Path.GetDirectoryName(destPath);
                if (!string.IsNullOrEmpty(destDirName))
                    Directory.CreateDirectory(destDirName);

                entry.ExtractToFile(destPath, overwrite: true);

                processed++;
                double pct = (double)processed / totalEntries * 100;
                onProgress?.Invoke("Extrayendo archivos...", pct);
            }
        }

        private static VersionInfo ReadLocalVersion(string path)
        {
            if (!File.Exists(path))
                return new VersionInfo { version = "0.0.0", fecha = "" };

            try
            {
                string json = File.ReadAllText(path);
                var info = JsonSerializer.Deserialize<VersionInfo>(json);

                if (info == null || string.IsNullOrWhiteSpace(info.version))
                    return new VersionInfo { version = "0.0.0", fecha = "" };

                return info;
            }
            catch (JsonException)
            {
                // version.json local corrupto o vacío: lo tratamos como "no hay versión previa"
                // en vez de dejar que reviente más adelante.
                return new VersionInfo { version = "0.0.0", fecha = "" };
            }
        }

        private static void LaunchUpdaterScript(string sourceDir, string destDir, string exeName)
        {
            string scriptPath = Path.Combine(Path.GetTempPath(), "update_script.bat");
            int currentPid = Process.GetCurrentProcess().Id;

            string script = $@"
@echo off
:wait
tasklist /FI ""PID eq {currentPid}"" 2>NUL | find /I ""{currentPid}"" >NUL
if ""%ERRORLEVEL%""==""0"" (
    timeout /t 1 /nobreak >NUL
    goto wait
)
xcopy /E /Y /I ""{sourceDir}\*"" ""{destDir}""
start """" ""{Path.Combine(destDir, exeName)}""
del ""%~f0""
";

            File.WriteAllText(scriptPath, script);

            var psi = new ProcessStartInfo
            {
                FileName = scriptPath,
                CreateNoWindow = true,
                UseShellExecute = false,
                WindowStyle = ProcessWindowStyle.Hidden
            };
            Process.Start(psi);
        }

        /// <summary>
        /// Ventana emergente mínima con barra de progreso y texto de %, generada por código
        /// (sin necesidad de un .Designer.cs aparte).
        /// </summary>
        private class ProgressPopup : Form
        {
            private readonly ProgressBar _progressBar;
            private readonly Label _label;

            public ProgressPopup()
            {
                Text = "Actualizando";
                ClientSize = new Size(380, 90);
                FormBorderStyle = FormBorderStyle.FixedDialog;
                StartPosition = FormStartPosition.CenterScreen;
                MaximizeBox = false;
                MinimizeBox = false;
                ControlBox = false;
                TopMost = true;

                _label = new Label
                {
                    Location = new Point(20, 15),
                    Size = new Size(340, 25),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Text = "Comprobando actualizaciones..."
                };

                _progressBar = new ProgressBar
                {
                    Location = new Point(20, 45),
                    Size = new Size(340, 25),
                    Minimum = 0,
                    Maximum = 100
                };

                Controls.Add(_label);
                Controls.Add(_progressBar);
            }

            private DateTime _ultimaActualizacion = DateTime.MinValue;

            public void ReportProgress(string etapa, double porcentaje)
            {
                if (InvokeRequired)
                {
                    Invoke(new Action(() => ActualizarUI(etapa, porcentaje)));
                    return;
                }

                ActualizarUI(etapa, porcentaje);
            }

            private void ActualizarUI(string etapa, double porcentaje)
            {
                _label.Text = porcentaje >= 0
                    ? $"{etapa} ({porcentaje:0.0}%)"
                    : etapa;

                if (porcentaje >= 0)
                {
                    _progressBar.Style = ProgressBarStyle.Continuous;
                    _progressBar.Value = Math.Min((int)porcentaje, 100);
                }
                else
                {
                    _progressBar.Style = ProgressBarStyle.Marquee;
                }

                _label.Refresh();
                _progressBar.Refresh();
            }
        }
    }
}
// Datos/DatosTareaProgramada.cs
using Entidades;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos.Startup
{
    public class DatosTareaProgramada
    {
        public bool Crear(EntidadStartup entidad)
        {
            try
            {
                // Comando XML para crear la tarea con schtasks
                string xml = $@"<?xml version=""1.0"" encoding=""UTF-16""?>
                    <Task version=""1.2"" xmlns=""http://schemas.microsoft.com/windows/2004/02/mit/task"">
                      <Triggers>
                        <LogonTrigger>
                          <Enabled>true</Enabled>
                        </LogonTrigger>
                      </Triggers>
                      <Principals>
                        <Principal id=""Author"">
                          <LogonType>InteractiveToken</LogonType>
                          <RunLevel>HighestAvailable</RunLevel>
                        </Principal>
                      </Principals>
                      <Settings>
                        <ExecutionTimeLimit>PT0S</ExecutionTimeLimit>
                        <MultipleInstancesPolicy>IgnoreNew</MultipleInstancesPolicy>
                      </Settings>
                      <Actions>
                        <Exec>
                          <Command>{entidad.RutaEjecutable}</Command>
                        </Exec>
                      </Actions>
                    </Task>";

                // Guarda el XML temporal
                string xmlPath = Path.Combine(Path.GetTempPath(), "tarea_globo.xml");
                File.WriteAllText(xmlPath, xml, System.Text.Encoding.Unicode);

                // Crea la tarea con schtasks
                ProcessStartInfo info = new ProcessStartInfo()
                {
                    FileName = "schtasks.exe",
                    Arguments = $"/Create /TN \"{entidad.NombreApp}\" /XML \"{xmlPath}\" /F",
                    Verb = "runas", // Ejecuta como administrador
                    UseShellExecute = true,
                    WindowStyle = ProcessWindowStyle.Hidden
                };

                Process proceso = Process.Start(info);
                proceso.WaitForExit();

                File.Delete(xmlPath); // Limpia el archivo temporal
                return proceso.ExitCode == 0;
            }
            catch { return false; }
        }

        public bool Eliminar(string nombreApp)
        {
            try
            {
                ProcessStartInfo info = new ProcessStartInfo()
                {
                    FileName = "schtasks.exe",
                    Arguments = $"/Delete /TN \"{nombreApp}\" /F",
                    Verb = "runas",
                    UseShellExecute = true,
                    WindowStyle = ProcessWindowStyle.Hidden
                };

                Process proceso = Process.Start(info);
                proceso.WaitForExit();
                return proceso.ExitCode == 0;
            }
            catch { return false; }
        }

        public bool Existe(string nombreApp)
        {
            try
            {
                ProcessStartInfo info = new ProcessStartInfo()
                {
                    FileName = "schtasks.exe",
                    Arguments = $"/Query /TN \"{nombreApp}\"",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    CreateNoWindow = true
                };

                Process proceso = Process.Start(info);
                proceso.WaitForExit();
                return proceso.ExitCode == 0;
            }
            catch { return false; }
        }
    }
}
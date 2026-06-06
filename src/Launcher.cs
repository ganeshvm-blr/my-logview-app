using System;
using System.Diagnostics;
using System.IO;

namespace LogViewerLauncher
{
    class Program
    {
        [STAThread]
        static void Main()
        {
            // Get standard paths
            string userProfile = Environment.GetEnvironmentVariable("USERPROFILE") ?? "";
            
            // Search paths for LogViewer.html
            string[] searchPaths = new string[] {
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "LogViewer.html"),
                Path.Combine(userProfile, "OneDrive - HP Inc", "Desktop", "LogViewer.html"),
                Path.Combine(userProfile, "OneDrive", "Desktop", "LogViewer.html"),
                Path.Combine(userProfile, "Desktop", "LogViewer.html")
            };

            string htmlPath = "";
            foreach (string path in searchPaths)
            {
                if (File.Exists(path))
                {
                    htmlPath = path;
                    break;
                }
            }

            if (string.IsNullOrEmpty(htmlPath))
            {
                // Fallback to current directory or standard Desktop path
                string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                htmlPath = Path.Combine(desktopPath, "LogViewer.html");
            }

            // Edge application path
            string edgePath = @"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe";
            if (!File.Exists(edgePath))
            {
                // Fallback if Edge is not at default 64-bit location
                edgePath = @"C:\Program Files\Microsoft\Edge\Application\msedge.exe";
            }

            if (File.Exists(edgePath) && File.Exists(htmlPath))
            {
                // Launch Edge in App Mode (chromeless, borderless)
                string arguments = string.Format("--app=\"file:///{0}\"", htmlPath.Replace('\\', '/'));
                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = edgePath,
                    Arguments = arguments,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    WindowStyle = ProcessWindowStyle.Hidden
                };
                Process.Start(startInfo);
            }
            else
            {
                // Fallback to system default browser
                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = htmlPath,
                    UseShellExecute = true
                };
                Process.Start(startInfo);
            }
        }
    }
}

using System;
using System.Diagnostics;
using System.IO;
using System.Text;

class RunMeLauncher {
    static int Main(string[] args) {
        try {
            string root = AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\', '/');
            string script = Path.Combine(root, "core", "win", "agy.cmd");
            if (!File.Exists(script)) {
                script = Path.Combine(root, "Windows", "agy.cmd");
            }
            if (!File.Exists(script)) {
                Console.Error.WriteLine("[Error] Launcher script not found at: " + script);
                return 1;
            }

            StringBuilder sb = new StringBuilder();
            sb.Append("/c \"\"").Append(script).Append("\"");
            foreach (string a in args) {
                sb.Append(' ');
                if (a.Length == 0 || a.IndexOfAny(new char[] { ' ', '\t', '"' }) >= 0) {
                    sb.Append('"').Append(a.Replace("\"", "\\\"")).Append('"');
                } else {
                    sb.Append(a);
                }
            }
            sb.Append('"');

            ProcessStartInfo psi = new ProcessStartInfo("cmd.exe", sb.ToString());
            psi.UseShellExecute = false;
            psi.WorkingDirectory = Environment.CurrentDirectory;
            using (Process p = Process.Start(psi)) {
                p.WaitForExit();
                return p.ExitCode;
            }
        } catch (Exception ex) {
            Console.Error.WriteLine("[Error] RUNME.exe failed: " + ex.Message);
            return 1;
        }
    }
}

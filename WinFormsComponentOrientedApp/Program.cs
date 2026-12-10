
using System;
using System.Configuration;
using System.IO;
using System.Windows.Forms;

namespace WinFormsComponentOrientedApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            string role = ReadLicense();

            Application.Run(new FormMain(role));
        }

        private static string ReadLicense()
        {
            string licensePath =
                ConfigurationManager.AppSettings["LicensePath"]
                ?? "license.txt";

            string fullPath = Path.GetFullPath(
                Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    licensePath
                )
            );

            if (!File.Exists(fullPath))
                return "minimal";

            try
            {
                string content = File.ReadAllText(fullPath)
                    .Trim()
                    .ToLowerInvariant();

                if (content == "advanced" ||
                    content == "base" ||
                    content == "minimal")
                {
                    return content;
                }

                return "minimal";
            }
            catch
            {
                return "minimal";
            }
        }
    }
}

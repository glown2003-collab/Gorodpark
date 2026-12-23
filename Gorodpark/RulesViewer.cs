using System;
using System.IO;
using System.Windows.Forms;

namespace Gorodpark
{
    public class RulesViewer
    {
        private readonly string helpDir = Path.Combine(Application.StartupPath, "help");

        public string Load(string fileName)
        {
            var path = Path.Combine(helpDir, fileName);
            return File.Exists(path) ? File.ReadAllText(path) : "Файл не найден: " + path;
        }
    }
}
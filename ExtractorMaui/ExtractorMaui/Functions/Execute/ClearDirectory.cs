using ExtractorMaui.Functions.Data;
using ExtractorMaui.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExtractorMaui.Functions.Execute
{
    internal class ClearDirectory
    {
        private LogsFunctions _log = new();
        public void ClearXDirectory(string path)
        {
            try
            {
                var files = Directory.GetFiles(path);
                string backup = path + "\\Respaldo";
                if (!Directory.Exists(backup))
                {
                    Directory.CreateDirectory(backup);
                }
                foreach (var file in files)
                {
                    string fileName = Path.GetFileName(file); // Solo el nombre del archivo
                    string destiny = Path.Combine(backup, fileName);

                    File.Copy(file, destiny, true);
                    File.Delete(file);
                }
                _log.SaveJson("Exito al borrar el directorio", "DELETE", "SUCCESS");
            }
            catch(Exception ex)
            {
                _log.SaveJson("Fallo al borrar el directorio " + ex.Message, "DELETE", "ERROR");
            }
        }
    }
}

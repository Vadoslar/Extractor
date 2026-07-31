using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace ExtractorMaui.Functions.Execute
{
    internal class CleanCsv
    {
        public void CleanHeader(string pathFile)
        {
            var tempFile = Path.GetTempFileName();
            const int header = 10;
            if (pathFile == null) return;
            using (var reader = new StreamReader(pathFile))
            using (var writer = new StreamWriter(tempFile))
            {
                for (int i = 0; i < header && !reader.EndOfStream; i++)
                {
                    reader.ReadLine();
                }
                while (!reader.EndOfStream)
                {
                    string line = reader.ReadLine();
                    line = line.Replace(",", "");
                    int firstTabIndex = line.IndexOf('\t');
                    if (firstTabIndex != -1)
                    {
                        line = line.Remove(firstTabIndex, 1);
                        line = line.Replace('\t', ';');
                        line = Regex.Replace(line, @"\s{2,}", "");
                    }
                    writer.WriteLine(line);
                }
            }
            File.Delete(pathFile);
            File.Move(tempFile, pathFile);
        }
    }
}

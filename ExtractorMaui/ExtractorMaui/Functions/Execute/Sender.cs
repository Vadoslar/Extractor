using ExtractorMaui.Functions.Data;
using ExtractorMaui.Models;
using ExtractorMaui.Models.List;
using System.Globalization;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Text.Json;

namespace ExtractorMaui.Functions.Execute
{
    internal class Sender
    {
        string currentDirectory = AppDomain.CurrentDomain.BaseDirectory;
        LogsFunctions _log = new();

        public async void VerifyMailAutomate()
        {
            try
            {
                string jsonFilePath = Path.Combine(currentDirectory, "Resources", "Json", "sendFiles.json");
                string jsonData = File.ReadAllText(jsonFilePath);
                DateTime currentTime = DateTime.Now;
                SendFiles sendFilesData = JsonSerializer.Deserialize<SendFiles>(jsonData);
                if (sendFilesData != null && sendFilesData.sendFiles != null)
                    foreach (var sendFile in sendFilesData.sendFiles)
                    {
                        DateTime ExTime = DateTime.Parse(sendFile.ExecutionTime);
                        string Day = sendFile.DayOfWeek.Trim();
                        string SchedTipe = sendFile.ScheduleType.Trim();
                        string Dmonth = sendFile.DayOfMonth.Trim();

                        if (Directory.Exists(sendFile.OutputPath))
                        {
                            var lastFile = new DirectoryInfo(sendFile.OutputPath).GetFiles()
                                .Where(f => f.Name.StartsWith(sendFile.SendFileName, StringComparison.OrdinalIgnoreCase))
                                .OrderByDescending(f => f.LastWriteTime).FirstOrDefault();
                            if (lastFile != null)
                            {
                                string date = DateTime.Now.ToString("yyyyMMdd");
                                string currentDay = new CultureInfo("es-MX").TextInfo.ToTitleCase(
                                    currentTime.ToString("dddd", new CultureInfo("es-MX"))
                                );
                                if (currentTime >= ExTime && currentTime <= ExTime.AddSeconds(30))
                                {
                                    switch (SchedTipe)
                                    {
                                        case "Diario":
                                            SendMailAutomate(sendFile, lastFile.FullName);
                                            break;

                                        case "Semanal":
                                            while (Day == currentDay)
                                            {
                                                SendMailAutomate(sendFile, lastFile.FullName);
                                                break;
                                            }
                                            break;

                                        case "Mensual":
                                            int savedDay = int.Parse(Dmonth);
                                            bool isSameDay = currentTime.Day == savedDay && currentTime.Month == DateTime.Today.Month;
                                            while (isSameDay == true)
                                            {
                                                SendMailAutomate(sendFile, lastFile.FullName);
                                                break;
                                            }
                                            break;
                                        default:
                                            break;
                                    }
                                }
                            }

                        }
                    }
            }
            catch { _log.SaveJson("Fallo al ejecutar el envio de Emails", "EMAIL", "ERROR"); }

        }

        public void SendMail()
        {
            try
            {
                string jsonFilePath = Path.Combine(currentDirectory, "Resources", "Json", "sendFiles.json");
                string jsonData = File.ReadAllText(jsonFilePath);
                var jsFiles = JsonSerializer.Deserialize<SendFiles>(jsonData);
                if (jsFiles != null)
                {
                    foreach (var item in jsFiles.sendFiles)
                    {
                        var lastFile = new DirectoryInfo(item.OutputPath).GetFiles()
                            .Where(f => f.Name.StartsWith(item.SendFileName, StringComparison.OrdinalIgnoreCase))
                            .OrderByDescending(f => f.LastWriteTime).FirstOrDefault();
                        if (lastFile != null)
                        {
                            SendMailAutomate(item, lastFile.FullName);
                        }
                    }
                }
            }
            catch { _log.SaveJson("Fallo al ejecutar el envio de Emails", "EMAIL", "ERROR"); }
        }

        public void SendOneMail(SendFile email)
        {
            try
            {
                var lastFile = new DirectoryInfo(email.OutputPath).GetFiles()
                    .Where(f => f.Name.StartsWith(email.SendFileName, StringComparison.OrdinalIgnoreCase))
                    .OrderByDescending(f => f.LastWriteTime).FirstOrDefault();
                if (lastFile != null)
                {
                    SendMailAutomate(email, lastFile.FullName);
                }

            }
            catch { _log.SaveJson("Fallo al ejecutar el envio del archivo " + email.SendFileName , "EMAIL", "ERROR"); }
        }

        internal void SendMailAutomate(SendFile sendFile, string name)
        {
            try
            {
                var emails = sendFile.Emails.ToList();
                string imagePath = Path.Combine(currentDirectory, "Resources", "Img", "Facturacion-Back.png");
                string linePath = Path.Combine(currentDirectory, "Resources", "Img", "Line.png");
                string cidI = "img1_" + Guid.NewGuid().ToString().Substring(0, 8);
                string cidL = "img2_" + Guid.NewGuid().ToString().Substring(0, 8);

                LinkedResource imagen1 = new LinkedResource(imagePath);
                imagen1.ContentId = cidI;
                imagen1.ContentType.MediaType = "image/png";

                LinkedResource imagen2 = new LinkedResource(linePath);
                imagen2.ContentId = cidL;
                imagen2.ContentType.MediaType = "image/png";

                if (sendFile.SendFileName != "DOCTOS_PENDIENTES_TIMBRAR_")
                {
                    DateTime date = DateTime.Today.AddMonths(-1);
                    string mesEspanol = date.ToString("MMMM", new CultureInfo("es-ES"));
                    string fullPath = name;

                    Attachment attachment = new Attachment(fullPath);
                    MailMessage mail = new MailMessage();
                    mail.Attachments.Add(attachment);


                    mail.From = new MailAddress("");
                    foreach (var email in emails)
                    {
                        mail.To.Add(email);
                    }
                    mail.Subject = "Archivo " + sendFile.SendFileName + " " + mesEspanol + " " + date.Year;
                    string htmlBody = @"
                            <div style='font-family: monospace; max-width: 600px;'>
                                <div style='background: #f8f9fa; padding: 15px; margin-bottom: 20px; border-left: 4px solid #007bff;'>
                                    <strong>Se anexa el archivo del " +
                                                                    sendFile.SendFileName + " con fecha de " + mesEspanol + " del " + date.Year + @"</strong>
                                </div>
    
                                <div>
                                    <img src='cid:" + cidI + @"' style='width: 400px; height: auto;'>
                                </div>
    
                                <div>
                                    <img src='cid:" + cidL + @"' style='width: 400px; height: auto;'>
                                </div>
    
                                <div style='margin-top: 20px; padding: 10px; background: #e9ecef;'>
                                    <small>Este es un correo automático en caso de cualquier duda acudir al H. Departamento de Sistemas</small>
                                </div>
                            </div>";

                    AlternateView htmlView = AlternateView.CreateAlternateViewFromString(htmlBody, Encoding.UTF8, "text/html");
                    htmlView.LinkedResources.Add(imagen1);
                    htmlView.LinkedResources.Add(imagen2);
                    mail.AlternateViews.Add(htmlView);

                    using (SmtpClient smtpClient = new("smtp.office365.com"))
                    {
                        smtpClient.Port = 587; // Puerto SMTP (generalmente 587 para TLS)   
                        smtpClient.Credentials = new NetworkCredential("", "");
                        smtpClient.EnableSsl = true; // Habilitar SSL/TLS
                        smtpClient.Timeout = 600000;

                        try
                        {
                            smtpClient.Send(mail);
                        }
                        catch (Exception)
                        {
                            throw;
                        }
                    }
                }
                else
                {
                    string fullPath = name;
                    Attachment attachment = new Attachment(fullPath);
                    MailMessage mail = new MailMessage();
                    mail.Attachments.Add(attachment);

                    mail.From = new MailAddress("facturacion@grupovida.com");
                    foreach (var email in emails)
                    {
                        mail.To.Add(email);
                    }
                    mail.Subject = "DOCUMENTOS SAP PENDIENTES DE TIMBRADO";

                    string htmlBody = @"
                            <div style='font-family: monospace; max-width: 600px;'>
                                <div style='background: #f8f9fa; padding: 15px; margin-bottom: 20px; border-left: 4px solid #007bff;'>
                                    <strong>⚠️ TIMBREN ⏩ TIMBREN ⏩ TIMBREN ⏩ TIMBREN ⏩ TIMBREN ⚠️</strong><br>
                                    <strong>⚠️ TIMBREN ⏩ TIMBREN ⏩ TIMBREN ⏩ TIMBREN ⏩ TIMBREN ⚠️</strong><br>
                                    <strong>⚠️ TIMBREN ⏩ TIMBREN ⏩ TIMBREN ⏩ TIMBREN ⏩ TIMBREN ⚠️</strong><br>
                                    <strong>⚠️ TIMBREN ⏩ TIMBREN ⏩ TIMBREN ⏩ TIMBREN ⏩ TIMBREN ⚠️</strong>
                                </div>
    
                                <div>
                                    <img src='cid:" + cidI + @"' style='width: 400px; height: auto;'>
                                </div>
    
                                <div>
                                    <img src='cid:" + cidL + @"' style='width: 400px; height: auto;'>
                                </div>
    
                                <div style='margin-top: 20px; padding: 10px; background: #e9ecef;'>
                                    <small>Este es un correo automático en caso de cualquier duda acudir al H. Departamento de Sistemas</small>
                                </div>
                            </div>";

                    AlternateView htmlView = AlternateView.CreateAlternateViewFromString(htmlBody, Encoding.UTF8, "text/html");
                    htmlView.LinkedResources.Add(imagen1);
                    htmlView.LinkedResources.Add(imagen2);
                    mail.AlternateViews.Add(htmlView);

                    using (SmtpClient smtpClient = new("smtp.office365.com"))
                    {
                        smtpClient.Port = 587; // Puerto SMTP (generalmente 587 para TLS)   
                        smtpClient.Credentials = new NetworkCredential("", "");
                        smtpClient.EnableSsl = true; // Habilitar SSL/TLS
                        smtpClient.Timeout = 600000;

                        try
                        {
                            smtpClient.Send(mail);
                        }
                        catch (Exception)
                        {
                            _log.SaveJson("Fallo con el SMTP", "EMAIL", "ERROR");
                            throw;
                        }
                    }
                }
                _log.SaveJson("Exito al ejecutar el envio del archivo " + sendFile.SendFileName , "EMAIL", "SUCCESS");
            }
            catch { _log.SaveJson("Fallo al ejecutar el envio del archivo " + sendFile.SendFileName , "EMAIL", "ERROR"); }
        }
    }
}

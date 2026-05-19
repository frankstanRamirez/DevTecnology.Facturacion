using DevTecnology.Facturacion.AppWebMVC.Models.FacturaElectronica;
using DevTecnology.Facturacion.BL.DTOs;
using DevTecnology.Facturacion.BL.DTOs.FEDTOs;
using DevTecnology.Facturacion.BL.DTOs.SucursalDTOs;
using DevTecnology.Facturacion.EN;
using MailKit;
using MailKit.Net.Smtp;
using MimeKit;
using MimeKit.Text;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;
using static System.Net.WebRequestMethods;

namespace DevTecnology.Facturacion.AppWebMVC.Utils
{
    public class SendMail
    {

        public static void Send(Documento documento, SucursalMantDTO sucursal, byte[] archivo, byte[]? archivoJson = null)
        {
            var config = new ConfigurationBuilder()
           .AddJsonFile("appsettings.json")
           .Build();

            var host = config["SmtpSettings:Host"];
            var port = int.Parse(config["SmtpSettings:Port"]);
            var user = config["SmtpSettings:UserName"];
            var pass = config["SmtpSettings:Password"];

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(sucursal.Nombre, user));
            message.To.Add(new MailboxAddress(documento.Receptor.Nombre, documento.Receptor.Correo));
            message.Subject = $"Notificación de FE - {sucursal.Nombre}";

            var stringHtml =
                $@"<table border=""0"" cellpadding=""0"" cellspacing=""0"" width=""100%"" style=""table-layout: fixed;"">
                    <tr>
    <td bgcolor=""#FFFFFF"">
        <div align=""center"" style=""padding: 0px 15px 0px 15px;"">
            <table border=""0"" cellpadding=""0"" cellspacing=""0"" width=""500"" class=""wrapper"">
                <!-- LOGO/PREHEADER TEXT -->
                <tr>
                    <td style=""padding: 20px 0px 20px 0px;"" class=""logo"">
                        <table border=""0"" cellpadding=""0"" cellspacing=""0"" width=""100%"">
                            <tr>
                                <td bgcolor=""#FFFFFF"" width=""900"" align=""left"">
                                    <a href=""#"" target=""_blank"">
                                        <img alt=""Logo""  src=\"" "" width =""200"" height=""78"" 
                                             style=""display: block; font-family: Helvetica, Arial, sans-serif; color: #000000; font-size: 16px;"" 
                                             border=""0"">
                                    </a>
                                </td>
                                <td bgcolor=""#FFFFFF"" width=""400"" align=""right"" class=""mobile-hide"">
                                    <table border=""0"" cellpadding=""0"" cellspacing=""0"">
                                        <tr>
                                            <td align=""right"" 
                                                style=""padding: 0 0 5px 0; font-size: 14px; font-family: Arial, sans-serif; color: #000000; text-decoration: none;"">
                                                <span style=""color: #000000; text-decoration: none;"">
                                                     <strong>{sucursal.Nombre}</strong><br>Tel:<br>{sucursal.Telefono}
                                                </span>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </div>
    </td>
</tr>

                  </table>
                  <table border=""0"" cellpadding=""0"" cellspacing=""0"" width=""100%"" style=""table-layout: fixed;"">
                    <tr>
                        <td bgcolor=""#ffffff"" align=""center"" style=""padding: 0px 0px 0px 0px;"" class=""section-padding"">
                            <table border=""0"" cellpadding=""0"" cellspacing=""0"" width=""500"" class=""responsive-table"">
                                <tr>
                                    <td>
                                           <!--Imagen-->
                                            <tr>
                                                <td>
                                                    <!-- COPY -->
                                                    <table width=""100%"" border=""0"" cellspacing=""0"" cellpadding=""0"">
                                                        <tr>
                                                            <td align=""center"" style=""font-size: 25px; font-family: Helvetica, Arial, sans-serif; color: #333333; padding-top: 30px;"" class=""padding-copy"">Hola, {documento.Receptor.Nombre}:</td>
                                                        </tr>
                                                        <tr>
                                                            <td align=""center"" style=""padding: 20px 0 0 0; font-size: 16px; line-height: 25px; font-family: Helvetica, Arial, sans-serif; color: #666666;"" class=""padding-copy"">
                                                                Le informamos que su documento ha sido generado exitosamente.
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td align=""center"" style=""padding: 20px 0 0 0; font-size: 16px; line-height: 25px; font-family: Helvetica, Arial, sans-serif; color: #666666;"" class=""padding-copy"">
                                                                Documento emitido por la sucursal: <strong>{sucursal.Nombre}</strong>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <!-- BULLETPROOF BUTTON -->
                                                   <!-- <table width=""100%"" border=""0"" cellspacing=""0"" cellpadding=""0"" class=""mobile-button-container"">
                                                        <tr>
                                                            <td align=""center"" style=""padding: 25px 0 0 0;"" class=""padding-copy"">
                                                                <table border=""0"" cellspacing=""0"" cellpadding=""0"" class=""responsive-table"">
                                                                    <tr>
                                                                        <td align=""center""><a href="""" target=""_blank"" style=""font-size: 16px; font-family: Helvetica, Arial, sans-serif; font-weight: normal; color: #ffffff; text-decoration: none; background-color: #3AA6DB; border-top: 15px solid #3AA6DB; border-bottom: 15px solid #3AA6DB; border-left: 25px solid #3AA6DB; border-right: 25px solid #3AA6DB; border-radius: 3px; -webkit-border-radius: 3px; -moz-border-radius: 3px; display: inline-block;"" class=""mobile-button"">Completar Registro &rarr;</a></td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                    </table> -->
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
                ";
            var emailBody = new MimeKit.BodyBuilder { HtmlBody = stringHtml };

            emailBody.Attachments.Add("comprobante.pdf", archivo);
            if (archivoJson != null)
            {
                emailBody.Attachments.Add("comprobante.json", archivoJson);
            }
            message.Body = emailBody.ToMessageBody();

            using (var client = new SmtpClient())
            {
                client.Connect(host, port, false);
                client.Authenticate(user, pass);

                client.Send(message);
                client.Disconnect(true);
            }
        }

        public static string LoadTemplate(string emailTemplate)
        {
            string baseDir = System.Environment.CurrentDirectory;
            string templateDir = Path.Combine(baseDir, "Files/MailTemplates");
            string templatePath = Path.Combine(templateDir, $"{emailTemplate}.html");
            using FileStream fileStream = new FileStream(templatePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using StreamReader streamReader = new StreamReader(fileStream, Encoding.Default);
            string mailTemplate = streamReader.ReadToEnd();
            streamReader.Close();
            return mailTemplate;
        }
    }
}

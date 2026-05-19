using DevTecnology.Facturacion.AppWebMVC.Models.FacturaElectronica;
using DevTecnology.Facturacion.BL.DTOs.SucursalDTOs;
using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using MimeKit;

namespace DevTecnology.Facturacion.AppWebMVC.Models.Mail
{
    public static class MailHelper
    {
        public static async Task MailSendAsync(Documento documento, SucursalMantDTO sucursal, byte[] archivo, byte[]? archivoJson = null, Controller? controller = null, string consultadte = "")
        {
            var config = new ConfigurationBuilder()
                      .AddJsonFile("appsettings.json")
                      .Build();
            var model = new EmailFacturaModel
            {
                ReceptorNombre = documento.Receptor.Nombre,
                //DocumentoCodigo = documento.CodigoGeneracion,
                SucursalNombre = sucursal.Nombre,
                SucursalTelefono = sucursal.Telefono,
                MensajePersonalizado = "Gracias por su preferencia.",
                BotonUrl = consultadte,
                BotonTexto = "Consultar Documento"
            };

            string emailHtml;

            if (controller != null)
            {
                var renderer = new RazorViewToStringRenderer(
                    controller.HttpContext.RequestServices.GetService<IRazorViewEngine>(),
                    controller.HttpContext.RequestServices.GetService<ITempDataProvider>(),
                    controller.HttpContext.RequestServices
                );

                emailHtml = await renderer.RenderViewToStringAsync(controller, "~/Views/Emails/FeMail.cshtml", model);
            }
            else
            {
                emailHtml = $"<p>Hola {model.ReceptorNombre}, su documento ha sido emitido.</p>";
            }

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(sucursal.Nombre, "correo@miempresa.com"));
            message.To.Add(new MailboxAddress(documento.Receptor.Nombre, documento.Receptor.Correo));
            message.Subject = $"Notificación de FE - {sucursal.Nombre}";

            var builder = new BodyBuilder { HtmlBody = emailHtml };
            builder.Attachments.Add("comprobante.pdf", archivo);
            if (archivoJson != null)
                builder.Attachments.Add("comprobante.json", archivoJson);

            message.Body = builder.ToMessageBody();

            var host = config["SmtpSettings:Host"];
            var port = int.Parse(config["SmtpSettings:Port"]);
            var user = config["SmtpSettings:UserName"];
            var pass = config["SmtpSettings:Password"];

            using var client = new SmtpClient();
            client.Connect(host, port, false);
            client.Authenticate(user, pass);
            client.Send(message);
            client.Disconnect(true);
        }
    }
}

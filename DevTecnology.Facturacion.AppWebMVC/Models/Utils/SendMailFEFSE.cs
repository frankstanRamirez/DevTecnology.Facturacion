using DevTecnology.Facturacion.AppWebMVC.Models.FacturacionElectronica.FEFSE;
using DevTecnology.Facturacion.BL.DTOs.SucursalDTOs;
using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using MimeKit;

namespace DevTecnology.Facturacion.AppWebMVC.Models.Mail
{
    public static class SendMailFEFSE
    {
        public static async Task MailSendAsync(
            Documento documento,
            SucursalMantDTO sucursal,
            byte[] archivo,
            byte[]? archivoJson = null,
            Controller? controller = null,
            string botonUrl = "", byte[]? logoBytes = null 
)
        {
            var config = new ConfigurationBuilder()
                        .AddJsonFile("appsettings.json")
                        .Build();

            var model = new EmailFacturaModel
            {
                ReceptorNombre = documento.SujetoExcluido.Nombre,
                SucursalNombre = sucursal.Nombre,
                SucursalTelefono = sucursal.Telefono,
                MensajePersonalizado = "Su factura ha sido emitida correctamente.",
                BotonUrl = botonUrl,
                BotonTexto = "Consultar Documento",
                LogoBase64 = logoBytes != null ? Convert.ToBase64String(logoBytes) : null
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
                emailHtml = $@"
                    <p>Hola {model.ReceptorNombre},</p>
                    <p>{model.MensajePersonalizado}</p>
                    <p><a href='{model.BotonUrl}'>{model.BotonTexto}</a></p>";
            }

            // Construye el mensaje de correo
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(sucursal.Nombre, "correo@miempresa.com"));
            message.To.Add(new MailboxAddress(documento.SujetoExcluido.Nombre, documento.SujetoExcluido.Correo));
            message.Subject = $"Notificación de FE - {sucursal.Nombre}";

            var builder = new BodyBuilder { HtmlBody = emailHtml };

            // Adjuntos
            builder.Attachments.Add("comprobante.pdf", archivo);
            if (archivoJson != null)
                builder.Attachments.Add("comprobante.json", archivoJson);

            message.Body = builder.ToMessageBody();

            // Configuración SMTP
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

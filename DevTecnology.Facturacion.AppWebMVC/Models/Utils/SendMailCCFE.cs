using DevTecnology.Facturacion.AppWebMVC.Models.FacturacionElectronica;
using DevTecnology.Facturacion.AppWebMVC.Models.FacturacionElectronica.CCFE;
using DevTecnology.Facturacion.BL.DTOs.SucursalDTOs;
using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.Configuration;
using MimeKit;
using System;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.AppWebMVC.Models.Mail
{
    public static class SendMailCCFE
    {
        public static async Task MailSendAsync(
            DocumentoCCFE documento,
            SucursalMantDTO sucursal,
            byte[] archivo,
            byte[]? archivoJson = null,
            Controller? controller = null,
            string botonUrl = "",
            byte[]? logoBytes = null)
        {
            // Carga configuración del SMTP
            var config = new ConfigurationBuilder()
                        .AddJsonFile("appsettings.json")
                        .Build();

            // Modelo para renderizar la plantilla Razor
            var model = new EmailFacturaModel
            {
                ReceptorNombre = documento.Receptor.Nombre,
                SucursalNombre = sucursal.Nombre,
                SucursalTelefono = sucursal.Telefono,
                MensajePersonalizado = "Su comprobante de crédito fiscal ha sido emitido correctamente.",
                BotonUrl = botonUrl,
                BotonTexto = "Consultar Documento",
                LogoBase64 = logoBytes != null ? Convert.ToBase64String(logoBytes) : null
            };

            string emailHtml;

            // Renderizado con Razor (si el Controller está disponible)
            if (controller != null)
            {
                var renderer = new RazorViewToStringRenderer(
                    controller.HttpContext.RequestServices.GetService<IRazorViewEngine>(),
                    controller.HttpContext.RequestServices.GetService<ITempDataProvider>(),
                    controller.HttpContext.RequestServices
                );

                // 👉 Usa una plantilla específica para CCFE
                emailHtml = await renderer.RenderViewToStringAsync(controller, "~/Views/Emails/FEMail.cshtml", model);
            }
            else
            {
                // En caso de envío desde un proceso sin controlador (por ejemplo, background job)
                emailHtml = $@"
                    <p>Hola {model.ReceptorNombre},</p>
                    <p>{model.MensajePersonalizado}</p>
                    <p><a href='{model.BotonUrl}'>{model.BotonTexto}</a></p>";
            }

            // Construir el mensaje de correo
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(sucursal.Nombre, "notificaciones@miempresa.com"));
            message.To.Add(new MailboxAddress(documento.Receptor.Nombre, documento.Receptor.Correo));
            message.Subject = $"Notificación de CCF Electrónico - {sucursal.Nombre}";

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
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
    }
}

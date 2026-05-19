using System;
using System.IO;
using System.Linq;
using Microsoft.AspNetCore.Http;

namespace DevTecnology.Facturacion.AppWebMVC.Models.Helper
{
    public static class ImageHelper
    {
        // Tamaño máximo permitido (2MB)
        private const long MaxFileSize = 2 * 1024 * 1024;

        // Extensiones permitidas
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png" };

        /// <summary>
        /// Convierte un IFormFile a un arreglo de bytes
        /// </summary>
        public static async Task<byte[]?> ConvertirABytesAsync(IFormFile archivo)
        {
            if (archivo == null || archivo.Length == 0)
                return null;

            // Validar extensión
            if (!EsExtensionValida(archivo.FileName))
                throw new InvalidOperationException("Solo se permiten archivos JPG, JPEG o PNG.");

            // Validar tamaño
            if (archivo.Length > MaxFileSize)
                throw new InvalidOperationException($"El archivo excede el tamaño máximo permitido de {MaxFileSize / (1024 * 1024)}MB.");

            using var memoryStream = new MemoryStream();
            await archivo.CopyToAsync(memoryStream);
            return memoryStream.ToArray();
        }

        /// <summary>
        /// Convierte una cadena Base64 a bytes
        /// </summary>
        public static byte[]? ConvertirBase64ABytes(string base64String)
        {
            if (string.IsNullOrWhiteSpace(base64String))
                return null;

            try
            {
                // Remover prefijo si existe (data:image/png;base64,)
                if (base64String.Contains(","))
                {
                    base64String = base64String.Split(',')[1];
                }

                return Convert.FromBase64String(base64String);
            }
            catch (FormatException)
            {
                throw new InvalidOperationException("La cadena Base64 no es válida.");
            }
        }

        /// <summary>
        /// Convierte un arreglo de bytes a Base64
        /// </summary>
        public static string? ConvertirBytesABase64(byte[]? bytes)
        {
            if (bytes == null || bytes.Length == 0)
                return null;

            return Convert.ToBase64String(bytes);
        }

        /// <summary>
        /// Convierte un IFormFile directamente a Base64
        /// </summary>
        public static async Task<string?> ConvertirABase64Async(IFormFile archivo)
        {
            var bytes = await ConvertirABytesAsync(archivo);
            return ConvertirBytesABase64(bytes);
        }

        /// <summary>
        /// Obtiene el data URI completo con el prefijo (data:image/png;base64,...)
        /// </summary>
        public static string? ObtenerDataUri(byte[]? bytes, string mimeType = "image/png")
        {
            if (bytes == null || bytes.Length == 0)
                return null;

            var base64 = Convert.ToBase64String(bytes);
            return $"data:{mimeType};base64,{base64}";
        }

        /// <summary>
        /// Detecta el tipo MIME de una imagen desde sus bytes
        /// </summary>
        public static string DetectarMimeType(byte[] bytes)
        {
            if (bytes == null || bytes.Length < 4)
                return "image/png";

            // PNG: 89 50 4E 47
            if (bytes[0] == 0x89 && bytes[1] == 0x50 && bytes[2] == 0x4E && bytes[3] == 0x47)
                return "image/png";

            // JPEG: FF D8 FF
            if (bytes[0] == 0xFF && bytes[1] == 0xD8 && bytes[2] == 0xFF)
                return "image/jpeg";

            return "image/png"; // Por defecto
        }

        /// <summary>
        /// Valida si la extensión del archivo es permitida
        /// </summary>
        public static bool EsExtensionValida(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return false;

            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            return AllowedExtensions.Contains(extension);
        }

        /// <summary>
        /// Valida el tamaño del archivo
        /// </summary>
        public static bool EsTamanoValido(IFormFile archivo)
        {
            return archivo != null && archivo.Length > 0 && archivo.Length <= MaxFileSize;
        }

        /// <summary>
        /// Valida si un archivo es una imagen válida
        /// </summary>
        public static (bool esValida, string mensaje) ValidarImagen(IFormFile archivo)
        {
            if (archivo == null || archivo.Length == 0)
                return (false, "No se ha seleccionado ningún archivo.");

            if (!EsExtensionValida(archivo.FileName))
                return (false, "Solo se permiten archivos JPG, JPEG o PNG.");

            if (!EsTamanoValido(archivo))
                return (false, $"El archivo excede el tamaño máximo de {MaxFileSize / (1024 * 1024)}MB.");

            return (true, "");
        }

        /// <summary>
        /// Redimensiona una imagen (opcional, requiere System.Drawing o ImageSharp)
        /// </summary>
        public static byte[]? RedimensionarImagen(byte[] imageBytes, int maxWidth, int maxHeight)
        {
            // Implementación básica - requeriría ImageSharp o System.Drawing
            // Por ahora retorna la imagen original
            return imageBytes;
        }

        /// <summary>
        /// Guarda bytes en un archivo físico (respaldo opcional)
        /// </summary>
        public static async Task<string?> GuardarArchivoAsync(byte[] bytes, string carpeta, string nombreArchivo)
        {
            if (bytes == null || bytes.Length == 0)
                return null;

            var rutaCarpeta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", carpeta);

            if (!Directory.Exists(rutaCarpeta))
                Directory.CreateDirectory(rutaCarpeta);

            var rutaCompleta = Path.Combine(rutaCarpeta, nombreArchivo);
            await File.WriteAllBytesAsync(rutaCompleta, bytes);

            return Path.Combine(carpeta, nombreArchivo).Replace("\\", "/");
        }

        /// <summary>
        /// Elimina un archivo físico si existe
        /// </summary>
        public static void EliminarArchivo(string rutaRelativa)
        {
            if (string.IsNullOrWhiteSpace(rutaRelativa))
                return;

            var rutaCompleta = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot",
                rutaRelativa.Replace("/", Path.DirectorySeparatorChar.ToString())
            );

            if (File.Exists(rutaCompleta))
            {
                try
                {
                    File.Delete(rutaCompleta);
                }
                catch
                {
                }
            }
        }

        /// <summary>
        /// Limpia el nombre del archivo para evitar caracteres inválidos
        /// </summary>
        public static string LimpiarNombreArchivo(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                return "imagen";

            return string.Concat(nombre
                .Where(c => !Path.GetInvalidFileNameChars().Contains(c)))
                .Replace(" ", "_")
                .ToLower();
        }
    }
}
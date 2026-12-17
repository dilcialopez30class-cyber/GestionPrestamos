using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace GestionPrestamos
{
    public class ReciboDetalle
    {
        public int NumeroCuota;
        public DateTime FechaPago;
        public decimal Mora;
        public decimal Interes;
        public decimal Seguro;
        public decimal Capital;
        public decimal GastoCierre;
        public decimal Total { get { return Mora + Interes + Seguro + Capital + GastoCierre; } }
    }

    public class ReciboData
    {
        public int IdRecibo;
        public string NumeroRecibo;
        public DateTime Fecha;
        public string TipoPago;
        public decimal MontoRecibido;
        public decimal TotalMora;
        public decimal TotalInteres;
        public decimal TotalSeguro;
        public decimal TotalCapital;
        public decimal TotalGastoCierre;
        public decimal? BalancePosterior;
        public string NumeroPrestamo;
        public string Cliente;
        public string Documento;
        public string Correo;
        public string Usuario;
        public List<ReciboDetalle> Detalles = new List<ReciboDetalle>();
    }

    /// <summary>
    /// Datos, PDF, impresión (80 mm y A4), correo y compartición de recibos.
    /// No usa dependencias externas: el PDF se genera directamente en formato
    /// PDF 1.4 con las fuentes base Helvetica/Courier.
    /// </summary>
    public static class ReciboDocumento
    {
        private static readonly CultureInfo Cultura = CultureInfo.GetCultureInfo("es-ES");

        private static string CadenaConexion()
        {
            return ConfigurationManager.ConnectionStrings["GestionPrestamos"]?.ConnectionString
                ?? "Server=localhost;Database=GestionPrestamos;Trusted_Connection=True;TrustServerCertificate=True;";
        }

        private static string Money(decimal v)
        {
            return v.ToString("N2", Cultura);
        }

        // =================================================================
        //  CARGA DE DATOS
        // =================================================================
        public static ReciboData Cargar(int idRecibo)
        {
            var data = new ReciboData { IdRecibo = idRecibo };
            using (var cn = new SqlConnection(CadenaConexion()))
            {
                cn.Open();
                using (var cmd = new SqlCommand(@"
SELECT ri.idRecibo, ri.numeroRecibo, ri.fecha, ri.tipoPago, ri.montoRecibido,
       ISNULL(ri.totalMora,0) AS totalMora, ISNULL(ri.totalInteres,0) AS totalInteres,
       ISNULL(ri.totalSeguro,0) AS totalSeguro, ISNULL(ri.totalCapital,0) AS totalCapital,
       ISNULL(ri.totalGastoCierre,0) AS totalGastoCierre,
       ri.balancePosterior, p.numeroPrestamo,
       (c.nombre + ' ' + c.apellido) AS Cliente,
       ISNULL(c.numeroDocumento,'') AS Documento,
       ISNULL(c.correo,'') AS Correo,
       ISNULL(u.nombreUsuario,'') AS Usuario
FROM RecibosIngreso ri
INNER JOIN Prestamo p ON p.idPrestamo = ri.idPrestamo
INNER JOIN Clientes c ON c.idCliente = p.idCliente
LEFT JOIN Usuarios u ON u.idUsuario = ri.idUsuario
WHERE ri.idRecibo = @id", cn))
                {
                    cmd.Parameters.AddWithValue("@id", idRecibo);
                    using (var rd = cmd.ExecuteReader())
                    {
                        if (!rd.Read()) throw new InvalidOperationException("Recibo no encontrado.");
                        data.NumeroRecibo = Convert.ToString(rd["numeroRecibo"]);
                        data.Fecha = Convert.ToDateTime(rd["fecha"]);
                        data.TipoPago = Convert.ToString(rd["tipoPago"]);
                        data.MontoRecibido = Convert.ToDecimal(rd["montoRecibido"]);
                        data.TotalMora = Convert.ToDecimal(rd["totalMora"]);
                        data.TotalInteres = Convert.ToDecimal(rd["totalInteres"]);
                        data.TotalSeguro = Convert.ToDecimal(rd["totalSeguro"]);
                        data.TotalCapital = Convert.ToDecimal(rd["totalCapital"]);
                        data.TotalGastoCierre = Convert.ToDecimal(rd["totalGastoCierre"]);
                        data.BalancePosterior = rd["balancePosterior"] == DBNull.Value
                            ? (decimal?)null : Convert.ToDecimal(rd["balancePosterior"]);
                        data.NumeroPrestamo = Convert.ToString(rd["numeroPrestamo"]);
                        data.Cliente = Convert.ToString(rd["Cliente"]);
                        data.Documento = Convert.ToString(rd["Documento"]);
                        data.Correo = Convert.ToString(rd["Correo"]);
                        data.Usuario = Convert.ToString(rd["Usuario"]);
                    }
                }

                using (var cmd = new SqlCommand(@"
SELECT cu.numeroCuota, cu.fechaPago,
       ISNULL(d.moraAplicada,0) AS mora, ISNULL(d.interesAplicado,0) AS interes,
       ISNULL(d.seguroAplicado,0) AS seguro, ISNULL(d.capitalAplicado,0) AS capital,
       ISNULL(d.gastoCierreAplicado,0) AS gastoCierre
FROM RecibosIngresoDetalle d
INNER JOIN PrestamosCuotas cu ON cu.idCuota = d.idCuota
WHERE d.idRecibo = @id
ORDER BY cu.numeroCuota", cn))
                {
                    cmd.Parameters.AddWithValue("@id", idRecibo);
                    using (var rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            data.Detalles.Add(new ReciboDetalle
                            {
                                NumeroCuota = Convert.ToInt32(rd["numeroCuota"]),
                                FechaPago = Convert.ToDateTime(rd["fechaPago"]),
                                Mora = Convert.ToDecimal(rd["mora"]),
                                Interes = Convert.ToDecimal(rd["interes"]),
                                Seguro = Convert.ToDecimal(rd["seguro"]),
                                Capital = Convert.ToDecimal(rd["capital"]),
                                GastoCierre = Convert.ToDecimal(rd["gastoCierre"])
                            });
                        }
                    }
                }
            }
            return data;
        }

        // =================================================================
        //  TEXTO DEL RECIBO
        // =================================================================
        private static List<string> Wrap(string texto, int ancho)
        {
            var salida = new List<string>();
            if (texto == null) texto = string.Empty;
            while (texto.Length > ancho)
            {
                int corte = texto.LastIndexOf(' ', ancho);
                if (corte <= 0) corte = ancho;
                salida.Add(texto.Substring(0, corte));
                texto = texto.Substring(corte).TrimStart();
            }
            salida.Add(texto);
            return salida;
        }

        private static string Linea(string etiqueta, string valor, int ancho)
        {
            int espacios = ancho - etiqueta.Length - valor.Length;
            if (espacios < 0) espacios = 0;
            return etiqueta + new string(' ', espacios) + valor;
        }

        public static List<string> ConstruirLineas80(ReciboData d)
        {
            const int Ancho = 42;
            var l = new List<string>();
            l.Add("      GESTION DE PRESTAMOS");
            l.Add("       RECIBO DE INGRESO");
            l.Add(new string('-', Ancho));
            l.AddRange(Wrap("Nro: " + d.NumeroRecibo, Ancho));
            l.AddRange(Wrap("Fecha: " + d.Fecha.ToString("dd/MM/yyyy HH:mm", Cultura), Ancho));
            l.AddRange(Wrap("Cliente: " + d.Cliente, Ancho));
            l.AddRange(Wrap("Documento: " + d.Documento, Ancho));
            l.AddRange(Wrap("Prestamo: " + d.NumeroPrestamo, Ancho));
            l.AddRange(Wrap("Tipo: " + d.TipoPago, Ancho));
            l.Add(new string('-', Ancho));
            l.Add(Linea("Mora:", Money(d.TotalMora), Ancho));
            l.Add(Linea("Interes:", Money(d.TotalInteres), Ancho));
            l.Add(Linea("Seguro:", Money(d.TotalSeguro), Ancho));
            l.Add(Linea("Capital:", Money(d.TotalCapital), Ancho));
            l.Add(Linea("Gasto cierre:", Money(d.TotalGastoCierre), Ancho));
            l.Add(new string('-', Ancho));
            l.Add(Linea("TOTAL RECIBIDO:", Money(d.MontoRecibido), Ancho));
            if (d.BalancePosterior.HasValue)
                l.Add(Linea("Balance posterior:", Money(d.BalancePosterior.Value), Ancho));
            l.Add(new string('-', Ancho));
            l.Add("Detalle por cuota:");
            if (d.Detalles.Count == 0)
            {
                l.Add("  (Sin detalle por cuota)");
            }
            else
            {
                foreach (var x in d.Detalles)
                {
                    l.Add("Cuota " + x.NumeroCuota + " - vence " + x.FechaPago.ToString("dd/MM/yyyy", Cultura));
                    l.Add("  Mora: " + Money(x.Mora) + "   Interes: " + Money(x.Interes));
                    l.Add("  Seguro: " + Money(x.Seguro) + "  Capital: " + Money(x.Capital));
                    l.Add("  Gasto cierre: " + Money(x.GastoCierre));
                }
            }
            l.Add(new string('-', Ancho));
            if (!string.IsNullOrWhiteSpace(d.Usuario))
                l.AddRange(Wrap("Usuario: " + d.Usuario, Ancho));
            l.Add("Gracias por su pago.");
            return l;
        }

        public static List<string> ConstruirLineasA4(ReciboData d)
        {
            const int Ancho = 95;
            var l = new List<string>();
            l.Add("                         GESTION DE PRESTAMOS");
            l.Add("                         RECIBO DE INGRESO");
            l.Add(string.Empty);
            l.Add("Nro. recibo : " + d.NumeroRecibo);
            l.Add("Fecha       : " + d.Fecha.ToString("dd/MM/yyyy HH:mm", Cultura));
            l.Add("Cliente     : " + d.Cliente);
            l.Add("Documento   : " + d.Documento);
            l.Add("Prestamo    : " + d.NumeroPrestamo);
            l.Add("Tipo de pago: " + d.TipoPago);
            if (!string.IsNullOrWhiteSpace(d.Usuario))
                l.Add("Usuario     : " + d.Usuario);
            l.Add(string.Empty);
            l.Add("DETALLE DE CONCEPTOS APLICADOS");
            l.Add("Cuota  Vence        Mora       Interes    Seguro     Capital    Gasto      Total");
            l.Add(new string('-', Ancho));
            foreach (var x in d.Detalles)
            {
                l.Add(
                    x.NumeroCuota.ToString().PadLeft(5) + "  " +
                    x.FechaPago.ToString("dd/MM/yyyy").PadRight(11) + "  " +
                    Money(x.Mora).PadLeft(10) + " " +
                    Money(x.Interes).PadLeft(10) + " " +
                    Money(x.Seguro).PadLeft(10) + " " +
                    Money(x.Capital).PadLeft(10) + " " +
                    Money(x.GastoCierre).PadLeft(10) + " " +
                    Money(x.Total).PadLeft(10));
            }
            if (d.Detalles.Count == 0)
                l.Add("(Sin detalle por cuota)");
            l.Add(new string('-', Ancho));
            l.Add(string.Empty);
            l.Add("RESUMEN");
            l.Add(Linea("Mora:              ", Money(d.TotalMora), Ancho));
            l.Add(Linea("Interes:           ", Money(d.TotalInteres), Ancho));
            l.Add(Linea("Seguro:            ", Money(d.TotalSeguro), Ancho));
            l.Add(Linea("Capital:           ", Money(d.TotalCapital), Ancho));
            l.Add(Linea("Gasto cierre:      ", Money(d.TotalGastoCierre), Ancho));
            l.Add(Linea("TOTAL RECIBIDO:    ", Money(d.MontoRecibido), Ancho));
            if (d.BalancePosterior.HasValue)
                l.Add(Linea("Balance posterior: ", Money(d.BalancePosterior.Value), Ancho));
            l.Add(string.Empty);
            l.Add("Gracias por su pago.");
            return l;
        }

        // =================================================================
        //  PDF
        // =================================================================
        public static void GenerarPdf(int idRecibo, string ruta, bool a4)
        {
            var data = Cargar(idRecibo);
            GenerarPdf(data, ruta, a4);
        }

        public static void GenerarPdf(ReciboData data, string ruta, bool a4)
        {
            List<string> lineas = a4 ? ConstruirLineasA4(data) : ConstruirLineas80(data);
            double ancho, alto, margen, fuente, interlineado;
            int porPagina;

            if (a4)
            {
                ancho = 595.28; alto = 841.89; margen = 40; fuente = 8.5; interlineado = 11.5; porPagina = 62;
            }
            else
            {
                ancho = 226.77; margen = 12; fuente = 7; interlineado = 9.5; porPagina = 60;
                alto = Math.Max(220, Math.Min(1200, 40 + Math.Min(lineas.Count, porPagina) * interlineado + 30));
            }

            var paginas = Paginar(lineas, porPagina);
            PdfWriter.Crear(ruta, paginas, ancho, alto, margen, fuente, interlineado);
        }

        private static List<List<string>> Paginar(List<string> lineas, int porPagina)
        {
            var paginas = new List<List<string>>();
            for (int i = 0; i < lineas.Count; i += porPagina)
            {
                var p = new List<string>();
                for (int j = i; j < lineas.Count && j < i + porPagina; j++) p.Add(lineas[j]);
                paginas.Add(p);
            }
            if (paginas.Count == 0) paginas.Add(new List<string>());
            return paginas;
        }

        /// <summary>Generador mínimo de PDF 1.4 con fuente Courier (WinAnsi).</summary>
        private static class PdfWriter
        {
            private static readonly Encoding Latin1 =
                Encoding.GetEncoding(1252, EncoderFallback.ReplacementFallback, DecoderFallback.ReplacementFallback);

            public static void Crear(string ruta, List<List<string>> paginas, double ancho, double alto,
                double margen, double fuente, double interlineado)
            {
                int nPaginas = paginas.Count;
                int primerPagina = 5; // objetos 1..4 son catálogo, páginas y fuentes
                var objetos = new List<byte[]>();

                objetos.Add(Ascii("<< /Type /Catalog /Pages 2 0 R >>"));

                var kids = new StringBuilder();
                for (int i = 0; i < nPaginas; i++)
                {
                    if (i > 0) kids.Append(' ');
                    kids.Append((primerPagina + i * 2) + " 0 R");
                }
                objetos.Add(Ascii("<< /Type /Pages /Kids [" + kids + "] /Count " + nPaginas + " >>"));
                objetos.Add(Ascii("<< /Type /Font /Subtype /Type1 /BaseFont /Courier /Encoding /WinAnsiEncoding >>"));
                objetos.Add(Ascii("<< /Type /Font /Subtype /Type1 /BaseFont /Courier-Bold /Encoding /WinAnsiEncoding >>"));

                for (int i = 0; i < nPaginas; i++)
                {
                    int pageObj = primerPagina + i * 2;
                    int contentObj = pageObj + 1;
                    string page = string.Format(CultureInfo.InvariantCulture,
                        "<< /Type /Page /Parent 2 0 R /MediaBox [0 0 {0:0.##} {1:0.##}] " +
                        "/Resources << /Font << /F3 3 0 R /F4 4 0 R >> >> /Contents {2} 0 R >>",
                        ancho, alto, contentObj);
                    objetos.Add(Ascii(page));

                    var contenido = new StringBuilder();
                    contenido.Append("BT\n");
                    contenido.Append(string.Format(CultureInfo.InvariantCulture, "/F3 {0:0.##} Tf\n", fuente));
                    double y = alto - margen - fuente;
                    contenido.Append(string.Format(CultureInfo.InvariantCulture, "{0:0.##} {1:0.##} Td\n", margen, y));
                    bool primero = true;
                    foreach (string linea in paginas[i])
                    {
                        if (!primero)
                            contenido.Append(string.Format(CultureInfo.InvariantCulture, "0 -{0:0.##} Td\n", interlineado));
                        primero = false;
                        contenido.Append("(" + Escapar(linea) + ") Tj\n");
                    }
                    contenido.Append("ET\n");

                    byte[] stream = Latin1.GetBytes(contenido.ToString());
                    var cabecera = Ascii("<< /Length " + stream.Length + " >>\nstream\n");
                    var pie = Ascii("\nendstream");
                    var obj = new byte[cabecera.Length + stream.Length + pie.Length];
                    Buffer.BlockCopy(cabecera, 0, obj, 0, cabecera.Length);
                    Buffer.BlockCopy(stream, 0, obj, cabecera.Length, stream.Length);
                    Buffer.BlockCopy(pie, 0, obj, cabecera.Length + stream.Length, pie.Length);
                    objetos.Add(obj);
                }

                using (var fs = new FileStream(ruta, FileMode.Create, FileAccess.Write))
                {
                    var offsets = new long[objetos.Count + 1];
                    Escribir(fs, Latin1.GetBytes("%PDF-1.4\n"));
                    for (int i = 0; i < objetos.Count; i++)
                    {
                        offsets[i + 1] = fs.Position;
                        Escribir(fs, Latin1.GetBytes((i + 1) + " 0 obj\n"));
                        Escribir(fs, objetos[i]);
                        Escribir(fs, Latin1.GetBytes("\nendobj\n"));
                    }
                    long inicioXref = fs.Position;
                    Escribir(fs, Latin1.GetBytes("xref\n0 " + (objetos.Count + 1) + "\n"));
                    Escribir(fs, Latin1.GetBytes("0000000000 65535 f \n"));
                    for (int i = 1; i <= objetos.Count; i++)
                        Escribir(fs, Latin1.GetBytes(offsets[i].ToString("D10") + " 00000 n \n"));
                    Escribir(fs, Latin1.GetBytes(
                        "trailer\n<< /Size " + (objetos.Count + 1) + " /Root 1 0 R >>\nstartxref\n" +
                        inicioXref + "\n%%EOF\n"));
                }
            }

            private static byte[] Ascii(string s) { return Latin1.GetBytes(s); }

            private static void Escribir(Stream s, byte[] datos) { s.Write(datos, 0, datos.Length); }

            private static string Escapar(string s)
            {
                if (s == null) return string.Empty;
                var sb = new StringBuilder(s.Length + 8);
                foreach (char c in s)
                {
                    if (c == '\\') sb.Append("\\\\");
                    else if (c == '(') sb.Append("\\(");
                    else if (c == ')') sb.Append("\\)");
                    else if (c == '\r') { }
                    else if (c == '\n') sb.Append(' ');
                    else if (c < 32) sb.Append(' ');
                    else sb.Append(c);
                }
                return sb.ToString();
            }
        }

        // =================================================================
        //  IMPRESIÓN
        // =================================================================
        public static void VistaPrevia(int idRecibo, bool a4, IWin32Window owner)
        {
            var data = Cargar(idRecibo);
            List<string> lineas = a4 ? ConstruirLineasA4(data) : ConstruirLineas80(data);

            var doc = new PrintDocument();
            doc.DocumentName = "Recibo " + data.NumeroRecibo;
            if (a4)
            {
                doc.DefaultPageSettings.PaperSize = new PaperSize("A4", 827, 1169);
                doc.DefaultPageSettings.Margins = new Margins(40, 40, 40, 40);
            }
            else
            {
                doc.DefaultPageSettings.PaperSize = new PaperSize("80mm", 315, 1200);
                doc.DefaultPageSettings.Margins = new Margins(8, 8, 8, 8);
            }

            int indice = 0;
            using (var fuente = new Font("Courier New", a4 ? 8.5f : 7f))
            {
                doc.PrintPage += (s, e) =>
                {
                    float y = e.MarginBounds.Top;
                    float alto = fuente.GetHeight(e.Graphics);
                    while (indice < lineas.Count)
                    {
                        if (y + alto > e.MarginBounds.Bottom)
                        {
                            e.HasMorePages = true;
                            return;
                        }
                        e.Graphics.DrawString(lineas[indice], fuente, System.Drawing.Brushes.Black,
                            e.MarginBounds.Left, y);
                        y += alto;
                        indice++;
                    }
                    e.HasMorePages = false;
                };

                using (var dlg = new PrintPreviewDialog
                {
                    Document = doc,
                    Width = 950,
                    Height = 760,
                    UseAntiAlias = true,
                    Text = "Vista previa - Recibo " + data.NumeroRecibo
                })
                {
                    dlg.ShowDialog(owner);
                }
            }
        }

        // =================================================================
        //  CORREO
        // =================================================================
        private static string Config(string clave)
        {
            string env = Environment.GetEnvironmentVariable("GP_" + clave.ToUpperInvariant());
            if (!string.IsNullOrWhiteSpace(env)) return env.Trim();
            string app = ConfigurationManager.AppSettings[clave];
            return string.IsNullOrWhiteSpace(app) ? null : app.Trim();
        }

        public static void EnviarPorCorreo(int idRecibo, string destinatario)
        {
            if (string.IsNullOrWhiteSpace(destinatario) || !destinatario.Contains("@"))
                throw new InvalidOperationException("Indique un correo electrónico válido.");

            string host = Config("SmtpHost");
            string from = Config("SmtpFrom");
            if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(from))
                throw new InvalidOperationException(
                    "El envío de correo no está configurado. Defina SmtpHost y SmtpFrom en App.config " +
                    "(o las variables GP_SMTPHOST / GP_SMTPFROM). La contraseña debe ir en GP_SMTPPASSWORD.");

            int puerto = 587;
            int.TryParse(Config("SmtpPort") ?? "587", out puerto);
            bool ssl = true;
            bool.TryParse(Config("SmtpEnableSsl") ?? "true", out ssl);
            string usuario = Config("SmtpUser");
            string clave = Environment.GetEnvironmentVariable("GP_SMTPPASSWORD");

            var data = Cargar(idRecibo);
            string temp = Path.Combine(Path.GetTempPath(),
                "Recibo_" + Limpiar(data.NumeroRecibo) + "_" + Environment.TickCount + ".pdf");
            GenerarPdf(data, temp, true);

            try
            {
                using (var mensaje = new MailMessage(from, destinatario.Trim()))
                {
                    mensaje.Subject = "Recibo de ingreso " + data.NumeroRecibo;
                    mensaje.Body = "Estimado(a) " + data.Cliente + ",\n\n" +
                        "Adjuntamos el recibo de ingreso " + data.NumeroRecibo + " del " +
                        data.Fecha.ToString("dd/MM/yyyy HH:mm", Cultura) + ".\n" +
                        "Monto recibido: " + Money(data.MontoRecibido) + "\n\n" +
                        "Gestion de Prestamos.";
                    mensaje.Attachments.Add(new Attachment(temp));

                    using (var cliente = new SmtpClient(host, puerto))
                    {
                        cliente.EnableSsl = ssl;
                        if (!string.IsNullOrWhiteSpace(usuario))
                            cliente.Credentials = new NetworkCredential(usuario, clave ?? string.Empty);
                        cliente.Send(mensaje);
                    }
                }
            }
            finally
            {
                try { if (File.Exists(temp)) File.Delete(temp); } catch { }
            }
        }

        // =================================================================
        //  COMPARTIR
        // =================================================================
        public static void Compartir(int idRecibo, IWin32Window owner)
        {
            var data = Cargar(idRecibo);
            string texto = string.Join(Environment.NewLine, ConstruirLineasA4(data));

            string ruta = null;
            using (var dlg = new SaveFileDialog
            {
                Filter = "Documento PDF (*.pdf)|*.pdf",
                FileName = "Recibo_" + Limpiar(data.NumeroRecibo) + ".pdf",
                Title = "Guardar recibo para compartir"
            })
            {
                if (dlg.ShowDialog(owner) == DialogResult.OK)
                    ruta = dlg.FileName;
            }

            if (!string.IsNullOrWhiteSpace(ruta))
                GenerarPdf(data, ruta, true);

            try { Clipboard.SetDataObject(texto, true); } catch { }

            MessageBox.Show(
                (ruta != null ? "PDF guardado en:\n" + ruta + "\n\n" : "") +
                "Los datos del recibo se copiaron al portapapeles.\n\n" +
                "Nota: no se envía nada a WhatsApp; el PDF se comparte manualmente.",
                "Compartir recibo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static string Limpiar(string s)
        {
            if (string.IsNullOrEmpty(s)) return "recibo";
            var sb = new StringBuilder();
            foreach (char c in s)
                sb.Append(char.IsLetterOrDigit(c) ? c : '_');
            return sb.ToString();
        }
    }
}

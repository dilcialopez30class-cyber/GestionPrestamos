using System;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace GestionPrestamos
{
    /// <summary>
    /// Tarjeta con título para sustituir visualmente los GroupBox de operaciones.
    /// Conserva las propiedades Text, Controls, Dock y Font utilizadas por los
    /// formularios existentes, pero dibuja el contorno redondeado de Guna UI2.
    /// </summary>
    public class UiCardPanel : Guna2Panel
    {
        public UiCardPanel()
        {
            BackColor = Color.Transparent;
            FillColor = UiTheme.Blanco;
            BorderColor = UiTheme.Borde;
            BorderThickness = 1;
            BorderRadius = UiTheme.RadioTarjeta;
            Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            ForeColor = UiTheme.Texto;
            Padding = new Padding(0, 32, 0, 0);
            ShadowDecoration.Enabled = true;
            ShadowDecoration.Depth = 4;
            ShadowDecoration.Color = Color.FromArgb(218, 226, 223);
            ShadowDecoration.BorderRadius = UiTheme.RadioTarjeta;
            ShadowDecoration.Shadow = new Padding(0, 0, 2, 2);
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            Padding = new Padding(0, string.IsNullOrWhiteSpace(Text) ? 0 : 32, 0, 0);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (string.IsNullOrWhiteSpace(Text))
                return;

            TextRenderer.DrawText(
                e.Graphics,
                Text,
                new Font("Segoe UI", 9.5F, FontStyle.Bold),
                new Rectangle(16, 3, Math.Max(0, ClientSize.Width - 32), 27),
                UiTheme.VerdeOscuro,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }
}

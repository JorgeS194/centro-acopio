using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace CentroAcopio.WinForms.Presentacion
{
    /// <summary>
    /// Colores y dibujos compartidos por los formularios (paleta verde azulada de solidaridad).
    /// </summary>
    internal static class Estilo
    {
        public static readonly Color Primario = Color.FromArgb(0, 121, 107);
        public static readonly Color PrimarioOscuro = Color.FromArgb(0, 77, 64);
        public static readonly Color PrimarioClaro = Color.FromArgb(38, 166, 154);
        public static readonly Color Fondo = Color.FromArgb(232, 244, 242);
        public static readonly Color Texto = Color.FromArgb(33, 53, 60);
        public static readonly Color TextoSuave = Color.FromArgb(96, 125, 139);
        public static readonly Color Acento = Color.FromArgb(255, 152, 0);
        public static readonly Color Borde = Color.FromArgb(178, 214, 210);

        public static void DibujarEncabezado(Graphics g, Rectangle area, string titulo, string subtitulo)
        {
            if (area.Width <= 0 || area.Height <= 0)
            {
                return;
            }

            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAlias;

            using (LinearGradientBrush fondo = new LinearGradientBrush(area, PrimarioOscuro, PrimarioClaro, LinearGradientMode.Horizontal))
            {
                g.FillRectangle(fondo, area);
            }

            // Círculos suaves de decoración
            using (SolidBrush circulo = new SolidBrush(Color.FromArgb(28, 255, 255, 255)))
            {
                g.FillEllipse(circulo, area.Width - 200, -70, 190, 190);
                g.FillEllipse(circulo, area.Width - 110, 40, 120, 120);
                g.FillEllipse(circulo, area.Width / 2, -40, 90, 90);
            }

            DibujarCorazon(g, area.Width - 66, 34, 11, Acento);

            using (Font fuenteTitulo = new Font("Segoe UI Semibold", 22F, FontStyle.Bold, GraphicsUnit.Point))
            using (Font fuenteSubtitulo = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point))
            using (SolidBrush blanco = new SolidBrush(Color.White))
            using (SolidBrush claro = new SolidBrush(Color.FromArgb(214, 242, 238)))
            {
                g.DrawString(titulo, fuenteTitulo, blanco, 22, 12);
                g.DrawString(subtitulo, fuenteSubtitulo, claro, 26, 56);
            }
        }

        // Corazón hecho con dos círculos y un triángulo.
        private static void DibujarCorazon(Graphics g, int cx, int cy, int r, Color color)
        {
            using (SolidBrush pincel = new SolidBrush(color))
            {
                g.FillEllipse(pincel, cx - 2 * r, cy - r, 2 * r, 2 * r);
                g.FillEllipse(pincel, cx, cy - r, 2 * r, 2 * r);

                Point[] punta = new Point[]
                {
                    new Point(cx - 2 * r + 2, cy + r / 2),
                    new Point(cx + 2 * r - 2, cy + r / 2),
                    new Point(cx, cy + 2 * r + r / 2)
                };

                g.FillPolygon(pincel, punta);
            }
        }

        // Borde suave y una franja de color en la parte superior de una tarjeta.
        public static void DibujarTarjeta(Graphics g, Panel tarjeta, Color franjaColor)
        {
            using (Pen borde = new Pen(Borde, 1F))
            using (SolidBrush franja = new SolidBrush(franjaColor))
            {
                g.DrawRectangle(borde, 0, 0, tarjeta.Width - 1, tarjeta.Height - 1);
                g.FillRectangle(franja, 0, 0, tarjeta.Width, 4);
            }
        }

        public static void AplicarEstiloGrilla(DataGridView grilla)
        {
            // Las tablas solo se consultan
            grilla.ReadOnly = true;
            grilla.AllowUserToAddRows = false;
            grilla.AllowUserToDeleteRows = false;
            grilla.AllowUserToResizeRows = false;
            grilla.RowHeadersVisible = false;
            grilla.MultiSelect = false;
            grilla.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grilla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grilla.RowTemplate.Height = 26;

            grilla.BackgroundColor = Color.White;
            grilla.BorderStyle = BorderStyle.None;
            grilla.GridColor = Color.FromArgb(214, 232, 229);
            grilla.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grilla.EnableHeadersVisualStyles = false;
            grilla.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grilla.ColumnHeadersHeight = 30;
            grilla.ColumnHeadersDefaultCellStyle.BackColor = Primario;
            grilla.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grilla.ColumnHeadersDefaultCellStyle.SelectionBackColor = Primario;
            grilla.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            grilla.DefaultCellStyle.BackColor = Color.White;
            grilla.DefaultCellStyle.ForeColor = Texto;
            grilla.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 224, 178);
            grilla.DefaultCellStyle.SelectionForeColor = Texto;
            grilla.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(243, 250, 249);
        }
    }
}

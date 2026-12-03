
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace BANK_WITH_C_
{
    public class NeonPanel : Panel
    {
        public Color GlowColor { get; set; } = Color.DeepSkyBlue;
        public int GlowSize { get; set; } = 8;

        public Color NeonColor { get; set; } = Color.DeepSkyBlue;

        public int BorderThickness { get; set; } = 2;

        public Color BorderColor
        {
            get => NeonColor;
            set => NeonColor = value;
        }
     
        public int BorderSize
        {
            get => BorderThickness;
            set => BorderThickness = value;
        }

        public int BorderRadius { get; set; } = 12;

        public NeonPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.FromArgb(5, 22, 43);
            ForeColor = Color.White;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (Width <= 20 || Height <= 20)
                return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int border = Math.Max(1, BorderThickness);
            int glow = Math.Max(0, Math.Min(GlowSize, 12));

            // Leave space for the glow inside the panel bounds.
            Rectangle rect = new Rectangle(
                glow + border,
                glow + border,
                Width - 2 * (glow + border) - 1,
                Height - 2 * (glow + border) - 1
            );

            if (rect.Width <= 0 || rect.Height <= 0)
                return;

            int radius = Math.Min(
                Math.Max(1, BorderRadius * 2),
                Math.Min(rect.Width, rect.Height) / 2
            );

            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
                path.AddArc(rect.Right - radius, rect.Y,
                    radius, radius, 270, 90);
                path.AddArc(rect.Right - radius, rect.Bottom - radius,
                    radius, radius, 0, 90);
                path.AddArc(rect.X, rect.Bottom - radius,
                    radius, radius, 90, 90);
                path.CloseFigure();

                // Soft, layered blue outer glow.
                for (int i = 5; i >= 1; i--)
                {
                    int penWidth = border + i * 2;
                    int alpha = 5 + (6 - i) * 5;

                    using (Pen glowPen = new Pen(
                        Color.FromArgb(alpha, GlowColor),
                        penWidth))
                    {
                        glowPen.LineJoin = LineJoin.Round;
                        g.DrawPath(glowPen, path);
                    }
                }

                // Bright cyan outline.
                using (Pen borderPen = new Pen(NeonColor, border))
                {
                    borderPen.LineJoin = LineJoin.Round;
                    g.DrawPath(borderPen, path);
                }
            }
        }
    }
}


namespace BxnnyLocke
{
    public class UserControlBxnnyLocke : UserControl
    {
        private readonly Image icono = Properties.Resources.app_bg;
        private readonly Color colorFondo = Color.FromArgb(20, 28, 29);
        private readonly int iconSize = 80;
        private readonly int espaciado = 110;

        public UserControlBxnnyLocke()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer,
                true);
            UpdateStyles();
            this.BackColor = Color.Transparent;
            ResizeRedraw = true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var rng = new Random(42);
            var g = e.Graphics;
            g.Clear(colorFondo);

            using var bmp = new Bitmap(Width, Height);
            using var bg = Graphics.FromImage(bmp);
            bg.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            bg.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            bg.Clear(colorFondo);

            for (int y = 0; y < Height + espaciado; y += espaciado)
            {
                for (int x = 0; x < Width + espaciado; x += espaciado)
                {
                    float angulo = rng.Next(0, 360);

                    int diagonal = (int)Math.Ceiling(Math.Sqrt(2) * iconSize) + 2;
                    using var tile = new Bitmap(diagonal, diagonal, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
                    using var tg = Graphics.FromImage(tile);
                    tg.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    tg.Clear(Color.Transparent);
                    tg.TranslateTransform(diagonal / 2f, diagonal / 2f);
                    tg.RotateTransform(angulo);
                    tg.DrawImage(icono, -iconSize / 2f, -iconSize / 2f, iconSize, iconSize);

                    bg.DrawImage(tile, x - diagonal / 2, y - diagonal / 2);
                }
            }

            // Aplica opacidad al bitmap completo de una sola vez
            using var attrs = new System.Drawing.Imaging.ImageAttributes();
            attrs.SetColorMatrix(new System.Drawing.Imaging.ColorMatrix { Matrix33 = 0.15f });
            g.DrawImage(bmp,
                new Rectangle(0, 0, Width, Height),
                0, 0, Width, Height,
                GraphicsUnit.Pixel, attrs);
        }
    }
}
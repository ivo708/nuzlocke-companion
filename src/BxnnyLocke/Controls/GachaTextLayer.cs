using System;
using System.Drawing;
using SkiaSharp;

namespace BxnnyLocke
{
    public class GachaTextLayer : IDisposable, IPositionable, IRotatable, IGachaCapa
    {
        private readonly GachaCanvas _owner;

        public bool Visible { get; set; } = true;
        public int Left { get; set; }
        public int Top { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public float RotationDegrees { get; set; } = 0f;

        public string Text { get; set; } = "";
        public Color TextColor { get; set; } = Color.Black;
        public string FontFamily { get; set; } = "Segoe UI";
        public float FontSize { get; set; } = 26f;
        public bool Bold { get; set; } = false;
        public SKTextAlign TextAlign { get; set; } = SKTextAlign.Center;

        public Point Location
        {
            get => new Point(Left, Top);
            set { Left = value.X; Top = value.Y; }
        }

        public Size Size
        {
            get => new Size(Width, Height);
            set { Width = value.Width; Height = value.Height; }
        }

        internal GachaTextLayer(GachaCanvas owner)
        {
            _owner = owner;
        }

        public void SetText(string text)
        {
            Text = text;
            _owner.Invalidate();
        }

        public void BringToFront() => _owner.BringToFront(this);
        public void SendToBack() => _owner.SendToBack(this);

        public void Draw(SKCanvas canvas)
        {
            if (!Visible || string.IsNullOrEmpty(Text)) return;

            using var typeface = SKTypeface.FromFamilyName(
                FontFamily,
                Bold ? SKFontStyleWeight.Bold : SKFontStyleWeight.Normal,
                SKFontStyleWidth.Normal,
                SKFontStyleSlant.Upright);

            using var font = new SKFont(typeface, FontSize);

            using var paint = new SKPaint
            {
                Color = new SKColor(TextColor.R, TextColor.G, TextColor.B, TextColor.A),
                IsAntialias = true
            };

            bool rotar = RotationDegrees != 0f;
            if (rotar)
            {
                canvas.Save();
                float centerX = Left + Width / 2f;
                float centerY = Top + Height / 2f;
                canvas.RotateDegrees(RotationDegrees, centerX, centerY);
            }

            float x = TextAlign switch
            {
                SKTextAlign.Left => Left,
                SKTextAlign.Right => Left + Width,
                _ => Left + Width / 2f
            };

            SKRect bounds = new SKRect();
            font.MeasureText(Text, out bounds, paint);
            float y = Top + Height / 2f - bounds.MidY;

            canvas.DrawText(Text, x, y, TextAlign, font, paint);

            if (rotar)
                canvas.Restore();
        }

        public void Dispose() { }
    }
}
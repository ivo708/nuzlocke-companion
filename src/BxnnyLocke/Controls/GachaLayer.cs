using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using SkiaSharp;
using Image = System.Drawing.Image;

namespace BxnnyLocke
{
    public class GachaLayer : IDisposable, IPositionable, IRotatable, IGachaCapa
    {
        private readonly GachaCanvas _owner;
        private GifAnimator _gif;
        private SKBitmap _staticImage;

        public bool Visible { get; set; } = true;
        public int Left { get; set; }
        public int Top { get; set; }

        public int Width { get; set; }
        public int Height { get; set; }

        public bool CenterImage { get; set; } = true;
        public bool Stretch { get; set; } = false;
        public float RotationDegrees { get; set; } = 0f;

        public int NativeImageWidth => (_gif?.CurrentFrame ?? _staticImage)?.Width ?? Width;
        public int NativeImageHeight => (_gif?.CurrentFrame ?? _staticImage)?.Height ?? Height;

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

        internal GachaLayer(GachaCanvas owner)
        {
            _owner = owner;
        }

        private Image _sourceImage;

        public Image Image
        {
            get => _sourceImage;
            set
            {
                _sourceImage = value;
                SetImage(value);
            }
        }

        private void SetImage(Image img)
        {
            _gif?.Dispose();
            _gif = null;
            _staticImage?.Dispose();
            _staticImage = null;

            if (img == null) return;

            bool isAnimatedGif =
                img.RawFormat.Equals(ImageFormat.Gif) &&
                img.GetFrameCount(new FrameDimension(img.FrameDimensionsList[0])) > 1;

            if (isAnimatedGif)
            {
                _gif = new GifAnimator(img);
                _gif.FrameChanged += (s, e) => _owner.Invalidate();
                if (Width == 0) Width = _gif.Width;
                if (Height == 0) Height = _gif.Height;
            }
            else
            {
                _staticImage = ToSKBitmap(img);
                if (Width == 0) Width = _staticImage.Width;
                if (Height == 0) Height = _staticImage.Height;
            }

            _owner.Invalidate();
        }

        private static SKBitmap ToSKBitmap(Image image)
        {
            using var ms = new MemoryStream();
            image.Save(ms, ImageFormat.Png);
            ms.Position = 0;
            return SKBitmap.Decode(ms);
        }

        public void StartAnimation()
        {
            _gif?.Start();
        }

        public void StopAnimation()
        {
            _gif?.Stop();
        }

        public void BringToFront() => _owner.BringToFront(this);
        public void SendToBack() => _owner.SendToBack(this);

        public void Draw(SKCanvas canvas)
        {
            if (!Visible) return;

            SKBitmap bmp = _gif?.CurrentFrame ?? _staticImage;
            if (bmp == null) return;

            bool rotar = RotationDegrees != 0f;
            if (rotar)
            {
                canvas.Save();
                float centerX = Left + Width / 2f;
                float centerY = Top + Height / 2f;
                canvas.RotateDegrees(RotationDegrees, centerX, centerY);
            }

            if (Stretch)
            {
                var dest = new SKRect(Left, Top, Left + Width, Top + Height);
                canvas.DrawBitmap(bmp, dest);
            }
            else
            {
                float x = Left + (Width - bmp.Width) / 2f;
                float y = Top + (Height - bmp.Height) / 2f;
                canvas.DrawBitmap(bmp, x, y);
            }

            if (rotar)
                canvas.Restore();
        }

        public void Dispose()
        {
            _gif?.Dispose();
            _staticImage?.Dispose();
        }
    }
}
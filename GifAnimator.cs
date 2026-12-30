using System;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;
using SkiaSharp;
using Image = System.Drawing.Image;

namespace BxnnyLocke
{
    /// <summary>
    /// Decodifica todos los frames de un GIF con SkiaSharp y va avanzando el
    /// frame "actual" con un Timer, respetando el delay real de cada frame.
    /// </summary>
    public class GifAnimator : IDisposable
    {
        private readonly SKCodec _codec;
        private readonly SKBitmap[] _frames;
        private readonly int[] _durationsMs;
        private readonly System.Windows.Forms.Timer _timer;
        private int _currentIndex;

        public int Width { get; }
        public int Height { get; }
        public SKBitmap CurrentFrame => _frames[_currentIndex];
        public bool IsAnimated => _frames.Length > 1;

        public event EventHandler FrameChanged;

        public GifAnimator(Image sourceGif)
        {
            using var ms = new MemoryStream();
            sourceGif.Save(ms, ImageFormat.Gif);
            ms.Position = 0;

            _codec = SKCodec.Create(new MemoryStream(ms.ToArray()));
            var info = _codec.Info;
            Width = info.Width;
            Height = info.Height;

            int frameCount = Math.Max(_codec.FrameCount, 1);
            _frames = new SKBitmap[frameCount];
            _durationsMs = new int[frameCount];

            for (int i = 0; i < frameCount; i++)
            {
                var bmp = new SKBitmap(info);
                var options = new SKCodecOptions(i);
                _codec.GetPixels(info, bmp.GetPixels(), options);
                _frames[i] = bmp;

                int duration = 100; // fallback razonable
                if (_codec.FrameCount > 0)
                {
                    var frameInfo = _codec.FrameInfo[i];
                    if (frameInfo.Duration > 0) duration = frameInfo.Duration;
                }
                _durationsMs[i] = duration;
            }

            _timer = new System.Windows.Forms.Timer();
            _timer.Tick += (s, e) => Advance();
        }

        private void Advance()
        {
            _currentIndex = (_currentIndex + 1) % _frames.Length;
            _timer.Interval = Math.Max(1, _durationsMs[_currentIndex]);
            FrameChanged?.Invoke(this, EventArgs.Empty);
        }

        public void Start()
        {
            if (!IsAnimated) return;
            _currentIndex = 0;
            _timer.Interval = Math.Max(1, _durationsMs[0]);
            _timer.Start();
        }

        public void Stop() => _timer.Stop();

        public void Dispose()
        {
            _timer.Stop();
            _timer.Dispose();
            foreach (var f in _frames) f.Dispose();
            _codec.Dispose();
        }
    }
}

using System.Collections.Generic;
using System.Windows.Forms;
using SkiaSharp;
using SkiaSharp.Views.Desktop;

namespace BxnnyLocke
{
    /// <summary>
    /// Sustituto de "poner 8 TransparentPictureBox superpuestos en el mismo
    /// Parent". Aquí solo hay UN control real de WinForms (este), y dentro
    /// gestionamos N capas (GachaLayer / GachaTextLayer) que se dibujan en
    /// orden, con alpha real, cada frame. Nada de DrawToBitmap, nada de
    /// WM_PRINT, nada de CaptureBackground.
    /// </summary>
    public class GachaCanvas : SKControl
    {
        private readonly List<IGachaCapa> _layers = new List<IGachaCapa>();

        public GachaCanvas()
        {
            // Redibuja a ~60fps mientras haya algo animando; barato aunque
            // no cambie nada porque solo compone bitmaps ya decodificados.
            var timer = new System.Windows.Forms.Timer { Interval = 16 };
            timer.Tick += (s, e) => Invalidate();
            timer.Start();
        }

        public GachaLayer CreateLayer()
        {
            var layer = new GachaLayer(this);
            _layers.Add(layer);
            return layer;
        }

        public GachaTextLayer CreateTextLayer()
        {
            var layer = new GachaTextLayer(this);
            _layers.Add(layer);
            return layer;
        }

        public void BringToFront(IGachaCapa layer)
        {
            if (_layers.Remove(layer))
                _layers.Add(layer); // se dibuja el último -> queda "encima"
        }

        public void SendToBack(IGachaCapa layer)
        {
            if (_layers.Remove(layer))
                _layers.Insert(0, layer); // se dibuja el primero -> queda "detrás"
        }

        protected override void OnPaintSurface(SKPaintSurfaceEventArgs e)
        {
            var canvas = e.Surface.Canvas;
            canvas.Clear(SKColors.Transparent);

            foreach (var layer in _layers)
                layer.Draw(canvas);

            base.OnPaintSurface(e);
        }
    }
}
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace BxnnyLocke
{
    public class TransparentPictureBox : Control
    {
        private Image _image = null;
        private Bitmap backgroundCache = null;
        private bool animating = false;

        // Mientras esto es true, OnPaint no dibuja nada propio. Es la pieza
        // que faltaba: cuando Parent.DrawToBitmap nos incluye a nosotros
        // mismos (somos hijos del padre), sin este flag horneábamos nuestro
        // frame VIEJO dentro del fondo capturado, y luego pintábamos el
        // frame NUEVO encima -> las dos copias desalineadas que veías.
        private bool isCapturingBackground = false;

        // Fuerza la recaptura del fondo en cada frame, independientemente de
        // si el GIF de ESTE control está animando o no (por si lo que se
        // mueve es un hermano).
        private readonly System.Windows.Forms.Timer backgroundTimer;

        public TransparentPictureBox()
        {
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer |
                          ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint, true);

            backgroundTimer = new System.Windows.Forms.Timer { Interval = 16 }; // ~60 fps
            backgroundTimer.Tick += (s, e) =>
            {
                CaptureBackground();
                Invalidate();
            };
        }

        // Hacer el control “transparente” en Windows
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x20; // WS_EX_TRANSPARENT
                return cp;
            }
        }

        // Capturar el fondo del padre cuando se asigna
        protected override void OnParentChanged(EventArgs e)
        {
            base.OnParentChanged(e);
            CaptureBackground();
        }

        protected override void OnMove(EventArgs e)
        {
            base.Invalidate();
        }

        // Captura el fondo del control padre.
        public void CaptureBackground()
        {
            if (Parent == null) return;

            if (backgroundCache == null ||
                backgroundCache.Width != Parent.Width ||
                backgroundCache.Height != Parent.Height)
            {
                backgroundCache?.Dispose();
                backgroundCache = new Bitmap(Math.Max(1, Parent.Width), Math.Max(1, Parent.Height));
            }

            isCapturingBackground = true;
            try
            {
                Parent.DrawToBitmap(backgroundCache, new Rectangle(0, 0, Parent.Width, Parent.Height));
            }
            finally
            {
                isCapturingBackground = false;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (isCapturingBackground)
            {
                // Nos están "fotografiando" como parte del fondo (el nuestro
                // propio, o el de algún hermano que también nos incluye).
                // No dibujamos nada -> aportamos transparencia real, no
                // nuestro frame anterior.
                return;
            }

            // Dibujar fondo capturado
            if (backgroundCache != null)
            {
                e.Graphics.DrawImage(backgroundCache, -Left, -Top);
            }

            // Dibujar GIF animado
            if (_image != null)
            {
                if (animating && ImageAnimator.CanAnimate(_image))
                    ImageAnimator.UpdateFrames(_image);

                e.Graphics.DrawImage(_image, (Width / 2) - (_image.Width / 2),
                                             (Height / 2) - (_image.Height / 2));
            }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            // No dibujar fondo para mantener transparencia
        }

        // Propiedad Image (no empieza a animar automáticamente)
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public new Image Image
        {
            get => _image;
            set
            {
                if (_image != null && animating)
                    ImageAnimator.StopAnimate(_image, OnFrameChanged);

                _image = value;
                animating = false; // no animar automáticamente
                this.Invalidate();
            }
        }

        // Inicia animación del GIF Y activa el refresco continuo del fondo
        public void StartAnimation()
        {
            if (_image != null && ImageAnimator.CanAnimate(_image) && !animating)
            {
                ImageAnimator.Animate(_image, OnFrameChanged);
                animating = true;
            }
            backgroundTimer.Start();
        }

        // Detiene animación del GIF y el refresco continuo del fondo
        public void StopAnimation()
        {
            if (_image != null && animating)
            {
                ImageAnimator.StopAnimate(_image, OnFrameChanged);
                animating = false;
            }
            backgroundTimer.Stop();
        }

        // Llama a Invalidate en cada frame del GIF
        private void OnFrameChanged(object sender, EventArgs e)
        {
            this.Invalidate();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                backgroundTimer.Stop();
                backgroundTimer.Dispose();
                if (_image != null && animating)
                    ImageAnimator.StopAnimate(_image, OnFrameChanged);
                backgroundCache?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
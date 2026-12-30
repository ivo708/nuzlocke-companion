using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer; // Evita la ambigüedad con System.Threading.Timer

namespace ControlesPersonalizados
{
    /// <summary>
    /// Control de ruleta para selección de opciones (no de casino).
    /// - Al crearse, gira lentamente de forma continua (idle).
    /// - Al llamar a Girar(), acelera y luego frena hasta detenerse en una opción,
    ///   marcada por la flecha fija en la parte superior.
    /// </summary>
    public class RuletaControl : Control
    {
        private List<string> opciones = new List<string>();
        private float anguloActual = 0f;

        private readonly Timer timerIdle;
        private readonly Timer timerGiro;

        private const float VelocidadIdle = 0.4f;   // grados por tick en reposo
        private float velocidadGiro = 0f;

        private bool girando = false;
        private readonly Random rnd = new Random();
        private Action<string> callbackResultado;

        private readonly Timer timerParpadeo;
        private bool parpadeando = false;
        private bool parpadeoEncendido = false;
        private int sectorSeleccionado = -1;
        private int ticksParpadeo = 0;

        private const int ParpadeosTotales = 3;
        private const int IntervaloParpadeo = 500;

        /// <summary>
        /// Factor de frenado aplicado en cada tick del giro (velocidadGiro *= Friccion).
        /// Cuanto más cercano a 1, más tarda en frenar (giro más largo).
        /// Cuanto más bajo (ej. 0.95), frena antes (giro más corto).
        /// Valor recomendado entre 0.98 y 0.997 (por defecto 0.992, para un giro largo con frenado progresivo).
        /// </summary>
        [Category("Comportamiento")]
        [Description("Factor de frenado por tick durante el giro. Más cercano a 1 = frena más despacio (giro más largo).")]
        [DefaultValue(0.992f)]
        public float Friccion { get; set; } = 0.992f;

        /// <summary>
        /// Si es true, cada Girar() aplica una pequeña variación aleatoria alrededor de Friccion
        /// (para que el resultado no sea perfectamente predecible). Si es false, se usa Friccion tal cual.
        /// </summary>
        [Category("Comportamiento")]
        [DefaultValue(true)]
        public bool VariarFriccionAleatoriamente { get; set; } = true;

        private float friccionAplicada = 0.992f; // valor realmente usado en el giro en curso

        private static readonly Color[] Paleta =
        {
            Color.OrangeRed, Color.SteelBlue, Color.Gold, Color.MediumSeaGreen,
            Color.MediumPurple, Color.Tomato, Color.Turquoise, Color.HotPink,
            Color.DarkOrange, Color.CornflowerBlue
        };

        // Se oculta del diseñador porque es una colección que se asigna por código
        // (en tiempo de ejecución). Esto evita el aviso de serialización del IDE.
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<string> Opciones
        {
            get => opciones;
            set
            {
                opciones = value ?? new List<string>();
                Invalidate();
            }
        }

        /// <summary>Indica si la ruleta está actualmente en un giro (tirada) activo.</summary>
        [Browsable(false)]
        public bool EstaGirando => girando;

        // ---------- Apariencia: marco ----------

        [Category("Apariencia - Marco")]
        [Description("Color principal del marco exterior de la ruleta.")]
        [DefaultValue(typeof(Color), "SaddleBrown")]
        public Color ColorMarco { get; set; } = Color.SaddleBrown;

        [Category("Apariencia - Marco")]
        [Description("Grosor en píxeles del marco exterior.")]
        [DefaultValue(14)]
        public int GrosorMarco { get; set; } = 14;

        [Category("Apariencia - Marco")]
        [Description("Muestra pequeñas clavijas/bombillas decorativas alrededor del marco.")]
        [DefaultValue(true)]
        public bool MostrarClavijasMarco { get; set; } = true;

        [Category("Apariencia - Marco")]
        [Description("Color de las clavijas decorativas del marco.")]
        [DefaultValue(typeof(Color), "Gold")]
        public Color ColorClavijas { get; set; } = Color.Gold;

        [Category("Apariencia - Marco")]
        [Description("Cantidad de clavijas decorativas distribuidas en el marco.")]
        [DefaultValue(16)]
        public int CantidadClavijas { get; set; } = 16;

        // ---------- Apariencia: centro ----------

        [Category("Apariencia - Centro")]
        [Description("Color de relleno del círculo central (se usa solo si no hay ImagenCentro).")]
        [DefaultValue(typeof(Color), "Gainsboro")]
        public Color ColorCentro { get; set; } = Color.Gainsboro;

        [Category("Apariencia - Centro")]
        [Description("Radio en píxeles del círculo central.")]
        [DefaultValue(28)]
        public int RadioCentro { get; set; } = 28;

        /// <summary>
        /// Imagen a mostrar recortada en círculo en el centro de la ruleta (tiene prioridad sobre TextoCentro).
        /// Por defecto usa el recurso Properties.Resources.CentroRuleta (p.ej. una pokéball),
        /// pero puede sustituirse por cualquier otra imagen asignando esta propiedad.
        /// </summary>
        [Category("Apariencia - Centro")]
        [Description("Imagen a mostrar recortada en círculo en el centro (tiene prioridad sobre TextoCentro). Por defecto: Properties.Resources.CentroRuleta.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Image ImagenCentro { get; set; }

        [Category("Apariencia - Centro")]
        [Description("Texto opcional a mostrar en el centro si no hay ImagenCentro (p.ej. un logo o icono corto).")]
        [DefaultValue("")]
        public string TextoCentro { get; set; } = "";

        [Category("Apariencia - Centro")]
        [Description("Color del texto central, si se usa TextoCentro.")]
        [DefaultValue(typeof(Color), "Black")]
        public Color ColorTextoCentro { get; set; } = Color.Black;

        // ---------- Apariencia: flecha indicadora ----------

        [Category("Apariencia - Flecha")]
        [Description("Color de relleno de la flecha que indica la opción seleccionada.")]
        [DefaultValue(typeof(Color), "Yellow")]
        public Color ColorFlecha { get; set; } = Color.Yellow;

        [Category("Apariencia - Flecha")]
        [Description("Color del borde de la flecha que indica la opción seleccionada.")]
        [DefaultValue(typeof(Color), "DarkSlateGray")]
        public Color ColorBordeFlecha { get; set; } = Color.DarkSlateGray;

        public RuletaControl()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                      ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);

            timerIdle = new Timer { Interval = 30 };
            timerIdle.Tick += TimerIdle_Tick;

            timerGiro = new Timer { Interval = 15 };
            timerGiro.Tick += TimerGiro_Tick;

            timerParpadeo = new Timer { Interval = IntervaloParpadeo };
            timerParpadeo.Tick += TimerParpadeo_Tick;

            this.HandleCreated += (s, e) => IniciarRotacionLenta();
        }

        /// <summary>Pone (o vuelve a poner) la ruleta a girar lentamente de forma indefinida.</summary>
        public void IniciarRotacionLenta()
        {
            if (girando) return;
            timerGiro.Stop();
            timerIdle.Start();
        }

        /// <summary>
        /// Detiene la rotación lenta y ejecuta un giro rápido con frenado progresivo.
        /// Cuando termina, invoca callback con la opción resultante.
        /// </summary>
        public void Girar(Action<string> callback)
        {
            if (girando || opciones.Count == 0) return;

            callbackResultado = callback;
            timerIdle.Stop();
            girando = true;

            // Velocidad inicial aleatoria para variar la duración del giro (más alta = giro más largo).
            velocidadGiro = (float)(rnd.NextDouble() * 20 + 40); // entre 40 y 60 grados/tick

            // La fricción se toma de la propiedad pública Friccion (respeta lo que configure el usuario).
            if (VariarFriccionAleatoriamente)
            {
                // Pequeña variación (+/- 0.005) alrededor del valor configurado, no lo sustituye del todo.
                float variacion = (float)(rnd.NextDouble() * 0.01 - 0.005);
                friccionAplicada = Friccion + variacion;
            }
            else
            {
                friccionAplicada = Friccion;
            }

            timerGiro.Start();
        }

        private void TimerIdle_Tick(object sender, EventArgs e)
        {
            anguloActual = (anguloActual + VelocidadIdle) % 360f;
            Invalidate();
        }

        private void TimerGiro_Tick(object sender, EventArgs e)
        {
            anguloActual = (anguloActual + velocidadGiro) % 360f;
            velocidadGiro *= friccionAplicada;

            if (velocidadGiro < 0.05f)
            {
                timerGiro.Stop();

                sectorSeleccionado = ObtenerIndiceSeleccionado();
                IniciarParpadeo();
            }

            Invalidate();
        }

        /// <summary>Calcula qué opción queda bajo la flecha fija (arriba) según el ángulo actual.</summary>
        
        private int ObtenerIndiceSeleccionado()
        {
            int n = opciones.Count;
            if (n == 0) return -1;

            float anguloPorSector = 360f / n;
            const float anguloFlecha = 270f;
            float anguloRelativo = (anguloFlecha - anguloActual + 360f) % 360f;

            return (int)(anguloRelativo / anguloPorSector) % n;
        }
        private string ObtenerOpcionSeleccionada()
        {
            int index = ObtenerIndiceSeleccionado();
            if (index < 0) return null;
            return opciones[index];
        }

        private void IniciarParpadeo()
        {
            parpadeando = true;
            parpadeoEncendido = true;
            ticksParpadeo = 0;
            timerParpadeo.Start();
            Invalidate();
        }

        private void TimerParpadeo_Tick(object sender, EventArgs e)
        {
            parpadeoEncendido = !parpadeoEncendido;
            ticksParpadeo++;
            Invalidate();

            // Cada "parpadeo" completo = encendido + apagado = 2 ticks.
            if (ticksParpadeo >= ParpadeosTotales * 2)
            {
                timerParpadeo.Stop();
                parpadeando = false;
                girando = false;

                string resultado = sectorSeleccionado >= 0 && sectorSeleccionado < opciones.Count
                    ? opciones[sectorSeleccionado]
                    : null;

                sectorSeleccionado = -1;
                Invalidate();

                callbackResultado?.Invoke(resultado);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            int n = opciones.Count;
            if (n == 0)
            {
                using (var f = new Font("Segoe UI", 10))
                    g.DrawString("Sin opciones", f, Brushes.Gray, 10, 10);
                return;
            }

            int diametro = Math.Min(Width, Height) - 30;
            if (diametro < 10) return;

            var rect = new Rectangle((Width - diametro) / 2, (Height - diametro) / 2, diametro, diametro);
            float anguloPorSector = 360f / n;
            PointF centro = new PointF(rect.X + rect.Width / 2f, rect.Y + rect.Height / 2f);

            for (int i = 0; i < n; i++)
            {
                float inicio = anguloActual + i * anguloPorSector;

                Color colorSector = Paleta[i % Paleta.Length];
                if (parpadeando && i == sectorSeleccionado && parpadeoEncendido)
                    colorSector = Aclarar(colorSector, 0.4f);

                using (Brush b = new SolidBrush(colorSector))
                    g.FillPie(b, rect, inicio, anguloPorSector);

                g.DrawPie(Pens.Black, rect, inicio, anguloPorSector);

                // Texto centrado en cada sector, orientado en dirección radial (mirando hacia/desde el centro).
                float anguloTexto = inicio + anguloPorSector / 2f;
                double rad = anguloTexto * Math.PI / 180.0;

                // El punto de anclaje se sitúa en el centro del "anillo" disponible (entre el hub central
                // y el borde exterior), no pegado al borde, para que quede el máximo espacio posible a
                // ambos lados y el texto no se recorte de forma exagerada.
                float margenHub = RadioCentro + 10f;
                float margenBorde = diametro / 2f - 10f;
                float radioTexto = (margenHub + margenBorde) / 2f;

                PointF posTexto = new PointF(
                    centro.X + (float)(radioTexto * Math.Cos(rad)),
                    centro.Y + (float)(radioTexto * Math.Sin(rad)));

                using (var f = new Font("Segoe UI", 9, FontStyle.Bold))
                {
                    var texto = opciones[i];

                    // Espacio disponible en dirección radial (la "anchura" de cada línea, ya que el texto
                    // se dibuja mirando hacia/desde el centro): al estar el punto de anclaje centrado en el
                    // anillo, esto es simplemente el ancho total del anillo entre el hub y el borde.
                    float anchoDisponible = Math.Max(24f, margenBorde - margenHub);

                    var lineas = DividirTextoEnLineas(g, texto, f, anchoDisponible, 3);

                    // Ángulo de rotación del texto: sigue la dirección radial del sector.
                    // Se normaliza y, si quedaría "cabeza abajo" (entre 90° y 270°), se le suman 180°
                    // para que siga siendo legible de izquierda a derecha.
                    float anguloRotacion = anguloTexto;
                    float normalizado = ((anguloRotacion % 360f) + 360f) % 360f;
                    if (normalizado > 90f && normalizado < 270f)
                        anguloRotacion += 180f;

                    float altoLinea = f.GetHeight(g);
                    float altoBloque = lineas.Count * altoLinea;

                    var estadoGrafico = g.Save();
                    g.TranslateTransform(posTexto.X, posTexto.Y);
                    g.RotateTransform(anguloRotacion);

                    for (int lin = 0; lin < lineas.Count; lin++)
                    {
                        var tamLinea = g.MeasureString(lineas[lin], f);
                        float y = -altoBloque / 2f + lin * altoLinea;
                        g.DrawString(lineas[lin], f, Brushes.White, -tamLinea.Width / 2, y);
                    }

                    g.Restore(estadoGrafico);
                }
            }

            // ---------- Marco decorativo ----------
            DibujarMarco(g, rect, centro, diametro);

            // ---------- Centro (hub) ----------
            DibujarCentro(g, centro);

            // Flecha fija apuntando hacia el centro desde arriba.
            PointF puntaSup = new PointF(centro.X, rect.Y - 5);
            Point[] flecha =
            {
                new Point((int)centro.X - 10, (int)puntaSup.Y),
                new Point((int)centro.X + 10, (int)puntaSup.Y),
                new Point((int)centro.X, (int)(puntaSup.Y + 20))
            };
            using (Brush brushFlecha = new SolidBrush(ColorFlecha))
                g.FillPolygon(brushFlecha, flecha);
            using (Pen penFlecha = new Pen(ColorBordeFlecha))
                g.DrawPolygon(penFlecha, flecha);
        }

        /// <summary>Dibuja un marco biselado alrededor de la ruleta, con clavijas decorativas opcionales.</summary>
        private void DibujarMarco(Graphics g, Rectangle rectRuleta, PointF centro, int diametro)
        {
            if (GrosorMarco <= 0) return;

            float radioExterior = diametro / 2f + GrosorMarco;
            var rectMarco = new RectangleF(
                centro.X - radioExterior, centro.Y - radioExterior,
                radioExterior * 2, radioExterior * 2);

            // Anillo con degradado para dar sensación de volumen (bisel).
            using (var path = new GraphicsPath())
            {
                path.AddEllipse(rectMarco);
                using (var brush = new PathGradientBrush(path))
                {
                    brush.CenterColor = Aclarar(ColorMarco, 0.35f);
                    brush.SurroundColors = new[] { Oscurecer(ColorMarco, 0.35f) };
                    using (var pen = new Pen(brush, GrosorMarco))
                        g.DrawEllipse(pen, rectRuleta.X - GrosorMarco / 2f, rectRuleta.Y - GrosorMarco / 2f,
                            rectRuleta.Width + GrosorMarco, rectRuleta.Height + GrosorMarco);
                }
            }

            // Filo exterior e interior para marcar bien el borde.
            g.DrawEllipse(new Pen(Oscurecer(ColorMarco, 0.5f), 2), rectMarco);
            g.DrawEllipse(new Pen(Color.Black, 2), rectRuleta);

            // Clavijas decorativas repartidas por el marco.
            if (MostrarClavijasMarco && CantidadClavijas > 0)
            {
                float radioClavija = Math.Max(4f, GrosorMarco * 0.28f);
                float radioColocacion = diametro / 2f + GrosorMarco / 2f;

                for (int i = 0; i < CantidadClavijas; i++)
                {
                    double ang = (360.0 / CantidadClavijas) * i * Math.PI / 180.0;
                    float x = centro.X + (float)(radioColocacion * Math.Cos(ang));
                    float y = centro.Y + (float)(radioColocacion * Math.Sin(ang));

                    var rectClavija = new RectangleF(x - radioClavija, y - radioClavija, radioClavija * 2, radioClavija * 2);
                    using (Brush b = new SolidBrush(ColorClavijas))
                        g.FillEllipse(b, rectClavija);
                    g.DrawEllipse(Pens.Black, rectClavija);
                }
            }
        }

        /// <summary>Dibuja el centro (hub) de la ruleta: imagen (por defecto, la pokéball de Resources.CentroRuleta),
        /// texto, o solo color, con borde.</summary>
        private void DibujarCentro(Graphics g, PointF centro)
        {
            if (RadioCentro <= 0) return;

            var rectCentro = new RectangleF(centro.X - RadioCentro, centro.Y - RadioCentro, RadioCentro * 2, RadioCentro * 2);

            using (var path = new GraphicsPath())
            {
                path.AddEllipse(rectCentro);

                if (ImagenCentro != null)
                {
                    var oldInterpolacion = g.InterpolationMode;
                    var oldPixelOffset = g.PixelOffsetMode;
                    var oldSuavizado = g.SmoothingMode;

                    // Escalado tipo "pixel art" (nearest neighbor), sin suavizado, para que la imagen
                    // central (p. ej. una pokéball con estilo retro) no salga difuminada al escalarla.
                    // No se recorta en círculo: el PNG ya trae su propia forma/transparencia.
                    g.InterpolationMode = InterpolationMode.NearestNeighbor;
                    g.PixelOffsetMode = PixelOffsetMode.Half;
                    g.SmoothingMode = SmoothingMode.None;

                    g.DrawImage(ImagenCentro, Rectangle.Round(rectCentro));

                    g.SmoothingMode = oldSuavizado;
                    g.PixelOffsetMode = oldPixelOffset;
                    g.InterpolationMode = oldInterpolacion;

                    // Sin borde negro alrededor de la imagen: se deja tal cual, sin círculo que la recorte visualmente.
                }
                else
                {
                    using (var brush = new PathGradientBrush(path))
                    {
                        brush.CenterColor = Aclarar(ColorCentro, 0.25f);
                        brush.SurroundColors = new[] { ColorCentro };
                        g.FillPath(brush, path);
                    }

                    if (!string.IsNullOrEmpty(TextoCentro))
                    {
                        using (var f = new Font("Segoe UI", Math.Max(6f, RadioCentro * 0.45f), FontStyle.Bold))
                        using (Brush textoBrush = new SolidBrush(ColorTextoCentro))
                        {
                            var tam = g.MeasureString(TextoCentro, f);
                            g.DrawString(TextoCentro, f, textoBrush, centro.X - tam.Width / 2, centro.Y - tam.Height / 2);
                        }
                    }

                    // El borde negro solo se dibuja para el círculo de color/texto (sin imagen), para darle definición.
                    g.DrawEllipse(new Pen(Color.Black, 2), rectCentro);
                }
            }
        }

        /// <summary>
        /// Divide un texto en varias líneas para que ninguna supere <paramref name="maxAncho"/> píxeles,
        /// con un máximo de <paramref name="maxLineas"/> líneas. Si una sola palabra no cabe entera, se
        /// trocea carácter a carácter. Si el texto no cabe ni siquiera usando el máximo de líneas, la
        /// última línea se recorta y se le añaden puntos suspensivos ("…").
        /// </summary>
        private static List<string> DividirTextoEnLineas(Graphics g, string texto, Font f, float maxAncho, int maxLineas)
        {
            if (string.IsNullOrEmpty(texto))
                return new List<string> { texto ?? string.Empty };

            // Paso 1: partir en "fragmentos" que quepan individualmente en maxAncho
            // (una palabra normal es un fragmento; una palabra demasiado larga se trocea por caracteres).
            var fragmentos = new List<string>();
            foreach (var palabra in texto.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries))
            {
                if (g.MeasureString(palabra, f).Width <= maxAncho)
                {
                    fragmentos.Add(palabra);
                    continue;
                }

                string trozo = "";
                foreach (char c in palabra)
                {
                    if (trozo.Length > 0 && g.MeasureString(trozo + c, f).Width > maxAncho)
                    {
                        fragmentos.Add(trozo);
                        trozo = c.ToString();
                    }
                    else
                    {
                        trozo += c;
                    }
                }
                if (trozo.Length > 0)
                    fragmentos.Add(trozo);
            }

            // Paso 2: agrupar los fragmentos en líneas que quepan en el ancho disponible.
            var todasLasLineas = new List<string>();
            string lineaActual = "";
            foreach (var frag in fragmentos)
            {
                string candidata = string.IsNullOrEmpty(lineaActual) ? frag : lineaActual + " " + frag;
                if (g.MeasureString(candidata, f).Width <= maxAncho)
                {
                    lineaActual = candidata;
                }
                else
                {
                    if (!string.IsNullOrEmpty(lineaActual))
                        todasLasLineas.Add(lineaActual);
                    lineaActual = frag;
                }
            }
            if (!string.IsNullOrEmpty(lineaActual))
                todasLasLineas.Add(lineaActual);

            if (todasLasLineas.Count == 0)
                todasLasLineas.Add(texto);

            // Paso 3: si sobran líneas respecto al máximo permitido, se recorta y se añaden puntos suspensivos.
            if (todasLasLineas.Count <= maxLineas)
                return todasLasLineas;

            var lineasFinales = todasLasLineas.GetRange(0, maxLineas);
            lineasFinales[maxLineas - 1] = TruncarConElipsis(g, lineasFinales[maxLineas - 1], f, maxAncho);
            return lineasFinales;
        }

        /// <summary>Recorta una línea de texto, carácter a carácter, hasta que quepa junto con "…" en maxAncho.</summary>
        private static string TruncarConElipsis(Graphics g, string linea, Font f, float maxAncho)
        {
            const string elipsis = "…";

            if (g.MeasureString(linea + elipsis, f).Width <= maxAncho)
                return linea + elipsis;

            string resultado = linea;
            while (resultado.Length > 0 && g.MeasureString(resultado + elipsis, f).Width > maxAncho)
            {
                resultado = resultado.Substring(0, resultado.Length - 1);
            }

            return (resultado.TrimEnd() + elipsis);
        }

        private static Color Aclarar(Color c, float factor)
        {
            int r = c.R + (int)((255 - c.R) * factor);
            int gr = c.G + (int)((255 - c.G) * factor);
            int b = c.B + (int)((255 - c.B) * factor);
            return Color.FromArgb(c.A, Clamp(r), Clamp(gr), Clamp(b));
        }

        private static Color Oscurecer(Color c, float factor)
        {
            int r = (int)(c.R * (1 - factor));
            int gr = (int)(c.G * (1 - factor));
            int b = (int)(c.B * (1 - factor));
            return Color.FromArgb(c.A, Clamp(r), Clamp(gr), Clamp(b));
        }

        public void DetenerRotacion()
        {
            timerIdle.Stop();
            timerGiro.Stop();
            timerParpadeo.Stop();
            girando = false;
            parpadeando = false;
        }

        private static int Clamp(int v) => Math.Max(0, Math.Min(255, v));

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                timerIdle?.Dispose();
                timerGiro?.Dispose();
                timerParpadeo?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
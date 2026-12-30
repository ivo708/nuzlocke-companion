namespace BxnnyLocke
{
    partial class vistaTiradaGacha
    {
        /// <summary> 
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de componentes

        /// <summary> 
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            gifCreacion = new PictureBox();
            Fondo = new PictureBox();
            Lunala = new PictureBox();
            FadeOutBlanco = new PictureBox();
            PokemonSprite = new PictureBox();
            RotomDex = new PictureBox();
            EfectoScan = new PictureBox();
            pokeBall = new PictureBox();
            etiquetaNat = new Label();
            etiquetaHab = new Label();
            etiquetaIVs = new Label();
            ((System.ComponentModel.ISupportInitialize)gifCreacion).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Fondo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Lunala).BeginInit();
            ((System.ComponentModel.ISupportInitialize)FadeOutBlanco).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PokemonSprite).BeginInit();
            ((System.ComponentModel.ISupportInitialize)RotomDex).BeginInit();
            ((System.ComponentModel.ISupportInitialize)EfectoScan).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pokeBall).BeginInit();
            SuspendLayout();
            // 
            // gifCreacion
            // 
            gifCreacion.Location = new Point(207, 190);
            gifCreacion.Name = "gifCreacion";
            gifCreacion.Size = new Size(166, 154);
            gifCreacion.TabIndex = 0;
            gifCreacion.TabStop = false;
            // 
            // Fondo
            // 
            Fondo.Location = new Point(17, 20);
            Fondo.Name = "Fondo";
            Fondo.Size = new Size(77, 85);
            Fondo.TabIndex = 1;
            Fondo.TabStop = false;
            // 
            // Lunala
            // 
            Lunala.Image = Properties.Resources.Lunala;
            Lunala.Location = new Point(206, 606);
            Lunala.Name = "Lunala";
            Lunala.Size = new Size(170, 150);
            Lunala.TabIndex = 2;
            Lunala.TabStop = false;
            // 
            // FadeOutBlanco
            // 
            FadeOutBlanco.Location = new Point(602, 112);
            FadeOutBlanco.Name = "FadeOutBlanco";
            FadeOutBlanco.Size = new Size(100, 50);
            FadeOutBlanco.TabIndex = 3;
            FadeOutBlanco.TabStop = false;
            // 
            // PokemonSprite
            // 
            PokemonSprite.Location = new Point(224, 33);
            PokemonSprite.Name = "PokemonSprite";
            PokemonSprite.Size = new Size(135, 179);
            PokemonSprite.TabIndex = 4;
            PokemonSprite.TabStop = false;
            // 
            // RotomDex
            // 
            RotomDex.Location = new Point(36, 607);
            RotomDex.Name = "RotomDex";
            RotomDex.Size = new Size(149, 154);
            RotomDex.TabIndex = 5;
            RotomDex.TabStop = false;
            // 
            // EfectoScan
            // 
            EfectoScan.Image = Properties.Resources.EfectoScan;
            EfectoScan.Location = new Point(120, 33);
            EfectoScan.Name = "EfectoScan";
            EfectoScan.Size = new Size(368, 179);
            EfectoScan.TabIndex = 6;
            EfectoScan.TabStop = false;
            // 
            // pokeBall
            // 
            pokeBall.Location = new Point(262, -61);
            pokeBall.Name = "pokeBall";
            pokeBall.Size = new Size(60, 59);
            pokeBall.TabIndex = 7;
            pokeBall.TabStop = false;
            // 
            // etiquetaNat
            // 
            etiquetaNat.AutoSize = true;
            etiquetaNat.BackColor = Color.Transparent;
            etiquetaNat.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold);
            etiquetaNat.ForeColor = Color.MediumBlue;
            etiquetaNat.Location = new Point(381, 114);
            etiquetaNat.Name = "etiquetaNat";
            etiquetaNat.Size = new Size(88, 30);
            etiquetaNat.TabIndex = 8;
            etiquetaNat.Text = "AFABLE";
            // 
            // etiquetaHab
            // 
            etiquetaHab.AutoSize = true;
            etiquetaHab.BackColor = Color.Transparent;
            etiquetaHab.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            etiquetaHab.ForeColor = Color.MediumBlue;
            etiquetaHab.Location = new Point(382, 42);
            etiquetaHab.Name = "etiquetaHab";
            etiquetaHab.Size = new Size(197, 30);
            etiquetaHab.TabIndex = 9;
            etiquetaHab.Text = "SOMBRA TRAMPA";
            // 
            // etiquetaIVs
            // 
            etiquetaIVs.AutoSize = true;
            etiquetaIVs.BackColor = Color.Transparent;
            etiquetaIVs.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold);
            etiquetaIVs.ForeColor = Color.MediumBlue;
            etiquetaIVs.Location = new Point(136, 84);
            etiquetaIVs.Name = "etiquetaIVs";
            etiquetaIVs.Size = new Size(63, 30);
            etiquetaIVs.TabIndex = 10;
            etiquetaIVs.Text = "6X31";
            // 
            // vistaTiradaGacha
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(etiquetaNat);
            Controls.Add(etiquetaHab);
            Controls.Add(etiquetaIVs);
            Controls.Add(pokeBall);
            Controls.Add(EfectoScan);
            Controls.Add(RotomDex);
            Controls.Add(PokemonSprite);
            Controls.Add(FadeOutBlanco);
            Controls.Add(Lunala);
            Controls.Add(gifCreacion);
            Controls.Add(Fondo);
            Name = "vistaTiradaGacha";
            Size = new Size(584, 600);
            ((System.ComponentModel.ISupportInitialize)gifCreacion).EndInit();
            ((System.ComponentModel.ISupportInitialize)Fondo).EndInit();
            ((System.ComponentModel.ISupportInitialize)Lunala).EndInit();
            ((System.ComponentModel.ISupportInitialize)FadeOutBlanco).EndInit();
            ((System.ComponentModel.ISupportInitialize)PokemonSprite).EndInit();
            ((System.ComponentModel.ISupportInitialize)RotomDex).EndInit();
            ((System.ComponentModel.ISupportInitialize)EfectoScan).EndInit();
            ((System.ComponentModel.ISupportInitialize)pokeBall).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button button1;
        private PictureBox gifCreacion;
        private PictureBox Fondo;
        private PictureBox Lunala;
        private PictureBox FadeOutBlanco;
        private PictureBox PokemonSprite;
        private PictureBox RotomDex;
        private PictureBox EfectoScan;
        private PictureBox pokeBall;
        private Label etiquetaIVs;
        private Label etiquetaHab;
        private Label etiquetaNat;
    }
}

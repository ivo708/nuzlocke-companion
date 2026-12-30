namespace BxnnyLocke
{
    partial class VistaPrograma
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(VistaPrograma));
            panelContenido = new Panel();
            marginTop = new PictureBox();
            panelSidebar = new Panel();
            rolTitulo = new Label();
            rolValor = new Label();
            puntosTitulo = new Label();
            puntosValor = new Label();
            tablaSidebar = new TableLayoutPanel();
            botonHome = new Button();
            botonGacha = new Button();
            botonRol = new Button();
            botonMiscelanea = new Button();
            botonPokePaste = new Button();
            botonVisorPokemon = new Button();
            botonTienda = new Button();
            botonLogros = new Button();
            sidebarMargin = new Panel();
            ((System.ComponentModel.ISupportInitialize)marginTop).BeginInit();
            panelSidebar.SuspendLayout();
            tablaSidebar.SuspendLayout();
            SuspendLayout();
            // 
            // panelContenido
            // 
            panelContenido.AutoSize = true;
            panelContenido.BackColor = Color.FromArgb(20, 30, 40);
            panelContenido.Dock = DockStyle.Fill;
            panelContenido.Location = new Point(151, 0);
            panelContenido.Name = "panelContenido";
            panelContenido.Padding = new Padding(0, 5, 0, 5);
            panelContenido.Size = new Size(583, 611);
            panelContenido.TabIndex = 1;
            // 
            // marginTop
            // 
            marginTop.BackColor = Color.FromArgb(10, 20, 30);
            marginTop.Dock = DockStyle.Fill;
            marginTop.Location = new Point(0, 0);
            marginTop.Margin = new Padding(0);
            marginTop.Name = "marginTop";
            marginTop.Size = new Size(150, 30);
            marginTop.TabIndex = 1;
            marginTop.TabStop = false;
            // 
            // panelSidebar
            // 
            panelSidebar.BackColor = Color.FromArgb(25, 35, 45);
            panelSidebar.Controls.Add(rolTitulo);
            panelSidebar.Controls.Add(rolValor);
            panelSidebar.Controls.Add(puntosTitulo);
            panelSidebar.Controls.Add(puntosValor);
            panelSidebar.Controls.Add(tablaSidebar);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Location = new Point(0, 0);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(150, 611);
            panelSidebar.TabIndex = 3;
            // 
            // rolTitulo
            // 
            rolTitulo.Dock = DockStyle.Bottom;
            rolTitulo.Font = new Font("MS Gothic", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rolTitulo.ForeColor = Color.FromArgb(80, 200, 255);
            rolTitulo.Location = new Point(0, 461);
            rolTitulo.Name = "rolTitulo";
            rolTitulo.Padding = new Padding(2, 0, 0, 0);
            rolTitulo.Size = new Size(150, 35);
            rolTitulo.TabIndex = 2;
            rolTitulo.Text = "ROL :\r\n\r\n";
            // 
            // rolValor
            // 
            rolValor.Dock = DockStyle.Bottom;
            rolValor.Font = new Font("MS Gothic", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rolValor.ForeColor = Color.FromArgb(80, 200, 255);
            rolValor.Location = new Point(0, 496);
            rolValor.Name = "rolValor";
            rolValor.Padding = new Padding(2, 0, 0, 0);
            rolValor.Size = new Size(150, 55);
            rolValor.TabIndex = 3;
            rolValor.Text = "9999\r\n";
            // 
            // puntosTitulo
            // 
            puntosTitulo.Dock = DockStyle.Bottom;
            puntosTitulo.Font = new Font("MS Gothic", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            puntosTitulo.ForeColor = Color.FromArgb(80, 200, 255);
            puntosTitulo.Location = new Point(0, 551);
            puntosTitulo.Name = "puntosTitulo";
            puntosTitulo.Padding = new Padding(2, 0, 0, 0);
            puntosTitulo.Size = new Size(150, 35);
            puntosTitulo.TabIndex = 0;
            puntosTitulo.Text = "PUNTOS :\r\n\r\n";
            // 
            // puntosValor
            // 
            puntosValor.Dock = DockStyle.Bottom;
            puntosValor.Font = new Font("MS Gothic", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            puntosValor.ForeColor = Color.FromArgb(80, 200, 255);
            puntosValor.Location = new Point(0, 586);
            puntosValor.Name = "puntosValor";
            puntosValor.Padding = new Padding(2, 0, 0, 0);
            puntosValor.Size = new Size(150, 25);
            puntosValor.TabIndex = 1;
            puntosValor.Text = "9999\r\n";
            // 
            // tablaSidebar
            // 
            tablaSidebar.ColumnCount = 1;
            tablaSidebar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tablaSidebar.Controls.Add(marginTop, 0, 0);
            tablaSidebar.Controls.Add(botonHome, 0, 1);
            tablaSidebar.Controls.Add(botonGacha, 0, 2);
            tablaSidebar.Controls.Add(botonRol, 0, 8);
            tablaSidebar.Controls.Add(botonMiscelanea, 0, 7);
            tablaSidebar.Controls.Add(botonPokePaste, 0, 6);
            tablaSidebar.Controls.Add(botonVisorPokemon, 0, 5);
            tablaSidebar.Controls.Add(botonTienda, 0, 3);
            tablaSidebar.Controls.Add(botonLogros, 0, 4);
            tablaSidebar.Dock = DockStyle.Fill;
            tablaSidebar.Location = new Point(0, 0);
            tablaSidebar.Name = "tablaSidebar";
            tablaSidebar.RowCount = 9;
            tablaSidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tablaSidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tablaSidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tablaSidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tablaSidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tablaSidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tablaSidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tablaSidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tablaSidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tablaSidebar.Size = new Size(150, 611);
            tablaSidebar.TabIndex = 0;
            // 
            // botonHome
            // 
            botonHome.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            botonHome.Location = new Point(3, 33);
            botonHome.Name = "botonHome";
            botonHome.Size = new Size(144, 33);
            botonHome.TabIndex = 0;
            botonHome.Text = "HOME";
            botonHome.UseVisualStyleBackColor = true;
            botonHome.Click += botonHome_Click;
            // 
            // botonGacha
            // 
            botonGacha.Location = new Point(3, 83);
            botonGacha.Name = "botonGacha";
            botonGacha.Size = new Size(144, 33);
            botonGacha.TabIndex = 2;
            botonGacha.Text = "GACHA";
            botonGacha.UseVisualStyleBackColor = true;
            botonGacha.Click += botonGacha_Click;
            // 
            // botonRol
            // 
            botonRol.Location = new Point(3, 383);
            botonRol.Name = "botonRol";
            botonRol.Size = new Size(144, 33);
            botonRol.TabIndex = 8;
            botonRol.Text = "RULETA";
            botonRol.UseVisualStyleBackColor = true;
            botonRol.Click += botonRol_Click;
            // 
            // botonMiscelanea
            // 
            botonMiscelanea.Location = new Point(3, 333);
            botonMiscelanea.Name = "botonMiscelanea";
            botonMiscelanea.Size = new Size(144, 33);
            botonMiscelanea.TabIndex = 6;
            botonMiscelanea.Text = "MISCELANEA";
            botonMiscelanea.UseVisualStyleBackColor = true;
            botonMiscelanea.Click += botonMiscelanea_Click;
            // 
            // botonPokePaste
            // 
            botonPokePaste.Location = new Point(3, 283);
            botonPokePaste.Name = "botonPokePaste";
            botonPokePaste.Size = new Size(144, 33);
            botonPokePaste.TabIndex = 4;
            botonPokePaste.Text = "POKE PASTE";
            botonPokePaste.UseVisualStyleBackColor = true;
            botonPokePaste.Click += botonPokePaste_Click;
            // 
            // botonVisorPokemon
            // 
            botonVisorPokemon.Location = new Point(3, 233);
            botonVisorPokemon.Name = "botonVisorPokemon";
            botonVisorPokemon.Size = new Size(144, 33);
            botonVisorPokemon.TabIndex = 7;
            botonVisorPokemon.Text = "VISOR POKEMON";
            botonVisorPokemon.UseVisualStyleBackColor = true;
            botonVisorPokemon.Click += botonVisorPokemon_Click;
            // 
            // botonTienda
            // 
            botonTienda.Location = new Point(3, 133);
            botonTienda.Name = "botonTienda";
            botonTienda.Size = new Size(144, 33);
            botonTienda.TabIndex = 3;
            botonTienda.Text = "TIENDA";
            botonTienda.UseVisualStyleBackColor = true;
            botonTienda.Click += botonTienda_Click;
            // 
            // botonLogros
            // 
            botonLogros.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            botonLogros.Location = new Point(3, 183);
            botonLogros.Name = "botonLogros";
            botonLogros.Size = new Size(144, 33);
            botonLogros.TabIndex = 5;
            botonLogros.Text = "LOGROS";
            botonLogros.UseVisualStyleBackColor = true;
            botonLogros.Click += botonLogros_Click;
            // 
            // sidebarMargin
            // 
            sidebarMargin.BackColor = Color.FromArgb(20, 20, 35);
            sidebarMargin.Dock = DockStyle.Left;
            sidebarMargin.Location = new Point(150, 0);
            sidebarMargin.Name = "sidebarMargin";
            sidebarMargin.Size = new Size(1, 611);
            sidebarMargin.TabIndex = 0;
            // 
            // VistaPrograma
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(21, 32, 43);
            ClientSize = new Size(734, 611);
            Controls.Add(panelContenido);
            Controls.Add(sidebarMargin);
            Controls.Add(panelSidebar);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximumSize = new Size(750, 650);
            MinimumSize = new Size(750, 650);
            Name = "VistaPrograma";
            Text = "BxnnyLocke";
            Load += VistaPrograma_Load;
            ((System.ComponentModel.ISupportInitialize)marginTop).EndInit();
            panelSidebar.ResumeLayout(false);
            tablaSidebar.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Panel panelContenido;
        private PictureBox marginTop;
        private Button botonHome;
        private Button botonGacha;
        private Panel panelSidebar;
        private Panel sidebarMargin;
        private TableLayoutPanel tablaSidebar;
        private Button botonTienda;
        private Button botonPokePaste;
        private Label puntosTitulo;
        private Label puntosValor;
        private Button botonLogros;
        private Button botonMiscelanea;
        private Button botonVisorPokemon;
        private Button botonRol;
        private Label rolTitulo;
        private Label rolValor;
    }
}

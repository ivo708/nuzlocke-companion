using System;
using System.Collections.Generic;
using System.Text;

namespace BxnnyLocke
{
    public static class ThemeManager
    {
        public static void Apply(Control c)
        {
            if (c is Button btn)
            {
                ApplyButton(c as Button);
            }
            else if (c is TextBox txt)
            {
                txt.BackColor = Color.FromArgb(35, 35, 35);
                txt.ForeColor = Color.White;
                txt.BorderStyle = BorderStyle.FixedSingle;
            }
            else if (c is Label lbl)
            {
                //lbl.ForeColor = Color.White;
                //lbl.Font = new Font("Segoe UI", 10);
            }
        }

        public static void ApplyRecursive(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                Apply(c);
                if (c.HasChildren)
                    ApplyRecursive(c);
            }
        }

        public static void ApplyButton(Button btn)
        {
            // Fondo oscuro para que el neón resalte
            btn.BackColor = Color.FromArgb(18, 22, 30);
            btn.ForeColor = Color.FromArgb(120, 220, 255); // azul claro neón
            btn.FlatStyle = FlatStyle.Flat;
            btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;

            btn.FlatAppearance.BorderSize = 2;
            btn.FlatAppearance.BorderColor = Color.FromArgb(80, 200, 255);

            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 45, 60);
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(10, 60, 90);
        }

        public static void ApplyTextBox(TextBox txt)
        {
            txt.BackColor = Color.FromArgb(35, 35, 35);
            txt.ForeColor = Color.White;
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.Font = new Font("Segoe UI", 10);

            // Evita suscribir los eventos más de una vez
            if (txt.Tag as string != "neon-applied")
            {
                txt.Enter += (s, e) => txt.BackColor = Color.FromArgb(45, 55, 65);
                txt.Leave += (s, e) => txt.BackColor = Color.FromArgb(35, 35, 35);
                txt.Tag = "neon-applied";
            }
        }

        public static void ApplyTableLayoutPanel(TableLayoutPanel tlp)
        {
            tlp.BackColor = Color.FromArgb(18, 22, 30);
            tlp.CellBorderStyle = TableLayoutPanelCellBorderStyle.None; // quitamos el borde por defecto del sistema

            // Evita suscribir el evento más de una vez si se llama Apply varias veces
            if (tlp.Tag as string != "neon-applied")
            {
                tlp.Paint += TableLayoutPanel_NeonPaint;
                tlp.Tag = "neon-applied";
            }
        }

        private static void TableLayoutPanel_NeonPaint(object sender, PaintEventArgs e)
        {
            var tlp = (TableLayoutPanel)sender;
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            using (var pen = new Pen(Color.FromArgb(80, 200, 255), 2))
            {
                // Borde exterior
                e.Graphics.DrawRectangle(pen, 0, 0, tlp.Width - 1, tlp.Height - 1);

                // Líneas internas entre celdas
                int y = 0;
                int[] rowHeights = tlp.GetRowHeights();
                int[] colWidths = tlp.GetColumnWidths();

                for (int r = 0; r < rowHeights.Length; r++)
                {
                    y += rowHeights[r];
                    if (r < rowHeights.Length - 1)
                        e.Graphics.DrawLine(pen, 0, y, tlp.Width, y);
                }

                int x = 0;
                for (int col = 0; col < colWidths.Length; col++)
                {
                    x += colWidths[col];
                    if (col < colWidths.Length - 1)
                        e.Graphics.DrawLine(pen, x, 0, x, tlp.Height);
                }
            }
        }

        public static void ApplyHeader(Panel panel, int cut = 20)
        {
            panel.BackColor = Color.FromArgb(18, 22, 30); // fondo oscuro
            panel.Padding = new Padding(8);
            panel.BorderStyle = BorderStyle.None;

            // Evita suscribir el evento más de una vez si se llama ApplyPanel varias veces
            if (panel.Tag as string != "neon-applied")
            {
                panel.Paint += (s, e) => Panel_NeonPaint(s, e, cut);
                panel.Resize += (s, e) => panel.Invalidate();
                panel.Tag = "neon-applied";
            }
        }

        private static void Panel_NeonPaint(object sender, PaintEventArgs e, int cut)
        {
            var panel = (Panel)sender;
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int borderWidth = 2;
            int w = panel.Width - borderWidth;
            int h = panel.Height - borderWidth;
            int offset = borderWidth / 2;

            using (var path = GetCutCornerPath(offset, w, h, cut))
            using (var pen = new Pen(Color.FromArgb(80, 200, 255), borderWidth))
            {
                e.Graphics.DrawPath(pen, path);
            }
        }

        private static System.Drawing.Drawing2D.GraphicsPath GetCutCornerPath(int offset, int w, int h, int cut)
        {
            var path = new System.Drawing.Drawing2D.GraphicsPath();

            Point topLeft = new Point(offset, offset);
            Point topRight = new Point(offset + w, offset);
            Point rightBottom = new Point(offset + w, offset + h - cut);
            Point bottomCut = new Point(offset + w - cut, offset + h);
            Point bottomLeft = new Point(offset, offset + h);

            path.AddLine(topLeft, topRight);
            path.AddLine(topRight, rightBottom);
            path.AddLine(rightBottom, bottomCut);
            path.AddLine(bottomCut, bottomLeft);
            path.CloseFigure();

            return path;
        }

    }
}
using Krypton.Ribbon;
using Krypton.Toolkit;
using ScottPlot;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gyro2.Graph
{
    public partial class MarkerComboBox : UserControl
    {
      /*  public MarkerComboBox()
        {
            InitializeComponent();
        }*/

        public ComboBox comboBoxMarkers = new ComboBox()
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            DrawMode = DrawMode.OwnerDrawFixed
        };

        

        public ComboBox ComboBox { get { return comboBoxMarkers; } }
        
        public MarkerComboBox()
        {
            InitializeComponent();
            comboBoxMarkers.DrawItem += cbMarkerStyle_DrawItem;
            comboBoxMarkers.DropDownStyle = ComboBoxStyle.DropDownList;
            InitializeMarkerComoBox();


            
            this.Controls.Add(comboBoxMarkers);

            
        }

        private void InitializeMarkerComoBox()
        {
            var markerStyles = new List<MarkerItem>
            {
                new MarkerItem { Name = "Круг1", Style = MarkerShape.OpenCircle },
                new MarkerItem { Name = "Круг2", Style = MarkerShape.FilledCircle },
                new MarkerItem {Name = "Ромб1", Style = MarkerShape.OpenDiamond },
                new MarkerItem {Name = "Ромб2", Style = MarkerShape.FilledDiamond },
                new MarkerItem {Name = "Квадрат1", Style = MarkerShape.OpenSquare },
                new MarkerItem {Name = "Квадрат2", Style = MarkerShape.FilledSquare },
                new MarkerItem {Name = "Треугольник1", Style = MarkerShape.OpenTriangleDown },
                new MarkerItem {Name = "Треугольник2", Style = MarkerShape.FilledTriangleDown },
                new MarkerItem {Name = "Треугольник3", Style = MarkerShape.OpenTriangleUp },
                new MarkerItem {Name = "Треугольник4", Style = MarkerShape.FilledTriangleUp }

            };

            comboBoxMarkers.DataSource = markerStyles;
            
        }

        private void cbMarkerStyle_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            e.DrawBackground();

            var item = (MarkerItem)((ComboBox)sender).Items[e.Index];
            Brush foreBrush = new SolidBrush(e.ForeColor);

            string text = item.Name;
            SizeF textSize = e.Graphics.MeasureString(text, e.Font);
            Rectangle textRect = new Rectangle(e.Bounds.Left , e.Bounds.Top, (int)textSize.Width + 2, e.Bounds.Height);
            e.Graphics.DrawString(text, e.Font, foreBrush, textRect);
            

            int markerSize = 10;
            int markerLeft = e.Bounds.Right - markerSize - 5;
            int markerTop = e.Bounds.Top + (e.Bounds.Height - markerSize) / 2;
            RectangleF markerRect = new RectangleF(markerLeft, markerTop, markerSize, markerSize);

            using (Pen pen = new Pen(Brushes.Red, 1.5f))
            {
                Brush brush = new SolidBrush(System.Drawing.Color.Red);
                switch (item.Style)
                {
                    case MarkerShape.OpenCircle:
                        e.Graphics.DrawEllipse(pen, markerRect);
                        break;
                    case MarkerShape.OpenSquare:
                        e.Graphics.DrawRectangle(pen, Rectangle.Round(markerRect));
                        break;
                    case MarkerShape.OpenDiamond:
                        Point[] diamond =
                            {
                            new Point(markerLeft + markerSize /2, markerTop),
                            new Point(markerLeft + markerSize, markerTop + markerSize /2),
                            new Point(markerLeft + markerSize/2, markerTop + markerSize),
                            new Point(markerLeft, markerTop + markerSize/2)
                        };
                        e.Graphics.DrawPolygon(pen, diamond);
                        break;
                    case MarkerShape.OpenTriangleUp:
                        Point[] triangleUp =
                            {
                            new Point(markerLeft + markerSize/2, markerTop),
                            new Point(markerLeft + markerSize, markerTop + markerSize),
                            new Point(markerLeft, markerTop + markerSize)
                        };
                        e.Graphics.DrawPolygon(pen, triangleUp);
                        break;
                    case MarkerShape.OpenTriangleDown:
                        Point[] triangleDowwn =
                            {
                            new Point(markerLeft, markerTop),
                            new Point(markerLeft + markerSize, markerTop),
                            new Point(markerLeft + markerSize/2, markerTop + markerSize)
                        };
                        e.Graphics.DrawPolygon(pen, triangleDowwn);
                        break;
                    case MarkerShape.FilledCircle:
                        //e.Graphics.DrawEllipse(pen, markerRect);
                        e.Graphics.FillEllipse(brush, markerRect);
                        break;
                    case MarkerShape.FilledSquare:
                        //e.Graphics.DrawRectangle(pen, Rectangle.Round(markerRect));
                        e.Graphics.FillRectangle(brush, Rectangle.Round(markerRect));
                        break;
                    case MarkerShape.FilledDiamond:
                        Point[] diamond1 =
                            {
                            new Point(markerLeft + markerSize /2, markerTop),
                            new Point(markerLeft + markerSize, markerTop + markerSize /2),
                            new Point(markerLeft + markerSize/2, markerTop + markerSize),
                            new Point(markerLeft, markerTop + markerSize/2)
                        };
                        //e.Graphics.DrawPolygon(pen, diamond1);
                        e.Graphics.FillPolygon(brush, diamond1);
                        break;
                    case MarkerShape.FilledTriangleUp:
                        Point[] triangleUp1 =
                            {
                            new Point(markerLeft + markerSize/2, markerTop),
                            new Point(markerLeft + markerSize, markerTop + markerSize),
                            new Point(markerLeft, markerTop + markerSize)
                        };
                        //e.Graphics.DrawPolygon(pen, triangleUp1);
                        e.Graphics.FillPolygon(brush, triangleUp1);
                        break;
                    case MarkerShape.FilledTriangleDown:
                        Point[] triangleDowwn1 =
                            {
                            new Point(markerLeft, markerTop),
                            new Point(markerLeft + markerSize, markerTop),
                            new Point(markerLeft + markerSize/2, markerTop + markerSize)
                        };
                        //e.Graphics.DrawPolygon(pen, triangleDowwn1);
                        e.Graphics.FillPolygon(brush, triangleDowwn1);
                        break;


                }
            }
            foreBrush.Dispose();
        }

    }
}

using Gyro2.GraphViewer;
using Krypton.Ribbon;
using Krypton.Toolkit;
using ScottAnnotation;
using ScottPlot;
using ScottPlot.Plottables;
using ScottPlot.WinForms;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gyro2.Graph
{

    class TabBracket : KryptonRibbonTab
    {
        KryptonRibbon Ribbon;
        KryptonRibbonGroup mStyle = new KryptonRibbonGroup();
        KryptonRibbonGroup mLineStyle = new KryptonRibbonGroup();
        KryptonRibbonGroup mBorder = new KryptonRibbonGroup();
        KryptonRibbonGroup mPosition = new KryptonRibbonGroup();
        KryptonRibbonGroup mButtons = new KryptonRibbonGroup();
        FormsPlot plot;
        Bracket brak;
        MainGraph f;
        public string GraphName { get; set; }


        object[] mSize = { 0.2, 0.4, 0.6, 0.8, 1, 2, 3, 4, 5, 6, 7 };
        object[] mWidth = new object[10];
        bool isCoord = false;

        int maxOffX = -1, maxOffY = -1, minOffX = -1, minOffY = -1;

        public TabBracket(MainGraph _f, FormsPlot _plot)
        {
            f = _f;
            plot = _plot;

            InitializeComponent();
        }

        public TabBracket(MainGraph _f, FormsPlot _plot, Bracket bracket)
        {
            try
            {
                f = _f;
                plot = _plot;
                InitializeComponent();
                if (bracket != null)
                {
                    double x0 = Math.Sqrt(Math.Pow((int)plot.Plot.GetPixel(new Coordinates(bracket.Point2.X, bracket.Point2.Y)).Y - (int)plot.Plot.GetPixel(new Coordinates(bracket.Point1.X, bracket.Point1.Y)).Y, 2) +
                        Math.Pow((int)plot.Plot.GetPixel(new Coordinates(bracket.Point2.X, bracket.Point2.Y)).X - (int)plot.Plot.GetPixel(new Coordinates(bracket.Point1.X, bracket.Point1.Y)).X, 2));
                    int minX = -(((int)plot.Plot.GetPixel(new Coordinates(bracket.Point2.X, bracket.Point2.Y)).X - (int)plot.Plot.GetPixel(new Coordinates(bracket.Point1.X, bracket.Point1.Y)).X)/2 - (int)x0);
                    int maxX = (((int)plot.Plot.GetPixel(new Coordinates(bracket.Point2.X, bracket.Point2.Y)).X - (int)plot.Plot.GetPixel(new Coordinates(bracket.Point1.X, bracket.Point1.Y)).X) / 2 + (int)x0);

                    minOffX = (int)((_f.ActualPlot.LastRender.Layout.FigureRect.Left) - bracket.LabelStyle.LastRenderPixelRect.Left + bracket.LabelStyle.OffsetX);
                    maxOffX = (int)((_f.ActualPlot.LastRender.Layout.FigureRect.Right) - bracket.LabelStyle.LastRenderPixelRect.Center.X + bracket.LabelStyle.OffsetX);

                    minOffY = (int)((_f.ActualPlot.LastRender.Layout.FigureRect.Top) - bracket.LabelStyle.LastRenderPixelRect.Center.Y + bracket.LabelStyle.OffsetY);
                    maxOffY = (int)((_f.ActualPlot.LastRender.Layout.FigureRect.Bottom) - bracket.LabelStyle.LastRenderPixelRect.Center.Y + bracket.LabelStyle.OffsetY);

                    bAccept.Visible = false;
                    bracket.LabelStyle.ShadowOffset = new PixelOffset(100, 200);
                    tbOffX.Minimum = -(maxX + minX) / 2;// minX;
                    tbOffX.Value = (maxX + minX)/2;
                    tbOffX.Maximum = (maxX + minX) / 2;
                    //tbOffX.Maximum = ((int)plot.Size.Width / 2 - (int)plot.Plot.GetPixel(new Coordinates(x0, y0)).X);

                    /*tbOffX.Minimum = minOffX;
                    tbOffX.Maximum = maxOffX;

                    tbOffY.Minimum = minOffY;
                    tbOffY.Maximum = maxOffY;

                    tbOffX.Value = (int)bracket.LabelStyle.OffsetX;
                    lOffX.TextLine1 = tbOffX.Value.ToString();*/

                    tbOffX.ValueChanged += (s, e) =>
                    {
                        minX = -(((int)plot.Plot.GetPixel(new Coordinates(bracket.Point2.X, bracket.Point2.Y)).X - (int)plot.Plot.GetPixel(new Coordinates(bracket.Point1.X, bracket.Point1.Y)).X) / 2 - (int)x0);
                        maxX = (((int)plot.Plot.GetPixel(new Coordinates(bracket.Point2.X, bracket.Point2.Y)).X - (int)plot.Plot.GetPixel(new Coordinates(bracket.Point1.X, bracket.Point1.Y)).X) / 2 + (int)x0);
                        tbOffX.Minimum = -(maxX + minX) / 2;
                        tbOffX.Maximum = (maxX + minX) / 2;
                    };

                    cbFont.SelectedItem = bracket.LabelStyle.FontName;
                    cbFontSize.SelectedItem = bracket.LabelStyle.FontSize;
                    cbBorderRadius.SelectedItem = bracket.LabelStyle.BorderRadius;
                    cbBorderWidth.SelectedItem = bracket.LabelStyle.BorderWidth;
                    tbText.Text = bracket.Text;
                    tbX1.Text = bracket.Point1.X.ToString();
                    tbY1.Text = bracket.Point1.Y.ToString();
                    tbX2.Text = bracket.Point2.X.ToString();
                    tbY2.Text = bracket.Point2.Y.ToString();
                    bColorText.SelectedColor = bracket.LabelStyle.ForeColor.ToSDColor();
                    bBorderColor.SelectedColor = bracket.LabelStyle.BorderColor.ToSDColor();
                    bColorFill.SelectedColor = bracket.LabelStyle.BackgroundColor.ToSDColor();
                    bColorBold.Checked = bracket.LabelStyle.Bold;
                    bColorItalic.Checked = bracket.LabelStyle.Italic;
                    this.Text += "*";
                    cbFontSize.SelectedIndexChanged += (s, e) => { bracket.LabelStyle.FontSize = Convert.ToSingle(cbFontSize.SelectedItem); plot.Refresh(); };
                    bColorBold.Click += (s, e) => { bracket.LabelStyle.Bold = bColorBold.Checked; plot.Refresh(); };
                    bColorItalic.Click += (s, e) => { bracket.LabelStyle.Italic = bColorItalic.Checked; plot.Refresh(); };
                    bColorText.SelectedColorChanged += (s, e) => { bracket.LabelStyle.ForeColor = ScottPlot.Color.FromColor(bColorText.SelectedColor); plot.Refresh(); };
                    bColorFill.SelectedColorChanged += (s, e) => { bracket.LabelStyle.BackgroundColor = ScottPlot.Color.FromColor(bColorFill.SelectedColor); plot.Refresh(); };
                    bBorderColor.SelectedColorChanged += (s, e) => { bracket.LabelStyle.BorderColor = ScottPlot.Color.FromColor(bBorderColor.SelectedColor); plot.Refresh(); };
                    cbBorderWidth.SelectedIndexChanged += (s, e) => { bracket.LabelStyle.BorderWidth = Convert.ToSingle(cbBorderWidth.SelectedItem); plot.Refresh(); };
                    cbBorderRadius.SelectedIndexChanged += (s, e) => { bracket.LabelStyle.BorderRadius = Convert.ToSingle(cbBorderRadius.SelectedItem); plot.Refresh(); };
                    tbRotateText.ValueChanged += (s, e) => { bracket.LabelStyle.Rotation = Convert.ToSingle(tbRotateText.Value); plot.Refresh(); };
                    tbOffX.ValueChanged += (s, e) =>
                    {
                        lOffX.TextLine1 = tbOffX.Value.ToString();
                        bracket.LabelStyle.OffsetX = tbOffX.Value;
                        plot.Refresh();
                    };
                    tbOffY.ValueChanged += (s, e) =>
                    {
                        lOffY.TextLine1 = tbOffY.Value.ToString();
                        bracket.LabelStyle.OffsetY = tbOffX.Value;
                        plot.Refresh();
                    };
                    cbLinePattern.SelectedIndexChanged += (s, e) =>
                    {
                        LinePattern pat1 = new LinePattern();
                        switch (cbLinePattern.SelectedItem.ToString())
                        {
                            case "Solid":
                                bracket.LineStyle.Pattern = LinePattern.Solid;
                                break;

                            case "Dashed":
                                bracket.LineStyle.Pattern = LinePattern.Dashed;
                                break;

                            case "Dotted":
                                bracket.LineStyle.Pattern = LinePattern.Dotted;
                                break;

                            case "DenselyDashed":
                                bracket.LineStyle.Pattern = LinePattern.DenselyDashed;
                                break;

                        }
                        plot.Refresh();
                    };
                    cbLineWidth.SelectedIndexChanged += (s, e) =>
                    {
                        bracket.LineStyle.Width = Convert.ToSingle(cbLineWidth.SelectedItem); plot.Refresh();
                    };
                    bColorLine.SelectedColorChanged += (s, e) =>
                    {
                        bracket.LineStyle.Color = ScottPlot.Color.FromColor(bColorLine.SelectedColor); plot.Refresh();
                    };
                    tbText.TextChanged += (s, e) => { bracket.Text = tbText.Text; plot.Refresh(); };
                    tbX1.KeyDown += (s, e) => { if (e.KeyData == System.Windows.Forms.Keys.Enter) { try {bracket.Point1 = new Coordinates(Convert.ToDouble(tbX1.Text), Convert.ToDouble(tbY1.Text));
                                double x = Math.Sqrt(Math.Pow(bracket.Point2.Y - bracket.Point1.Y, 2) + Math.Pow(bracket.Point2.X - bracket.Point1.X, 2));
                                bracket.Text = $"{x:0.0000}"; plot.Refresh(); 
                            } catch (Exception ex) { }; } };
                    tbY1.KeyDown += (s, e) => { if (e.KeyData == System.Windows.Forms.Keys.Enter) { try {bracket.Point1 = new Coordinates(Convert.ToDouble(tbX1.Text), Convert.ToDouble(tbY1.Text));
                                double x = Math.Sqrt(Math.Pow(bracket.Point2.Y - bracket.Point1.Y, 2) + Math.Pow(bracket.Point2.X - bracket.Point1.X, 2));
                                bracket.Text = $"{x:0.0000}"; plot.Refresh(); } catch (Exception ex) { }; } };
                    tbX2.KeyDown += (s, e) => { if (e.KeyData == System.Windows.Forms.Keys.Enter) { try {bracket.Point2 = new Coordinates(Convert.ToDouble(tbX2.Text), Convert.ToDouble(tbY2.Text));
                                double x = Math.Sqrt(Math.Pow(bracket.Point2.Y - bracket.Point1.Y, 2) + Math.Pow(bracket.Point2.X - bracket.Point1.X, 2));
                                bracket.Text = $"{x:0.0000}"; plot.Refresh(); } catch (Exception ex) { }; } };
                    tbY2.KeyDown += (s, e) => { if (e.KeyData == System.Windows.Forms.Keys.Enter) { try {                                
                                bracket.Point2 = new Coordinates(Convert.ToDouble(tbX2.Text), Convert.ToDouble(tbY2.Text));
                                double x = Math.Sqrt(Math.Pow(bracket.Point2.Y - bracket.Point1.Y, 2) + Math.Pow(bracket.Point2.X - bracket.Point1.X, 2));
                                bracket.Text = $"{x:0.0000}"; plot.Refresh(); } catch (Exception ex) { }; } };
                }
            }
            catch (Exception ex) { f.iw.ErrorInformation("Линейка", "Ошибка при создании вкладки:\n" + ex.ToString(), true); }
        }

        void InitializeComponent()
        {
            try
            {
                this.Text = "Текст";

                CreateGroupLineStyle();
                CreateGroupStyle();
                CreateGroupBorder();
                CreateGroupPosition();
                CreateGroupButton();

                for (int i = 0; i < 6; i++)
                {
                    cbBorderWidth.Items.Add(i);
                    cbBorderRadius.Items.Add(i);
                    cbLineWidth.Items.Add(i);
                }

                for (int i = 8; i < 23; i++)
                    cbFontSize.Items.Add(i);

                cbFont.Items.AddRange(FontFamily.Families.Select(f => f.Name).ToArray());

                cbFont.SelectedItem = "Microsoft Sans Serif";
                cbFontSize.SelectedItem = 16;
                cbBorderWidth.SelectedItem = 0;
                cbBorderRadius.SelectedItem = 0;
                cbLineWidth.SelectedIndex = 1;
                bColorText.SelectedColor = System.Drawing.Color.Black;
                bColorLine.SelectedColor = System.Drawing.Color.Black;
                bColorFill.SelectedColor = System.Drawing.Color.Transparent;

                //tbOffX.Minimum = -(int)plot.Size.Width / 2;
                tbOffX.Maximum = (int)plot.Size.Width / 2;
                

                LinePattern[] pat = LinePattern.GetAllPatterns();
                for (int i = 0; i < pat.Length; i++)
                    cbLinePattern.Items.Add(pat[i].Name);

                cbLinePattern.SelectedIndex = 0;

                this.Groups.AddRange(new Krypton.Ribbon.KryptonRibbonGroup[] {
                    mLineStyle,
                mStyle,
                mBorder,
                mPosition,
            mButtons});

                bAccept.Click += (sender, e) =>
                {
                    /// plot.Add.Text(
                };
            }
            catch (Exception ex) { f.iw.ErrorInformation("Маркер", "Ошибка при инициализации данных:\n" + ex.ToString(), true); }
        }

        /// <summary>
        /// ComboBox шрифт
        /// </summary>
        public KryptonRibbonGroupComboBox cbFont = new KryptonRibbonGroupComboBox()
        {
            DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList,
            DropDownWidth = 121,
            FormattingEnabled = false,
            ItemHeight = 15,
            Text = ""
        };

        /// <summary>
        /// ComboBox размер
        /// </summary>
        public KryptonRibbonGroupComboBox cbFontSize = new KryptonRibbonGroupComboBox()
        {
            DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList,
            DropDownWidth = 121,
            FormattingEnabled = false,
            ItemHeight = 15,
            MaximumSize = new System.Drawing.Size(50, 0),
            MinimumSize = new System.Drawing.Size(50, 0),
            Text = ""
        };

        public KryptonRibbonGroupClusterButton bColorBold = new KryptonRibbonGroupClusterButton()
        {
            ImageSmall = global::Gyro2.Properties.Resources.bold_16px,
            ButtonType = GroupButtonType.Check,
            ToolTipBody = "Жирный"
        };

        public KryptonRibbonGroupClusterButton bColorItalic = new KryptonRibbonGroupClusterButton()
        {
            ImageSmall = global::Gyro2.Properties.Resources.italic_16px,
            ButtonType = GroupButtonType.Check,
            ToolTipBody = "Курсив"
        };


        /// <summary>
        /// Button цвет заполнения
        /// </summary>
        public KryptonRibbonGroupClusterColorButton bColorFill = new KryptonRibbonGroupClusterColorButton()
        {
            ButtonType = Krypton.Ribbon.GroupButtonType.DropDown,
            RecentColors = (System.Drawing.Color[])Properties.Settings.Default.RecentColors,
            ImageSmall = global::Gyro2.Properties.Resources.fill_color_16px,
            ToolTipBody = "Цвет заполнения"
        };

        /// <summary>
        /// Button цвет текста
        /// </summary>
        public KryptonRibbonGroupClusterColorButton bColorText = new KryptonRibbonGroupClusterColorButton()
        {
            ButtonType = Krypton.Ribbon.GroupButtonType.DropDown,
            RecentColors = (System.Drawing.Color[])Properties.Settings.Default.RecentColors,
            ImageSmall = global::Gyro2.Properties.Resources.typography_16px,
            ToolTipBody = "Цвет текста"
        };

        /// <summary>
        /// ComboBox толщина рамки
        /// </summary>
        public KryptonRibbonGroupComboBox cbBorderWidth = new KryptonRibbonGroupComboBox()
        {
            DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList,
            DropDownWidth = 121,
            FormattingEnabled = false,
            ItemHeight = 15,
            MaximumSize = new System.Drawing.Size(50, 0),
            MinimumSize = new System.Drawing.Size(50, 0),
            Text = ""
        };

        /// <summary>
        /// ComboBox закругление рамки
        /// </summary>
        public KryptonRibbonGroupComboBox cbBorderRadius = new KryptonRibbonGroupComboBox()
        {
            DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList,
            DropDownWidth = 121,
            FormattingEnabled = false,
            ItemHeight = 15,
            MaximumSize = new System.Drawing.Size(50, 0),
            MinimumSize = new System.Drawing.Size(50, 0),
            Text = ""
        };

        /// <summary>
        /// Button цвет линии
        /// </summary>
        public KryptonRibbonGroupColorButton bBorderColor = new KryptonRibbonGroupColorButton()
        {
            ButtonType = Krypton.Ribbon.GroupButtonType.DropDown,
            RecentColors = (System.Drawing.Color[])Properties.Settings.Default.RecentColors,
            TextLine1 = "Линия"
        };

        public KryptonRibbonGroupTextBox tbText = new KryptonRibbonGroupTextBox()
        {
            Multiline = true
        };
        public KryptonRibbonGroupTextBox tbX1 = new KryptonRibbonGroupTextBox();
        public KryptonRibbonGroupTextBox tbY1 = new KryptonRibbonGroupTextBox();
        public KryptonRibbonGroupTextBox tbX2 = new KryptonRibbonGroupTextBox();
        public KryptonRibbonGroupTextBox tbY2 = new KryptonRibbonGroupTextBox();

        public KryptonRibbonGroupTrackBar tbRotateText = new KryptonRibbonGroupTrackBar()
        {
            Minimum = 0,
            Maximum = 360,
            Value = 0,
            LargeChange = 15,
            SmallChange = 15
        };

        public KryptonRibbonGroupButton bGetCoord = new KryptonRibbonGroupButton()
        {
            ImageLarge = global::Gyro2.Properties.Resources.target_48px,
            ButtonType = GroupButtonType.Check,
            TextLine1 = "Из графика"
        };

        /// <summary>
        /// Button Принять
        /// </summary>
        public KryptonRibbonGroupButton bAccept = new KryptonRibbonGroupButton()
        {
            ImageLarge = global::Gyro2.Properties.Resources.done_96px,
            TextLine1 = "Принять"
        };

        /// <summary>
        /// Button Отменить
        /// </summary>
        public KryptonRibbonGroupButton bCancel = new KryptonRibbonGroupButton()
        {
            ImageLarge = global::Gyro2.Properties.Resources.close_96px,
            TextLine1 = "Закрыть"
        };

        /// <summary>
        /// ComboBox стиль линии
        /// </summary>
        public KryptonRibbonGroupComboBox cbLinePattern = new KryptonRibbonGroupComboBox()
        {
            DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList,
            DropDownWidth = 121,
            FormattingEnabled = false,
            ItemHeight = 15,
            Text = ""
        };
        /// <summary>
        /// ComboBox толщина линии
        /// </summary>
        public KryptonRibbonGroupComboBox cbLineWidth = new KryptonRibbonGroupComboBox()
        {
            DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList,
            DropDownWidth = 121,
            FormattingEnabled = false,
            ItemHeight = 15,
            MaximumSize = new System.Drawing.Size(50, 0),
            MinimumSize = new System.Drawing.Size(50, 0),
            Text = ""
        };

        /// <summary>
        /// Button цвет линии
        /// </summary>
        public KryptonRibbonGroupColorButton bColorLine = new KryptonRibbonGroupColorButton()
        {
            ButtonType = Krypton.Ribbon.GroupButtonType.DropDown,
            RecentColors = (System.Drawing.Color[])Properties.Settings.Default.RecentColors,
            VisibleRecent = true
            //TextLine1 = "Линия"
        };

        void CreateGroupLineStyle()
        {
            KryptonRibbonGroupLines line1 = new KryptonRibbonGroupLines();
            KryptonRibbonGroupSeparator sep = new KryptonRibbonGroupSeparator();

            mLineStyle.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupContainer[] {
            line1});
            mLineStyle.TextLine1 = "Стиль";
            mLineStyle.DialogBoxLauncher = false;

            line1.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            new KryptonRibbonGroupLabel() {TextLine1 = "Стиль"},
            cbLinePattern,
            new KryptonRibbonGroupLabel() {TextLine1 = "Толщина"},
            cbLineWidth,
            bColorLine
            });
        }

        public KryptonRibbonGroupTrackBar tbOffX = new KryptonRibbonGroupTrackBar()
        {
            Minimum = 0,
            Maximum = 750,
            Value = 0,
            SmallChange = 5,
            LargeChange = 10
        };

        public KryptonRibbonGroupLabel lOffX = new KryptonRibbonGroupLabel()
        {
            TextLine1 = "0"
        };

        public KryptonRibbonGroupTrackBar tbOffY = new KryptonRibbonGroupTrackBar()
        {
            Minimum = 0,
            Maximum = 1500,
            Value = 0,
            SmallChange = 5,
            LargeChange = 10
        };

        public KryptonRibbonGroupLabel lOffY = new KryptonRibbonGroupLabel()
        {
            TextLine1 = "0"
        };

        void CreateGroupStyle()
        {
            KryptonRibbonGroupLines line = new KryptonRibbonGroupLines();
            KryptonRibbonGroupLines line1 = new KryptonRibbonGroupLines();
            KryptonRibbonGroupCluster clusterText = new KryptonRibbonGroupCluster();
            KryptonRibbonGroupSeparator sep = new KryptonRibbonGroupSeparator();

            clusterText.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            bColorBold,
            bColorItalic,
            bColorText,
            bColorFill
            });

            mStyle.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupContainer[] {
            line,
            sep,
            line1});
            mStyle.TextLine1 = "Шрифт";
            mStyle.DialogBoxLauncher = false;

            line.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            //new KryptonRibbonGroupLabel() {TextLine1 = "Шрифт"},
            //cbFont,
            //new KryptonRibbonGroupLabel() {TextLine1 = "Размер"},
            cbFontSize,
            clusterText,
             new KryptonRibbonGroupLabel() {TextLine1 = "Текст"},
            tbText
            });

            line1.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            
            new KryptonRibbonGroupLabel() {TextLine1 = "Поворот"},
            tbRotateText,
            new KryptonRibbonGroupLabel() {TextLine1 = "       "},
            /*new KryptonRibbonGroupLabel() {TextLine1 = "Смещение X"},
             tbOffX,
             lOffX,
             new KryptonRibbonGroupLabel() {TextLine1 = "Смещение Y"},
             tbOffY,
             lOffY,*/
            });
        }


        void CreateGroupBorder()
        {
            KryptonRibbonGroupLines line = new KryptonRibbonGroupLines();
            KryptonRibbonGroupSeparator sep = new KryptonRibbonGroupSeparator();
            KryptonRibbonGroupTriple trip = new KryptonRibbonGroupTriple();

            mBorder.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupContainer[] {
            line,
            sep,
            trip});
            mBorder.TextLine1 = "Рамка";
            mBorder.DialogBoxLauncher = false;

            line.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            new KryptonRibbonGroupLabel() {TextLine1 = "Толщина"},
            cbBorderWidth,
            new KryptonRibbonGroupLabel() {TextLine1 = "Закругление"},
            cbBorderRadius
            });

            trip.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            bBorderColor});
        }


        void CreateGroupPosition()
        {
            KryptonRibbonGroupLines line = new KryptonRibbonGroupLines();
            KryptonRibbonGroupSeparator sep = new KryptonRibbonGroupSeparator();
            KryptonRibbonGroupTriple trip = new KryptonRibbonGroupTriple();

            mPosition.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupContainer[] {
            line/*,
            sep,
            trip*/});
            mPosition.TextLine1 = "Положение";
            mPosition.DialogBoxLauncher = false;

            line.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            new KryptonRibbonGroupLabel() {TextLine1 = "Точка1 X"},
            tbX1,
            new KryptonRibbonGroupLabel() {TextLine1 = "Точка1 Y"},
            tbY1,
            new KryptonRibbonGroupLabel() {TextLine1 = "Точка2 X"},
            tbX2,
            new KryptonRibbonGroupLabel() {TextLine1 = "Точка2 Y"},
            tbY2
            });

            trip.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            bGetCoord});
        }

        /// <summary>
        /// Добавление элементов. Раздел "Кнопок"
        /// </summary>
        void CreateGroupButton()
        {
            KryptonRibbonGroupTriple trip = new KryptonRibbonGroupTriple();

            mButtons.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupContainer[] {
            trip});
            mButtons.TextLine1 = " ";
            mButtons.DialogBoxLauncher = false;

            trip.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            bAccept,
            bCancel});
        }

    }
}

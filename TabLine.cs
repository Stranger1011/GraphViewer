using Gyro2.GraphViewer;
using Krypton.Ribbon;
using ScottAnnotation;
using ScottPlot;
using ScottPlot.Plottables;
using ScottPlot.WinForms;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gyro2.Graph
{
    class TabLine : KryptonRibbonTab
    {
        KryptonRibbon Ribbon;
        KryptonRibbonGroup mStyle = new KryptonRibbonGroup();
        KryptonRibbonGroup mFont = new KryptonRibbonGroup();
        KryptonRibbonGroup mText = new KryptonRibbonGroup();
        KryptonRibbonGroup mColor = new KryptonRibbonGroup();

        KryptonRibbonGroup mPosition = new KryptonRibbonGroup();
        KryptonRibbonGroup mButtons = new KryptonRibbonGroup();
        FormsPlot plot;
        AxisLine line;
        MainGraph f;

        object[] mSize = { 0.2, 0.4, 0.6, 0.8, 1, 2, 3, 4, 5, 6, 7 };
        object[] mWidth = new object[10];
        int maxOffX = -1, maxOffY = -1, minOffX = -1, minOffY = -1;

        public TabLine(MainGraph _f, FormsPlot _plot)
        {
            f = _f;
            plot = _plot;

            InitializeComponent();
        }

        public TabLine(MainGraph _f, FormsPlot _plot, AxisLine _line)
        {
            try
            {
                f = _f;
                plot = _plot;
                line = _line;

                InitializeComponent();


                minOffX = -(int)((_f.ActualPlot.LastRender.Layout.FigureRect.Bottom) / 2);// + (int)((HorizLine)_f.ActualPlot.PlottableList[0]).LabelLastRenderPixelRect.Bottom;//-(int)((HorizLine)_f.ActualPlot.PlottableList[0]).LabelLastRenderPixelRect.Bottom;
                maxOffX = (int)((_f.ActualPlot.LastRender.Layout.FigureRect.Bottom) / 2);// + (int)((HorizLine)_f.ActualPlot.PlottableList[0]).LabelLastRenderPixelRect.Bottom;

                /*   minOffY = -(int)((_f.ActualPlot.LastRender.Layout.DataRect.Top) + line.LabelOffsetY - _f.ActualPlot.LastRender.Layout.DataRect.TopLeft.Y)/2;//-(int)((HorizLine)_f.ActualPlot.PlottableList[0]).LabelLastRenderPixelRect.Bottom;
                   //maxOffY = (int)((_f.ActualPlot.LastRender.Layout.DataRect.Height)/2 + line.LabelLastRenderPixelRect.TopLeft.Y - _f.ActualPlot.LastRender.Layout.DataRect.TopLeft.Y);//((_f.ActualPlot.LastRender.Layout.DataRect.Height) - _line.LabelOffsetY);//((HorizLine)_f.ActualPlot.PlottableList[0]).LabelLastRenderPixelRect.Bottom);
                   maxOffY = (int)((_f.ActualPlot.LastRender.Layout.DataRect.BottomLeft.Y) + line.LabelOffsetY - _f.ActualPlot.LastRender.Layout.DataRect.TopLeft.Y) / 2;*/

                minOffX = (int)((_f.ActualPlot.LastRender.Layout.FigureRect.Left) - line.LabelLastRenderPixelRect.Center.X + line.LabelOffsetX);                
                maxOffX = (int)((_f.ActualPlot.LastRender.Layout.FigureRect.Right) - line.LabelLastRenderPixelRect.Center.X + line.LabelOffsetX);

                minOffY = (int)((_f.ActualPlot.LastRender.Layout.FigureRect.Top) - line.LabelLastRenderPixelRect.Center.Y + line.LabelOffsetY);
                maxOffY = (int)((_f.ActualPlot.LastRender.Layout.FigureRect.Bottom) - line.LabelLastRenderPixelRect.Center.Y + line.LabelOffsetY);

                if (_line != null)
                {
                    bAccept.Visible = false;
                    if (_line is HorizLine)
                    {
                        rbHorLine.Checked = true;
                        rbHorLine.Enabled = false;
                        rbVerLine.Enabled = false;
                        rbTextOppBottom.TextLine1 = "Слева";
                        rbTextOppUp.TextLine1 = "Справа";
                        var ll = _line as HorizLine;
                        if (ll.LineTag.ToString() == "LVD")
                            tbX.ReadOnly = true;
                        else
                            tbX.ReadOnly = false;

                        if (ll.LineTag.ToString() == "Coord") tbText.Text = "$Координата";
                        else tbText.Text = ll.Text;

                    }
                    else
                    {
                        rbVerLine.Checked = true;
                        rbHorLine.Enabled = false;
                        rbVerLine.Enabled = false;
                        rbTextOppBottom.TextLine1 = "Снизу";
                        rbTextOppUp.TextLine1 = "Сверху";
                        var ll = _line as VertLine;
                        if (ll.LineTag.ToString() == "LVD")
                            tbX.ReadOnly = true;
                        else
                            tbX.ReadOnly = false;

                        if (ll.LineTag.ToString() == "Coord") tbText.Text = "$Координата";
                        else tbText.Text = ll.Text;
                    }

                    cbFont.SelectedItem = _line.LabelFontName;
                    cbFontSize.SelectedItem = (int)line.LabelFontSize;
                    bColorBold.Checked = line.LabelBold;
                    bColorItalic.Checked = line.LabelItalic;
                    cbLinePattern.SelectedItem = _line.LinePattern.Name;
                    cbLineWidth.SelectedItem = (int)_line.LineWidth;
                    bColorLine.SelectedColor = _line.LineColor.ToSDColor();
                    bColorFill.SelectedColor = _line.LabelBackgroundColor.ToSDColor();
                    bColorText.SelectedColor = _line.LabelFontColor.ToSDColor();
                    tbX.Text = _line.Position.ToString();

                    if (_line.LabelOppositeAxis)
                    {
                        rbTextOppUp.Checked = true;
                      /*  tbOffX.Minimum = minOffX;
                        tbOffX.Maximum = maxOffX;*/

                        tbOffY.Minimum = minOffY;
                        tbOffY.Maximum = maxOffY;
                    }
                    else
                    {
                        rbTextOppBottom.Checked = true;
                        /*tbOffX.Minimum = maxOffX;
                        tbOffX.Maximum = minOffX;*/

                        tbOffY.Minimum = minOffY;
                        tbOffY.Maximum = maxOffY;
                    }

                    tbOffX.Minimum = minOffX;
                    tbOffX.Maximum = maxOffX;

                    tbOffY.Minimum = minOffY;
                    tbOffY.Maximum = maxOffY;

                    tbOffX.Value = (int)_line.LabelOffsetX;
                    lOffX.TextLine1 = tbOffX.Value.ToString();
                    tbOffY.Value = (int)_line.LabelOffsetY;//(int)((HorizLine)_f.ActualPlot.PlottableList[0]).LabelLastRenderPixelRect.Left;//_line.LabelOffsetY;
                    lOffY.TextLine1 = tbOffY.Value.ToString();
                    tbRotateText.Value = (int)_line.LabelRotation;
                    lRotateText.TextLine1 = tbRotateText.Value.ToString();
                    this.Text += "*";



                    #region --Обработка событий--

                    cbLinePattern.SelectedIndexChanged += (s, e) =>
                    {
                        LinePattern pat1 = new LinePattern();
                        switch (cbLinePattern.SelectedItem.ToString())
                        {
                            case "Solid":
                                line.LinePattern = LinePattern.Solid;
                                break;

                            case "Dashed":
                                line.LinePattern = LinePattern.Dashed;
                                break;

                            case "Dotted":
                                line.LinePattern = LinePattern.Dotted;
                                break;

                            case "DenselyDashed":
                                line.LinePattern = LinePattern.DenselyDashed;
                                break;

                        }
                        plot.Refresh();
                    };

                    cbLineWidth.SelectedIndexChanged += (s, e) =>
                    {
                        line.LineWidth = Convert.ToSingle(cbLineWidth.SelectedItem); plot.Refresh();
                    };

                    bColorLine.SelectedColorChanged += (s, e) =>
                    {
                        line.LineColor = ScottPlot.Color.FromColor(bColorLine.SelectedColor); plot.Refresh();
                    };

                    cbFontSize.SelectedIndexChanged += (s, e) =>
                    {
                        line.LabelFontSize = (int)cbFontSize.SelectedItem; plot.Refresh();
                    };

                    bColorBold.Click += (s, e) =>
                    {
                        line.LabelBold = bColorBold.Checked; plot.Refresh();
                    };

                    bColorItalic.Click += (s, e) =>
                    {
                        line.LabelItalic = bColorItalic.Checked; plot.Refresh();
                    };

                    bColorText.SelectedColorChanged += (s, e) =>
                    {
                        line.LabelFontColor = ScottPlot.Color.FromColor(bColorText.SelectedColor); plot.Refresh();
                        /*System.Drawing.Color[] col = (System.Drawing.Color[])Properties.Settings.Default.RecentColors;
                        if (col == null)
                            col = new System.Drawing.Color[0];
                        Array.Resize(ref col, col.Length + 1);
                        col[col.Length - 1] = bColorText.SelectedColor;
                        Properties.Settings.Default.RecentColors = col;
                        Properties.Settings.Default.Save();*/
                    };

                    bColorText.DropDown += (s, e) =>
                    {
                        bColorText.RecentColors = (System.Drawing.Color[])Properties.Settings.Default.RecentColors;
                    };

                    bColorFill.SelectedColorChanged += (s, e) =>
                    {
                        line.LabelBackgroundColor = ScottPlot.Color.FromColor(bColorFill.SelectedColor); plot.Refresh();
                    };

                    tbText.KeyDown += (s, e) =>
                    {
                        if (line != null)
                        {
                            if (e.KeyData == Keys.Enter)
                            {
                                line.Text = tbText.Text;

                                if (tbText.Text == "$Координата")
                                {
                                    if (line is HorizLine hl)
                                    {
                                        hl.LineTag = "Coord";
                                        hl.Text = $"{hl.Y:0.000}";
                                    }
                                    if (line is VertLine vl)
                                    {
                                        vl.LineTag = "Coord";
                                        vl.Text = $"{vl.X:0.000}";
                                    }
                                }
                                else
                                {
                                    if (line is HorizLine hl)
                                    {
                                        hl.LineTag = "";
                                        hl.Text = tbText.Text;
                                    }
                                    if (line is VertLine vl)
                                    {
                                        vl.LineTag = "";
                                        vl.Text = tbText.Text;
                                    }
                                }

                                plot.Refresh();
                            }
                        }
                    };

                    tbX.KeyDown += (s, e) =>
                    {
                        /*if (e.Control)// && e.KeyData == Keys.F)
                        {
                            double c = 0;
                            string[] ss = tbX.Text.Split(' ');

                            if (ss.Length == 1)
                                tbX.Text = String.Format("{0} {1} {2}", Math.Floor(double.Parse(ss[0])),
                                    Math.Floor((double.Parse(ss[0]) - Math.Floor(double.Parse(ss[0]))) * 60),
                                    Math.Round(((double.Parse(ss[0]) - Math.Floor(double.Parse(ss[0]))) * 60 - Math.Floor((double.Parse(ss[0]) - Math.Floor(double.Parse(ss[0]))) * 60)) * 60,2));
                            if (ss.Length == 2)
                                tbX.Text = String.Format("{0}", double.Parse(ss[0]) + double.Parse(ss[1])/60);
                            if (ss.Length == 3)
                                tbX.Text = String.Format("{0}", double.Parse(ss[0]) + double.Parse(ss[1]) / 60 + double.Parse(ss[2]) / 3600);
                        }*/

                        if (line != null)
                        {
                            if (e.KeyData == Keys.Enter && line is HorizLine hl)
                            {
                                double c = 0;
                                string[] ss = tbX.Text.Split(' ');

                                if (ss.Length == 1)
                                    c = double.Parse(ss[0]);
                                if (ss.Length == 2)
                                    c = double.Parse(ss[0]) + double.Parse(ss[1]) / 60;
                                if (ss.Length == 3)
                                    c = double.Parse(ss[0]) + double.Parse(ss[1]) / 60 + double.Parse(ss[2]) / 3600;


                                hl.Y = c;
                                if (hl.LineTag.ToString() == "Coord")
                                {
                                    hl.Text = $"{c:0.000}";
                                }
                                tbX.Text = c.ToString();
                                plot.Refresh();
                            }
                            if (e.KeyData == Keys.Enter && line is VertLine vl)
                            {
                                double c = 0;
                                string[] ss = tbX.Text.Split(' ');

                                if (ss.Length == 1)
                                    c = double.Parse(ss[0]);
                                if (ss.Length == 2)
                                    c = double.Parse(ss[0]) + double.Parse(ss[1]) / 60;
                                if (ss.Length == 3)
                                    c = double.Parse(ss[0]) + double.Parse(ss[1]) / 60 + double.Parse(ss[2]) / 3600;

                                vl.X = c;
                                if (vl.LineTag.ToString() == "Coord")
                                {
                                    vl.Text = $"{c:0.000}";
                                }

                                tbX.Text = c.ToString();
                                plot.Refresh();
                            }
                        }
                    };

                    tbX.TextChanged += (s, e) =>
                    {
                        if (tbX.Text.Contains("."))
                        {
                            tbX.Text = tbX.Text.Replace(".", ",");
                            tbX.SelectionStart = tbX.Text.Length;
                        }
                    };

                    tbOffX.ValueChanged += (s, e) =>
                    {
                        double c = 0;
                        string[] ss = tbOffX.Value.ToString().Split(' ');

                        if (ss.Length == 1)
                            c = double.Parse(ss[0]);
                        else if (ss.Length == 2)
                            c = double.Parse(ss[0]) + double.Parse(ss[1]) / 60;
                        else if (ss.Length == 3)
                            c = double.Parse(ss[0]) + double.Parse(ss[1]) / 60 + double.Parse(ss[2]) / 3600;
                        else c = 0;

                        lOffX.TextLine1 = c.ToString();
                        line.LabelOffsetX = Convert.ToSingle(c);
                        plot.Refresh();
                    };
                                        

                    tbOffY.ValueChanged += (s, e) =>
                    {
                        double c = 0;
                        string[] ss = tbOffX.Value.ToString().Split(' ');

                        if (ss.Length == 1)
                            c = double.Parse(ss[0]);
                        else if (ss.Length == 2)
                            c = double.Parse(ss[0]) + double.Parse(ss[1]) / 60;
                        else if (ss.Length == 3)
                            c = double.Parse(ss[0]) + double.Parse(ss[1]) / 60 + double.Parse(ss[2]) / 3600;
                        else c = 0;

                        lOffY.TextLine1 = c.ToString();
                        line.LabelOffsetY = Convert.ToSingle(c);
                        plot.Refresh();
                    };


                    tbRotateText.ValueChanged += (s, e) =>
                    {
                        lRotateText.TextLine1 = tbRotateText.Value.ToString();
                        if (line != null) line.LabelRotation = tbRotateText.Value;
                        plot.Refresh();
                    };



                    rbTextOppBottom.CheckedChanged += (s, e) =>
                    {
                        if (rbTextOppBottom.Checked)
                        {
                            line.LabelOppositeAxis = false;

                            minOffX = (int)((_f.ActualPlot.LastRender.Layout.FigureRect.Left) - line.LabelLastRenderPixelRect.Left + line.LabelOffsetX);
                            maxOffX = (int)((_f.ActualPlot.LastRender.Layout.FigureRect.Right) - line.LabelLastRenderPixelRect.Right + line.LabelOffsetX);

                            minOffY = (int)((_f.ActualPlot.LastRender.Layout.FigureRect.Top) - line.LabelLastRenderPixelRect.Top + line.LabelOffsetY);
                            maxOffY = (int)((_f.ActualPlot.LastRender.Layout.FigureRect.Bottom) - line.LabelLastRenderPixelRect.Bottom + line.LabelOffsetY);

                            if (line is VertLine)
                            {
                                tbOffX.Minimum = minOffX;
                                tbOffX.Maximum = maxOffX;

                                tbOffY.Minimum = -maxOffY;
                                tbOffY.Maximum = -minOffY;
                            }
                            else
                            {
                                tbOffX.Minimum = -maxOffX;
                                tbOffX.Maximum = -minOffX;

                                tbOffY.Minimum = minOffY;
                                tbOffY.Maximum = maxOffY;
                            }
                        }
                        plot.Refresh();
                    };

                    rbTextOppUp.CheckedChanged += (s, e) =>
                    {
                        if (rbTextOppUp.Checked)
                        {
                            line.LabelOppositeAxis = true;
                            minOffX = (int)((_f.ActualPlot.LastRender.Layout.FigureRect.Left) - line.LabelLastRenderPixelRect.Left + line.LabelOffsetX);
                            maxOffX = (int)((_f.ActualPlot.LastRender.Layout.FigureRect.Right) - line.LabelLastRenderPixelRect.Right + line.LabelOffsetX);

                            minOffY = (int)((_f.ActualPlot.LastRender.Layout.FigureRect.Top) - line.LabelLastRenderPixelRect.Top + line.LabelOffsetY);
                            maxOffY = (int)((_f.ActualPlot.LastRender.Layout.FigureRect.Bottom) - line.LabelLastRenderPixelRect.Bottom + line.LabelOffsetY);

                            if (line is VertLine)
                            {
                                tbOffX.Minimum = minOffX;
                                tbOffX.Maximum = maxOffX;

                                tbOffY.Minimum = -maxOffY;
                                tbOffY.Maximum = -minOffY;
                            }
                            else
                            {
                                tbOffX.Minimum = -maxOffX;
                                tbOffX.Maximum = -minOffX;

                                tbOffY.Minimum = minOffY;
                                tbOffY.Maximum = maxOffY;
                            }
                        }
                        plot.Refresh();
                    };
                    #endregion

                }
            }
            catch (Exception ex) { f.iw.ErrorInformation("Линия", "Ошибка при создании вкладки:\n" + ex.ToString(), true); }

        }


        void InitializeComponent()
        {
            try
            {
                this.Text = "Линия";

                for (int i = 1; i < 6; i++)
                    cbLineWidth.Items.Add(i);
                cbLineWidth.SelectedIndex = 0;

                cbLineType.Items.Add("Горизонтальная");
                cbLineType.Items.Add("Вертикальная");
                cbLineType.SelectedIndex = 0;

                LinePattern[] pat = LinePattern.GetAllPatterns();
                for (int i = 0; i < pat.Length; i++)
                    cbLinePattern.Items.Add(pat[i].Name);

                cbLinePattern.SelectedIndex = 1;

                cbFont.Items.AddRange(System.Drawing.FontFamily.Families.Select(f => f.Name).ToArray());

                for (int i = 8; i < 23; i++)
                    cbFontSize.Items.Add(i);

                //cbFont.SelectedItem = "Microsoft Sans Serif";
                cbFontSize.SelectedItem = 10;
                bColorText.SelectedColor = System.Drawing.Color.Black;
                rbHorLine.Checked = true;

                tbOffX.Minimum = 0;
                tbOffX.Maximum = maxOffX;

                tbOffY.Minimum = 0;
                tbOffY.Maximum = maxOffY;

                rbHorLine.CheckedChanged += (s, e) =>
                {
                    if (rbHorLine.Checked)
                    {
                        rbTextOppBottom.TextLine1 = "Слева";
                        rbTextOppUp.TextLine1 = "Справа";
                    }
                    else
                    {
                        rbTextOppBottom.TextLine1 = "Снизу";
                        rbTextOppUp.TextLine1 = "Сверху";
                    }
                };

                rbVerLine.CheckedChanged += (s, e) =>
                {
                    if (rbVerLine.Checked)
                    {
                        rbTextOppBottom.TextLine1 = "Снизу";
                        rbTextOppUp.TextLine1 = "Сверху";
                    }
                    else
                    {
                        rbTextOppBottom.TextLine1 = "Слева";
                        rbTextOppUp.TextLine1 = "Справа";
                    }
                };

                CreateGroupStyle();
                CreateGroupText();
                CreateGroupTextPosition();
                CreateGroupPosition();
                CreateGroupButton();

                this.Groups.AddRange(new Krypton.Ribbon.KryptonRibbonGroup[] {
                mStyle,
                mText,
                mFont,
                mPosition,
            mButtons});
            }
            catch (Exception ex) { f.iw.ErrorInformation("Линия", "Ошибка при инициализации данных:\n" + ex.ToString(), true); }
        }

        /// <summary>
        /// ComboBox тип линии
        /// </summary>
        public KryptonRibbonGroupComboBox cbLineType = new KryptonRibbonGroupComboBox()
        {
            DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList,
            DropDownWidth = 121,
            FormattingEnabled = false,
            ItemHeight = 15,
            Text = ""
        };

        public KryptonRibbonGroupRadioButton rbHorLine = new KryptonRibbonGroupRadioButton()
        {
            TextLine1 = "Горизонтальная",
            Checked = true
        };

        public KryptonRibbonGroupRadioButton rbVerLine = new KryptonRibbonGroupRadioButton()
        {
            TextLine1 = "Вертикальная"
        };

        #region --Для раздела "Текст" (положение текста)--
        public KryptonRibbonGroupRadioButton rbTextOppBottom = new KryptonRibbonGroupRadioButton()
        {
            TextLine1 = "Слева",
            Checked = true
        };

        public KryptonRibbonGroupRadioButton rbTextOppUp = new KryptonRibbonGroupRadioButton()
        {
            TextLine1 = "Справа"
        };

        public KryptonRibbonGroupTrackBar tbOffX = new KryptonRibbonGroupTrackBar()
        {

            Minimum = 0,
            //Maximum = maxOffX,        
            Value = 0,
            SmallChange = 1,
            LargeChange = 5
        };

        public KryptonRibbonGroupLabel lOffX = new KryptonRibbonGroupLabel()
        {
            TextLine1 = "0"
        };

        public KryptonRibbonGroupTrackBar tbOffY = new KryptonRibbonGroupTrackBar()
        {
            Minimum = 0,
            //Maximum = maxOffY,
            Value = 0,
            SmallChange = 1,
            LargeChange = 5
        };

        public KryptonRibbonGroupLabel lOffY = new KryptonRibbonGroupLabel()
        {
            TextLine1 = "0"
        };

        public KryptonRibbonGroupTrackBar tbRotateText = new KryptonRibbonGroupTrackBar()
        {
            Minimum = 0,
            Maximum = 360,
            Value = 0,
            LargeChange = 15,
            SmallChange = 15
        };

        public KryptonRibbonGroupLabel lRotateText = new KryptonRibbonGroupLabel()
        {
            TextLine1 = "0"
        };

        /// <summary>
        /// TextBox текст
        /// </summary>
        public KryptonRibbonGroupTextBox tbText = new KryptonRibbonGroupTextBox()
        {
            Text = "$Координата"
        };
        #endregion
        /// <summary>
        /// Добавление элементов. Раздел "Текст"
        /// </summary>
        void CreateGroupText()
        {
            KryptonRibbonGroupLines line = new KryptonRibbonGroupLines();
            KryptonRibbonGroupLines line1 = new KryptonRibbonGroupLines();
            KryptonRibbonGroupSeparator sep = new KryptonRibbonGroupSeparator();
            KryptonRibbonGroupSeparator sep1 = new KryptonRibbonGroupSeparator();
            KryptonRibbonGroupLines line2 = new KryptonRibbonGroupLines();

            line.MinimumSize = GroupItemSize.Large;

            mText.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupContainer[] {
            line,
            sep,
            line1,
            sep1,
            line2
            });
            mText.TextLine1 = "Текст";
            mText.DialogBoxLauncher = false;

            line.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            //new KryptonRibbonGroupLabel() {TextLine1 = "Шрифт"},
            rbTextOppBottom,
            //new KryptonRibbonGroupLabel() {TextLine1 = "Размер"},
            rbTextOppUp
            });
            
             line1.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
             new KryptonRibbonGroupLabel() {TextLine1 = "Смещение X"},
             tbOffX,
             lOffX,
             new KryptonRibbonGroupLabel() {TextLine1 = "Смещение Y"},
             tbOffY,
             lOffY,
             });

            line2.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
             new KryptonRibbonGroupLabel() {TextLine1 = "Поворот"},
             tbRotateText,
             lRotateText,
             new KryptonRibbonGroupLabel() {TextLine1 = "Текст"},
             tbText
             });
        }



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
            VisibleRecent = true,
            ImageSmall = global::Gyro2.Properties.Resources.fill_color_16px
        };

        /// <summary>
        /// Button цвет текста
        /// </summary>
        public KryptonRibbonGroupClusterColorButton bColorText = new KryptonRibbonGroupClusterColorButton()
        {
            ButtonType = Krypton.Ribbon.GroupButtonType.DropDown,
            RecentColors = (System.Drawing.Color[])Properties.Settings.Default.RecentColors,
            VisibleRecent = true,
            ImageSmall = global::Gyro2.Properties.Resources.typography_16px
        };

        public KryptonRibbonGroupTextBox tbX = new KryptonRibbonGroupTextBox();
        public KryptonRibbonGroupTextBox tbY = new KryptonRibbonGroupTextBox();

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
        /// Добавление элементов. Раздел "Стиль"
        /// </summary>
        void CreateGroupStyle()
        {
            KryptonRibbonGroupLines line = new KryptonRibbonGroupLines();
            KryptonRibbonGroupLines line1 = new KryptonRibbonGroupLines();
            KryptonRibbonGroupSeparator sep = new KryptonRibbonGroupSeparator();

            mStyle.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupContainer[] {
            line,
            sep,
            line1});
            mStyle.TextLine1 = "Стиль";
            mStyle.DialogBoxLauncher = false;

            line.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
           // new KryptonRibbonGroupLabel() {TextLine1 = "Тип линии"},
            //cbLineType
            rbHorLine,
            rbVerLine
            });

            line1.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            new KryptonRibbonGroupLabel() {TextLine1 = "Стиль"},
            cbLinePattern,
            new KryptonRibbonGroupLabel() {TextLine1 = "Толщина"},
            cbLineWidth,
            bColorLine
            });
        }

        

        void CreateGroupTextPosition()
        {
            KryptonRibbonGroupLines line = new KryptonRibbonGroupLines();
            KryptonRibbonGroupLines line1 = new KryptonRibbonGroupLines();
            KryptonRibbonGroupSeparator sep = new KryptonRibbonGroupSeparator();
            KryptonRibbonGroupCluster clusterText = new KryptonRibbonGroupCluster();

            line.MinimumSize = GroupItemSize.Large;
            clusterText.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            bColorBold,
            bColorItalic,
            bColorText,
            bColorFill
            });

            mFont.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupContainer[] {
            line
            //sep,
            //line1
            });
            mFont.TextLine1 = "Шрифт";
            mFont.DialogBoxLauncher = false;

            line.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            //new KryptonRibbonGroupLabel() {TextLine1 = "Шрифт"},
            //cbFont,
            //new KryptonRibbonGroupLabel() {TextLine1 = "Размер"},
            cbFontSize,
            clusterText
            });

            /* line1.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
             new KryptonRibbonGroupLabel() {TextLine1 = "Текст"},
             tbText
             });*/
        }

        /// <summary>
        /// Добавление элементов. Раздел "Цвет"
        /// </summary>
        void CreateGroupColor()
        {
            KryptonRibbonGroupTriple trip = new KryptonRibbonGroupTriple();

            mColor.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupContainer[] {
            trip});
            mColor.TextLine1 = "Цвет";
            mColor.DialogBoxLauncher = false;

            trip.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            bColorLine});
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
            new KryptonRibbonGroupLabel() {TextLine1 = "Координата"},
            tbX
            //new KryptonRibbonGroupLabel() {TextLine1 = "Координата Y"},
            //tbY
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

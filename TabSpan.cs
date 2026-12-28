using Gyro2.GraphViewer;
using Krypton.Ribbon;
using ScottPlot;
using ScottPlot.Plottables;
using ScottPlot.WinForms;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gyro2.Graph
{
    class TabSpan : KryptonRibbonTab
    {
        KryptonRibbon Ribbon;
        KryptonRibbonGroup mStyle = new KryptonRibbonGroup();
        KryptonRibbonGroup mText = new KryptonRibbonGroup();
        KryptonRibbonGroup mColor = new KryptonRibbonGroup();
        KryptonRibbonGroup mPosition = new KryptonRibbonGroup();
        KryptonRibbonGroup mButtons = new KryptonRibbonGroup();
        FormsPlot plot;
        AxisSpan line;
        MainGraph f;

        object[] mSize = { 0.2, 0.4, 0.6, 0.8, 1, 2, 3, 4, 5, 6, 7 };
        object[] mWidth = new object[10];

        public TabSpan(MainGraph _f, FormsPlot _plot)
        {
            f = _f;
            plot = _plot;

            InitializeComponent();
        }

        public TabSpan(MainGraph _f, FormsPlot _plot, AxisSpan _line)
        {
            try
            {
                f = _f;
                plot = _plot;
                line = _line;
                InitializeComponent();



                if (_line != null)
                {
                    bAccept.Visible = false;
                    rbHorLine.Enabled = false;
                    rbVerLine.Enabled = false;

                    if (_line is HorizontalSpan)
                    {
                        rbHorLine.Checked = true;
                        tbX1.Text = _line.GetAxisLimits().Left.ToString();
                        tbX2.Text = _line.GetAxisLimits().Right.ToString();



                    }
                    else
                    {
                        rbVerLine.Checked = true;
                        tbX1.Text = _line.GetAxisLimits().Top.ToString();
                        tbX2.Text = _line.GetAxisLimits().Bottom.ToString();
                    }

                    cbLinePattern.SelectedItem = _line.LinePattern.Name;
                    cbLineWidth.SelectedItem = (int)_line.LineWidth;
                    bColorLine.SelectedColor = _line.LineColor.ToSDColor();

                    bColorFill.SelectedColor = _line.FillColor.ToSDColor();
                    bColorLine.SelectedColor = _line.LineColor.ToSDColor();
                    byte x = (byte)Math.Round((double)_line.FillColor.Alpha * 100 / 255);
                    tbAlpha.Value = x;
                    //tbAlpha.Value = (int)(Math.Round((double)_line.FillColor.Alpha * 100 / 255));
                    lAlpha.TextLine1 = tbAlpha.Value.ToString();
                    this.Text += "*";



                    #region --Обработка событий--
                    cbLinePattern.SelectedIndexChanged += (s, e) =>
                    {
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

                    tbAlpha.ValueChanged += (s, e) =>
                    {
                        byte x1 = (byte)Math.Round((double)tbAlpha.Value * 255 / 100);
                        line.FillColor = line.FillColor.WithAlpha(x1);
                        lAlpha.TextLine1 = tbAlpha.Value.ToString(); plot.Refresh();
                    };

                    bColorFill.SelectedColorChanged += (s, e) =>
                    {
                        byte x1 = (byte)Math.Round((double)tbAlpha.Value * 255 / 100);
                        line.FillColor = ScottPlot.Color.FromColor(bColorFill.SelectedColor).WithAlpha(x1); plot.Refresh();
                    };

                    tbX1.KeyDown += (s, e) =>
                    {
                        if (e.KeyCode == System.Windows.Forms.Keys.Enter)
                        {
                            if (_line is HorizontalSpan)
                            {
                                var hLine = _line as HorizontalSpan;

                                hLine.Left = Convert.ToDouble(tbX1.Text);
                                hLine.Right = Convert.ToDouble(tbX2.Text);
                            }
                            else if (_line is VerticalSpan)
                            {
                                var vLine = _line as VerticalSpan;

                                double c = 0, c1 = 0;
                                string[] ss = tbX1.Text.Split(' '), ss1 = tbX2.Text.Split(' ');

                                if (ss.Length == 1)
                                    c = double.Parse(ss[0]);
                                else if (ss.Length == 2)
                                    c = double.Parse(ss[0]) + double.Parse(ss[1]) / 60;
                                else if (ss.Length == 3)
                                    c = double.Parse(ss[0]) + double.Parse(ss[1]) / 60 + double.Parse(ss[2]) / 3600;
                                else c = 0;

                                if (ss1.Length == 1)
                                    c1 = double.Parse(ss1[0]);
                                else if (ss.Length == 2)
                                    c1 = double.Parse(ss1[0]) + double.Parse(ss1[1]) / 60;
                                else if (ss.Length == 3)
                                    c1 = double.Parse(ss1[0]) + double.Parse(ss1[1]) / 60 + double.Parse(ss1[2]) / 3600;
                                else c1 = 0;

                                vLine.Top = c;
                                vLine.Bottom = c1;
                                tbX1.Text = c.ToString();
                                tbX2.Text = c1.ToString();
                            }
                            plot.Refresh();
                        }

                    };

                    tbX2.KeyDown += (s, e) =>
                    {
                        if (e.KeyCode == System.Windows.Forms.Keys.Enter)
                        {
                            if (_line is HorizontalSpan)
                            {
                                var hLine = _line as HorizontalSpan;
                                hLine.Left = Convert.ToDouble(tbX1.Text);
                                hLine.Right = Convert.ToDouble(tbX2.Text);
                            }
                            else if (_line is VerticalSpan)
                            {
                                var vLine = _line as VerticalSpan;

                                double c = 0, c1 = 0;
                                string[] ss = tbX1.Text.Split(' '), ss1 = tbX2.Text.Split(' ');

                                if (ss.Length == 1)
                                    c = double.Parse(ss[0]);
                                else if (ss.Length == 2)
                                    c = double.Parse(ss[0]) + double.Parse(ss[1]) / 60;
                                else if (ss.Length == 3)
                                    c = double.Parse(ss[0]) + double.Parse(ss[1]) / 60 + double.Parse(ss[2]) / 3600;
                                else c = 0;

                                if (ss1.Length == 1)
                                    c1 = double.Parse(ss1[0]);
                                else if (ss1.Length == 2)
                                    c1 = double.Parse(ss1[0]) + double.Parse(ss1[1]) / 60;
                                else if (ss1.Length == 3)
                                    c1 = double.Parse(ss1[0]) + double.Parse(ss1[1]) / 60 + double.Parse(ss1[2]) / 3600;
                                else c1 = 0;

                                vLine.Top = c;
                                vLine.Bottom = c1;
                                tbX1.Text = c.ToString();
                                tbX2.Text = c1.ToString();
                            }
                            plot.Refresh();
                        }

                    };

                    #endregion
                }
            }
            catch (Exception ex) { f.iw.ErrorInformation("Диапазон", "Ошибка при создании вкладки:\n" + ex.ToString(), true); }
        }


        void InitializeComponent()
        {
            try
            {
                this.Text = "Диапазон";

                for (int i = 0; i < 6; i++)
                    cbLineWidth.Items.Add(i);
                cbLineWidth.SelectedIndex = 0;

                LinePattern[] pat = LinePattern.GetAllPatterns();
                for (int i = 0; i < pat.Length; i++)
                    cbLinePattern.Items.Add(pat[i].Name);

                cbLinePattern.SelectedIndex = 1;

                bColorLine.SelectedColor = System.Drawing.Color.Black;

                CreateGroupStyle();
                CreateGroupPosition();
                CreateGroupButton();

                this.Groups.AddRange(new Krypton.Ribbon.KryptonRibbonGroup[] {
                mStyle,
                mPosition,
            mButtons});
            }
            catch (Exception ex) { f.iw.ErrorInformation("Диапазон", "Ошибка при инициализации данных:\n" + ex.ToString(), true); }
        }

        public KryptonRibbonGroupRadioButton rbHorLine = new KryptonRibbonGroupRadioButton()
        {
            TextLine1 = "Горизонтальный",
            Checked = true
        };

        public KryptonRibbonGroupRadioButton rbVerLine = new KryptonRibbonGroupRadioButton()
        {
            TextLine1 = "Вертикальный"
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
        /// Button цвет заполнения
        /// </summary>
        public KryptonRibbonGroupColorButton bColorFill = new KryptonRibbonGroupColorButton()
        {
            ButtonType = Krypton.Ribbon.GroupButtonType.DropDown,
            RecentColors = (System.Drawing.Color[])Properties.Settings.Default.RecentColors,
            ImageSmall = global::Gyro2.Properties.Resources.fill_color_16px,
            TextLine1 = "Заполнение"
        };

        /// <summary>
        /// Button цвет текста
        /// </summary>
        public KryptonRibbonGroupColorButton bColorLine = new KryptonRibbonGroupColorButton()
        {
            ButtonType = Krypton.Ribbon.GroupButtonType.DropDown,
            RecentColors = (System.Drawing.Color[])Properties.Settings.Default.RecentColors,
            TextLine1 = "Линия"
            //ImageSmall = global::Gyro2.Properties.Resources.typography_16px
        };

        public KryptonRibbonGroupTrackBar tbAlpha = new KryptonRibbonGroupTrackBar()
        {
            Minimum = 0,
            Maximum = 100,
            Value = 20
        };

        public KryptonRibbonGroupLabel lAlpha = new KryptonRibbonGroupLabel()
        {
            TextLine1 = "20"
        };
        /// <summary>
        /// TextBox от
        /// </summary>
        public KryptonRibbonGroupTextBox tbX1 = new KryptonRibbonGroupTextBox()
        {
            Text = "0"
        };

        /// <summary>
        /// TextBox до
        /// </summary>
        public KryptonRibbonGroupTextBox tbX2 = new KryptonRibbonGroupTextBox()
        {
            Text = "1"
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
            KryptonRibbonGroupLines line2 = new KryptonRibbonGroupLines();
            KryptonRibbonGroupSeparator sep = new KryptonRibbonGroupSeparator();
            KryptonRibbonGroupSeparator sep1 = new KryptonRibbonGroupSeparator();
            mStyle.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupContainer[] {
            line,
            sep,
            line1,
            sep1,
            line2});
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

            line2.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            bColorFill,
            new KryptonRibbonGroupLabel() {TextLine1 = "Непрозрачность"},
            tbAlpha,
            lAlpha
            });
        }

        void CreateGroupPosition()
        {
            KryptonRibbonGroupLines line = new KryptonRibbonGroupLines();
            KryptonRibbonGroupSeparator sep = new KryptonRibbonGroupSeparator();

            mPosition.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupContainer[] {
            line/*,
            sep,
            trip*/});
            mPosition.TextLine1 = "Положение";
            mPosition.DialogBoxLauncher = false;

            line.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            new KryptonRibbonGroupLabel() {TextLine1 = "От"},
            tbX1,
            new KryptonRibbonGroupLabel() {TextLine1 = "До"},
            tbX2
            //new KryptonRibbonGroupLabel() {TextLine1 = "Координата Y"},
            //tbY
            });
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

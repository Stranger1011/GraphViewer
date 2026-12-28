using Gyro2.GraphViewer;
using Krypton.Ribbon;
using ScottAnnotation;
using ScottPlot;
using ScottPlot.Plottables;
using ScottPlot.WinForms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gyro2.Graph
{
    class TabTooltip : KryptonRibbonTab
    {
        KryptonRibbon Ribbon;
        KryptonRibbonGroup mStyle = new KryptonRibbonGroup();
        KryptonRibbonGroup mFont = new KryptonRibbonGroup();
        KryptonRibbonGroup mText = new KryptonRibbonGroup();
        KryptonRibbonGroup mColor = new KryptonRibbonGroup();

        KryptonRibbonGroup mPosition = new KryptonRibbonGroup();
        KryptonRibbonGroup mButtons = new KryptonRibbonGroup();
        FormsPlot plot;
        Tooltip line;
        MainGraph f;

        object[] mSize = { 0.2, 0.4, 0.6, 0.8, 1, 2, 3, 4, 5, 6, 7 };
        object[] mWidth = new object[10];

        public TabTooltip(MainGraph _f, FormsPlot _plot)
        {
            f = _f;
            plot = _plot;

            InitializeComponent();
        }

        public TabTooltip(MainGraph _f, FormsPlot _plot, Tooltip _line)
        {
            try
            {
                f = _f;
                plot = _plot;
                line = _line;

                InitializeComponent();

                if (line != null)
                {
                    bAccept.Visible = false;
                    this.Text += "*";
                    cbLinePattern.SelectedItem = line.LinePattern.Name;
                    cbLineWidth.SelectedItem = (int)line.LineWidth;
                    cbBorderRadius.SelectedItem = (int)line.LabelBorderRadius;
                    trTail.Value = (int)(line.TailWidthPercentage * 100);
                    bColorLine.SelectedColor = line.LineColor.ToSDColor();
                    cbFontSize.SelectedItem = (int)line.LabelFontSize;
                    bColorBold.Checked = line.LabelBold;
                    bColorItalic.Checked = line.LabelItalic;
                    bColorText.SelectedColor = line.LabelFontColor.ToSDColor();
                    bColorFill.SelectedColor = line.LabelBackgroundColor.ToSDColor();
                    tbText.Text = line.LabelText;
                    tbLabelX.Text = line.LabelLocation.X.ToString();
                    tbLabelY.Text = line.LabelLocation.Y.ToString();
                    tbToolX.Text = line.TipLocation.X.ToString();
                    tbToolY.Text = line.TipLocation.Y.ToString();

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

                    cbBorderRadius.SelectedIndexChanged += (s, e) =>
                    {
                        line.LabelBorderRadius = Convert.ToSingle(cbLineWidth.SelectedItem); plot.Refresh();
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
                    };

                    bColorFill.SelectedColorChanged += (s, e) =>
                    {
                        line.LabelBackgroundColor = ScottPlot.Color.FromColor(bColorFill.SelectedColor); plot.Refresh();
                    };

                    tbText.TextChanged += (s, e) =>
                    {
                        //if (e.KeyData == Keys.Enter)
                        {
                            line.LabelText = tbText.Text; plot.Refresh();
                        }
                    };

                    tbLabelX.KeyDown += (s, e) =>
                    {
                        if (e.KeyData == Keys.Enter)
                        {
                            line.LabelLocation = new Coordinates(Convert.ToDouble(tbLabelX.Text), Convert.ToDouble(tbLabelY.Text)); plot.Refresh();
                        }
                    };

                    tbLabelY.KeyDown += (s, e) =>
                    {
                        if (e.KeyData == Keys.Enter)
                        {
                            line.LabelLocation = new Coordinates(Convert.ToDouble(tbLabelX.Text), Convert.ToDouble(tbLabelY.Text)); plot.Refresh();
                        }
                    };

                    tbToolX.KeyDown += (s, e) =>
                    {
                        if (e.KeyData == Keys.Enter)
                        {
                            line.TipLocation = new Coordinates(Convert.ToDouble(tbToolX.Text), Convert.ToDouble(tbToolY.Text)); plot.Refresh();
                        }
                    };

                    tbToolY.KeyDown += (s, e) =>
                    {
                        if (e.KeyData == Keys.Enter)
                        {
                            line.TipLocation = new Coordinates(Convert.ToDouble(tbToolX.Text), Convert.ToDouble(tbToolY.Text)); plot.Refresh();
                        }
                    };
                    #endregion
                }
            }
            catch (Exception ex) { f.iw.ErrorInformation("Комментарий", "Ошибка при создании вкладки:\n" + ex.ToString(), true); }
        }

        void InitializeComponent()
        {
            try
            {
                this.Text = "Комментарий";

                for (int i = 0; i < 6; i++)
                {
                    cbBorderRadius.Items.Add(i);
                }

                LinePattern[] pat = LinePattern.GetAllPatterns();
                for (int i = 0; i < pat.Length; i++)
                    cbLinePattern.Items.Add(pat[i].Name);

                cbLinePattern.SelectedIndex = 0;
                cbBorderRadius.SelectedIndex = 1;

                for (int i = 1; i < 6; i++)
                    cbLineWidth.Items.Add(i);
                cbLineWidth.SelectedIndex = 0;

                for (int i = 8; i < 23; i++)
                    cbFontSize.Items.Add(i);

                //cbFont.SelectedItem = "Microsoft Sans Serif";
                cbFontSize.SelectedItem = 16;
                bColorText.SelectedColor = System.Drawing.Color.Black;
                bColorLine.SelectedColor = System.Drawing.Color.Black;
                bColorFill.SelectedColor = System.Drawing.Color.Transparent;


                trTail.ValueChanged += (s, e) =>
                {
                    lTail.TextLine1 = trTail.Value.ToString();
                    if (line != null) line.TailWidthPercentage = (double)trTail.Value / 100;
                    plot.Refresh();
                };



                CreateGroupStyle();
                CreateGroupText();
                CreateGroupPosition();
                CreateGroupButton();

                this.Groups.AddRange(new Krypton.Ribbon.KryptonRibbonGroup[] {
                mStyle,
                mFont,
                mPosition,
            mButtons});
            }
            catch (Exception ex) { f.iw.ErrorInformation("Комментарий", "Ошибка при инициализации данных:\n" + ex.ToString(), true); }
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
            ImageSmall = global::Gyro2.Properties.Resources.fill_color_16px
        };

        /// <summary>
        /// Button цвет текста
        /// </summary>
        public KryptonRibbonGroupClusterColorButton bColorText = new KryptonRibbonGroupClusterColorButton()
        {
            ButtonType = Krypton.Ribbon.GroupButtonType.DropDown,
            RecentColors = (System.Drawing.Color[])Properties.Settings.Default.RecentColors,
            ImageSmall = global::Gyro2.Properties.Resources.typography_16px
        };

        public KryptonRibbonGroupTextBox tbToolX = new KryptonRibbonGroupTextBox();
        public KryptonRibbonGroupTextBox tbToolY = new KryptonRibbonGroupTextBox();
        public KryptonRibbonGroupTextBox tbLabelX = new KryptonRibbonGroupTextBox();
        public KryptonRibbonGroupTextBox tbLabelY = new KryptonRibbonGroupTextBox();

        /// <summary>
        /// TextBox текст
        /// </summary>
        public KryptonRibbonGroupTextBox tbText = new KryptonRibbonGroupTextBox()
        {
            Text = "",
            Multiline = true
        };

        public KryptonRibbonGroupTrackBar trTail = new KryptonRibbonGroupTrackBar()
        {
            Minimum = 0,
            Maximum = 100,
            Value = 1,
            SmallChange = 1,
            LargeChange = 5
        };

        public KryptonRibbonGroupLabel lTail = new KryptonRibbonGroupLabel()
        {
            TextLine1 = "1"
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
            KryptonRibbonGroupLines line1 = new KryptonRibbonGroupLines();
            KryptonRibbonGroupSeparator sep = new KryptonRibbonGroupSeparator();
            KryptonRibbonGroupLines line2 = new KryptonRibbonGroupLines();
            mStyle.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupContainer[] {
            line1,
            sep,
            line2
            });
            mStyle.TextLine1 = "Стиль";
            mStyle.DialogBoxLauncher = false;


            line1.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            new KryptonRibbonGroupLabel() {TextLine1 = "Стиль"},
            cbLinePattern,
            new KryptonRibbonGroupLabel() {TextLine1 = "Толщина"},
            cbLineWidth,
            bColorLine
            });

            line2.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            new KryptonRibbonGroupLabel() {TextLine1 = "Основание"},
            trTail,
            lTail//,
            /*new KryptonRibbonGroupLabel() {TextLine1 = "Закругление"},
            cbBorderRadius*/
            });
        }

        void CreateGroupText()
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
            new KryptonRibbonGroupLabel() {TextLine1 = "Текст"},
            tbText,
            //new KryptonRibbonGroupLabel() {TextLine1 = "Размер"},
            cbFontSize,
            clusterText
            });

            /* line1.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
             new KryptonRibbonGroupLabel() {TextLine1 = "Текст"},
             tbText
             });*/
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
            new KryptonRibbonGroupLabel() {TextLine1 = "Указатель X"},
            tbToolX,
            new KryptonRibbonGroupLabel() {TextLine1 = "Текст X"},
            tbLabelX,
            new KryptonRibbonGroupLabel() {TextLine1 = "Указатель Y"},
            tbToolY,            
            new KryptonRibbonGroupLabel() {TextLine1 = "Текст Y"},
            tbLabelY,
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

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
using ScottPlot.AxisRules;
using Gyro2.GraphViewer;

namespace Gyro2.Graph
{
    class TabAxes : KryptonRibbonTab
    {
        MainGraph f;
        KryptonRibbon Ribbon;
        KryptonRibbonGroup mStyle = new KryptonRibbonGroup();
        KryptonRibbonGroup mPosition = new KryptonRibbonGroup();
        KryptonRibbonGroup mAxes = new KryptonRibbonGroup();
        KryptonRibbonGroup mButtons = new KryptonRibbonGroup();
        FormsPlot plot; ScottPlot.Plot currentPlot;

        object[] mWidth = new object[10];

        public TabAxes(MainGraph _f, FormsPlot _plot, ScottPlot.Plot _currentPlot)
        {
            try
            {
                f = _f;
                plot = _plot;
                currentPlot = _currentPlot;

                InitializeComponent();


                #region --Обработка событий--
                tbBottomAxe.TextChanged += (s, e) =>
                {
                    currentPlot.Axes.Bottom.Label.Text = tbBottomAxe.Text; plot.Refresh();
                };
                tbLeftAxe.TextChanged += (s, e) =>
                {
                    currentPlot.Axes.Left.Label.Text = tbLeftAxe.Text; plot.Refresh();
                };

                cbFontSize.SelectedIndexChanged += (s, e) =>
                {
                    currentPlot.Axes.Left.Label.FontSize = (int)cbFontSize.SelectedItem;
                    currentPlot.Axes.Bottom.Label.FontSize = (int)cbFontSize.SelectedItem;
                    plot.Refresh();
                };

                tbLeftAxeFrom.TextChanged += (s, e) =>
                {
                    try
                    {
                       /* MaximumBoundary rule = new MaximumBoundary(
                            xAxis: currentPlot.Axes.Bottom,
                            yAxis: currentPlot.Axes.Left,
                            limits: new AxisLimits(Convert.ToDouble(tbBottomAxeFrom.Text), Convert.ToDouble(tbBottomAxeTo.Text),
                            Convert.ToDouble(tbLeftAxeFrom.Text), Convert.ToDouble(tbLeftAxeTo.Text)));*/

                        /*currentPlot.Axes.Rules.Clear();
                        currentPlot.Axes.Rules.Add(rule);*/

                        currentPlot.Axes.Left.Min = Convert.ToDouble(tbLeftAxeFrom.Text); plot.Refresh();
                        
                    }
                    catch (Exception ex) { }
                };

                tbBottomAxeFrom.TextChanged += (s, e) =>
                {
                    try{
                    currentPlot.Axes.Bottom.Min = Convert.ToDouble(tbBottomAxeFrom.Text); plot.Refresh();
                    }
                    catch (Exception ex) { }
                };

                tbLeftAxeTo.TextChanged += (s, e) =>
                {
                    try{
                    currentPlot.Axes.Left.Max = Convert.ToDouble(tbLeftAxeTo.Text); plot.Refresh();
                    }
                    catch (Exception ex) { }
                };

                tbBottomAxeTo.TextChanged += (s, e) =>
                {
                    try{
                    currentPlot.Axes.Bottom.Max = Convert.ToDouble(tbBottomAxeTo.Text); plot.Refresh();
                    }
                    catch (Exception ex) { }
                };

                bColorBold.Click += (s, e) =>
                {
                    currentPlot.Axes.Left.Label.Bold = bColorBold.Checked;
                    currentPlot.Axes.Bottom.Label.Bold = bColorBold.Checked;
                    plot.Refresh();
                };

                bColorItalic.Click += (s, e) =>
                {
                    currentPlot.Axes.Left.Label.Italic = bColorItalic.Checked;
                    currentPlot.Axes.Bottom.Label.Italic = bColorItalic.Checked;
                    plot.Refresh();
                };

                bColorText.SelectedColorChanged += (s, e) =>
                {
                    currentPlot.Axes.Left.Label.ForeColor = ScottPlot.Color.FromColor(bColorText.SelectedColor);
                    currentPlot.Axes.Bottom.Label.ForeColor = ScottPlot.Color.FromColor(bColorText.SelectedColor);
                    plot.Refresh();
                };

                bColorFill.SelectedColorChanged += (s, e) =>
                {
                    currentPlot.Axes.Left.Label.BackgroundColor = ScottPlot.Color.FromColor(bColorFill.SelectedColor);
                    currentPlot.Axes.Bottom.Label.BackgroundColor = ScottPlot.Color.FromColor(bColorFill.SelectedColor);
                    plot.Refresh();
                };
                #endregion

                cbFontSize.SelectedItem = (int)currentPlot.Axes.Title.Label.FontSize;
                tbLeftAxe.Text = currentPlot.Axes.Left.Label.Text;
                tbBottomAxe.Text = currentPlot.Axes.Bottom.Label.Text;
            }
            catch (Exception ex) { f.iw.ErrorInformation("Оси", "Ошибка при создании вкладки:\n" + ex.ToString(), true); }
        }

        void InitializeComponent()
        {
            try
            {
                this.Text = "Оси";

                for (int i = 8; i < 23; i++)
                {
                    cbFontSize.Items.Add(i);
                }
                cbFontSize.SelectedItem = 16;

                tbBottomAxe.Text = currentPlot.Axes.Bottom.Label.Text;
                tbLeftAxe.Text = currentPlot.Axes.Left.Label.Text;

                tbBottomAxeFrom.Text = currentPlot.Axes.Bottom.Min.ToString();
                tbBottomAxeTo.Text = currentPlot.Axes.Bottom.Max.ToString();
                tbLeftAxeFrom.Text = currentPlot.Axes.Left.Min.ToString();
                tbLeftAxeTo.Text = currentPlot.Axes.Left.Max.ToString();
                                
                bColorBold.Checked = currentPlot.Axes.Bottom.Label.Bold;
                bColorItalic.Checked = currentPlot.Axes.Bottom.Label.Italic;
                bColorText.SelectedColor = currentPlot.Axes.Bottom.Label.ForeColor.ToSDColor();
                bColorFill.SelectedColor = currentPlot.Axes.Bottom.Label.BackgroundColor.ToSDColor();

                CreateGroupStyle();
                CreateGroupPosition();
                CreateGroupButton();

                this.Groups.AddRange(new Krypton.Ribbon.KryptonRibbonGroup[] {
                mStyle,
                mPosition,
            mButtons});
            }
            catch (Exception ex) { f.iw.ErrorInformation("Оси", "Ошибка при инициализации данных:\n" + ex.ToString(), true); }
        }

        #region --Оси--
        /// <summary>
        /// Подпись левой оси
        /// </summary>
        public KryptonRibbonGroupTextBox tbLeftAxe = new KryptonRibbonGroupTextBox()
        {
            Text = ""
        };
        /// <summary>
        /// Подпись нижней оси
        /// </summary>
        public KryptonRibbonGroupTextBox tbBottomAxe = new KryptonRibbonGroupTextBox()
        {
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

        /// <summary>
        /// От левой оси
        /// </summary>
        public KryptonRibbonGroupTextBox tbLeftAxeFrom = new KryptonRibbonGroupTextBox()
        {
            Text = ""
        };
        /// <summary>
        /// От нижней оси
        /// </summary>
        public KryptonRibbonGroupTextBox tbBottomAxeFrom = new KryptonRibbonGroupTextBox()
        {
            Text = ""
        };

        /// <summary>
        /// До левой оси
        /// </summary>
        public KryptonRibbonGroupTextBox tbLeftAxeTo = new KryptonRibbonGroupTextBox()
        {
            Text = ""
        };
        /// <summary>
        /// До нижней оси
        /// </summary>
        public KryptonRibbonGroupTextBox tbBottomAxeTo = new KryptonRibbonGroupTextBox()
        {
            Text = ""
        };

        /// <summary>
        /// Button Отменить
        /// </summary>
        public KryptonRibbonGroupButton bCancel = new KryptonRibbonGroupButton()
        {
            ImageLarge = global::Gyro2.Properties.Resources.close_96px,
            TextLine1 = "Закрыть"
        };

        #endregion

        /// <summary>
        /// Добавление элементов. Раздел "Стиль"
        /// </summary>
        void CreateGroupStyle()
        {
            KryptonRibbonGroupLines line = new KryptonRibbonGroupLines();
            KryptonRibbonGroupLines line1 = new KryptonRibbonGroupLines();
            KryptonRibbonGroupSeparator sep = new KryptonRibbonGroupSeparator();
            KryptonRibbonGroupCluster clusterText = new KryptonRibbonGroupCluster();

            mStyle.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupContainer[] {
            line,
            sep,
            line1});
            mStyle.TextLine1 = "Текст и стиль";
            mStyle.DialogBoxLauncher = false;

            line.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            new KryptonRibbonGroupLabel() {TextLine1 = "Подпись X"},
            tbBottomAxe,
            new KryptonRibbonGroupLabel() {TextLine1 = "Подпись Y"},
            tbLeftAxe
            });

            clusterText.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            bColorBold,
            bColorItalic,
            bColorText,
            bColorFill
            });

            line1.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
                new KryptonRibbonGroupLabel() {TextLine1 = "Размер"},
                cbFontSize,
            clusterText
            });
        }

        void CreateGroupPosition()
        {
            KryptonRibbonGroupLines line = new KryptonRibbonGroupLines();
            KryptonRibbonGroupSeparator sep = new KryptonRibbonGroupSeparator();
            KryptonRibbonGroupTriple trip = new KryptonRibbonGroupTriple();

            mPosition.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupContainer[] {
            line});
            mPosition.TextLine1 = "Диапазон";
            mPosition.DialogBoxLauncher = false;

            line.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            new KryptonRibbonGroupLabel() {TextLine1 = "От"},
            tbBottomAxeFrom,
            new KryptonRibbonGroupLabel() {TextLine1 = "До"},
            tbBottomAxeTo,
            new KryptonRibbonGroupLabel() {TextLine1 = "От"},
            tbLeftAxeFrom,
            new KryptonRibbonGroupLabel() {TextLine1 = "До"},
            tbLeftAxeTo
            });;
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
            bCancel});
        }


    }
}

using Gyro2.GraphViewer;
using Krypton.Ribbon;
using ScottPlot;
using ScottPlot.Plottables;
using ScottPlot.WinForms;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gyro2.Graph
{
    class TabText : KryptonRibbonTab
    {
        KryptonRibbon Ribbon;
        KryptonRibbonGroup mStyle = new KryptonRibbonGroup();
        KryptonRibbonGroup mBorder = new KryptonRibbonGroup();
        KryptonRibbonGroup mPosition = new KryptonRibbonGroup();
        KryptonRibbonGroup mButtons = new KryptonRibbonGroup();
        FormsPlot plot;
        MainGraph f;


        object[] mSize = { 0.2, 0.4, 0.6, 0.8, 1, 2, 3, 4, 5, 6, 7 };
        object[] mWidth = new object[10];
        bool isCoord = false;

        public TabText(MainGraph _f, FormsPlot _plot)
        {
            f = _f;
            plot = _plot;

            InitializeComponent();
        }

        public TabText(MainGraph _f, FormsPlot _plot, Text text)
        {
            try
            {
                f = _f;
                plot = _plot;
                InitializeComponent();
                if (text != null)
                {
                    bAccept.Visible = false;
                    cbFont.SelectedItem = text.LabelFontName;
                    cbFontSize.SelectedItem = text.LabelFontSize;
                    cbBorderRadius.SelectedItem = text.LabelBorderRadius;
                    cbBorderWidth.SelectedItem = text.LabelBorderWidth;
                    tbText.Text = text.LabelText;
                    tbX.Text = text.Location.X.ToString();
                    tbY.Text = text.Location.Y.ToString();
                    bColorText.SelectedColor = text.LabelFontColor.ToSDColor();
                    bBorderColor.SelectedColor = text.LabelBorderColor.ToSDColor();
                    bColorFill.SelectedColor = text.LabelBackgroundColor.ToSDColor();
                    bColorBold.Checked = text.LabelBold;
                    bColorItalic.Checked = text.LabelItalic;
                    this.Text += "*";
                    cbFontSize.SelectedIndexChanged += (s, e) => { text.LabelFontSize = Convert.ToSingle(cbFontSize.SelectedItem); plot.Refresh(); };
                    bColorBold.Click += (s, e) => { text.LabelBold = bColorBold.Checked; plot.Refresh(); };
                    bColorItalic.Click += (s, e) => { text.LabelItalic = bColorItalic.Checked; plot.Refresh(); };
                    bColorText.SelectedColorChanged += (s, e) => { text.LabelFontColor = ScottPlot.Color.FromColor(bColorText.SelectedColor); plot.Refresh(); };
                    bColorFill.SelectedColorChanged += (s, e) => { text.LabelBackgroundColor = ScottPlot.Color.FromColor(bColorFill.SelectedColor); plot.Refresh(); };
                    bBorderColor.SelectedColorChanged += (s, e) => { text.LabelBorderColor = ScottPlot.Color.FromColor(bBorderColor.SelectedColor); plot.Refresh(); };
                    cbBorderWidth.SelectedIndexChanged += (s, e) => { text.LabelBorderWidth = Convert.ToSingle(cbBorderWidth.SelectedItem); plot.Refresh(); };
                    cbBorderRadius.SelectedIndexChanged += (s, e) => { text.LabelBorderRadius = Convert.ToSingle(cbBorderRadius.SelectedItem); plot.Refresh(); };
                    tbText.TextChanged += (s, e) => { text.LabelText = tbText.Text; plot.Refresh(); };
                    tbX.KeyDown += (s, e) => { if (e.KeyData == System.Windows.Forms.Keys.Enter) { try { text.Location = new Coordinates(Convert.ToDouble(tbX.Text), Convert.ToDouble(tbY.Text)); plot.Refresh(); } catch (Exception ex) { }; } };
                    tbY.KeyDown += (s, e) => { if (e.KeyData == System.Windows.Forms.Keys.Enter) { try { text.Location = new Coordinates(Convert.ToDouble(tbX.Text), Convert.ToDouble(tbY.Text)); plot.Refresh(); } catch (Exception ex) { }; } };
                }
            }
            catch (Exception ex) { f.iw.ErrorInformation("Текст", "Ошибка при создании вкладки:\n" + ex.ToString(), true); }
        } 

        void InitializeComponent()
        {
            try
            {
                this.Text = "Текст";

                CreateGroupStyle();
                CreateGroupBorder();
                CreateGroupPosition();
                CreateGroupButton();

                for (int i = 0; i < 6; i++)
                {
                    cbBorderWidth.Items.Add(i);
                    cbBorderRadius.Items.Add(i);
                }

                for (int i = 8; i < 23; i++)
                    cbFontSize.Items.Add(i);

                cbFont.Items.AddRange(FontFamily.Families.Select(f => f.Name).ToArray());

                cbFont.SelectedItem = "Microsoft Sans Serif";
                cbFontSize.SelectedItem = 16;
                cbBorderWidth.SelectedItem = 0;
                cbBorderRadius.SelectedItem = 0;
                bColorText.SelectedColor = System.Drawing.Color.Black;
                bColorFill.SelectedColor = System.Drawing.Color.Transparent;

                this.Groups.AddRange(new Krypton.Ribbon.KryptonRibbonGroup[] {
                mStyle,
                mBorder,
                mPosition,
            mButtons});

                bAccept.Click += (sender, e) =>
                {
                    /// plot.Add.Text(
                };
            }
            catch (Exception ex) { f.iw.ErrorInformation("Текст", "Ошибка при инициализации данных:\n" + ex.ToString(), true); }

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


        void CreateGroupStyle()
        {
            KryptonRibbonGroupLines line = new KryptonRibbonGroupLines();
            KryptonRibbonGroupCluster clusterText = new KryptonRibbonGroupCluster();

            clusterText.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            bColorBold,
            bColorItalic,
            bColorText,
            bColorFill
            });

            mStyle.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupContainer[] {
            line});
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
            new KryptonRibbonGroupLabel() {TextLine1 = "Координата X"},
            tbX,
            new KryptonRibbonGroupLabel() {TextLine1 = "Координата Y"},
            tbY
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

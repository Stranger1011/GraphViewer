using Gyro2.GraphViewer;
using Krypton.Ribbon;
using Krypton.Toolkit;
using OpenTK.Input;
using ScottPlot;
using ScottPlot.Plottables;
using ScottPlot.WinForms;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gyro2.Graph
{
    class TabGeneral : KryptonRibbonTab
    {
        MainGraph f;
        KryptonRibbon Ribbon;
        KryptonRibbonGroup mGeneral = new KryptonRibbonGroup();
        KryptonRibbonGroup mLegend = new KryptonRibbonGroup();
        KryptonRibbonGroup mGrid = new KryptonRibbonGroup();
        KryptonRibbonGroup mGrid1 = new KryptonRibbonGroup();
        KryptonRibbonGroup mButtons = new KryptonRibbonGroup();
        FormsPlot plot; ScottPlot.Plot currentPlot;

        object[] mWidth = new object[10];

        public TabGeneral(MainGraph _f, FormsPlot _plot, ScottPlot.Plot _currentPlot)
        {
            try
            {
                f = _f;
                plot = _plot;
                currentPlot = _currentPlot;

                InitializeComponent();
                
                

                #region --Обработка событий--
                tbText.TextChanged += (s, e) =>
                {
                    currentPlot.Title(text: tbText.Text); plot.Refresh();
                };

                cbFontSize.SelectedIndexChanged += (s, e) =>
                {
                    currentPlot.Title(size: (int)cbFontSize.SelectedItem); plot.Refresh();
                };

                cbLFontSize.SelectedIndexChanged += (s, e) =>
                {
                    currentPlot.Legend.FontSize = (int)cbLFontSize.SelectedItem; plot.Refresh();
                };

                cbLOrientation.SelectedIndexChanged += (s, e) =>
                {
                    currentPlot.Legend.Orientation = (ScottPlot.Orientation)cbLOrientation.SelectedIndex; plot.Refresh();
                };

                LAlignment.SelectedIndexChanged += (sender1, e1) =>
                {
                    switch (LAlignment.SelectedIndex)
                    {
                        case 0:
                            LAlignment.ImageLarge = imagesAlignment.Images[9];
                            currentPlot.Legend.Alignment = Alignment.UpperLeft;
                            break;
                        case 1:
                            LAlignment.ImageLarge = imagesAlignment.Images[10];
                            currentPlot.Legend.Alignment = Alignment.UpperCenter;
                            break;
                        case 2:
                            LAlignment.ImageLarge = imagesAlignment.Images[11];
                            currentPlot.Legend.Alignment = Alignment.UpperRight;
                            break;
                        case 3:
                            LAlignment.ImageLarge = imagesAlignment.Images[12];
                            currentPlot.Legend.Alignment = Alignment.MiddleLeft;
                            break;
                        case 4:
                            LAlignment.ImageLarge = imagesAlignment.Images[13];
                            currentPlot.Legend.Alignment = Alignment.MiddleCenter;
                            break;
                        case 5:
                            LAlignment.ImageLarge = imagesAlignment.Images[14];
                            currentPlot.Legend.Alignment = Alignment.MiddleRight;
                            break;
                        case 6:
                            LAlignment.ImageLarge = imagesAlignment.Images[15];
                            currentPlot.Legend.Alignment = Alignment.LowerLeft;
                            break;
                        case 7:
                            LAlignment.ImageLarge = imagesAlignment.Images[16];
                            currentPlot.Legend.Alignment = Alignment.LowerCenter;
                            break;
                        case 8:
                            LAlignment.ImageLarge = imagesAlignment.Images[17];
                            currentPlot.Legend.Alignment = Alignment.LowerRight;
                            break;
                    }
                    plot.Refresh();
                };

                cbMajorLineType.SelectedIndexChanged += (s, e) =>
                {
                    LinePattern pat1 = new LinePattern();
                    switch (cbMajorLineType.SelectedItem.ToString())
                    {
                        case "Solid":
                            currentPlot.Grid.MajorLinePattern = LinePattern.Solid;
                            break;

                        case "Dashed":
                            currentPlot.Grid.MajorLinePattern = LinePattern.Dashed;
                            break;

                        case "Dotted":
                            currentPlot.Grid.MajorLinePattern = LinePattern.Dotted;
                            break;

                        case "DenselyDashed":
                            currentPlot.Grid.MajorLinePattern = LinePattern.DenselyDashed;
                            break;

                    }
                    plot.Refresh();
                };

                cbMinorLineType.SelectedIndexChanged += (s, e) =>
                {
                    LinePattern pat1 = new LinePattern();
                    switch (cbMinorLineType.SelectedItem.ToString())
                    {
                        case "Solid":
                            currentPlot.Grid.XAxisStyle.MinorLineStyle.Pattern = LinePattern.Solid;
                            break;

                        case "Dashed":
                            currentPlot.Grid.XAxisStyle.MinorLineStyle.Pattern = LinePattern.Dashed;
                            break;

                        case "Dotted":
                            currentPlot.Grid.XAxisStyle.MinorLineStyle.Pattern = LinePattern.Dotted;
                            break;

                        case "DenselyDashed":
                            currentPlot.Grid.XAxisStyle.MinorLineStyle.Pattern = LinePattern.DenselyDashed;
                            break;

                    }
                    plot.Refresh();
                };

                cbMajorLineWidth.SelectedIndexChanged += (s, e) =>
                {
                    currentPlot.Grid.MajorLineWidth = Convert.ToSingle(cbMajorLineWidth.SelectedItem); plot.Refresh();
                };

                cbMinorLineWidth.SelectedIndexChanged += (s, e) =>
                {
                    currentPlot.Grid.MinorLineWidth = Convert.ToSingle(cbMinorLineWidth.SelectedItem); plot.Refresh();
                };

                bMajorLineColor.SelectedColorChanged += (s, e) =>
                {
                    currentPlot.Grid.MajorLineColor = ScottPlot.Color.FromColor(bMajorLineColor.SelectedColor); plot.Refresh();
                };

                bMinorLineColor.SelectedColorChanged += (s, e) =>
                {
                    currentPlot.Grid.MinorLineColor = ScottPlot.Color.FromColor(bMinorLineColor.SelectedColor); plot.Refresh();
                };
                #endregion

                tbText.Text = currentPlot.Axes.Title.Label.Text;
                cbFontSize.SelectedItem = (int)currentPlot.Axes.Title.Label.FontSize;
                cbLFontSize.SelectedItem = (int)currentPlot.Legend.FontSize;
                cbLOrientation.SelectedIndex = (int)currentPlot.Legend.Orientation;

                cbMajorLineType.SelectedItem = currentPlot.Grid.XAxisStyle.MajorLineStyle.Pattern.Name;
                cbMajorLineWidth.SelectedItem = (int)currentPlot.Grid.XAxisStyle.MajorLineStyle.Width;
                bMajorLineColor.SelectedColor = currentPlot.Grid.XAxisStyle.MajorLineStyle.Color.ToSDColor();

                cbMinorLineType.SelectedItem = currentPlot.Grid.XAxisStyle.MinorLineStyle.Pattern.Name;
                cbMinorLineWidth.SelectedItem = (int)currentPlot.Grid.XAxisStyle.MinorLineStyle.Width;
                bMinorLineColor.SelectedColor = currentPlot.Grid.XAxisStyle.MinorLineStyle.Color.ToSDColor();

            }
            catch (Exception ex) { f.iw.ErrorInformation("Основное", "Ошибка при создании вкладки:\n" + ex.ToString(), true); }
        }

        void InitializeComponent()
        {
            try
            {
                this.Text = "Основное";

                for (int i = 8; i < 23; i++)
                {
                    cbFontSize.Items.Add(i);
                    cbLFontSize.Items.Add(i);
                }
                cbFontSize.SelectedItem = 24;
                cbLFontSize.SelectedItem = (int)currentPlot.Legend.FontSize;


                cbLOrientation.Items.Add("Горизонтально");
                cbLOrientation.Items.Add("Вертикально");
                cbLOrientation.SelectedItem = (int)currentPlot.Legend.Orientation;


                LinePattern[] pat = LinePattern.GetAllPatterns();
                for (int i = 0; i < pat.Length; i++)
                {
                    cbMajorLineType.Items.Add(pat[i].Name);
                    cbMinorLineType.Items.Add(pat[i].Name);
                }
                cbMajorLineType.SelectedIndex = 0;
                cbMinorLineType.SelectedIndex = 0;

                for (int i = 0; i < 3; i++)
                {
                    cbMajorLineWidth.Items.Add(i);
                    cbMinorLineWidth.Items.Add(i);
                }
                cbMajorLineWidth.SelectedIndex = 1;
                cbMinorLineWidth.SelectedIndex = 0;

                FillImageList();
                LAlignment.DropButtonRanges.Add(range);

                CreateGroupGeneral();
                CreateGroupLegend();
                CreateGroupGrid();
                CreateGroupButton();
                
                this.Groups.AddRange(new Krypton.Ribbon.KryptonRibbonGroup[] {
                mGeneral,
                mLegend,
                mGrid,
                mGrid1,
            mButtons});
            }
            catch (Exception ex) { f.iw.ErrorInformation("Основное", "Ошибка инициализации данных:\n" + ex.Message, true); }
        }

        void FillImageList()
        {
            imagesAlignment.Images.Add("UpperLeft", Properties.Resources.Alig1);
            imagesAlignment.Images.Add("UpperCenter", Properties.Resources.Alig2);
            imagesAlignment.Images.Add("UpperRight", Properties.Resources.Alig3);

            imagesAlignment.Images.Add("MiddleLeft", Properties.Resources.Alig4);
            imagesAlignment.Images.Add("MiddleCenter", Properties.Resources.Alig5);
            imagesAlignment.Images.Add("MiddleRight", Properties.Resources.Alig6);

            imagesAlignment.Images.Add("LowerLeft", Properties.Resources.Alig7);
            imagesAlignment.Images.Add("LowerCenter", Properties.Resources.Alig8);
            imagesAlignment.Images.Add("LowerRight", Properties.Resources.Alig9);

            imagesAlignment.Images.Add("UpperLeft1", Properties.Resources.Alig1);
            imagesAlignment.Images.Add("UpperCenter1", Properties.Resources.Alig2);
            imagesAlignment.Images.Add("UpperRight1", Properties.Resources.Alig3);

            imagesAlignment.Images.Add("MiddleLeft1", Properties.Resources.Alig4);
            imagesAlignment.Images.Add("MiddleCenter1", Properties.Resources.Alig5);
            imagesAlignment.Images.Add("MiddleRight1", Properties.Resources.Alig6);

            imagesAlignment.Images.Add("LowerLeft1", Properties.Resources.Alig7);
            imagesAlignment.Images.Add("LowerCenter1", Properties.Resources.Alig8);
            imagesAlignment.Images.Add("LowerRight1", Properties.Resources.Alig9);

            LAlignment.ImageList = imagesAlignment;
        }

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
        /// TextBox текст
        /// </summary>
        public KryptonRibbonGroupTextBox tbText = new KryptonRibbonGroupTextBox()
        {
            Text = ""
        };

        /// <summary>
        /// ComboBox размер
        /// </summary>
        public KryptonRibbonGroupComboBox cbLFontSize = new KryptonRibbonGroupComboBox()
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
        /// ComboBox ориентация легенды
        /// </summary>
        public KryptonRibbonGroupComboBox cbLOrientation = new KryptonRibbonGroupComboBox()
        {
            DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList,
            DropDownWidth = 121,
            FormattingEnabled = false,
            ItemHeight = 15,
            Text = ""
        };

        

        public ImageList imagesAlignment = new ImageList();

        KryptonGalleryRange range = new KryptonGalleryRange()
        {
            ImageIndexStart = 0,
            ImageIndexEnd = 8,
            Heading = ""
        };

        public KryptonRibbonGroupGallery LAlignment = new KryptonRibbonGroupGallery()
        {
            MaximumSize = GroupItemSize.Small,
            MinimumSize = GroupItemSize.Small,            
            DropMaxItemWidth = 1,
            LargeItemCount = 1,
            MediumItemCount = 1,
            DropButtonItemWidth = 1,
            TextLine1 = "Расположение"
        };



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

        #endregion


        #region --Сетка--
        public KryptonRibbonGroupComboBox cbMajorLineType = new KryptonRibbonGroupComboBox()
        {
            DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList,
            DropDownWidth = 121,
            FormattingEnabled = false,
            ItemHeight = 15,
            Text = ""
        };

        public KryptonRibbonGroupComboBox cbMinorLineType = new KryptonRibbonGroupComboBox()
        {
            DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList,
            DropDownWidth = 121,
            FormattingEnabled = false,
            ItemHeight = 15,
            Text = ""
        };

        public KryptonRibbonGroupColorButton bMajorLineColor = new KryptonRibbonGroupColorButton()
        {
            ButtonType = Krypton.Ribbon.GroupButtonType.DropDown,
            RecentColors = (System.Drawing.Color[])Properties.Settings.Default.RecentColors,
            VisibleRecent = true,
            TextLine1 = "Цвет"
        };

        public KryptonRibbonGroupColorButton bMinorLineColor = new KryptonRibbonGroupColorButton()
        {
            ButtonType = Krypton.Ribbon.GroupButtonType.DropDown,
            RecentColors = (System.Drawing.Color[])Properties.Settings.Default.RecentColors,
            VisibleRecent = true,
            TextLine1 = "Цвет"
        };
        /// <summary>
        /// ComboBox толщина линии
        /// </summary>
        public KryptonRibbonGroupComboBox cbMajorLineWidth = new KryptonRibbonGroupComboBox()
        {
            DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList,
            DropDownWidth = 121,
            FormattingEnabled = false,
            ItemHeight = 15,
            MaximumSize = new System.Drawing.Size(50, 0),
            MinimumSize = new System.Drawing.Size(50, 0),
            Text = ""
        };

        public KryptonRibbonGroupComboBox cbMinorLineWidth = new KryptonRibbonGroupComboBox()
        {
            DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList,
            DropDownWidth = 121,
            FormattingEnabled = false,
            ItemHeight = 15,
            MaximumSize = new System.Drawing.Size(50, 0),
            MinimumSize = new System.Drawing.Size(50, 0),
            Text = ""
        };

        #endregion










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
        void CreateGroupGeneral()
        {
            KryptonRibbonGroupLines line = new KryptonRibbonGroupLines();

            mGeneral.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupContainer[] {
            line});
            mGeneral.TextLine1 = "Основное";
            mGeneral.DialogBoxLauncher = false;

            line.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            new KryptonRibbonGroupLabel() {TextLine1 = "Заголовок"},
            tbText,
            new KryptonRibbonGroupLabel() {TextLine1 = "Размер"},
            cbFontSize
            });
        }

        /// <summary>
        /// Добавление элементов. Раздел "Легенда"
        /// </summary>
        void CreateGroupLegend()
        {
            KryptonRibbonGroupLines line = new KryptonRibbonGroupLines();
            KryptonRibbonGroupSeparator sep = new KryptonRibbonGroupSeparator();
            KryptonRibbonGroupTriple line1 = new KryptonRibbonGroupTriple();

            mLegend.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupContainer[] {
            line,
            sep,
            LAlignment});
            mLegend.TextLine1 = "Легенда";
            mLegend.DialogBoxLauncher = false;

            line.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            new KryptonRibbonGroupLabel() {TextLine1 = "Размер"},
            cbLFontSize,
            new KryptonRibbonGroupLabel() {TextLine1 = "Ориентация"},
            cbLOrientation
            });

        }

        /// <summary>
        /// Добавление элементов. Раздел "Сетка"
        /// </summary>
        void CreateGroupGrid()
        {
            KryptonRibbonGroupLines line = new KryptonRibbonGroupLines();
            KryptonRibbonGroupLines line1 = new KryptonRibbonGroupLines();
            KryptonRibbonGroupSeparator sep = new KryptonRibbonGroupSeparator();
            KryptonRibbonGroupSeparator sep1 = new KryptonRibbonGroupSeparator();
            KryptonRibbonGroupTriple trip = new KryptonRibbonGroupTriple();
            KryptonRibbonGroupTriple trip1 = new KryptonRibbonGroupTriple();

            mGrid.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupContainer[] {
            line,
            sep,
            trip});
            mGrid.TextLine1 = "Основная линия сетки";
            mGrid.DialogBoxLauncher = false;

            line.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            new KryptonRibbonGroupLabel() {TextLine1 = "Стиль линии"},
            cbMajorLineType,
            new KryptonRibbonGroupLabel() {TextLine1 = "Толщина"},
            cbMajorLineWidth
            });

            trip.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            bMajorLineColor
            });

            mGrid1.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupContainer[] {            
            line1,
            sep1,
            trip1});
            mGrid1.TextLine1 = "Вспомогательная линия сетки";
            mGrid1.DialogBoxLauncher = false;

            line1.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            new KryptonRibbonGroupLabel() {TextLine1 = "Стиль линии"},
            cbMinorLineType,
            new KryptonRibbonGroupLabel() {TextLine1 = "Толщина"},
            cbMinorLineWidth
            });

            trip1.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            bMinorLineColor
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

            

            mButtons.DialogBoxLauncherClick += (s, e) =>
            {
                MessageBox.Show("");
            };

            trip.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            //bAccept,
            bCancel});
        }
    }
}

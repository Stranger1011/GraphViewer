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
    
    public class MarkerItem
    {
        public string Name { get; set; }
        public MarkerShape Style { get; set; }

        
        public override string ToString()
        {
            return Name;
        }
    }

    class TabMarker : KryptonRibbonTab
    {
        KryptonRibbon Ribbon;
        KryptonRibbonGroup mStyle = new KryptonRibbonGroup();
        KryptonRibbonGroup mCoordinate = new KryptonRibbonGroup();
        KryptonRibbonGroup mText = new KryptonRibbonGroup();
        KryptonRibbonGroup mButtons = new KryptonRibbonGroup();
        FormsPlot plot;
        MarkerText mark;
        MainGraph f;
        public string GraphName { get; set; }


        object[] mSize = { 0.2, 0.4, 0.6, 0.8, 1, 2, 3, 4, 5, 6, 7 };
        object[] mWidth = new object[10];
        object[] mWidth1 = new object[50];

        public TabMarker(MainGraph _f, FormsPlot _plot)
        {
            f = _f;
            plot = _plot;

            InitializeComponent();
        }

        public TabMarker(MainGraph _f, FormsPlot _plot, MarkerText marker)
        {
            try
            {
                f = _f;
                plot = _plot;
                mark = marker;
                InitializeComponent();

                if (marker != null)
                {
                    bAccept.Visible = false;
                    ggMarkerType.SelectedIndex = Convert.ToInt32(marker.Tag1);
                    ggMarkerType.ImageLarge = imagesAlignment.Images[Convert.ToInt32(marker.Tag1)];
                    cbMarkerSize.SelectedItem = (int)marker.MarkerSize;
                    cbMarkerLineW.SelectedItem = (int)marker.MarkerLineWidth;
                    bColorFill.SelectedColor = marker.MarkerFillColor.ToSDColor();
                    bColorLine.SelectedColor = marker.MarkerLineColor.ToSDColor();
                    tbX.Text = marker.X.ToString();
                    tbY.Text = marker.Y.ToString();
                    GraphName = marker.GraphName;
                    tbText.Text = marker.MarkerName;
                    cbFontSize.SelectedItem = (int)marker.text.LabelFontSize;
                    cbVisibleCoord.Checked = marker.isVisibleCoord;
                    this.Text += "*";
                    //((MarkerComboBox)comboBox.CustomControl).ComboBox.SelectedIndex = ((MarkerComboBox)comboBox.CustomControl).ComboBox.Items.IndexOf(new MarkerItem() { Style = marker.MarkerShape });

                    #region --Обработка событий--
                    ggMarkerType.SelectedIndexChanged += (s, e) =>
                    {
                        if (mark != null)
                        {
                            mark.MarkerShape = (MarkerShape)(ggMarkerType.SelectedIndex + 1);
                            ggMarkerType.ImageLarge = imagesAlignment.Images[Convert.ToInt32(marker.Tag1)]; mark.Tag1 = ggMarkerType.SelectedIndex; plot.Refresh();
                        }
                    };

                    cbMarkerSize.SelectedIndexChanged += (s, e) =>
                    {
                        if (mark != null) { mark.MarkerSize = Convert.ToSingle(cbMarkerSize.SelectedItem); mark.text.LabelOffsetY = mark.MarkerSize / 2 + 12; plot.Refresh(); }
                    };

                    bColorFill.SelectedColorChanged += (s, e) =>
                    {
                        if (mark != null) { mark.MarkerFillColor = ScottPlot.Color.FromColor(bColorFill.SelectedColor); plot.Refresh(); }
                    };

                    bColorLine.SelectedColorChanged += (s, e) =>
                    {
                        if (mark != null) { mark.MarkerLineColor = ScottPlot.Color.FromColor(bColorLine.SelectedColor); plot.Refresh(); }
                    };

                    cbMarkerLineW.SelectedIndexChanged += (s, e) =>
                    {
                        if (mark != null) { mark.MarkerLineWidth = Convert.ToSingle(cbMarkerLineW.SelectedItem); plot.Refresh(); }
                    };

                    tbText.KeyDown += (s, e) =>
                    {
                        if (mark != null)
                        {
                            if (e.KeyData == Keys.Enter)
                            {
                                mark.MarkerName = tbText.Text;
                                mark.isVisibleCoord = cbVisibleCoord.Checked;
                                if (cbVisibleCoord.Checked)
                                {
                                    mark.text.LabelText = tbText.Text + String.Format("\nx:{0}\ny:{1}", mark.X, mark.Y);
                                    mark.text.Text = tbText.Text;
                                }
                                plot.Refresh();

                            }
                        }
                    };

                    cbFontSize.SelectedIndexChanged += (s, e) =>
                    {
                        if (mark != null)
                        {
                            mark.text.LabelFontSize = (int)cbFontSize.SelectedItem; plot.Refresh();
                        }
                    };

                    cbVisibleCoord.CheckedChanged += (s, e) =>
                    {
                        if (mark != null)
                        {
                            mark.isVisibleCoord = cbVisibleCoord.Checked;
                            if (cbVisibleCoord.Checked)
                            {                                
                                mark.text.LabelText = mark.text.Text + mark.text.CoordText;
                                mark.text.LabelOffsetY = mark.MarkerSize / 2 + 30;
                            }
                            else
                            {
                                mark.text.LabelText = mark.text.Text;
                                mark.text.LabelOffsetY = mark.MarkerSize / 2 + 14;
                            }
                            plot.Refresh();
                        }
                    };

                    tbX.KeyDown += (s, e) =>
                    {
                        if (mark != null)
                        {
                            if (e.KeyData == Keys.Enter)
                            {
                                double c = double.Parse(tbX.Text);

                                mark.SetPosition(c, mark.Y);
                                mark.text.LabelText = tbText.Text + String.Format("\nx:{0}\ny:{1}", c, mark.Y);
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

                    tbY.KeyDown += (s, e) =>
                    {
                        if (mark != null)
                        {
                            if (e.KeyData == Keys.Enter)
                            {
                                double c = 0;
                                string[] ss = tbY.Text.Split(' ');

                                if (ss.Length == 1)
                                    c = double.Parse(ss[0]);
                                else if (ss.Length == 2)
                                    c = double.Parse(ss[0]) + double.Parse(ss[1]) / 60;
                                else if (ss.Length == 3)
                                    c = double.Parse(ss[0]) + double.Parse(ss[1]) / 60 + double.Parse(ss[2]) / 3600;
                                else c = 0;

                                mark.SetPosition(mark.X, c);

                                tbY.Text = c.ToString();
                                mark.text.LabelText = tbText.Text + String.Format("\nx:{0}\ny:{1}", mark.X, c);
                                plot.Refresh();
                            }
                        }
                    };

                   /* tbY.TextChanged += (s, e) =>
                    {
                        if (tbY.Text.Contains("."))
                        {
                            tbY.Text = tbY.Text.Replace(".", ",");
                            tbY.SelectionStart = tbY.Text.Length;
                        }
                    };*/
                    #endregion

                }
                else
                {
                    cbMarkerSize.SelectedItem = 6;
                    cbMarkerLineW.SelectedItem = 2;
                    ggMarkerType.DropMinItemWidth = 2;
                }
            }
            catch (Exception ex) { f.iw.ErrorInformation("Маркер", "Ошибка при создании вкладки:\n" + ex.ToString(), true); }
        }

        void InitializeComponent()
        {
            try
            {
                this.Text = "Маркер";

                for (int i = 4; i < 14; i++)
                    mWidth[i - 4] = i + 1;

                for (int i = 0; i < 50; i++)
                    mWidth1[i] = i;
                cbMarkerSize.Items.AddRange(mWidth1);

                for (int i = 1; i < 10; i++)
                    mWidth[i - 1] = i + 1;

                cbMarkerLineW.Items.AddRange(mWidth);

                for (int i = 8; i < 23; i++)
                    cbFontSize.Items.Add(i);

                //cbFont.SelectedItem = "Microsoft Sans Serif";
                cbFontSize.SelectedItem = 14;


                FillImageList();
                ggMarkerType.DropButtonRanges.Add(range);

                CreateGroupMarker();

                this.Groups.AddRange(new Krypton.Ribbon.KryptonRibbonGroup[] {
                mStyle,
                mCoordinate,
                mText,
            mButtons});

                
            }
            catch (Exception ex) { f.iw.ErrorInformation("Маркер", "Ошибка при инициализации данных:\n" + ex.ToString(), true); }
        }

        void FillImageList()
        {
            imagesAlignment.Images.Add("mFilledCircle", Properties.Resources.mFilledCircle);
            imagesAlignment.Images.Add("mOpenCircle", Properties.Resources.mOpenCircle);

            imagesAlignment.Images.Add("mFilledSquare", Properties.Resources.mFilledSquare);
            imagesAlignment.Images.Add("mOpenSquare", Properties.Resources.mOpenSquare);

            imagesAlignment.Images.Add("mFilledTriangleUp", Properties.Resources.mFilledTriangleUp);
            imagesAlignment.Images.Add("mOpenTriangleUp", Properties.Resources.mOpenTriangleUp);

            imagesAlignment.Images.Add("mFilledTriangleDown", Properties.Resources.mFilledTriangleDown);
            imagesAlignment.Images.Add("mOpenTriangleDown", Properties.Resources.mOpenTriangleDown);

            imagesAlignment.Images.Add("mFilledDiamond", Properties.Resources.mFilledDiamond);
            imagesAlignment.Images.Add("mOpenDiamond", Properties.Resources.mOpenDiamond);

            imagesAlignment.Images.Add("mEks", Properties.Resources.mEks);
            imagesAlignment.Images.Add("mCross", Properties.Resources.mCross);

            imagesAlignment.Images.Add("mHorizontalBar", Properties.Resources.mHorizontalBar);
            imagesAlignment.Images.Add("mVerticalBar", Properties.Resources.mVerticalBar);
            

            imagesAlignment.Images.Add("mTriUp", Properties.Resources.mTriUp);
            imagesAlignment.Images.Add("mTriDown", Properties.Resources.mTriDown);

            imagesAlignment.Images.Add("mAsterisk", Properties.Resources.mAsterisk);
            imagesAlignment.Images.Add("mHashTag", Properties.Resources.mHashTag);

           // imagesAlignment.Images.Add("mFilledCircle", Properties.Resources.mFilledCircle1);

            ggMarkerType.ImageList = imagesAlignment;
        }

        /// <summary>
        /// ComboBox стиль маркера
        /// </summary>
        public KryptonRibbonGroupComboBox cbMarkerStyle = new KryptonRibbonGroupComboBox()
        {
            DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList,
            DropDownWidth = 100,
            DropDownHeight = 200,
            FormattingEnabled = false,
            //ItemHeight = 15,
            MinimumSize = new System.Drawing.Size(150, 0),
            Text = ""
        };

     

        /// <summary>
        /// ComboBox размер маркера
        /// </summary>
        public KryptonRibbonGroupComboBox cbMarkerSize = new KryptonRibbonGroupComboBox()
        {
            DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList,
            DropDownWidth = 50,
            FormattingEnabled = false,
            ItemHeight = 15,
            MaximumSize = new System.Drawing.Size(50, 0),
            MinimumSize = new System.Drawing.Size(50, 0),
            Text = ""            
        };

        /// <summary>
        /// ComboBox размер линии маркера
        /// </summary>
        public KryptonRibbonGroupComboBox cbMarkerLineW = new KryptonRibbonGroupComboBox()
        {
            DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList,
            DropDownWidth = 50,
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
            TextLine1 = "Контур"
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

        public KryptonRibbonGroupTextBox tbX = new KryptonRibbonGroupTextBox();
        public KryptonRibbonGroupTextBox tbY = new KryptonRibbonGroupTextBox();
        public KryptonRibbonGroupTextBox tbText = new KryptonRibbonGroupTextBox();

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

        public KryptonRibbonGroupCheckBox cbVisibleCoord = new KryptonRibbonGroupCheckBox()
        {
            TextLine1 = "Координаты"
        };

        public KryptonRibbonGroupButton bGetCoord = new KryptonRibbonGroupButton()
        {
            ImageLarge = global::Gyro2.Properties.Resources.target_48px,
            ButtonType = GroupButtonType.Check,
            TextLine1 = "Из графика"
        };


        public ImageList imagesAlignment = new ImageList();

        KryptonGalleryRange range = new KryptonGalleryRange()
        {
            ImageIndexStart = 0,
            ImageIndexEnd = 18,
            Heading = ""
        };

        public KryptonRibbonGroupGallery ggMarkerType = new KryptonRibbonGroupGallery()
        {
            MaximumSize = GroupItemSize.Small,
            MinimumSize = GroupItemSize.Small,
            DropMaxItemWidth = 1,
            LargeItemCount = 1,
            MediumItemCount = 1,
            DropButtonItemWidth = 1,
            TextLine1 = "Тип"
        };


        /// <summary>
        /// Button Принять
        /// </summary>
        public KryptonRibbonGroupButton bAccept = new KryptonRibbonGroupButton()
        {
            ImageLarge = global::Gyro2.Properties.Resources.done_96px1,
            TextLine1 = "Принять"
        };

        /// <summary>
        /// Button Отменить
        /// </summary>
        public KryptonRibbonGroupButton bCancel = new KryptonRibbonGroupButton()
        {
            ImageLarge = global::Gyro2.Properties.Resources.close_96px1,
            TextLine1 = "Закрыть"
        };

        MarkerComboBox MarkerComboBox = new MarkerComboBox()
        {
            Dock = DockStyle.Fill
        };

        public KryptonRibbonGroupCustomControl comboBox = new KryptonRibbonGroupCustomControl()
        {
            CustomControl = new MarkerComboBox()
        };
        /// <summary>
        /// Добавление элементов на вкладку
        /// </summary>
        void CreateGroupMarker()
        {
            KryptonRibbonGroupLines line = new KryptonRibbonGroupLines();
            KryptonRibbonGroupLines line1 = new KryptonRibbonGroupLines();
            KryptonRibbonGroupLines line2 = new KryptonRibbonGroupLines();
            KryptonRibbonGroupLines line3 = new KryptonRibbonGroupLines();
            KryptonRibbonGroupTriple trip = new KryptonRibbonGroupTriple();
            KryptonRibbonGroupTriple trip1 = new KryptonRibbonGroupTriple();
            KryptonRibbonGroupSeparator sep = new KryptonRibbonGroupSeparator();
            mStyle.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupContainer[] {
            ggMarkerType,
            line,
            sep,
            line1});
            mStyle.TextLine1 = "Стиль";
            mStyle.DialogBoxLauncher = false;

            line.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            //new KryptonRibbonGroupLabel() {TextLine1 = "Тип"},
            //ggMarkerType,//comboBox,//cbMarkerStyle,
            new KryptonRibbonGroupLabel() {TextLine1 = "Размер"},
            cbMarkerSize,
            new KryptonRibbonGroupLabel() {TextLine1 = "Толщина"},
            cbMarkerLineW
            });

            line1.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            bColorLine,
            bColorFill
            });

            mCoordinate.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupContainer[] {
            line2/*,
            sep,
            trip1*/});
            mCoordinate.TextLine1 = "Положение";
            mCoordinate.DialogBoxLauncher = false;

            line2.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            new KryptonRibbonGroupLabel() {TextLine1 = "Координата X"},
            tbX,
            new KryptonRibbonGroupLabel() {TextLine1 = "Координата Y"},
            tbY
            });
            /*trip1.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            ggMarkerType});*/

            mText.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupContainer[] {
            line3});
            mText.TextLine1 = "Текст";
            mText.DialogBoxLauncher = false;

            line3.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            new KryptonRibbonGroupLabel() {TextLine1 = "Наименование"},
            tbText,
            new KryptonRibbonGroupLabel() {TextLine1 = "Размер"},
            cbFontSize,
            cbVisibleCoord
            });


            mButtons.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupContainer[] {
            trip});
            mButtons.TextLine1 = " ";
            mButtons.DialogBoxLauncher = false;

            trip.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            bAccept,
            bCancel});
        }

        private void MCoordinate_DialogBoxLauncherClick(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }
    }
}

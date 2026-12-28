using Krypton.Ribbon;
using Krypton.Toolkit;
using ScottAnnotation;
using ScottPlot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gyro2.Graph
{
    class TabMinMax : KryptonRibbonTab
    {
        KryptonRibbon Ribbon;
        KryptonRibbonGroup mStyle = new KryptonRibbonGroup();
        KryptonRibbonGroup mButtons = new KryptonRibbonGroup();
        Plot plot;

        public TabMinMax(Plot _plot, IEnumerable<ScottSeries> series, IEnumerable<MarkerText> marker)
        {
            try
            {
                plot = _plot;
                InitializeComponent();

                if (marker != null)
                {
                    cbFirstMarker.DropDown += (s, e) =>
                    {
                        cbFirstMarker.DataSource = marker.Where(q => q.GraphIndex != -1 && q.SpecTag == "").ToList();
                        cbFirstMarker.DisplayMember = "MarkerName";
                    };

                    cbFirstMarker.SelectedIndexChanged += (s, e) =>
                    {
                        cbSecondMarker.DataSource = marker.Where(q => q.GraphIndex != -1 && q.GraphIndex > ((MarkerText)cbFirstMarker.SelectedItem).GraphIndex && q.SpecTag == "").ToList();
                        cbSecondMarker.DisplayMember = "MarkerName";

                        rbView.Checked = true;
                    };

                    cbSecondMarker.DropDown += (s, e) =>
                    {
                    };
                }

                KryptonContextMenuItems menu = new KryptonContextMenuItems();
                KryptonContextMenuItem item1 = new KryptonContextMenuItem("Все видимые");
                item1.Click += (s, e) =>
                 {
                     foreach (KryptonContextMenuItem t in menu.Items.Where(q => q.Tag != null))
                     {
                         t.PerformClick();
                     }
                 };


                KryptonContextMenuHeading head = new KryptonContextMenuHeading()
                {
                    Text = "Видимые графики"
                };
                menu.Items.Add(item1);
                if(series.Count() > 0)
                    menu.Items.Add(head);

                
                 List<KryptonContextMenuItem> list = new List<KryptonContextMenuItem>();
                 foreach (ScottSeries t in series)
                 {
                    KryptonContextMenuItem item = new KryptonContextMenuItem();
                    item.Text = t.LegendText;
                     item.Tag = t;

                     item.Click += (s, e) =>
                     {
                         double[] mid = new double[2];
                         int[] count = new int[2];
                         if (rbView.Checked)
                         {                             
                                 
                                 (mid, count) = t.GetMinMax(plot.Axes.Bottom.Min, plot.Axes.Bottom.Max,
                                plot.Axes.Left.Min, plot.Axes.Left.Max);
                         }

                         if (rbMarkers.Checked)
                         {
                             if (cbFirstMarker.SelectedItem != null && cbSecondMarker.SelectedItem != null)
                             {
                                 int index1 = ((MarkerText)cbFirstMarker.SelectedItem).GraphIndex;
                                 int index2 = ((MarkerText)cbSecondMarker.SelectedItem).GraphIndex;
                                 (mid, count) = t.GetMinMax(index1, index2, plot.Axes.Bottom.Min, plot.Axes.Bottom.Max,
                           plot.Axes.Left.Min, plot.Axes.Left.Max);
                             }
                         }

                         MarkerText m = new MarkerText(t._xs[count[0]], t._ys[count[0]], t);
                         m.GraphIndex = count[0];
                         m.MarkerFillColor = Colors.Blue;
                         m.MarkerSize = 12;
                         m.MarkerShape = MarkerShape.FilledTriangleDown;
                         m.MarkerName = "Min_" + t.LegendText;

                         plot.PlottableList.Add(m);

                         m = new MarkerText(t._xs[count[1]], t._ys[count[1]], t);
                         m.GraphIndex = count[1];
                         m.MarkerFillColor = Colors.Red;
                         m.MarkerSize = 12;
                         m.MarkerShape = MarkerShape.FilledTriangleUp;
                         m.MarkerName = "Max_" + t.LegendText;

                         plot.PlottableList.Add(m);

                     };
                     
                    menu.Items.Add(item);
                 }



                cMenu.Items.Add(menu);

                bShow.KryptonContextMenu = cMenu;
            }
            catch (Exception ex) { };
        }

        void InitializeComponent()
        {
            this.Text = "Минимум/Максимум";

            

            CreateGroupStyle();
            CreateGroupButton();

            this.Groups.AddRange(new Krypton.Ribbon.KryptonRibbonGroup[] {
                mStyle,
            mButtons});
        }

        public KryptonRibbonGroupRadioButton rbView = new KryptonRibbonGroupRadioButton()
        {
            TextLine1 = "Текущий вид",
            Checked = true
        };

        public KryptonRibbonGroupRadioButton rbMarkers = new KryptonRibbonGroupRadioButton()
        {
            TextLine1 = "По маркерам"
        };

        /// <summary>
        /// ComboBox первый маркер
        /// </summary>
        public KryptonRibbonGroupComboBox cbFirstMarker = new KryptonRibbonGroupComboBox()
        {
            DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList,
            DropDownWidth = 121,
            FormattingEnabled = false,
            ItemHeight = 15,
            Text = ""
        };



        /// <summary>
        /// ComboBox второй маркер
        /// </summary>
        public KryptonRibbonGroupComboBox cbSecondMarker = new KryptonRibbonGroupComboBox()
        {
            DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList,
            DropDownWidth = 121,
            FormattingEnabled = false,
            ItemHeight = 15,
            Text = ""
        };

        /// <summary>
        /// Button Принять
        /// </summary>
        public KryptonRibbonGroupButton bAccept = new KryptonRibbonGroupButton()
        {
            ImageLarge = global::Gyro2.Properties.Resources.done_96px,
            TextLine1 = "Рассчитать"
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
        /// Button Принять
        /// </summary>
        public KryptonRibbonGroupButton bShow = new KryptonRibbonGroupButton()
        {
            ImageLarge = global::Gyro2.Properties.Resources.find_clinic_96px,
            ButtonType = GroupButtonType.DropDown,
            TextLine1 = "Вывод"
        };

        public KryptonContextMenu cMenu = new KryptonContextMenu()
        {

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
            mStyle.TextLine1 = " ";
            mStyle.DialogBoxLauncher = false;

            line.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            //new KryptonRibbonGroupLabel() {TextLine1 = "Тип расчета"},
            //cbTypeCount
            rbView,
            rbMarkers
            });

            line1.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            new KryptonRibbonGroupLabel() {TextLine1 = "Маркер 1"},
            cbFirstMarker,
            new KryptonRibbonGroupLabel() {TextLine1 = "Маркер 2"},
            cbSecondMarker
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
            bShow,
            bCancel});
        }
    }
}

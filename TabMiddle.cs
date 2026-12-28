using Krypton.Ribbon;
using ScottAnnotation;
using ScottPlot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gyro2.Graph
{
    class TabMiddle : KryptonRibbonTab
    {
        KryptonRibbon Ribbon;
        KryptonRibbonGroup mStyle = new KryptonRibbonGroup();
        KryptonRibbonGroup mButtons = new KryptonRibbonGroup();
        Plot plot;

        public TabMiddle(Plot _plot, IEnumerable<MarkerText> marker)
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

                    //rbView.Checked = true;
                };

                cbSecondMarker.DropDown += (s, e) =>
                {
                    
                };

                /*cbFirstMarker.DataSource = marker.Where(q => q.GraphIndex != -1).ToList();
                cbFirstMarker.DisplayMember = "MarkerName";

                cbFirstMarker.SelectedIndexChanged += (sender, e) =>
                {
                    cbSecondMarker.DataSource = marker.Where(q => q.GraphIndex != -1 && q.GraphIndex > ((MarkerText)cbFirstMarker.SelectedItem).GraphIndex).ToList();
                    cbSecondMarker.DisplayMember = "MarkerName";
                };*/
            }
        }

        void InitializeComponent()
        {
            this.Text = "Среднее значение";

            cbTypeCount.Items.Add("Текущий вид");
            cbTypeCount.Items.Add("По маркерам");

            cbTypeCount.SelectedIndex = 0;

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
        /// ComboBox способ расчета
        /// </summary>
        public KryptonRibbonGroupComboBox cbTypeCount = new KryptonRibbonGroupComboBox()
        {
            DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList,
            DropDownWidth = 121,
            FormattingEnabled = false,
            ItemHeight = 15,
            Text = ""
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
            bCancel});
        }

    }
}

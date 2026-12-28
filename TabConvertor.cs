using Gyro2.GraphViewer;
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
    class TabConvertor : KryptonRibbonTab
    {
        KryptonRibbon Ribbon;
        KryptonRibbonGroup mStyle = new KryptonRibbonGroup();
        KryptonRibbonGroup mButtons = new KryptonRibbonGroup();
        Plot plot;
        MainGraph f;

        string[] speedParam = new string[4] { "Метр в секунду", "Километр в час", "Узлы", "Миль в час" },
            tempParam = new string[3] { "Градусы Цельсия", "Градусы Фаренгейта", "Градусы Кельвина" },
            distParam = new string[3] { "Метр", "Километр", "Морская миля" },
            angleParam = new string[2] { "Градус", "Радиан" },
            specParam = new string[2] { "Широта", "Долгота" };



        public TabConvertor(MainGraph _f,Plot _plot, IEnumerable<ScottSeries> series)
        {
            f = _f;
            plot = _plot;

            InitializeComponent();

            foreach (ScottSeries t in series)
            {
                cbGraph.Items.Add(t);
            }
            cbGraph.DisplayMember = "LegendText";

            cbGraph.SelectedIndexChanged += (s, e) =>
            {
                KryptonRibbonGroupComboBox ser = s as KryptonRibbonGroupComboBox;

                lCurrUnit.TextLine1 = ((ScottSeries)ser.SelectedItem).Unit;

                cbUnit.Items.Clear();

                switch (((ScottSeries)ser.SelectedItem).Unit)
                {
                    case "м/с":
                        cbUnit.Items.Add(f.Units["км/ч"]);
                        break;
                    case "км/ч":
                        cbUnit.Items.Add(f.Units["м/с"]);
                        break;
                    case "м":
                        cbUnit.Items.Add(f.Units["км"]);
                        break;
                    case "км":
                        cbUnit.Items.Add(f.Units["м"]);
                        break;
                    case "⁰":
                        cbUnit.Items.Add(f.Units["км"]);
                        cbUnit.Items.Add(f.Units["м"]);
                        cbUnit.Items.Add(f.Units["рад"]);
                        break;
                    case "рад":
                        cbUnit.Items.Add(f.Units["⁰"]);
                        break;
                    case "рад/с":
                        cbUnit.Items.Add(f.Units["⁰/с"]);
                        break;
                    case "⁰/с":
                        cbUnit.Items.Add(f.Units["рад/с"]);
                        break;
                }
            };
        }


        void InitializeComponent()
        {
            this.Text = "Конвертер";

            CreateGroupStyle();
            CreateGroupButton();

            this.Groups.AddRange(new Krypton.Ribbon.KryptonRibbonGroup[] {
                mStyle,
            mButtons});
        }

        /// <summary>
        /// ComboBox список графиков
        /// </summary>
        public KryptonRibbonGroupComboBox cbGraph = new KryptonRibbonGroupComboBox()
        {
            DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList,
            DropDownWidth = 150,
            FormattingEnabled = false,
            ItemHeight = 15,
            Text = ""
        };

        /// <summary>
        /// ComboBox единица в которую необходимо преобразовать
        /// </summary>
        public KryptonRibbonGroupComboBox cbUnit = new KryptonRibbonGroupComboBox()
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

        public KryptonRibbonGroupLabel lCurrUnit = new KryptonRibbonGroupLabel()
        {
            TextLine1 = ""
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
            new KryptonRibbonGroupLabel() {TextLine1 = "График"},
            cbGraph,
            lCurrUnit
            });

            line1.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            new KryptonRibbonGroupLabel() {TextLine1 = "Единица измерения"},
            cbUnit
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

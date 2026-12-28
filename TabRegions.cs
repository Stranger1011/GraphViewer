using Gyro2.GraphViewer;
using Krypton.Ribbon;
using ScottPlot;
using ScottPlot.MultiplotLayouts;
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
    class TabRegions : KryptonRibbonTab
    {
        KryptonRibbon Ribbon;
        KryptonRibbonGroup mStyle = new KryptonRibbonGroup();
        KryptonRibbonGroup mBorder = new KryptonRibbonGroup();
        KryptonRibbonGroup mClose = new KryptonRibbonGroup();
        KryptonRibbonGroup mButtons = new KryptonRibbonGroup();
        FormsPlot plot;
        MainGraph f;

        public TabRegions(MainGraph _f, FormsPlot _plot)
        {
            plot = _plot;
            f = _f;
            InitializeComponent();
        }

        void InitializeComponent()
        {
            try
            {
                this.Text = "Области";

                cbRegions.Items.Clear();
                foreach (var t in f.regions)
                {
                    cbRegions.Items.Add(t.Value);
                    cbRegions.DisplayMember = "Name";
                }


                #region --Обработка событий--

                /*cbRegions.DataSourceChanged += (s, e) =>
                {
                    cbRegions.DataSource = new BindingSource(f.regions, null);

                    cbRegions.DisplayMember = "Key";
                    cbRegions.ValueMember = "Value";

                };*/

                cbRegions.DropDown += (s, e) =>
                {
                    /*cbRegions.BindingContext = new BindingContext();
                     cbRegions.DataSource = new BindingSource(f.regions, null);
                     cbRegions.DisplayMember = "Key";
                     cbRegions.ValueMember = "Value";
                     cbRegions.SelectedIndex = -1;*/

                };

                cbRegions.SelectedValueChanged += (s, e) =>
                {
                    if (cbRegions.SelectedItem != null)
                    {
                        Area ar = (Area)cbRegions.SelectedItem;
                        f.ActualPlot.Axes.Bottom.Min = ar.Xmin;
                        f.ActualPlot.Axes.Bottom.Max = ar.Xmax;
                        f.ActualPlot.Axes.Left.Min = ar.Ymin;
                        f.ActualPlot.Axes.Left.Max = ar.Ymax;
                        plot.Refresh();
                    }
                };

                #endregion

                CreateGroupStyle();
                CreateGroupNewRegion();
                CreateGroupButtonClose();

                this.Groups.AddRange(new Krypton.Ribbon.KryptonRibbonGroup[] {
                mStyle,
            mButtons,
            mClose});
            }
            catch (Exception ex) { f.iw.ErrorInformation("Области", "Ошибка при инициализации данных:\n" + ex.ToString(), true); }
        }

        /// <summary>
        /// Button Принять
        /// </summary>
        public KryptonRibbonGroupButton bAddField = new KryptonRibbonGroupButton()
        {
            ImageLarge = global::Gyro2.Properties.Resources.add_96px,
            TextLine1 = "Добавить",
            TextLine2 = "область"
        };

        /// <summary>
        /// Button Отменить
        /// </summary>
        public KryptonRibbonGroupButton bDelField = new KryptonRibbonGroupButton()
        {
            ImageLarge = global::Gyro2.Properties.Resources.delete_96px,
            TextLine1 = "Удалить",
            TextLine2 = "область"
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
        /// ComboBox Ориентация
        /// </summary>
        public KryptonRibbonGroupComboBox cbRegions = new KryptonRibbonGroupComboBox()
        {
            DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList,
            DropDownWidth = 121,
            FormattingEnabled = false,
            ItemHeight = 15,
            Text = ""
        };

        /// <summary>
        /// TextBox текст
        /// </summary>
        public KryptonRibbonGroupTextBox tbName = new KryptonRibbonGroupTextBox()
        {
            Text = ""
        };

        /// <summary>
        /// TextBox текст
        /// </summary>
        public KryptonRibbonGroupTextBox tbXmin = new KryptonRibbonGroupTextBox()
        {
            Text = "",
            ReadOnly = true
        };

        /// <summary>
        /// TextBox текст
        /// </summary>
        public KryptonRibbonGroupTextBox tbYmin = new KryptonRibbonGroupTextBox()
        {
            Text = "",
            ReadOnly = true
        };

        /// <summary>
        /// TextBox текст
        /// </summary>
        public KryptonRibbonGroupTextBox tbXmax = new KryptonRibbonGroupTextBox()
        {
            Text = "",
            ReadOnly = true
        };

        /// <summary>
        /// TextBox текст
        /// </summary>
        public KryptonRibbonGroupTextBox tbYmax = new KryptonRibbonGroupTextBox()
        {
            Text = "",
            ReadOnly = true
        };

        /// <summary>
        /// Добавление элементов. Раздел "Стиль"
        /// </summary>
        void CreateGroupStyle()
        {
            KryptonRibbonGroupTriple trip = new KryptonRibbonGroupTriple();
            KryptonRibbonGroupLines line1 = new KryptonRibbonGroupLines();
            KryptonRibbonGroupSeparator sep = new KryptonRibbonGroupSeparator();
            KryptonRibbonGroupSeparator sep1 = new KryptonRibbonGroupSeparator();
            KryptonRibbonGroupLines line2 = new KryptonRibbonGroupLines();
            mStyle.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupContainer[] {
            line1,
            sep,
            trip
            });
            mStyle.TextLine1 = "Отображение";
            mStyle.DialogBoxLauncher = false;

            line1.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            new KryptonRibbonGroupLabel() {TextLine1 = "Наименование области"},
            cbRegions            
            });

            trip.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            bDelField});
        }

        /// <summary>
        /// Добавление элементов. Раздел "Кнопок"
        /// </summary>
        void CreateGroupNewRegion()
        {
            KryptonRibbonGroupTriple trip = new KryptonRibbonGroupTriple();
            KryptonRibbonGroupLines line1 = new KryptonRibbonGroupLines();
            KryptonRibbonGroupSeparator sep = new KryptonRibbonGroupSeparator();
            KryptonRibbonGroupSeparator sep1 = new KryptonRibbonGroupSeparator();
            KryptonRibbonGroupLines line2 = new KryptonRibbonGroupLines();

            mButtons.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupContainer[] {
            line1,
            sep,
            line2,
            sep1,
            trip});
            mButtons.TextLine1 = "Добавление";
            mButtons.DialogBoxLauncher = false;

            line1.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            new KryptonRibbonGroupLabel() {TextLine1 = "Наименование"},
            tbName          
            });

            line2.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            new KryptonRibbonGroupLabel() {TextLine1 = "X"},
            tbXmin,
            tbXmax,
            new KryptonRibbonGroupLabel() {TextLine1 = "Y"},
            tbYmin,
            tbYmax
            });

            trip.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            bAddField});
        }
        /// <summary>
        /// Добавление элементов. Раздел "Кнопок"
        /// </summary>
        void CreateGroupButtonClose()
        {
            KryptonRibbonGroupTriple trip = new KryptonRibbonGroupTriple();

            mClose.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupContainer[] {
            trip});
            mClose.TextLine1 = " ";
            mClose.DialogBoxLauncher = false;

            trip.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            bCancel});
        }
    }


    public class Area
    {
        /// <summary>
        /// Индекс выбранного поля
        /// </summary>
        public int fieldIndex { get; set; }
        /// <summary>
        /// Наименование региона
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// Левая граница по X
        /// </summary>
        public double Xmin { get; set; }
        /// <summary>
        /// Правая граница по X
        /// </summary>
        public double Xmax { get; set; }
        /// <summary>
        /// Нижняя граница по Y
        /// </summary>
        public double Ymin { get; set; }
        /// <summary>
        /// Верхняя граница по Y
        /// </summary>
        public double Ymax { get; set; }
    }

    

}

using Krypton.Ribbon;
using Krypton.Toolkit;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gyro2.Graph
{
    class TabSeries : KryptonRibbonTab
    {
        KryptonRibbon Ribbon;
        KryptonRibbonGroup grSeries = new KryptonRibbonGroup();
        KryptonRibbonGroup grGeneral = new KryptonRibbonGroup();
        KryptonRibbonGroup grStyle = new KryptonRibbonGroup();
        KryptonRibbonGroup grAxes = new KryptonRibbonGroup();
        KryptonRibbonGroup grButtons = new KryptonRibbonGroup();
        PlotManager Plot;
        KryptonCheckedListBox List;

        private int MaxThickness = 5;

        

        public TabSeries(PlotManager plot)
        {
            Plot = plot;

            InitializeComponent();



            /*bColor.SelectedColor = Series.GetColorLine();
            tbName.Text = Series.GetTitle();*/
        }

        public TabSeries(KryptonRibbon rib, PlotManager plot, KryptonCheckedListBox list)
        {
            Plot = plot;
            Ribbon = rib;
            List = list;
            
            InitializeComponent();


            /*bColor.SelectedColor = Series.GetColorLine();
            tbName.Text = Series.GetTitle();*/
        }

        void InitializeComponent()
        {
            this.Text = "Работа с графиками";
            CreateGroupSeries();
            CreateGroupGeneral();
            CreateGroupStyle();
            CreateGroupAxes();
            CreateGroupButtons();

            this.Groups.AddRange(new Krypton.Ribbon.KryptonRibbonGroup[] {
                grSeries,
                grGeneral,
                grStyle,
                grAxes,
                grButtons});


        }

        #region --Группа 1 Выбор графиков--
        public KryptonRibbonGroupComboBox cbSeries = new KryptonRibbonGroupComboBox()
        {
            DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList,
            DropDownWidth = 180,
            FormattingEnabled = false,
            ItemHeight = 20,
            Text = "",
            SelectedValue = null
        };

        /// <summary>
        /// Создание группы сыбора графиков
        /// </summary>
        void CreateGroupSeries()
        {
            KryptonRibbonGroupLines line = new KryptonRibbonGroupLines();
            grSeries.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupContainer[] {
            line});
            grSeries.TextLine1 = "График";

            line.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            new KryptonRibbonGroupLabel() {TextLine1 = "Выбор графика"},
            cbSeries
            });

            //cbSeries.Items.AddRange(Plot.Series.Keys.ToArray());
            //cbSeries.SelectedIndexChanged += cbSeries_SelectedIndexChanged;
            cbSeries.SelectedValueChanged += cbSeries_SelectedValueChanged;
            UpdateSeriesBox();

        }

        void cbSeries_SelectedValueChanged(object sender, EventArgs e)
        {
            if (cbSeries.SelectedItem != null)
            {
                CustomSeries series = (CustomSeries)cbSeries.SelectedItem;

                if (series != null)
                {
                    tbName.Text = series.GetTitle();
                    //tbKey.Text = series.GetTag();
                    cbUnits.SelectedValue = Plot.Units[series.Unit];

                    bColor.SelectedColor = series.GetColorLine();
                    cbStyle.SelectedValue = series.GetLineStyle();//lineStyle[series.GetLineStyle()];
                    cbThickness.SelectedItem = series.GetThickness();

                    cbAxeX.SelectedValue = Plot.Axes[series.GetAxisX().Key];
                    cbAxeY.SelectedValue = Plot.Axes[series.GetAxisY().Key];
                }
            }
        }

        private void UpdateSeriesBox()
        {
            cbSeries.DataSource = null;
            cbSeries.DataSource = Plot.Series;
            cbSeries.DisplayMember = "Title";
            // cbSeries.SelectedItem = Plot.Series[Plot.GetSeriesIndex(Plot.Series[0])];
        }

        /*void cbSeries_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbSeries.SelectedItem != null)
            {
                CustomSeries series = (CustomSeries)cbSeries.SelectedItem;

                if (series != null)
                {
                    tbName.Text = series.GetTitle();
                    tbKey.Text = series.GetTag();

                    bColor.SelectedColor = series.GetColorLine();
                    cbStyle.SelectedValue = series.GetLineStyle();//lineStyle[series.GetLineStyle()];
                }
            }
        }*/

        public KryptonRibbonGroupComboBox ComboBoxSeries() { return cbSeries; }
        #endregion

        #region --Группа 2 Основной--
        KryptonRibbonGroupTextBox tbName = new KryptonRibbonGroupTextBox();
        // KryptonRibbonGroupTextBox tbKey = new KryptonRibbonGroupTextBox();
        KryptonRibbonGroupComboBox cbUnits = new KryptonRibbonGroupComboBox()
        {
            DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList,
            DropDownWidth = 180,
            FormattingEnabled = false,
            ItemHeight = 15            
        };

        /// <summary>
        /// Создание группы основной
        /// </summary>
        void CreateGroupGeneral()
        {
            KryptonRibbonGroupLines line = new KryptonRibbonGroupLines();
            KryptonRibbonGroupLines line1 = new KryptonRibbonGroupLines();

            grGeneral.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupContainer[] {
            line/*,
            new KryptonRibbonGroupSeparator()/*,
            line1*/});

            grGeneral.TextLine1 = "Основное";

            tbName.TextBox.Name = "tbSeriesName";
            //tbName.Text = Series.GetTitle();
            //tbKey.TextBox.Name = "tbSeriesKey";

            line.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            new KryptonRibbonGroupLabel() { TextLine1 = "Наименование", ImageSmall = Properties.Resources.tag_window_32px},
            tbName,
            new KryptonRibbonGroupLabel() { TextLine1 = "Размерность"},
            cbUnits,
          });

            UpdateUnitBox();


           
        }

        private void UpdateUnitBox()
        {
            cbUnits.DataSource = Plot.Units.ToList();
            cbUnits.DisplayMember = "Value";
            cbUnits.ValueMember = "Key";
        }

        public KryptonRibbonGroupTextBox TextBoxName() { return tbName; }
        // public KryptonRibbonGroupTextBox TextBoxKey() { return tbKey; }
        public KryptonRibbonGroupComboBox ComboBoxUnits() { return cbUnits; }
        #endregion

        #region --Группа 3 Стиль--
        KryptonRibbonGroupComboBox cbStyle = new KryptonRibbonGroupComboBox()
        {
            DropDownWidth = 180,
            FormattingEnabled = false,
            ItemHeight = 15,
            Text = "kryptonRibbonGroupComboBox4"
        };
        KryptonRibbonGroupColorButton bColor = new KryptonRibbonGroupColorButton()
        {
            RecentColors = new System.Drawing.Color[0],
            TextLine1 = "Цвет линии"
        };
        KryptonRibbonGroupComboBox cbThickness = new KryptonRibbonGroupComboBox()
        {
            DropDownWidth = 180,
            FormattingEnabled = false,
            ItemHeight = 15,
            Text = "kryptonRibbonGroupComboBox4"
        };
        /// <summary>
        /// Создание группы стиля
        /// </summary>
        void CreateGroupStyle()
        {
            KryptonRibbonGroupLines line = new KryptonRibbonGroupLines();
            grStyle.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupContainer[] {
            line});
            grStyle.TextLine1 = "Стиль";

            line.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            new KryptonRibbonGroupLabel() { TextLine1 = "Тип линии"},
            cbStyle,
            bColor,
            new KryptonRibbonGroupLabel() { TextLine1 = "Толщина", ImageSmall = Properties.Resources.line_width_32px},
            cbThickness});

            for (int i = 1; i <= MaxThickness; i++)
                cbThickness.Items.Add((double)i);

            cbStyle.DataSource = new BindingSource(Plot.lineStyle, null);
            cbStyle.DisplayMember = "Value";
            cbStyle.ValueMember = "Key";


        }
        public KryptonRibbonGroupComboBox ComboBoxStyle() { return cbStyle; }
        public KryptonRibbonGroupColorButton SeriesColorButton() { return bColor; }
        public KryptonRibbonGroupComboBox ComboBoxThickness() { return cbThickness; }
        #endregion

        #region --Группа 4 Привязка осей--
        KryptonRibbonGroupComboBox cbAxeX = new KryptonRibbonGroupComboBox()
        {
            DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList,
            DropDownWidth = 180,
            FormattingEnabled = false,
            ItemHeight = 15,
            Text = ""
        };

        KryptonRibbonGroupComboBox cbAxeY = new KryptonRibbonGroupComboBox()
        {
            DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList,
            DropDownWidth = 180,
            FormattingEnabled = false,
            ItemHeight = 15,
            Text = ""
        };

        /// <summary>
        /// Создание группы осей
        /// </summary>
        void CreateGroupAxes()
        {
            KryptonRibbonGroupLines line = new KryptonRibbonGroupLines();
            grAxes.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupContainer[] {
            line});
            grAxes.TextLine1 = "Привязка осей";
            // 
            // kryptonRibbonGroupLines15
            // 
            line.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            new KryptonRibbonGroupLabel() { TextLine1 = " ", ImageSmall = Properties.Resources.x_32px},
            cbAxeX,
            new KryptonRibbonGroupLabel() { TextLine1 = " ", ImageSmall = Properties.Resources.y_32px},
            cbAxeY});

            //Заполнение данными
            List<CustomAxes> ax = Plot.Axes.Values.Where(q => q.GetPosition() == OxyPlot.Axes.AxisPosition.Bottom || q.GetPosition() == OxyPlot.Axes.AxisPosition.Top).ToList();
            
            cbAxeX.DataSource = new BindingSource(Plot.Axes, null);
            cbAxeX.DisplayMember = "Key";
            cbAxeX.ValueMember = "Value";            

            cbAxeY.DataSource = new BindingSource(Plot.Axes, null);
            cbAxeY.DisplayMember = "Key";
            cbAxeY.ValueMember = "Value";

        }
        public KryptonRibbonGroupComboBox ComboBoxAxeX() { return cbAxeX; }
        public KryptonRibbonGroupComboBox ComboBoxAxeY() { return cbAxeY; }
        #endregion

        #region --Группа 5 Кнопки--

        KryptonRibbonGroupButton bSeriesAccept = new KryptonRibbonGroupButton()
        {
            TextLine1 = "Принять",
            ImageLarge = Properties.Resources.done_96px
        };

        KryptonRibbonGroupButton bSeriesCancel = new KryptonRibbonGroupButton()
        {
            TextLine1 = "Отмена",
            ImageLarge = Properties.Resources.close_96px
        };

        /// <summary>
        /// Создание группы кнопок
        /// </summary>
        void CreateGroupButtons()
        {
            KryptonRibbonGroupTriple trip = new KryptonRibbonGroupTriple();

            bSeriesAccept.Click += bSeriesAccept_Click;
            bSeriesCancel.Click += bSeriesCancel_Click;
            grButtons.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupContainer[] {
            trip});
            grButtons.TextLine1 = " ";

            trip.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            this.bSeriesAccept,
            this.bSeriesCancel});
        }

        void bSeriesCancel_Click(object sender, EventArgs e)
        {
            Ribbon.SelectedTab = Ribbon.RibbonTabs["Графики"];
            Ribbon.RibbonTabs.Remove(this);
        }

        void bSeriesAccept_Click(object sender, EventArgs e)
        {
            try
            {
                string err = "", res = "";
                CustomSeries ser = (CustomSeries)cbSeries.SelectedItem;//new CustomSeries(tbName.Text);
                if ((CustomAxes)cbAxeX.SelectedValue != null)
                {
                    ser.SetTitle(tbName.Text);
                    ser.SetTag(tbName.Text);
                    ser.SetLineStyle((LineStyle)cbStyle.SelectedValue);
                    ser.SetThickness(Convert.ToDouble(cbThickness.Text));
                    ser.SetColorLine(bColor.SelectedColor);
                    ser.SetAxis((Axis)((CustomAxes)cbAxeX.SelectedValue)._axis, (Axis)((CustomAxes)cbAxeY.SelectedValue)._axis);
                    ser.Unit = cbUnits.SelectedValue.ToString();
                    //ser.SetPoints(((CustomSeries)cbSeries.SelectedItem).GetPoints());
                }

                if (((CustomAxes)cbAxeX.SelectedValue).GetPosition() != AxisPosition.Bottom && ((CustomAxes)cbAxeX.SelectedValue).GetPosition() != AxisPosition.Top)
                {
                    err += "- Выбранная ось X не соответсвует расположению\n";
                    res += "- Убедитесь что выбранная ось X находится в положении снизу или сверху\n";
                }

                if (((CustomAxes)cbAxeY.SelectedValue).GetPosition() != AxisPosition.Left && ((CustomAxes)cbAxeY.SelectedValue).GetPosition() != AxisPosition.Right)
                {
                    err += "- Выбранная ось Y не соответсвует расположению\n";
                    res += "- Убедитесь что выбранная ось Y находится в положении слева или справа\n";
                }

                if (err == string.Empty)
                {

                    Plot.Model.Series[Plot.GetSeriesIndex((CustomSeries)cbSeries.SelectedItem)] = ser.GetSeries();
                    Plot.Series[Plot.GetSeriesIndex((CustomSeries)cbSeries.SelectedItem)] = ser;
                    Plot.RefreshPlot();
                    //List.Invalidate(true);
                    // Plot.Series.Remove((CustomSeries)cbSeries.SelectedItem);
                    // Plot.Model.Series.Remove(((CustomSeries)cbSeries.SelectedItem).GetSeries());

                    // Plot.Series.Add(ser);

                    // UpdateSeriesBox();
                    Ribbon.SelectedTab = Ribbon.RibbonTabs["Графики"];
                    Ribbon.RibbonTabs.Remove(this);
                }
                else
                {
                    KryptonMessageBox.Show(String.Format("Ошибки при изменении параметров графика:\n" +
                        "{0}\nРекомендуемое решение:\n{1}", err, res), "Ошибка");
                }
            }
            catch (Exception ex)
            {
                KryptonMessageBox.Show("Ошибка при изменении параметров графика: " + ex.ToString());
            }



            /*Series.SetTitle(tbName.Text);
            Series.SetColorLine(bColor.SelectedColor);*/

        }

        public KryptonRibbonGroupButton ButtonAccept() { return bSeriesAccept; }
        public KryptonRibbonGroupButton ButtonCancel() { return bSeriesCancel; }

        #endregion

    }
}

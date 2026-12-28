using Krypton.Ribbon;
using Krypton.Toolkit;
using ScottAnnotation;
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
    class TabSignal : KryptonRibbonTab
    {
        KryptonRibbon Ribbon;
        KryptonRibbonGroup mStyle = new KryptonRibbonGroup();
        KryptonRibbonGroup grAxes = new KryptonRibbonGroup();
        KryptonRibbonGroup grOff = new KryptonRibbonGroup();
        KryptonRibbonGroup grUnit = new KryptonRibbonGroup();
        KryptonRibbonGroup grMarker = new KryptonRibbonGroup();
        KryptonRibbonGroup mButtons = new KryptonRibbonGroup();
        FormsPlot plot;

        object[] mSize = { 1, 2, 3, 4, 5, 6, 7 };

        public TabSignal(FormsPlot _plot)
        {
            plot = _plot;

            InitializeComponent();


            
        }

        public TabSignal(FormsPlot _plot, ScottSeries signal, KryptonTreeView tree)
        {
            plot = _plot;
            InitializeComponent();

            if (signal != null)
            {
                bAccept.Visible = false;
                cbLinePattern.SelectedItem = signal.LinePattern.Name;
                cbLineWidth.SelectedItem = (int)signal.LineWidth;
                bColorLine.SelectedColor = signal.LineColor.ToSDColor();
                tbText.Text = signal.LegendText;
                tbOffX.Text = signal.Data.XOffset.ToString();
                tbOffY.Text = signal.Data.YOffset.ToString();
                cbUnitX.SelectedItem = signal.UnitX;
                cbUnitY.Text = signal.Unit;

                if (signal.MarkerSize > 0)
                {
                    cbIsMarker.Checked = true;
                    cbIsLine.Enabled = true;
                }
                if ((int)signal.LineWidth == 0)
                    cbIsLine.Checked = true;

                this.Text += "*";

                #region --Обработка событий--

                cbLinePattern.SelectedIndexChanged += (s, e) =>
                {
                    switch (cbLinePattern.SelectedItem.ToString())
                    {
                        case "Solid":
                            signal.LinePattern = LinePattern.Solid;
                            break;

                        case "Dashed":
                            signal.LinePattern = LinePattern.Dashed;
                            break;

                        case "Dotted":
                            signal.LinePattern = LinePattern.Dotted;
                            break;

                        case "DenselyDashed":
                            signal.LinePattern = LinePattern.DenselyDashed;
                            break;
                    }
                    plot.Refresh();
                };

                cbLineWidth.SelectedIndexChanged += (s, e) =>
                {
                    if (!cbIsLine.Checked)
                    {
                        signal.LineWidth = Convert.ToSingle(cbLineWidth.SelectedItem);
                        signal.Width = signal.LineWidth;
                        plot.Refresh();
                    }
                    else
                    {
                        signal.Width = Convert.ToSingle(cbLineWidth.SelectedItem);
                    }
                };

                bColorLine.SelectedColorChanged += (s, e) =>
                {
                    signal.LineColor = ScottPlot.Color.FromColor(bColorLine.SelectedColor);
                    signal.MarkerFillColor = signal.LineColor;
                    if (Properties.Settings.Default.VisibleInfoBar.Split(';')[0] == "1") tree.SelectedNode.ForeColor = signal.LineColor.ToSDColor();
                    plot.Refresh();
                };

                tbText.KeyDown += (s, e) =>
                {
                    if (e.KeyData == Keys.Enter)
                    {
                        TreeNode node = new TreeNode(tbText.Text);
                        bool err = false;
                        foreach (TreeNode t in tree.Nodes)
                            if (t.Nodes.Find(tbText.Text, true).Length == 0)
                            {
                                err = false;
                            }
                            else //if(t.Nodes.Find(tab.tbText.Text, true).First() != null)
                            {
                                if (t.Nodes.Find(tbText.Text, true).First() != tree.SelectedNode)
                                {
                                    MessageBox.Show("Параметр с таким именем уже существует", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    err = true;
                                    break;
                                }
                                else
                                    err = false;
                            }
                        //if(TreeData.Nodes.Find(tab.tbText.Text, true).FirstOrDefault() != node)// TreeData.SelectedNode)
                        if (!err)
                        {
                            signal.LegendText = tbText.Text;
                            signal.TreePath = tree.SelectedNode.FullPath;
                            //MainMenu.RibbonTabs.Remove(tab);
                            //PlotList.Items[selectedSignal] = signal.LegendText;

                            tree.SelectedNode.Text = signal.LegendText;
                            tree.SelectedNode.Name = signal.LegendText;
                            signal.TreePath = tree.SelectedNode.FullPath;
                            plot.Refresh();
                        }
                    }
                };

                tbOffX.KeyDown += (s, e) =>
                {
                    if (e.KeyData == Keys.Enter)
                    {
                        try
                        {
                            signal.Data.XOffset = double.Parse(tbOffX.Text, System.Globalization.NumberStyles.Any); plot.Refresh();
                        }
                        catch (Exception ex) { }
                    }
                };

                tbOffY.KeyDown += (s, e) =>
                {
                    if (e.KeyData == Keys.Enter)
                    {
                        try
                        {
                            signal.Data.YOffset = double.Parse(tbOffY.Text, System.Globalization.NumberStyles.Any); plot.Refresh();
                        }
                        catch (Exception ex) { }
                    }
                };

                cbUnitX.SelectedIndexChanged += (s, e) =>
                {
                    signal.ChangeUnitX(cbUnitX.SelectedItem.ToString()); plot.Refresh();
                };

                cbIsMarker.CheckedChanged += (s, e) =>
                {
                    if (cbIsMarker.Checked)
                    {
                        signal.MarkerSize = 6;
                        signal.MarkerShape = MarkerShape.FilledTriangleUp;
                        signal.MarkerFillColor = signal.LineColor;
                    }
                    else
                    {
                        signal.MarkerSize = 0;
                        cbIsLine.Checked = false;                        
                    }

                    cbIsLine.Enabled = cbIsMarker.Checked;
                    plot.Refresh();
                };

                cbIsLine.CheckedChanged += (s, e) =>
                {
                    if (cbIsLine.Checked)
                    {
                        signal.LineWidth = 0;
                    }
                    else
                    {
                        signal.LineWidth = signal.Width;
                    }
                    plot.Refresh();
                };

                #endregion
            }
        }

        void InitializeComponent()
        {
            this.Text = "График";

            for (int i = 1; i < 6; i++)
                cbLineWidth.Items.Add(i);

            cbUnitX.Items.AddRange(new string[] { "Секунды", "Минуты", "Часы"});

            LinePattern[] pat = LinePattern.GetAllPatterns();
            for (int i = 0; i < pat.Length; i++)
                cbLinePattern.Items.Add(pat[i].Name);

            cbIsMarker.Checked = false;
            cbIsLine.Checked = false;
            cbIsLine.Enabled = false;

            CreateGroupStyle();
            CreateGroupOffset();
            CreateGroupUnits();
            CreateGroupMarker();
            CreateGroupButton();


            this.Groups.AddRange(new Krypton.Ribbon.KryptonRibbonGroup[] {
                mStyle,
                grOff,
                grUnit,
                grMarker,
            mButtons});
        }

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

        /// <summary>
        /// TextBox текст
        /// </summary>
        public KryptonRibbonGroupTextBox tbText = new KryptonRibbonGroupTextBox()
        {
            Text = "$Координата"
        };

        /// <summary>
        /// TextBox текст
        /// </summary>
        public KryptonRibbonGroupTextBox tbOffX = new KryptonRibbonGroupTextBox()
        {
            Text = "0"
        };

        /// <summary>
        /// TextBox текст
        /// </summary>
        public KryptonRibbonGroupTextBox tbOffY = new KryptonRibbonGroupTextBox()
        {
            Text = "0"
        };

        /// <summary>
        /// Размерность параметра по оси X
        /// </summary>
        public KryptonRibbonGroupComboBox cbUnitX = new KryptonRibbonGroupComboBox()
        {
            DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList,
            DropDownWidth = 121,
            FormattingEnabled = false,
            ItemHeight = 15,
           /* MaximumSize = new System.Drawing.Size(50, 0),
            MinimumSize = new System.Drawing.Size(50, 0),*/
            Text = ""
        };

        /// <summary>
        /// Размерность параметра по оси Y
        /// </summary>
        public KryptonRibbonGroupComboBox cbUnitY = new KryptonRibbonGroupComboBox()
        {
            DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList,
            DropDownWidth = 121,
            FormattingEnabled = false,
            ItemHeight = 15,
           /* MaximumSize = new System.Drawing.Size(50, 0),
            MinimumSize = new System.Drawing.Size(50, 0),*/
            Text = ""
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
            ImageLarge = global::Gyro2.Properties.Resources.delete_32px,
            TextLine1 = "Удалить"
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
            mStyle.TextLine1 = "Стиль";
            mStyle.DialogBoxLauncher = false;

            line.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            new KryptonRibbonGroupLabel() {TextLine1 = "Стиль"},
            cbLinePattern,
            new KryptonRibbonGroupLabel() {TextLine1 = "Толщина"},
            cbLineWidth,
            bColorLine
            });

            line1.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            new KryptonRibbonGroupLabel() {TextLine1 = "Наименование"},
            tbText
            });


        }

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

        KryptonRibbonGroupCheckBox cbIsMarker = new KryptonRibbonGroupCheckBox()
        {
            TextLine1 = "Показать точки"
        };

        KryptonRibbonGroupCheckBox cbIsLine = new KryptonRibbonGroupCheckBox()
        {
            TextLine1 = "Скрыть линию"
        };

    void CreateGroupOffset()
        {
            KryptonRibbonGroupLines line = new KryptonRibbonGroupLines();
            grOff.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupContainer[] {
            line});
            grOff.TextLine1 = "Смещение";
            grOff.DialogBoxLauncher = false;
            // 
            line.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            new KryptonRibbonGroupLabel() { TextLine1 = " ", ImageSmall = Properties.Resources.x_32px},
            tbOffX,
            new KryptonRibbonGroupLabel() { TextLine1 = " ", ImageSmall = Properties.Resources.y_32px},
            tbOffY});
        }

        void CreateGroupUnits()
        {
            KryptonRibbonGroupLines line = new KryptonRibbonGroupLines();
            grUnit.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupContainer[] {
            line});
            grUnit.TextLine1 = "Размерность";
            grUnit.DialogBoxLauncher = false;
            // 
            line.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            new KryptonRibbonGroupLabel() { TextLine1 = " ", ImageSmall = Properties.Resources.x_32px},
            cbUnitX,
            new KryptonRibbonGroupLabel() { TextLine1 = " ", ImageSmall = Properties.Resources.y_32px},
            cbUnitY});
        }

        void CreateGroupMarker()
        {
            KryptonRibbonGroupLines line = new KryptonRibbonGroupLines();
            grMarker.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupContainer[] {
            line});
            grMarker.TextLine1 = "Точки";
            grMarker.DialogBoxLauncher = false;
            // 
            line.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
           // new KryptonRibbonGroupLabel() { TextLine1 = " ", ImageSmall = Properties.Resources.x_32px},
            cbIsMarker,
           // new KryptonRibbonGroupLabel() { TextLine1 = " ", ImageSmall = Properties.Resources.y_32px},
            cbIsLine});
        }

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
            /*List<CustomAxes> ax = Plot.Axes.Values.Where(q => q.GetPosition() == OxyPlot.Axes.AxisPosition.Bottom || q.GetPosition() == OxyPlot.Axes.AxisPosition.Top).ToList();

            cbAxeX.DataSource = new BindingSource(Plot.Axes, null);
            cbAxeX.DisplayMember = "Key";
            cbAxeX.ValueMember = "Value";

            cbAxeY.DataSource = new BindingSource(Plot.Axes, null);
            cbAxeY.DisplayMember = "Key";
            cbAxeY.ValueMember = "Value";*/

        }
        public KryptonRibbonGroupComboBox ComboBoxAxeX() { return cbAxeX; }
        public KryptonRibbonGroupComboBox ComboBoxAxeY() { return cbAxeY; }
        #endregion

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

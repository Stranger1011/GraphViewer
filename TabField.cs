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
    class TabField : KryptonRibbonTab
    {

        KryptonRibbon Ribbon;
        KryptonRibbonGroup mStyle = new KryptonRibbonGroup();
        KryptonRibbonGroup mBorder = new KryptonRibbonGroup();
        KryptonRibbonGroup mPosition = new KryptonRibbonGroup();
        KryptonRibbonGroup mButtons = new KryptonRibbonGroup();
        FormsPlot plot;
        MainGraph f;
        int fIndexField = -1, sIndexField = -1;

        public TabField(MainGraph _f, FormsPlot _plot)
        {
            plot = _plot;
            f = _f;
            InitializeComponent();
        }

        public TabField(FormsPlot _plot, Text text)
        {
            /*plot = _plot;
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

                #region --Обработка событий--

                cbFontSize.SelectedIndexChanged += (s, e) =>
                {
                    text.LabelFontSize = Convert.ToSingle(cbFontSize.SelectedItem); plot.Refresh();
                };

                bColorBold.Click += (s, e) =>
                {
                    text.LabelBold = bColorBold.Checked; plot.Refresh();
                };

                bColorItalic.Click += (s, e) =>
                {
                    text.LabelItalic = bColorItalic.Checked; plot.Refresh();
                };

                bColorText.SelectedColorChanged += (s, e) =>
                {
                    text.LabelFontColor = ScottPlot.Color.FromColor(bColorText.SelectedColor); plot.Refresh();
                };

                bColorFill.SelectedColorChanged += (s, e) =>
                {
                    text.LabelBackgroundColor = ScottPlot.Color.FromColor(bColorFill.SelectedColor); plot.Refresh();
                };

                bBorderColor.SelectedColorChanged += (s, e) =>
                {
                    text.LabelBorderColor = ScottPlot.Color.FromColor(bBorderColor.SelectedColor); plot.Refresh();
                };

                cbBorderWidth.SelectedIndexChanged += (s, e) =>
                {
                    text.LabelBorderWidth = Convert.ToSingle(cbBorderWidth.SelectedItem); plot.Refresh();
                };

                cbBorderRadius.SelectedIndexChanged += (s, e) =>
                {
                    text.LabelBorderRadius = Convert.ToSingle(cbBorderRadius.SelectedItem); plot.Refresh();
                };

                tbText.TextChanged += (s, e) =>
                {
                    text.LabelText = tbText.Text; plot.Refresh();
                };

                tbX.KeyDown += (s, e) =>
                {
                    if (e.KeyData == System.Windows.Forms.Keys.Enter)
                    {
                        try
                        {
                            text.Location = new Coordinates(Convert.ToDouble(tbX.Text), Convert.ToDouble(tbY.Text)); plot.Refresh();
                        }
                        catch (Exception ex) { };

                    }
                };
                tbY.KeyDown += (s, e) =>
                {
                    if (e.KeyData == System.Windows.Forms.Keys.Enter)
                    {
                        try
                        {
                            text.Location = new Coordinates(Convert.ToDouble(tbX.Text), Convert.ToDouble(tbY.Text)); plot.Refresh();
                        }
                        catch (Exception ex) { };

                    }
                };

                #endregion



                //((MarkerComboBox)comboBox.CustomControl).ComboBox.SelectedIndex = ((MarkerComboBox)comboBox.CustomControl).ComboBox.Items.IndexOf(new MarkerItem() { Style = marker.MarkerShape });
            }*/
        }

        void InitializeComponent()
        {
            try
            {
                this.Text = "Зеркало";

                cbFirstField.Items.Clear();
                for (int i = 0; i < plot.Multiplot.GetPlots().Length; i++)
                {
                    cbFirstField.Items.Add($"Поле{i + 1}");
                }

                if (plot.Multiplot.GetPlots().Length > 0)
                {
                    cbFirstField.SelectedIndex = 0;
                    fIndexField = 0;
                }

                try
                {
                    chShareX.Checked = f.ShareX;
                    chShareY.Checked = f.ShareY;

                   
                }
                catch (Exception ex) { }
                                

                chShareX.CheckedChanged += (s, e) =>
                {
                    /*if (chShareX.Checked)
                    {
                        plot.Multiplot.SharedAxes.ShareX(plot.Multiplot.GetPlots()); f.ShareX = true; plot.Refresh();
                    }
                    else
                    {
                        plot.Multiplot.SharedAxes.ShareX(new ScottPlot.Multiplot().GetPlots()); f.ShareX = false; plot.Refresh();
                    }*/
                };
                chShareY.CheckedChanged += (s, e) =>
                {
                    /*if (chShareY.Checked)
                    {
                        plot.Multiplot.SharedAxes.ShareY(plot.Multiplot.GetPlots()); f.ShareY = true; plot.Refresh();
                    }
                    else
                    {
                        plot.Multiplot.SharedAxes.ShareY(new ScottPlot.Multiplot().GetPlots()); f.ShareY = false; plot.Refresh();
                    }*/
                };




                

                CreateGroupStyle();
                CreateGroupButton();

                #region --Обработка событий--

                cbFirstField.DropDown += (s, e) =>
                {
                    cbFirstField.Items.Clear();
                    for (int i = 0; i < plot.Multiplot.GetPlots().Length; i++)
                    {
                        cbFirstField.Items.Add($"Поле{i+1}");
                    }

                    cbFirstField.SelectedIndex = fIndexField;
                };

                cbFirstField.SelectedIndexChanged += (s, e) =>
                {
                    fIndexField = cbFirstField.SelectedIndex;
                };

                cbSecondField.DropDown += (s, e) =>
                {
                    cbSecondField.Items.Clear();
                    for (int i = 0; i < plot.Multiplot.GetPlots().Length; i++)
                    {
                        cbSecondField.Items.Add($"Поле{i + 1}");
                    }

                    cbSecondField.SelectedIndex = sIndexField;
                };

                cbSecondField.SelectedIndexChanged += (s, e) =>
                {
                    sIndexField = cbSecondField.SelectedIndex;
                    if (fIndexField == sIndexField)
                    {
                        f.iw.ErrorInformation("Ошибка при выборе поля (Зеркало)", "Основное и зеркальное поля должны быть разными", true);
                        cbSecondField.SelectedIndex = -1;
                    }
                };
                #endregion


                this.Groups.AddRange(new Krypton.Ribbon.KryptonRibbonGroup[] {
                mStyle,
            mButtons});
            }
            catch (Exception ex) { f.iw.ErrorInformation("Поля", "Ошибка при инициализации данных:\n" + ex.ToString(), true); }
        }

        /// <summary>
        /// Button Принять
        /// </summary>
        public KryptonRibbonGroupButton bAddField = new KryptonRibbonGroupButton()
        {
            ImageLarge = global::Gyro2.Properties.Resources.link_32px,
            TextLine1 = "Включить",
            TextLine2 = "Выключить",
            ButtonType = GroupButtonType.Check
        };

        /// <summary>
        /// Button Отменить
        /// </summary>
        public KryptonRibbonGroupButton bDelField = new KryptonRibbonGroupButton()
        {
            ImageLarge = global::Gyro2.Properties.Resources.delete_96px,
            ButtonType = GroupButtonType.DropDown,
            TextLine1 = "Удалить",
            TextLine2 = "поле"
        };

        public ContextMenuStrip fields = new ContextMenuStrip()
        {
            Size = new System.Drawing.Size(200, 22)
        };

        public KryptonRibbonGroupCheckBox chShareX = new KryptonRibbonGroupCheckBox()
        {
            TextLine1 = "Связать по X"
        };

        public KryptonRibbonGroupCheckBox chShareY = new KryptonRibbonGroupCheckBox()
        {
            TextLine1 = "Связать по Y"
        };

        public KryptonRibbonGroupCheckBox chWithData = new KryptonRibbonGroupCheckBox()
        {
            TextLine1 = "С переносом данных"
        };

        /// <summary>
        /// ComboBox Ориентация
        /// </summary>
        public KryptonRibbonGroupComboBox cbFirstField = new KryptonRibbonGroupComboBox()
        {
            DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList,
            DropDownWidth = 121,
            FormattingEnabled = false,
            ItemHeight = 15,
            Text = ""
        };

        public KryptonRibbonGroupComboBox cbSecondField = new KryptonRibbonGroupComboBox()
        {
            DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList,
            DropDownWidth = 121,
            FormattingEnabled = false,
            ItemHeight = 15,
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
        /// <summary>
        /// Добавление элементов. Раздел "Стиль"
        /// </summary>
        void CreateGroupStyle()
        {
            KryptonRibbonGroupTriple trip = new KryptonRibbonGroupTriple();
            KryptonRibbonGroupLines line = new KryptonRibbonGroupLines();
            KryptonRibbonGroupLines line1 = new KryptonRibbonGroupLines();
            KryptonRibbonGroupSeparator sep = new KryptonRibbonGroupSeparator();
            KryptonRibbonGroupSeparator sep1 = new KryptonRibbonGroupSeparator();
            KryptonRibbonGroupLines line2 = new KryptonRibbonGroupLines();
            mStyle.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupContainer[] {
            line,
            sep,
            line1});
            mStyle.TextLine1 = " ";
            mStyle.DialogBoxLauncher = false;

            trip.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            //new KryptonRibbonGroupLabel() {TextLine1 = "Тип расчета"},
            //cbTypeCount
            bAddField,
            bDelField
            });

            line.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            cbFirstField,
            cbSecondField
            });

            line1.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            chShareX,
            chShareY,
            chWithData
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
            bAddField,
            bCancel});
        }




    }
}

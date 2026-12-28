using Krypton.Toolkit;
using ScottAnnotation;
using ScottPlot;
using ScottPlot.Plottables;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gyro2.GraphViewer
{
    public partial class FormGridEditor : KryptonForm
    {
        private MainGraph f;
        private List<Field> fields = new List<Field>();
        private Field selectedField = null;
        private bool isDragging = false, isMovingField = false;
        private bool isLoadingField = false;
        private Point dragStart = Point.Empty;
        private System.Drawing.Rectangle dragRectangle;
        private int gridRow = Properties.Settings.Default.GridRow, gridCol = Properties.Settings.Default.GridCol; // 4x4 сетка
        private bool firstStart = true;
        private int cellSize = 50; // размер ячейки в пикселях
        public FormGridEditor(MainGraph _f)
        {
            f = _f;
            InitializeComponent(); 
            SetupPictureBox();
            this.Resize += (s, e) => pictureBox1.Refresh();
        }

        private void SetupPictureBox()
        {
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom; // Масштабирование содержимого
            pictureBox1.BackColor = System.Drawing.Color.White;
            pictureBox1.Paint += PictureBox1_Paint;
            pictureBox1.MouseDown += PictureBox1_MouseDown;
            pictureBox1.MouseMove += PictureBox1_MouseMove;
            pictureBox1.MouseUp += PictureBox1_MouseUp;

        }

        private void bAddField_Click(object sender, EventArgs e)
        {
            try
            {
                // Находим свободную позицию
                var freePosition = FindFreePosition();
                if (freePosition.HasValue)
                {
                    var newField = new Field(freePosition.Value.row, freePosition.Value.col, 1, 1);
                    fields.Add(newField);
                    Item it = new Item($"Поле{ListFields.Items.Count + 1}", $"Поле{ListFields.Items.Count + 1}");

                    ListFields.Items.Add(it);
                    //ListFields.Items.Add($"Поле{ListFields.Items.Count + 1}");
                    ListFields.SelectedIndex = ListFields.Items.Count - 1;
                    pictureBox1.Refresh();
                }
                else
                {
                    f.iw.ErrorInformation("Ошибка", "Нет свободного места в сетке!", true);
                }
            }
            catch (Exception ex)
            {
                f.iw.ErrorInformation("Ошибка", "Ошибка добавления поля:\n" + ex.ToString(), true);
            }
        }

        private void FormGridEditor_Load(object sender, EventArgs e)
        {
            numRowCount.Value = Properties.Settings.Default.GridRow;
            numColCount.Value = Properties.Settings.Default.GridCol;
            firstStart = false;
            isLoadingField = true;

            // Загружаем существующие поля
            for (int i = 0; i < f.Plot.Multiplot.Subplots.Count; i++)
            {
                //var field = new Field(0, i, 1, 1);
                var field = new Field(f.LayoutParam[f.Plot.Multiplot.Subplots.GetPlot(i)]);
                fields.Add(field);
                Item it = new Item($"Поле{ListFields.Items.Count + 1}", $"Поле{ListFields.Items.Count + 1}");

                ListFields.Items.Add(it);
                //ListFields.Items.Add($"Поле{i + 1}");
            }

            // Настраиваем NumericUpDown
            numRow.Minimum = 0;
            numRow.Maximum = gridRow - 1;
            numCol.Minimum = 0;
            numCol.Maximum = gridCol - 1;
            numRowSpan.Minimum = 1;
            numRowSpan.Maximum = gridRow;
            numColSpan.Minimum = 1;
            numColSpan.Maximum = gridCol;

            // Подписываемся на события
            ListFields.SelectedIndexChanged += ListFields_SelectedIndexChanged;
            numRow.ValueChanged += Numeric_ValueChanged;
            numCol.ValueChanged += Numeric_ValueChanged;
            numRowSpan.ValueChanged += Numeric_ValueChanged;
            numColSpan.ValueChanged += Numeric_ValueChanged;

            if (fields.Count > 0)
            {
                selectedField = fields[0];
                ListFields.SelectedIndex = 0;
                LoadFieldToUI(selectedField);
            }

            isLoadingField = false;


        }

        private void NumericCount_ValueChanged(object sender, EventArgs e)
        {
            if (!firstStart)
            {
                bool check = false;
                int newColCount = (int)numColCount.Value;
                int newRowCount = (int)numRowCount.Value;

                if (fields.Count == 0) check = true;

                foreach (var field in fields)
                {
                    if ((field.Row + field.RowSpan > newRowCount) ||
                       (field.Col + field.ColSpan > newColCount))
                    {

                        check = false;
                        break;
                    }
                    else
                    {
                        check = true;
                    }
                }


                if (check)
                {
                    gridRow = (int)numRowCount.Value;
                    gridCol = (int)numColCount.Value;

                    numRow.Minimum = 0;
                    numRow.Maximum = gridRow - 1;
                    numCol.Minimum = 0;
                    numCol.Maximum = gridCol - 1;
                    numRowSpan.Minimum = 1;
                    numRowSpan.Maximum = gridRow;
                    numColSpan.Minimum = 1;
                    numColSpan.Maximum = gridCol;

                    pictureBox1.Refresh();
                }
                else
                {
                    f.iw.ErrorInformation("Ошибка", "Одно из полей выходит за размер сетки!", true);
                    numColCount.Value = gridCol;
                    numRowCount.Value = gridRow;
                }
            }            
        }

            private void ListFields_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoadingField) return;

            if (ListFields.SelectedIndex >= 0 && ListFields.SelectedIndex < fields.Count)
            {
                isLoadingField = true;

                selectedField = fields[ListFields.SelectedIndex];
                LoadFieldToUI(selectedField);
                pictureBox1.Refresh();

                isLoadingField = false;
            }
        }

        private void LoadFieldToUI(Field field)
        {
            if (field == null) return;

            // Временно отключаем события, чтобы они не вызывали проверки
            numRow.ValueChanged -= Numeric_ValueChanged;
            numCol.ValueChanged -= Numeric_ValueChanged;
            numRowSpan.ValueChanged -= Numeric_ValueChanged;
            numColSpan.ValueChanged -= Numeric_ValueChanged;

            // Устанавливаем значения
            numRow.Value = field.Row;
            numCol.Value = field.Col;
            numRowSpan.Value = field.RowSpan;
            numColSpan.Value = field.ColSpan;

            // Включаем события обратно
            numRow.ValueChanged += Numeric_ValueChanged;
            numCol.ValueChanged += Numeric_ValueChanged;
            numRowSpan.ValueChanged += Numeric_ValueChanged;
            numColSpan.ValueChanged += Numeric_ValueChanged;
        }

        private void Numeric_ValueChanged(object sender, EventArgs e)
        {
            if (isLoadingField) return; // Не обрабатываем изменения во время загрузки
            if (selectedField == null) return;

            // Сохраняем старые значения
            int oldRow = selectedField.Row;
            int oldCol = selectedField.Col;
            int oldRowSpan = selectedField.RowSpan;
            int oldColSpan = selectedField.ColSpan;

            // Временно отключаем проверку для избежания рекурсии
            isLoadingField = true;

            // Устанавливаем новые значения
            selectedField.Row = (int)numRow.Value;
            selectedField.Col = (int)numCol.Value;
            selectedField.RowSpan = (int)numRowSpan.Value;
            selectedField.ColSpan = (int)numColSpan.Value;

            // Проверяем границы
            if (selectedField.Row < 0) selectedField.Row = 0;
            if (selectedField.Col < 0) selectedField.Col = 0;
            if (selectedField.Row + selectedField.RowSpan > gridRow)
                selectedField.Row = gridRow - selectedField.RowSpan;
            if (selectedField.Col + selectedField.ColSpan > gridCol)
                selectedField.Col = gridCol - selectedField.ColSpan;

            // Проверяем на пересечения
            if (CheckCollision(selectedField))
            {
                // Откат
                selectedField.Row = oldRow;
                selectedField.Col = oldCol;
                selectedField.RowSpan = oldRowSpan;
                selectedField.ColSpan = oldColSpan;

                // Возвращаем старые значения в UI
                LoadFieldToUI(selectedField);
                f.iw.ErrorInformation("Ошибка", "Элемент пересекается с другим полем!", true);
            }
            else
            {
                // Применяем изменения
                pictureBox1.Refresh();
                // Обновляем имя в списке (опционально, чтобы видеть изменения)
                /*if (ListFields.SelectedIndex >= 0)
                {
                    string currentName = ListFields.Items[ListFields.SelectedIndex].ToString();
                    if (!currentName.StartsWith("Subplot"))
                    {
                        ListFields.Items[ListFields.SelectedIndex] = $"Field {selectedField.Row},{selectedField.Col} ({selectedField.RowSpan}x{selectedField.ColSpan})";
                    }
                }*/
            }

            isLoadingField = false;
        }

        private void bDeleteField_Click(object sender, EventArgs e)
        {
            if (ListFields.SelectedIndex >= 0)
            {
                int ind = ListFields.SelectedIndex;
                fields.RemoveAt(ListFields.SelectedIndex);
                ListFields.Items.RemoveAt(ListFields.SelectedIndex);
                selectedField = null;
                ClearUI();
                pictureBox1.Refresh();

                if (ListFields.Items.Count >= ind)
                    for (int i = ind; i < ListFields.Items.Count; i++)
                    {
                        ((Item)ListFields.Items[i]).ShortText = $"Поле{i + 1}";
                    }
            }
        }

            private void ClearUI()
        {
            numRow.Value = 0;
            numCol.Value = 0;
            numRowSpan.Value = 1;
            numColSpan.Value = 1;
        }

        

        private void PictureBox1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(System.Drawing.Color.White);

            // Получаем ТЕКУЩИЙ размер PictureBox
            int drawWidth = pictureBox1.Width;
            int drawHeight = pictureBox1.Height;

            if (drawWidth == 0 || drawHeight == 0) return;

            // Вычисляем размер ячейки на основе текущего размера PictureBox
            float cellWidth = (float)drawWidth / gridCol;
            float cellHeight = (float)drawHeight / gridRow;

            // Рисуем сетку на ВЕСЬ PictureBox
            for (int i = 0; i <= gridCol; i++)
            {
                float x = i * cellWidth;
                //float y = i * cellHeight;

                g.DrawLine(Pens.Black, x, 0, x, drawHeight);
                //g.DrawLine(Pens.Black, 0, y, drawWidth, y);
            }

            for (int i = 0; i <= gridRow; i++)
            {
                //float x = i * cellWidth;
                float y = i * cellHeight;

                //g.DrawLine(Pens.Black, x, 0, x, drawHeight);
                g.DrawLine(Pens.Black, 0, y, drawWidth, y);
            }

            // Рисуем все поля
            foreach (var field in fields)
            {
                RectangleF rect = new RectangleF(
                    field.Col * cellWidth,
                    field.Row * cellHeight,
                    field.ColSpan * cellWidth,
                    field.RowSpan * cellHeight
                );

                using (Brush brush = new SolidBrush(System.Drawing.Color.FromArgb(100, field.color)))
                {
                    g.FillRectangle(brush, rect);
                }
                g.DrawRectangle(Pens.Blue, rect.X, rect.Y, rect.Width, rect.Height);

                // Рисуем границу выбранного элемента
                if (selectedField == field)
                {
                    using (Pen pen = new Pen(System.Drawing.Color.Red, 3))
                    {
                        g.DrawRectangle(pen, rect.X, rect.Y, rect.Width, rect.Height);
                    }
                }
            }

            // Визуализация создания нового поля
            if (isDragging && !isMovingField && dragRectangle.Width > 0 && dragRectangle.Height > 0)
            {
                using (Pen pen = new Pen(System.Drawing.Color.Green, 2))
                {
                    pen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                    g.DrawRectangle(pen, dragRectangle);
                }
            }

            // Визуализация перемещения существующего поля
            if (isDragging && isMovingField && selectedField != null)
            {
                Point mousePos = pictureBox1.PointToClient(Cursor.Position);

                float offsetX = mousePos.X - dragStart.X;
                float offsetY = mousePos.Y - dragStart.Y;

                RectangleF ghostRect = new RectangleF(
                    selectedField.Col * cellWidth + offsetX,
                    selectedField.Row * cellHeight + offsetY,
                    selectedField.ColSpan * cellWidth,
                    selectedField.RowSpan * cellHeight
                );

                using (Pen pen = new Pen(System.Drawing.Color.FromArgb(128, System.Drawing.Color.Gray), 2))
                {
                    pen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                    g.DrawRectangle(pen, ghostRect.X, ghostRect.Y, ghostRect.Width, ghostRect.Height);
                }

                using (Brush brush = new SolidBrush(System.Drawing.Color.FromArgb(50, System.Drawing.Color.Gray)))
                {
                    g.FillRectangle(brush, ghostRect.X, ghostRect.Y, ghostRect.Width, ghostRect.Height);
                }
            }
        }

        private void PaintGrid()
        {
            /*int drawWidth = pictureBox1.Width;
            int drawHeight = pictureBox1.Height;

            if (drawWidth == 0 || drawHeight == 0) return;

            // Вычисляем размер ячейки на основе текущего размера PictureBox
            float cellWidth = (float)drawWidth / gridCol;
            float cellHeight = (float)drawHeight / gridRow;

            // Рисуем сетку на ВЕСЬ PictureBox
            for (int i = 0; i <= gridCol; i++)
            {
                float x = i * cellWidth;
                //float y = i * cellHeight;

                g.DrawLine(Pens.Black, x, 0, x, drawHeight);
                //g.DrawLine(Pens.Black, 0, y, drawWidth, y);
            }

            for (int i = 0; i <= gridRow; i++)
            {
                //float x = i * cellWidth;
                float y = i * cellHeight;

                //g.DrawLine(Pens.Black, x, 0, x, drawHeight);
                g.DrawLine(Pens.Black, 0, y, drawWidth, y);
            }*/
        }

        private void PictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            if (isLoadingField) return;

            Field clickedField = GetFieldAtPosition(e.Location);

            if (clickedField != null)
            {
                isLoadingField = true;

                // Выбираем поле
                selectedField = clickedField;

                // Находим индекс в списке и выбираем его
                int index = fields.IndexOf(selectedField);
                if (index >= 0)
                {
                    ListFields.SelectedIndex = index;
                    LoadFieldToUI(selectedField);
                }
                pictureBox1.Refresh();

                isLoadingField = false;

                // Начинаем перемещение существующего поля
                isDragging = true;
                isMovingField = true;
                dragStart = e.Location;
                dragRectangle = System.Drawing.Rectangle.Empty;
            }
            else if (e.Button == MouseButtons.Left)
            {
                // Создание нового поля - запоминаем начальную точку
                isDragging = true;
                isMovingField = false;
                dragStart = e.Location;
                dragRectangle = new System.Drawing.Rectangle(e.Location, Size.Empty);
            }
        }

        private Field GetFieldAtPosition(Point mousePos)
        {
            if (pictureBox1.Width == 0 || pictureBox1.Height == 0) return null;

            float cellWidth = (float)pictureBox1.Width / gridCol;
            float cellHeight = (float)pictureBox1.Height / gridRow;

            int col = (int)(mousePos.X / cellWidth);
            int row = (int)(mousePos.Y / cellHeight);

            if (col >= gridCol) col = gridCol - 1;
            if (row >= gridRow) row = gridRow - 1;
            if (col < 0 || row < 0) return null;

            // Проверяем все поля
            for (int i = fields.Count - 1; i >= 0; i--)
            {
                var field = fields[i];
                if (row >= field.Row && row < field.Row + field.RowSpan &&
                    col >= field.Col && col < field.Col + field.ColSpan)
                {
                    return field;
                }
            }
            return null;
        }

        private void PictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging)
            {
                if (isMovingField && selectedField != null)
                {
                    pictureBox1.Refresh();
                }
                else if (!isMovingField)
                {
                    // Прямоугольник рисуется в пиксельных координатах PictureBox
                    dragRectangle = new System.Drawing.Rectangle(
                        Math.Min(dragStart.X, e.X),
                        Math.Min(dragStart.Y, e.Y),
                        Math.Abs(dragStart.X - e.X),
                        Math.Abs(dragStart.Y - e.Y)
                    );
                    pictureBox1.Refresh();
                }
            }
        }

        private void PictureBox1_MouseUp(object sender, MouseEventArgs e)
        {
            if (isDragging)
            {
                if (isMovingField && selectedField != null)
                {
                    // Перемещение в ячейках
                    float cellWidth = (float)pictureBox1.Width / gridCol;
                    float cellHeight = (float)pictureBox1.Height / gridRow;

                    int startCol = (int)(dragStart.X / cellWidth);
                    int startRow = (int)(dragStart.Y / cellHeight);
                    int endCol = (int)(e.X / cellWidth);
                    int endRow = (int)(e.Y / cellHeight);

                    int deltaCol = endCol - startCol;
                    int deltaRow = endRow - startRow;

                    if (deltaCol != 0 || deltaRow != 0)
                    {
                        int oldRow = selectedField.Row;
                        int oldCol = selectedField.Col;

                        selectedField.Row += deltaRow;
                        selectedField.Col += deltaCol;

                        // Проверяем границы
                        if (selectedField.Row < 0) selectedField.Row = 0;
                        if (selectedField.Col < 0) selectedField.Col = 0;
                        if (selectedField.Row + selectedField.RowSpan > gridRow)
                            selectedField.Row = gridRow - selectedField.RowSpan;
                        if (selectedField.Col + selectedField.ColSpan > gridCol)
                            selectedField.Col = gridCol - selectedField.ColSpan;

                        if (CheckCollision(selectedField))
                        {
                            selectedField.Row = oldRow;
                            selectedField.Col = oldCol;
                            f.iw.ErrorInformation("Ошибка", "Невозможно переместить - пересечение с другим полем!", true);
                        }
                        else
                        {
                            LoadFieldToUI(selectedField);
                            pictureBox1.Refresh();
                        }
                    }
                }
                else if (!isMovingField && dragRectangle.Width > 5 && dragRectangle.Height > 5)
                {
                    // Создание нового поля
                    float cellWidth = (float)pictureBox1.Width / gridCol;
                    float cellHeight = (float)pictureBox1.Height / gridRow;

                    int startCol = (int)(dragRectangle.Left / cellWidth);
                    int startRow = (int)(dragRectangle.Top / cellHeight);
                    int endCol = (int)(dragRectangle.Right / cellWidth);
                    int endRow = (int)(dragRectangle.Bottom / cellHeight);

                    if (startCol < 0) startCol = 0;
                    if (startRow < 0) startRow = 0;
                    if (endCol >= gridCol) endCol = gridCol - 1;
                    if (endRow >= gridRow) endRow = gridRow - 1;

                    int colSpan = endCol - startCol + 1;
                    int rowSpan = endRow - startRow + 1;

                    if (rowSpan >= 1 && colSpan >= 1 &&
                        startRow + rowSpan <= gridRow &&
                        startCol + colSpan <= gridCol)
                    {
                        var newField = new Field(startRow, startCol, rowSpan, colSpan);

                        if (!CheckCollision(newField))
                        {
                            fields.Add(newField);
                            Item it = new Item($"Поле{ListFields.Items.Count + 1}", $"Поле{ListFields.Items.Count + 1}");

                            ListFields.Items.Add(it);                            
                            ListFields.SelectedIndex = ListFields.Items.Count - 1;
                            pictureBox1.Refresh();
                        }
                        else
                        {
                            f.iw.ErrorInformation("Ошибка", "Невозможно разместить элемент - пересечение с другими полями!", true);
                        }
                    }
                }
            }

            isDragging = false;
            isMovingField = false;
            dragRectangle = System.Drawing.Rectangle.Empty;
            pictureBox1.Refresh();
        }

        private bool CheckCollision(Field newField)
        {
            foreach (var field in fields)
            {
                if (field == newField) continue;

                // Проверяем пересечение прямоугольников
                if (newField.Row < field.Row + field.RowSpan &&
                    newField.Row + newField.RowSpan > field.Row &&
                    newField.Col < field.Col + field.ColSpan &&
                    newField.Col + newField.ColSpan > field.Col)
                {
                    return true;
                }
            }
            return false;
        }

        private void bAccept_Click(object sender, EventArgs e)
        {
            try
            {
                List<List<IPlottable>> lsPlot = new List<List<IPlottable>>();
                List<SavedPlotData> mySavedPlots = new List<SavedPlotData>();
                KryptonTreeView tree = f.TreeData;
                List<int> x = new List<int>();
                int countNodes = tree.Nodes.Count;

                List<string> tags = ListFields.Items.Cast<Item>().Select(q => q.Tag).ToList();

                if (fields.Count >= tree.Nodes.Count)
                {
                    for (int k = 0; k < fields.Count - countNodes; k++)
                    {
                        tree.Nodes.Add("Поле" + (1 + tree.Nodes.Count).ToString(), "Поле" + (1 + tree.Nodes.Count).ToString());
                        f.graph.Add(new List<ScottSeries>());
                    }
                }
                else
                {
                    
                    for (int k = 0; k < tree.Nodes.Count; k++)
                    {
                        //if (!ListFields.Items.Contains(tree.Nodes[k].Text.ToString()))
                        if (!tags.Contains(tree.Nodes[k].Text.ToString()))
                        {
                            x.Add(k);
                            /*tree.Nodes.RemoveAt(k);
                            f.graph.RemoveAt(k);*/
                            //
                        }
                    }

                    for (int k = x.Count-1; k >=0; k--)
                    {
                            tree.Nodes.RemoveAt(x[k]);
                            f.graph.RemoveAt(x[k]);
                    }

                    for (int k = 0; k < tree.Nodes.Count; k++)
                    {
                        tree.Nodes[k].Name = "Поле" + (1 + k).ToString();
                        tree.Nodes[k].Text = "Поле" + (1 + k).ToString();
                        /*if (!ListFields.Items.Contains(tree.Nodes[k].Text.ToString()))
                        {
                            tree.Nodes.Insert(k, "Поле" + (1 + k).ToString(), "Поле" + (1 + k).ToString(), 14, 14);
                            tree.Nodes[k].Nodes.Add((TreeNode)tree.Nodes[k + 1].Nodes[0].Clone());
                            tree.Nodes.RemoveAt(k+1);
                            //tree.Nodes[k] = "Поле" + (k + 1).ToString();
                        
                        }*/
                    }
                }


                /*

                    if (fields.Count < tree.Nodes.Count)
                {
                    for (int k = 0; k < tree.Nodes.Count - fields.Count + 1; k++)
                    {
                        tree.Nodes.RemoveAt(tree.Nodes.Count -1);
                        f.graph.RemoveAt(tree.Nodes.Count - 1);
                    }
                }
                else
                {
                    for (int k = 0; k < fields.Count - tree.Nodes.Count+1; k++)
                    {
                        tree.Nodes.Add("Поле" + (1 + tree.Nodes.Count).ToString(), "Поле" + (1 + tree.Nodes.Count).ToString());
                        f.graph.Add(new List<ScottSeries>());
                    }
                }*/

                for (int k = 0; k < f.Plot.Multiplot.GetPlots().Length; k++)
                {
                    
                    lsPlot.Add(new List<IPlottable>());
                    //for (int g = 0; g < f.Plot.Multiplot.GetPlot(k).PlottableList.Count; g++)
                    if(!x.Contains(k)) mySavedPlots.Add(new SavedPlotData().SavePlotToContainer(f.Plot.Multiplot.GetPlot(k)));//lsPlot[k].Add(f.Plot.Multiplot.GetPlot(k).PlottableList[g]);
                }


                foreach (Plot p in f.Plot.Multiplot.GetPlots().Reverse())
                {
                    p.PlottableList.Clear();
                    //Plot.Multiplot.Subplots.Remove(p);                
                }
                f.Plot.Multiplot = new Multiplot();

                

                //f.TreeData.Nodes.Clear();
                f.LayoutParam.Clear();
                f.Plot.Multiplot.AddPlots(fields.Count);
                ScottPlot.MultiplotLayouts.CustomGrid d = new ScottPlot.MultiplotLayouts.CustomGrid();
                int i = 0;
                foreach (var field in fields)
                {
                    int[] c = new int[] { field.Row, field.Col, gridRow, gridCol, field.ColSpan, field.RowSpan };
                    d.Set(f.Plot.Multiplot.GetPlot(i), new GridCell(field.Row, field.Col, gridRow, gridCol, field.ColSpan, field.RowSpan));
                    f.UpdateLayouts(f.Plot.Multiplot.GetPlot(i), c);

                    /*Legend leg = new Legend(f.Plot.Multiplot.GetPlot(i));
                    leg.FontSize = 12;
                    leg.Alignment = Alignment.LowerRight;
                    f.Plot.Multiplot.GetPlot(i).Legend = leg;*/
                    //f.Plot.Multiplot.GetPlot(i).Axes.Bottom.Min = mySavedPlots[i].Plottables


                    //if(f.TreeData.Nodes[i] != null && f.TreeData.Nodes[i].Tag == null) f.TreeData.Nodes.Add("Поле" + (i + 1).ToString(), "Поле" + (i + 1).ToString());
                    i++;
                }

                f.Plot.Multiplot.Layout = d;
                f.TreeData = tree;

                if(lsPlot.Count > f.Plot.Multiplot.GetPlots().Length)
                    for (int k = 0; k < f.Plot.Multiplot.GetPlots().Length; k++)
                        //for(int g = 0; g < lsPlot[k].Count; g++)
                            LoadPlotFromContainer(f.Plot.Multiplot.Subplots.GetPlot(k), mySavedPlots[k], k); //f.Plot.Multiplot.Subplots.GetPlot(k).PlottableList.Add(lsPlot[k][g]);
                if (lsPlot.Count <= f.Plot.Multiplot.GetPlots().Length)
                    for (int k = 0; k < lsPlot.Count; k++)
                        //for (int g = 0; g < lsPlot[k].Count; g++)
                            LoadPlotFromContainer(f.Plot.Multiplot.Subplots.GetPlot(k), mySavedPlots[k], k); //f.Plot.Multiplot.Subplots.GetPlot(k).PlottableList.Add(lsPlot[k][g]);
                

                f.Plot.Refresh();

                Properties.Settings.Default.GridRow = (int)numRowCount.Value;
                Properties.Settings.Default.GridCol = (int)numColCount.Value;
                Properties.Settings.Default.Save();

                f.ActualPlot = f.Plot.Multiplot.GetPlot(0);
            }
            catch (Exception ex) { f.iw.ErrorInformation("",ex.ToString(),true); }
        }

        private (int row, int col)? FindFreePosition()
        {
            bool[,] occupied = new bool[gridRow, gridCol];

            // Отмечаем занятые ячейки
            foreach (var field in fields)
            {
                for (int r = field.Row; r < field.Row + field.RowSpan; r++)
                {
                    for (int c = field.Col; c < field.Col + field.ColSpan; c++)
                    {
                        if (r < gridRow && c < gridCol)
                            occupied[r, c] = true;
                    }
                }
            }

            // Ищем первую свободную ячейку
            for (int i = 0; i < gridRow; i++)
            {
                for (int j = 0; j < gridCol; j++)
                {
                    if (!occupied[i, j])
                        return (i, j);
                }
            }

            return null;
        }

        public void LoadPlotFromContainer(Plot plot, SavedPlotData savedData, int indexPlot)
        {
            plot.PlottableList.Clear();
            
            foreach (var saved in savedData.Plottables)
            {
                IPlottable newPlottable = null;

                plot.Axes.Title.Label.Text = saved.Title;
                plot.Axes.Bottom.Label.Text = saved.TitleX;
                plot.Axes.Left.Label.Text = saved.TitleY;
                plot.Axes.Bottom.Min = saved.Xmin;
                plot.Axes.Bottom.Max = saved.Xmax;

                plot.Axes.Left.Min = saved.Ymin;
                plot.Axes.Left.Max = saved.Ymax;

                
                Legend leg = new Legend(plot);
                leg.FontSize = saved.LegendFontSize;
                leg.Alignment = saved.LegendAlignment;
                leg.Orientation = saved.LegendOrientation;
                plot.Legend = leg;

                switch (saved.Type)
                {
                    case nameof(MarkerText):
                        MarkerText signalXY = (MarkerText)plot.Add.Plottable(new MarkerText());
                        signalXY = (MarkerText)LoadProperties(saved.Properties, signalXY);
                        signalXY.text = new MText(signalXY);
                        signalXY.SetText(plot);
                        newPlottable = signalXY;
                        break;

                    case nameof(HorizLine):
                        var signalXY2 = plot.Add.Plottable(new HorizLine());
                        LoadProperties(saved.Properties, signalXY2);
                        newPlottable = signalXY2;
                        break;

                    case nameof(VertLine):
                        var signalXY3 = plot.Add.Plottable(new VertLine());
                        LoadProperties(saved.Properties, signalXY3);
                        newPlottable = signalXY3;
                        break;

                    case nameof(HorizontalSpan):
                        var signalXY4 = plot.Add.Plottable(new HorizontalSpan());
                        LoadProperties(saved.Properties, signalXY4);
                        newPlottable = signalXY4;
                        break;

                    case nameof(VerticalSpan):
                        var signalXY5 = plot.Add.Plottable(new VerticalSpan());
                        LoadProperties(saved.Properties, signalXY5);
                        newPlottable = signalXY5;
                        break;

                    case nameof(Tooltip):
                        var signalXY6 = plot.Add.Plottable(new Tooltip());
                        LoadProperties(saved.Properties, signalXY6);
                        newPlottable = signalXY6;
                        break;

                    case nameof(Bracket):
                        var signalXY7 = plot.Add.Plottable(new Bracket());
                        LoadProperties(saved.Properties, signalXY7);
                        newPlottable = signalXY7;
                        break;

                    case nameof(Text):
                        var signalXY8 = plot.Add.Plottable(new Text());
                        LoadProperties(saved.Properties, signalXY8);
                        newPlottable = signalXY8;
                        break;                

                    case nameof(ScottSeries):

                        newPlottable = new ScottSeries(saved.Xs, saved.Ys);
                        //var signalXY9 = plot.Add.Plottable(new ScottSeries(saved.Xs, saved.Ys));*/
                        LoadProperties(saved.Properties, newPlottable);
                        //newPlottable = signalXY9;
                        f.graph[indexPlot][indexPlot] = (ScottSeries)newPlottable;
                        plot.Add.Plottable(newPlottable);
                        break;

                    /*case nameof(Legend):
                        Legend leg = new Legend(plot);
                        LoadProperties(saved.Properties, leg);
                        plot.Legend = leg;
                        break;*/
                }

                if (newPlottable != null && !string.IsNullOrEmpty(saved.LegendText))
                {
                    //newPlottable.LegendText = saved.LegendText;
                }
            }

            //plot.Refresh();
        }

        private void bClearAll_Click(object sender, EventArgs e)
        {
            /*int count = ListFields.Items.Count;
            for (int i = 0; i < count; i++)
            {
               // fields.RemoveAt(i);
                ListFields.Items.RemoveAt(i);
            }*/
            fields.Clear();
            ListFields.Items.Clear();
            selectedField = null;
            ClearUI();
            pictureBox1.Refresh();
        }

        private object LoadProperties(Dictionary<string, object> properties, object plottable)
        {
            var type = plottable.GetType();

            foreach (var kvp in properties)
            {
                var prop = type.GetProperty(kvp.Key);
                if (prop != null && prop.CanWrite)
                {
                    try
                    {
                        // Конвертируем значение, если нужно
                        var value = kvp.Value;
                        if (value != null && value.GetType() != prop.PropertyType)
                        {
                            value = Convert.ChangeType(value, prop.PropertyType);
                        }
                        prop.SetValue(plottable, value);
                    }
                    catch { }
                }
            }

            return plottable;
        }
    }


    public class Field
    {
        public int Row { get; set; }
        public int Col { get; set; }
        public int RowSpan { get; set; }
        public int ColSpan { get; set; }
        public System.Drawing.Color color { get; set; }

        public string Name { get; set; }

        private static Random random = new Random();

        public Field(int row, int col, int rSpan, int cSpan)
        {
            Row = row;
            Col = col;
            RowSpan = rSpan;
            ColSpan = cSpan;
            color = System.Drawing.Color.FromArgb(random.Next(0, 255), random.Next(0, 255), random.Next(0, 255));
        }

        public Field(int[] param)
        {
            Row = param[0];
            Col = param[1];
            RowSpan = param[5];
            ColSpan = param[4];
            color = System.Drawing.Color.FromArgb(random.Next(0, 255), random.Next(0, 255), random.Next(0, 255));
        }


    }
}

public class SavedPlottable
{
    public string Type { get; set; }
    /// <summary>
    /// Данные по оси X
    /// </summary>
    public double[] Xs { get; set; }
    /// <summary>
    /// Данные по оси Y
    /// </summary>
    public double[] Ys { get; set; }
    public Dictionary<string, object> Properties { get; set; } = new Dictionary<string, object>();
    /// <summary>
    /// Наименование параметра
    /// </summary>
    public string LegendText { get; set; }
    /// <summary>
    /// Заголовок области графиков
    /// </summary>
    public string Title { get; set; }
    /// <summary>
    /// Заголовок оси X
    /// </summary>
    public string TitleX { get; set; }
    /// <summary>
    /// Заголовок оси Y
    /// </summary>
    public string TitleY { get; set; }
    /// <summary>
    /// Минимальное значение положения оси X
    /// </summary>
    public double Xmin { get; set;}
    /// <summary>
    /// Минимальное значение положения оси Y
    /// </summary>
    public double Ymin { get; set; }
    /// <summary>
    /// Максимальное значение положения оси X
    /// </summary>
    public double Xmax { get; set; }
    /// <summary>
    /// Максимальное значение положения оси Y
    /// </summary>
    public double Ymax { get; set; }
    /// <summary>
    /// Шрифт легенды
    /// </summary>
    public float LegendFontSize { get; set; }
    /// <summary>
    /// Расположение легенды
    /// </summary>
    public Alignment LegendAlignment { get; set; }
    /// <summary>
    /// Ориентация легенды
    /// </summary>
    public ScottPlot.Orientation LegendOrientation { get; set; }

}

public class SavedPlotData
{
    public List<SavedPlottable> Plottables { get; set; } = new List<SavedPlottable>();

    public SavedPlotData SavePlotToContainer(Plot plot)
    {
        var savedData = new SavedPlotData();

        foreach (var plottable in plot.PlottableList)
        {
            var saved = new SavedPlottable();
            saved.Type = plottable.GetType().Name;
            saved.Title = plot.Axes.Title.Label.Text;
            saved.TitleX = plot.Axes.Bottom.Label.Text;
            saved.TitleY = plot.Axes.Left.Label.Text;

            saved.Xmin = plot.Axes.Bottom.Min;
            saved.Xmax = plot.Axes.Bottom.Max;

            saved.Ymin = plot.Axes.Left.Min;
            saved.Ymax = plot.Axes.Left.Max;

            saved.LegendAlignment = plot.Legend.Alignment;
            saved.LegendOrientation = plot.Legend.Orientation;
            if(plot.Legend.FontSize != null) saved.LegendFontSize = plot.Legend.FontSize.Value;

            // Сохраняем данные в зависимости от типа
            switch (plottable)
            {
                /*case Scatter scatter:
                    saved.Xs = scatter.Data.Xs.ToArray();
                    saved.Ys = scatter.Data.Ys.ToArray();
                    SaveProperties(scatter, saved.Properties);
                    break;*/

                case MarkerText signal:
                    //saved.Ys = signal.Ys.ToArray();/
                    SaveProperties(signal, saved.Properties);
                    break;

                case MText signal:
                    //saved.Ys = signal.Ys.ToArray();/
                    SaveProperties(signal, saved.Properties);
                    break;

                case HorizLine signal:
                    //saved.Ys = signal.Ys.ToArray();/
                    SaveProperties(signal, saved.Properties);
                    break;

                case VertLine signal:
                    //saved.Ys = signal.Ys.ToArray();/
                    SaveProperties(signal, saved.Properties);
                    break;

                case HorizontalSpan signal:
                    //saved.Ys = signal.Ys.ToArray();/
                    SaveProperties(signal, saved.Properties);
                    break;

                case VerticalSpan signal:
                    //saved.Ys = signal.Ys.ToArray();/
                    SaveProperties(signal, saved.Properties);
                    break;

                case Tooltip signal:
                    //saved.Ys = signal.Ys.ToArray();/
                    SaveProperties(signal, saved.Properties);
                    break;

                case Bracket signal:
                    //saved.Ys = signal.Ys.ToArray();/
                    SaveProperties(signal, saved.Properties);
                    break;

                case Text signal:
                    //saved.Ys = signal.Ys.ToArray();/
                    SaveProperties(signal, saved.Properties);
                    break;

                case ScottSeries signalXY:
                    saved.Xs = signalXY._xs.ToArray();
                    saved.Ys = signalXY._ys.ToArray();
                    SaveProperties(signalXY, saved.Properties);
                    break;
            }

            savedData.Plottables.Add(saved);
        }

        return savedData;
    }

    private void SaveProperties(object plottable, Dictionary<string, object> properties)
    {
        var type = plottable.GetType();
        var props = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);

        // Исключаем свойства, которые не нужно сохранять
        string[] excludeProps = { /*"XAxis", "YAxis", "Axes",*/ "Parent", "Data", "Xs", "Ys",
                              "Plot", "PlottableList" };

        foreach (var prop in props)
        {
            if (excludeProps.Contains(prop.Name) || !prop.CanRead)
                continue;

            try
            {
                var value = prop.GetValue(plottable);
                if (value != null && IsSimpleType(value.GetType()))
                {
                    properties[prop.Name] = value;
                }
            }
            catch { }
        }
    }

    private bool IsSimpleType(Type type)
    {
        return type.IsPrimitive ||
               type == typeof(string) ||
               type == typeof(decimal) ||
               type == typeof(DateTime) ||
               type == typeof(ScottPlot.Color) ||
               type == typeof(ScottPlot.Coordinates) ||
               type.IsEnum;
    }
}

public class Item : KryptonListItem
{
    public string Tag { get; set; }

    public Item(string Text, string Tag) { this.ShortText = Text; this.Tag = Tag; }
}


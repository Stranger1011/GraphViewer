using Krypton.Toolkit;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace Gyro2.GraphViewer
{
    partial class AboutBox1 : KryptonForm
    {
        public AboutBox1()
        {
            InitializeComponent();
            this.Text = String.Format("О программе {0}", AssemblyTitle);
            this.labelProductName.Text = AssemblyProduct;
            this.labelVersion.Text = String.Format("Версия {0}", AssemblyVersion);
            this.labelCopyright.Text = AssemblyCopyright;
            this.labelCompanyName.Text = AssemblyCompany;
            this.textBoxDescription1.Text = AssemblyDescription;

            checkBox1.Checked = !Properties.Settings.Default.isInfoPanel;
            this.textBoxDescription1.Clear();

            #region Важное сообщение перед информацией
            SetHeader(this.textBoxDescription1, "Добро пожаловать в GraphViewer версии 2.0", 14, Color.Red);
            SetText(this.textBoxDescription1, "");
            SetHeader(this.textBoxDescription1, "\n\nЧто нового:", 13, Color.Blue);
            #endregion

            #region Обновление 2.3.3 от 25.11.2026 (не опубликовано)
            SetHeader(this.textBoxDescription1, "\n\nОбновление 2.3.3 от 25.11.2026", 13, Color.Blue);

            SetText(this.textBoxDescription1, "Добавлено:", "Добавлено:", FontStyle.Bold, Color.Black);
            SetCounter(this.textBoxDescription1, "Список элементов: список добавленных графиков в выбранном поле", "Список элементов:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Список элементов: возможность изменения параметров элементов (доступные дл яизменения параметры отмечены '*' в заголовке столбца)", "Список элементов:", FontStyle.Underline, Color.Black);
            
            SetText(this.textBoxDescription1, "Изменено:", "Изменено:", FontStyle.Bold, Color.Black);

            SetText(this.textBoxDescription1, "Дополнено 30.09.2026:", "Дополнено 30.09.2026:", FontStyle.Bold, Color.Black);
            SetCounter(this.textBoxDescription1, "Загрузка файлов: загрузка файла формата *.dat из БД. *Исправлено", "Загрузка файлов:", FontStyle.Underline, Color.Black);


            #endregion

            #region Обновление 2.3.2 от 25.09.2026 (опубликовано)
            SetHeader(this.textBoxDescription1, "\n\nОбновление 2.3.2 от 25.09.2026", 13, Color.Blue);

            SetText(this.textBoxDescription1, "Добавлено:", "Добавлено:", FontStyle.Bold, Color.Black);
            SetCounter(this.textBoxDescription1, "Маркер: включение/отключение отображеноя координат маркера в подписи", "Маркер:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Маркер: изменение рамера шрифта подписи", "Маркер:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Загрузка файлов: возможность перетаскивать файл в поле пути файла", "Загрузка файлов:", FontStyle.Underline, Color.Black);

            SetText(this.textBoxDescription1, "Дополнено 30.09.2026:", "Дополнено 30.09.2026:", FontStyle.Bold, Color.Black);
            SetCounter(this.textBoxDescription1, "Загрузка файлов: загрузка файла формата *.dat из БД. *Исправлено", "Загрузка файлов:", FontStyle.Underline, Color.Black);
           

            #endregion

            #region Обновление 2.3.1 от 15.07.2026 (опубликовано)
            SetHeader(this.textBoxDescription1, "\n\nОбновление 2.3.1 от 15.07.2026", 13, Color.Blue);
                        
            SetText(this.textBoxDescription1, "Изменено:", "Изменено:", FontStyle.Bold, Color.Black);
            SetCounter(this.textBoxDescription1, "Линейка: убрано смещение текста", "Линейка:", FontStyle.Underline, Color.Black);


            SetText(this.textBoxDescription1, "Исправлено:", "Исправлено:", FontStyle.Bold, Color.Black);
            SetCounter(this.textBoxDescription1, "Перекрестие: при наличии 2х и более полей обновление аннотации только в активном поле. *Активное поле определяется под курсором", "Перекрестие:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Перекрестие: не устанавливался маркер на смещенный график. *Исправлено", "Перекрестие:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Маркер: не устанавливался маркер по 'Ctrl' на смещенный график, а также текст маркера оставался на своем месте. *Исправлено", "Маркер:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Среднее значение: вывод на все графики вне зависимости от статуса отображения. *Не выводит информацию на все графики в проекте", "Среднее значение:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Минимум/Максимум: вывод на все графики вне зависимости от статуса отображения. *Не выводит информацию на все графики в проекте", "Минимум/Максимум:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "ЛВД: ошибка с добавлением линиий ЛВД при нескольких полях. *Добавляет на текущее активное поле", "ЛВД:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Линия: ошибка с созданием вкладки для редактирования при измененном смещении текста. *Смещение задано в рамках 'фигуры' поля графиков", "Линия:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Поля: при удалении полей в списке остается последнее из удаляемых и данные переносятся не в то поле. *Отредактировано", "Поля:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Область: при удалении области отсутствует информация о выполнении. *В инфополе отображается имя удаленной области", "Область:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Диапазон: при редактированнии уже созданной области активны кнопки 'Горизонтальный' и 'Вертикальный'. *Кнопки заблокированы при редактировании", "Диапазон:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Зеркало: при переносе данных в дереве отсутствует отображение видиммости графика. *Исправлено", "Зеркало:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Графики: при изменении кол-ва полей добавленный графики невозможно отредактировать через дерево графиков. *Исправлено", "Графики:", FontStyle.Underline, Color.Black);

            SetText(this.textBoxDescription1, "Дополнено 21.07.2026:", "Дополнено 21.07.2026:", FontStyle.Bold, Color.Black);
            SetCounter(this.textBoxDescription1, "Расчет погрешности: при автоматической замены точки на запятую в 'Начальное значение' курсор возвращался в начало. *Исправлено", "Расчет погрешности:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Расчет погрешности: при выборе графика список формировался с учетом приоритета отображения в области графиков. *Список формируется на основе дерева графиков", "Расчет погрешности:", FontStyle.Underline, Color.Black);

            SetText(this.textBoxDescription1, "Дополнено 11.08.2026:", "Дополнено 11.08.2026:", FontStyle.Bold, Color.Black);
            SetCounter(this.textBoxDescription1, "Арифметические вычисления: расширение вывода расчета скачка. *Исправлено", "Арифметические вычисления:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Маркер: добавлено отображение координат маркера в поле. *Добавлено", "Маркер:", FontStyle.Underline, Color.Black);

            SetText(this.textBoxDescription1, "Дополнено 20.08.2026:", "Дополнено 20.08.2026:", FontStyle.Bold, Color.Black);
            SetCounter(this.textBoxDescription1, "Маркер: возможность задавать координаты по оси Y в формате 'Гр Мин Сек' через пробел. *Добавлено", "Маркер:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Линия: возможность задавать координаты по оси X и Y в формате 'Гр Мин Сек' через пробел. *Добавлено", "Линия:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Диапазон: возможность задавать координаты по оси Y в формате 'Гр Мин Сек' через пробел. *Добавлено", "Диапазон:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Арифметические вычисления: корректровка расчета скачка. *Исправлено", "Арифметические вычисления:", FontStyle.Underline, Color.Black);

            //SetCounter(this.textBoxDescription1, "Загрузка данных: изменение курсора при загрузке", "Загрузка данных:", FontStyle.Underline, Color.Black);
            //SetCounter(this.textBoxDescription1, "Загрузка данных: сообщение о завершении загрузки параметров", "Загрузка данных:", FontStyle.Underline, Color.Black);
            #endregion

            #region Обновление 2.3.0 от 04.05.2026 (опубликовано)
            SetHeader(this.textBoxDescription1, "\n\nОбновление 2.3.0 от 04.05.2026", 13, Color.Blue);

            SetText(this.textBoxDescription1, "Добавлено:", "Добавлено:", FontStyle.Bold, Color.Black);
            SetCounter(this.textBoxDescription1, "Проект: сохранение/загрузка настроек полей в файл проекта", "Проект:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Интерфейс: вкладка 'Данные'", "Интерфейс:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Зеркало: дублирование осей и данных двух полей", "Зеркало:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Основное: настройки сетки поля графиков", "Основное:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Инфо панель: индикатор включения режима 'Зеркало'", "Инфо панель:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Расчет погрешности: выбор поля графиков", "Расчет погрешности:", FontStyle.Underline, Color.Black);

            SetText(this.textBoxDescription1, "Изменено:", "Изменено:", FontStyle.Bold, Color.Black);
            SetCounter(this.textBoxDescription1, "Поля: добавлено окно настоек полей вместо вкладки", "Поля:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Поля: расширены настройки полей, текущее расположение по сетке 4х4", "Поля:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Интерфейс: инструменты 'Данные' перенесены на отдельную вкладку", "Интерфейс:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Интерфейс: Экспорт данных перенесен на вкладку 'Данные'", "Интерфейс:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Расчет погрешности: Изменен интерфейс", "Расчет погрешности:", FontStyle.Underline, Color.Black);
            

            SetText(this.textBoxDescription1, "Исправлено:", "Исправлено:", FontStyle.Bold, Color.Black);
            SetCounter(this.textBoxDescription1, "Линейка: установка маркера с зажатым 'Shift' или 'Ctrl'", "Линейка:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Перекрестие: вывод данных смещенного графика (NumPad 8)", "Перекрестие:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Среднее значение: ошибка при расчете с данными, выходящимм за диапазон расчета", "Среднее значение:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Минимум/Максимум: ошибка при расчете с данными, выходящимм за диапазон расчета", "Минимум/Максимум:", FontStyle.Underline, Color.Black);
            //SetCounter(this.textBoxDescription1, "Загрузка данных: изменение курсора при загрузке", "Загрузка данных:", FontStyle.Underline, Color.Black);
            //SetCounter(this.textBoxDescription1, "Загрузка данных: сообщение о завершении загрузки параметров", "Загрузка данных:", FontStyle.Underline, Color.Black);
            #endregion

            #region Обновление 2.2.3 от 10.03.2026 (опубликовано)
            SetHeader(this.textBoxDescription1, "\n\nОбновление 2.2.3 от 21.04.2026", 13, Color.Blue);

            SetText(this.textBoxDescription1, "Добавлено:", "Добавлено:", FontStyle.Bold, Color.Black);
            SetCounter(this.textBoxDescription1, "Инструменты: новый инструмент 'Линейка'", "Инструменты:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Проект: сохранение/загрузка инструмента 'Линейка' в файл проекта", "Проект:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Маркер: отображение наименования маркера", "Маркер:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Список элементов: общая таблица всех дополнительных инструментов", "Список элементов:", FontStyle.Underline, Color.Black);

            SetText(this.textBoxDescription1, "Изменено:", "Изменено:", FontStyle.Bold, Color.Black);
            SetCounter(this.textBoxDescription1, "Линейка: режим мыши перенесен в 'Инструменты'", "Линейка:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Режим мыши: изменен вид кнопок", "Режим мыши:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Проект: загрузка более старых версий файлов проекта. При загрузке появляется сообщение о рекомендации пересохранить проект", "Проект:", FontStyle.Underline, Color.Black);

            SetText(this.textBoxDescription1, "Исправлено:", "Исправлено:", FontStyle.Bold, Color.Black);
            SetCounter(this.textBoxDescription1, "Инструменты: удаление одновременно выбранных элементов", "Инструменты:", FontStyle.Underline, Color.Black);
            //SetCounter(this.textBoxDescription1, "Загрузка данных: изменение курсора при загрузке", "Загрузка данных:", FontStyle.Underline, Color.Black);
            //SetCounter(this.textBoxDescription1, "Загрузка данных: сообщение о завершении загрузки параметров", "Загрузка данных:", FontStyle.Underline, Color.Black);
            #endregion

            #region Обновление 2.2.2 от 10.03.2026 (опубликовано)
            SetHeader(this.textBoxDescription1, "\n\nОбновление 2.2.2 от 10.03.2026", 13, Color.Blue);

            SetText(this.textBoxDescription1, "Добавлено:", "Добавлено:", FontStyle.Bold, Color.Black);
            SetCounter(this.textBoxDescription1, "Арифметические вычисления: сохранение/загрузка файла расчета в формате '*.mgrv'", "Арифметические вычисления:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Арифметические вычисления: таблица значений переменных", "Арифметические вычисления:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Арифметические вычисления: функция расчета скорости 'jump' в специальные функции", "Арифметические вычисления:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Стиль: изменение стиля программы в настройках", "Стиль:", FontStyle.Underline, Color.Black);
            
            SetCounter(this.textBoxDescription1, "Информация: больше функций и обработка ошибок в систему логгирования", "Информация:", FontStyle.Underline, Color.Black);

            SetText(this.textBoxDescription1, "Изменено:", "Изменено:", FontStyle.Bold, Color.Black);
            SetCounter(this.textBoxDescription1, "Стиль: цвет фона поля графиков", "Стиль:", FontStyle.Underline, Color.Black);

            //SetText(this.textBoxDescription1, "Исправлено:", "Исправлено:", FontStyle.Bold, Color.Black);
            //SetCounter(this.textBoxDescription1, "График: при удалении графика вкладка закрытвается", "График:", FontStyle.Underline, Color.Black);
            //SetCounter(this.textBoxDescription1, "Загрузка данных: изменение курсора при загрузке", "Загрузка данных:", FontStyle.Underline, Color.Black);
            //SetCounter(this.textBoxDescription1, "Загрузка данных: сообщение о завершении загрузки параметров", "Загрузка данных:", FontStyle.Underline, Color.Black);
            #endregion

            #region Обновление 2.2.1 от 26.01.2026 (опубликовано)
            SetHeader(this.textBoxDescription1, "\n\nОбновление 2.2.1 от 26.01.2026", 13, Color.Blue);

            SetText(this.textBoxDescription1, "Добавлено:", "Добавлено:", FontStyle.Bold, Color.Black);
            SetCounter(this.textBoxDescription1, "Области: сохранение текущего вида осей и отображение сохраненных", "Области:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Проект: сохранение и загрузка данных областей", "Проект:", FontStyle.Underline, Color.Black);

            //SetText(this.textBoxDescription1, "Изменено:", "Изменено:", FontStyle.Bold, Color.Black);
            //SetCounter(this.textBoxDescription1, "График: при удалении графика вкладка закрытвается", "График:", FontStyle.Underline, Color.Black);

            SetText(this.textBoxDescription1, "Исправлено:", "Исправлено:", FontStyle.Bold, Color.Black);
            SetCounter(this.textBoxDescription1, "График: при удалении графика вкладка закрытвается", "График:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Загрузка данных: изменение курсора при загрузке", "Загрузка данных:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Загрузка данных: сообщение о завершении загрузки параметров", "Загрузка данных:", FontStyle.Underline, Color.Black);
            #endregion

            #region Обновление 2.2.0 от 19.12.2026 (опубликовано)
            SetHeader(this.textBoxDescription1, "\n\nОбновление 2.2.0 от 19.01.2026", 13, Color.Blue);

            SetText(this.textBoxDescription1, "Добавлено:", "Добавлено:", FontStyle.Bold, Color.Black);
            SetCounter(this.textBoxDescription1, "Проект: возможность сохранения текущего состояния программы в файл проекта (формат *.grv)", "Проект:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Проект: возможность загрузки файла проекта для продолжения работы", "Проект:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Проект: общее текстовое описание проекта", "Проект:", FontStyle.Underline, Color.Black);
            
            //SetCounter(this.textBoxDescription1, "Перекрестие: отображение информации по всем видимым графикам (Numpad 8)", "Перекрестие:", FontStyle.Underline, Color.Black);

            SetText(this.textBoxDescription1, "Изменено:", "Изменено:", FontStyle.Bold, Color.Black);
            SetCounter(this.textBoxDescription1, "Цвета: начальная цветовая палитра", "Цвета:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Арифметические вычисления: расчет выполняется по самому маленькому массиву данных без выбора диапазона", "Арифметические вычисления:", FontStyle.Underline, Color.Black);

            SetText(this.textBoxDescription1, "Исправлено:", "Исправлено:", FontStyle.Bold, Color.Black);
            SetCounter(this.textBoxDescription1, "График: копирование параметров графика при дублировании на другое поле", "График:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Диапазон: возможность изменять границы диапазона во вкладке 'Диапазон'", "Диапазон:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Загрузка файла: сохранение последнего открытого формата файла", "Загрузка файла:", FontStyle.Underline, Color.Black);
            #endregion

            #region Обновление 2.1.4 от 19.12.2025 (опубликовано)
            SetHeader(this.textBoxDescription1, "\n\nОбновление 2.1.4 от 19.12.2025", 13, Color.Blue);

            //SetText(this.textBoxDescription1, "Добавлено:", "Добавлено:", FontStyle.Bold, Color.Black);
            //SetCounter(this.textBoxDescription1, "Графики: размерность параметра по осям X и Y c возможностью изменения оси X", "Графики:", FontStyle.Underline, Color.Black);
            //SetCounter(this.textBoxDescription1, "Графики: отображение точек графика", "Графики:", FontStyle.Underline, Color.Black);
            //SetCounter(this.textBoxDescription1, "Перекрестие: отображение информации по всем видимым графикам (Numpad 8)", "Перекрестие:", FontStyle.Underline, Color.Black);

            SetText(this.textBoxDescription1, "Изменено:", "Изменено:", FontStyle.Bold, Color.Black);
            SetCounter(this.textBoxDescription1, "Режим выбора: открытие вкладки настроек графика по нажатию ПКМ на график", "Режим выбора:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Арифметические вычисления: внешний вид окна, добавлена поддержка переменных", "Арифметические вычисления:", FontStyle.Underline, Color.Black);

            SetText(this.textBoxDescription1, "Исправлено:", "Исправлено:", FontStyle.Bold, Color.Black);
            SetCounter(this.textBoxDescription1, "Загрузка файла: при повторном выборе файла открывается папка последнего открытого файла", "Загрузка файла:", FontStyle.Underline, Color.Black);
            #endregion

            #region Обновление 2.1.3 от 03.12.2025 (опубликовано)
            SetHeader(this.textBoxDescription1, "\n\nОбновление 2.1.3 от 03.12.2025", 13, Color.Blue);

            SetText(this.textBoxDescription1, "Добавлено:", "Добавлено:", FontStyle.Bold, Color.Black);
            SetCounter(this.textBoxDescription1, "Графики: размерность параметра по осям X и Y c возможностью изменения оси X", "Графики:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Графики: отображение точек графика", "Графики:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Перекрестие: отображение информации по всем видимым графикам (Numpad 8)", "Перекрестие:", FontStyle.Underline, Color.Black);

            SetText(this.textBoxDescription1, "Изменено:", "Изменено:", FontStyle.Bold, Color.Black);
            SetCounter(this.textBoxDescription1, "Арифметические вычисления: кнопка вывода на график позволяет выбрать поле в котором будет создан новый график", "Арифметические вычисления:", FontStyle.Underline, Color.Black);

            SetText(this.textBoxDescription1, "Исправлено:", "Исправлено:", FontStyle.Bold, Color.Black);
            SetCounter(this.textBoxDescription1, "Размерность: некорректное считывание размерности с файла конфигурации", "Размерность:", FontStyle.Underline, Color.Black);
            #endregion


            #region Обновление 2.1.2 от 20.11.2025 (опубликовано)
            SetHeader(this.textBoxDescription1, "\n\nОбновление 2.1.2 от 20.11.2025", 13, Color.Blue);

            SetText(this.textBoxDescription1, "Добавлено:", "Добавлено:", FontStyle.Bold, Color.Black);
            SetCounter(this.textBoxDescription1, "Арифметические вычисления: инструмент для выполнения различных вычислений с данными графиков", "Арифметические вычисления:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Экспорт данных: экспорт данных графиков в текстовые файлы и файл формата Excel", "Экспорт данных:", FontStyle.Underline, Color.Black);

            SetText(this.textBoxDescription1, "Изменено:", "Изменено:", FontStyle.Bold, Color.Black);
            SetCounter(this.textBoxDescription1, "Внешний вид: раздел 'Данные' во вкладке 'Инструменты'", "Внешний вид:", FontStyle.Underline, Color.Black);

            //SetText(this.textBoxDescription1, "Исправлено:", "Исправлено:", FontStyle.Bold, Color.Black);
            //SetCounter(this.textBoxDescription1, "Дублирование: повторное создание вкладки файла графика при дублировании на другое поле", "Дублирование:", FontStyle.Underline, Color.Black);
            #endregion

            #region Обновление 2.1.1 от 20.11.2025 (опубликовано)
            SetHeader(this.textBoxDescription1, "\n\nОбновление 2.1.1 от 20.11.2025", 13, Color.Blue);

            SetText(this.textBoxDescription1, "Добавлено:", "Добавлено:", FontStyle.Bold, Color.Black);
            SetCounter(this.textBoxDescription1, "Оси: вкладка настроек параметров осей", "Оси:", FontStyle.Underline, Color.Black);
            
            SetText(this.textBoxDescription1, "Изменено:", "Изменено:", FontStyle.Bold, Color.Black);
            SetCounter(this.textBoxDescription1, "Внешний вид: наименование осей перенесены на вкладку 'Оси'", "Внешний вид:", FontStyle.Underline, Color.Black);

            SetText(this.textBoxDescription1, "Исправлено:", "Исправлено:", FontStyle.Bold, Color.Black);
            SetCounter(this.textBoxDescription1, "Дублирование: повторное создание вкладки файла графика при дублировании на другое поле", "Дублирование:", FontStyle.Underline, Color.Black);
            #endregion

            #region Обновление 2.1.0 от 14.11.2025 (опубликовано)
            SetHeader(this.textBoxDescription1, "\n\nОбновление 2.1.0 от 14.11.2025", 13, Color.Blue);

            SetText(this.textBoxDescription1, "Добавлено:", "Добавлено:", FontStyle.Bold, Color.Black);
            SetCounter(this.textBoxDescription1, "Открытие трасс: открытие и добавление графиков из файлов трасс (сектор 222)", "Открытие трасс:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Анализ СС: побитовое представление слов состояний в табличном виде", "Анализ СС:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Поля графиков: возможность добавления и удаления дополнительных рабочих полей графиков (раздел 'Инструменты')", "Поля графиков:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Панель индикаторов: индикатор текущего активного поля графиков с возможностью выбора", "Панель индикаторов:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Сохранить/Печать: добавлена возможность выбора сохраняемого/печатаемого поля отдельно или совместно", "Сохранить/Печать:", FontStyle.Underline, Color.Black);

            SetText(this.textBoxDescription1, "Изменено:", "Изменено:", FontStyle.Bold, Color.Black);
            SetCounter(this.textBoxDescription1, "Загрузка файла: полоса процесса загрузки", "Загрузка файла:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Сохранить/Печать: кнопки объединены в одну", "Сохранить/Печать:", FontStyle.Underline, Color.Black);
            

            SetText(this.textBoxDescription1, "Исправлено:", "Исправлено:", FontStyle.Bold, Color.Black);
            SetCounter(this.textBoxDescription1, "Смещение графиков: перемещение точек на другой график при двойном клике", "Смещение графиков:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "ЛВД: путь к открытому файлу не сохраняется открытии файла из базы данных", "ЛВД:", FontStyle.Underline, Color.Black);

            /*  SetText(this.textBoxDescription1, "Изменено:", "Изменено:", FontStyle.Bold, Color.Black);
              SetCounter(this.textBoxDescription1, "График: последний отображенных график отображается поверх предыдущих", "График:", FontStyle.Underline, Color.Black);
              SetCounter(this.textBoxDescription1, "ЛВД: параметры линий, установленных с помощью ЛВД, можно редактировать", "ЛВД:", FontStyle.Underline, Color.Black);
              SetCounter(this.textBoxDescription1, "Инструменты: изменения параметров 'Основное', 'График', 'Маркер', 'Линия', 'Текст', 'Диапазон' применяются автоматически без подтверждения", "Инструменты:", FontStyle.Underline, Color.Black);
              SetCounter(this.textBoxDescription1, "Перекрестие: добавлен режим точечного определения координат с помощью клавиш клавиатуры и отображением информации в окне аннотаций", "Перекрестие:", FontStyle.Underline, Color.Black);
              SetCounter(this.textBoxDescription1, "Текст: изменено поле ввода текста, введена поддержка многострочного ввода", "Текст:", FontStyle.Underline, Color.Black);


              SetText(this.textBoxDescription1, "Исправлено:", "Исправлено:", FontStyle.Bold, Color.Black);
              SetCounter(this.textBoxDescription1, "Линия: работа кнопок 'Жирный', 'Курсив', 'Цвет заполнения'", "Линия:", FontStyle.Underline, Color.Black);*/
            #endregion

            #region Обновление 2.0.4 от 28.08.2025 (опубликовано)
            SetHeader(this.textBoxDescription1, "\n\nОбновление 2.0.4 от 17.10.2025", 13, Color.Blue);

            SetText(this.textBoxDescription1, "Добавлено:", "Добавлено:", FontStyle.Bold, Color.Black);
            SetCounter(this.textBoxDescription1, "Инструменты: новый инструмент 'Комментарии'", "Инструменты:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Инструменты: новый инструмент расчета погрешности выбранных параметров на выбранных участках графика", "Инструменты:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "График: добавлены поля смещения графика по осям X и Y", "График:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "График: добавлена возможность переименования файла данных в дереве параметров", "График:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Основное: добавлены поля наименования осей X и Y", "Основное:", FontStyle.Underline, Color.Black);

            SetText(this.textBoxDescription1, "Изменено:", "Изменено:", FontStyle.Bold, Color.Black);
            SetCounter(this.textBoxDescription1, "График: последний отображенных график отображается поверх предыдущих", "График:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "ЛВД: параметры линий, установленных с помощью ЛВД, можно редактировать", "ЛВД:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Инструменты: изменения параметров 'Основное', 'График', 'Маркер', 'Линия', 'Текст', 'Диапазон' применяются автоматически без подтверждения", "Инструменты:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Перекрестие: добавлен режим точечного определения координат с помощью клавиш клавиатуры и отображением информации в окне аннотаций", "Перекрестие:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Текст: изменено поле ввода текста, введена поддержка многострочного ввода", "Текст:", FontStyle.Underline, Color.Black);


            SetText(this.textBoxDescription1, "Исправлено:", "Исправлено:", FontStyle.Bold, Color.Black);
            SetCounter(this.textBoxDescription1, "Линия: работа кнопок 'Жирный', 'Курсив', 'Цвет заполнения'", "Линия:", FontStyle.Underline, Color.Black);
            #endregion


            #region Обновление 2.0.3 от 28.08.2025 (опубликовано)
            SetHeader(this.textBoxDescription1, "\n\nОбновление 2.0.3 от 28.08.2025", 13, Color.Blue);

            SetText(this.textBoxDescription1, "Добавлено:", "Добавлено:", FontStyle.Bold, Color.Black);
            SetCounter(this.textBoxDescription1, "Минимум/Максимум: расчет минимального/максимального значения параметра на выбранном участке графика", "Минимум/Максимум:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Панель индикаторов: поле для отображения индикаторов режимов работы программы", "Панель индикаторов:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Линия: добавлены настройки линии (расположение текста, смещение и поворот)", "Линия:", FontStyle.Underline, Color.Black);


            SetText(this.textBoxDescription1, "Изменено:", "Изменено:", FontStyle.Bold, Color.Black);
            SetCounter(this.textBoxDescription1, "Среднее значение: изменен элемент выбора типа расчета", "Среднее значение:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Список параметров: изменено отображение видимых и невидимых параметров", "Список параметров:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "ЛВД: устанавливаемые линии ЛВД на график не интеракивны (нельзя перемещать)", "ЛВД:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Диапазон: настроена работа прозрачности", "Диапазон:", FontStyle.Underline, Color.Black);
            
            SetText(this.textBoxDescription1, "Исправлено:", "Исправлено:", FontStyle.Bold, Color.Black);
            SetCounter(this.textBoxDescription1, "Линия: работа кнопок 'Жирный', 'Курсив', 'Цвет заполнения'", "Линия:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "График: при нажатии на график не увеличивает толщину линии", "График:", FontStyle.Underline, Color.Black);
            #endregion

            #region Обновление 2.0.2 от 26.08.2025 (опубликовано)
            SetHeader(this.textBoxDescription1, "\n\nОбновление 2.0.2 от 26.08.2025", 13, Color.Blue);

            SetText(this.textBoxDescription1, "Добавлено:", "Добавлено:", FontStyle.Bold, Color.Black);
            SetCounter(this.textBoxDescription1, "Справка: добавлена справочная информация о работе с программой", "Справка:", FontStyle.Underline, Color.Black);
            //*SetCounter(this.textBoxDescription1, "Диапазон: поле для отображения величины выбранного диапазона", "Диапазон:", FontStyle.Underline, Color.Black);

            SetText(this.textBoxDescription1, "Изменено:", "Изменено:", FontStyle.Bold, Color.Black);
            SetCounter(this.textBoxDescription1, "Разница значений: изменен расчет значений по модулю", "Разница значений:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Разница значений: перечень маркеров обновляется при открытии выпадающего списка", "Разница значений:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Среднее значение: перечень маркеров обновляется при открытии выпадающего списка", "Среднее значение:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Маркер: изменен элемент выбора типа маркера и добавлены новые типы", "Маркер:", FontStyle.Underline, Color.Black);

            // SetText(this.textBoxDescription1, "Исправлено:", "Исправлено:", FontStyle.Bold, Color.Black);
            #endregion


            #region Обновление 2.0.1 от 21.08.2025 (опубликовано)
            SetHeader(this.textBoxDescription1, "\n\nОбновление 2.0.1 от 21.08.2025", 13, Color.Blue);

            SetText(this.textBoxDescription1, "Добавлено:", "Добавлено:", FontStyle.Bold, Color.Black);
            SetCounter(this.textBoxDescription1, "Диапазон: возможность установки цветового диапазона по горизонтали или вертикали", "Диапазон:", FontStyle.Underline, Color.Black);
            SetCounter(this.textBoxDescription1, "Конвертер: преобразование параметров в различные единицы измерения", "Конвертер:", FontStyle.Underline, Color.Black);

            SetText(this.textBoxDescription1, "Изменено:", "Изменено:", FontStyle.Bold, Color.Black);
            SetCounter(this.textBoxDescription1, "Загрузка файлов: список загруженных файлов в виде дерева с наименование файла из которого загружены параметры", "Загрузка файлов:", FontStyle.Underline, Color.Black);

            SetText(this.textBoxDescription1, "Исправлено:", "Исправлено:", FontStyle.Bold, Color.Black);
            SetCounter(this.textBoxDescription1, "Загрузка файлов: автоматическое добавление индекса к наименованию параметра при загрузке", "Загрузка файлов:", FontStyle.Underline, Color.Black);
            //Не отработано!!! SetCounter(richTextBox1, "Проект: открытие более старых версий", "Проект:", FontStyle.Underline, Color.Black);
            //Не отработано!!! SetCounter(richTextBox1, "Проект: закрытие более старых версий с преобразованием в последнюю версию", "Проект:", FontStyle.Underline, Color.Black);
            #endregion


            #region Обновление 1.4.4 от 16.05.2024 (опубликовано)
            /*
            SetHeader(richTextBox1, "\n\nОбновление 1.4.4 от 20.12.2024", 13, Color.Blue);

            SetText(richTextBox1, "Добавлено:", "Добавлено:", FontStyle.Bold, Color.Black);
            SetCounter(richTextBox1, "Открытие файла: возможность установки программы GraphViewer в качестве основной для файлов с расширением *.csv", "Открытие файла:", FontStyle.Underline, Color.Black);
            SetCounter(richTextBox1, "Буфер обмена: формирование буфера данных для передачи в другое приложение", "Буфер обмена:", FontStyle.Underline, Color.Black);
            SetCounter(richTextBox1, "Данные: 'Диапазон точек'. Формирование таблицы данных графиков по указанному интервалу", "Данные:", FontStyle.Underline, Color.Black);

            SetText(richTextBox1, "Изменено:", "Изменено:", FontStyle.Bold, Color.Black);
            SetCounter(richTextBox1, "Лог: изменен внешний вид окна логирования", "Лог:", FontStyle.Underline, Color.Black);

            SetText(richTextBox1, "Исправлено:", "Исправлено:", FontStyle.Bold, Color.Black);
            SetCounter(richTextBox1, "Аннотации: корректировка аннотаций после удаления одной или нескольких. Настроена отметка ID", "Аннотации:", FontStyle.Underline, Color.Black);
            //Не отработано!!! SetCounter(richTextBox1, "Проект: открытие более старых версий", "Проект:", FontStyle.Underline, Color.Black);
            //Не отработано!!! SetCounter(richTextBox1, "Проект: закрытие более старых версий с преобразованием в последнюю версию", "Проект:", FontStyle.Underline, Color.Black);
            #endregion

            #region Исправление 1.4.3 от 22.12.2023 (опубликовано)
            SetHeader(richTextBox1, "\n\nИсправления 1.4.3 от 22.12.2023", 13, Color.Blue);

            SetText(richTextBox1, "Добавлено:", "Добавлено:", FontStyle.Bold, Color.Black);
            SetCounter(richTextBox1, "Погрешность: дополнительный расчет для преобразования итоговой величины", "Погрешность:", FontStyle.Underline, Color.Black);
            SetCounter(richTextBox1, "Настройки: очистка списка 'Последние файлы'", "Настройки:", FontStyle.Underline, Color.Black);

            SetText(richTextBox1, "Изменено:", "Изменено:", FontStyle.Bold, Color.Black);
            SetCounter(richTextBox1, "Погрешность: сохранение 'Дополнительный расчет' в файл результата", "Погрешность:", FontStyle.Underline, Color.Black);
            SetCounter(richTextBox1, "Отчеты: очистка папки сохранения отчета после добавления в базу", "Отчеты:", FontStyle.Underline, Color.Black);
            SetCounter(richTextBox1, "Отчеты: тип добавляемых файлов изменен на 'Все типы'", "Отчеты:", FontStyle.Underline, Color.Black);
            SetCounter(richTextBox1, "Отчеты: в списке файлов отчета добавлено отображение тип файла", "Отчеты:", FontStyle.Underline, Color.Black);
            SetCounter(richTextBox1, "Последние файлы: при наведении отображается полный путь к файлу", "Последние файлы:", FontStyle.Underline, Color.Black);
            SetCounter(richTextBox1, "Окно логирования: разделение информации по категориям", "Окно логирования:", FontStyle.Underline, Color.Black);

            SetText(richTextBox1, "Исправлено:", "Исправлено:", FontStyle.Bold, Color.Black);
            SetCounter(richTextBox1, "Отчеты: ошибка при печати отчета файла Excel и графиков", "Отчеты:", FontStyle.Underline, Color.Black);
            SetCounter(richTextBox1, "Системное расположение: автоматическое создание папки 'PathSave' при ее отсутствии", "Системное расположение:", FontStyle.Underline, Color.Black);
            SetCounter(richTextBox1, "Компоновка: ошибка выбора файла после удаления панели", "Компоновка:", FontStyle.Underline, Color.Black);
            //Не отработано!!! SetCounter(richTextBox1, "Проект: открытие более старых версий", "Проект:", FontStyle.Underline, Color.Black);
            //Не отработано!!! SetCounter(richTextBox1, "Проект: закрытие более старых версий с преобразованием в последнюю версию", "Проект:", FontStyle.Underline, Color.Black);
            #endregion

            #region Исправление 1.4.2 от 27.10.2023 (опубликовано)
            SetHeader(richTextBox1, "\n\nИсправления 1.4.2 от 27.10.2023", 13, Color.Blue);
            
            SetText(richTextBox1, "Исправлено:", "Исправлено:", FontStyle.Bold, Color.Black);
            SetCounter(richTextBox1, "Сохранение картинки: окно изменение пути сохранения картинки", "Сохранение картинки:", FontStyle.Underline, Color.Black);
            SetCounter(richTextBox1, "Настройки: обновление таблицы 'Системное расположение' при открытии настроек", "Настройки:", FontStyle.Underline, Color.Black);
            #endregion

            #region Исправление 1.4.1 от 20.09.2023 (опубликовано)
            SetHeader(richTextBox1, "\n\nИсправления 1.4.1 от 20.09.2023", 13, Color.Blue);
            SetText(richTextBox1, "Добавлено:", "Добавлено:", FontStyle.Bold, Color.Black);
            SetCounter(richTextBox1, "Взаимодействие аннотаций: возможность выбрать установленную аннотацию для последующей корректировки", "Взаимодействие аннотаций:", FontStyle.Underline, Color.Black);
            
            SetText(richTextBox1, "Изменено:", "Изменено:", FontStyle.Bold, Color.Black);
            SetCounter(richTextBox1, "Погрешность: убрано преобразование величин при сохранении расчетов", "Погрешность:", FontStyle.Underline, Color.Black);
            SetCounter(richTextBox1, "Обрезка графиков: 'Обрезать до' по умолчанию устанавливается последняя точка графика", "Обрезка графиков:", FontStyle.Underline, Color.Black);
            SetCounter(richTextBox1, "Обрезка графиков: при добавлении графиков в таблицу, таблица не очищается", "Обрезка графиков:", FontStyle.Underline, Color.Black);
            SetCounter(richTextBox1, "Интерфейс: панель инструментов перенесена и закреплена в нижней панели", "Интерфейс:", FontStyle.Underline, Color.Black);

            SetText(richTextBox1, "Исправлено:", "Исправлено:", FontStyle.Bold, Color.Black);
            SetCounter(richTextBox1, "Структура файла проекта: цвет точки при автосохранении", "Структура файла проекта:", FontStyle.Underline, Color.Black);
            #endregion

            #region Обновление 1.4.0 от 07.09.2023 (опубликовано)
            SetHeader(richTextBox1, "\n\nОбновление 1.4.0 от 07.09.2023", 13, Color.Blue);
            SetText(richTextBox1, "Добавлено:", "Добавлено:", FontStyle.Bold, Color.Black);
            SetCounter(richTextBox1, "Линия: возможность корректировать цвет и положение текста подписи линии, многострочность текста", "Линия:", FontStyle.Underline, Color.Black);
            SetCounter(richTextBox1, "Точка: возможность корректировать цвет и положение текста подписи точки, многострочность текста", "Точка:", FontStyle.Underline, Color.Black);
            SetCounter(richTextBox1, "Данные: новый инструмент 'Математические операции'", "Данные:", FontStyle.Underline, Color.Black);
            
            SetText(richTextBox1, "Изменено:", "Изменено:", FontStyle.Bold, Color.Black);
            SetCounter(richTextBox1, "Структура файла проекта: добавлена информация по измененным инструментам", "Структура файла проекта:", FontStyle.Underline, Color.Black);
            SetCounter(richTextBox1, "Автосохранение проекта: при закрытии несохраненного сеанса программы в открывающемся окне добавлена кнопка 'Отменить', для прерывания закрытия программы и продолжения работы", "Автосохранение проекта:", FontStyle.Underline, Color.Black);
            SetCounter(richTextBox1, "Инструменты: изменен интерфейс инструментов, разделение параметров по категориям", "Инструменты:", FontStyle.Underline, Color.Black);
            SetCounter(richTextBox1, "Данные: изменен интерфейс некоторых данных, разделение по категориям", "Данные:", FontStyle.Underline, Color.Black);

            SetText(richTextBox1, "Исправлено:", "Исправлено:", FontStyle.Bold, Color.Black);
            SetCounter(richTextBox1, "Обрезка графиков: завершение режима редактирования таблицы перед расчетом", "Обрезка графиков:", FontStyle.Underline, Color.Black);
            SetCounter(richTextBox1, "ЛВД: вывод на экран режима 27V", "ЛВД:", FontStyle.Underline, Color.Black);
            SetCounter(richTextBox1, "Окно графиков: отображение формата времени и пути к файлу данных", "Окно графиков:", FontStyle.Underline, Color.Black);
            SetCounter(richTextBox1, "Расчет погрешностей: ошибка с выбором диапазона расчета ошибки", "Расчет погрешностей:", FontStyle.Underline, Color.Black);
            #endregion

            #region Исправление 1.3.1 от 09.06.2023 (опубликовано)
            SetHeader(richTextBox1, "\n\nИсправления 1.3.1 от 09.08.2023", 13, Color.Blue);
            SetText(richTextBox1, "Добавлено:", "Добавлено:", FontStyle.Bold, Color.Black);
            SetCounter(richTextBox1, "Обрезка графиков: добавлена возможность установки индексов 'Обрезать от' и 'Обрезать до' через контектное меню", "Обрезка графиков:", FontStyle.Underline, Color.Black);
            SetCounter(richTextBox1, "Обрезка графиков: добавлена возможность очистки таблицы", "Обрезка графиков:", FontStyle.Underline, Color.Black);
            SetText(richTextBox1, "Изменено:", "Изменено:", FontStyle.Bold, Color.Black);
            SetCounter(richTextBox1, "Погрешность: убрано преобразование величин при сохранении расчетов", "Погрешность:", FontStyle.Underline, Color.Black);
            SetCounter(richTextBox1, "Обрезка графиков: 'Обрезать до' по умолчанию устанавливается последняя точка графика", "Обрезка графиков:", FontStyle.Underline, Color.Black);
            SetCounter(richTextBox1, "Обрезка графиков: при добавлении графиков в таблицу, таблица не очищается", "Обрезка графиков:", FontStyle.Underline, Color.Black);
            SetText(richTextBox1, "Исправлено:", "Исправлено:", FontStyle.Bold, Color.Black);
            SetCounter(richTextBox1, "Последние файлы: исправлено пропадание из списка файлов при повторном открытии одного и того же файла", "Последние файлы:", FontStyle.Underline, Color.Black);
            #endregion
            
            #region Обновление 1.3.1 от 13.06.2023 (опубликовано)
            SetHeader(richTextBox1, "\n\nОбновление 1.3.1 от 04.08.2023", 13, Color.Green);
            SetText(richTextBox1, "Добавлено:", "Добавлено:", FontStyle.Bold, Color.Black);
            SetCounter(richTextBox1, "Настройки: в конфигураторе добавлена возможность записывать наименование ключа вручную", "Настройки:", FontStyle.Underline, Color.Black);
            SetCounter(richTextBox1, "Общее: добавлены горячие клавиши для открытия окон", "Общее:", FontStyle.Underline, Color.Black);
            SetCounter(richTextBox1, "Данные: расчет погрешности добавленных графиков в указанных диапазонах", "Данные:", FontStyle.Underline, Color.Black);

            SetText(richTextBox1, "Изменено:", "Изменено:", FontStyle.Bold, Color.Black);
            SetCounter(richTextBox1, "Легенда: изменены параметры 'Размер' и 'Толщина рамки' с текстового поля на выпадающий список", "Легенда:", FontStyle.Underline, Color.Black);
            SetCounter(richTextBox1, "Заметки: изменены параметры 'Размер' с текстового поля на выпадающий список", "Заметки:", FontStyle.Underline, Color.Black);
            SetCounter(richTextBox1, "Область: изменены параметры 'Размер' с текстового поля на выпадающий список", "Область:", FontStyle.Underline, Color.Black);
            SetCounter(richTextBox1, "Компоновка файла: параметр компоновки для каждого файла можно указать свой", "Компоновка файла:", FontStyle.Underline, Color.Black);

            SetText(richTextBox1, "Исправлено:", "Исправлено:", FontStyle.Bold, Color.Black);
            SetCounter(richTextBox1, "Аннотации: при удалении графика, привязанные аннотации оставались в проекте", "Аннотации:", FontStyle.Underline, Color.Black);
            SetCounter(richTextBox1, "Заметка: при изменении заметки возникала ошибка с индексом выбранной заметки", "Заметка:", FontStyle.Underline, Color.Black);
            SetCounter(richTextBox1, "Линия: при изменении линии возникала ошибка с индексом выбранной линии", "Линия:", FontStyle.Underline, Color.Black);
            SetCounter(richTextBox1, "Область: при изменении области возникала ошибка с индексом выбранной области", "Область:", FontStyle.Underline, Color.Black);
            SetCounter(richTextBox1, "Точка: при изменении точки возникала ошибка с индексом выбранной точки", "Точка:", FontStyle.Underline, Color.Black);
            SetCounter(richTextBox1, "Конвертер: при преобразовании из 'рад' в '⁰' не менялось значение размерности у параметра", "Конвертер:", FontStyle.Underline, Color.Black);
            SetCounter(richTextBox1, "Компоновка файла: при наведении на 'Меню' после добавления поля, окно скрывалось", "Компоновка файла:", FontStyle.Underline, Color.Black);
            SetCounter(richTextBox1, "Окно графиков: при открытии контекстного меню окно прятолось", "Окно графиков:", FontStyle.Underline, Color.Black);

            #endregion

            #region Обновление 1.3.0 от 18.07.2023 (опубликовано)
            SetHeader(richTextBox1, "\n\nОбновление до версии 1.3.0 от 18.07.2023", 13, Color.Green);
            SetText(richTextBox1, "Важное: Переход на платформу .NET Frameworks версии 4.5", "Важное:", FontStyle.Bold, Color.Black);
            SetText(richTextBox1, "Добавлено:", "Добавлено:", FontStyle.Bold, Color.Black);
            SetCounter(richTextBox1, "Возможность добавления параметра относительно другого (указанного) параметра");
            SetCounter(richTextBox1, "Возможность подписи осей по наименованию параметров");
            SetText(richTextBox1, "Изменено:", "Изменено:", FontStyle.Bold, Color.Black);            
            SetCounter(richTextBox1, "Интерфейс окна параметра загрузок: изменен внешний вид, добавлены элементы для выбора параметра по оси X", "Интерфейс окна параметра загрузок:", FontStyle.Underline, Color.Black);
            SetCounter(richTextBox1, "Интерфейс окна параметра загрузок: изменен внешний вид, добавлены элементы для режима подписи оси Y", "Интерфейс окна параметра загрузок:", FontStyle.Underline, Color.Black);
            SetCounter(richTextBox1, "Структура файла проекта: добавлена информация по подписям осей", "Структура файла проекта:", FontStyle.Underline, Color.Black);
            SetCounter(richTextBox1, "Окно настроек осей: добавлено поле 'Обозначение' для отображения в списке осей", "Окно настроек осей:", FontStyle.Underline, Color.Black);
            SetText(richTextBox1, "Исправлено:", "Исправлено:", FontStyle.Bold, Color.Black);
            SetCounter(richTextBox1, "Аннотации: при привязке графика на другую ось, аннотации оставались на старой", "Аннотации:", FontStyle.Underline, Color.Black);
            SetCounter(richTextBox1, "Легенда: при открытии окна настроек поле 'Шрифт' не заполнялось", "Легенда:", FontStyle.Underline, Color.Black);
            SetCounter(richTextBox1, "Проект: исправлена ошибка при открытии старых версий файлов", "Проект:", FontStyle.Underline, Color.Black);

            #endregion

            #region Исправление 1.2.2 от 13.06.2023 (опубликовано)
            SetHeader(richTextBox1, "\n\nИсправления 1.2.2 от 13.06.2023", 13, Color.Blue);
            SetText(richTextBox1, "Добавлено:", "Добавлено:", FontStyle.Bold, Color.Black);
            SetCounter(richTextBox1, "Возможность добавления/изменения/удаления типа загружаемых файлов в настройках программы");
            SetText(richTextBox1, "Изменено:", "Изменено:", FontStyle.Bold, Color.Black);
            SetCounter(richTextBox1, "Отчеты: при удалении графика из отчета, также удаляются данные из таблицы данных к этому графику", "Отчеты:", FontStyle.Underline, Color.Black);
            SetCounter(richTextBox1, "Автосохранение проекта: при отсутсвии проекта и установки флажка на автосохранение, предлагается сохранить сеанс работы в проект " +
                "с выбором имени и месте сохранения", "Автосохранение проекта:", FontStyle.Underline, Color.Black);
            SetCounter(richTextBox1, "Последние открытые файлы: введен контроль наличия файла по сохраненному пути", "Последние открытые файлы:", FontStyle.Underline, Color.Black);
            SetCounter(richTextBox1, "Интерфейс основоного окна: изменен цвет основного окна (тестовая версия, при отсутствии замечаний в эту же гамму будут переделаны все окна)", "Интерфейс основоного окна:", FontStyle.Underline, Color.Black);
            SetCounter(richTextBox1, "Интерфейс основоного окна: перемещены некоторые элементы информационной панели в правую часть окна", "Интерфейс основоного окна:", FontStyle.Underline, Color.Black);
            SetCounter(richTextBox1, "Интерфейс основоного окна: добавлены индикаторы статуса включения автосохранения и резервной копии с указанием количества копий", "Интерфейс основоного окна:", FontStyle.Underline, Color.Black);
            SetCounter(richTextBox1, "Минимум/Максимум: изменен интерфейс окна, изменен способ выбора графика, оптимизирована логика работы", "Минимум/Максимум:", FontStyle.Underline, Color.Black);
            SetCounter(richTextBox1, "Среднее значение: изменен интерфейс окна, изменен способ выбора графика, оптимизирована логика работы", "Среднее значение:", FontStyle.Underline, Color.Black);
            SetCounter(richTextBox1, "Тренд: изменен интерфейс окна, изменен способ выбора графика, оптимизирована логика работы", "Тренд:", FontStyle.Underline, Color.Black);
            #endregion

            #region Исправление 1.2.2 от 01.06.2023 (опубликовано)
            SetHeader(richTextBox1, "\n\nИсправления 1.2.2 от 01.06.2023", 13, Color.Blue);
            SetText(richTextBox1, "Изменено:", "Изменено:", FontStyle.Bold, Color.Black);
            SetCounter(richTextBox1, "В контекстное меню графиков возвращена функция 'К нулю'");
            SetCounter(richTextBox1, "В окнах инструментов (графики, оси, линия и др.) добавлен текст описания");           
            #endregion

            #region Обновление 1.2.1 от 15.05.2023 (опубликовано)
            SetHeader(richTextBox1, "\n\nОбновление до версии 1.2.1 от 15.05.2023", 13, Color.Green);
            SetText(richTextBox1, "Добавлено:", "Добавлено:", FontStyle.Bold, Color.Black);
            SetCounter(richTextBox1, "Отображение последних открытых файлов (до 6)");
            SetCounter(richTextBox1, "Возможность установки автосохранение файла проекта");
            SetCounter(richTextBox1, "Возможность автоматического создания резервной копии проекта");
            SetCounter(richTextBox1, "При сохранении графика возможность установить автоматическое наименование файла по легенде");
            SetCounter(richTextBox1, "В настройках параметр 'PathServer' для работы вне сети");
            SetCounter(richTextBox1, "Оформление отчета в Excel с сохранением в архив и печатью на принтер");
            SetCounter(richTextBox1, "Справка - 'Сообщить об ошибке'");

            SetText(richTextBox1, "Изменено:", "Изменено:", FontStyle.Bold, Color.Black);
            SetCounter(richTextBox1, "Структура файла проекта с версии 1.2.1");
            SetCounter(richTextBox1, "В параметрах графика добавлено поле 'Размерность'");
            SetCounter(richTextBox1, "Данные ЛВД - отображаются режимы на графике, а также ЛВД целиком в таблице");
            SetCounter(richTextBox1, "Окно сохранения графика (Ctrl+S) - Внешний вид");
            SetCounter(richTextBox1, "Окно сохранения графика (Ctrl+S) - При нахождении файла с существующим именем дополнительно устанавливается счет");
            SetCounter(richTextBox1, "Контекстное меню в окне аннотаций и графиков ('Видимость')");
            SetCounter(richTextBox1, "В настройках - Вкладка 'Основное'");

            SetText(richTextBox1, "Исправлено:", "Исправлено:", FontStyle.Bold, Color.Black);
            SetCounter(richTextBox1, "Оптимизирована загрузка и сохранение файла проекта и параметров графиков (уменьшено потребление ОЗУ)");
            SetCounter(richTextBox1, "Данные (среднее значение, минимум/максимум, тренд) 'По текущему виду' не пересчитывались значения при перемещении графика");
            SetCounter(richTextBox1, "Контроль текущего открытого проекта");
            SetCounter(richTextBox1, "Обрезка графика - при установке 'До' значения последнего индекса появлялась ошибка и не обрезало больше одного графика");
            SetCounter(richTextBox1, "Обрезка графика - новые графики получают информацию о размерности от исходного");
            SetCounter(richTextBox1, "При изменении привязки оси графика в список добавлялись дубликаты");
            */
            #endregion

            this.textBoxDescription1.SelectionStart = 0;
            this.textBoxDescription1.SelectionLength = 0;
        }

        Font setFont(float size, System.Drawing.FontStyle style)
        { return new System.Drawing.Font("Microsoft Sans Serif", size, style, System.Drawing.GraphicsUnit.Point, ((byte)(204))); }

        /// <summary>
        /// Заголовок в KryptonRichTextBox
        /// </summary>
        /// <param name="rtb">KryptonRichTextBox</param>
        /// <param name="str">Содержимое заголовка</param>
        /// <param name="fontSize">Размер шрифта</param>
        /// <param name="col">Цвет заголовка</param>
        void SetHeader(KryptonRichTextBox rtb, string str, float fontSize, Color col)
        {
            int x = rtb.Text.Length;
            rtb.AppendText(str + "\n");
            rtb.Select(rtb.Text.IndexOf(str, x), str.Length);
            rtb.SelectionFont = setFont(fontSize, FontStyle.Bold);
            rtb.SelectionColor = col;
        }

        /// <summary>
        /// Добавление обычного текста с начальным переходом на новую строку(черный, 12)
        /// </summary>
        /// <param name="rtb">KryptonRichTextBox</param>
        /// <param name="str">Содержимое текста</param>
        void SetText(KryptonRichTextBox rtb, string str)
        {
            int x = rtb.Text.Length - 1;
            rtb.AppendText("\n" + str);
            rtb.Select(rtb.Text.IndexOf(str, x), str.Length);
            rtb.SelectionFont = setFont(12, FontStyle.Regular);
            rtb.SelectionColor = Color.Black;
        }

        /// <summary>
        /// Добавление обычного текста с начальным переходом на новую строку с указанием части текста с другим цветом
        /// </summary>
        /// <param name="rtb">KryptonRichTextBox</param>
        /// <param name="text">Содержимое текста</param>
        /// <param name="custText">Часть текста для выделения цветом</param>
        /// <param name="col">Цвет выделения</param>
        void SetText(KryptonRichTextBox rtb, string text, string custText, FontStyle style, Color col)
        {
            int x = rtb.Text.Length - 1;
            rtb.AppendText("\n" + text);
            rtb.Select(rtb.Text.IndexOf(text), text.Length);
            rtb.SelectionFont = setFont(12, style);//FontStyle.Regular);
            rtb.SelectionColor = Color.Black;

            rtb.Select(rtb.Text.IndexOf(custText, x), custText.Length);
            rtb.SelectionFont = setFont(12, style);
            rtb.SelectionColor = col;
        }

        /// <summary>
        /// Добавление текста списка с начальным переходом на новую строку и 2 табуляцией
        /// </summary>
        /// <param name="rtb">KryptonRichTextBox</param>
        /// <param name="text">Содержимое текста</param>
        void SetCounter(KryptonRichTextBox rtb, string text)
        {
            int x = rtb.Text.Length - 1;
            rtb.AppendText("\n\t• " + text);
            rtb.Select(rtb.Text.IndexOf(text), text.Length);
            rtb.SelectionFont = setFont(12, FontStyle.Regular);
            rtb.SelectionColor = Color.Black;
        }

        /// <summary>
        /// Добавление текста списка с начальным переходом на новую строку и 2 табуляцией с указанием части текста с другим цветом
        /// </summary>
        /// <param name="rtb">KryptonRichTextBox</param>
        /// <param name="text">Содержимое текста</param>
        /// <param name="custText">Часть текста для выделения цветом</param>
        /// <param name="col">Цвет выделения</param>
        void SetCounter(KryptonRichTextBox rtb, string text, string custText, FontStyle style, Color col)
        {
            int x = rtb.Text.Length - 1;
            rtb.AppendText("\n\t• " + text);
            rtb.Select(rtb.Text.IndexOf(text), text.Length);
            rtb.SelectionFont = setFont(12, FontStyle.Regular);
            rtb.SelectionColor = Color.Black;

            rtb.Select(rtb.Text.IndexOf(custText, x), custText.Length);
            rtb.SelectionFont = setFont(12, style);
            rtb.SelectionColor = col;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.isInfoPanel = !checkBox1.Checked;
            Properties.Settings.Default.Save();
        }


        #region Методы доступа к атрибутам сборки

        public string AssemblyTitle
        {
            get
            {
                object[] attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyTitleAttribute), false);
                if (attributes.Length > 0)
                {
                    AssemblyTitleAttribute titleAttribute = (AssemblyTitleAttribute)attributes[0];
                    if (titleAttribute.Title != "")
                    {
                        return titleAttribute.Title;
                    }
                }
                return System.IO.Path.GetFileNameWithoutExtension(Assembly.GetExecutingAssembly().CodeBase);
            }
        }

        public string AssemblyVersion
        {
            get
            {
                return Assembly.GetExecutingAssembly().GetName().Version.ToString();
            }
        }

        public string AssemblyDescription
        {
            get
            {
                object[] attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyDescriptionAttribute), false);
                if (attributes.Length == 0)
                {
                    return "";
                }
                return ((AssemblyDescriptionAttribute)attributes[0]).Description;
            }
        }

        public string AssemblyProduct
        {
            get
            {
                object[] attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyProductAttribute), false);
                if (attributes.Length == 0)
                {
                    return "";
                }
                return ((AssemblyProductAttribute)attributes[0]).Product;
            }
        }

        public string AssemblyCopyright
        {
            get
            {
                object[] attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyCopyrightAttribute), false);
                if (attributes.Length == 0)
                {
                    return "";
                }
                return ((AssemblyCopyrightAttribute)attributes[0]).Copyright;
            }
        }

        public string AssemblyCompany
        {
            get
            {
                object[] attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyCompanyAttribute), false);
                if (attributes.Length == 0)
                {
                    return "";
                }
                return ((AssemblyCompanyAttribute)attributes[0]).Company;
            }
        }
        #endregion
    }
}

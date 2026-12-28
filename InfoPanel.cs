using Krypton.Toolkit;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows.Forms;

namespace Gyro2
{
    public partial class InfoPanel : KryptonForm
    {
        public InfoPanel()
        {
            InitializeComponent();
        }

        private void InfoPanel_Load(object sender, EventArgs e)
        {
            checkBox1.Checked = !Properties.Settings.Default.isInfoPanel;
            richTextBox1.Clear();

            #region Важное сообщение перед информацией
            SetHeader(richTextBox1, "Добро пожаловать в GraphViewer версии 2.0", 14, Color.Red);
            SetText(richTextBox1, "");
            SetHeader(richTextBox1, "\n\nЧто нового:", 13, Color.Blue);
            #endregion

            #region Обновление 2.0.1 от 21.08.2025 (опубликовано)
            SetHeader(richTextBox1, "\n\nОбновление 2.0.1 от 21.08.2025", 13, Color.Blue);

            SetText(richTextBox1, "Добавлено:", "Добавлено:", FontStyle.Bold, Color.Black);
            SetCounter(richTextBox1, "Диапазон: возможность установки цветового диапазона по горизонтали или вертикали", "Диапазон:", FontStyle.Underline, Color.Black);
            SetCounter(richTextBox1, "Конвертер: преобразование параметров в различные единицы измерения", "Конвертер:", FontStyle.Underline, Color.Black);
            
            SetText(richTextBox1, "Изменено:", "Изменено:", FontStyle.Bold, Color.Black);
            SetCounter(richTextBox1, "Загрузка файлов: список загруженных файлов в виде дерева с наименование файла из которого загружены параметры", "Загрузка файлов:", FontStyle.Underline, Color.Black);

            SetText(richTextBox1, "Исправлено:", "Исправлено:", FontStyle.Bold, Color.Black);
            SetCounter(richTextBox1, "Загрузка файлов: автоматическое добавление индекса к наименованию параметра при загрузке", "Загрузка файлов:", FontStyle.Underline, Color.Black);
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

            richTextBox1.SelectionStart = 0;
            richTextBox1.SelectionLength = 0;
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
            rtb.Select(rtb.Text.IndexOf(str,x), str.Length);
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
            rtb.AppendText("\n"+text);
            rtb.Select(rtb.Text.IndexOf(text), text.Length);
            rtb.SelectionFont = setFont(12, style);//FontStyle.Regular);
            rtb.SelectionColor = Color.Black;

            rtb.Select(rtb.Text.IndexOf(custText,x), custText.Length);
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
        void SetCounter(KryptonRichTextBox rtb, string text, string custText,FontStyle style, Color col)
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

        private void InfoPanel_FormClosing(object sender, FormClosingEventArgs e)
        {
            Dispose();
        }
    }
}

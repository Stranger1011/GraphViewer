using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gyro2.Graph
{
    public readonly struct MsgFormat
    {
        public const int f1 = 1;
        public const int f2 = 2;
        public const int f3 = 3;
        public const int f4 = 4;
        public const int f5 = 5;
        public const int f6 = 6;
        public const int f7 = 7;
    }
    public readonly struct KS
    {
        public const string ks1 = "40-11";
        public const string ks2 = "40-59";
        public const string ks3 = "40-67";
        public const string ks4 = "44-20";
        public const string ks5 = "44-40";
        public const string ks6 = "44-60";
        public const string ks7 = "44-80";
    }

    

    public class BlockData
    {
        /// <summary>
        /// Первые два слова блока - МСО
        /// 15-10 - Общее число слов в блоке
        /// 9-6   - Формат сообщения
        /// 5     - Установлен бит в ОС 1
        /// 4     - Установлен бит в ОС 3
        /// 3     - Номер канала
        /// 2-0     - Код ошибки
        /// </summary>
        byte[] MSO { get; set; }

        /// <summary>
        /// Два слова - время получения сообщения в МКС с моментаь включения БЦВМ
        /// </summary>
        byte[] TimeMKS { get; set; }

        /// <summary>
        /// Блок данных сообщения (кол-во слов определяется 15-10 МСО)
        /// Состоит из КС, ОС и СД
        /// Порядок ОС (после КС или в конце сообщения форматом 9-6 МСО)
        /// </summary>
        byte[] Data { get; set; }

        /// <summary>
        /// 64разрядное слово - Время по UTC с начала эпохи 01.01.1970 00:00
        /// </summary>
        byte[] TimeUTC { get; set; }

        /// <summary>
        /// Число слов в описании блока
        /// </summary>
        byte[] WordCount { get; set; }

        /// <summary>
        /// Ключ блока (командное слово сообщения)
        /// 4011 - Команда управления "Синхронизация с СД" - 1 слово
        /// 4059 - Запись значений МКНИ (КНК) - 25 слов
        /// 4067 - Управление работой НК, выбор массива док. параметров и передача ПС значений - 7 слов
        /// 4420 - Считывание СС ИНС123, СС НК и параметров НК - 32 слова
        /// 4440, 4460, 4480 - Считывание массива док. параметров ИНС123 - 32 слова
        /// </summary>
        string BlockKey { get; set; }

        /// <summary>
        /// Наименование сообщения
        /// </summary>
        public string BlockName { get; set; }

        /// <summary>
        /// Номер формата сообщения
        /// </summary>
        public int Format { get; set; }

        /// <summary>
        /// Признак битого сообщения
        /// </summary>
        public bool isError { get; set; }

        public BlockData(byte[] mso, byte[] timeMKS, byte[] data, byte[] timeUTC, byte[] wordCount)
        {
            MSO = mso;
            TimeMKS = timeMKS;
            Data = data;
            TimeUTC = timeUTC;
            WordCount = wordCount;

            GetMsgFormat();
            CheckOS();
        }

        void GetMsgFormat()
        {
            Format = MsgFormat.f1;
        }

        void CheckOS()
        {
            switch (Format)
            {
                case 1:
                    if (BitConverter.ToString(Data, Data.Length - 2, 2) == "00-00")
                        isError = true;
                    break;
            }
        }

        public byte GetData(int index)
        {
            return Data[index];
        }

        public short GetData1(int index)
        {
            return (short)Data[index];
        }

        /// <summary>
        /// Получение выбранных данных 
        /// </summary>
        /// <param name="start_index">Индекс с которого начинается отчет</param>
        /// <param name="count">Кол-во слов</param>
        /// <returns></returns>
        public byte[] GetData(int start_index, int count)
        {
            byte[] res = new byte[count];
            for (int i = start_index; i < start_index + count; i++)
            {
                res[i - start_index] = Data[i];
            }

            return res;
        }

        /// <summary>
        /// Получение московского времени в DateTime
        /// </summary>
        /// <returns></returns>
        public DateTime GetTimeMsk()
        {
            DateTime date = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            date = date.AddSeconds(BitConverter.ToUInt32(TimeUTC, 0));
            return date;

           // return BitConverter.ToUInt32(TimeUTC, 0);
        }


        #region --Расшифровка блока 2 (КНК)--
        


        public double GetParam(int start_index, int countByte, string sig, double func)
        {

           // q = (uint)q;
            switch (countByte)
            {
                case 1:
                    int sig1 = GetData(start_index) ;
                    if (sig == "sig")
                        return func * sig1;
                    else
                        return func * (uint)sig1;
                    break;
                case 2:
                    int sig2 = GetData1(start_index) << 8;
                    sig2 |= GetData1(start_index + 1);

                    if (sig2 != 0)
                        sig2 = sig2;
                    if (sig == "sig")
                        return func * (Int16)sig2;
                    else
                        return func * (UInt16)sig2;
                    
                    break;
                case 4:
                    int sig4 = GetData(start_index) << 24;
                    sig4 |= GetData(start_index + 1) << 16;
                    sig4 |= GetData(start_index + 2) << 8;
                    sig4 |= GetData(start_index + 3);
                    if (sig == "sig")                    
                        return func * (Int32)sig4;                    
                    else
                        return func * (UInt32)sig4;
                    
                    break;
            }

            return start_index;
        }

        public (double, double) GetParam(int numBlock, int start_index, int countByte, int nfs, string sig, double func)
        {

            // q = (uint)q;
            switch (countByte)
            {
                case 1:
                    if ((numBlock == 5 && (GetData(65) & 0x0F) == nfs) ||(numBlock == 4 && (GetData(5) & 0x0F) == 1))
                    {
                        int sig1 = GetData(start_index);
                        if (sig == "sig")
                            return (func * sig1, double.NaN);
                        else
                            return (func * (uint)sig1, double.NaN);
                    }
                    else
                        return (double.NaN, double.NaN);
                    break;
                case 2:
                    if ((numBlock == 5 && (GetData(65) & 0x0F) == nfs) || (numBlock == 4 && (GetData(5) & 0x0F) == 1))
                    {
                        if (start_index == 64)
                        {
                            int sig21 = GetData(start_index) << 8;
                            sig21 |= GetData(start_index + 1);
                            if (sig21 > 0)
                                sig21 = sig21;
                            int sig22 = (sig21 & 0x0FFF);
                            sig22 = sig22 >> 4;
                            sig21 = sig21 >> 0x0FFF;
                            sig21 = sig21 >> 4;

                            return (func * (UInt16)sig21, func * (UInt16)sig22);
                        }
                        else
                        {
                            int sig2 = GetData(start_index) << 8;
                            sig2 |= GetData(start_index + 1);
                            if (sig == "sig")
                                return (func * (Int16)sig2, double.NaN);
                            else
                                return (func * (UInt16)sig2, double.NaN);
                        }
                    }
                    else if (numBlock == 2 && (GetData(5) & 0x0F) == 13)
                    {
                        if (start_index == 64)
                        {
                            int sig21 = GetData(start_index) << 8;
                            sig21 |= GetData(start_index + 1);
                            if (sig21 > 0)
                                sig21 = sig21;
                            int sig22 = (sig21 & 0x0FFF);
                            sig22 = sig22 >> 4;
                            sig21 = sig21 >> 0x0FFF;
                            sig21 = sig21 >> 4;

                            return (func * (UInt16)sig21, func * (UInt16)sig22);
                        }
                        else
                        {
                            int sig2 = GetData(start_index) << 8;
                            sig2 |= GetData(start_index + 1);
                            if (sig == "sig")
                                return (func * (Int16)sig2, double.NaN);
                            else
                                return (func * (UInt16)sig2, double.NaN);
                        }
                    }
                    else
                        return (double.NaN, double.NaN);
                    break;
                case 4:
                    if ((numBlock == 5 && (GetData(65) & 0x0F) == nfs) || (numBlock == 4 && (GetData(5) & 0x0F) == 1))
                    {
                        int sig4 = GetData(start_index) << 24;
                        sig4 |= GetData(start_index + 1) << 16;
                        sig4 |= GetData(start_index + 2) << 8;
                        sig4 |= GetData(start_index + 3);
                        if (sig == "sig")
                            return (func * (Int32)sig4, double.NaN);
                        else
                            return (func * (UInt32)sig4, double.NaN);
                    }
                    else if (numBlock == 2 && (GetData(5) & 0x0F) == 13)
                            {
                                int sig4 = GetData(start_index) << 24;
                                sig4 |= GetData(start_index + 1) << 16;
                                sig4 |= GetData(start_index + 2) << 8;
                                sig4 |= GetData(start_index + 3);
                                if (sig == "sig")
                                    return (func * (Int32)sig4, double.NaN);
                                else
                                    return (func * (UInt32)sig4, double.NaN);
                            }
                    else
                        return (double.NaN, double.NaN);
                    break;
            }

            return (start_index, double.NaN);
        }

        #endregion
    }


    public class TraceData
    {
        public List<BlockData> Block1 { get; set; }
        public List<BlockData> Block2 { get; set; }
        public List<BlockData> Block3 { get; set; }
        public List<BlockData> Block4 { get; set; }
        public List<BlockData> Block5 { get; set; }
        public List<BlockData> Block6 { get; set; }
        public List<BlockData> Block7 { get; set; }

        public TraceData()
        {
            Block1 = new List<BlockData>(); 
            Block2 = new List<BlockData>();
            Block3 = new List<BlockData>();
            Block4 = new List<BlockData>();
            Block5 = new List<BlockData>();
            Block6 = new List<BlockData>();
            Block7 = new List<BlockData>();


        }

        public void AddBlock(byte[] mso, byte[] timeMKS, byte[] data, byte[] timeUTC, byte[] wordCount)
        {
            switch (GetKS(data))
            {
                case KS.ks1:
                    Block1.Add(new BlockData(mso, timeMKS, data, timeUTC, wordCount) { Format = 1 }) ;
                    break;
                case KS.ks2:
                    Block2.Add(new BlockData(mso, timeMKS, data, timeUTC, wordCount) { Format = 2 });
                    break;
                case KS.ks3:
                    Block3.Add(new BlockData(mso, timeMKS, data, timeUTC, wordCount) { Format = 3 });
                    break;
                case KS.ks4:
                    Block4.Add(new BlockData(mso, timeMKS, data, timeUTC, wordCount) { Format = 4 });
                    break;
                case KS.ks5:
                    Block5.Add(new BlockData(mso, timeMKS, data, timeUTC, wordCount) { Format = 5 });
                    break;
                case KS.ks6:
                    Block6.Add(new BlockData(mso, timeMKS, data, timeUTC, wordCount) { Format = 5 });
                    break;
                case KS.ks7:
                    Block7.Add(new BlockData(mso, timeMKS, data, timeUTC, wordCount) { Format = 5 });
                    break;
            }
        }

        string GetKS(byte[] data)
        {
            return BitConverter.ToString(data, 0, 2);
        }
    }
}

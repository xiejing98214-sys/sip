using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net.Sockets;
using System.Net;
using System.Threading;
using NAudio.Wave;
using System.Drawing;
using System.IO;
using System.Collections.Specialized;
using System.Data;
using System.Collections;
using System.Reflection;
using System.Security.Cryptography;

namespace SIP
{
    public partial class Form1
    {
        #region 保存录音文件



        /// <summary>
        /// 创建保存音频文件的目录
        /// </summary>
        /// <returns></returns>
        private static void SaveFile(string id, string tel, string cmulu, int cid, List<RtpPacket> Rpk, int vol = 2)
        {
            new LogDAL().AddLog(id + "：进入语音文件方法 RPK:" + Rpk.Count + "\r\n", id);

            //DataTable dt = ToDataTableTow(Rpk);

            #region isRing 置空

            if (id == "2005")
            {
                if (isRing2005 == "0")
                {
                    return;
                }
                else
                {
                    isRing2005 = "0";
                }
            }
            else if (id == "2006")
            {
                if (isRing2006 == "0")
                {
                    return;
                }
                else
                {
                    isRing2006 = "0";
                }
            }
            else if (id == "2007")
            {
                if (isRing2007 == "0")
                {
                    return;
                }
                else
                {
                    isRing2007 = "0";
                }
            }
            else if (id == "2008")
            {
                if (isRing2008 == "0")
                {
                    return;
                }
                else
                {
                    isRing2008 = "0";
                }
            }
            else if (id == "2009")
            {
                if (isRing2009 == "0")
                {
                    return;
                }
                else
                {
                    isRing2009 = "0";
                }
            }
            else if (id == "2010")
            {
                if (isRing2010 == "0")
                {
                    return;
                }
                else
                {
                    isRing2010 = "0";
                }
            }
            else if (id == "2011")
            {
                if (isRing2011 == "0")
                {
                    return;
                }
                else
                {
                    isRing2011 = "0";
                }
            }
            else if (id == "2012")
            {
                if (isRing2012 == "0")
                {
                    return;
                }
                else
                {
                    isRing2012 = "0";
                }
            }
            else if (id == "2013")
            {
                if (isRing2013 == "0")
                {
                    return;
                }
                else
                {
                    isRing2013 = "0";
                }
            }
            else if (id == "2014")
            {
                if (isRing2014 == "0")
                {
                    return;
                }
                else
                {
                    isRing2014 = "0";
                }
            }
            else if (id == "2015")
            {
                if (isRing2015 == "0")
                {
                    return;
                }
                else
                {
                    isRing2015 = "0";
                }
            }
            else if (id == "2016")
            {
                if (isRing2016 == "0")
                {
                    return;
                }
                else
                {
                    isRing2016 = "0";
                }
            }
            else if (id == "2017")
            {
                if (isRing2017 == "0")
                {
                    return;
                }
                else
                {
                    isRing2017 = "0";
                }
            }
            else if (id == "2018")
            {
                if (isRing2018 == "0")
                {
                    return;
                }
                else
                {
                    isRing2018 = "0";
                }
            }
            else if (id == "2019")
            {
                if (isRing2019 == "0")
                {
                    return;
                }
                else
                {
                    isRing2019 = "0";
                }
            }
            else if (id == "2020")
            {
                if (isRing2020 == "0")
                {
                    return;
                }
                else
                {
                    isRing2020 = "0";
                }
            }
            //else if (id == "2021")
            //{
            //    if (isRing2021 == "0")
            //    {
            //        return;
            //    }
            //    else
            //    {
            //        isRing2021 = "0";
            //    }
            //}
            //else if (id == "2022")
            //{
            //    if (isRing2022 == "0")
            //    {
            //        return;
            //    }
            //    else
            //    {
            //        isRing2022 = "0";
            //    }
            //}
            //else if (id == "2023")
            //{
            //    if (isRing2023 == "0")
            //    {
            //        return;
            //    }
            //    else
            //    {
            //        isRing2023 = "0";
            //    }
            //}
            //else if (id == "2024")
            //{
            //    if (isRing2024 == "0")
            //    {
            //        return;
            //    }
            //    else
            //    {
            //        isRing2024 = "0";
            //    }
            //}
            //else if (id == "2025")
            //{
            //    if (isRing2025 == "0")
            //    {
            //        return;
            //    }
            //    else
            //    {
            //        isRing2025 = "0";
            //    }
            //}
            //else if (id == "2026")
            //{
            //    if (isRing2026 == "0")
            //    {

            //        return;
            //    }
            //    else
            //    {
            //        isRing2026 = "0";
            //    }
            //}
            //else if (id == "2027")
            //{
            //    if (isRing2027 == "0")
            //    {
            //        return;
            //    }
            //    else
            //    {
            //        isRing2027 = "0";
            //    }
            //}
            //else if (id == "2028")
            //{
            //    if (isRing2028 == "0")
            //    {
            //        return;
            //    }
            //    else
            //    {
            //        isRing2028 = "0";
            //    }
            //}

            else if (id == "2033")
            {
                if (isRing2033 == "0")
                {
                    return;
                }
                else
                {
                    isRing2033 = "0";
                }
            }
            else if (id == "2034")
            {
                if (isRing2034 == "0")
                {
                    return;
                }
                else
                {
                    isRing2034 = "0";
                }
            }
            else if (id == "2035")
            {
                if (isRing2035 == "0")
                {
                    return;
                }
                else
                {
                    isRing2035 = "0";
                }
            }
            else if (id == "2036")
            {
                if (isRing2036 == "0")
                {
                    return;
                }
                else
                {
                    isRing2036 = "0";
                }
            }
            //else if (id == "2037")
            //{
            //    if (isRing2037 == "0")
            //    {
            //        return;
            //    }
            //    else
            //    {
            //        isRing2037 = "0";
            //    }
            //}
            //else if (id == "2038")
            //{
            //    if (isRing2038 == "0")
            //    {
            //        return;
            //    }
            //    else
            //    {
            //        isRing2038 = "0";
            //    }
            //}
            //else if (id == "2039")
            //{
            //    if (isRing2039 == "0")
            //    {
            //        return;
            //    }
            //    else
            //    {
            //        isRing2039 = "0";
            //    }
            //}
            //else if (id == "2040")
            //{
            //    if (isRing2040 == "0")
            //    {
            //        return;
            //    }
            //    else
            //    {
            //        isRing2040 = "0";
            //    }
            //}
            else if (id == "2041")
            {
                if (isRing2041 == "0")
                {
                    return;
                }
                else
                {
                    isRing2041 = "0";
                }
            }
            else if (id == "2042")
            {
                if (isRing2042 == "0")
                {
                    return;
                }
                else
                {
                    isRing2042 = "0";
                }
            }
            else if (id == "2043")
            {
                if (isRing2043 == "0")
                {
                    return;
                }
                else
                {
                    isRing2043 = "0";
                }
            }
            else if (id == "2044")
            {
                if (isRing2044 == "0")
                {
                    return;
                }
                else
                {
                    isRing2044 = "0";
                }
            }

            else if (id == "2073")
            {
                if (isRing2073 == "0")
                {
                    return;
                }
                else
                {
                    isRing2073 = "0";
                }
            }
            else if (id == "2074")
            {
                if (isRing2074 == "0")
                {
                    return;
                }
                else
                {
                    isRing2074 = "0";
                }
            }
            else if (id == "2075")
            {
                if (isRing2075 == "0")
                {
                    return;
                }
                else
                {
                    isRing2075 = "0";
                }
            }
            else if (id == "2076")
            {
                if (isRing2076 == "0")
                {
                    return;
                }
                else
                {
                    isRing2076 = "0";
                }
            }
            else if (id == "2085")
            {
                if (isRing2085 == "0")
                {
                    return;
                }
                else
                {
                    isRing2085 = "0";
                }
            }
            else if (id == "2086")
            {
                if (isRing2086 == "0")
                {
                    return;
                }
                else
                {
                    isRing2086 = "0";
                }
            }
            else if (id == "2087")
            {
                if (isRing2087 == "0")
                {
                    return;
                }
                else
                {
                    isRing2087 = "0";
                }
            }
            else if (id == "2088")
            {
                if (isRing2088 == "0")
                {
                    return;
                }
                else
                {
                    isRing2088 = "0";
                }
            }
            //else if (id == "2101")
            //{
            //    if (isRing2101 == "0")
            //    {
            //        return;
            //    }
            //    else
            //    {
            //        isRing2101 = "0";
            //    }
            //}
            //else if (id == "2102")
            //{
            //    if (isRing2102 == "0")
            //    {
            //        return;
            //    }
            //    else
            //    {
            //        isRing2102 = "0";
            //    }
            //}
            //else if (id == "2103")
            //{
            //    if (isRing2103 == "0")
            //    {
            //        return;
            //    }
            //    else
            //    {
            //        isRing2103 = "0";
            //    }
            //}
            //else if (id == "2104")
            //{
            //    if (isRing2104 == "0")
            //    {
            //        return;
            //    }
            //    else
            //    {
            //        isRing2104 = "0";
            //    }
            //}
            else if (id == "2109")
            {
                if (isRing2109 == "0")
                {
                    return;
                }
                else
                {
                    isRing2109 = "0";
                }
            }
            else if (id == "2110")
            {
                if (isRing2110 == "0")
                {
                    return;
                }
                else
                {
                    isRing2110 = "0";
                }
            }
            else if (id == "2111")
            {
                if (isRing2111 == "0")
                {
                    return;
                }
                else
                {
                    isRing2111 = "0";
                }
            }
            else if (id == "2112")
            {
                if (isRing2112 == "0")
                {
                    return;
                }
                else
                {
                    isRing2112 = "0";
                }
            }
            //else if (id == "2121")
            //{
            //    if (isRing2121 == "0")
            //    {
            //        return;
            //    }
            //    else
            //    {
            //        isRing2121 = "0";
            //    }
            //}
            //else if (id == "2122")
            //{
            //    if (isRing2122 == "0")
            //    {
            //        return;
            //    }
            //    else
            //    {
            //        isRing2122 = "0";
            //    }
            //}
            //else if (id == "2123")
            //{
            //    if (isRing2123 == "0")
            //    {
            //        return;
            //    }
            //    else
            //    {
            //        isRing2123 = "0";
            //    }
            //}
            //else if (id == "2124")
            //{
            //    if (isRing2124 == "0")
            //    {
            //        return;
            //    }
            //    else
            //    {
            //        isRing2124 = "0";
            //    }
            //}
            else if (id == "2145")
            {
                if (isRing2145 == "0")
                {
                    return;
                }
                else
                {
                    isRing2145 = "0";
                }
            }
            else if (id == "2146")
            {
                if (isRing2146 == "0")
                {
                    return;
                }
                else
                {
                    isRing2146 = "0";
                }
            }
            else if (id == "2147")
            {
                if (isRing2147 == "0")
                {
                    return;
                }
                else
                {
                    isRing2147 = "0";
                }
            }
            else if (id == "2148")
            {
                if (isRing2148 == "0")
                {
                    return;
                }
                else
                {
                    isRing2148 = "0";
                }
            }

            else if (id == "2149")
            {
                if (isRing2149 == "0")
                {
                    return;
                }
                else
                {
                    isRing2149 = "0";
                }
            }
            else if (id == "2150")
            {
                if (isRing2150 == "0")
                {
                    return;
                }
                else
                {
                    isRing2150 = "0";
                }
            }
            else if (id == "2151")
            {
                if (isRing2151 == "0")
                {
                    return;
                }
                else
                {
                    isRing2151 = "0";
                }
            }
            else if (id == "2152")
            {
                if (isRing2152 == "0")
                {
                    return;
                }
                else
                {
                    isRing2152 = "0";
                }
            }
            else if (id == "2157")
            {
                if (isRing2157 == "0")
                {
                    return;
                }
                else
                {
                    isRing2157 = "0";
                }
            }
            else if (id == "2158")
            {
                if (isRing2158 == "0")
                {
                    return;
                }
                else
                {
                    isRing2158 = "0";
                }
            }
            else if (id == "2159")
            {
                if (isRing2159 == "0")
                {
                    return;
                }
                else
                {
                    isRing2159 = "0";
                }
            }
            else if (id == "2160")
            {
                if (isRing2160 == "0")
                {
                    return;
                }
                else
                {
                    isRing2160 = "0";
                }
            }
            //else if (id == "2161")
            //{
            //    if (isRing2161 == "0")
            //    {
            //        return;
            //    }
            //    else
            //    {
            //        isRing2161 = "0";
            //    }
            //}
            //else if (id == "2162")
            //{
            //    if (isRing2162 == "0")
            //    {
            //        return;
            //    }
            //    else
            //    {
            //        isRing2162 = "0";
            //    }
            //}
            //else if (id == "2163")
            //{
            //    if (isRing2163 == "0")
            //    {
            //        return;
            //    }
            //    else
            //    {
            //        isRing2163 = "0";
            //    }
            //}
            //else if (id == "2164")
            //{
            //    if (isRing2164 == "0")
            //    {
            //        return;
            //    }
            //    else
            //    {
            //        isRing2164 = "0";
            //    }
            //}

            else if (id == "2169")
            {
                if (isRing2169 == "0")
                {
                    return;
                }
                else
                {
                    isRing2169 = "0";
                }
            }
            else if (id == "2170")
            {
                if (isRing2170 == "0")
                {
                    return;
                }
                else
                {
                    isRing2170 = "0";
                }
            }
            else if (id == "2171")
            {
                if (isRing2171 == "0")
                {
                    return;
                }
                else
                {
                    isRing2171 = "0";
                }
            }
            else if (id == "2172")
            {
                if (isRing2172 == "0")
                {
                    return;
                }
                else
                {
                    isRing2172 = "0";
                }
            }
            //else if (id == "2173")
            //{
            //    if (isRing2173 == "0")
            //    {
            //        return;
            //    }
            //    else
            //    {
            //        isRing2173 = "0";
            //    }
            //}
            //else if (id == "2174")
            //{
            //    if (isRing2174 == "0")
            //    {
            //        return;
            //    }
            //    else
            //    {
            //        isRing2174 = "0";
            //    }
            //}
            //else if (id == "2175")
            //{
            //    if (isRing2175 == "0")
            //    {
            //        return;
            //    }
            //    else
            //    {
            //        isRing2175 = "0";
            //    }
            //}
            //else if (id == "2176")
            //{
            //    if (isRing2176 == "0")
            //    {
            //        return;
            //    }
            //    else
            //    {
            //        isRing2176 = "0";
            //    }
            //}




            #endregion

            System.Text.RegularExpressions.Regex rex =
            new System.Text.RegularExpressions.Regex(@"^\d+$");
            //result = -1;
            if (rex.IsMatch(tel))
            {
                if (tel.Length == 12 || tel.Length == 11 || tel.Length == 8 || tel.Length == 7 || tel.Length == 13)
                {
                    if (tel.Length == 12)
                    {
                        if (tel.Substring(0, 1) == "0")
                        {

                        }
                        else
                        {
                            Console.WriteLine("12位电话第一位不是0");
                            return;
                        }
                    }
                    if (tel.Length == 13)
                    {
                        if (tel.Substring(0, 2) == "86")
                        {
                            tel = tel.Substring(2, 13);
                        }
                    }
                }
                else
                {
                    Console.WriteLine("非12 11 7 8 位");
                    return;

                }

            }
            else
            {
                Console.WriteLine("不是纯数字");
                return;
            }

            //东平电召  0731和 022 开头的营销电话  不增加订单
            if (cid == 51)
            {
                if (tel.Length==11 && tel.Substring(0, 1)=="1")
                {
                    
                }
                else if (tel.Length == 12 && tel.Substring(0, 2) == "01")
                {
                    
                }
                else
                {
                    return;
                }
                //if (tel.Substring(0, 4)== "0731" || tel.Substring(0, 3) == "022")
                //{
                //    return;
                //}
            }


            string mulu = Directory.GetCurrentDirectory() + "/" + DateTime.Now.Year + DateTime.Now.Month + "/" +

DateTime.Now.Day;

            if (Directory.Exists(mulu) == false)//如果不存在就创建file文件夹
            {
                Directory.CreateDirectory(mulu);
            }

            string mulu1 = Directory.GetCurrentDirectory() + "/" + cmulu;

            if (Directory.Exists(mulu1) == false)//如果不存在就创建file文件夹
            {
                Directory.CreateDirectory(mulu1);
            }



            string filename = id + "-" + GetTimeStamp() + "-" + tel;//保存的文件名

            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);

            WaveFileWriter writer = new WaveFileWriter(mulu + "/" + filename + ".wav", wf);

            //空白1秒
            byte[] num = new byte[8000];
            for (int i = 0; i < num.Count(); i++)
            {
                num[i] = 0x0d5;
                
            }
            writer.Write(num, 0, num.Count());

            //正常的音频文件
            for (int j = 0; j < Rpk.Count; j++)
            {
                byte[] bb = Rpk[j].GetPayload();

                writer.Write(bb, 0, bb.Count());
            }
            //如果是宁阳恒运
            //if (cid == 69)
            //{
            //    //如果音频长度小于29秒
            //    if (Rpk.Count<1450)
            //    {
            //        for (int i = 0; i < (1450 - Rpk.Count) / 50; i++)
            //        {
            //            writer.Write(num, 0, num.Count());
            //        }
            //    }
            //}

            writer.Flush();
            writer.Close();

            string mmulu = "D:\\易出行V3\\网站资源\\" + cmulu + "\\"
                + DateTime.Now.Year + DateTime.Now.Month + "\\"
                + DateTime.Now.Day;

            if (Directory.Exists(mmulu) == false)//如果不存在就创建file文件夹
            {
                Directory.CreateDirectory(mmulu);
            }

            #region 声音大小

            if (cid == 84)
            {
                vol = 3;
            }
            //if (cid == 51)
            //{
            //    vol = 4;
            //}
            

            #endregion



            using (System.Diagnostics.Process pro = new System.Diagnostics.Process())
            {
                pro.StartInfo.UseShellExecute = false;
                pro.StartInfo.ErrorDialog = false;
                pro.StartInfo.RedirectStandardError = true;
                //ffmpeg -i input.wma -ab 64 -ar 22050 output.mp3 
                pro.StartInfo.FileName = AppDomain.CurrentDomain.BaseDirectory + "ffmpeg.exe";
                pro.StartInfo.Arguments = " -i " + mulu + "/" + filename + ".wav" + " -ab 32 -ar 11025 -vol " + (256 * vol) + " " +

mmulu + "\\" + filename + ".mp3";
                pro.StartInfo.CreateNoWindow = true;
                pro.Start();
                System.IO.StreamReader errorreader = pro.StandardError;
                pro.WaitForExit(1000);

            }


            //            HttpGet("http://127.0.0.1:8901/Services/GetOrder.aspx?action=PhoneAdd&&CustomerPhone=" +
            //tel + "&&CompanyID=" + cid + "&&VoiceFiles=" + cmulu + "/" + DateTime.Now.Year + "" +

            //DateTime.Now.Month + "/" + DateTime.Now.Day + "/" + filename + ".mp3&&VoiceFileMinute=" + Math.Floor(Convert.ToDouble

            //(Rpk.Count / 50) + 1).ToString(), "");
            HttpGet("http://39.98.203.122:8901/Services/GetOrder.aspx?action=PhoneAdd&&CustomerPhone=" +
       tel + "&&CompanyID=" + cid + "&&VoiceFiles=" + cmulu + "/" + DateTime.Now.Year + "" +

       DateTime.Now.Month + "/" + DateTime.Now.Day + "/" + filename + ".mp3&&VoiceFileMinute=" + Math.Floor(Convert.ToDouble

       (Rpk.Count / 50) + 1).ToString(), "");

            if (File.Exists(mulu + "/" + filename + ".wav"))
            {
                File.Delete(mulu + "/" + filename + ".wav");
            }
            new LogDAL().AddLog(id + "：完成语音文件方法 RPK:" + Rpk.Count + "\r\n", id);

        }


        /// <summary>    
        /// 将集合类转换成DataTable    
        /// </summary>    
        /// <param name="list">集合</param>    
        /// <returns></returns>    
        private static DataTable ToDataTableTow(IList list)
        {
            DataTable result = new DataTable();
            if (list.Count > 0)
            {
                PropertyInfo[] propertys = list[0].GetType().GetProperties();

                foreach (PropertyInfo pi in propertys)
                {
                    result.Columns.Add(pi.Name, pi.PropertyType);
                }
                foreach (object t in list)
                {
                    ArrayList tempList = new ArrayList();
                    foreach (PropertyInfo pi in propertys)
                    {
                        object obj = pi.GetValue(t, null);
                        tempList.Add(obj);
                    }
                    object[] array = tempList.ToArray();
                    result.LoadDataRow(array, true);
                }
            }
            return result;
        }

        /// <summary>
        /// 发送HTTP GET请求
        /// </summary>
        /// <param name="Url"></param>
        /// <param name="postDataStr"></param>
        /// <returns></returns>
        public static string HttpGet(string Url, string postDataStr)
        {
            try
            {

                new LogDAL().AddLog(Url + "\r\n", "错误日志");
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(Url + (postDataStr == "" ? "" : "?") +

postDataStr);
                request.Method = "GET";
                request.ContentType = "text/html;charset=UTF-8";

                HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                Stream myResponseStream = response.GetResponseStream();
                StreamReader myStreamReader = new StreamReader(myResponseStream, Encoding.GetEncoding("utf-8"));
                string retString = myStreamReader.ReadToEnd();
                myStreamReader.Close();
                myResponseStream.Close();

                return retString;

            }
            catch (Exception ex)
            {
                return "";
            }
        }

        #endregion

        #region helper methods
        private static uint ReadUInt32(Stream stream)
        {
            return (uint)((stream.ReadByte() << 24)
                          + (stream.ReadByte() << 16)
                          + (stream.ReadByte() << 8)
                          + (stream.ReadByte()));
        }

        private static ushort ReadUInt16(Stream stream)
        {
            return (ushort)((stream.ReadByte() << 8)
                            + (stream.ReadByte()));
        }
        #endregion

        /// <summary>
        /// 获取时间戳
        /// </summary>
        /// <returns></returns>
        public static string GetTimeStamp()
        {
            TimeSpan ts = DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, 0);
            return Convert.ToInt64(ts.TotalSeconds).ToString();
        }

        ///   <summary>
        ///   给一个字符串进行MD5加密
        ///   </summary>
        ///   <param   name="strText">待加密字符串</param>
        ///   <returns>加密后的字符串</returns>
        public static string MD5Encrypt(string strText)
        {
            string ps = "";
            MD5 md5 = MD5.Create();
            byte[] s = md5.ComputeHash(Encoding.UTF8.GetBytes(strText));
            for (int i = 0; i < s.Length; i++)
            {
                ps += s[i].ToString("x2");
            }
            return ps;
        }

    }
}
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

namespace SIP
{
    public partial class Form1
    {

        /// <summary>
        /// 2005
        /// </summary>
        static UdpClient udpclient2005 = new UdpClient(20002);
        static IPEndPoint ipendpoint2005 = null;
        static int play2005 = 0;

        /// <summary>
        /// 2006
        /// </summary>
        static UdpClient udpclient2006 = new UdpClient(20004);
        static IPEndPoint ipendpoint2006 = null;
        static int play2006 = 0;

        /// <summary>
        /// 2007
        /// </summary>
        static UdpClient udpclient2007 = new UdpClient(20006);
        static IPEndPoint ipendpoint2007 = null;
        static int play2007 = 0;
        /// <summary>
        /// 2008
        /// </summary>
        static UdpClient udpclient2008 = new UdpClient(20008);
        static IPEndPoint ipendpoint2008 = null;
        static int play2008 = 0;

        /// <summary>
        /// 2009
        /// </summary>
        static UdpClient udpclient2009 = new UdpClient(20010);
        static IPEndPoint ipendpoint2009 = null;
        static int play2009 = 0;

        /// <summary>
        /// 2010
        /// </summary>
        static UdpClient udpclient2010 = new UdpClient(20012);
        static IPEndPoint ipendpoint2010 = null;
        static int play2010 = 0;

        /// <summary>
        /// 2011
        /// </summary>
        static UdpClient udpclient2011 = new UdpClient(20014);
        static IPEndPoint ipendpoint2011 = null;
        static int play2011 = 0;

        /// <summary>
        /// 2012
        /// </summary>
        static UdpClient udpclient2012 = new UdpClient(20016);
        static IPEndPoint ipendpoint2012 = null;
        static int play2012 = 0;




        /// <summary>
        /// 2013
        /// </summary>
        static UdpClient udpclient2013 = new UdpClient(20018);
        static IPEndPoint ipendpoint2013 = null;
        static int play2013 = 0;

        /// <summary>
        /// 2014
        /// </summary>
        static UdpClient udpclient2014 = new UdpClient(20020);
        static IPEndPoint ipendpoint2014 = null;
        static int play2014 = 0;

        /// <summary>
        /// 2015
        /// </summary>
        static UdpClient udpclient2015 = new UdpClient(20022);
        static IPEndPoint ipendpoint2015 = null;
        static int play2015 = 0;

        /// <summary>
        /// 2016
        /// </summary>
        static UdpClient udpclient2016 = new UdpClient(20024);
        static IPEndPoint ipendpoint2016 = null;
        static int play2016 = 0;


        /// <summary>
        /// 2017
        /// </summary>
        static UdpClient udpclient2017 = new UdpClient(20026);
        static IPEndPoint ipendpoint2017 = null;
        static int play2017 = 0;

        /// <summary>
        /// 2018
        /// </summary>
        static UdpClient udpclient2018 = new UdpClient(20028);
        static IPEndPoint ipendpoint2018 = null;
        static int play2018 = 0;

        /// <summary>
        /// 2019
        /// </summary>
        static UdpClient udpclient2019 = new UdpClient(20030);
        static IPEndPoint ipendpoint2019 = null;
        static int play2019 = 0;

        /// <summary>
        /// 2020
        /// </summary>
        static UdpClient udpclient2020 = new UdpClient(20032);
        static IPEndPoint ipendpoint2020 = null;
        static int play2020 = 0;


        /// <summary>
        /// 2021
        /// </summary>
        static UdpClient udpclient2021 = new UdpClient(20034);
        static IPEndPoint ipendpoint2021 = null;
        static int play2021 = 0;


        /// <summary>
        /// 2022
        /// </summary>
        static UdpClient udpclient2022 = new UdpClient(20036);
        static IPEndPoint ipendpoint2022 = null;
        static int play2022 = 0;

        /// <summary>
        /// 2023
        /// </summary>
        static UdpClient udpclient2023 = new UdpClient(20038);
        static IPEndPoint ipendpoint2023 = null;
        static int play2023 = 0;

        /// <summary>
        /// 2024
        /// </summary>
        static UdpClient udpclient2024 = new UdpClient(20040);
        static IPEndPoint ipendpoint2024 = null;
        static int play2024 = 0;



        /// <summary>
        /// 2025
        /// </summary>
        static UdpClient udpclient2025 = new UdpClient(20042);
        static IPEndPoint ipendpoint2025 = null;
        static int play2025 = 0;
        /// <summary>
        /// 2026
        /// </summary>
        static UdpClient udpclient2026 = new UdpClient(20044);
        static IPEndPoint ipendpoint2026 = null;
        static int play2026 = 0;
        /// <summary>
        /// 2027
        /// </summary>
        static UdpClient udpclient2027 = new UdpClient(20046);
        static IPEndPoint ipendpoint2027 = null;
        static int play2027 = 0;
        /// <summary>
        /// 2028
        /// </summary>
        static UdpClient udpclient2028 = new UdpClient(20048);
        static IPEndPoint ipendpoint2028 = null;
        static int play2028 = 0;


        /// <summary>
        /// 2029
        /// </summary>
        static UdpClient udpclient2029 = new UdpClient(20050);
        static IPEndPoint ipendpoint2029 = null;
        static int play2029 = 0;
        /// <summary>
        /// 2030
        /// </summary>
        static UdpClient udpclient2030 = new UdpClient(20052);
        static IPEndPoint ipendpoint2030 = null;
        static int play2030 = 0;
        /// <summary>
        /// 2031
        /// </summary>
        static UdpClient udpclient2031 = new UdpClient(20054);
        static IPEndPoint ipendpoint2031 = null;
        static int play2031 = 0;
        /// <summary>
        /// 2032
        /// </summary>
        static UdpClient udpclient2032 = new UdpClient(20056);
        static IPEndPoint ipendpoint2032 = null;
        static int play2032 = 0;

        /// <summary>
        /// 2033
        /// </summary>
        static UdpClient udpclient2033 = new UdpClient(20058);
        static IPEndPoint ipendpoint2033 = null;
        static int play2033 = 0;

        /// <summary>
        /// 2034
        /// </summary>
        static UdpClient udpclient2034 = new UdpClient(20060);
        static IPEndPoint ipendpoint2034 = null;
        static int play2034 = 0;

        /// <summary>
        /// 2035
        /// </summary>
        static UdpClient udpclient2035 = new UdpClient(20062);
        static IPEndPoint ipendpoint2035 = null;
        static int play2035 = 0;

        /// <summary>
        /// 2036
        /// </summary>
        static UdpClient udpclient2036 = new UdpClient(20064);
        static IPEndPoint ipendpoint2036 = null;
        static int play2036 = 0;


        /// <summary>
        /// 2037
        /// </summary>
        static UdpClient udpclient2037 = new UdpClient(20066);
        static IPEndPoint ipendpoint2037 = null;
        static int play2037 = 0;

        /// <summary>
        /// 2038
        /// </summary>
        static UdpClient udpclient2038 = new UdpClient(20068);
        static IPEndPoint ipendpoint2038 = null;
        static int play2038 = 0;

        /// <summary>
        /// 2039
        /// </summary>
        static UdpClient udpclient2039 = new UdpClient(20070);
        static IPEndPoint ipendpoint2039 = null;
        static int play2039 = 0;

        /// <summary>
        /// 2040
        /// </summary>
        static UdpClient udpclient2040 = new UdpClient(20072);
        static IPEndPoint ipendpoint2040 = null;
        static int play2040 = 0;

        /// <summary>
        /// 2041
        /// </summary>
        static UdpClient udpclient2041 = new UdpClient(20074);
        static IPEndPoint ipendpoint2041 = null;
        static int play2041 = 0;

        /// <summary>
        /// 2042
        /// </summary>
        static UdpClient udpclient2042 = new UdpClient(20076);
        static IPEndPoint ipendpoint2042 = null;
        static int play2042 = 0;

        /// <summary>
        /// 2043
        /// </summary>
        static UdpClient udpclient2043 = new UdpClient(20078);
        static IPEndPoint ipendpoint2043 = null;
        static int play2043 = 0;

        /// <summary>
        /// 2044
        /// </summary>
        static UdpClient udpclient2044 = new UdpClient(20080);
        static IPEndPoint ipendpoint2044 = null;
        static int play2044 = 0;

        /// <summary>
        /// 2045
        /// </summary>
        static UdpClient udpclient2045 = new UdpClient(20082);
        static IPEndPoint ipendpoint2045 = null;
        static int play2045 = 0;

        /// <summary>
        /// 2046
        /// </summary>
        static UdpClient udpclient2046 = new UdpClient(20084);
        static IPEndPoint ipendpoint2046 = null;
        static int play2046 = 0;


        /// <summary>
        /// 2047
        /// </summary>
        static UdpClient udpclient2047 = new UdpClient(20086);
        static IPEndPoint ipendpoint2047 = null;
        static int play2047 = 0;


        /// <summary>
        /// 2048
        /// </summary>
        static UdpClient udpclient2048 = new UdpClient(20088);
        static IPEndPoint ipendpoint2048 = null;
        static int play2048 = 0;


        #region 保存录音文件



        /// <summary>
        /// 创建保存音频文件的目录
        /// </summary>
        /// <returns></returns>
        private static void SaveFile(string id, string tel, string cmulu, int cid, List<RtpPacket> Rpk, int vol = 2)
        {

            //DataTable dt = ToDataTableTow(Rpk);

            System.Text.RegularExpressions.Regex rex =
            new System.Text.RegularExpressions.Regex(@"^\d+$");
            //result = -1;
            if (rex.IsMatch(tel))
            {
                if (tel.Length == 12 || tel.Length == 11 || tel.Length == 8 || tel.Length == 7)
                {

                }
                else
                {
                    return;

                }

            }
            else
            {
                return;
            }



            string mulu = Directory.GetCurrentDirectory() + "/" + DateTime.Now.Year + DateTime.Now.Month + "/" +

DateTime.Now.Day;

            if (Directory.Exists(mulu) == false)//如果不存在就创建file文件夹
            {
                Directory.CreateDirectory(mulu);
            }

            string filename = id + "-" + GetTimeStamp() + "-" + tel;//保存的文件名

            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);

            WaveFileWriter writer = new WaveFileWriter(mulu + "/" + filename + ".wav", wf);

            for (int j = 0; j < Rpk.Count; j++)
            {
                byte[] bb = Rpk[j].GetPayload();

                writer.Write(bb, 0, bb.Count());

            }
            writer.Flush();
            writer.Close();



            using (System.Diagnostics.Process pro = new System.Diagnostics.Process())
            {
                pro.StartInfo.UseShellExecute = false;
                pro.StartInfo.ErrorDialog = false;
                pro.StartInfo.RedirectStandardError = true;
                //ffmpeg -i input.wma -ab 64 -ar 22050 output.mp3 
                pro.StartInfo.FileName = AppDomain.CurrentDomain.BaseDirectory + "ffmpeg.exe";
                pro.StartInfo.Arguments = " -i " + mulu + "/" + filename + ".wav" + " -ab 32 -ar 11025 -vol " + (256 * vol) + " " +

mulu + "/" + filename + ".mp3";
                pro.StartInfo.CreateNoWindow = true;
                pro.Start();
                System.IO.StreamReader errorreader = pro.StandardError;
                pro.WaitForExit(1000);

            }


            try
            {

                NameValueCollection c = new NameValueCollection();
                c.Add("func", "UploadFile");
                c.Add("mulu", cmulu + "\\" + filename + ".mp3");

                HttpPost.Post(new Uri("http://121.28.96.70:8901/ashx/ajax.ashx"),
                    new List<HttpPost.UploadFile> { 
                        new HttpPost.UploadFile() { 
                            Name = "mp3", Filename = mulu + "/" + filename + ".mp3", 
                            Data = File.ReadAllBytes(mulu + "/" + filename + ".mp3") 
                        } 
                    }, c);

            }
            catch (Exception ex)
            {

            }


            HttpGet("http://121.28.96.70:8901/Services/GetOrder.aspx?action=PhoneAdd&&CustomerPhone=" +
                tel + "&&CompanyID=" + cid + "&&VoiceFiles=" + cmulu + "/" + DateTime.Now.Year + "" +

DateTime.Now.Month + "/" + DateTime.Now.Day + "/" + filename + ".mp3&&VoiceFileMinute=" + Math.Floor(Convert.ToDouble

(Rpk.Count / 50)).ToString(), "");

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


        #region 2005口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2005()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("卡住等数据  " + DateTime.Now + "   ");
                    byte[] bytes = udpclient2005.Receive(ref ipendpoint2005);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2005 == 0)
                    {
                        Thread t2005 = new Thread(PlayWav2005);
                        t2005.IsBackground = true;
                        t2005.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2005", bytes);

                    FXO o = list.First(a => a.LoginName == "2005");
                    Console.WriteLine("接收Rpk包  " + DateTime.Now + "   " + o.Rpk.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2005 是2005这个口放音使用的音频文件的Rpk包长度
                    if (o.Rpk.Count > (play2005 + 500))
                    {
                        Console.WriteLine("10秒Rpk包  " + DateTime.Now);
                        string strbye = "BYE sip:" + o.TEL + "@" + Serveripp + " SIP/2.0\r\n" +
                        "Via: SIP/2.0/UDP " + Serveripp + ";received=" + o.IP + ";" + o.branch + ";rport=" + o.sipPort

+ "\r\n" +
                        "From: <sip:8001@" + Serveripp + ">;tag=" + o.TAG + "\r\n" +
                        "To: <sip:" + o.TEL + "@" + Serveripp + ">;" + o.byeTag + "\r\n" +
                        "Contact: <sip:8001@" + Serveripp + ";transport=udp>\r\n" +
                        o.CallID + "\r\n" +
                        "CSeq: 272301 BYE\r\n" +
                        "User-Agent: CPhoneC.Com OSIP 2.2\r\n" +
                        "Allow: INVITE,ACK,CANCEL,BYE,NOTIFY,REFER,MESSAGE,INFO,PRACK\r\n" +
                        "Max-Forwards: 70\r\n" +
                        "Content-Length: 0";



                        byte[] bye = System.Text.Encoding.UTF8.GetBytes(strbye);
                        IPEndPoint ip = new IPEndPoint(IPAddress.Parse(o.IP), o.sipPort);
                        udpclient.Send(bye, bye.Length, ip);

                        #region 接收序列生成录音文件

                        o.Rpk = o.Rpk.OrderBy(a => a.Timestamp).Skip(play2005 + 50).ToList();

                        SaveFile("2005", o.TEL, "huawangceshi", 1, o.Rpk);

                        //清除接收的音频数据
                        o.Rpk.Clear();

                        m_comm_MessageEvent(Color.Blue, "2005：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

                        #endregion
                    }
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2005口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2005()
        {
            //2005开始播放
            play2005++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("123.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2005 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);

                //udpclient2005.Connect(ipendpoint2005);
                udpclient2005.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2005);

                Thread.Sleep(19);
                i++;
            }


        }

        #endregion

        #region 2006口的挂机和放音操作
        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2006()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("卡住等数据  " + DateTime.Now + "   ");
                    byte[] bytes = udpclient2006.Receive(ref ipendpoint2006);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2006 == 0)
                    {
                        Thread t2006 = new Thread(PlayWav2006);
                        t2006.IsBackground = true;
                        t2006.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2006", bytes);

                    FXO o = list.First(a => a.LoginName == "2006");
                    Console.WriteLine("接收Rpk包  " + DateTime.Now + "   " + o.Rpk.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2006 是2006这个口放音使用的音频文件的Rpk包长度
                    if (o.Rpk.Count > (play2006 + 500))
                    {
                        Console.WriteLine("10秒Rpk包  " + DateTime.Now);
                        string strbye = "BYE sip:" + o.TEL + "@" + Serveripp + " SIP/2.0\r\n" +
                        "Via: SIP/2.0/UDP " + Serveripp + ";received=" + o.IP + ";" + o.branch + ";rport=" + o.sipPort

+ "\r\n" +
                        "From: <sip:8001@" + Serveripp + ">;tag=" + o.TAG + "\r\n" +
                        "To: <sip:" + o.TEL + "@" + Serveripp + ">;" + o.byeTag + "\r\n" +
                        "Contact: <sip:8001@" + Serveripp + ";transport=udp>\r\n" +
                        o.CallID + "\r\n" +
                        "CSeq: 272301 BYE\r\n" +
                        "User-Agent: CPhoneC.Com OSIP 2.2\r\n" +
                        "Allow: INVITE,ACK,CANCEL,BYE,NOTIFY,REFER,MESSAGE,INFO,PRACK\r\n" +
                        "Max-Forwards: 70\r\n" +
                        "Content-Length: 0";



                        byte[] bye = System.Text.Encoding.UTF8.GetBytes(strbye);
                        IPEndPoint ip = new IPEndPoint(IPAddress.Parse(o.IP), o.sipPort);
                        udpclient.Send(bye, bye.Length, ip);

                        #region 接收序列生成录音文件


                        o.Rpk = o.Rpk.OrderBy(a => a.Timestamp).Skip(play2006 + 50).ToList();

                        SaveFile("2006", o.TEL, "huawangceshi", 1, o.Rpk);

                        //清除接收的音频数据
                        o.Rpk.Clear();

                        m_comm_MessageEvent(Color.Blue, "2006：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");
                        new LogDAL().AddLog("2006：10秒已到，主动挂机" + "\r\n", "2006");
                        #endregion
                    }
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2006口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2006()
        {
            //2006开始播放
            play2006++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("123.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2006 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);

                //udpclient2006.Connect(ipendpoint2006);
                udpclient2006.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2006);

                Thread.Sleep(19);
                i++;
            }


        }
        #endregion

        #region 2007口的挂机和放音操作
        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2007()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("卡住等数据  " + DateTime.Now + "   ");
                    byte[] bytes = udpclient2007.Receive(ref ipendpoint2007);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2007 == 0)
                    {
                        Thread t2007 = new Thread(PlayWav2007);
                        t2007.IsBackground = true;
                        t2007.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2007", bytes);

                    FXO o = list.First(a => a.LoginName == "2007");
                    Console.WriteLine("接收Rpk包  " + DateTime.Now + "   " + o.Rpk.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2007 是2007这个口放音使用的音频文件的Rpk包长度
                    if (o.Rpk.Count > (play2007 + 500))
                    {
                        Console.WriteLine("10秒Rpk包  " + DateTime.Now);
                        string strbye = "BYE sip:" + o.TEL + "@" + Serveripp + " SIP/2.0\r\n" +
                        "Via: SIP/2.0/UDP " + Serveripp + ";received=" + o.IP + ";" + o.branch + ";rport=" + o.sipPort

+ "\r\n" +
                        "From: <sip:8001@" + Serveripp + ">;tag=" + o.TAG + "\r\n" +
                        "To: <sip:" + o.TEL + "@" + Serveripp + ">;" + o.byeTag + "\r\n" +
                        "Contact: <sip:8001@" + Serveripp + ";transport=udp>\r\n" +
                        o.CallID + "\r\n" +
                        "CSeq: 272301 BYE\r\n" +
                        "User-Agent: CPhoneC.Com OSIP 2.2\r\n" +
                        "Allow: INVITE,ACK,CANCEL,BYE,NOTIFY,REFER,MESSAGE,INFO,PRACK\r\n" +
                        "Max-Forwards: 70\r\n" +
                        "Content-Length: 0";



                        byte[] bye = System.Text.Encoding.UTF8.GetBytes(strbye);
                        IPEndPoint ip = new IPEndPoint(IPAddress.Parse(o.IP), o.sipPort);
                        udpclient.Send(bye, bye.Length, ip);

                        #region 接收序列生成录音文件


                        o.Rpk = o.Rpk.OrderBy(a => a.Timestamp).Skip(play2007 + 50).ToList();

                        SaveFile("2007", o.TEL, "huawangceshi", 1, o.Rpk);

                        //清除接收的音频数据
                        o.Rpk.Clear();

                        m_comm_MessageEvent(Color.Blue, "2007：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");
                        new LogDAL().AddLog("2007：10秒已到，主动挂机" + "\r\n", "2007");
                        #endregion
                    }
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2007口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2007()
        {
            //2007开始播放
            play2007++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("123.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2007 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);

                //udpclient2007.Connect(ipendpoint2007);
                udpclient2007.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2007);

                Thread.Sleep(19);
                i++;
            }


        }
        #endregion

        #region 2008口的挂机和放音操作
        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2008()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("卡住等数据  " + DateTime.Now + "   ");
                    byte[] bytes = udpclient2008.Receive(ref ipendpoint2008);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2008 == 0)
                    {
                        Thread t2008 = new Thread(PlayWav2008);
                        t2008.IsBackground = true;
                        t2008.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2008", bytes);

                    FXO o = list.First(a => a.LoginName == "2008");
                    Console.WriteLine("接收Rpk包  " + DateTime.Now + "   " + o.Rpk.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2008 是2008这个口放音使用的音频文件的Rpk包长度
                    if (o.Rpk.Count > (play2008 + 500))
                    {
                        Console.WriteLine("10秒Rpk包  " + DateTime.Now);
                        string strbye = "BYE sip:" + o.TEL + "@" + Serveripp + " SIP/2.0\r\n" +
                        "Via: SIP/2.0/UDP " + Serveripp + ";received=" + o.IP + ";" + o.branch + ";rport=" + o.sipPort

+ "\r\n" +
                        "From: <sip:8001@" + Serveripp + ">;tag=" + o.TAG + "\r\n" +
                        "To: <sip:" + o.TEL + "@" + Serveripp + ">;" + o.byeTag + "\r\n" +
                        "Contact: <sip:8001@" + Serveripp + ";transport=udp>\r\n" +
                        o.CallID + "\r\n" +
                        "CSeq: 272301 BYE\r\n" +
                        "User-Agent: CPhoneC.Com OSIP 2.2\r\n" +
                        "Allow: INVITE,ACK,CANCEL,BYE,NOTIFY,REFER,MESSAGE,INFO,PRACK\r\n" +
                        "Max-Forwards: 70\r\n" +
                        "Content-Length: 0";



                        byte[] bye = System.Text.Encoding.UTF8.GetBytes(strbye);
                        IPEndPoint ip = new IPEndPoint(IPAddress.Parse(o.IP), o.sipPort);
                        udpclient.Send(bye, bye.Length, ip);

                        #region 接收序列生成录音文件

                        o.Rpk = o.Rpk.OrderBy(a => a.Timestamp).Skip(play2008 + 50).ToList();

                        SaveFile("2008", o.TEL, "huawangceshi", 1, o.Rpk);

                        //清除接收的音频数据
                        o.Rpk.Clear();

                        m_comm_MessageEvent(Color.Blue, "2008：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");
                        new LogDAL().AddLog("2008：10秒已到，主动挂机" + "\r\n", "2008");
                        #endregion
                    }
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2008口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2008()
        {
            //2008开始播放
            play2008++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("123.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2008 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);

                //udpclient2008.Connect(ipendpoint2008);
                udpclient2008.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2008);

                Thread.Sleep(19);
                i++;
            }


        }
        #endregion

        #region 2009口的挂机和放音操作
        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2009()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("卡住等数据  " + DateTime.Now + "   ");
                    byte[] bytes = udpclient2009.Receive(ref ipendpoint2009);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2009 == 0)
                    {
                        Thread t2009 = new Thread(PlayWav2009);
                        t2009.IsBackground = true;
                        t2009.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2009", bytes);

                    FXO o = list.First(a => a.LoginName == "2009");
                    Console.WriteLine("接收Rpk包  " + DateTime.Now + "   " + o.Rpk.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2009 是2009这个口放音使用的音频文件的Rpk包长度
                    if (o.Rpk.Count > (play2009 + 500))
                    {
                        Console.WriteLine("10秒Rpk包  " + DateTime.Now);
                        string strbye = "BYE sip:" + o.TEL + "@" + Serveripp + " SIP/2.0\r\n" +
                        "Via: SIP/2.0/UDP " + Serveripp + ";received=" + o.IP + ";" + o.branch + ";rport=" + o.sipPort

+ "\r\n" +
                        "From: <sip:8001@" + Serveripp + ">;tag=" + o.TAG + "\r\n" +
                        "To: <sip:" + o.TEL + "@" + Serveripp + ">;" + o.byeTag + "\r\n" +
                        "Contact: <sip:8001@" + Serveripp + ";transport=udp>\r\n" +
                        o.CallID + "\r\n" +
                        "CSeq: 272301 BYE\r\n" +
                        "User-Agent: CPhoneC.Com OSIP 2.2\r\n" +
                        "Allow: INVITE,ACK,CANCEL,BYE,NOTIFY,REFER,MESSAGE,INFO,PRACK\r\n" +
                        "Max-Forwards: 70\r\n" +
                        "Content-Length: 0";



                        byte[] bye = System.Text.Encoding.UTF8.GetBytes(strbye);
                        IPEndPoint ip = new IPEndPoint(IPAddress.Parse(o.IP), o.sipPort);
                        udpclient.Send(bye, bye.Length, ip);

                        #region 接收序列生成录音文件

                        o.Rpk = o.Rpk.OrderBy(a => a.Timestamp).Skip(play2009 + 50).ToList();

                        SaveFile("2009", o.TEL, "huawangceshi", 1, o.Rpk);


                        //清除接收的音频数据
                        o.Rpk.Clear();

                        m_comm_MessageEvent(Color.Blue, "2009：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");
                        new LogDAL().AddLog("10秒已到，主动挂机" + "\r\n", "2009");
                        #endregion
                    }
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2009口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2009()
        {
            //2009开始播放
            play2009++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("123.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2009 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);

                //udpclient2009.Connect(ipendpoint2009);
                udpclient2009.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2009);

                Thread.Sleep(19);
                i++;
            }


        }
        #endregion

        #region 2010口的挂机和放音操作
        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2010()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("卡住等数据  " + DateTime.Now + "   ");
                    byte[] bytes = udpclient2010.Receive(ref ipendpoint2010);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2010 == 0)
                    {
                        Thread t2010 = new Thread(PlayWav2010);
                        t2010.IsBackground = true;
                        t2010.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2010", bytes);

                    FXO o = list.First(a => a.LoginName == "2010");
                    Console.WriteLine("接收Rpk包  " + DateTime.Now + "   " + o.Rpk.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2010 是2010这个口放音使用的音频文件的Rpk包长度
                    if (o.Rpk.Count > (play2010 + 500))
                    {
                        Console.WriteLine("10秒Rpk包  " + DateTime.Now);
                        string strbye = "BYE sip:" + o.TEL + "@" + Serveripp + " SIP/2.0\r\n" +
                        "Via: SIP/2.0/UDP " + Serveripp + ";received=" + o.IP + ";" + o.branch + ";rport=" + o.sipPort

+ "\r\n" +
                        "From: <sip:8001@" + Serveripp + ">;tag=" + o.TAG + "\r\n" +
                        "To: <sip:" + o.TEL + "@" + Serveripp + ">;" + o.byeTag + "\r\n" +
                        "Contact: <sip:8001@" + Serveripp + ";transport=udp>\r\n" +
                        o.CallID + "\r\n" +
                        "CSeq: 272301 BYE\r\n" +
                        "User-Agent: CPhoneC.Com OSIP 2.2\r\n" +
                        "Allow: INVITE,ACK,CANCEL,BYE,NOTIFY,REFER,MESSAGE,INFO,PRACK\r\n" +
                        "Max-Forwards: 70\r\n" +
                        "Content-Length: 0";



                        byte[] bye = System.Text.Encoding.UTF8.GetBytes(strbye);
                        IPEndPoint ip = new IPEndPoint(IPAddress.Parse(o.IP), o.sipPort);
                        udpclient.Send(bye, bye.Length, ip);

                        #region 接收序列生成录音文件

                        o.Rpk = o.Rpk.OrderBy(a => a.Timestamp).Skip(play2010 + 50).ToList();

                        SaveFile("2010", o.TEL, "huawangceshi", 1, o.Rpk);


                        //清除接收的音频数据
                        o.Rpk.Clear();

                        m_comm_MessageEvent(Color.Blue, "2010：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");
                        new LogDAL().AddLog("10秒已到，主动挂机" + "\r\n", "2010");
                        #endregion
                    }
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2010口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2010()
        {
            //2010开始播放
            play2010++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("123.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2010 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);

                //udpclient2010.Connect(ipendpoint2010);
                udpclient2010.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2010);

                Thread.Sleep(19);
                i++;
            }


        }
        #endregion

        #region 2011口的挂机和放音操作
        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2011()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("卡住等数据  " + DateTime.Now + "   ");
                    byte[] bytes = udpclient2011.Receive(ref ipendpoint2011);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2011 == 0)
                    {
                        Thread t2011 = new Thread(PlayWav2011);
                        t2011.IsBackground = true;
                        t2011.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2011", bytes);

                    FXO o = list.First(a => a.LoginName == "2011");
                    Console.WriteLine("接收Rpk包  " + DateTime.Now + "   " + o.Rpk.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2011 是2011这个口放音使用的音频文件的Rpk包长度
                    if (o.Rpk.Count > (play2011 + 500))
                    {
                        Console.WriteLine("10秒Rpk包  " + DateTime.Now);
                        string strbye = "BYE sip:" + o.TEL + "@" + Serveripp + " SIP/2.0\r\n" +
                        "Via: SIP/2.0/UDP " + Serveripp + ";received=" + o.IP + ";" + o.branch + ";rport=" + o.sipPort

+ "\r\n" +
                        "From: <sip:8001@" + Serveripp + ">;tag=" + o.TAG + "\r\n" +
                        "To: <sip:" + o.TEL + "@" + Serveripp + ">;" + o.byeTag + "\r\n" +
                        "Contact: <sip:8001@" + Serveripp + ";transport=udp>\r\n" +
                        o.CallID + "\r\n" +
                        "CSeq: 272301 BYE\r\n" +
                        "User-Agent: CPhoneC.Com OSIP 2.2\r\n" +
                        "Allow: INVITE,ACK,CANCEL,BYE,NOTIFY,REFER,MESSAGE,INFO,PRACK\r\n" +
                        "Max-Forwards: 70\r\n" +
                        "Content-Length: 0";



                        byte[] bye = System.Text.Encoding.UTF8.GetBytes(strbye);
                        IPEndPoint ip = new IPEndPoint(IPAddress.Parse(o.IP), o.sipPort);
                        udpclient.Send(bye, bye.Length, ip);

                        #region 接收序列生成录音文件

                        o.Rpk = o.Rpk.OrderBy(a => a.Timestamp).Skip(play2011 + 50).ToList();

                        SaveFile("2011", o.TEL, "huawangceshi", 1, o.Rpk);

                        //清除接收的音频数据
                        o.Rpk.Clear();

                        m_comm_MessageEvent(Color.Blue, "2011：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");
                        new LogDAL().AddLog("10秒已到，主动挂机" + "\r\n", "2011");
                        #endregion
                    }
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2011口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2011()
        {
            //2011开始播放
            play2011++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("123.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2011 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);

                //udpclient2011.Connect(ipendpoint2011);
                udpclient2011.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2011);

                Thread.Sleep(19);
                i++;
            }


        }
        #endregion

        #region 2012口的挂机和放音操作
        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2012()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("卡住等数据  " + DateTime.Now + "   ");
                    byte[] bytes = udpclient2012.Receive(ref ipendpoint2012);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2012 == 0)
                    {
                        Thread t2012 = new Thread(PlayWav2012);
                        t2012.IsBackground = true;
                        t2012.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2012", bytes);

                    FXO o = list.First(a => a.LoginName == "2012");
                    Console.WriteLine("接收Rpk包  " + DateTime.Now + "   " + o.Rpk.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2012 是2012这个口放音使用的音频文件的Rpk包长度
                    if (o.Rpk.Count > (play2012 + 500))
                    {
                        Console.WriteLine("10秒Rpk包  " + DateTime.Now);
                        string strbye = "BYE sip:" + o.TEL + "@" + Serveripp + " SIP/2.0\r\n" +
                        "Via: SIP/2.0/UDP " + Serveripp + ";received=" + o.IP + ";" + o.branch + ";rport=" + o.sipPort

+ "\r\n" +
                        "From: <sip:8001@" + Serveripp + ">;tag=" + o.TAG + "\r\n" +
                        "To: <sip:" + o.TEL + "@" + Serveripp + ">;" + o.byeTag + "\r\n" +
                        "Contact: <sip:8001@" + Serveripp + ";transport=udp>\r\n" +
                        o.CallID + "\r\n" +
                        "CSeq: 272301 BYE\r\n" +
                        "User-Agent: CPhoneC.Com OSIP 2.2\r\n" +
                        "Allow: INVITE,ACK,CANCEL,BYE,NOTIFY,REFER,MESSAGE,INFO,PRACK\r\n" +
                        "Max-Forwards: 70\r\n" +
                        "Content-Length: 0";



                        byte[] bye = System.Text.Encoding.UTF8.GetBytes(strbye);
                        IPEndPoint ip = new IPEndPoint(IPAddress.Parse(o.IP), o.sipPort);
                        udpclient.Send(bye, bye.Length, ip);

                        #region 接收序列生成录音文件


                        o.Rpk = o.Rpk.OrderBy(a => a.Timestamp).Skip(play2012 + 50).ToList();

                        SaveFile("2012", o.TEL, "huawangceshi", 1, o.Rpk);

                        //清除接收的音频数据
                        o.Rpk.Clear();

                        m_comm_MessageEvent(Color.Blue, "2012：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");
                        new LogDAL().AddLog("10秒已到，主动挂机" + "\r\n", "2012");
                        #endregion
                    }
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2012口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2012()
        {
            //2012开始播放
            play2012++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("123.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2012 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);

                //udpclient2012.Connect(ipendpoint2012);
                udpclient2012.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2012);

                Thread.Sleep(19);
                i++;
            }


        }
        #endregion



        #region 2013口的挂机和放音操作
        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2013()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("卡住等数据  " + DateTime.Now + "   ");
                    byte[] bytes = udpclient2013.Receive(ref ipendpoint2013);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2013 == 0)
                    {
                        Thread t2013 = new Thread(PlayWav2013);
                        t2013.IsBackground = true;
                        t2013.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2013", bytes);

                    FXO o = list.First(a => a.LoginName == "2013");
                    Console.WriteLine("接收Rpk包  " + DateTime.Now + "   " + o.Rpk.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2012 是2012这个口放音使用的音频文件的Rpk包长度
                    if (o.Rpk.Count > (play2013 + 500))
                    {
                        Console.WriteLine("10秒Rpk包  " + DateTime.Now);
                        string strbye = "BYE sip:" + o.TEL + "@" + Serveripp + " SIP/2.0\r\n" +
                        "Via: SIP/2.0/UDP " + Serveripp + ";received=" + o.IP + ";" + o.branch + ";rport=" + o.sipPort

+ "\r\n" +
                        "From: <sip:8001@" + Serveripp + ">;tag=" + o.TAG + "\r\n" +
                        "To: <sip:" + o.TEL + "@" + Serveripp + ">;" + o.byeTag + "\r\n" +
                        "Contact: <sip:8001@" + Serveripp + ";transport=udp>\r\n" +
                        o.CallID + "\r\n" +
                        "CSeq: 272301 BYE\r\n" +
                        "User-Agent: CPhoneC.Com OSIP 2.2\r\n" +
                        "Allow: INVITE,ACK,CANCEL,BYE,NOTIFY,REFER,MESSAGE,INFO,PRACK\r\n" +
                        "Max-Forwards: 70\r\n" +
                        "Content-Length: 0";



                        byte[] bye = System.Text.Encoding.UTF8.GetBytes(strbye);
                        IPEndPoint ip = new IPEndPoint(IPAddress.Parse(o.IP), o.sipPort);
                        udpclient.Send(bye, bye.Length, ip);

                        #region 接收序列生成录音文件

                        o.Rpk = o.Rpk.OrderBy(a => a.Timestamp).Skip(play2013 + 50).ToList();

                        SaveFile("2013", o.TEL, "pingxiang", 24, o.Rpk);

                        //清除接收的音频数据
                        o.Rpk.Clear();

                        m_comm_MessageEvent(Color.Blue, "2013：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");
                        new LogDAL().AddLog("10秒已到，主动挂机" + "\r\n", "2013");
                        #endregion
                    }
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2013口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2013()
        {
            //2012开始播放
            play2013++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("lvcheng.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2013 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);

                //udpclient2012.Connect(ipendpoint2012);
                udpclient2013.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2013);

                Thread.Sleep(19);
                i++;
            }


        }
        #endregion

        #region 2014口的挂机和放音操作
        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2014()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("卡住等数据  " + DateTime.Now + "   ");
                    byte[] bytes = udpclient2014.Receive(ref ipendpoint2014);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2014 == 0)
                    {
                        Thread t2014 = new Thread(PlayWav2014);
                        t2014.IsBackground = true;
                        t2014.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2014", bytes);

                    FXO o = list.First(a => a.LoginName == "2014");
                    Console.WriteLine("接收Rpk包  " + DateTime.Now + "   " + o.Rpk.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2012 是2012这个口放音使用的音频文件的Rpk包长度
                    if (o.Rpk.Count > (play2014 + 500))
                    {
                        Console.WriteLine("10秒Rpk包  " + DateTime.Now);
                        string strbye = "BYE sip:" + o.TEL + "@" + Serveripp + " SIP/2.0\r\n" +
                        "Via: SIP/2.0/UDP " + Serveripp + ";received=" + o.IP + ";" + o.branch + ";rport=" + o.sipPort

+ "\r\n" +
                        "From: <sip:8001@" + Serveripp + ">;tag=" + o.TAG + "\r\n" +
                        "To: <sip:" + o.TEL + "@" + Serveripp + ">;" + o.byeTag + "\r\n" +
                        "Contact: <sip:8001@" + Serveripp + ";transport=udp>\r\n" +
                        o.CallID + "\r\n" +
                        "CSeq: 272301 BYE\r\n" +
                        "User-Agent: CPhoneC.Com OSIP 2.2\r\n" +
                        "Allow: INVITE,ACK,CANCEL,BYE,NOTIFY,REFER,MESSAGE,INFO,PRACK\r\n" +
                        "Max-Forwards: 70\r\n" +
                        "Content-Length: 0";



                        byte[] bye = System.Text.Encoding.UTF8.GetBytes(strbye);
                        IPEndPoint ip = new IPEndPoint(IPAddress.Parse(o.IP), o.sipPort);
                        udpclient.Send(bye, bye.Length, ip);

                        #region 接收序列生成录音文件

                        o.Rpk = o.Rpk.OrderBy(a => a.Timestamp).Skip(play2014 + 50).ToList();

                        SaveFile("2014", o.TEL, "pingxiang", 24, o.Rpk);

                        //清除接收的音频数据
                        o.Rpk.Clear();

                        m_comm_MessageEvent(Color.Blue, "2014：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");
                        new LogDAL().AddLog("10秒已到，主动挂机" + "\r\n", "2014");
                        #endregion
                    }
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2014口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2014()
        {
            //2012开始播放
            play2014++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("lvcheng.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2014 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);

                //udpclient2012.Connect(ipendpoint2012);
                udpclient2014.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2014);

                Thread.Sleep(19);
                i++;
            }


        }
        #endregion

        #region 2015口的挂机和放音操作
        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2015()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("卡住等数据  " + DateTime.Now + "   ");
                    byte[] bytes = udpclient2015.Receive(ref ipendpoint2015);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2015 == 0)
                    {
                        Thread t2015 = new Thread(PlayWav2015);
                        t2015.IsBackground = true;
                        t2015.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2015", bytes);

                    FXO o = list.First(a => a.LoginName == "2015");
                    Console.WriteLine("接收Rpk包  " + DateTime.Now + "   " + o.Rpk.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2012 是2012这个口放音使用的音频文件的Rpk包长度
                    if (o.Rpk.Count > (play2015 + 500))
                    {
                        Console.WriteLine("10秒Rpk包  " + DateTime.Now);
                        string strbye = "BYE sip:" + o.TEL + "@" + Serveripp + " SIP/2.0\r\n" +
                        "Via: SIP/2.0/UDP " + Serveripp + ";received=" + o.IP + ";" + o.branch + ";rport=" + o.sipPort

+ "\r\n" +
                        "From: <sip:8001@" + Serveripp + ">;tag=" + o.TAG + "\r\n" +
                        "To: <sip:" + o.TEL + "@" + Serveripp + ">;" + o.byeTag + "\r\n" +
                        "Contact: <sip:8001@" + Serveripp + ";transport=udp>\r\n" +
                        o.CallID + "\r\n" +
                        "CSeq: 272301 BYE\r\n" +
                        "User-Agent: CPhoneC.Com OSIP 2.2\r\n" +
                        "Allow: INVITE,ACK,CANCEL,BYE,NOTIFY,REFER,MESSAGE,INFO,PRACK\r\n" +
                        "Max-Forwards: 70\r\n" +
                        "Content-Length: 0";



                        byte[] bye = System.Text.Encoding.UTF8.GetBytes(strbye);
                        IPEndPoint ip = new IPEndPoint(IPAddress.Parse(o.IP), o.sipPort);
                        udpclient.Send(bye, bye.Length, ip);

                        #region 接收序列生成录音文件

                        o.Rpk = o.Rpk.OrderBy(a => a.Timestamp).Skip(play2015 + 50).ToList();

                        SaveFile("2015", o.TEL, "pingxiang", 24, o.Rpk);

                        //清除接收的音频数据
                        o.Rpk.Clear();

                        m_comm_MessageEvent(Color.Blue, "2015：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");
                        new LogDAL().AddLog("10秒已到，主动挂机" + "\r\n", "2015");
                        #endregion
                    }
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2015口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2015()
        {
            //2012开始播放
            play2015++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("lvcheng.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2015 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);

                //udpclient2012.Connect(ipendpoint2012);
                udpclient2015.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2015);

                Thread.Sleep(19);
                i++;
            }


        }
        #endregion

        #region 2016口的挂机和放音操作
        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2016()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("卡住等数据  " + DateTime.Now + "   ");
                    byte[] bytes = udpclient2016.Receive(ref ipendpoint2016);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2016 == 0)
                    {
                        Thread t2016 = new Thread(PlayWav2016);
                        t2016.IsBackground = true;
                        t2016.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2016", bytes);

                    FXO o = list.First(a => a.LoginName == "2016");
                    Console.WriteLine("接收Rpk包  " + DateTime.Now + "   " + o.Rpk.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2012 是2012这个口放音使用的音频文件的Rpk包长度
                    if (o.Rpk.Count > (play2016 + 500))
                    {
                        Console.WriteLine("10秒Rpk包  " + DateTime.Now);
                        string strbye = "BYE sip:" + o.TEL + "@" + Serveripp + " SIP/2.0\r\n" +
                        "Via: SIP/2.0/UDP " + Serveripp + ";received=" + o.IP + ";" + o.branch + ";rport=" + o.sipPort

+ "\r\n" +
                        "From: <sip:8001@" + Serveripp + ">;tag=" + o.TAG + "\r\n" +
                        "To: <sip:" + o.TEL + "@" + Serveripp + ">;" + o.byeTag + "\r\n" +
                        "Contact: <sip:8001@" + Serveripp + ";transport=udp>\r\n" +
                        o.CallID + "\r\n" +
                        "CSeq: 272301 BYE\r\n" +
                        "User-Agent: CPhoneC.Com OSIP 2.2\r\n" +
                        "Allow: INVITE,ACK,CANCEL,BYE,NOTIFY,REFER,MESSAGE,INFO,PRACK\r\n" +
                        "Max-Forwards: 70\r\n" +
                        "Content-Length: 0";



                        byte[] bye = System.Text.Encoding.UTF8.GetBytes(strbye);
                        IPEndPoint ip = new IPEndPoint(IPAddress.Parse(o.IP), o.sipPort);
                        udpclient.Send(bye, bye.Length, ip);

                        #region 接收序列生成录音文件

                        o.Rpk = o.Rpk.OrderBy(a => a.Timestamp).Skip(play2016 + 50).ToList();

                        SaveFile("2016", o.TEL, "pingxiang", 24, o.Rpk);

                        //清除接收的音频数据
                        o.Rpk.Clear();

                        m_comm_MessageEvent(Color.Blue, "2016：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");
                        new LogDAL().AddLog("10秒已到，主动挂机" + "\r\n", "2016");
                        #endregion
                    }
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2016口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2016()
        {
            //2012开始播放
            play2016++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("lvcheng.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2016 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);

                //udpclient2012.Connect(ipendpoint2012);
                udpclient2016.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2016);

                Thread.Sleep(19);
                i++;
            }


        }
        #endregion




        #region 2017口的挂机和放音操作
        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2017()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("卡住等数据  " + DateTime.Now + "   ");
                    byte[] bytes = udpclient2017.Receive(ref ipendpoint2017);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2017 == 0)
                    {
                        Thread t2017 = new Thread(PlayWav2017);
                        t2017.IsBackground = true;
                        t2017.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2017", bytes);

                    FXO o = list.First(a => a.LoginName == "2017");
                    Console.WriteLine("接收Rpk包  " + DateTime.Now + "   " + o.Rpk.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2012 是2012这个口放音使用的音频文件的Rpk包长度
                    if (o.Rpk.Count > (play2017 + 500))
                    {
                        Console.WriteLine("10秒Rpk包  " + DateTime.Now);
                        string strbye = "BYE sip:" + o.TEL + "@" + Serveripp + " SIP/2.0\r\n" +
                        "Via: SIP/2.0/UDP " + Serveripp + ";received=" + o.IP + ";" + o.branch + ";rport=" + o.sipPort

+ "\r\n" +
                        "From: <sip:8001@" + Serveripp + ">;tag=" + o.TAG + "\r\n" +
                        "To: <sip:" + o.TEL + "@" + Serveripp + ">;" + o.byeTag + "\r\n" +
                        "Contact: <sip:8001@" + Serveripp + ";transport=udp>\r\n" +
                        o.CallID + "\r\n" +
                        "CSeq: 272301 BYE\r\n" +
                        "User-Agent: CPhoneC.Com OSIP 2.2\r\n" +
                        "Allow: INVITE,ACK,CANCEL,BYE,NOTIFY,REFER,MESSAGE,INFO,PRACK\r\n" +
                        "Max-Forwards: 70\r\n" +
                        "Content-Length: 0";



                        byte[] bye = System.Text.Encoding.UTF8.GetBytes(strbye);
                        IPEndPoint ip = new IPEndPoint(IPAddress.Parse(o.IP), o.sipPort);
                        udpclient.Send(bye, bye.Length, ip);

                        #region 接收序列生成录音文件

                        o.Rpk = o.Rpk.OrderBy(a => a.Timestamp).Skip(play2017 + 50).ToList();

                        SaveFile("2017", o.TEL, "qihe", 23, o.Rpk);

                        //清除接收的音频数据
                        o.Rpk.Clear();

                        m_comm_MessageEvent(Color.Blue, "2017：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");
                        new LogDAL().AddLog("10秒已到，主动挂机" + "\r\n", "2017");
                        #endregion
                    }
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2017口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2017()
        {
            //2012开始播放
            play2017++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("qihe.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2017 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);

                //udpclient2012.Connect(ipendpoint2012);
                udpclient2017.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2017);

                Thread.Sleep(19);//因为 8000hz   一个包160    一秒钟发50个包  每个包间隔20毫秒 加起来是1秒

                i++;
            }


        }
        #endregion

        #region 2018口的挂机和放音操作
        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2018()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("卡住等数据  " + DateTime.Now + "   ");
                    byte[] bytes = udpclient2018.Receive(ref ipendpoint2018);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2018 == 0)
                    {
                        Thread t2018 = new Thread(PlayWav2018);
                        t2018.IsBackground = true;
                        t2018.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2018", bytes);

                    FXO o = list.First(a => a.LoginName == "2018");
                    Console.WriteLine("接收Rpk包  " + DateTime.Now + "   " + o.Rpk.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2012 是2012这个口放音使用的音频文件的Rpk包长度
                    if (o.Rpk.Count > (play2018 + 500))
                    {
                        Console.WriteLine("10秒Rpk包  " + DateTime.Now);
                        string strbye = "BYE sip:" + o.TEL + "@" + Serveripp + " SIP/2.0\r\n" +
                        "Via: SIP/2.0/UDP " + Serveripp + ";received=" + o.IP + ";" + o.branch + ";rport=" + o.sipPort

+ "\r\n" +
                        "From: <sip:8001@" + Serveripp + ">;tag=" + o.TAG + "\r\n" +
                        "To: <sip:" + o.TEL + "@" + Serveripp + ">;" + o.byeTag + "\r\n" +
                        "Contact: <sip:8001@" + Serveripp + ";transport=udp>\r\n" +
                        o.CallID + "\r\n" +
                        "CSeq: 272301 BYE\r\n" +
                        "User-Agent: CPhoneC.Com OSIP 2.2\r\n" +
                        "Allow: INVITE,ACK,CANCEL,BYE,NOTIFY,REFER,MESSAGE,INFO,PRACK\r\n" +
                        "Max-Forwards: 70\r\n" +
                        "Content-Length: 0";



                        byte[] bye = System.Text.Encoding.UTF8.GetBytes(strbye);
                        IPEndPoint ip = new IPEndPoint(IPAddress.Parse(o.IP), o.sipPort);
                        udpclient.Send(bye, bye.Length, ip);

                        #region 接收序列生成录音文件

                        o.Rpk = o.Rpk.OrderBy(a => a.Timestamp).Skip(play2018 + 50).ToList();

                        SaveFile("2018", o.TEL, "qihe", 23, o.Rpk);

                        //清除接收的音频数据
                        o.Rpk.Clear();

                        m_comm_MessageEvent(Color.Blue, "2018：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");
                        new LogDAL().AddLog("10秒已到，主动挂机" + "\r\n", "2018");
                        #endregion
                    }
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2018口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2018()
        {
            //2012开始播放
            play2018++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("qihe.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2018 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);

                //udpclient2012.Connect(ipendpoint2012);
                udpclient2018.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2018);

                Thread.Sleep(19);
                i++;
            }


        }
        #endregion

        #region 2019口的挂机和放音操作
        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2019()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("卡住等数据  " + DateTime.Now + "   ");
                    byte[] bytes = udpclient2019.Receive(ref ipendpoint2019);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2019 == 0)
                    {
                        Thread t2019 = new Thread(PlayWav2019);
                        t2019.IsBackground = true;
                        t2019.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2019", bytes);

                    FXO o = list.First(a => a.LoginName == "2019");
                    Console.WriteLine("接收Rpk包  " + DateTime.Now + "   " + o.Rpk.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2012 是2012这个口放音使用的音频文件的Rpk包长度
                    if (o.Rpk.Count > (play2019 + 500))
                    {
                        Console.WriteLine("10秒Rpk包  " + DateTime.Now);
                        string strbye = "BYE sip:" + o.TEL + "@" + Serveripp + " SIP/2.0\r\n" +
                        "Via: SIP/2.0/UDP " + Serveripp + ";received=" + o.IP + ";" + o.branch + ";rport=" + o.sipPort

+ "\r\n" +
                        "From: <sip:8001@" + Serveripp + ">;tag=" + o.TAG + "\r\n" +
                        "To: <sip:" + o.TEL + "@" + Serveripp + ">;" + o.byeTag + "\r\n" +
                        "Contact: <sip:8001@" + Serveripp + ";transport=udp>\r\n" +
                        o.CallID + "\r\n" +
                        "CSeq: 272301 BYE\r\n" +
                        "User-Agent: CPhoneC.Com OSIP 2.2\r\n" +
                        "Allow: INVITE,ACK,CANCEL,BYE,NOTIFY,REFER,MESSAGE,INFO,PRACK\r\n" +
                        "Max-Forwards: 70\r\n" +
                        "Content-Length: 0";



                        byte[] bye = System.Text.Encoding.UTF8.GetBytes(strbye);
                        IPEndPoint ip = new IPEndPoint(IPAddress.Parse(o.IP), o.sipPort);
                        udpclient.Send(bye, bye.Length, ip);

                        #region 接收序列生成录音文件

                        o.Rpk = o.Rpk.OrderBy(a => a.Timestamp).Skip(play2019 + 50).ToList();

                        SaveFile("2019", o.TEL, "qihe", 23, o.Rpk);

                        //清除接收的音频数据
                        o.Rpk.Clear();

                        m_comm_MessageEvent(Color.Blue, "2019：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");
                        new LogDAL().AddLog("10秒已到，主动挂机" + "\r\n", "2019");
                        #endregion
                    }
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2019口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2019()
        {
            //2012开始播放
            play2019++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("qihe.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2019 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);

                //udpclient2012.Connect(ipendpoint2012);
                udpclient2019.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2019);

                Thread.Sleep(19);
                i++;
            }


        }
        #endregion

        #region 2020口的挂机和放音操作
        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2020()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("卡住等数据  " + DateTime.Now + "   ");
                    byte[] bytes = udpclient2020.Receive(ref ipendpoint2020);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2020 == 0)
                    {
                        Thread t2020 = new Thread(PlayWav2020);
                        t2020.IsBackground = true;
                        t2020.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2020", bytes);

                    FXO o = list.First(a => a.LoginName == "2020");
                    Console.WriteLine("接收Rpk包  " + DateTime.Now + "   " + o.Rpk.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2012 是2012这个口放音使用的音频文件的Rpk包长度
                    if (o.Rpk.Count > (play2020 + 500))
                    {
                        Console.WriteLine("10秒Rpk包  " + DateTime.Now);
                        string strbye = "BYE sip:" + o.TEL + "@" + Serveripp + " SIP/2.0\r\n" +
                        "Via: SIP/2.0/UDP " + Serveripp + ";received=" + o.IP + ";" + o.branch + ";rport=" + o.sipPort

+ "\r\n" +
                        "From: <sip:8001@" + Serveripp + ">;tag=" + o.TAG + "\r\n" +
                        "To: <sip:" + o.TEL + "@" + Serveripp + ">;" + o.byeTag + "\r\n" +
                        "Contact: <sip:8001@" + Serveripp + ";transport=udp>\r\n" +
                        o.CallID + "\r\n" +
                        "CSeq: 272301 BYE\r\n" +
                        "User-Agent: CPhoneC.Com OSIP 2.2\r\n" +
                        "Allow: INVITE,ACK,CANCEL,BYE,NOTIFY,REFER,MESSAGE,INFO,PRACK\r\n" +
                        "Max-Forwards: 70\r\n" +
                        "Content-Length: 0";



                        byte[] bye = System.Text.Encoding.UTF8.GetBytes(strbye);
                        IPEndPoint ip = new IPEndPoint(IPAddress.Parse(o.IP), o.sipPort);
                        udpclient.Send(bye, bye.Length, ip);

                        #region 接收序列生成录音文件

                        o.Rpk = o.Rpk.OrderBy(a => a.Timestamp).Skip(play2020 + 50).ToList();

                        SaveFile("2020", o.TEL, "qihe", 23, o.Rpk);

                        //清除接收的音频数据
                        o.Rpk.Clear();

                        m_comm_MessageEvent(Color.Blue, "2020：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");
                        new LogDAL().AddLog("10秒已到，主动挂机" + "\r\n", "2020");
                        #endregion
                    }
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2020口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2020()
        {
            //2012开始播放
            play2020++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("qihe.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2020 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);

                //udpclient2012.Connect(ipendpoint2012);
                udpclient2020.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2020);

                Thread.Sleep(19);
                i++;
            }


        }
        #endregion




        #region 2021口的挂机和放音操作
        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2021()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("卡住等数据  " + DateTime.Now + "   ");
                    byte[] bytes = udpclient2021.Receive(ref ipendpoint2021);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2021 == 0)
                    {
                        Thread t2021 = new Thread(PlayWav2021);
                        t2021.IsBackground = true;
                        t2021.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2021", bytes);

                    FXO o = list.First(a => a.LoginName == "2021");
                    Console.WriteLine("接收Rpk包  " + DateTime.Now + "   " + o.Rpk.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2012 是2012这个口放音使用的音频文件的Rpk包长度
                    if (o.Rpk.Count > (play2021 + 500))
                    {
                        Console.WriteLine("10秒Rpk包  " + DateTime.Now);
                        string strbye = "BYE sip:" + o.TEL + "@" + Serveripp + " SIP/2.0\r\n" +
                        "Via: SIP/2.0/UDP " + Serveripp + ";received=" + o.IP + ";" + o.branch + ";rport=" + o.sipPort

+ "\r\n" +
                        "From: <sip:8001@" + Serveripp + ">;tag=" + o.TAG + "\r\n" +
                        "To: <sip:" + o.TEL + "@" + Serveripp + ">;" + o.byeTag + "\r\n" +
                        "Contact: <sip:8001@" + Serveripp + ";transport=udp>\r\n" +
                        o.CallID + "\r\n" +
                        "CSeq: 272301 BYE\r\n" +
                        "User-Agent: CPhoneC.Com OSIP 2.2\r\n" +
                        "Allow: INVITE,ACK,CANCEL,BYE,NOTIFY,REFER,MESSAGE,INFO,PRACK\r\n" +
                        "Max-Forwards: 70\r\n" +
                        "Content-Length: 0";



                        byte[] bye = System.Text.Encoding.UTF8.GetBytes(strbye);
                        IPEndPoint ip = new IPEndPoint(IPAddress.Parse(o.IP), o.sipPort);
                        udpclient.Send(bye, bye.Length, ip);

                        #region 接收序列生成录音文件

                        o.Rpk = o.Rpk.OrderBy(a => a.Timestamp).Skip(play2021 + 50).ToList();

                        SaveFile("2021", o.TEL, "yuxiantongda", 25, o.Rpk);

                        //清除接收的音频数据
                        o.Rpk.Clear();

                        m_comm_MessageEvent(Color.Blue, "2021：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");
                        new LogDAL().AddLog("10秒已到，主动挂机" + "\r\n", "2021");
                        #endregion
                    }
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2021口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2021()
        {
            //2012开始播放
            play2021++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("yuxiantongda.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2021 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);

                //udpclient2012.Connect(ipendpoint2012);
                udpclient2021.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2021);

                Thread.Sleep(19);
                i++;
            }


        }
        #endregion

        #region 2022口的挂机和放音操作
        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2022()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("卡住等数据  " + DateTime.Now + "   ");
                    byte[] bytes = udpclient2022.Receive(ref ipendpoint2022);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2022 == 0)
                    {
                        Thread t2022 = new Thread(PlayWav2022);
                        t2022.IsBackground = true;
                        t2022.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2022", bytes);

                    FXO o = list.First(a => a.LoginName == "2022");
                    Console.WriteLine("接收Rpk包  " + DateTime.Now + "   " + o.Rpk.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2012 是2012这个口放音使用的音频文件的Rpk包长度
                    if (o.Rpk.Count > (play2022 + 500))
                    {
                        Console.WriteLine("10秒Rpk包  " + DateTime.Now);
                        string strbye = "BYE sip:" + o.TEL + "@" + Serveripp + " SIP/2.0\r\n" +
                        "Via: SIP/2.0/UDP " + Serveripp + ";received=" + o.IP + ";" + o.branch + ";rport=" + o.sipPort

+ "\r\n" +
                        "From: <sip:8001@" + Serveripp + ">;tag=" + o.TAG + "\r\n" +
                        "To: <sip:" + o.TEL + "@" + Serveripp + ">;" + o.byeTag + "\r\n" +
                        "Contact: <sip:8001@" + Serveripp + ";transport=udp>\r\n" +
                        o.CallID + "\r\n" +
                        "CSeq: 272301 BYE\r\n" +
                        "User-Agent: CPhoneC.Com OSIP 2.2\r\n" +
                        "Allow: INVITE,ACK,CANCEL,BYE,NOTIFY,REFER,MESSAGE,INFO,PRACK\r\n" +
                        "Max-Forwards: 70\r\n" +
                        "Content-Length: 0";



                        byte[] bye = System.Text.Encoding.UTF8.GetBytes(strbye);
                        IPEndPoint ip = new IPEndPoint(IPAddress.Parse(o.IP), o.sipPort);
                        udpclient.Send(bye, bye.Length, ip);

                        #region 接收序列生成录音文件

                        o.Rpk = o.Rpk.OrderBy(a => a.Timestamp).Skip(play2022 + 50).ToList();

                        SaveFile("2022", o.TEL, "yuxiantongda", 25, o.Rpk);

                        //清除接收的音频数据
                        o.Rpk.Clear();

                        m_comm_MessageEvent(Color.Blue, "2022：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");
                        new LogDAL().AddLog("10秒已到，主动挂机" + "\r\n", "2022");
                        #endregion
                    }
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2022口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2022()
        {
            //2012开始播放
            play2022++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("yuxiantongda.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2022 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);

                //udpclient2012.Connect(ipendpoint2012);
                udpclient2022.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2022);

                Thread.Sleep(19);
                i++;
            }


        }
        #endregion

        #region 2023口的挂机和放音操作
        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2023()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("卡住等数据  " + DateTime.Now + "   ");
                    byte[] bytes = udpclient2023.Receive(ref ipendpoint2023);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2023 == 0)
                    {
                        Thread t2023 = new Thread(PlayWav2023);
                        t2023.IsBackground = true;
                        t2023.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2023", bytes);

                    FXO o = list.First(a => a.LoginName == "2023");
                    Console.WriteLine("接收Rpk包  " + DateTime.Now + "   " + o.Rpk.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2012 是2012这个口放音使用的音频文件的Rpk包长度
                    if (o.Rpk.Count > (play2023 + 500))
                    {
                        Console.WriteLine("10秒Rpk包  " + DateTime.Now);
                        string strbye = "BYE sip:" + o.TEL + "@" + Serveripp + " SIP/2.0\r\n" +
                        "Via: SIP/2.0/UDP " + Serveripp + ";received=" + o.IP + ";" + o.branch + ";rport=" + o.sipPort

+ "\r\n" +
                        "From: <sip:8001@" + Serveripp + ">;tag=" + o.TAG + "\r\n" +
                        "To: <sip:" + o.TEL + "@" + Serveripp + ">;" + o.byeTag + "\r\n" +
                        "Contact: <sip:8001@" + Serveripp + ";transport=udp>\r\n" +
                        o.CallID + "\r\n" +
                        "CSeq: 272301 BYE\r\n" +
                        "User-Agent: CPhoneC.Com OSIP 2.2\r\n" +
                        "Allow: INVITE,ACK,CANCEL,BYE,NOTIFY,REFER,MESSAGE,INFO,PRACK\r\n" +
                        "Max-Forwards: 70\r\n" +
                        "Content-Length: 0";



                        byte[] bye = System.Text.Encoding.UTF8.GetBytes(strbye);
                        IPEndPoint ip = new IPEndPoint(IPAddress.Parse(o.IP), o.sipPort);
                        udpclient.Send(bye, bye.Length, ip);

                        #region 接收序列生成录音文件

                        o.Rpk = o.Rpk.OrderBy(a => a.Timestamp).Skip(play2023 + 50).ToList();

                        SaveFile("2023", o.TEL, "yuxiantongda", 25, o.Rpk);

                        //清除接收的音频数据
                        o.Rpk.Clear();

                        m_comm_MessageEvent(Color.Blue, "2023：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");
                        new LogDAL().AddLog("10秒已到，主动挂机" + "\r\n", "2023");
                        #endregion
                    }
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2023口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2023()
        {
            //2012开始播放
            play2023++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("yuxiantongda.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2023 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);

                //udpclient2012.Connect(ipendpoint2012);
                udpclient2023.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2023);

                Thread.Sleep(19);
                i++;
            }


        }
        #endregion

        #region 2024口的挂机和放音操作
        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2024()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("卡住等数据  " + DateTime.Now + "   ");
                    byte[] bytes = udpclient2024.Receive(ref ipendpoint2024);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2024 == 0)
                    {
                        Thread t2024 = new Thread(PlayWav2024);
                        t2024.IsBackground = true;
                        t2024.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2024", bytes);

                    FXO o = list.First(a => a.LoginName == "2024");
                    Console.WriteLine("接收Rpk包  " + DateTime.Now + "   " + o.Rpk.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2012 是2012这个口放音使用的音频文件的Rpk包长度
                    if (o.Rpk.Count > (play2024 + 500))
                    {
                        Console.WriteLine("10秒Rpk包  " + DateTime.Now);
                        string strbye = "BYE sip:" + o.TEL + "@" + Serveripp + " SIP/2.0\r\n" +
                        "Via: SIP/2.0/UDP " + Serveripp + ";received=" + o.IP + ";" + o.branch + ";rport=" + o.sipPort

+ "\r\n" +
                        "From: <sip:8001@" + Serveripp + ">;tag=" + o.TAG + "\r\n" +
                        "To: <sip:" + o.TEL + "@" + Serveripp + ">;" + o.byeTag + "\r\n" +
                        "Contact: <sip:8001@" + Serveripp + ";transport=udp>\r\n" +
                        o.CallID + "\r\n" +
                        "CSeq: 272301 BYE\r\n" +
                        "User-Agent: CPhoneC.Com OSIP 2.2\r\n" +
                        "Allow: INVITE,ACK,CANCEL,BYE,NOTIFY,REFER,MESSAGE,INFO,PRACK\r\n" +
                        "Max-Forwards: 70\r\n" +
                        "Content-Length: 0";



                        byte[] bye = System.Text.Encoding.UTF8.GetBytes(strbye);
                        IPEndPoint ip = new IPEndPoint(IPAddress.Parse(o.IP), o.sipPort);
                        udpclient.Send(bye, bye.Length, ip);

                        #region 接收序列生成录音文件

                        o.Rpk = o.Rpk.OrderBy(a => a.Timestamp).Skip(play2024 + 50).ToList();

                        SaveFile("2024", o.TEL, "yuxiantongda", 25, o.Rpk);

                        //清除接收的音频数据
                        o.Rpk.Clear();

                        m_comm_MessageEvent(Color.Blue, "2024：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");
                        new LogDAL().AddLog("10秒已到，主动挂机" + "\r\n", "2024");
                        #endregion
                    }
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2024口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2024()
        {
            //2012开始播放
            play2024++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("yuxiantongda.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2024 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);

                //udpclient2012.Connect(ipendpoint2012);
                udpclient2024.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2024);

                Thread.Sleep(19);
                i++;
            }


        }
        #endregion



        #region 2025口的挂机和放音操作
        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2025()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("卡住等数据  " + DateTime.Now + "   ");
                    byte[] bytes = udpclient2025.Receive(ref ipendpoint2025);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2025 == 0)
                    {
                        Thread t2025 = new Thread(PlayWav2025);
                        t2025.IsBackground = true;
                        t2025.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2025", bytes);

                    FXO o = list.First(a => a.LoginName == "2025");
                    Console.WriteLine("接收Rpk包  " + DateTime.Now + "   " + o.Rpk.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2012 是2012这个口放音使用的音频文件的Rpk包长度
                    if (o.Rpk.Count > (play2025 + 500))
                    {
                        Console.WriteLine("10秒Rpk包  " + DateTime.Now);
                        string strbye = "BYE sip:" + o.TEL + "@" + Serveripp + " SIP/2.0\r\n" +
                        "Via: SIP/2.0/UDP " + Serveripp + ";received=" + o.IP + ";" + o.branch + ";rport=" + o.sipPort

+ "\r\n" +
                        "From: <sip:8001@" + Serveripp + ">;tag=" + o.TAG + "\r\n" +
                        "To: <sip:" + o.TEL + "@" + Serveripp + ">;" + o.byeTag + "\r\n" +
                        "Contact: <sip:8001@" + Serveripp + ";transport=udp>\r\n" +
                        o.CallID + "\r\n" +
                        "CSeq: 272301 BYE\r\n" +
                        "User-Agent: CPhoneC.Com OSIP 2.2\r\n" +
                        "Allow: INVITE,ACK,CANCEL,BYE,NOTIFY,REFER,MESSAGE,INFO,PRACK\r\n" +
                        "Max-Forwards: 70\r\n" +
                        "Content-Length: 0";



                        byte[] bye = System.Text.Encoding.UTF8.GetBytes(strbye);
                        IPEndPoint ip = new IPEndPoint(IPAddress.Parse(o.IP), o.sipPort);
                        udpclient.Send(bye, bye.Length, ip);

                        #region 接收序列生成录音文件

                        o.Rpk = o.Rpk.OrderBy(a => a.Timestamp).Skip(play2025 + 50).ToList();

                        SaveFile("2025", o.TEL, "chengtong", 26, o.Rpk, 3);

                        //清除接收的音频数据
                        o.Rpk.Clear();

                        m_comm_MessageEvent(Color.Blue, "2025：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");
                        new LogDAL().AddLog("10秒已到，主动挂机" + "\r\n", "2025");
                        #endregion
                    }
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2025口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2025()
        {
            //2012开始播放
            play2025++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("chengtong.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2025 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);

                //udpclient2012.Connect(ipendpoint2012);
                udpclient2025.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2025);

                Thread.Sleep(19);
                i++;
            }


        }
        #endregion

        #region 2026口的挂机和放音操作
        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2026()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("卡住等数据  " + DateTime.Now + "   ");
                    byte[] bytes = udpclient2026.Receive(ref ipendpoint2026);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2026 == 0)
                    {
                        Thread t2026 = new Thread(PlayWav2026);
                        t2026.IsBackground = true;
                        t2026.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2026", bytes);

                    FXO o = list.First(a => a.LoginName == "2026");
                    Console.WriteLine("接收Rpk包  " + DateTime.Now + "   " + o.Rpk.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2012 是2012这个口放音使用的音频文件的Rpk包长度
                    if (o.Rpk.Count > (play2026 + 500))
                    {
                        Console.WriteLine("10秒Rpk包  " + DateTime.Now);
                        string strbye = "BYE sip:" + o.TEL + "@" + Serveripp + " SIP/2.0\r\n" +
                        "Via: SIP/2.0/UDP " + Serveripp + ";received=" + o.IP + ";" + o.branch + ";rport=" + o.sipPort + "\r\n" +
                        "From: <sip:8001@" + Serveripp + ">;tag=" + o.TAG + "\r\n" +
                        "To: <sip:" + o.TEL + "@" + Serveripp + ">;" + o.byeTag + "\r\n" +
                        "Contact: <sip:8001@" + Serveripp + ";transport=udp>\r\n" +
                        o.CallID + "\r\n" +
                        "CSeq: 272301 BYE\r\n" +
                        "User-Agent: CPhoneC.Com OSIP 2.2\r\n" +
                        "Allow: INVITE,ACK,CANCEL,BYE,NOTIFY,REFER,MESSAGE,INFO,PRACK\r\n" +
                        "Max-Forwards: 70\r\n" +
                        "Content-Length: 0";



                        byte[] bye = System.Text.Encoding.UTF8.GetBytes(strbye);
                        IPEndPoint ip = new IPEndPoint(IPAddress.Parse(o.IP), o.sipPort);
                        udpclient.Send(bye, bye.Length, ip);

                        #region 接收序列生成录音文件

                        o.Rpk = o.Rpk.OrderBy(a => a.Timestamp).Skip(play2026 + 50).ToList();

                        SaveFile("2026", o.TEL, "chengtong", 26, o.Rpk, 3);

                        //清除接收的音频数据
                        o.Rpk.Clear();

                        m_comm_MessageEvent(Color.Blue, "2026：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");
                        new LogDAL().AddLog("10秒已到，主动挂机" + "\r\n", "2026");
                        #endregion
                    }
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2026口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2026()
        {
            //2012开始播放
            play2026++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("chengtong.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2026 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);

                //udpclient2012.Connect(ipendpoint2012);
                udpclient2026.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2026);

                Thread.Sleep(19);
                i++;
            }


        }
        #endregion

        #region 2027口的挂机和放音操作
        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2027()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("卡住等数据  " + DateTime.Now + "   ");
                    byte[] bytes = udpclient2027.Receive(ref ipendpoint2027);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2027 == 0)
                    {
                        Thread t2027 = new Thread(PlayWav2027);
                        t2027.IsBackground = true;
                        t2027.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2027", bytes);

                    FXO o = list.First(a => a.LoginName == "2027");
                    Console.WriteLine("接收Rpk包  " + DateTime.Now + "   " + o.Rpk.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2012 是2012这个口放音使用的音频文件的Rpk包长度
                    if (o.Rpk.Count > (play2027 + 500))
                    {
                        Console.WriteLine("10秒Rpk包  " + DateTime.Now);
                        string strbye = "BYE sip:" + o.TEL + "@" + Serveripp + " SIP/2.0\r\n" +
                        "Via: SIP/2.0/UDP " + Serveripp + ";received=" + o.IP + ";" + o.branch + ";rport=" + o.sipPort

+ "\r\n" +
                        "From: <sip:8001@" + Serveripp + ">;tag=" + o.TAG + "\r\n" +
                        "To: <sip:" + o.TEL + "@" + Serveripp + ">;" + o.byeTag + "\r\n" +
                        "Contact: <sip:8001@" + Serveripp + ";transport=udp>\r\n" +
                        o.CallID + "\r\n" +
                        "CSeq: 272301 BYE\r\n" +
                        "User-Agent: CPhoneC.Com OSIP 2.2\r\n" +
                        "Allow: INVITE,ACK,CANCEL,BYE,NOTIFY,REFER,MESSAGE,INFO,PRACK\r\n" +
                        "Max-Forwards: 70\r\n" +
                        "Content-Length: 0";



                        byte[] bye = System.Text.Encoding.UTF8.GetBytes(strbye);
                        IPEndPoint ip = new IPEndPoint(IPAddress.Parse(o.IP), o.sipPort);
                        udpclient.Send(bye, bye.Length, ip);

                        #region 接收序列生成录音文件

                        o.Rpk = o.Rpk.OrderBy(a => a.Timestamp).Skip(play2027 + 50).ToList();

                        SaveFile("2027", o.TEL, "chengtong", 26, o.Rpk, 3);

                        //清除接收的音频数据
                        o.Rpk.Clear();

                        m_comm_MessageEvent(Color.Blue, "2027：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");
                        new LogDAL().AddLog("10秒已到，主动挂机" + "\r\n", "2027");
                        #endregion
                    }
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2027口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2027()
        {
            //2012开始播放
            play2027++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("chengtong.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2027 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);

                //udpclient2012.Connect(ipendpoint2012);
                udpclient2027.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2027);

                Thread.Sleep(19);
                i++;
            }


        }
        #endregion

        #region 2028口的挂机和放音操作
        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2028()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("卡住等数据  " + DateTime.Now + "   ");
                    byte[] bytes = udpclient2028.Receive(ref ipendpoint2028);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2028 == 0)
                    {
                        Thread t2028 = new Thread(PlayWav2028);
                        t2028.IsBackground = true;
                        t2028.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2028", bytes);

                    FXO o = list.First(a => a.LoginName == "2028");
                    Console.WriteLine("接收Rpk包  " + DateTime.Now + "   " + o.Rpk.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2012 是2012这个口放音使用的音频文件的Rpk包长度
                    if (o.Rpk.Count > (play2028 + 500))
                    {
                        Console.WriteLine("10秒Rpk包  " + DateTime.Now);
                        string strbye = "BYE sip:" + o.TEL + "@" + Serveripp + " SIP/2.0\r\n" +
                        "Via: SIP/2.0/UDP " + Serveripp + ";received=" + o.IP + ";" + o.branch + ";rport=" + o.sipPort

+ "\r\n" +
                        "From: <sip:8001@" + Serveripp + ">;tag=" + o.TAG + "\r\n" +
                        "To: <sip:" + o.TEL + "@" + Serveripp + ">;" + o.byeTag + "\r\n" +
                        "Contact: <sip:8001@" + Serveripp + ";transport=udp>\r\n" +
                        o.CallID + "\r\n" +
                        "CSeq: 272301 BYE\r\n" +
                        "User-Agent: CPhoneC.Com OSIP 2.2\r\n" +
                        "Allow: INVITE,ACK,CANCEL,BYE,NOTIFY,REFER,MESSAGE,INFO,PRACK\r\n" +
                        "Max-Forwards: 70\r\n" +
                        "Content-Length: 0";



                        byte[] bye = System.Text.Encoding.UTF8.GetBytes(strbye);
                        IPEndPoint ip = new IPEndPoint(IPAddress.Parse(o.IP), o.sipPort);
                        udpclient.Send(bye, bye.Length, ip);

                        #region 接收序列生成录音文件

                        o.Rpk = o.Rpk.OrderBy(a => a.Timestamp).Skip(play2028 + 50).ToList();

                        SaveFile("2028", o.TEL, "chengtong", 26, o.Rpk, 3);

                        //清除接收的音频数据
                        o.Rpk.Clear();

                        m_comm_MessageEvent(Color.Blue, "2028：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");
                        new LogDAL().AddLog("10秒已到，主动挂机" + "\r\n", "2028");
                        #endregion
                    }
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2028口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2028()
        {
            //2012开始播放
            play2028++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("chengtong.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2028 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);

                //udpclient2012.Connect(ipendpoint2012);
                udpclient2028.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2028);

                Thread.Sleep(19);
                i++;
            }


        }
        #endregion


        #region 2029口的挂机和放音操作
        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2029()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("卡住等数据  " + DateTime.Now + "   ");
                    byte[] bytes = udpclient2029.Receive(ref ipendpoint2029);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2029 == 0)
                    {
                        Thread t2029 = new Thread(PlayWav2029);
                        t2029.IsBackground = true;
                        t2029.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2029", bytes);

                    FXO o = list.First(a => a.LoginName == "2029");
                    Console.WriteLine("接收Rpk包  " + DateTime.Now + "   " + o.Rpk.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2012 是2012这个口放音使用的音频文件的Rpk包长度
                    if (o.Rpk.Count > (play2029 + 500))
                    {
                        Console.WriteLine("10秒Rpk包  " + DateTime.Now);
                        string strbye = "BYE sip:" + o.TEL + "@" + Serveripp + " SIP/2.0\r\n" +
                        "Via: SIP/2.0/UDP " + Serveripp + ";received=" + o.IP + ";" + o.branch + ";rport=" + o.sipPort

+ "\r\n" +
                        "From: <sip:8001@" + Serveripp + ">;tag=" + o.TAG + "\r\n" +
                        "To: <sip:" + o.TEL + "@" + Serveripp + ">;" + o.byeTag + "\r\n" +
                        "Contact: <sip:8001@" + Serveripp + ";transport=udp>\r\n" +
                        o.CallID + "\r\n" +
                        "CSeq: 272301 BYE\r\n" +
                        "User-Agent: CPhoneC.Com OSIP 2.2\r\n" +
                        "Allow: INVITE,ACK,CANCEL,BYE,NOTIFY,REFER,MESSAGE,INFO,PRACK\r\n" +
                        "Max-Forwards: 70\r\n" +
                        "Content-Length: 0";



                        byte[] bye = System.Text.Encoding.UTF8.GetBytes(strbye);
                        IPEndPoint ip = new IPEndPoint(IPAddress.Parse(o.IP), o.sipPort);
                        udpclient.Send(bye, bye.Length, ip);

                        #region 接收序列生成录音文件

                        o.Rpk = o.Rpk.OrderBy(a => a.Timestamp).Skip(play2029 + 50).ToList();

                        SaveFile("2029", o.TEL, "xinshiji", 28, o.Rpk);

                        //清除接收的音频数据
                        o.Rpk.Clear();

                        m_comm_MessageEvent(Color.Blue, "2029：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");
                        new LogDAL().AddLog("10秒已到，主动挂机" + "\r\n", "2029");
                        #endregion
                    }
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2029口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2029()
        {
            //2012开始播放
            play2029++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("xinshiji.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2029 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);

                //udpclient2012.Connect(ipendpoint2012);
                udpclient2029.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2029);

                Thread.Sleep(19);
                i++;
            }


        }
        #endregion

        #region 2030口的挂机和放音操作
        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2030()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("卡住等数据  " + DateTime.Now + "   ");
                    byte[] bytes = udpclient2030.Receive(ref ipendpoint2030);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2030 == 0)
                    {
                        Thread t2030 = new Thread(PlayWav2030);
                        t2030.IsBackground = true;
                        t2030.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2030", bytes);

                    FXO o = list.First(a => a.LoginName == "2030");
                    Console.WriteLine("接收Rpk包  " + DateTime.Now + "   " + o.Rpk.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2012 是2012这个口放音使用的音频文件的Rpk包长度
                    if (o.Rpk.Count > (play2030 + 500))
                    {
                        Console.WriteLine("10秒Rpk包  " + DateTime.Now);
                        string strbye = "BYE sip:" + o.TEL + "@" + Serveripp + " SIP/2.0\r\n" +
                        "Via: SIP/2.0/UDP " + Serveripp + ";received=" + o.IP + ";" + o.branch + ";rport=" + o.sipPort

+ "\r\n" +
                        "From: <sip:8001@" + Serveripp + ">;tag=" + o.TAG + "\r\n" +
                        "To: <sip:" + o.TEL + "@" + Serveripp + ">;" + o.byeTag + "\r\n" +
                        "Contact: <sip:8001@" + Serveripp + ";transport=udp>\r\n" +
                        o.CallID + "\r\n" +
                        "CSeq: 272301 BYE\r\n" +
                        "User-Agent: CPhoneC.Com OSIP 2.2\r\n" +
                        "Allow: INVITE,ACK,CANCEL,BYE,NOTIFY,REFER,MESSAGE,INFO,PRACK\r\n" +
                        "Max-Forwards: 70\r\n" +
                        "Content-Length: 0";



                        byte[] bye = System.Text.Encoding.UTF8.GetBytes(strbye);
                        IPEndPoint ip = new IPEndPoint(IPAddress.Parse(o.IP), o.sipPort);
                        udpclient.Send(bye, bye.Length, ip);

                        #region 接收序列生成录音文件

                        o.Rpk = o.Rpk.OrderBy(a => a.Timestamp).Skip(play2030 + 50).ToList();

                        SaveFile("2030", o.TEL, "xinshiji", 28, o.Rpk);

                        //清除接收的音频数据
                        o.Rpk.Clear();

                        m_comm_MessageEvent(Color.Blue, "2030：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");
                        new LogDAL().AddLog("10秒已到，主动挂机" + "\r\n", "2030");
                        #endregion
                    }
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2030口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2030()
        {
            //2012开始播放
            play2030++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("xinshiji.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2030 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);

                //udpclient2012.Connect(ipendpoint2012);
                udpclient2030.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2030);

                Thread.Sleep(19);
                i++;
            }


        }
        #endregion

        #region 2031口的挂机和放音操作
        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2031()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("卡住等数据  " + DateTime.Now + "   ");
                    byte[] bytes = udpclient2031.Receive(ref ipendpoint2031);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2031 == 0)
                    {
                        Thread t2031 = new Thread(PlayWav2031);
                        t2031.IsBackground = true;
                        t2031.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2031", bytes);

                    FXO o = list.First(a => a.LoginName == "2031");
                    Console.WriteLine("接收Rpk包  " + DateTime.Now + "   " + o.Rpk.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2012 是2012这个口放音使用的音频文件的Rpk包长度
                    if (o.Rpk.Count > (play2031 + 500))
                    {
                        Console.WriteLine("10秒Rpk包  " + DateTime.Now);
                        string strbye = "BYE sip:" + o.TEL + "@" + Serveripp + " SIP/2.0\r\n" +
                        "Via: SIP/2.0/UDP " + Serveripp + ";received=" + o.IP + ";" + o.branch + ";rport=" + o.sipPort

+ "\r\n" +
                        "From: <sip:8001@" + Serveripp + ">;tag=" + o.TAG + "\r\n" +
                        "To: <sip:" + o.TEL + "@" + Serveripp + ">;" + o.byeTag + "\r\n" +
                        "Contact: <sip:8001@" + Serveripp + ";transport=udp>\r\n" +
                        o.CallID + "\r\n" +
                        "CSeq: 272301 BYE\r\n" +
                        "User-Agent: CPhoneC.Com OSIP 2.2\r\n" +
                        "Allow: INVITE,ACK,CANCEL,BYE,NOTIFY,REFER,MESSAGE,INFO,PRACK\r\n" +
                        "Max-Forwards: 70\r\n" +
                        "Content-Length: 0";



                        byte[] bye = System.Text.Encoding.UTF8.GetBytes(strbye);
                        IPEndPoint ip = new IPEndPoint(IPAddress.Parse(o.IP), o.sipPort);
                        udpclient.Send(bye, bye.Length, ip);

                        #region 接收序列生成录音文件

                        o.Rpk = o.Rpk.OrderBy(a => a.Timestamp).Skip(play2031 + 50).ToList();

                        SaveFile("2031", o.TEL, "xinshiji", 28, o.Rpk);

                        //清除接收的音频数据
                        o.Rpk.Clear();

                        m_comm_MessageEvent(Color.Blue, "2031：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");
                        new LogDAL().AddLog("10秒已到，主动挂机" + "\r\n", "2031");
                        #endregion
                    }
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2031口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2031()
        {
            //2012开始播放
            play2031++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("xinshiji.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2031 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);

                //udpclient2012.Connect(ipendpoint2012);
                udpclient2031.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2031);

                Thread.Sleep(19);
                i++;
            }


        }
        #endregion

        #region 2032口的挂机和放音操作
        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2032()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("卡住等数据  " + DateTime.Now + "   ");
                    byte[] bytes = udpclient2032.Receive(ref ipendpoint2032);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2032 == 0)
                    {
                        Thread t2032 = new Thread(PlayWav2032);
                        t2032.IsBackground = true;
                        t2032.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2032", bytes);

                    FXO o = list.First(a => a.LoginName == "2032");
                    Console.WriteLine("接收Rpk包  " + DateTime.Now + "   " + o.Rpk.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2012 是2012这个口放音使用的音频文件的Rpk包长度
                    if (o.Rpk.Count > (play2032 + 500))
                    {
                        Console.WriteLine("10秒Rpk包  " + DateTime.Now);
                        string strbye = "BYE sip:" + o.TEL + "@" + Serveripp + " SIP/2.0\r\n" +
                        "Via: SIP/2.0/UDP " + Serveripp + ";received=" + o.IP + ";" + o.branch + ";rport=" + o.sipPort

+ "\r\n" +
                        "From: <sip:8001@" + Serveripp + ">;tag=" + o.TAG + "\r\n" +
                        "To: <sip:" + o.TEL + "@" + Serveripp + ">;" + o.byeTag + "\r\n" +
                        "Contact: <sip:8001@" + Serveripp + ";transport=udp>\r\n" +
                        o.CallID + "\r\n" +
                        "CSeq: 272301 BYE\r\n" +
                        "User-Agent: CPhoneC.Com OSIP 2.2\r\n" +
                        "Allow: INVITE,ACK,CANCEL,BYE,NOTIFY,REFER,MESSAGE,INFO,PRACK\r\n" +
                        "Max-Forwards: 70\r\n" +
                        "Content-Length: 0";



                        byte[] bye = System.Text.Encoding.UTF8.GetBytes(strbye);
                        IPEndPoint ip = new IPEndPoint(IPAddress.Parse(o.IP), o.sipPort);
                        udpclient.Send(bye, bye.Length, ip);

                        #region 接收序列生成录音文件

                        o.Rpk = o.Rpk.OrderBy(a => a.Timestamp).Skip(play2032 + 50).ToList();

                        SaveFile("2032", o.TEL, "xinshiji", 28, o.Rpk);

                        //清除接收的音频数据
                        o.Rpk.Clear();

                        m_comm_MessageEvent(Color.Blue, "2032：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");
                        new LogDAL().AddLog("10秒已到，主动挂机" + "\r\n", "2032");
                        #endregion
                    }
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2032口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2032()
        {
            //2012开始播放
            play2032++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("xinshiji.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2032 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);

                //udpclient2012.Connect(ipendpoint2012);
                udpclient2032.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2032);

                Thread.Sleep(19);
                i++;
            }


        }
        #endregion




        #region 2033口的挂机和放音操作
        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2033()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("卡住等数据  " + DateTime.Now + "   ");
                    byte[] bytes = udpclient2033.Receive(ref ipendpoint2033);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2033 == 0)
                    {
                        Thread t2033 = new Thread(PlayWav2033);
                        t2033.IsBackground = true;
                        t2033.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2033", bytes);

                    FXO o = list.First(a => a.LoginName == "2033");
                    Console.WriteLine("接收Rpk包  " + DateTime.Now + "   " + o.Rpk.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2012 是2012这个口放音使用的音频文件的Rpk包长度
                    if (o.Rpk.Count > (play2033 + 500))
                    {
                        Console.WriteLine("10秒Rpk包  " + DateTime.Now);
                        string strbye = "BYE sip:" + o.TEL + "@" + Serveripp + " SIP/2.0\r\n" +
                        "Via: SIP/2.0/UDP " + Serveripp + ";received=" + o.IP + ";" + o.branch + ";rport=" + o.sipPort

+ "\r\n" +
                        "From: <sip:8001@" + Serveripp + ">;tag=" + o.TAG + "\r\n" +
                        "To: <sip:" + o.TEL + "@" + Serveripp + ">;" + o.byeTag + "\r\n" +
                        "Contact: <sip:8001@" + Serveripp + ";transport=udp>\r\n" +
                        o.CallID + "\r\n" +
                        "CSeq: 272301 BYE\r\n" +
                        "User-Agent: CPhoneC.Com OSIP 2.2\r\n" +
                        "Allow: INVITE,ACK,CANCEL,BYE,NOTIFY,REFER,MESSAGE,INFO,PRACK\r\n" +
                        "Max-Forwards: 70\r\n" +
                        "Content-Length: 0";



                        byte[] bye = System.Text.Encoding.UTF8.GetBytes(strbye);
                        IPEndPoint ip = new IPEndPoint(IPAddress.Parse(o.IP), o.sipPort);
                        udpclient.Send(bye, bye.Length, ip);

                        #region 接收序列生成录音文件

                        o.Rpk = o.Rpk.OrderBy(a => a.Timestamp).Skip(play2033 + 50).ToList();

                        SaveFile("2033", o.TEL, "zhanchi", 29, o.Rpk);

                        //清除接收的音频数据
                        o.Rpk.Clear();

                        m_comm_MessageEvent(Color.Blue, "2033：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");
                        new LogDAL().AddLog("10秒已到，主动挂机" + "\r\n", "2033");
                        #endregion
                    }
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2033口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2033()
        {
            //2012开始播放
            play2033++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("zhanchi.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2033 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);

                //udpclient2012.Connect(ipendpoint2012);
                udpclient2033.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2033);

                Thread.Sleep(19);
                i++;
            }


        }
        #endregion

        #region 2034口的挂机和放音操作
        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2034()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("卡住等数据  " + DateTime.Now + "   ");
                    byte[] bytes = udpclient2034.Receive(ref ipendpoint2034);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2034 == 0)
                    {
                        Thread t2034 = new Thread(PlayWav2034);
                        t2034.IsBackground = true;
                        t2034.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2034", bytes);

                    FXO o = list.First(a => a.LoginName == "2034");
                    Console.WriteLine("接收Rpk包  " + DateTime.Now + "   " + o.Rpk.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2012 是2012这个口放音使用的音频文件的Rpk包长度
                    if (o.Rpk.Count > (play2034 + 500))
                    {
                        Console.WriteLine("10秒Rpk包  " + DateTime.Now);
                        string strbye = "BYE sip:" + o.TEL + "@" + Serveripp + " SIP/2.0\r\n" +
                        "Via: SIP/2.0/UDP " + Serveripp + ";received=" + o.IP + ";" + o.branch + ";rport=" + o.sipPort

+ "\r\n" +
                        "From: <sip:8001@" + Serveripp + ">;tag=" + o.TAG + "\r\n" +
                        "To: <sip:" + o.TEL + "@" + Serveripp + ">;" + o.byeTag + "\r\n" +
                        "Contact: <sip:8001@" + Serveripp + ";transport=udp>\r\n" +
                        o.CallID + "\r\n" +
                        "CSeq: 272301 BYE\r\n" +
                        "User-Agent: CPhoneC.Com OSIP 2.2\r\n" +
                        "Allow: INVITE,ACK,CANCEL,BYE,NOTIFY,REFER,MESSAGE,INFO,PRACK\r\n" +
                        "Max-Forwards: 70\r\n" +
                        "Content-Length: 0";



                        byte[] bye = System.Text.Encoding.UTF8.GetBytes(strbye);
                        IPEndPoint ip = new IPEndPoint(IPAddress.Parse(o.IP), o.sipPort);
                        udpclient.Send(bye, bye.Length, ip);

                        #region 接收序列生成录音文件

                        o.Rpk = o.Rpk.OrderBy(a => a.Timestamp).Skip(play2034 + 50).ToList();

                        SaveFile("2034", o.TEL, "zhanchi", 29, o.Rpk);

                        //清除接收的音频数据
                        o.Rpk.Clear();

                        m_comm_MessageEvent(Color.Blue, "2034：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");
                        new LogDAL().AddLog("10秒已到，主动挂机" + "\r\n", "2034");
                        #endregion
                    }
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2034口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2034()
        {
            //2012开始播放
            play2034++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("zhanchi.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2034 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);

                //udpclient2012.Connect(ipendpoint2012);
                udpclient2034.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2034);

                Thread.Sleep(19);
                i++;
            }


        }
        #endregion

        #region 2035口的挂机和放音操作
        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2035()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("卡住等数据  " + DateTime.Now + "   ");
                    byte[] bytes = udpclient2035.Receive(ref ipendpoint2035);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2035 == 0)
                    {
                        Thread t2035 = new Thread(PlayWav2035);
                        t2035.IsBackground = true;
                        t2035.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2035", bytes);

                    FXO o = list.First(a => a.LoginName == "2035");
                    Console.WriteLine("接收Rpk包  " + DateTime.Now + "   " + o.Rpk.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2012 是2012这个口放音使用的音频文件的Rpk包长度
                    if (o.Rpk.Count > (play2035 + 500))
                    {
                        Console.WriteLine("10秒Rpk包  " + DateTime.Now);
                        string strbye = "BYE sip:" + o.TEL + "@" + Serveripp + " SIP/2.0\r\n" +
                        "Via: SIP/2.0/UDP " + Serveripp + ";received=" + o.IP + ";" + o.branch + ";rport=" + o.sipPort

+ "\r\n" +
                        "From: <sip:8001@" + Serveripp + ">;tag=" + o.TAG + "\r\n" +
                        "To: <sip:" + o.TEL + "@" + Serveripp + ">;" + o.byeTag + "\r\n" +
                        "Contact: <sip:8001@" + Serveripp + ";transport=udp>\r\n" +
                        o.CallID + "\r\n" +
                        "CSeq: 272301 BYE\r\n" +
                        "User-Agent: CPhoneC.Com OSIP 2.2\r\n" +
                        "Allow: INVITE,ACK,CANCEL,BYE,NOTIFY,REFER,MESSAGE,INFO,PRACK\r\n" +
                        "Max-Forwards: 70\r\n" +
                        "Content-Length: 0";



                        byte[] bye = System.Text.Encoding.UTF8.GetBytes(strbye);
                        IPEndPoint ip = new IPEndPoint(IPAddress.Parse(o.IP), o.sipPort);
                        udpclient.Send(bye, bye.Length, ip);

                        #region 接收序列生成录音文件

                        o.Rpk = o.Rpk.OrderBy(a => a.Timestamp).Skip(play2035 + 50).ToList();

                        SaveFile("2035", o.TEL, "zhanchi", 29, o.Rpk);

                        //清除接收的音频数据
                        o.Rpk.Clear();

                        m_comm_MessageEvent(Color.Blue, "2035：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");
                        new LogDAL().AddLog("10秒已到，主动挂机" + "\r\n", "2035");
                        #endregion
                    }
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2035口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2035()
        {
            //2012开始播放
            play2035++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("zhanchi.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2035 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);

                //udpclient2012.Connect(ipendpoint2012);
                udpclient2035.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2035);

                Thread.Sleep(19);
                i++;
            }


        }
        #endregion

        #region 2036口的挂机和放音操作
        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2036()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("卡住等数据  " + DateTime.Now + "   ");
                    byte[] bytes = udpclient2036.Receive(ref ipendpoint2036);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2036 == 0)
                    {
                        Thread t2036 = new Thread(PlayWav2036);
                        t2036.IsBackground = true;
                        t2036.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2036", bytes);

                    FXO o = list.First(a => a.LoginName == "2036");
                    Console.WriteLine("接收Rpk包  " + DateTime.Now + "   " + o.Rpk.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2012 是2012这个口放音使用的音频文件的Rpk包长度
                    if (o.Rpk.Count > (play2036 + 500))
                    {
                        Console.WriteLine("10秒Rpk包  " + DateTime.Now);
                        string strbye = "BYE sip:" + o.TEL + "@" + Serveripp + " SIP/2.0\r\n" +
                        "Via: SIP/2.0/UDP " + Serveripp + ";received=" + o.IP + ";" + o.branch + ";rport=" + o.sipPort

+ "\r\n" +
                        "From: <sip:8001@" + Serveripp + ">;tag=" + o.TAG + "\r\n" +
                        "To: <sip:" + o.TEL + "@" + Serveripp + ">;" + o.byeTag + "\r\n" +
                        "Contact: <sip:8001@" + Serveripp + ";transport=udp>\r\n" +
                        o.CallID + "\r\n" +
                        "CSeq: 272301 BYE\r\n" +
                        "User-Agent: CPhoneC.Com OSIP 2.2\r\n" +
                        "Allow: INVITE,ACK,CANCEL,BYE,NOTIFY,REFER,MESSAGE,INFO,PRACK\r\n" +
                        "Max-Forwards: 70\r\n" +
                        "Content-Length: 0";



                        byte[] bye = System.Text.Encoding.UTF8.GetBytes(strbye);
                        IPEndPoint ip = new IPEndPoint(IPAddress.Parse(o.IP), o.sipPort);
                        udpclient.Send(bye, bye.Length, ip);

                        #region 接收序列生成录音文件

                        o.Rpk = o.Rpk.OrderBy(a => a.Timestamp).Skip(play2036 + 50).ToList();

                        SaveFile("2036", o.TEL, "zhanchi", 29, o.Rpk);

                        //清除接收的音频数据
                        o.Rpk.Clear();

                        m_comm_MessageEvent(Color.Blue, "2036：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");
                        new LogDAL().AddLog("10秒已到，主动挂机" + "\r\n", "2036");
                        #endregion
                    }
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2036口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2036()
        {
            //2012开始播放
            play2036++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("zhanchi.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2036 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);

                //udpclient2012.Connect(ipendpoint2012);
                udpclient2036.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2036);

                Thread.Sleep(19);
                i++;
            }


        }
        #endregion


        #region 2037口的挂机和放音操作
        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2037()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("卡住等数据  " + DateTime.Now + "   ");
                    byte[] bytes = udpclient2037.Receive(ref ipendpoint2037);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2037 == 0)
                    {
                        Thread t2037 = new Thread(PlayWav2037);
                        t2037.IsBackground = true;
                        t2037.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2037", bytes);

                    FXO o = list.First(a => a.LoginName == "2037");
                    Console.WriteLine("接收Rpk包  " + DateTime.Now + "   " + o.Rpk.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2012 是2012这个口放音使用的音频文件的Rpk包长度
                    if (o.Rpk.Count > (play2037 + 500))
                    {
                        Console.WriteLine("10秒Rpk包  " + DateTime.Now);
                        string strbye = "BYE sip:" + o.TEL + "@" + Serveripp + " SIP/2.0\r\n" +
                        "Via: SIP/2.0/UDP " + Serveripp + ";received=" + o.IP + ";" + o.branch + ";rport=" + o.sipPort

+ "\r\n" +
                        "From: <sip:8001@" + Serveripp + ">;tag=" + o.TAG + "\r\n" +
                        "To: <sip:" + o.TEL + "@" + Serveripp + ">;" + o.byeTag + "\r\n" +
                        "Contact: <sip:8001@" + Serveripp + ";transport=udp>\r\n" +
                        o.CallID + "\r\n" +
                        "CSeq: 272301 BYE\r\n" +
                        "User-Agent: CPhoneC.Com OSIP 2.2\r\n" +
                        "Allow: INVITE,ACK,CANCEL,BYE,NOTIFY,REFER,MESSAGE,INFO,PRACK\r\n" +
                        "Max-Forwards: 70\r\n" +
                        "Content-Length: 0";



                        byte[] bye = System.Text.Encoding.UTF8.GetBytes(strbye);
                        IPEndPoint ip = new IPEndPoint(IPAddress.Parse(o.IP), o.sipPort);
                        udpclient.Send(bye, bye.Length, ip);

                        #region 接收序列生成录音文件

                        o.Rpk = o.Rpk.OrderBy(a => a.Timestamp).Skip(play2037 + 50).ToList();

                        SaveFile("2037", o.TEL, "huaibinxinsheng", 30, o.Rpk);

                        //清除接收的音频数据
                        o.Rpk.Clear();

                        m_comm_MessageEvent(Color.Blue, "2037：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");
                        new LogDAL().AddLog("10秒已到，主动挂机" + "\r\n", "2037");
                        #endregion
                    }
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2037口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2037()
        {
            //2012开始播放
            play2037++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("huaibinxinsheng.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2037 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);

                //udpclient2012.Connect(ipendpoint2012);
                udpclient2037.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2037);

                Thread.Sleep(19);
                i++;
            }


        }
        #endregion

        #region 2038口的挂机和放音操作
        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2038()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("卡住等数据  " + DateTime.Now + "   ");
                    byte[] bytes = udpclient2038.Receive(ref ipendpoint2038);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2038 == 0)
                    {
                        Thread t2038 = new Thread(PlayWav2038);
                        t2038.IsBackground = true;
                        t2038.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2038", bytes);

                    FXO o = list.First(a => a.LoginName == "2038");
                    Console.WriteLine("接收Rpk包  " + DateTime.Now + "   " + o.Rpk.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2012 是2012这个口放音使用的音频文件的Rpk包长度
                    if (o.Rpk.Count > (play2038 + 500))
                    {
                        Console.WriteLine("10秒Rpk包  " + DateTime.Now);
                        string strbye = "BYE sip:" + o.TEL + "@" + Serveripp + " SIP/2.0\r\n" +
                        "Via: SIP/2.0/UDP " + Serveripp + ";received=" + o.IP + ";" + o.branch + ";rport=" + o.sipPort

+ "\r\n" +
                        "From: <sip:8001@" + Serveripp + ">;tag=" + o.TAG + "\r\n" +
                        "To: <sip:" + o.TEL + "@" + Serveripp + ">;" + o.byeTag + "\r\n" +
                        "Contact: <sip:8001@" + Serveripp + ";transport=udp>\r\n" +
                        o.CallID + "\r\n" +
                        "CSeq: 272301 BYE\r\n" +
                        "User-Agent: CPhoneC.Com OSIP 2.2\r\n" +
                        "Allow: INVITE,ACK,CANCEL,BYE,NOTIFY,REFER,MESSAGE,INFO,PRACK\r\n" +
                        "Max-Forwards: 70\r\n" +
                        "Content-Length: 0";



                        byte[] bye = System.Text.Encoding.UTF8.GetBytes(strbye);
                        IPEndPoint ip = new IPEndPoint(IPAddress.Parse(o.IP), o.sipPort);
                        udpclient.Send(bye, bye.Length, ip);

                        #region 接收序列生成录音文件

                        o.Rpk = o.Rpk.OrderBy(a => a.Timestamp).Skip(play2038 + 50).ToList();

                        SaveFile("2038", o.TEL, "huaibinxinsheng", 30, o.Rpk);

                        //清除接收的音频数据
                        o.Rpk.Clear();

                        m_comm_MessageEvent(Color.Blue, "2038：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");
                        new LogDAL().AddLog("10秒已到，主动挂机" + "\r\n", "2038");
                        #endregion
                    }
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2038口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2038()
        {
            //2012开始播放
            play2038++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("huaibinxinsheng.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2038 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);

                //udpclient2012.Connect(ipendpoint2012);
                udpclient2038.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2038);

                Thread.Sleep(19);
                i++;
            }


        }
        #endregion

        #region 2039口的挂机和放音操作
        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2039()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("卡住等数据  " + DateTime.Now + "   ");
                    byte[] bytes = udpclient2039.Receive(ref ipendpoint2039);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2039 == 0)
                    {
                        Thread t2039 = new Thread(PlayWav2039);
                        t2039.IsBackground = true;
                        t2039.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2039", bytes);

                    FXO o = list.First(a => a.LoginName == "2039");
                    Console.WriteLine("接收Rpk包  " + DateTime.Now + "   " + o.Rpk.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2012 是2012这个口放音使用的音频文件的Rpk包长度
                    if (o.Rpk.Count > (play2039 + 500))
                    {
                        Console.WriteLine("10秒Rpk包  " + DateTime.Now);
                        string strbye = "BYE sip:" + o.TEL + "@" + Serveripp + " SIP/2.0\r\n" +
                        "Via: SIP/2.0/UDP " + Serveripp + ";received=" + o.IP + ";" + o.branch + ";rport=" + o.sipPort

+ "\r\n" +
                        "From: <sip:8001@" + Serveripp + ">;tag=" + o.TAG + "\r\n" +
                        "To: <sip:" + o.TEL + "@" + Serveripp + ">;" + o.byeTag + "\r\n" +
                        "Contact: <sip:8001@" + Serveripp + ";transport=udp>\r\n" +
                        o.CallID + "\r\n" +
                        "CSeq: 272301 BYE\r\n" +
                        "User-Agent: CPhoneC.Com OSIP 2.2\r\n" +
                        "Allow: INVITE,ACK,CANCEL,BYE,NOTIFY,REFER,MESSAGE,INFO,PRACK\r\n" +
                        "Max-Forwards: 70\r\n" +
                        "Content-Length: 0";



                        byte[] bye = System.Text.Encoding.UTF8.GetBytes(strbye);
                        IPEndPoint ip = new IPEndPoint(IPAddress.Parse(o.IP), o.sipPort);
                        udpclient.Send(bye, bye.Length, ip);

                        #region 接收序列生成录音文件

                        o.Rpk = o.Rpk.OrderBy(a => a.Timestamp).Skip(play2039 + 50).ToList();

                        SaveFile("2039", o.TEL, "huaibinxinsheng", 30, o.Rpk);

                        //清除接收的音频数据
                        o.Rpk.Clear();

                        m_comm_MessageEvent(Color.Blue, "2039：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");
                        new LogDAL().AddLog("10秒已到，主动挂机" + "\r\n", "2039");
                        #endregion
                    }
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2039口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2039()
        {
            //2012开始播放
            play2039++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("huaibinxinsheng.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2039 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);

                //udpclient2012.Connect(ipendpoint2012);
                udpclient2039.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2039);

                Thread.Sleep(19);
                i++;
            }


        }
        #endregion

        #region 2040口的挂机和放音操作
        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2040()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("卡住等数据  " + DateTime.Now + "   ");
                    byte[] bytes = udpclient2040.Receive(ref ipendpoint2040);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2040 == 0)
                    {
                        Thread t2040 = new Thread(PlayWav2040);
                        t2040.IsBackground = true;
                        t2040.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2040", bytes);

                    FXO o = list.First(a => a.LoginName == "2040");
                    Console.WriteLine("接收Rpk包  " + DateTime.Now + "   " + o.Rpk.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2012 是2012这个口放音使用的音频文件的Rpk包长度
                    if (o.Rpk.Count > (play2040 + 500))
                    {
                        Console.WriteLine("10秒Rpk包  " + DateTime.Now);
                        string strbye = "BYE sip:" + o.TEL + "@" + Serveripp + " SIP/2.0\r\n" +
                        "Via: SIP/2.0/UDP " + Serveripp + ";received=" + o.IP + ";" + o.branch + ";rport=" + o.sipPort

+ "\r\n" +
                        "From: <sip:8001@" + Serveripp + ">;tag=" + o.TAG + "\r\n" +
                        "To: <sip:" + o.TEL + "@" + Serveripp + ">;" + o.byeTag + "\r\n" +
                        "Contact: <sip:8001@" + Serveripp + ";transport=udp>\r\n" +
                        o.CallID + "\r\n" +
                        "CSeq: 272301 BYE\r\n" +
                        "User-Agent: CPhoneC.Com OSIP 2.2\r\n" +
                        "Allow: INVITE,ACK,CANCEL,BYE,NOTIFY,REFER,MESSAGE,INFO,PRACK\r\n" +
                        "Max-Forwards: 70\r\n" +
                        "Content-Length: 0";



                        byte[] bye = System.Text.Encoding.UTF8.GetBytes(strbye);
                        IPEndPoint ip = new IPEndPoint(IPAddress.Parse(o.IP), o.sipPort);
                        udpclient.Send(bye, bye.Length, ip);

                        #region 接收序列生成录音文件

                        o.Rpk = o.Rpk.OrderBy(a => a.Timestamp).Skip(play2040 + 50).ToList();

                        SaveFile("2040", o.TEL, "huaibinxinsheng", 30, o.Rpk);

                        //清除接收的音频数据
                        o.Rpk.Clear();

                        m_comm_MessageEvent(Color.Blue, "2040：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");
                        new LogDAL().AddLog("10秒已到，主动挂机" + "\r\n", "2040");
                        #endregion
                    }
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2040口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2040()
        {
            //2012开始播放
            play2040++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("huaibinxinsheng.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2040 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);

                //udpclient2012.Connect(ipendpoint2012);
                udpclient2040.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2040);

                Thread.Sleep(19);
                i++;
            }


        }
        #endregion


        #region 2041口的挂机和放音操作
        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2041()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("卡住等数据  " + DateTime.Now + "   ");
                    byte[] bytes = udpclient2041.Receive(ref ipendpoint2041);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2041 == 0)
                    {
                        Thread t2041 = new Thread(PlayWav2041);
                        t2041.IsBackground = true;
                        t2041.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2041", bytes);

                    FXO o = list.First(a => a.LoginName == "2041");
                    Console.WriteLine("接收Rpk包  " + DateTime.Now + "   " + o.Rpk.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2012 是2012这个口放音使用的音频文件的Rpk包长度
                    if (o.Rpk.Count > (play2041 + 500))
                    {
                        Console.WriteLine("10秒Rpk包  " + DateTime.Now);
                        string strbye = "BYE sip:" + o.TEL + "@" + Serveripp + " SIP/2.0\r\n" +
                        "Via: SIP/2.0/UDP " + Serveripp + ";received=" + o.IP + ";" + o.branch + ";rport=" + o.sipPort

+ "\r\n" +
                        "From: <sip:8001@" + Serveripp + ">;tag=" + o.TAG + "\r\n" +
                        "To: <sip:" + o.TEL + "@" + Serveripp + ">;" + o.byeTag + "\r\n" +
                        "Contact: <sip:8001@" + Serveripp + ";transport=udp>\r\n" +
                        o.CallID + "\r\n" +
                        "CSeq: 272301 BYE\r\n" +
                        "User-Agent: CPhoneC.Com OSIP 2.2\r\n" +
                        "Allow: INVITE,ACK,CANCEL,BYE,NOTIFY,REFER,MESSAGE,INFO,PRACK\r\n" +
                        "Max-Forwards: 70\r\n" +
                        "Content-Length: 0";



                        byte[] bye = System.Text.Encoding.UTF8.GetBytes(strbye);
                        IPEndPoint ip = new IPEndPoint(IPAddress.Parse(o.IP), o.sipPort);
                        udpclient.Send(bye, bye.Length, ip);

                        #region 接收序列生成录音文件

                        o.Rpk = o.Rpk.OrderBy(a => a.Timestamp).Skip(play2041 + 50).ToList();

                        SaveFile("2041", o.TEL, "guanxian", 31, o.Rpk);

                        //清除接收的音频数据
                        o.Rpk.Clear();

                        m_comm_MessageEvent(Color.Blue, "2041：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");
                        new LogDAL().AddLog("10秒已到，主动挂机" + "\r\n", "2041");
                        #endregion
                    }
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2041口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2041()
        {
            //2012开始播放
            play2041++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("guanxian.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2041 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);

                //udpclient2012.Connect(ipendpoint2012);
                udpclient2041.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2041);

                Thread.Sleep(19);
                i++;
            }


        }
        #endregion

        #region 2042口的挂机和放音操作
        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2042()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("卡住等数据  " + DateTime.Now + "   ");
                    byte[] bytes = udpclient2042.Receive(ref ipendpoint2042);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2042 == 0)
                    {
                        Thread t2042 = new Thread(PlayWav2042);
                        t2042.IsBackground = true;
                        t2042.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2042", bytes);

                    FXO o = list.First(a => a.LoginName == "2042");
                    Console.WriteLine("接收Rpk包  " + DateTime.Now + "   " + o.Rpk.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2012 是2012这个口放音使用的音频文件的Rpk包长度
                    if (o.Rpk.Count > (play2042 + 500))
                    {
                        Console.WriteLine("10秒Rpk包  " + DateTime.Now);
                        string strbye = "BYE sip:" + o.TEL + "@" + Serveripp + " SIP/2.0\r\n" +
                        "Via: SIP/2.0/UDP " + Serveripp + ";received=" + o.IP + ";" + o.branch + ";rport=" + o.sipPort

+ "\r\n" +
                        "From: <sip:8001@" + Serveripp + ">;tag=" + o.TAG + "\r\n" +
                        "To: <sip:" + o.TEL + "@" + Serveripp + ">;" + o.byeTag + "\r\n" +
                        "Contact: <sip:8001@" + Serveripp + ";transport=udp>\r\n" +
                        o.CallID + "\r\n" +
                        "CSeq: 272301 BYE\r\n" +
                        "User-Agent: CPhoneC.Com OSIP 2.2\r\n" +
                        "Allow: INVITE,ACK,CANCEL,BYE,NOTIFY,REFER,MESSAGE,INFO,PRACK\r\n" +
                        "Max-Forwards: 70\r\n" +
                        "Content-Length: 0";



                        byte[] bye = System.Text.Encoding.UTF8.GetBytes(strbye);
                        IPEndPoint ip = new IPEndPoint(IPAddress.Parse(o.IP), o.sipPort);
                        udpclient.Send(bye, bye.Length, ip);

                        #region 接收序列生成录音文件

                        o.Rpk = o.Rpk.OrderBy(a => a.Timestamp).Skip(play2042 + 50).ToList();

                        SaveFile("2042", o.TEL, "guanxian", 31, o.Rpk);
                        new LogDAL().AddLog("10秒已到，主动挂机" + "\r\n", "2042");
                        //清除接收的音频数据
                        o.Rpk.Clear();

                        m_comm_MessageEvent(Color.Blue, "2042：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

                        #endregion
                    }
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2042口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2042()
        {
            //2012开始播放
            play2042++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("guanxian.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2042 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);

                //udpclient2012.Connect(ipendpoint2012);
                udpclient2042.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2042);

                Thread.Sleep(19);
                i++;
            }


        }
        #endregion

        #region 2043口的挂机和放音操作
        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2043()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("卡住等数据  " + DateTime.Now + "   ");
                    byte[] bytes = udpclient2043.Receive(ref ipendpoint2043);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2043 == 0)
                    {
                        Thread t2043 = new Thread(PlayWav2043);
                        t2043.IsBackground = true;
                        t2043.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2043", bytes);

                    FXO o = list.First(a => a.LoginName == "2043");
                    Console.WriteLine("接收Rpk包  " + DateTime.Now + "   " + o.Rpk.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2012 是2012这个口放音使用的音频文件的Rpk包长度
                    if (o.Rpk.Count > (play2043 + 500))
                    {
                        Console.WriteLine("10秒Rpk包  " + DateTime.Now);
                        string strbye = "BYE sip:" + o.TEL + "@" + Serveripp + " SIP/2.0\r\n" +
                        "Via: SIP/2.0/UDP " + Serveripp + ";received=" + o.IP + ";" + o.branch + ";rport=" + o.sipPort

+ "\r\n" +
                        "From: <sip:8001@" + Serveripp + ">;tag=" + o.TAG + "\r\n" +
                        "To: <sip:" + o.TEL + "@" + Serveripp + ">;" + o.byeTag + "\r\n" +
                        "Contact: <sip:8001@" + Serveripp + ";transport=udp>\r\n" +
                        o.CallID + "\r\n" +
                        "CSeq: 272301 BYE\r\n" +
                        "User-Agent: CPhoneC.Com OSIP 2.2\r\n" +
                        "Allow: INVITE,ACK,CANCEL,BYE,NOTIFY,REFER,MESSAGE,INFO,PRACK\r\n" +
                        "Max-Forwards: 70\r\n" +
                        "Content-Length: 0";



                        byte[] bye = System.Text.Encoding.UTF8.GetBytes(strbye);
                        IPEndPoint ip = new IPEndPoint(IPAddress.Parse(o.IP), o.sipPort);
                        udpclient.Send(bye, bye.Length, ip);

                        #region 接收序列生成录音文件

                        o.Rpk = o.Rpk.OrderBy(a => a.Timestamp).Skip(play2043 + 50).ToList();

                        SaveFile("2043", o.TEL, "guanxian", 31, o.Rpk);

                        //清除接收的音频数据
                        o.Rpk.Clear();

                        m_comm_MessageEvent(Color.Blue, "2043：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");
                        new LogDAL().AddLog("10秒已到，主动挂机" + "\r\n", "2043");
                        #endregion
                    }
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2043口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2043()
        {
            //2012开始播放
            play2043++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("guanxian.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2043 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);

                //udpclient2012.Connect(ipendpoint2012);
                udpclient2043.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2043);

                Thread.Sleep(19);
                i++;
            }


        }
        #endregion

        #region 2044口的挂机和放音操作
        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2044()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("卡住等数据  " + DateTime.Now + "   ");
                    byte[] bytes = udpclient2044.Receive(ref ipendpoint2044);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2044 == 0)
                    {
                        Thread t2044 = new Thread(PlayWav2044);
                        t2044.IsBackground = true;
                        t2044.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2044", bytes);

                    FXO o = list.First(a => a.LoginName == "2044");
                    Console.WriteLine("接收Rpk包  " + DateTime.Now + "   " + o.Rpk.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2012 是2012这个口放音使用的音频文件的Rpk包长度
                    if (o.Rpk.Count > (play2044 + 500))
                    {
                        Console.WriteLine("10秒Rpk包  " + DateTime.Now);
                        string strbye = "BYE sip:" + o.TEL + "@" + Serveripp + " SIP/2.0\r\n" +
                        "Via: SIP/2.0/UDP " + Serveripp + ";received=" + o.IP + ";" + o.branch + ";rport=" + o.sipPort

+ "\r\n" +
                        "From: <sip:8001@" + Serveripp + ">;tag=" + o.TAG + "\r\n" +
                        "To: <sip:" + o.TEL + "@" + Serveripp + ">;" + o.byeTag + "\r\n" +
                        "Contact: <sip:8001@" + Serveripp + ";transport=udp>\r\n" +
                        o.CallID + "\r\n" +
                        "CSeq: 272301 BYE\r\n" +
                        "User-Agent: CPhoneC.Com OSIP 2.2\r\n" +
                        "Allow: INVITE,ACK,CANCEL,BYE,NOTIFY,REFER,MESSAGE,INFO,PRACK\r\n" +
                        "Max-Forwards: 70\r\n" +
                        "Content-Length: 0";



                        byte[] bye = System.Text.Encoding.UTF8.GetBytes(strbye);
                        IPEndPoint ip = new IPEndPoint(IPAddress.Parse(o.IP), o.sipPort);
                        udpclient.Send(bye, bye.Length, ip);

                        #region 接收序列生成录音文件

                        o.Rpk = o.Rpk.OrderBy(a => a.Timestamp).Skip(play2044 + 50).ToList();

                        SaveFile("2044", o.TEL, "guanxian", 31, o.Rpk);

                        //清除接收的音频数据
                        o.Rpk.Clear();

                        m_comm_MessageEvent(Color.Blue, "2044：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");
                        new LogDAL().AddLog("10秒已到，主动挂机" + "\r\n", "2044");
                        #endregion
                    }
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2044口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2044()
        {
            //2012开始播放
            play2044++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("guanxian.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2044 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);

                //udpclient2012.Connect(ipendpoint2012);
                udpclient2044.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2044);

                Thread.Sleep(19);
                i++;
            }


        }
        #endregion


        #region 2045口的挂机和放音操作
        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2045()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("卡住等数据  " + DateTime.Now + "   ");
                    byte[] bytes = udpclient2045.Receive(ref ipendpoint2045);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2045 == 0)
                    {
                        Thread t2045 = new Thread(PlayWav2045);
                        t2045.IsBackground = true;
                        t2045.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2045", bytes);

                    FXO o = list.First(a => a.LoginName == "2045");
                    Console.WriteLine("接收Rpk包  " + DateTime.Now + "   " + o.Rpk.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2012 是2012这个口放音使用的音频文件的Rpk包长度
                    if (o.Rpk.Count > (play2045 + 500))
                    {
                        Console.WriteLine("10秒Rpk包  " + DateTime.Now);
                        string strbye = "BYE sip:" + o.TEL + "@" + Serveripp + " SIP/2.0\r\n" +
                        "Via: SIP/2.0/UDP " + Serveripp + ";received=" + o.IP + ";" + o.branch + ";rport=" + o.sipPort

+ "\r\n" +
                        "From: <sip:8001@" + Serveripp + ">;tag=" + o.TAG + "\r\n" +
                        "To: <sip:" + o.TEL + "@" + Serveripp + ">;" + o.byeTag + "\r\n" +
                        "Contact: <sip:8001@" + Serveripp + ";transport=udp>\r\n" +
                        o.CallID + "\r\n" +
                        "CSeq: 272301 BYE\r\n" +
                        "User-Agent: CPhoneC.Com OSIP 2.2\r\n" +
                        "Allow: INVITE,ACK,CANCEL,BYE,NOTIFY,REFER,MESSAGE,INFO,PRACK\r\n" +
                        "Max-Forwards: 70\r\n" +
                        "Content-Length: 0";



                        byte[] bye = System.Text.Encoding.UTF8.GetBytes(strbye);
                        IPEndPoint ip = new IPEndPoint(IPAddress.Parse(o.IP), o.sipPort);
                        udpclient.Send(bye, bye.Length, ip);

                        #region 接收序列生成录音文件

                        o.Rpk = o.Rpk.OrderBy(a => a.Timestamp).Skip(play2045 + 50).ToList();

                        SaveFile("2045", o.TEL, "shicheng", 32, o.Rpk);

                        //清除接收的音频数据
                        o.Rpk.Clear();

                        m_comm_MessageEvent(Color.Blue, "2045：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");
                        new LogDAL().AddLog("10秒已到，主动挂机" + "\r\n", "2045");
                        #endregion
                    }
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2045口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2045()
        {
            //2012开始播放
            play2045++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("shicheng.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2045 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);

                //udpclient2012.Connect(ipendpoint2012);
                udpclient2045.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2045);

                Thread.Sleep(19);
                i++;
            }


        }
        #endregion

        #region 2046口的挂机和放音操作
        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2046()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("卡住等数据  " + DateTime.Now + "   ");
                    byte[] bytes = udpclient2046.Receive(ref ipendpoint2046);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2046 == 0)
                    {
                        Thread t2046 = new Thread(PlayWav2046);
                        t2046.IsBackground = true;
                        t2046.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2046", bytes);

                    FXO o = list.First(a => a.LoginName == "2046");
                    Console.WriteLine("接收Rpk包  " + DateTime.Now + "   " + o.Rpk.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2012 是2012这个口放音使用的音频文件的Rpk包长度
                    if (o.Rpk.Count > (play2046 + 500))
                    {
                        Console.WriteLine("10秒Rpk包  " + DateTime.Now);
                        string strbye = "BYE sip:" + o.TEL + "@" + Serveripp + " SIP/2.0\r\n" +
                        "Via: SIP/2.0/UDP " + Serveripp + ";received=" + o.IP + ";" + o.branch + ";rport=" + o.sipPort

+ "\r\n" +
                        "From: <sip:8001@" + Serveripp + ">;tag=" + o.TAG + "\r\n" +
                        "To: <sip:" + o.TEL + "@" + Serveripp + ">;" + o.byeTag + "\r\n" +
                        "Contact: <sip:8001@" + Serveripp + ";transport=udp>\r\n" +
                        o.CallID + "\r\n" +
                        "CSeq: 272301 BYE\r\n" +
                        "User-Agent: CPhoneC.Com OSIP 2.2\r\n" +
                        "Allow: INVITE,ACK,CANCEL,BYE,NOTIFY,REFER,MESSAGE,INFO,PRACK\r\n" +
                        "Max-Forwards: 70\r\n" +
                        "Content-Length: 0";



                        byte[] bye = System.Text.Encoding.UTF8.GetBytes(strbye);
                        IPEndPoint ip = new IPEndPoint(IPAddress.Parse(o.IP), o.sipPort);
                        udpclient.Send(bye, bye.Length, ip);

                        #region 接收序列生成录音文件

                        o.Rpk = o.Rpk.OrderBy(a => a.Timestamp).Skip(play2046 + 50).ToList();

                        SaveFile("2046", o.TEL, "shicheng", 32, o.Rpk);

                        //清除接收的音频数据
                        o.Rpk.Clear();

                        m_comm_MessageEvent(Color.Blue, "2046：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");
                        new LogDAL().AddLog("10秒已到，主动挂机" + "\r\n", "2046");
                        #endregion
                    }
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2046口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2046()
        {
            //2012开始播放
            play2046++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("shicheng.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2046 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);

                //udpclient2012.Connect(ipendpoint2012);
                udpclient2046.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2046);

                Thread.Sleep(19);
                i++;
            }


        }
        #endregion

        #region 2047口的挂机和放音操作
        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2047()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("卡住等数据  " + DateTime.Now + "   ");
                    byte[] bytes = udpclient2047.Receive(ref ipendpoint2047);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2047 == 0)
                    {
                        Thread t2047 = new Thread(PlayWav2047);
                        t2047.IsBackground = true;
                        t2047.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2047", bytes);

                    FXO o = list.First(a => a.LoginName == "2047");
                    Console.WriteLine("接收Rpk包  " + DateTime.Now + "   " + o.Rpk.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2012 是2012这个口放音使用的音频文件的Rpk包长度
                    if (o.Rpk.Count > (play2047 + 500))
                    {
                        Console.WriteLine("10秒Rpk包  " + DateTime.Now);
                        string strbye = "BYE sip:" + o.TEL + "@" + Serveripp + " SIP/2.0\r\n" +
                        "Via: SIP/2.0/UDP " + Serveripp + ";received=" + o.IP + ";" + o.branch + ";rport=" + o.sipPort

+ "\r\n" +
                        "From: <sip:8001@" + Serveripp + ">;tag=" + o.TAG + "\r\n" +
                        "To: <sip:" + o.TEL + "@" + Serveripp + ">;" + o.byeTag + "\r\n" +
                        "Contact: <sip:8001@" + Serveripp + ";transport=udp>\r\n" +
                        o.CallID + "\r\n" +
                        "CSeq: 272301 BYE\r\n" +
                        "User-Agent: CPhoneC.Com OSIP 2.2\r\n" +
                        "Allow: INVITE,ACK,CANCEL,BYE,NOTIFY,REFER,MESSAGE,INFO,PRACK\r\n" +
                        "Max-Forwards: 70\r\n" +
                        "Content-Length: 0";



                        byte[] bye = System.Text.Encoding.UTF8.GetBytes(strbye);
                        IPEndPoint ip = new IPEndPoint(IPAddress.Parse(o.IP), o.sipPort);
                        udpclient.Send(bye, bye.Length, ip);

                        #region 接收序列生成录音文件

                        o.Rpk = o.Rpk.OrderBy(a => a.Timestamp).Skip(play2047 + 50).ToList();

                        SaveFile("2047", o.TEL, "shicheng", 32, o.Rpk);

                        //清除接收的音频数据
                        o.Rpk.Clear();

                        m_comm_MessageEvent(Color.Blue, "2047：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");
                        new LogDAL().AddLog("10秒已到，主动挂机" + "\r\n", "2047");
                        #endregion
                    }
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2047口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2047()
        {
            //2012开始播放
            play2047++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("shicheng.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2047 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);

                //udpclient2012.Connect(ipendpoint2012);
                udpclient2047.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2047);

                Thread.Sleep(19);
                i++;
            }


        }
        #endregion

        #region 2048口的挂机和放音操作
        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2048()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("卡住等数据  " + DateTime.Now + "   ");
                    byte[] bytes = udpclient2048.Receive(ref ipendpoint2048);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2048 == 0)
                    {
                        Thread t2048 = new Thread(PlayWav2048);
                        t2048.IsBackground = true;
                        t2048.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2048", bytes);

                    FXO o = list.First(a => a.LoginName == "2048");
                    Console.WriteLine("接收Rpk包  " + DateTime.Now + "   " + o.Rpk.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2012 是2012这个口放音使用的音频文件的Rpk包长度
                    if (o.Rpk.Count > (play2048 + 500))
                    {
                        Console.WriteLine("10秒Rpk包  " + DateTime.Now);
                        string strbye = "BYE sip:" + o.TEL + "@" + Serveripp + " SIP/2.0\r\n" +
                        "Via: SIP/2.0/UDP " + Serveripp + ";received=" + o.IP + ";" + o.branch + ";rport=" + o.sipPort

+ "\r\n" +
                        "From: <sip:8001@" + Serveripp + ">;tag=" + o.TAG + "\r\n" +
                        "To: <sip:" + o.TEL + "@" + Serveripp + ">;" + o.byeTag + "\r\n" +
                        "Contact: <sip:8001@" + Serveripp + ";transport=udp>\r\n" +
                        o.CallID + "\r\n" +
                        "CSeq: 272301 BYE\r\n" +
                        "User-Agent: CPhoneC.Com OSIP 2.2\r\n" +
                        "Allow: INVITE,ACK,CANCEL,BYE,NOTIFY,REFER,MESSAGE,INFO,PRACK\r\n" +
                        "Max-Forwards: 70\r\n" +
                        "Content-Length: 0";



                        byte[] bye = System.Text.Encoding.UTF8.GetBytes(strbye);
                        IPEndPoint ip = new IPEndPoint(IPAddress.Parse(o.IP), o.sipPort);
                        udpclient.Send(bye, bye.Length, ip);

                        #region 接收序列生成录音文件

                        o.Rpk = o.Rpk.OrderBy(a => a.Timestamp).Skip(play2048 + 50).ToList();

                        SaveFile("2048", o.TEL, "shicheng", 32, o.Rpk);

                        //清除接收的音频数据
                        o.Rpk.Clear();

                        m_comm_MessageEvent(Color.Blue, "2048：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");
                        new LogDAL().AddLog("10秒已到，主动挂机" + "\r\n", "2048");
                        #endregion
                    }
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2048口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2048()
        {
            //2012开始播放
            play2048++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("shicheng.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2048 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);

                //udpclient2012.Connect(ipendpoint2012);
                udpclient2048.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2048);

                Thread.Sleep(19);
                i++;
            }


        }
        #endregion

    }
}
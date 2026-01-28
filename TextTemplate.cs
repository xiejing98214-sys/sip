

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
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SIP
{
    public partial class Form1
    {

				//123.wav



		


		

		/// <summary>
        /// 2005
        /// </summary>
        static UdpClient udpclient2005 = new UdpClient(20000);
        static IPEndPoint ipendpoint2005 = null;
        static int play2005 = 0;
        static List<RtpPacket> Rpk2005 = new List<RtpPacket>();
		static object objlock2005 = new object();
		static string isRing2005 = "0";//未有来电

		

		/// <summary>
        /// 2006
        /// </summary>
        static UdpClient udpclient2006 = new UdpClient(20001);
        static IPEndPoint ipendpoint2006 = null;
        static int play2006 = 0;
        static List<RtpPacket> Rpk2006 = new List<RtpPacket>();
		static object objlock2006 = new object();
		static string isRing2006 = "0";//未有来电

		

		/// <summary>
        /// 2007
        /// </summary>
        static UdpClient udpclient2007 = new UdpClient(20002);
        static IPEndPoint ipendpoint2007 = null;
        static int play2007 = 0;
        static List<RtpPacket> Rpk2007 = new List<RtpPacket>();
		static object objlock2007 = new object();
		static string isRing2007 = "0";//未有来电

		

		/// <summary>
        /// 2008
        /// </summary>
        static UdpClient udpclient2008 = new UdpClient(20003);
        static IPEndPoint ipendpoint2008 = null;
        static int play2008 = 0;
        static List<RtpPacket> Rpk2008 = new List<RtpPacket>();
		static object objlock2008 = new object();
		static string isRing2008 = "0";//未有来电

		

		/// <summary>
        /// 2009
        /// </summary>
        static UdpClient udpclient2009 = new UdpClient(20004);
        static IPEndPoint ipendpoint2009 = null;
        static int play2009 = 0;
        static List<RtpPacket> Rpk2009 = new List<RtpPacket>();
		static object objlock2009 = new object();
		static string isRing2009 = "0";//未有来电

		

		/// <summary>
        /// 2010
        /// </summary>
        static UdpClient udpclient2010 = new UdpClient(20005);
        static IPEndPoint ipendpoint2010 = null;
        static int play2010 = 0;
        static List<RtpPacket> Rpk2010 = new List<RtpPacket>();
		static object objlock2010 = new object();
		static string isRing2010 = "0";//未有来电

		

		/// <summary>
        /// 2011
        /// </summary>
        static UdpClient udpclient2011 = new UdpClient(20006);
        static IPEndPoint ipendpoint2011 = null;
        static int play2011 = 0;
        static List<RtpPacket> Rpk2011 = new List<RtpPacket>();
		static object objlock2011 = new object();
		static string isRing2011 = "0";//未有来电

		

		/// <summary>
        /// 2012
        /// </summary>
        static UdpClient udpclient2012 = new UdpClient(20007);
        static IPEndPoint ipendpoint2012 = null;
        static int play2012 = 0;
        static List<RtpPacket> Rpk2012 = new List<RtpPacket>();
		static object objlock2012 = new object();
		static string isRing2012 = "0";//未有来电

		

		/// <summary>
        /// 2013
        /// </summary>
        static UdpClient udpclient2013 = new UdpClient(20008);
        static IPEndPoint ipendpoint2013 = null;
        static int play2013 = 0;
        static List<RtpPacket> Rpk2013 = new List<RtpPacket>();
		static object objlock2013 = new object();
		static string isRing2013 = "0";//未有来电

		

		/// <summary>
        /// 2014
        /// </summary>
        static UdpClient udpclient2014 = new UdpClient(20009);
        static IPEndPoint ipendpoint2014 = null;
        static int play2014 = 0;
        static List<RtpPacket> Rpk2014 = new List<RtpPacket>();
		static object objlock2014 = new object();
		static string isRing2014 = "0";//未有来电

		

		/// <summary>
        /// 2015
        /// </summary>
        static UdpClient udpclient2015 = new UdpClient(20010);
        static IPEndPoint ipendpoint2015 = null;
        static int play2015 = 0;
        static List<RtpPacket> Rpk2015 = new List<RtpPacket>();
		static object objlock2015 = new object();
		static string isRing2015 = "0";//未有来电

		

		/// <summary>
        /// 2016
        /// </summary>
        static UdpClient udpclient2016 = new UdpClient(20011);
        static IPEndPoint ipendpoint2016 = null;
        static int play2016 = 0;
        static List<RtpPacket> Rpk2016 = new List<RtpPacket>();
		static object objlock2016 = new object();
		static string isRing2016 = "0";//未有来电

		

		/// <summary>
        /// 2017
        /// </summary>
        static UdpClient udpclient2017 = new UdpClient(20012);
        static IPEndPoint ipendpoint2017 = null;
        static int play2017 = 0;
        static List<RtpPacket> Rpk2017 = new List<RtpPacket>();
		static object objlock2017 = new object();
		static string isRing2017 = "0";//未有来电

		

		/// <summary>
        /// 2018
        /// </summary>
        static UdpClient udpclient2018 = new UdpClient(20013);
        static IPEndPoint ipendpoint2018 = null;
        static int play2018 = 0;
        static List<RtpPacket> Rpk2018 = new List<RtpPacket>();
		static object objlock2018 = new object();
		static string isRing2018 = "0";//未有来电

		

		/// <summary>
        /// 2019
        /// </summary>
        static UdpClient udpclient2019 = new UdpClient(20014);
        static IPEndPoint ipendpoint2019 = null;
        static int play2019 = 0;
        static List<RtpPacket> Rpk2019 = new List<RtpPacket>();
		static object objlock2019 = new object();
		static string isRing2019 = "0";//未有来电

		

		/// <summary>
        /// 2020
        /// </summary>
        static UdpClient udpclient2020 = new UdpClient(20015);
        static IPEndPoint ipendpoint2020 = null;
        static int play2020 = 0;
        static List<RtpPacket> Rpk2020 = new List<RtpPacket>();
		static object objlock2020 = new object();
		static string isRing2020 = "0";//未有来电

		

		/// <summary>
        /// 2033
        /// </summary>
        static UdpClient udpclient2033 = new UdpClient(20016);
        static IPEndPoint ipendpoint2033 = null;
        static int play2033 = 0;
        static List<RtpPacket> Rpk2033 = new List<RtpPacket>();
		static object objlock2033 = new object();
		static string isRing2033 = "0";//未有来电

		

		/// <summary>
        /// 2034
        /// </summary>
        static UdpClient udpclient2034 = new UdpClient(20017);
        static IPEndPoint ipendpoint2034 = null;
        static int play2034 = 0;
        static List<RtpPacket> Rpk2034 = new List<RtpPacket>();
		static object objlock2034 = new object();
		static string isRing2034 = "0";//未有来电

		

		/// <summary>
        /// 2035
        /// </summary>
        static UdpClient udpclient2035 = new UdpClient(20018);
        static IPEndPoint ipendpoint2035 = null;
        static int play2035 = 0;
        static List<RtpPacket> Rpk2035 = new List<RtpPacket>();
		static object objlock2035 = new object();
		static string isRing2035 = "0";//未有来电

		

		/// <summary>
        /// 2036
        /// </summary>
        static UdpClient udpclient2036 = new UdpClient(20019);
        static IPEndPoint ipendpoint2036 = null;
        static int play2036 = 0;
        static List<RtpPacket> Rpk2036 = new List<RtpPacket>();
		static object objlock2036 = new object();
		static string isRing2036 = "0";//未有来电

		

		/// <summary>
        /// 2041
        /// </summary>
        static UdpClient udpclient2041 = new UdpClient(20020);
        static IPEndPoint ipendpoint2041 = null;
        static int play2041 = 0;
        static List<RtpPacket> Rpk2041 = new List<RtpPacket>();
		static object objlock2041 = new object();
		static string isRing2041 = "0";//未有来电

		

		/// <summary>
        /// 2042
        /// </summary>
        static UdpClient udpclient2042 = new UdpClient(20021);
        static IPEndPoint ipendpoint2042 = null;
        static int play2042 = 0;
        static List<RtpPacket> Rpk2042 = new List<RtpPacket>();
		static object objlock2042 = new object();
		static string isRing2042 = "0";//未有来电

		

		/// <summary>
        /// 2043
        /// </summary>
        static UdpClient udpclient2043 = new UdpClient(20022);
        static IPEndPoint ipendpoint2043 = null;
        static int play2043 = 0;
        static List<RtpPacket> Rpk2043 = new List<RtpPacket>();
		static object objlock2043 = new object();
		static string isRing2043 = "0";//未有来电

		

		/// <summary>
        /// 2044
        /// </summary>
        static UdpClient udpclient2044 = new UdpClient(20023);
        static IPEndPoint ipendpoint2044 = null;
        static int play2044 = 0;
        static List<RtpPacket> Rpk2044 = new List<RtpPacket>();
		static object objlock2044 = new object();
		static string isRing2044 = "0";//未有来电

		

		/// <summary>
        /// 2073
        /// </summary>
        static UdpClient udpclient2073 = new UdpClient(20024);
        static IPEndPoint ipendpoint2073 = null;
        static int play2073 = 0;
        static List<RtpPacket> Rpk2073 = new List<RtpPacket>();
		static object objlock2073 = new object();
		static string isRing2073 = "0";//未有来电

		

		/// <summary>
        /// 2074
        /// </summary>
        static UdpClient udpclient2074 = new UdpClient(20025);
        static IPEndPoint ipendpoint2074 = null;
        static int play2074 = 0;
        static List<RtpPacket> Rpk2074 = new List<RtpPacket>();
		static object objlock2074 = new object();
		static string isRing2074 = "0";//未有来电

		

		/// <summary>
        /// 2075
        /// </summary>
        static UdpClient udpclient2075 = new UdpClient(20026);
        static IPEndPoint ipendpoint2075 = null;
        static int play2075 = 0;
        static List<RtpPacket> Rpk2075 = new List<RtpPacket>();
		static object objlock2075 = new object();
		static string isRing2075 = "0";//未有来电

		

		/// <summary>
        /// 2076
        /// </summary>
        static UdpClient udpclient2076 = new UdpClient(20027);
        static IPEndPoint ipendpoint2076 = null;
        static int play2076 = 0;
        static List<RtpPacket> Rpk2076 = new List<RtpPacket>();
		static object objlock2076 = new object();
		static string isRing2076 = "0";//未有来电

		

		/// <summary>
        /// 2085
        /// </summary>
        static UdpClient udpclient2085 = new UdpClient(20028);
        static IPEndPoint ipendpoint2085 = null;
        static int play2085 = 0;
        static List<RtpPacket> Rpk2085 = new List<RtpPacket>();
		static object objlock2085 = new object();
		static string isRing2085 = "0";//未有来电

		

		/// <summary>
        /// 2086
        /// </summary>
        static UdpClient udpclient2086 = new UdpClient(20029);
        static IPEndPoint ipendpoint2086 = null;
        static int play2086 = 0;
        static List<RtpPacket> Rpk2086 = new List<RtpPacket>();
		static object objlock2086 = new object();
		static string isRing2086 = "0";//未有来电

		

		/// <summary>
        /// 2087
        /// </summary>
        static UdpClient udpclient2087 = new UdpClient(20030);
        static IPEndPoint ipendpoint2087 = null;
        static int play2087 = 0;
        static List<RtpPacket> Rpk2087 = new List<RtpPacket>();
		static object objlock2087 = new object();
		static string isRing2087 = "0";//未有来电

		

		/// <summary>
        /// 2088
        /// </summary>
        static UdpClient udpclient2088 = new UdpClient(20031);
        static IPEndPoint ipendpoint2088 = null;
        static int play2088 = 0;
        static List<RtpPacket> Rpk2088 = new List<RtpPacket>();
		static object objlock2088 = new object();
		static string isRing2088 = "0";//未有来电

		

		/// <summary>
        /// 2109
        /// </summary>
        static UdpClient udpclient2109 = new UdpClient(20032);
        static IPEndPoint ipendpoint2109 = null;
        static int play2109 = 0;
        static List<RtpPacket> Rpk2109 = new List<RtpPacket>();
		static object objlock2109 = new object();
		static string isRing2109 = "0";//未有来电

		

		/// <summary>
        /// 2110
        /// </summary>
        static UdpClient udpclient2110 = new UdpClient(20033);
        static IPEndPoint ipendpoint2110 = null;
        static int play2110 = 0;
        static List<RtpPacket> Rpk2110 = new List<RtpPacket>();
		static object objlock2110 = new object();
		static string isRing2110 = "0";//未有来电

		

		/// <summary>
        /// 2111
        /// </summary>
        static UdpClient udpclient2111 = new UdpClient(20034);
        static IPEndPoint ipendpoint2111 = null;
        static int play2111 = 0;
        static List<RtpPacket> Rpk2111 = new List<RtpPacket>();
		static object objlock2111 = new object();
		static string isRing2111 = "0";//未有来电

		

		/// <summary>
        /// 2112
        /// </summary>
        static UdpClient udpclient2112 = new UdpClient(20035);
        static IPEndPoint ipendpoint2112 = null;
        static int play2112 = 0;
        static List<RtpPacket> Rpk2112 = new List<RtpPacket>();
		static object objlock2112 = new object();
		static string isRing2112 = "0";//未有来电

		

		/// <summary>
        /// 2145
        /// </summary>
        static UdpClient udpclient2145 = new UdpClient(20036);
        static IPEndPoint ipendpoint2145 = null;
        static int play2145 = 0;
        static List<RtpPacket> Rpk2145 = new List<RtpPacket>();
		static object objlock2145 = new object();
		static string isRing2145 = "0";//未有来电

		

		/// <summary>
        /// 2146
        /// </summary>
        static UdpClient udpclient2146 = new UdpClient(20037);
        static IPEndPoint ipendpoint2146 = null;
        static int play2146 = 0;
        static List<RtpPacket> Rpk2146 = new List<RtpPacket>();
		static object objlock2146 = new object();
		static string isRing2146 = "0";//未有来电

		

		/// <summary>
        /// 2147
        /// </summary>
        static UdpClient udpclient2147 = new UdpClient(20038);
        static IPEndPoint ipendpoint2147 = null;
        static int play2147 = 0;
        static List<RtpPacket> Rpk2147 = new List<RtpPacket>();
		static object objlock2147 = new object();
		static string isRing2147 = "0";//未有来电

		

		/// <summary>
        /// 2148
        /// </summary>
        static UdpClient udpclient2148 = new UdpClient(20039);
        static IPEndPoint ipendpoint2148 = null;
        static int play2148 = 0;
        static List<RtpPacket> Rpk2148 = new List<RtpPacket>();
		static object objlock2148 = new object();
		static string isRing2148 = "0";//未有来电

		

		/// <summary>
        /// 2149
        /// </summary>
        static UdpClient udpclient2149 = new UdpClient(20040);
        static IPEndPoint ipendpoint2149 = null;
        static int play2149 = 0;
        static List<RtpPacket> Rpk2149 = new List<RtpPacket>();
		static object objlock2149 = new object();
		static string isRing2149 = "0";//未有来电

		

		/// <summary>
        /// 2150
        /// </summary>
        static UdpClient udpclient2150 = new UdpClient(20041);
        static IPEndPoint ipendpoint2150 = null;
        static int play2150 = 0;
        static List<RtpPacket> Rpk2150 = new List<RtpPacket>();
		static object objlock2150 = new object();
		static string isRing2150 = "0";//未有来电

		

		/// <summary>
        /// 2151
        /// </summary>
        static UdpClient udpclient2151 = new UdpClient(20042);
        static IPEndPoint ipendpoint2151 = null;
        static int play2151 = 0;
        static List<RtpPacket> Rpk2151 = new List<RtpPacket>();
		static object objlock2151 = new object();
		static string isRing2151 = "0";//未有来电

		

		/// <summary>
        /// 2152
        /// </summary>
        static UdpClient udpclient2152 = new UdpClient(20043);
        static IPEndPoint ipendpoint2152 = null;
        static int play2152 = 0;
        static List<RtpPacket> Rpk2152 = new List<RtpPacket>();
		static object objlock2152 = new object();
		static string isRing2152 = "0";//未有来电

		

		/// <summary>
        /// 2157
        /// </summary>
        static UdpClient udpclient2157 = new UdpClient(20044);
        static IPEndPoint ipendpoint2157 = null;
        static int play2157 = 0;
        static List<RtpPacket> Rpk2157 = new List<RtpPacket>();
		static object objlock2157 = new object();
		static string isRing2157 = "0";//未有来电

		

		/// <summary>
        /// 2158
        /// </summary>
        static UdpClient udpclient2158 = new UdpClient(20045);
        static IPEndPoint ipendpoint2158 = null;
        static int play2158 = 0;
        static List<RtpPacket> Rpk2158 = new List<RtpPacket>();
		static object objlock2158 = new object();
		static string isRing2158 = "0";//未有来电

		

		/// <summary>
        /// 2159
        /// </summary>
        static UdpClient udpclient2159 = new UdpClient(20046);
        static IPEndPoint ipendpoint2159 = null;
        static int play2159 = 0;
        static List<RtpPacket> Rpk2159 = new List<RtpPacket>();
		static object objlock2159 = new object();
		static string isRing2159 = "0";//未有来电

		

		/// <summary>
        /// 2160
        /// </summary>
        static UdpClient udpclient2160 = new UdpClient(20047);
        static IPEndPoint ipendpoint2160 = null;
        static int play2160 = 0;
        static List<RtpPacket> Rpk2160 = new List<RtpPacket>();
		static object objlock2160 = new object();
		static string isRing2160 = "0";//未有来电

		

		/// <summary>
        /// 2169
        /// </summary>
        static UdpClient udpclient2169 = new UdpClient(20048);
        static IPEndPoint ipendpoint2169 = null;
        static int play2169 = 0;
        static List<RtpPacket> Rpk2169 = new List<RtpPacket>();
		static object objlock2169 = new object();
		static string isRing2169 = "0";//未有来电

		

		/// <summary>
        /// 2170
        /// </summary>
        static UdpClient udpclient2170 = new UdpClient(20049);
        static IPEndPoint ipendpoint2170 = null;
        static int play2170 = 0;
        static List<RtpPacket> Rpk2170 = new List<RtpPacket>();
		static object objlock2170 = new object();
		static string isRing2170 = "0";//未有来电

		

		/// <summary>
        /// 2171
        /// </summary>
        static UdpClient udpclient2171 = new UdpClient(20050);
        static IPEndPoint ipendpoint2171 = null;
        static int play2171 = 0;
        static List<RtpPacket> Rpk2171 = new List<RtpPacket>();
		static object objlock2171 = new object();
		static string isRing2171 = "0";//未有来电

		

		/// <summary>
        /// 2172
        /// </summary>
        static UdpClient udpclient2172 = new UdpClient(20051);
        static IPEndPoint ipendpoint2172 = null;
        static int play2172 = 0;
        static List<RtpPacket> Rpk2172 = new List<RtpPacket>();
		static object objlock2172 = new object();
		static string isRing2172 = "0";//未有来电

		
				#region 2005口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2005()
        {
           try
           {
              udpclient2005.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024*1024*2);
               udpclient2005.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024*1024*2);
               if (udpclient2005.Client.SendBufferSize < 1024 * 512)
                {
                     Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
                Console.WriteLine($"默认发送缓冲区: {udpclient2005.Client.SendBufferSize} 字节");
                Console.WriteLine($"默认接收缓冲区: {udpclient2005.Client.ReceiveBufferSize} 字节");
           }
           catch (Exception ex)
             {
                  Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
				lock (objlock2005)
				{
                    //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                    byte[] bytes = udpclient2005.Receive(ref ipendpoint2005);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2005 == 0)
                    {
						play2005++;
                        Thread t2005 = new Thread(PlayWav2005);
                        t2005.IsBackground = true;
                        t2005.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2005", bytes);

                    FXO o = list.First(a => a.LoginName == "2005");
                    //Console.WriteLine("2005：接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2005.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2005 是2005这个口放音使用的音频文件的Rpk包长度
                    if (Rpk2005.Count > (play2005 + 500))
                    {
                        Console.WriteLine("2005：10秒Rpk包  " + DateTime.Now);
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

                        Rpk2005 = Rpk2005.OrderBy(a => a.Timestamp).Skip(play2005 + 50).ToList();

                        SaveFile("2005", o.TEL, "yuxiantongda", 25, Rpk2005);

                        //清除接收的音频数据
                        Rpk2005.Clear();

                        Console.WriteLine("2005：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

                        #endregion
                    }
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
            WaveFileReader Reader = new WaveFileReader("yuxiantongda.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2005 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("2005开始放音  " + DateTime.Now+"p:"+p);
            // 设置Socket发送缓冲区大小
          
            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                 {
                         //udpclient2005.Connect(ipendpoint2005);
                         udpclient2005.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2005);

                        
                }catch (SocketException sex)
                {
                     // 如果是缓冲区满的错误，等待一段时间再重试
                     if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                     {
                          Console.WriteLine($"2005口缓冲区已满，等待后重试 ");
                         // new LogDAL().AddLog("2005口缓冲区已满，等待后重试 ", "错误日志");
                          Thread.Sleep(100); // 等待时间逐渐增加
                     }
                     else
                     {
                          // 其他Socket错误，直接跳出重试循环
                          Console.WriteLine($"2005口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                          //new LogDAL().AddLog($"2005口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}","错误日志");
                          break;
                      }
                 }
                 catch (Exception ex)
                {
                     Console.WriteLine($"2005口发送异常: {ex.Message}，跳过包 {i}");
                     //new LogDAL().AddLog($"2005口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                 }
                  Thread.Sleep(19);
                         i++;
            }
             Console.WriteLine("2005放音完成 " + DateTime.Now+"i:"+i);

        }

        #endregion

				#region 2006口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2006()
        {
           try
           {
              udpclient2006.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024*1024*2);
               udpclient2006.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024*1024*2);
               if (udpclient2006.Client.SendBufferSize < 1024 * 512)
                {
                     Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
                Console.WriteLine($"默认发送缓冲区: {udpclient2006.Client.SendBufferSize} 字节");
                Console.WriteLine($"默认接收缓冲区: {udpclient2006.Client.ReceiveBufferSize} 字节");
           }
           catch (Exception ex)
             {
                  Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
				lock (objlock2006)
				{
                    //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                    byte[] bytes = udpclient2006.Receive(ref ipendpoint2006);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2006 == 0)
                    {
						play2006++;
                        Thread t2006 = new Thread(PlayWav2006);
                        t2006.IsBackground = true;
                        t2006.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2006", bytes);

                    FXO o = list.First(a => a.LoginName == "2006");
                    //Console.WriteLine("2006：接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2006.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2006 是2006这个口放音使用的音频文件的Rpk包长度
                    if (Rpk2006.Count > (play2006 + 500))
                    {
                        Console.WriteLine("2006：10秒Rpk包  " + DateTime.Now);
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

                        Rpk2006 = Rpk2006.OrderBy(a => a.Timestamp).Skip(play2006 + 50).ToList();

                        SaveFile("2006", o.TEL, "yuxiantongda", 25, Rpk2006);

                        //清除接收的音频数据
                        Rpk2006.Clear();

                        Console.WriteLine("2006：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

                        #endregion
                    }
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
            WaveFileReader Reader = new WaveFileReader("yuxiantongda.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("2006开始放音  " + DateTime.Now+"p:"+p);
            // 设置Socket发送缓冲区大小
          
            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                 {
                         //udpclient2006.Connect(ipendpoint2006);
                         udpclient2006.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2006);

                        
                }catch (SocketException sex)
                {
                     // 如果是缓冲区满的错误，等待一段时间再重试
                     if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                     {
                          Console.WriteLine($"2006口缓冲区已满，等待后重试 ");
                         // new LogDAL().AddLog("2006口缓冲区已满，等待后重试 ", "错误日志");
                          Thread.Sleep(100); // 等待时间逐渐增加
                     }
                     else
                     {
                          // 其他Socket错误，直接跳出重试循环
                          Console.WriteLine($"2006口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                          //new LogDAL().AddLog($"2006口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}","错误日志");
                          break;
                      }
                 }
                 catch (Exception ex)
                {
                     Console.WriteLine($"2006口发送异常: {ex.Message}，跳过包 {i}");
                     //new LogDAL().AddLog($"2006口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                 }
                  Thread.Sleep(19);
                         i++;
            }
             Console.WriteLine("2006放音完成 " + DateTime.Now+"i:"+i);

        }

        #endregion

				#region 2007口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2007()
        {
           try
           {
              udpclient2007.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024*1024*2);
               udpclient2007.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024*1024*2);
               if (udpclient2007.Client.SendBufferSize < 1024 * 512)
                {
                     Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
                Console.WriteLine($"默认发送缓冲区: {udpclient2007.Client.SendBufferSize} 字节");
                Console.WriteLine($"默认接收缓冲区: {udpclient2007.Client.ReceiveBufferSize} 字节");
           }
           catch (Exception ex)
             {
                  Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
				lock (objlock2007)
				{
                    //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                    byte[] bytes = udpclient2007.Receive(ref ipendpoint2007);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2007 == 0)
                    {
						play2007++;
                        Thread t2007 = new Thread(PlayWav2007);
                        t2007.IsBackground = true;
                        t2007.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2007", bytes);

                    FXO o = list.First(a => a.LoginName == "2007");
                    //Console.WriteLine("2007：接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2007.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2007 是2007这个口放音使用的音频文件的Rpk包长度
                    if (Rpk2007.Count > (play2007 + 500))
                    {
                        Console.WriteLine("2007：10秒Rpk包  " + DateTime.Now);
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

                        Rpk2007 = Rpk2007.OrderBy(a => a.Timestamp).Skip(play2007 + 50).ToList();

                        SaveFile("2007", o.TEL, "yuxiantongda", 25, Rpk2007);

                        //清除接收的音频数据
                        Rpk2007.Clear();

                        Console.WriteLine("2007：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

                        #endregion
                    }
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
            WaveFileReader Reader = new WaveFileReader("yuxiantongda.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2007 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("2007开始放音  " + DateTime.Now+"p:"+p);
            // 设置Socket发送缓冲区大小
          
            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                 {
                         //udpclient2007.Connect(ipendpoint2007);
                         udpclient2007.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2007);

                        
                }catch (SocketException sex)
                {
                     // 如果是缓冲区满的错误，等待一段时间再重试
                     if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                     {
                          Console.WriteLine($"2007口缓冲区已满，等待后重试 ");
                         // new LogDAL().AddLog("2007口缓冲区已满，等待后重试 ", "错误日志");
                          Thread.Sleep(100); // 等待时间逐渐增加
                     }
                     else
                     {
                          // 其他Socket错误，直接跳出重试循环
                          Console.WriteLine($"2007口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                          //new LogDAL().AddLog($"2007口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}","错误日志");
                          break;
                      }
                 }
                 catch (Exception ex)
                {
                     Console.WriteLine($"2007口发送异常: {ex.Message}，跳过包 {i}");
                     //new LogDAL().AddLog($"2007口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                 }
                  Thread.Sleep(19);
                         i++;
            }
             Console.WriteLine("2007放音完成 " + DateTime.Now+"i:"+i);

        }

        #endregion

				#region 2008口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2008()
        {
           try
           {
              udpclient2008.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024*1024*2);
               udpclient2008.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024*1024*2);
               if (udpclient2008.Client.SendBufferSize < 1024 * 512)
                {
                     Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
                Console.WriteLine($"默认发送缓冲区: {udpclient2008.Client.SendBufferSize} 字节");
                Console.WriteLine($"默认接收缓冲区: {udpclient2008.Client.ReceiveBufferSize} 字节");
           }
           catch (Exception ex)
             {
                  Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
				lock (objlock2008)
				{
                    //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                    byte[] bytes = udpclient2008.Receive(ref ipendpoint2008);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2008 == 0)
                    {
						play2008++;
                        Thread t2008 = new Thread(PlayWav2008);
                        t2008.IsBackground = true;
                        t2008.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2008", bytes);

                    FXO o = list.First(a => a.LoginName == "2008");
                    //Console.WriteLine("2008：接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2008.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2008 是2008这个口放音使用的音频文件的Rpk包长度
                    if (Rpk2008.Count > (play2008 + 500))
                    {
                        Console.WriteLine("2008：10秒Rpk包  " + DateTime.Now);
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

                        Rpk2008 = Rpk2008.OrderBy(a => a.Timestamp).Skip(play2008 + 50).ToList();

                        SaveFile("2008", o.TEL, "yuxiantongda", 25, Rpk2008);

                        //清除接收的音频数据
                        Rpk2008.Clear();

                        Console.WriteLine("2008：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

                        #endregion
                    }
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
            WaveFileReader Reader = new WaveFileReader("yuxiantongda.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2008 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("2008开始放音  " + DateTime.Now+"p:"+p);
            // 设置Socket发送缓冲区大小
          
            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                 {
                         //udpclient2008.Connect(ipendpoint2008);
                         udpclient2008.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2008);

                        
                }catch (SocketException sex)
                {
                     // 如果是缓冲区满的错误，等待一段时间再重试
                     if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                     {
                          Console.WriteLine($"2008口缓冲区已满，等待后重试 ");
                         // new LogDAL().AddLog("2008口缓冲区已满，等待后重试 ", "错误日志");
                          Thread.Sleep(100); // 等待时间逐渐增加
                     }
                     else
                     {
                          // 其他Socket错误，直接跳出重试循环
                          Console.WriteLine($"2008口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                          //new LogDAL().AddLog($"2008口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}","错误日志");
                          break;
                      }
                 }
                 catch (Exception ex)
                {
                     Console.WriteLine($"2008口发送异常: {ex.Message}，跳过包 {i}");
                     //new LogDAL().AddLog($"2008口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                 }
                  Thread.Sleep(19);
                         i++;
            }
             Console.WriteLine("2008放音完成 " + DateTime.Now+"i:"+i);

        }

        #endregion

				#region 2009口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2009()
        {
           try
           {
              udpclient2009.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024*1024*2);
               udpclient2009.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024*1024*2);
               if (udpclient2009.Client.SendBufferSize < 1024 * 512)
                {
                     Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
                Console.WriteLine($"默认发送缓冲区: {udpclient2009.Client.SendBufferSize} 字节");
                Console.WriteLine($"默认接收缓冲区: {udpclient2009.Client.ReceiveBufferSize} 字节");
           }
           catch (Exception ex)
             {
                  Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
				lock (objlock2009)
				{
                    //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                    byte[] bytes = udpclient2009.Receive(ref ipendpoint2009);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2009 == 0)
                    {
						play2009++;
                        Thread t2009 = new Thread(PlayWav2009);
                        t2009.IsBackground = true;
                        t2009.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2009", bytes);

                    FXO o = list.First(a => a.LoginName == "2009");
                    //Console.WriteLine("2009：接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2009.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2009 是2009这个口放音使用的音频文件的Rpk包长度
                    if (Rpk2009.Count > (play2009 + 500))
                    {
                        Console.WriteLine("2009：10秒Rpk包  " + DateTime.Now);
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

                        Rpk2009 = Rpk2009.OrderBy(a => a.Timestamp).Skip(play2009 + 50).ToList();

                        SaveFile("2009", o.TEL, "ningyang", 69, Rpk2009);

                        //清除接收的音频数据
                        Rpk2009.Clear();

                        Console.WriteLine("2009：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

                        #endregion
                    }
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
            WaveFileReader Reader = new WaveFileReader("ningyang.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2009 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("2009开始放音  " + DateTime.Now+"p:"+p);
            // 设置Socket发送缓冲区大小
          
            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                 {
                         //udpclient2009.Connect(ipendpoint2009);
                         udpclient2009.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2009);

                        
                }catch (SocketException sex)
                {
                     // 如果是缓冲区满的错误，等待一段时间再重试
                     if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                     {
                          Console.WriteLine($"2009口缓冲区已满，等待后重试 ");
                         // new LogDAL().AddLog("2009口缓冲区已满，等待后重试 ", "错误日志");
                          Thread.Sleep(100); // 等待时间逐渐增加
                     }
                     else
                     {
                          // 其他Socket错误，直接跳出重试循环
                          Console.WriteLine($"2009口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                          //new LogDAL().AddLog($"2009口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}","错误日志");
                          break;
                      }
                 }
                 catch (Exception ex)
                {
                     Console.WriteLine($"2009口发送异常: {ex.Message}，跳过包 {i}");
                     //new LogDAL().AddLog($"2009口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                 }
                  Thread.Sleep(19);
                         i++;
            }
             Console.WriteLine("2009放音完成 " + DateTime.Now+"i:"+i);

        }

        #endregion

				#region 2010口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2010()
        {
           try
           {
              udpclient2010.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024*1024*2);
               udpclient2010.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024*1024*2);
               if (udpclient2010.Client.SendBufferSize < 1024 * 512)
                {
                     Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
                Console.WriteLine($"默认发送缓冲区: {udpclient2010.Client.SendBufferSize} 字节");
                Console.WriteLine($"默认接收缓冲区: {udpclient2010.Client.ReceiveBufferSize} 字节");
           }
           catch (Exception ex)
             {
                  Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
				lock (objlock2010)
				{
                    //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                    byte[] bytes = udpclient2010.Receive(ref ipendpoint2010);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2010 == 0)
                    {
						play2010++;
                        Thread t2010 = new Thread(PlayWav2010);
                        t2010.IsBackground = true;
                        t2010.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2010", bytes);

                    FXO o = list.First(a => a.LoginName == "2010");
                    //Console.WriteLine("2010：接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2010.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2010 是2010这个口放音使用的音频文件的Rpk包长度
                    if (Rpk2010.Count > (play2010 + 500))
                    {
                        Console.WriteLine("2010：10秒Rpk包  " + DateTime.Now);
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

                        Rpk2010 = Rpk2010.OrderBy(a => a.Timestamp).Skip(play2010 + 50).ToList();

                        SaveFile("2010", o.TEL, "ningyang", 69, Rpk2010);

                        //清除接收的音频数据
                        Rpk2010.Clear();

                        Console.WriteLine("2010：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

                        #endregion
                    }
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
            WaveFileReader Reader = new WaveFileReader("ningyang.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2010 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("2010开始放音  " + DateTime.Now+"p:"+p);
            // 设置Socket发送缓冲区大小
          
            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                 {
                         //udpclient2010.Connect(ipendpoint2010);
                         udpclient2010.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2010);

                        
                }catch (SocketException sex)
                {
                     // 如果是缓冲区满的错误，等待一段时间再重试
                     if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                     {
                          Console.WriteLine($"2010口缓冲区已满，等待后重试 ");
                         // new LogDAL().AddLog("2010口缓冲区已满，等待后重试 ", "错误日志");
                          Thread.Sleep(100); // 等待时间逐渐增加
                     }
                     else
                     {
                          // 其他Socket错误，直接跳出重试循环
                          Console.WriteLine($"2010口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                          //new LogDAL().AddLog($"2010口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}","错误日志");
                          break;
                      }
                 }
                 catch (Exception ex)
                {
                     Console.WriteLine($"2010口发送异常: {ex.Message}，跳过包 {i}");
                     //new LogDAL().AddLog($"2010口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                 }
                  Thread.Sleep(19);
                         i++;
            }
             Console.WriteLine("2010放音完成 " + DateTime.Now+"i:"+i);

        }

        #endregion

				#region 2011口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2011()
        {
           try
           {
              udpclient2011.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024*1024*2);
               udpclient2011.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024*1024*2);
               if (udpclient2011.Client.SendBufferSize < 1024 * 512)
                {
                     Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
                Console.WriteLine($"默认发送缓冲区: {udpclient2011.Client.SendBufferSize} 字节");
                Console.WriteLine($"默认接收缓冲区: {udpclient2011.Client.ReceiveBufferSize} 字节");
           }
           catch (Exception ex)
             {
                  Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
				lock (objlock2011)
				{
                    //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                    byte[] bytes = udpclient2011.Receive(ref ipendpoint2011);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2011 == 0)
                    {
						play2011++;
                        Thread t2011 = new Thread(PlayWav2011);
                        t2011.IsBackground = true;
                        t2011.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2011", bytes);

                    FXO o = list.First(a => a.LoginName == "2011");
                    //Console.WriteLine("2011：接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2011.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2011 是2011这个口放音使用的音频文件的Rpk包长度
                    if (Rpk2011.Count > (play2011 + 500))
                    {
                        Console.WriteLine("2011：10秒Rpk包  " + DateTime.Now);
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

                        Rpk2011 = Rpk2011.OrderBy(a => a.Timestamp).Skip(play2011 + 50).ToList();

                        SaveFile("2011", o.TEL, "ningyang", 69, Rpk2011);

                        //清除接收的音频数据
                        Rpk2011.Clear();

                        Console.WriteLine("2011：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

                        #endregion
                    }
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
            WaveFileReader Reader = new WaveFileReader("ningyang.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2011 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("2011开始放音  " + DateTime.Now+"p:"+p);
            // 设置Socket发送缓冲区大小
          
            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                 {
                         //udpclient2011.Connect(ipendpoint2011);
                         udpclient2011.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2011);

                        
                }catch (SocketException sex)
                {
                     // 如果是缓冲区满的错误，等待一段时间再重试
                     if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                     {
                          Console.WriteLine($"2011口缓冲区已满，等待后重试 ");
                         // new LogDAL().AddLog("2011口缓冲区已满，等待后重试 ", "错误日志");
                          Thread.Sleep(100); // 等待时间逐渐增加
                     }
                     else
                     {
                          // 其他Socket错误，直接跳出重试循环
                          Console.WriteLine($"2011口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                          //new LogDAL().AddLog($"2011口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}","错误日志");
                          break;
                      }
                 }
                 catch (Exception ex)
                {
                     Console.WriteLine($"2011口发送异常: {ex.Message}，跳过包 {i}");
                     //new LogDAL().AddLog($"2011口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                 }
                  Thread.Sleep(19);
                         i++;
            }
             Console.WriteLine("2011放音完成 " + DateTime.Now+"i:"+i);

        }

        #endregion

				#region 2012口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2012()
        {
           try
           {
              udpclient2012.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024*1024*2);
               udpclient2012.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024*1024*2);
               if (udpclient2012.Client.SendBufferSize < 1024 * 512)
                {
                     Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
                Console.WriteLine($"默认发送缓冲区: {udpclient2012.Client.SendBufferSize} 字节");
                Console.WriteLine($"默认接收缓冲区: {udpclient2012.Client.ReceiveBufferSize} 字节");
           }
           catch (Exception ex)
             {
                  Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
				lock (objlock2012)
				{
                    //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                    byte[] bytes = udpclient2012.Receive(ref ipendpoint2012);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2012 == 0)
                    {
						play2012++;
                        Thread t2012 = new Thread(PlayWav2012);
                        t2012.IsBackground = true;
                        t2012.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2012", bytes);

                    FXO o = list.First(a => a.LoginName == "2012");
                    //Console.WriteLine("2012：接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2012.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2012 是2012这个口放音使用的音频文件的Rpk包长度
                    if (Rpk2012.Count > (play2012 + 500))
                    {
                        Console.WriteLine("2012：10秒Rpk包  " + DateTime.Now);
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

                        Rpk2012 = Rpk2012.OrderBy(a => a.Timestamp).Skip(play2012 + 50).ToList();

                        SaveFile("2012", o.TEL, "ningyang", 69, Rpk2012);

                        //清除接收的音频数据
                        Rpk2012.Clear();

                        Console.WriteLine("2012：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

                        #endregion
                    }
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
            WaveFileReader Reader = new WaveFileReader("ningyang.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2012 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("2012开始放音  " + DateTime.Now+"p:"+p);
            // 设置Socket发送缓冲区大小
          
            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                 {
                         //udpclient2012.Connect(ipendpoint2012);
                         udpclient2012.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2012);

                        
                }catch (SocketException sex)
                {
                     // 如果是缓冲区满的错误，等待一段时间再重试
                     if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                     {
                          Console.WriteLine($"2012口缓冲区已满，等待后重试 ");
                         // new LogDAL().AddLog("2012口缓冲区已满，等待后重试 ", "错误日志");
                          Thread.Sleep(100); // 等待时间逐渐增加
                     }
                     else
                     {
                          // 其他Socket错误，直接跳出重试循环
                          Console.WriteLine($"2012口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                          //new LogDAL().AddLog($"2012口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}","错误日志");
                          break;
                      }
                 }
                 catch (Exception ex)
                {
                     Console.WriteLine($"2012口发送异常: {ex.Message}，跳过包 {i}");
                     //new LogDAL().AddLog($"2012口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                 }
                  Thread.Sleep(19);
                         i++;
            }
             Console.WriteLine("2012放音完成 " + DateTime.Now+"i:"+i);

        }

        #endregion

				#region 2013口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2013()
        {
           try
           {
              udpclient2013.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024*1024*2);
               udpclient2013.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024*1024*2);
               if (udpclient2013.Client.SendBufferSize < 1024 * 512)
                {
                     Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
                Console.WriteLine($"默认发送缓冲区: {udpclient2013.Client.SendBufferSize} 字节");
                Console.WriteLine($"默认接收缓冲区: {udpclient2013.Client.ReceiveBufferSize} 字节");
           }
           catch (Exception ex)
             {
                  Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
				lock (objlock2013)
				{
                    //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                    byte[] bytes = udpclient2013.Receive(ref ipendpoint2013);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2013 == 0)
                    {
						play2013++;
                        Thread t2013 = new Thread(PlayWav2013);
                        t2013.IsBackground = true;
                        t2013.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2013", bytes);

                    FXO o = list.First(a => a.LoginName == "2013");
                    //Console.WriteLine("2013：接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2013.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2013 是2013这个口放音使用的音频文件的Rpk包长度
                    if (Rpk2013.Count > (play2013 + 500))
                    {
                        Console.WriteLine("2013：10秒Rpk包  " + DateTime.Now);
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

                        Rpk2013 = Rpk2013.OrderBy(a => a.Timestamp).Skip(play2013 + 50).ToList();

                        SaveFile("2013", o.TEL, "zhonglian", 54, Rpk2013);

                        //清除接收的音频数据
                        Rpk2013.Clear();

                        Console.WriteLine("2013：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

                        #endregion
                    }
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
            //2013开始播放
            play2013++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("zhonglian.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2013 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("2013开始放音  " + DateTime.Now+"p:"+p);
            // 设置Socket发送缓冲区大小
          
            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                 {
                         //udpclient2013.Connect(ipendpoint2013);
                         udpclient2013.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2013);

                        
                }catch (SocketException sex)
                {
                     // 如果是缓冲区满的错误，等待一段时间再重试
                     if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                     {
                          Console.WriteLine($"2013口缓冲区已满，等待后重试 ");
                         // new LogDAL().AddLog("2013口缓冲区已满，等待后重试 ", "错误日志");
                          Thread.Sleep(100); // 等待时间逐渐增加
                     }
                     else
                     {
                          // 其他Socket错误，直接跳出重试循环
                          Console.WriteLine($"2013口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                          //new LogDAL().AddLog($"2013口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}","错误日志");
                          break;
                      }
                 }
                 catch (Exception ex)
                {
                     Console.WriteLine($"2013口发送异常: {ex.Message}，跳过包 {i}");
                     //new LogDAL().AddLog($"2013口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                 }
                  Thread.Sleep(19);
                         i++;
            }
             Console.WriteLine("2013放音完成 " + DateTime.Now+"i:"+i);

        }

        #endregion

				#region 2014口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2014()
        {
           try
           {
              udpclient2014.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024*1024*2);
               udpclient2014.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024*1024*2);
               if (udpclient2014.Client.SendBufferSize < 1024 * 512)
                {
                     Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
                Console.WriteLine($"默认发送缓冲区: {udpclient2014.Client.SendBufferSize} 字节");
                Console.WriteLine($"默认接收缓冲区: {udpclient2014.Client.ReceiveBufferSize} 字节");
           }
           catch (Exception ex)
             {
                  Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
				lock (objlock2014)
				{
                    //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                    byte[] bytes = udpclient2014.Receive(ref ipendpoint2014);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2014 == 0)
                    {
						play2014++;
                        Thread t2014 = new Thread(PlayWav2014);
                        t2014.IsBackground = true;
                        t2014.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2014", bytes);

                    FXO o = list.First(a => a.LoginName == "2014");
                    //Console.WriteLine("2014：接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2014.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2014 是2014这个口放音使用的音频文件的Rpk包长度
                    if (Rpk2014.Count > (play2014 + 500))
                    {
                        Console.WriteLine("2014：10秒Rpk包  " + DateTime.Now);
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

                        Rpk2014 = Rpk2014.OrderBy(a => a.Timestamp).Skip(play2014 + 50).ToList();

                        SaveFile("2014", o.TEL, "zhonglian", 54, Rpk2014);

                        //清除接收的音频数据
                        Rpk2014.Clear();

                        Console.WriteLine("2014：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

                        #endregion
                    }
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
            //2014开始播放
            play2014++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("zhonglian.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2014 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("2014开始放音  " + DateTime.Now+"p:"+p);
            // 设置Socket发送缓冲区大小
          
            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                 {
                         //udpclient2014.Connect(ipendpoint2014);
                         udpclient2014.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2014);

                        
                }catch (SocketException sex)
                {
                     // 如果是缓冲区满的错误，等待一段时间再重试
                     if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                     {
                          Console.WriteLine($"2014口缓冲区已满，等待后重试 ");
                         // new LogDAL().AddLog("2014口缓冲区已满，等待后重试 ", "错误日志");
                          Thread.Sleep(100); // 等待时间逐渐增加
                     }
                     else
                     {
                          // 其他Socket错误，直接跳出重试循环
                          Console.WriteLine($"2014口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                          //new LogDAL().AddLog($"2014口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}","错误日志");
                          break;
                      }
                 }
                 catch (Exception ex)
                {
                     Console.WriteLine($"2014口发送异常: {ex.Message}，跳过包 {i}");
                     //new LogDAL().AddLog($"2014口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                 }
                  Thread.Sleep(19);
                         i++;
            }
             Console.WriteLine("2014放音完成 " + DateTime.Now+"i:"+i);

        }

        #endregion

				#region 2015口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2015()
        {
           try
           {
              udpclient2015.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024*1024*2);
               udpclient2015.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024*1024*2);
               if (udpclient2015.Client.SendBufferSize < 1024 * 512)
                {
                     Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
                Console.WriteLine($"默认发送缓冲区: {udpclient2015.Client.SendBufferSize} 字节");
                Console.WriteLine($"默认接收缓冲区: {udpclient2015.Client.ReceiveBufferSize} 字节");
           }
           catch (Exception ex)
             {
                  Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
				lock (objlock2015)
				{
                    //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                    byte[] bytes = udpclient2015.Receive(ref ipendpoint2015);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2015 == 0)
                    {
						play2015++;
                        Thread t2015 = new Thread(PlayWav2015);
                        t2015.IsBackground = true;
                        t2015.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2015", bytes);

                    FXO o = list.First(a => a.LoginName == "2015");
                    //Console.WriteLine("2015：接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2015.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2015 是2015这个口放音使用的音频文件的Rpk包长度
                    if (Rpk2015.Count > (play2015 + 500))
                    {
                        Console.WriteLine("2015：10秒Rpk包  " + DateTime.Now);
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

                        Rpk2015 = Rpk2015.OrderBy(a => a.Timestamp).Skip(play2015 + 50).ToList();

                        SaveFile("2015", o.TEL, "zhonglian", 54, Rpk2015);

                        //清除接收的音频数据
                        Rpk2015.Clear();

                        Console.WriteLine("2015：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

                        #endregion
                    }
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
            //2015开始播放
            play2015++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("zhonglian.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2015 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("2015开始放音  " + DateTime.Now+"p:"+p);
            // 设置Socket发送缓冲区大小
          
            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                 {
                         //udpclient2015.Connect(ipendpoint2015);
                         udpclient2015.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2015);

                        
                }catch (SocketException sex)
                {
                     // 如果是缓冲区满的错误，等待一段时间再重试
                     if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                     {
                          Console.WriteLine($"2015口缓冲区已满，等待后重试 ");
                         // new LogDAL().AddLog("2015口缓冲区已满，等待后重试 ", "错误日志");
                          Thread.Sleep(100); // 等待时间逐渐增加
                     }
                     else
                     {
                          // 其他Socket错误，直接跳出重试循环
                          Console.WriteLine($"2015口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                          //new LogDAL().AddLog($"2015口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}","错误日志");
                          break;
                      }
                 }
                 catch (Exception ex)
                {
                     Console.WriteLine($"2015口发送异常: {ex.Message}，跳过包 {i}");
                     //new LogDAL().AddLog($"2015口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                 }
                  Thread.Sleep(19);
                         i++;
            }
             Console.WriteLine("2015放音完成 " + DateTime.Now+"i:"+i);

        }

        #endregion

				#region 2016口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2016()
        {
           try
           {
              udpclient2016.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024*1024*2);
               udpclient2016.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024*1024*2);
               if (udpclient2016.Client.SendBufferSize < 1024 * 512)
                {
                     Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
                Console.WriteLine($"默认发送缓冲区: {udpclient2016.Client.SendBufferSize} 字节");
                Console.WriteLine($"默认接收缓冲区: {udpclient2016.Client.ReceiveBufferSize} 字节");
           }
           catch (Exception ex)
             {
                  Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
				lock (objlock2016)
				{
                    //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                    byte[] bytes = udpclient2016.Receive(ref ipendpoint2016);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2016 == 0)
                    {
						play2016++;
                        Thread t2016 = new Thread(PlayWav2016);
                        t2016.IsBackground = true;
                        t2016.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2016", bytes);

                    FXO o = list.First(a => a.LoginName == "2016");
                    //Console.WriteLine("2016：接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2016.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2016 是2016这个口放音使用的音频文件的Rpk包长度
                    if (Rpk2016.Count > (play2016 + 500))
                    {
                        Console.WriteLine("2016：10秒Rpk包  " + DateTime.Now);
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

                        Rpk2016 = Rpk2016.OrderBy(a => a.Timestamp).Skip(play2016 + 50).ToList();

                        SaveFile("2016", o.TEL, "zhonglian", 54, Rpk2016);

                        //清除接收的音频数据
                        Rpk2016.Clear();

                        Console.WriteLine("2016：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

                        #endregion
                    }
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
            //2016开始播放
            play2016++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("zhonglian.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2016 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("2016开始放音  " + DateTime.Now+"p:"+p);
            // 设置Socket发送缓冲区大小
          
            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                 {
                         //udpclient2016.Connect(ipendpoint2016);
                         udpclient2016.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2016);

                        
                }catch (SocketException sex)
                {
                     // 如果是缓冲区满的错误，等待一段时间再重试
                     if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                     {
                          Console.WriteLine($"2016口缓冲区已满，等待后重试 ");
                         // new LogDAL().AddLog("2016口缓冲区已满，等待后重试 ", "错误日志");
                          Thread.Sleep(100); // 等待时间逐渐增加
                     }
                     else
                     {
                          // 其他Socket错误，直接跳出重试循环
                          Console.WriteLine($"2016口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                          //new LogDAL().AddLog($"2016口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}","错误日志");
                          break;
                      }
                 }
                 catch (Exception ex)
                {
                     Console.WriteLine($"2016口发送异常: {ex.Message}，跳过包 {i}");
                     //new LogDAL().AddLog($"2016口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                 }
                  Thread.Sleep(19);
                         i++;
            }
             Console.WriteLine("2016放音完成 " + DateTime.Now+"i:"+i);

        }

        #endregion

				#region 2017口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2017()
        {
           try
           {
              udpclient2017.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024*1024*2);
               udpclient2017.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024*1024*2);
               if (udpclient2017.Client.SendBufferSize < 1024 * 512)
                {
                     Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
                Console.WriteLine($"默认发送缓冲区: {udpclient2017.Client.SendBufferSize} 字节");
                Console.WriteLine($"默认接收缓冲区: {udpclient2017.Client.ReceiveBufferSize} 字节");
           }
           catch (Exception ex)
             {
                  Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
				lock (objlock2017)
				{
                    //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                    byte[] bytes = udpclient2017.Receive(ref ipendpoint2017);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2017 == 0)
                    {
						play2017++;
                        Thread t2017 = new Thread(PlayWav2017);
                        t2017.IsBackground = true;
                        t2017.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2017", bytes);

                    FXO o = list.First(a => a.LoginName == "2017");
                    //Console.WriteLine("2017：接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2017.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2017 是2017这个口放音使用的音频文件的Rpk包长度
                    if (Rpk2017.Count > (play2017 + 500))
                    {
                        Console.WriteLine("2017：10秒Rpk包  " + DateTime.Now);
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

                        Rpk2017 = Rpk2017.OrderBy(a => a.Timestamp).Skip(play2017 + 50).ToList();

                        SaveFile("2017", o.TEL, "shuyangwanda", 86, Rpk2017);

                        //清除接收的音频数据
                        Rpk2017.Clear();

                        Console.WriteLine("2017：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

                        #endregion
                    }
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
            //2017开始播放
            play2017++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("shuyangwanda.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2017 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("2017开始放音  " + DateTime.Now+"p:"+p);
            // 设置Socket发送缓冲区大小
          
            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                 {
                         //udpclient2017.Connect(ipendpoint2017);
                         udpclient2017.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2017);

                        
                }catch (SocketException sex)
                {
                     // 如果是缓冲区满的错误，等待一段时间再重试
                     if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                     {
                          Console.WriteLine($"2017口缓冲区已满，等待后重试 ");
                         // new LogDAL().AddLog("2017口缓冲区已满，等待后重试 ", "错误日志");
                          Thread.Sleep(100); // 等待时间逐渐增加
                     }
                     else
                     {
                          // 其他Socket错误，直接跳出重试循环
                          Console.WriteLine($"2017口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                          //new LogDAL().AddLog($"2017口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}","错误日志");
                          break;
                      }
                 }
                 catch (Exception ex)
                {
                     Console.WriteLine($"2017口发送异常: {ex.Message}，跳过包 {i}");
                     //new LogDAL().AddLog($"2017口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                 }
                  Thread.Sleep(19);
                         i++;
            }
             Console.WriteLine("2017放音完成 " + DateTime.Now+"i:"+i);

        }

        #endregion

				#region 2018口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2018()
        {
           try
           {
              udpclient2018.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024*1024*2);
               udpclient2018.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024*1024*2);
               if (udpclient2018.Client.SendBufferSize < 1024 * 512)
                {
                     Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
                Console.WriteLine($"默认发送缓冲区: {udpclient2018.Client.SendBufferSize} 字节");
                Console.WriteLine($"默认接收缓冲区: {udpclient2018.Client.ReceiveBufferSize} 字节");
           }
           catch (Exception ex)
             {
                  Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
				lock (objlock2018)
				{
                    //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                    byte[] bytes = udpclient2018.Receive(ref ipendpoint2018);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2018 == 0)
                    {
						play2018++;
                        Thread t2018 = new Thread(PlayWav2018);
                        t2018.IsBackground = true;
                        t2018.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2018", bytes);

                    FXO o = list.First(a => a.LoginName == "2018");
                    //Console.WriteLine("2018：接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2018.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2018 是2018这个口放音使用的音频文件的Rpk包长度
                    if (Rpk2018.Count > (play2018 + 500))
                    {
                        Console.WriteLine("2018：10秒Rpk包  " + DateTime.Now);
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

                        Rpk2018 = Rpk2018.OrderBy(a => a.Timestamp).Skip(play2018 + 50).ToList();

                        SaveFile("2018", o.TEL, "shuyangwanda", 86, Rpk2018);

                        //清除接收的音频数据
                        Rpk2018.Clear();

                        Console.WriteLine("2018：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

                        #endregion
                    }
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
            //2018开始播放
            play2018++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("shuyangwanda.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2018 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("2018开始放音  " + DateTime.Now+"p:"+p);
            // 设置Socket发送缓冲区大小
          
            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                 {
                         //udpclient2018.Connect(ipendpoint2018);
                         udpclient2018.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2018);

                        
                }catch (SocketException sex)
                {
                     // 如果是缓冲区满的错误，等待一段时间再重试
                     if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                     {
                          Console.WriteLine($"2018口缓冲区已满，等待后重试 ");
                         // new LogDAL().AddLog("2018口缓冲区已满，等待后重试 ", "错误日志");
                          Thread.Sleep(100); // 等待时间逐渐增加
                     }
                     else
                     {
                          // 其他Socket错误，直接跳出重试循环
                          Console.WriteLine($"2018口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                          //new LogDAL().AddLog($"2018口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}","错误日志");
                          break;
                      }
                 }
                 catch (Exception ex)
                {
                     Console.WriteLine($"2018口发送异常: {ex.Message}，跳过包 {i}");
                     //new LogDAL().AddLog($"2018口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                 }
                  Thread.Sleep(19);
                         i++;
            }
             Console.WriteLine("2018放音完成 " + DateTime.Now+"i:"+i);

        }

        #endregion

				#region 2019口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2019()
        {
           try
           {
              udpclient2019.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024*1024*2);
               udpclient2019.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024*1024*2);
               if (udpclient2019.Client.SendBufferSize < 1024 * 512)
                {
                     Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
                Console.WriteLine($"默认发送缓冲区: {udpclient2019.Client.SendBufferSize} 字节");
                Console.WriteLine($"默认接收缓冲区: {udpclient2019.Client.ReceiveBufferSize} 字节");
           }
           catch (Exception ex)
             {
                  Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
				lock (objlock2019)
				{
                    //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                    byte[] bytes = udpclient2019.Receive(ref ipendpoint2019);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2019 == 0)
                    {
						play2019++;
                        Thread t2019 = new Thread(PlayWav2019);
                        t2019.IsBackground = true;
                        t2019.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2019", bytes);

                    FXO o = list.First(a => a.LoginName == "2019");
                    //Console.WriteLine("2019：接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2019.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2019 是2019这个口放音使用的音频文件的Rpk包长度
                    if (Rpk2019.Count > (play2019 + 500))
                    {
                        Console.WriteLine("2019：10秒Rpk包  " + DateTime.Now);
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

                        Rpk2019 = Rpk2019.OrderBy(a => a.Timestamp).Skip(play2019 + 50).ToList();

                        SaveFile("2019", o.TEL, "shuyangwanda", 86, Rpk2019);

                        //清除接收的音频数据
                        Rpk2019.Clear();

                        Console.WriteLine("2019：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

                        #endregion
                    }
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
            //2019开始播放
            play2019++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("shuyangwanda.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2019 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("2019开始放音  " + DateTime.Now+"p:"+p);
            // 设置Socket发送缓冲区大小
          
            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                 {
                         //udpclient2019.Connect(ipendpoint2019);
                         udpclient2019.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2019);

                        
                }catch (SocketException sex)
                {
                     // 如果是缓冲区满的错误，等待一段时间再重试
                     if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                     {
                          Console.WriteLine($"2019口缓冲区已满，等待后重试 ");
                         // new LogDAL().AddLog("2019口缓冲区已满，等待后重试 ", "错误日志");
                          Thread.Sleep(100); // 等待时间逐渐增加
                     }
                     else
                     {
                          // 其他Socket错误，直接跳出重试循环
                          Console.WriteLine($"2019口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                          //new LogDAL().AddLog($"2019口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}","错误日志");
                          break;
                      }
                 }
                 catch (Exception ex)
                {
                     Console.WriteLine($"2019口发送异常: {ex.Message}，跳过包 {i}");
                     //new LogDAL().AddLog($"2019口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                 }
                  Thread.Sleep(19);
                         i++;
            }
             Console.WriteLine("2019放音完成 " + DateTime.Now+"i:"+i);

        }

        #endregion

				#region 2020口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2020()
        {
           try
           {
              udpclient2020.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024*1024*2);
               udpclient2020.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024*1024*2);
               if (udpclient2020.Client.SendBufferSize < 1024 * 512)
                {
                     Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
                Console.WriteLine($"默认发送缓冲区: {udpclient2020.Client.SendBufferSize} 字节");
                Console.WriteLine($"默认接收缓冲区: {udpclient2020.Client.ReceiveBufferSize} 字节");
           }
           catch (Exception ex)
             {
                  Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
				lock (objlock2020)
				{
                    //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                    byte[] bytes = udpclient2020.Receive(ref ipendpoint2020);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2020 == 0)
                    {
						play2020++;
                        Thread t2020 = new Thread(PlayWav2020);
                        t2020.IsBackground = true;
                        t2020.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2020", bytes);

                    FXO o = list.First(a => a.LoginName == "2020");
                    //Console.WriteLine("2020：接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2020.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2020 是2020这个口放音使用的音频文件的Rpk包长度
                    if (Rpk2020.Count > (play2020 + 500))
                    {
                        Console.WriteLine("2020：10秒Rpk包  " + DateTime.Now);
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

                        Rpk2020 = Rpk2020.OrderBy(a => a.Timestamp).Skip(play2020 + 50).ToList();

                        SaveFile("2020", o.TEL, "shuyangwanda", 86, Rpk2020);

                        //清除接收的音频数据
                        Rpk2020.Clear();

                        Console.WriteLine("2020：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

                        #endregion
                    }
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
            //2020开始播放
            play2020++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("shuyangwanda.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2020 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("2020开始放音  " + DateTime.Now+"p:"+p);
            // 设置Socket发送缓冲区大小
          
            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                 {
                         //udpclient2020.Connect(ipendpoint2020);
                         udpclient2020.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2020);

                        
                }catch (SocketException sex)
                {
                     // 如果是缓冲区满的错误，等待一段时间再重试
                     if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                     {
                          Console.WriteLine($"2020口缓冲区已满，等待后重试 ");
                         // new LogDAL().AddLog("2020口缓冲区已满，等待后重试 ", "错误日志");
                          Thread.Sleep(100); // 等待时间逐渐增加
                     }
                     else
                     {
                          // 其他Socket错误，直接跳出重试循环
                          Console.WriteLine($"2020口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                          //new LogDAL().AddLog($"2020口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}","错误日志");
                          break;
                      }
                 }
                 catch (Exception ex)
                {
                     Console.WriteLine($"2020口发送异常: {ex.Message}，跳过包 {i}");
                     //new LogDAL().AddLog($"2020口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                 }
                  Thread.Sleep(19);
                         i++;
            }
             Console.WriteLine("2020放音完成 " + DateTime.Now+"i:"+i);

        }

        #endregion

				#region 2033口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2033()
        {
           try
           {
              udpclient2033.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024*1024*2);
               udpclient2033.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024*1024*2);
               if (udpclient2033.Client.SendBufferSize < 1024 * 512)
                {
                     Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
                Console.WriteLine($"默认发送缓冲区: {udpclient2033.Client.SendBufferSize} 字节");
                Console.WriteLine($"默认接收缓冲区: {udpclient2033.Client.ReceiveBufferSize} 字节");
           }
           catch (Exception ex)
             {
                  Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
				lock (objlock2033)
				{
                    //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                    byte[] bytes = udpclient2033.Receive(ref ipendpoint2033);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2033 == 0)
                    {
						play2033++;
                        Thread t2033 = new Thread(PlayWav2033);
                        t2033.IsBackground = true;
                        t2033.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2033", bytes);

                    FXO o = list.First(a => a.LoginName == "2033");
                    //Console.WriteLine("2033：接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2033.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2033 是2033这个口放音使用的音频文件的Rpk包长度
                    if (Rpk2033.Count > (play2033 + 500))
                    {
                        Console.WriteLine("2033：10秒Rpk包  " + DateTime.Now);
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

                        Rpk2033 = Rpk2033.OrderBy(a => a.Timestamp).Skip(play2033 + 50).ToList();

                        SaveFile("2033", o.TEL, "zhanchi", 29, Rpk2033);

                        //清除接收的音频数据
                        Rpk2033.Clear();

                        Console.WriteLine("2033：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

                        #endregion
                    }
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
            //2033开始播放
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

            Console.WriteLine("2033开始放音  " + DateTime.Now+"p:"+p);
            // 设置Socket发送缓冲区大小
          
            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                 {
                         //udpclient2033.Connect(ipendpoint2033);
                         udpclient2033.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2033);

                        
                }catch (SocketException sex)
                {
                     // 如果是缓冲区满的错误，等待一段时间再重试
                     if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                     {
                          Console.WriteLine($"2033口缓冲区已满，等待后重试 ");
                         // new LogDAL().AddLog("2033口缓冲区已满，等待后重试 ", "错误日志");
                          Thread.Sleep(100); // 等待时间逐渐增加
                     }
                     else
                     {
                          // 其他Socket错误，直接跳出重试循环
                          Console.WriteLine($"2033口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                          //new LogDAL().AddLog($"2033口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}","错误日志");
                          break;
                      }
                 }
                 catch (Exception ex)
                {
                     Console.WriteLine($"2033口发送异常: {ex.Message}，跳过包 {i}");
                     //new LogDAL().AddLog($"2033口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                 }
                  Thread.Sleep(19);
                         i++;
            }
             Console.WriteLine("2033放音完成 " + DateTime.Now+"i:"+i);

        }

        #endregion

				#region 2034口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2034()
        {
           try
           {
              udpclient2034.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024*1024*2);
               udpclient2034.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024*1024*2);
               if (udpclient2034.Client.SendBufferSize < 1024 * 512)
                {
                     Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
                Console.WriteLine($"默认发送缓冲区: {udpclient2034.Client.SendBufferSize} 字节");
                Console.WriteLine($"默认接收缓冲区: {udpclient2034.Client.ReceiveBufferSize} 字节");
           }
           catch (Exception ex)
             {
                  Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
				lock (objlock2034)
				{
                    //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                    byte[] bytes = udpclient2034.Receive(ref ipendpoint2034);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2034 == 0)
                    {
						play2034++;
                        Thread t2034 = new Thread(PlayWav2034);
                        t2034.IsBackground = true;
                        t2034.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2034", bytes);

                    FXO o = list.First(a => a.LoginName == "2034");
                    //Console.WriteLine("2034：接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2034.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2034 是2034这个口放音使用的音频文件的Rpk包长度
                    if (Rpk2034.Count > (play2034 + 500))
                    {
                        Console.WriteLine("2034：10秒Rpk包  " + DateTime.Now);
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

                        Rpk2034 = Rpk2034.OrderBy(a => a.Timestamp).Skip(play2034 + 50).ToList();

                        SaveFile("2034", o.TEL, "zhanchi", 29, Rpk2034);

                        //清除接收的音频数据
                        Rpk2034.Clear();

                        Console.WriteLine("2034：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

                        #endregion
                    }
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
            //2034开始播放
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

            Console.WriteLine("2034开始放音  " + DateTime.Now+"p:"+p);
            // 设置Socket发送缓冲区大小
          
            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                 {
                         //udpclient2034.Connect(ipendpoint2034);
                         udpclient2034.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2034);

                        
                }catch (SocketException sex)
                {
                     // 如果是缓冲区满的错误，等待一段时间再重试
                     if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                     {
                          Console.WriteLine($"2034口缓冲区已满，等待后重试 ");
                         // new LogDAL().AddLog("2034口缓冲区已满，等待后重试 ", "错误日志");
                          Thread.Sleep(100); // 等待时间逐渐增加
                     }
                     else
                     {
                          // 其他Socket错误，直接跳出重试循环
                          Console.WriteLine($"2034口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                          //new LogDAL().AddLog($"2034口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}","错误日志");
                          break;
                      }
                 }
                 catch (Exception ex)
                {
                     Console.WriteLine($"2034口发送异常: {ex.Message}，跳过包 {i}");
                     //new LogDAL().AddLog($"2034口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                 }
                  Thread.Sleep(19);
                         i++;
            }
             Console.WriteLine("2034放音完成 " + DateTime.Now+"i:"+i);

        }

        #endregion

				#region 2035口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2035()
        {
           try
           {
              udpclient2035.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024*1024*2);
               udpclient2035.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024*1024*2);
               if (udpclient2035.Client.SendBufferSize < 1024 * 512)
                {
                     Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
                Console.WriteLine($"默认发送缓冲区: {udpclient2035.Client.SendBufferSize} 字节");
                Console.WriteLine($"默认接收缓冲区: {udpclient2035.Client.ReceiveBufferSize} 字节");
           }
           catch (Exception ex)
             {
                  Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
				lock (objlock2035)
				{
                    //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                    byte[] bytes = udpclient2035.Receive(ref ipendpoint2035);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2035 == 0)
                    {
						play2035++;
                        Thread t2035 = new Thread(PlayWav2035);
                        t2035.IsBackground = true;
                        t2035.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2035", bytes);

                    FXO o = list.First(a => a.LoginName == "2035");
                    //Console.WriteLine("2035：接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2035.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2035 是2035这个口放音使用的音频文件的Rpk包长度
                    if (Rpk2035.Count > (play2035 + 500))
                    {
                        Console.WriteLine("2035：10秒Rpk包  " + DateTime.Now);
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

                        Rpk2035 = Rpk2035.OrderBy(a => a.Timestamp).Skip(play2035 + 50).ToList();

                        SaveFile("2035", o.TEL, "zhanchi", 29, Rpk2035);

                        //清除接收的音频数据
                        Rpk2035.Clear();

                        Console.WriteLine("2035：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

                        #endregion
                    }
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
            //2035开始播放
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

            Console.WriteLine("2035开始放音  " + DateTime.Now+"p:"+p);
            // 设置Socket发送缓冲区大小
          
            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                 {
                         //udpclient2035.Connect(ipendpoint2035);
                         udpclient2035.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2035);

                        
                }catch (SocketException sex)
                {
                     // 如果是缓冲区满的错误，等待一段时间再重试
                     if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                     {
                          Console.WriteLine($"2035口缓冲区已满，等待后重试 ");
                         // new LogDAL().AddLog("2035口缓冲区已满，等待后重试 ", "错误日志");
                          Thread.Sleep(100); // 等待时间逐渐增加
                     }
                     else
                     {
                          // 其他Socket错误，直接跳出重试循环
                          Console.WriteLine($"2035口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                          //new LogDAL().AddLog($"2035口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}","错误日志");
                          break;
                      }
                 }
                 catch (Exception ex)
                {
                     Console.WriteLine($"2035口发送异常: {ex.Message}，跳过包 {i}");
                     //new LogDAL().AddLog($"2035口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                 }
                  Thread.Sleep(19);
                         i++;
            }
             Console.WriteLine("2035放音完成 " + DateTime.Now+"i:"+i);

        }

        #endregion

				#region 2036口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2036()
        {
           try
           {
              udpclient2036.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024*1024*2);
               udpclient2036.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024*1024*2);
               if (udpclient2036.Client.SendBufferSize < 1024 * 512)
                {
                     Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
                Console.WriteLine($"默认发送缓冲区: {udpclient2036.Client.SendBufferSize} 字节");
                Console.WriteLine($"默认接收缓冲区: {udpclient2036.Client.ReceiveBufferSize} 字节");
           }
           catch (Exception ex)
             {
                  Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
				lock (objlock2036)
				{
                    //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                    byte[] bytes = udpclient2036.Receive(ref ipendpoint2036);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2036 == 0)
                    {
						play2036++;
                        Thread t2036 = new Thread(PlayWav2036);
                        t2036.IsBackground = true;
                        t2036.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2036", bytes);

                    FXO o = list.First(a => a.LoginName == "2036");
                    //Console.WriteLine("2036：接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2036.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2036 是2036这个口放音使用的音频文件的Rpk包长度
                    if (Rpk2036.Count > (play2036 + 500))
                    {
                        Console.WriteLine("2036：10秒Rpk包  " + DateTime.Now);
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

                        Rpk2036 = Rpk2036.OrderBy(a => a.Timestamp).Skip(play2036 + 50).ToList();

                        SaveFile("2036", o.TEL, "zhanchi", 29, Rpk2036);

                        //清除接收的音频数据
                        Rpk2036.Clear();

                        Console.WriteLine("2036：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

                        #endregion
                    }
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
            //2036开始播放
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

            Console.WriteLine("2036开始放音  " + DateTime.Now+"p:"+p);
            // 设置Socket发送缓冲区大小
          
            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                 {
                         //udpclient2036.Connect(ipendpoint2036);
                         udpclient2036.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2036);

                        
                }catch (SocketException sex)
                {
                     // 如果是缓冲区满的错误，等待一段时间再重试
                     if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                     {
                          Console.WriteLine($"2036口缓冲区已满，等待后重试 ");
                         // new LogDAL().AddLog("2036口缓冲区已满，等待后重试 ", "错误日志");
                          Thread.Sleep(100); // 等待时间逐渐增加
                     }
                     else
                     {
                          // 其他Socket错误，直接跳出重试循环
                          Console.WriteLine($"2036口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                          //new LogDAL().AddLog($"2036口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}","错误日志");
                          break;
                      }
                 }
                 catch (Exception ex)
                {
                     Console.WriteLine($"2036口发送异常: {ex.Message}，跳过包 {i}");
                     //new LogDAL().AddLog($"2036口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                 }
                  Thread.Sleep(19);
                         i++;
            }
             Console.WriteLine("2036放音完成 " + DateTime.Now+"i:"+i);

        }

        #endregion

				#region 2041口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2041()
        {
           try
           {
              udpclient2041.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024*1024*2);
               udpclient2041.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024*1024*2);
               if (udpclient2041.Client.SendBufferSize < 1024 * 512)
                {
                     Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
                Console.WriteLine($"默认发送缓冲区: {udpclient2041.Client.SendBufferSize} 字节");
                Console.WriteLine($"默认接收缓冲区: {udpclient2041.Client.ReceiveBufferSize} 字节");
           }
           catch (Exception ex)
             {
                  Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
				lock (objlock2041)
				{
                    //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                    byte[] bytes = udpclient2041.Receive(ref ipendpoint2041);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2041 == 0)
                    {
						play2041++;
                        Thread t2041 = new Thread(PlayWav2041);
                        t2041.IsBackground = true;
                        t2041.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2041", bytes);

                    FXO o = list.First(a => a.LoginName == "2041");
                    //Console.WriteLine("2041：接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2041.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2041 是2041这个口放音使用的音频文件的Rpk包长度
                    if (Rpk2041.Count > (play2041 + 500))
                    {
                        Console.WriteLine("2041：10秒Rpk包  " + DateTime.Now);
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

                        Rpk2041 = Rpk2041.OrderBy(a => a.Timestamp).Skip(play2041 + 50).ToList();

                        SaveFile("2041", o.TEL, "yongnianwanda", 85, Rpk2041);

                        //清除接收的音频数据
                        Rpk2041.Clear();

                        Console.WriteLine("2041：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

                        #endregion
                    }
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
            //2041开始播放
            play2041++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("yongnianwanda.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2041 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("2041开始放音  " + DateTime.Now+"p:"+p);
            // 设置Socket发送缓冲区大小
          
            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                 {
                         //udpclient2041.Connect(ipendpoint2041);
                         udpclient2041.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2041);

                        
                }catch (SocketException sex)
                {
                     // 如果是缓冲区满的错误，等待一段时间再重试
                     if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                     {
                          Console.WriteLine($"2041口缓冲区已满，等待后重试 ");
                         // new LogDAL().AddLog("2041口缓冲区已满，等待后重试 ", "错误日志");
                          Thread.Sleep(100); // 等待时间逐渐增加
                     }
                     else
                     {
                          // 其他Socket错误，直接跳出重试循环
                          Console.WriteLine($"2041口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                          //new LogDAL().AddLog($"2041口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}","错误日志");
                          break;
                      }
                 }
                 catch (Exception ex)
                {
                     Console.WriteLine($"2041口发送异常: {ex.Message}，跳过包 {i}");
                     //new LogDAL().AddLog($"2041口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                 }
                  Thread.Sleep(19);
                         i++;
            }
             Console.WriteLine("2041放音完成 " + DateTime.Now+"i:"+i);

        }

        #endregion

				#region 2042口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2042()
        {
           try
           {
              udpclient2042.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024*1024*2);
               udpclient2042.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024*1024*2);
               if (udpclient2042.Client.SendBufferSize < 1024 * 512)
                {
                     Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
                Console.WriteLine($"默认发送缓冲区: {udpclient2042.Client.SendBufferSize} 字节");
                Console.WriteLine($"默认接收缓冲区: {udpclient2042.Client.ReceiveBufferSize} 字节");
           }
           catch (Exception ex)
             {
                  Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
				lock (objlock2042)
				{
                    //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                    byte[] bytes = udpclient2042.Receive(ref ipendpoint2042);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2042 == 0)
                    {
						play2042++;
                        Thread t2042 = new Thread(PlayWav2042);
                        t2042.IsBackground = true;
                        t2042.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2042", bytes);

                    FXO o = list.First(a => a.LoginName == "2042");
                    //Console.WriteLine("2042：接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2042.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2042 是2042这个口放音使用的音频文件的Rpk包长度
                    if (Rpk2042.Count > (play2042 + 500))
                    {
                        Console.WriteLine("2042：10秒Rpk包  " + DateTime.Now);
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

                        Rpk2042 = Rpk2042.OrderBy(a => a.Timestamp).Skip(play2042 + 50).ToList();

                        SaveFile("2042", o.TEL, "yongnianwanda", 85, Rpk2042);

                        //清除接收的音频数据
                        Rpk2042.Clear();

                        Console.WriteLine("2042：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

                        #endregion
                    }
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
            //2042开始播放
            play2042++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("yongnianwanda.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2042 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("2042开始放音  " + DateTime.Now+"p:"+p);
            // 设置Socket发送缓冲区大小
          
            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                 {
                         //udpclient2042.Connect(ipendpoint2042);
                         udpclient2042.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2042);

                        
                }catch (SocketException sex)
                {
                     // 如果是缓冲区满的错误，等待一段时间再重试
                     if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                     {
                          Console.WriteLine($"2042口缓冲区已满，等待后重试 ");
                         // new LogDAL().AddLog("2042口缓冲区已满，等待后重试 ", "错误日志");
                          Thread.Sleep(100); // 等待时间逐渐增加
                     }
                     else
                     {
                          // 其他Socket错误，直接跳出重试循环
                          Console.WriteLine($"2042口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                          //new LogDAL().AddLog($"2042口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}","错误日志");
                          break;
                      }
                 }
                 catch (Exception ex)
                {
                     Console.WriteLine($"2042口发送异常: {ex.Message}，跳过包 {i}");
                     //new LogDAL().AddLog($"2042口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                 }
                  Thread.Sleep(19);
                         i++;
            }
             Console.WriteLine("2042放音完成 " + DateTime.Now+"i:"+i);

        }

        #endregion

				#region 2043口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2043()
        {
           try
           {
              udpclient2043.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024*1024*2);
               udpclient2043.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024*1024*2);
               if (udpclient2043.Client.SendBufferSize < 1024 * 512)
                {
                     Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
                Console.WriteLine($"默认发送缓冲区: {udpclient2043.Client.SendBufferSize} 字节");
                Console.WriteLine($"默认接收缓冲区: {udpclient2043.Client.ReceiveBufferSize} 字节");
           }
           catch (Exception ex)
             {
                  Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
				lock (objlock2043)
				{
                    //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                    byte[] bytes = udpclient2043.Receive(ref ipendpoint2043);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2043 == 0)
                    {
						play2043++;
                        Thread t2043 = new Thread(PlayWav2043);
                        t2043.IsBackground = true;
                        t2043.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2043", bytes);

                    FXO o = list.First(a => a.LoginName == "2043");
                    //Console.WriteLine("2043：接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2043.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2043 是2043这个口放音使用的音频文件的Rpk包长度
                    if (Rpk2043.Count > (play2043 + 500))
                    {
                        Console.WriteLine("2043：10秒Rpk包  " + DateTime.Now);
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

                        Rpk2043 = Rpk2043.OrderBy(a => a.Timestamp).Skip(play2043 + 50).ToList();

                        SaveFile("2043", o.TEL, "yongnianwanda", 85, Rpk2043);

                        //清除接收的音频数据
                        Rpk2043.Clear();

                        Console.WriteLine("2043：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

                        #endregion
                    }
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
            //2043开始播放
            play2043++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("yongnianwanda.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2043 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("2043开始放音  " + DateTime.Now+"p:"+p);
            // 设置Socket发送缓冲区大小
          
            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                 {
                         //udpclient2043.Connect(ipendpoint2043);
                         udpclient2043.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2043);

                        
                }catch (SocketException sex)
                {
                     // 如果是缓冲区满的错误，等待一段时间再重试
                     if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                     {
                          Console.WriteLine($"2043口缓冲区已满，等待后重试 ");
                         // new LogDAL().AddLog("2043口缓冲区已满，等待后重试 ", "错误日志");
                          Thread.Sleep(100); // 等待时间逐渐增加
                     }
                     else
                     {
                          // 其他Socket错误，直接跳出重试循环
                          Console.WriteLine($"2043口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                          //new LogDAL().AddLog($"2043口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}","错误日志");
                          break;
                      }
                 }
                 catch (Exception ex)
                {
                     Console.WriteLine($"2043口发送异常: {ex.Message}，跳过包 {i}");
                     //new LogDAL().AddLog($"2043口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                 }
                  Thread.Sleep(19);
                         i++;
            }
             Console.WriteLine("2043放音完成 " + DateTime.Now+"i:"+i);

        }

        #endregion

				#region 2044口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2044()
        {
           try
           {
              udpclient2044.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024*1024*2);
               udpclient2044.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024*1024*2);
               if (udpclient2044.Client.SendBufferSize < 1024 * 512)
                {
                     Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
                Console.WriteLine($"默认发送缓冲区: {udpclient2044.Client.SendBufferSize} 字节");
                Console.WriteLine($"默认接收缓冲区: {udpclient2044.Client.ReceiveBufferSize} 字节");
           }
           catch (Exception ex)
             {
                  Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
				lock (objlock2044)
				{
                    //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                    byte[] bytes = udpclient2044.Receive(ref ipendpoint2044);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2044 == 0)
                    {
						play2044++;
                        Thread t2044 = new Thread(PlayWav2044);
                        t2044.IsBackground = true;
                        t2044.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2044", bytes);

                    FXO o = list.First(a => a.LoginName == "2044");
                    //Console.WriteLine("2044：接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2044.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2044 是2044这个口放音使用的音频文件的Rpk包长度
                    if (Rpk2044.Count > (play2044 + 500))
                    {
                        Console.WriteLine("2044：10秒Rpk包  " + DateTime.Now);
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

                        Rpk2044 = Rpk2044.OrderBy(a => a.Timestamp).Skip(play2044 + 50).ToList();

                        SaveFile("2044", o.TEL, "yongnianwanda", 85, Rpk2044);

                        //清除接收的音频数据
                        Rpk2044.Clear();

                        Console.WriteLine("2044：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

                        #endregion
                    }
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
            //2044开始播放
            play2044++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("yongnianwanda.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2044 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("2044开始放音  " + DateTime.Now+"p:"+p);
            // 设置Socket发送缓冲区大小
          
            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                 {
                         //udpclient2044.Connect(ipendpoint2044);
                         udpclient2044.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2044);

                        
                }catch (SocketException sex)
                {
                     // 如果是缓冲区满的错误，等待一段时间再重试
                     if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                     {
                          Console.WriteLine($"2044口缓冲区已满，等待后重试 ");
                         // new LogDAL().AddLog("2044口缓冲区已满，等待后重试 ", "错误日志");
                          Thread.Sleep(100); // 等待时间逐渐增加
                     }
                     else
                     {
                          // 其他Socket错误，直接跳出重试循环
                          Console.WriteLine($"2044口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                          //new LogDAL().AddLog($"2044口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}","错误日志");
                          break;
                      }
                 }
                 catch (Exception ex)
                {
                     Console.WriteLine($"2044口发送异常: {ex.Message}，跳过包 {i}");
                     //new LogDAL().AddLog($"2044口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                 }
                  Thread.Sleep(19);
                         i++;
            }
             Console.WriteLine("2044放音完成 " + DateTime.Now+"i:"+i);

        }

        #endregion

				#region 2085口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2085()
        {
           try
           {
              udpclient2085.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024*1024*2);
               udpclient2085.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024*1024*2);
               if (udpclient2085.Client.SendBufferSize < 1024 * 512)
                {
                     Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
                Console.WriteLine($"默认发送缓冲区: {udpclient2085.Client.SendBufferSize} 字节");
                Console.WriteLine($"默认接收缓冲区: {udpclient2085.Client.ReceiveBufferSize} 字节");
           }
           catch (Exception ex)
             {
                  Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
				lock (objlock2085)
				{
                    //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                    byte[] bytes = udpclient2085.Receive(ref ipendpoint2085);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2085 == 0)
                    {
						play2085++;
                        Thread t2085 = new Thread(PlayWav2085);
                        t2085.IsBackground = true;
                        t2085.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2085", bytes);

                    FXO o = list.First(a => a.LoginName == "2085");
                    //Console.WriteLine("2085：接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2085.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2085 是2085这个口放音使用的音频文件的Rpk包长度
                    if (Rpk2085.Count > (play2085 + 500))
                    {
                        Console.WriteLine("2085：10秒Rpk包  " + DateTime.Now);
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

                        Rpk2085 = Rpk2085.OrderBy(a => a.Timestamp).Skip(play2085 + 50).ToList();

                        SaveFile("2085", o.TEL, "hw20180703", 49, Rpk2085);

                        //清除接收的音频数据
                        Rpk2085.Clear();

                        Console.WriteLine("2085：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

                        #endregion
                    }
					}
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2085口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2085()
        {
            //2085开始播放
            play2085++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("xiangrui1.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2085 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("2085开始放音  " + DateTime.Now+"p:"+p);
            // 设置Socket发送缓冲区大小
          
            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                 {
                         //udpclient2085.Connect(ipendpoint2085);
                         udpclient2085.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2085);

                        
                }catch (SocketException sex)
                {
                     // 如果是缓冲区满的错误，等待一段时间再重试
                     if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                     {
                          Console.WriteLine($"2085口缓冲区已满，等待后重试 ");
                         // new LogDAL().AddLog("2085口缓冲区已满，等待后重试 ", "错误日志");
                          Thread.Sleep(100); // 等待时间逐渐增加
                     }
                     else
                     {
                          // 其他Socket错误，直接跳出重试循环
                          Console.WriteLine($"2085口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                          //new LogDAL().AddLog($"2085口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}","错误日志");
                          break;
                      }
                 }
                 catch (Exception ex)
                {
                     Console.WriteLine($"2085口发送异常: {ex.Message}，跳过包 {i}");
                     //new LogDAL().AddLog($"2085口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                 }
                  Thread.Sleep(19);
                         i++;
            }
             Console.WriteLine("2085放音完成 " + DateTime.Now+"i:"+i);

        }

        #endregion

				#region 2086口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2086()
        {
           try
           {
              udpclient2086.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024*1024*2);
               udpclient2086.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024*1024*2);
               if (udpclient2086.Client.SendBufferSize < 1024 * 512)
                {
                     Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
                Console.WriteLine($"默认发送缓冲区: {udpclient2086.Client.SendBufferSize} 字节");
                Console.WriteLine($"默认接收缓冲区: {udpclient2086.Client.ReceiveBufferSize} 字节");
           }
           catch (Exception ex)
             {
                  Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
				lock (objlock2086)
				{
                    //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                    byte[] bytes = udpclient2086.Receive(ref ipendpoint2086);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2086 == 0)
                    {
						play2086++;
                        Thread t2086 = new Thread(PlayWav2086);
                        t2086.IsBackground = true;
                        t2086.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2086", bytes);

                    FXO o = list.First(a => a.LoginName == "2086");
                    //Console.WriteLine("2086：接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2086.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2086 是2086这个口放音使用的音频文件的Rpk包长度
                    if (Rpk2086.Count > (play2086 + 500))
                    {
                        Console.WriteLine("2086：10秒Rpk包  " + DateTime.Now);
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

                        Rpk2086 = Rpk2086.OrderBy(a => a.Timestamp).Skip(play2086 + 50).ToList();

                        SaveFile("2086", o.TEL, "hw20180703", 49, Rpk2086);

                        //清除接收的音频数据
                        Rpk2086.Clear();

                        Console.WriteLine("2086：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

                        #endregion
                    }
					}
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2086口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2086()
        {
            //2086开始播放
            play2086++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("xiangrui2.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2086 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("2086开始放音  " + DateTime.Now+"p:"+p);
            // 设置Socket发送缓冲区大小
          
            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                 {
                         //udpclient2086.Connect(ipendpoint2086);
                         udpclient2086.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2086);

                        
                }catch (SocketException sex)
                {
                     // 如果是缓冲区满的错误，等待一段时间再重试
                     if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                     {
                          Console.WriteLine($"2086口缓冲区已满，等待后重试 ");
                         // new LogDAL().AddLog("2086口缓冲区已满，等待后重试 ", "错误日志");
                          Thread.Sleep(100); // 等待时间逐渐增加
                     }
                     else
                     {
                          // 其他Socket错误，直接跳出重试循环
                          Console.WriteLine($"2086口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                          //new LogDAL().AddLog($"2086口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}","错误日志");
                          break;
                      }
                 }
                 catch (Exception ex)
                {
                     Console.WriteLine($"2086口发送异常: {ex.Message}，跳过包 {i}");
                     //new LogDAL().AddLog($"2086口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                 }
                  Thread.Sleep(19);
                         i++;
            }
             Console.WriteLine("2086放音完成 " + DateTime.Now+"i:"+i);

        }

        #endregion

				#region 2087口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2087()
        {
           try
           {
              udpclient2087.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024*1024*2);
               udpclient2087.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024*1024*2);
               if (udpclient2087.Client.SendBufferSize < 1024 * 512)
                {
                     Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
                Console.WriteLine($"默认发送缓冲区: {udpclient2087.Client.SendBufferSize} 字节");
                Console.WriteLine($"默认接收缓冲区: {udpclient2087.Client.ReceiveBufferSize} 字节");
           }
           catch (Exception ex)
             {
                  Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
				lock (objlock2087)
				{
                    //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                    byte[] bytes = udpclient2087.Receive(ref ipendpoint2087);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2087 == 0)
                    {
						play2087++;
                        Thread t2087 = new Thread(PlayWav2087);
                        t2087.IsBackground = true;
                        t2087.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2087", bytes);

                    FXO o = list.First(a => a.LoginName == "2087");
                    //Console.WriteLine("2087：接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2087.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2087 是2087这个口放音使用的音频文件的Rpk包长度
                    if (Rpk2087.Count > (play2087 + 500))
                    {
                        Console.WriteLine("2087：10秒Rpk包  " + DateTime.Now);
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

                        Rpk2087 = Rpk2087.OrderBy(a => a.Timestamp).Skip(play2087 + 50).ToList();

                        SaveFile("2087", o.TEL, "hw20180703", 49, Rpk2087);

                        //清除接收的音频数据
                        Rpk2087.Clear();

                        Console.WriteLine("2087：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

                        #endregion
                    }
					}
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2087口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2087()
        {
            //2087开始播放
            play2087++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("xiangrui3.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2087 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("2087开始放音  " + DateTime.Now+"p:"+p);
            // 设置Socket发送缓冲区大小
          
            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                 {
                         //udpclient2087.Connect(ipendpoint2087);
                         udpclient2087.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2087);

                        
                }catch (SocketException sex)
                {
                     // 如果是缓冲区满的错误，等待一段时间再重试
                     if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                     {
                          Console.WriteLine($"2087口缓冲区已满，等待后重试 ");
                         // new LogDAL().AddLog("2087口缓冲区已满，等待后重试 ", "错误日志");
                          Thread.Sleep(100); // 等待时间逐渐增加
                     }
                     else
                     {
                          // 其他Socket错误，直接跳出重试循环
                          Console.WriteLine($"2087口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                          //new LogDAL().AddLog($"2087口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}","错误日志");
                          break;
                      }
                 }
                 catch (Exception ex)
                {
                     Console.WriteLine($"2087口发送异常: {ex.Message}，跳过包 {i}");
                     //new LogDAL().AddLog($"2087口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                 }
                  Thread.Sleep(19);
                         i++;
            }
             Console.WriteLine("2087放音完成 " + DateTime.Now+"i:"+i);

        }

        #endregion

				#region 2088口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2088()
        {
           try
           {
              udpclient2088.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024*1024*2);
               udpclient2088.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024*1024*2);
               if (udpclient2088.Client.SendBufferSize < 1024 * 512)
                {
                     Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
                Console.WriteLine($"默认发送缓冲区: {udpclient2088.Client.SendBufferSize} 字节");
                Console.WriteLine($"默认接收缓冲区: {udpclient2088.Client.ReceiveBufferSize} 字节");
           }
           catch (Exception ex)
             {
                  Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
				lock (objlock2088)
				{
                    //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                    byte[] bytes = udpclient2088.Receive(ref ipendpoint2088);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2088 == 0)
                    {
						play2088++;
                        Thread t2088 = new Thread(PlayWav2088);
                        t2088.IsBackground = true;
                        t2088.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2088", bytes);

                    FXO o = list.First(a => a.LoginName == "2088");
                    //Console.WriteLine("2088：接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2088.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2088 是2088这个口放音使用的音频文件的Rpk包长度
                    if (Rpk2088.Count > (play2088 + 500))
                    {
                        Console.WriteLine("2088：10秒Rpk包  " + DateTime.Now);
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

                        Rpk2088 = Rpk2088.OrderBy(a => a.Timestamp).Skip(play2088 + 50).ToList();

                        SaveFile("2088", o.TEL, "hw20180703", 49, Rpk2088);

                        //清除接收的音频数据
                        Rpk2088.Clear();

                        Console.WriteLine("2088：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

                        #endregion
                    }
					}
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2088口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2088()
        {
            //2088开始播放
            play2088++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("xiangrui4.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2088 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("2088开始放音  " + DateTime.Now+"p:"+p);
            // 设置Socket发送缓冲区大小
          
            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                 {
                         //udpclient2088.Connect(ipendpoint2088);
                         udpclient2088.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2088);

                        
                }catch (SocketException sex)
                {
                     // 如果是缓冲区满的错误，等待一段时间再重试
                     if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                     {
                          Console.WriteLine($"2088口缓冲区已满，等待后重试 ");
                         // new LogDAL().AddLog("2088口缓冲区已满，等待后重试 ", "错误日志");
                          Thread.Sleep(100); // 等待时间逐渐增加
                     }
                     else
                     {
                          // 其他Socket错误，直接跳出重试循环
                          Console.WriteLine($"2088口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                          //new LogDAL().AddLog($"2088口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}","错误日志");
                          break;
                      }
                 }
                 catch (Exception ex)
                {
                     Console.WriteLine($"2088口发送异常: {ex.Message}，跳过包 {i}");
                     //new LogDAL().AddLog($"2088口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                 }
                  Thread.Sleep(19);
                         i++;
            }
             Console.WriteLine("2088放音完成 " + DateTime.Now+"i:"+i);

        }

        #endregion

				#region 2109口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2109()
        {
           try
           {
              udpclient2109.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024*1024*2);
               udpclient2109.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024*1024*2);
               if (udpclient2109.Client.SendBufferSize < 1024 * 512)
                {
                     Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
                Console.WriteLine($"默认发送缓冲区: {udpclient2109.Client.SendBufferSize} 字节");
                Console.WriteLine($"默认接收缓冲区: {udpclient2109.Client.ReceiveBufferSize} 字节");
           }
           catch (Exception ex)
             {
                  Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
				lock (objlock2109)
				{
                    //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                    byte[] bytes = udpclient2109.Receive(ref ipendpoint2109);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2109 == 0)
                    {
						play2109++;
                        Thread t2109 = new Thread(PlayWav2109);
                        t2109.IsBackground = true;
                        t2109.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2109", bytes);

                    FXO o = list.First(a => a.LoginName == "2109");
                    //Console.WriteLine("2109：接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2109.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2109 是2109这个口放音使用的音频文件的Rpk包长度
                    if (Rpk2109.Count > (play2109 + 500))
                    {
                        Console.WriteLine("2109：10秒Rpk包  " + DateTime.Now);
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

                        Rpk2109 = Rpk2109.OrderBy(a => a.Timestamp).Skip(play2109 + 50).ToList();

                        SaveFile("2109", o.TEL, "hw2109z2112", 58, Rpk2109);

                        //清除接收的音频数据
                        Rpk2109.Clear();

                        Console.WriteLine("2109：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

                        #endregion
                    }
					}
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2109口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2109()
        {
            //2109开始播放
            play2109++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("jinying.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2109 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("2109开始放音  " + DateTime.Now+"p:"+p);
            // 设置Socket发送缓冲区大小
          
            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                 {
                         //udpclient2109.Connect(ipendpoint2109);
                         udpclient2109.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2109);

                        
                }catch (SocketException sex)
                {
                     // 如果是缓冲区满的错误，等待一段时间再重试
                     if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                     {
                          Console.WriteLine($"2109口缓冲区已满，等待后重试 ");
                         // new LogDAL().AddLog("2109口缓冲区已满，等待后重试 ", "错误日志");
                          Thread.Sleep(100); // 等待时间逐渐增加
                     }
                     else
                     {
                          // 其他Socket错误，直接跳出重试循环
                          Console.WriteLine($"2109口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                          //new LogDAL().AddLog($"2109口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}","错误日志");
                          break;
                      }
                 }
                 catch (Exception ex)
                {
                     Console.WriteLine($"2109口发送异常: {ex.Message}，跳过包 {i}");
                     //new LogDAL().AddLog($"2109口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                 }
                  Thread.Sleep(19);
                         i++;
            }
             Console.WriteLine("2109放音完成 " + DateTime.Now+"i:"+i);

        }

        #endregion

				#region 2110口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2110()
        {
           try
           {
              udpclient2110.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024*1024*2);
               udpclient2110.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024*1024*2);
               if (udpclient2110.Client.SendBufferSize < 1024 * 512)
                {
                     Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
                Console.WriteLine($"默认发送缓冲区: {udpclient2110.Client.SendBufferSize} 字节");
                Console.WriteLine($"默认接收缓冲区: {udpclient2110.Client.ReceiveBufferSize} 字节");
           }
           catch (Exception ex)
             {
                  Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
				lock (objlock2110)
				{
                    //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                    byte[] bytes = udpclient2110.Receive(ref ipendpoint2110);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2110 == 0)
                    {
						play2110++;
                        Thread t2110 = new Thread(PlayWav2110);
                        t2110.IsBackground = true;
                        t2110.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2110", bytes);

                    FXO o = list.First(a => a.LoginName == "2110");
                    //Console.WriteLine("2110：接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2110.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2110 是2110这个口放音使用的音频文件的Rpk包长度
                    if (Rpk2110.Count > (play2110 + 500))
                    {
                        Console.WriteLine("2110：10秒Rpk包  " + DateTime.Now);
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

                        Rpk2110 = Rpk2110.OrderBy(a => a.Timestamp).Skip(play2110 + 50).ToList();

                        SaveFile("2110", o.TEL, "hw2109z2112", 58, Rpk2110);

                        //清除接收的音频数据
                        Rpk2110.Clear();

                        Console.WriteLine("2110：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

                        #endregion
                    }
					}
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2110口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2110()
        {
            //2110开始播放
            play2110++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("jinying.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2110 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("2110开始放音  " + DateTime.Now+"p:"+p);
            // 设置Socket发送缓冲区大小
          
            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                 {
                         //udpclient2110.Connect(ipendpoint2110);
                         udpclient2110.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2110);

                        
                }catch (SocketException sex)
                {
                     // 如果是缓冲区满的错误，等待一段时间再重试
                     if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                     {
                          Console.WriteLine($"2110口缓冲区已满，等待后重试 ");
                         // new LogDAL().AddLog("2110口缓冲区已满，等待后重试 ", "错误日志");
                          Thread.Sleep(100); // 等待时间逐渐增加
                     }
                     else
                     {
                          // 其他Socket错误，直接跳出重试循环
                          Console.WriteLine($"2110口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                          //new LogDAL().AddLog($"2110口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}","错误日志");
                          break;
                      }
                 }
                 catch (Exception ex)
                {
                     Console.WriteLine($"2110口发送异常: {ex.Message}，跳过包 {i}");
                     //new LogDAL().AddLog($"2110口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                 }
                  Thread.Sleep(19);
                         i++;
            }
             Console.WriteLine("2110放音完成 " + DateTime.Now+"i:"+i);

        }

        #endregion

				#region 2111口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2111()
        {
           try
           {
              udpclient2111.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024*1024*2);
               udpclient2111.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024*1024*2);
               if (udpclient2111.Client.SendBufferSize < 1024 * 512)
                {
                     Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
                Console.WriteLine($"默认发送缓冲区: {udpclient2111.Client.SendBufferSize} 字节");
                Console.WriteLine($"默认接收缓冲区: {udpclient2111.Client.ReceiveBufferSize} 字节");
           }
           catch (Exception ex)
             {
                  Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
				lock (objlock2111)
				{
                    //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                    byte[] bytes = udpclient2111.Receive(ref ipendpoint2111);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2111 == 0)
                    {
						play2111++;
                        Thread t2111 = new Thread(PlayWav2111);
                        t2111.IsBackground = true;
                        t2111.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2111", bytes);

                    FXO o = list.First(a => a.LoginName == "2111");
                    //Console.WriteLine("2111：接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2111.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2111 是2111这个口放音使用的音频文件的Rpk包长度
                    if (Rpk2111.Count > (play2111 + 500))
                    {
                        Console.WriteLine("2111：10秒Rpk包  " + DateTime.Now);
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

                        Rpk2111 = Rpk2111.OrderBy(a => a.Timestamp).Skip(play2111 + 50).ToList();

                        SaveFile("2111", o.TEL, "hw2109z2112", 58, Rpk2111);

                        //清除接收的音频数据
                        Rpk2111.Clear();

                        Console.WriteLine("2111：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

                        #endregion
                    }
					}
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2111口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2111()
        {
            //2111开始播放
            play2111++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("jinying.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2111 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("2111开始放音  " + DateTime.Now+"p:"+p);
            // 设置Socket发送缓冲区大小
          
            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                 {
                         //udpclient2111.Connect(ipendpoint2111);
                         udpclient2111.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2111);

                        
                }catch (SocketException sex)
                {
                     // 如果是缓冲区满的错误，等待一段时间再重试
                     if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                     {
                          Console.WriteLine($"2111口缓冲区已满，等待后重试 ");
                         // new LogDAL().AddLog("2111口缓冲区已满，等待后重试 ", "错误日志");
                          Thread.Sleep(100); // 等待时间逐渐增加
                     }
                     else
                     {
                          // 其他Socket错误，直接跳出重试循环
                          Console.WriteLine($"2111口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                          //new LogDAL().AddLog($"2111口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}","错误日志");
                          break;
                      }
                 }
                 catch (Exception ex)
                {
                     Console.WriteLine($"2111口发送异常: {ex.Message}，跳过包 {i}");
                     //new LogDAL().AddLog($"2111口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                 }
                  Thread.Sleep(19);
                         i++;
            }
             Console.WriteLine("2111放音完成 " + DateTime.Now+"i:"+i);

        }

        #endregion

				#region 2112口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2112()
        {
           try
           {
              udpclient2112.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024*1024*2);
               udpclient2112.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024*1024*2);
               if (udpclient2112.Client.SendBufferSize < 1024 * 512)
                {
                     Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
                Console.WriteLine($"默认发送缓冲区: {udpclient2112.Client.SendBufferSize} 字节");
                Console.WriteLine($"默认接收缓冲区: {udpclient2112.Client.ReceiveBufferSize} 字节");
           }
           catch (Exception ex)
             {
                  Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
				lock (objlock2112)
				{
                    //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                    byte[] bytes = udpclient2112.Receive(ref ipendpoint2112);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2112 == 0)
                    {
						play2112++;
                        Thread t2112 = new Thread(PlayWav2112);
                        t2112.IsBackground = true;
                        t2112.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2112", bytes);

                    FXO o = list.First(a => a.LoginName == "2112");
                    //Console.WriteLine("2112：接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2112.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2112 是2112这个口放音使用的音频文件的Rpk包长度
                    if (Rpk2112.Count > (play2112 + 500))
                    {
                        Console.WriteLine("2112：10秒Rpk包  " + DateTime.Now);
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

                        Rpk2112 = Rpk2112.OrderBy(a => a.Timestamp).Skip(play2112 + 50).ToList();

                        SaveFile("2112", o.TEL, "hw2109z2112", 58, Rpk2112);

                        //清除接收的音频数据
                        Rpk2112.Clear();

                        Console.WriteLine("2112：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

                        #endregion
                    }
					}
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2112口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2112()
        {
            //2112开始播放
            play2112++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("jinying.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2112 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("2112开始放音  " + DateTime.Now+"p:"+p);
            // 设置Socket发送缓冲区大小
          
            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                 {
                         //udpclient2112.Connect(ipendpoint2112);
                         udpclient2112.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2112);

                        
                }catch (SocketException sex)
                {
                     // 如果是缓冲区满的错误，等待一段时间再重试
                     if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                     {
                          Console.WriteLine($"2112口缓冲区已满，等待后重试 ");
                         // new LogDAL().AddLog("2112口缓冲区已满，等待后重试 ", "错误日志");
                          Thread.Sleep(100); // 等待时间逐渐增加
                     }
                     else
                     {
                          // 其他Socket错误，直接跳出重试循环
                          Console.WriteLine($"2112口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                          //new LogDAL().AddLog($"2112口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}","错误日志");
                          break;
                      }
                 }
                 catch (Exception ex)
                {
                     Console.WriteLine($"2112口发送异常: {ex.Message}，跳过包 {i}");
                     //new LogDAL().AddLog($"2112口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                 }
                  Thread.Sleep(19);
                         i++;
            }
             Console.WriteLine("2112放音完成 " + DateTime.Now+"i:"+i);

        }

        #endregion

				#region 2157口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2157()
        {
           try
           {
              udpclient2157.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024*1024*2);
               udpclient2157.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024*1024*2);
               if (udpclient2157.Client.SendBufferSize < 1024 * 512)
                {
                     Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
                Console.WriteLine($"默认发送缓冲区: {udpclient2157.Client.SendBufferSize} 字节");
                Console.WriteLine($"默认接收缓冲区: {udpclient2157.Client.ReceiveBufferSize} 字节");
           }
           catch (Exception ex)
             {
                  Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
				lock (objlock2157)
				{
                    //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                    byte[] bytes = udpclient2157.Receive(ref ipendpoint2157);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2157 == 0)
                    {
						play2157++;
                        Thread t2157 = new Thread(PlayWav2157);
                        t2157.IsBackground = true;
                        t2157.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2157", bytes);

                    FXO o = list.First(a => a.LoginName == "2157");
                    //Console.WriteLine("2157：接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2157.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2157 是2157这个口放音使用的音频文件的Rpk包长度
                    if (Rpk2157.Count > (play2157 + 500))
                    {
                        Console.WriteLine("2157：10秒Rpk包  " + DateTime.Now);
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

                        Rpk2157 = Rpk2157.OrderBy(a => a.Timestamp).Skip(play2157 + 50).ToList();

                        SaveFile("2157", o.TEL, "juluxian", 72, Rpk2157);

                        //清除接收的音频数据
                        Rpk2157.Clear();

                        Console.WriteLine("2157：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

                        #endregion
                    }
					}
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2157口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2157()
        {
            //2157开始播放
            play2157++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("juluxian.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2157 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("2157开始放音  " + DateTime.Now+"p:"+p);
            // 设置Socket发送缓冲区大小
          
            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                 {
                         //udpclient2157.Connect(ipendpoint2157);
                         udpclient2157.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2157);

                        
                }catch (SocketException sex)
                {
                     // 如果是缓冲区满的错误，等待一段时间再重试
                     if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                     {
                          Console.WriteLine($"2157口缓冲区已满，等待后重试 ");
                         // new LogDAL().AddLog("2157口缓冲区已满，等待后重试 ", "错误日志");
                          Thread.Sleep(100); // 等待时间逐渐增加
                     }
                     else
                     {
                          // 其他Socket错误，直接跳出重试循环
                          Console.WriteLine($"2157口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                          //new LogDAL().AddLog($"2157口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}","错误日志");
                          break;
                      }
                 }
                 catch (Exception ex)
                {
                     Console.WriteLine($"2157口发送异常: {ex.Message}，跳过包 {i}");
                     //new LogDAL().AddLog($"2157口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                 }
                  Thread.Sleep(19);
                         i++;
            }
             Console.WriteLine("2157放音完成 " + DateTime.Now+"i:"+i);

        }

        #endregion

				#region 2158口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2158()
        {
           try
           {
              udpclient2158.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024*1024*2);
               udpclient2158.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024*1024*2);
               if (udpclient2158.Client.SendBufferSize < 1024 * 512)
                {
                     Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
                Console.WriteLine($"默认发送缓冲区: {udpclient2158.Client.SendBufferSize} 字节");
                Console.WriteLine($"默认接收缓冲区: {udpclient2158.Client.ReceiveBufferSize} 字节");
           }
           catch (Exception ex)
             {
                  Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
				lock (objlock2158)
				{
                    //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                    byte[] bytes = udpclient2158.Receive(ref ipendpoint2158);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2158 == 0)
                    {
						play2158++;
                        Thread t2158 = new Thread(PlayWav2158);
                        t2158.IsBackground = true;
                        t2158.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2158", bytes);

                    FXO o = list.First(a => a.LoginName == "2158");
                    //Console.WriteLine("2158：接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2158.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2158 是2158这个口放音使用的音频文件的Rpk包长度
                    if (Rpk2158.Count > (play2158 + 500))
                    {
                        Console.WriteLine("2158：10秒Rpk包  " + DateTime.Now);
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

                        Rpk2158 = Rpk2158.OrderBy(a => a.Timestamp).Skip(play2158 + 50).ToList();

                        SaveFile("2158", o.TEL, "juluxian", 72, Rpk2158);

                        //清除接收的音频数据
                        Rpk2158.Clear();

                        Console.WriteLine("2158：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

                        #endregion
                    }
					}
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2158口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2158()
        {
            //2158开始播放
            play2158++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("juluxian.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2158 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("2158开始放音  " + DateTime.Now+"p:"+p);
            // 设置Socket发送缓冲区大小
          
            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                 {
                         //udpclient2158.Connect(ipendpoint2158);
                         udpclient2158.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2158);

                        
                }catch (SocketException sex)
                {
                     // 如果是缓冲区满的错误，等待一段时间再重试
                     if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                     {
                          Console.WriteLine($"2158口缓冲区已满，等待后重试 ");
                         // new LogDAL().AddLog("2158口缓冲区已满，等待后重试 ", "错误日志");
                          Thread.Sleep(100); // 等待时间逐渐增加
                     }
                     else
                     {
                          // 其他Socket错误，直接跳出重试循环
                          Console.WriteLine($"2158口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                          //new LogDAL().AddLog($"2158口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}","错误日志");
                          break;
                      }
                 }
                 catch (Exception ex)
                {
                     Console.WriteLine($"2158口发送异常: {ex.Message}，跳过包 {i}");
                     //new LogDAL().AddLog($"2158口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                 }
                  Thread.Sleep(19);
                         i++;
            }
             Console.WriteLine("2158放音完成 " + DateTime.Now+"i:"+i);

        }

        #endregion

				#region 2159口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2159()
        {
           try
           {
              udpclient2159.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024*1024*2);
               udpclient2159.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024*1024*2);
               if (udpclient2159.Client.SendBufferSize < 1024 * 512)
                {
                     Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
                Console.WriteLine($"默认发送缓冲区: {udpclient2159.Client.SendBufferSize} 字节");
                Console.WriteLine($"默认接收缓冲区: {udpclient2159.Client.ReceiveBufferSize} 字节");
           }
           catch (Exception ex)
             {
                  Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
				lock (objlock2159)
				{
                    //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                    byte[] bytes = udpclient2159.Receive(ref ipendpoint2159);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2159 == 0)
                    {
						play2159++;
                        Thread t2159 = new Thread(PlayWav2159);
                        t2159.IsBackground = true;
                        t2159.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2159", bytes);

                    FXO o = list.First(a => a.LoginName == "2159");
                    //Console.WriteLine("2159：接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2159.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2159 是2159这个口放音使用的音频文件的Rpk包长度
                    if (Rpk2159.Count > (play2159 + 500))
                    {
                        Console.WriteLine("2159：10秒Rpk包  " + DateTime.Now);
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

                        Rpk2159 = Rpk2159.OrderBy(a => a.Timestamp).Skip(play2159 + 50).ToList();

                        SaveFile("2159", o.TEL, "juluxian", 72, Rpk2159);

                        //清除接收的音频数据
                        Rpk2159.Clear();

                        Console.WriteLine("2159：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

                        #endregion
                    }
					}
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2159口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2159()
        {
            //2159开始播放
            play2159++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("juluxian.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2159 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("2159开始放音  " + DateTime.Now+"p:"+p);
            // 设置Socket发送缓冲区大小
          
            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                 {
                         //udpclient2159.Connect(ipendpoint2159);
                         udpclient2159.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2159);

                        
                }catch (SocketException sex)
                {
                     // 如果是缓冲区满的错误，等待一段时间再重试
                     if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                     {
                          Console.WriteLine($"2159口缓冲区已满，等待后重试 ");
                         // new LogDAL().AddLog("2159口缓冲区已满，等待后重试 ", "错误日志");
                          Thread.Sleep(100); // 等待时间逐渐增加
                     }
                     else
                     {
                          // 其他Socket错误，直接跳出重试循环
                          Console.WriteLine($"2159口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                          //new LogDAL().AddLog($"2159口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}","错误日志");
                          break;
                      }
                 }
                 catch (Exception ex)
                {
                     Console.WriteLine($"2159口发送异常: {ex.Message}，跳过包 {i}");
                     //new LogDAL().AddLog($"2159口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                 }
                  Thread.Sleep(19);
                         i++;
            }
             Console.WriteLine("2159放音完成 " + DateTime.Now+"i:"+i);

        }

        #endregion

				#region 2160口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2160()
        {
           try
           {
              udpclient2160.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024*1024*2);
               udpclient2160.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024*1024*2);
               if (udpclient2160.Client.SendBufferSize < 1024 * 512)
                {
                     Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
                Console.WriteLine($"默认发送缓冲区: {udpclient2160.Client.SendBufferSize} 字节");
                Console.WriteLine($"默认接收缓冲区: {udpclient2160.Client.ReceiveBufferSize} 字节");
           }
           catch (Exception ex)
             {
                  Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
				lock (objlock2160)
				{
                    //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                    byte[] bytes = udpclient2160.Receive(ref ipendpoint2160);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2160 == 0)
                    {
						play2160++;
                        Thread t2160 = new Thread(PlayWav2160);
                        t2160.IsBackground = true;
                        t2160.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2160", bytes);

                    FXO o = list.First(a => a.LoginName == "2160");
                    //Console.WriteLine("2160：接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2160.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2160 是2160这个口放音使用的音频文件的Rpk包长度
                    if (Rpk2160.Count > (play2160 + 500))
                    {
                        Console.WriteLine("2160：10秒Rpk包  " + DateTime.Now);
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

                        Rpk2160 = Rpk2160.OrderBy(a => a.Timestamp).Skip(play2160 + 50).ToList();

                        SaveFile("2160", o.TEL, "juluxian", 72, Rpk2160);

                        //清除接收的音频数据
                        Rpk2160.Clear();

                        Console.WriteLine("2160：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

                        #endregion
                    }
					}
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2160口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2160()
        {
            //2160开始播放
            play2160++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("juluxian.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2160 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("2160开始放音  " + DateTime.Now+"p:"+p);
            // 设置Socket发送缓冲区大小
          
            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                 {
                         //udpclient2160.Connect(ipendpoint2160);
                         udpclient2160.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2160);

                        
                }catch (SocketException sex)
                {
                     // 如果是缓冲区满的错误，等待一段时间再重试
                     if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                     {
                          Console.WriteLine($"2160口缓冲区已满，等待后重试 ");
                         // new LogDAL().AddLog("2160口缓冲区已满，等待后重试 ", "错误日志");
                          Thread.Sleep(100); // 等待时间逐渐增加
                     }
                     else
                     {
                          // 其他Socket错误，直接跳出重试循环
                          Console.WriteLine($"2160口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                          //new LogDAL().AddLog($"2160口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}","错误日志");
                          break;
                      }
                 }
                 catch (Exception ex)
                {
                     Console.WriteLine($"2160口发送异常: {ex.Message}，跳过包 {i}");
                     //new LogDAL().AddLog($"2160口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                 }
                  Thread.Sleep(19);
                         i++;
            }
             Console.WriteLine("2160放音完成 " + DateTime.Now+"i:"+i);

        }

        #endregion

				#region 2169口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2169()
        {
           try
           {
              udpclient2169.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024*1024*2);
               udpclient2169.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024*1024*2);
               if (udpclient2169.Client.SendBufferSize < 1024 * 512)
                {
                     Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
                Console.WriteLine($"默认发送缓冲区: {udpclient2169.Client.SendBufferSize} 字节");
                Console.WriteLine($"默认接收缓冲区: {udpclient2169.Client.ReceiveBufferSize} 字节");
           }
           catch (Exception ex)
             {
                  Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
				lock (objlock2169)
				{
                    //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                    byte[] bytes = udpclient2169.Receive(ref ipendpoint2169);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2169 == 0)
                    {
						play2169++;
                        Thread t2169 = new Thread(PlayWav2169);
                        t2169.IsBackground = true;
                        t2169.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2169", bytes);

                    FXO o = list.First(a => a.LoginName == "2169");
                    //Console.WriteLine("2169：接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2169.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2169 是2169这个口放音使用的音频文件的Rpk包长度
                    if (Rpk2169.Count > (play2169 + 500))
                    {
                        Console.WriteLine("2169：10秒Rpk包  " + DateTime.Now);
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

                        Rpk2169 = Rpk2169.OrderBy(a => a.Timestamp).Skip(play2169 + 50).ToList();

                        SaveFile("2169", o.TEL, "hw2169z2172", 77, Rpk2169);

                        //清除接收的音频数据
                        Rpk2169.Clear();

                        Console.WriteLine("2169：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

                        #endregion
                    }
					}
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2169口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2169()
        {
            //2169开始播放
            play2169++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("hw2169z2172.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2169 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("2169开始放音  " + DateTime.Now+"p:"+p);
            // 设置Socket发送缓冲区大小
          
            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                 {
                         //udpclient2169.Connect(ipendpoint2169);
                         udpclient2169.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2169);

                        
                }catch (SocketException sex)
                {
                     // 如果是缓冲区满的错误，等待一段时间再重试
                     if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                     {
                          Console.WriteLine($"2169口缓冲区已满，等待后重试 ");
                         // new LogDAL().AddLog("2169口缓冲区已满，等待后重试 ", "错误日志");
                          Thread.Sleep(100); // 等待时间逐渐增加
                     }
                     else
                     {
                          // 其他Socket错误，直接跳出重试循环
                          Console.WriteLine($"2169口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                          //new LogDAL().AddLog($"2169口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}","错误日志");
                          break;
                      }
                 }
                 catch (Exception ex)
                {
                     Console.WriteLine($"2169口发送异常: {ex.Message}，跳过包 {i}");
                     //new LogDAL().AddLog($"2169口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                 }
                  Thread.Sleep(19);
                         i++;
            }
             Console.WriteLine("2169放音完成 " + DateTime.Now+"i:"+i);

        }

        #endregion

				#region 2170口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2170()
        {
           try
           {
              udpclient2170.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024*1024*2);
               udpclient2170.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024*1024*2);
               if (udpclient2170.Client.SendBufferSize < 1024 * 512)
                {
                     Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
                Console.WriteLine($"默认发送缓冲区: {udpclient2170.Client.SendBufferSize} 字节");
                Console.WriteLine($"默认接收缓冲区: {udpclient2170.Client.ReceiveBufferSize} 字节");
           }
           catch (Exception ex)
             {
                  Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
				lock (objlock2170)
				{
                    //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                    byte[] bytes = udpclient2170.Receive(ref ipendpoint2170);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2170 == 0)
                    {
						play2170++;
                        Thread t2170 = new Thread(PlayWav2170);
                        t2170.IsBackground = true;
                        t2170.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2170", bytes);

                    FXO o = list.First(a => a.LoginName == "2170");
                    //Console.WriteLine("2170：接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2170.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2170 是2170这个口放音使用的音频文件的Rpk包长度
                    if (Rpk2170.Count > (play2170 + 500))
                    {
                        Console.WriteLine("2170：10秒Rpk包  " + DateTime.Now);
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

                        Rpk2170 = Rpk2170.OrderBy(a => a.Timestamp).Skip(play2170 + 50).ToList();

                        SaveFile("2170", o.TEL, "hw2169z2172", 77, Rpk2170);

                        //清除接收的音频数据
                        Rpk2170.Clear();

                        Console.WriteLine("2170：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

                        #endregion
                    }
					}
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2170口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2170()
        {
            //2170开始播放
            play2170++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("hw2169z21722.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2170 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("2170开始放音  " + DateTime.Now+"p:"+p);
            // 设置Socket发送缓冲区大小
          
            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                 {
                         //udpclient2170.Connect(ipendpoint2170);
                         udpclient2170.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2170);

                        
                }catch (SocketException sex)
                {
                     // 如果是缓冲区满的错误，等待一段时间再重试
                     if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                     {
                          Console.WriteLine($"2170口缓冲区已满，等待后重试 ");
                         // new LogDAL().AddLog("2170口缓冲区已满，等待后重试 ", "错误日志");
                          Thread.Sleep(100); // 等待时间逐渐增加
                     }
                     else
                     {
                          // 其他Socket错误，直接跳出重试循环
                          Console.WriteLine($"2170口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                          //new LogDAL().AddLog($"2170口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}","错误日志");
                          break;
                      }
                 }
                 catch (Exception ex)
                {
                     Console.WriteLine($"2170口发送异常: {ex.Message}，跳过包 {i}");
                     //new LogDAL().AddLog($"2170口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                 }
                  Thread.Sleep(19);
                         i++;
            }
             Console.WriteLine("2170放音完成 " + DateTime.Now+"i:"+i);

        }

        #endregion

				#region 2171口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2171()
        {
           try
           {
              udpclient2171.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024*1024*2);
               udpclient2171.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024*1024*2);
               if (udpclient2171.Client.SendBufferSize < 1024 * 512)
                {
                     Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
                Console.WriteLine($"默认发送缓冲区: {udpclient2171.Client.SendBufferSize} 字节");
                Console.WriteLine($"默认接收缓冲区: {udpclient2171.Client.ReceiveBufferSize} 字节");
           }
           catch (Exception ex)
             {
                  Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
				lock (objlock2171)
				{
                    //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                    byte[] bytes = udpclient2171.Receive(ref ipendpoint2171);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2171 == 0)
                    {
						play2171++;
                        Thread t2171 = new Thread(PlayWav2171);
                        t2171.IsBackground = true;
                        t2171.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2171", bytes);

                    FXO o = list.First(a => a.LoginName == "2171");
                    //Console.WriteLine("2171：接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2171.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2171 是2171这个口放音使用的音频文件的Rpk包长度
                    if (Rpk2171.Count > (play2171 + 500))
                    {
                        Console.WriteLine("2171：10秒Rpk包  " + DateTime.Now);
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

                        Rpk2171 = Rpk2171.OrderBy(a => a.Timestamp).Skip(play2171 + 50).ToList();

                        SaveFile("2171", o.TEL, "hw2169z2172", 77, Rpk2171);

                        //清除接收的音频数据
                        Rpk2171.Clear();

                        Console.WriteLine("2171：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

                        #endregion
                    }
					}
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2171口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2171()
        {
            //2171开始播放
            play2171++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("hw2169z21723.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2171 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("2171开始放音  " + DateTime.Now+"p:"+p);
            // 设置Socket发送缓冲区大小
          
            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                 {
                         //udpclient2171.Connect(ipendpoint2171);
                         udpclient2171.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2171);

                        
                }catch (SocketException sex)
                {
                     // 如果是缓冲区满的错误，等待一段时间再重试
                     if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                     {
                          Console.WriteLine($"2171口缓冲区已满，等待后重试 ");
                         // new LogDAL().AddLog("2171口缓冲区已满，等待后重试 ", "错误日志");
                          Thread.Sleep(100); // 等待时间逐渐增加
                     }
                     else
                     {
                          // 其他Socket错误，直接跳出重试循环
                          Console.WriteLine($"2171口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                          //new LogDAL().AddLog($"2171口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}","错误日志");
                          break;
                      }
                 }
                 catch (Exception ex)
                {
                     Console.WriteLine($"2171口发送异常: {ex.Message}，跳过包 {i}");
                     //new LogDAL().AddLog($"2171口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                 }
                  Thread.Sleep(19);
                         i++;
            }
             Console.WriteLine("2171放音完成 " + DateTime.Now+"i:"+i);

        }

        #endregion

				#region 2172口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2172()
        {
           try
           {
              udpclient2172.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024*1024*2);
               udpclient2172.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024*1024*2);
               if (udpclient2172.Client.SendBufferSize < 1024 * 512)
                {
                     Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
                Console.WriteLine($"默认发送缓冲区: {udpclient2172.Client.SendBufferSize} 字节");
                Console.WriteLine($"默认接收缓冲区: {udpclient2172.Client.ReceiveBufferSize} 字节");
           }
           catch (Exception ex)
             {
                  Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
				lock (objlock2172)
				{
                    //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                    byte[] bytes = udpclient2172.Receive(ref ipendpoint2172);//停在这里等数据

                    //程序接收到IP盒子发来的语音信息，开始执行放音工作
                    if (play2172 == 0)
                    {
						play2172++;
                        Thread t2172 = new Thread(PlayWav2172);
                        t2172.IsBackground = true;
                        t2172.Start();
                    }

                    //将收到的音频数据存入集合中
                    Parse("2172", bytes);

                    FXO o = list.First(a => a.LoginName == "2172");
                    //Console.WriteLine("2172：接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2172.Count);
                    //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                    //play2172 是2172这个口放音使用的音频文件的Rpk包长度
                    if (Rpk2172.Count > (play2172 + 500))
                    {
                        Console.WriteLine("2172：10秒Rpk包  " + DateTime.Now);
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

                        Rpk2172 = Rpk2172.OrderBy(a => a.Timestamp).Skip(play2172 + 50).ToList();

                        SaveFile("2172", o.TEL, "hw2169z2172", 77, Rpk2172);

                        //清除接收的音频数据
                        Rpk2172.Clear();

                        Console.WriteLine("2172：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

                        #endregion
                    }
					}
                }
                catch (Exception e)
                {
                }


            }
        }

        /// <summary>
        ///  2172口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2172()
        {
            //2172开始播放
            play2172++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("hw2169z21724.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2172 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("2172开始放音  " + DateTime.Now+"p:"+p);
            // 设置Socket发送缓冲区大小
          
            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                 {
                         //udpclient2172.Connect(ipendpoint2172);
                         udpclient2172.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2172);

                        
                }catch (SocketException sex)
                {
                     // 如果是缓冲区满的错误，等待一段时间再重试
                     if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                     {
                          Console.WriteLine($"2172口缓冲区已满，等待后重试 ");
                         // new LogDAL().AddLog("2172口缓冲区已满，等待后重试 ", "错误日志");
                          Thread.Sleep(100); // 等待时间逐渐增加
                     }
                     else
                     {
                          // 其他Socket错误，直接跳出重试循环
                          Console.WriteLine($"2172口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                          //new LogDAL().AddLog($"2172口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}","错误日志");
                          break;
                      }
                 }
                 catch (Exception ex)
                {
                     Console.WriteLine($"2172口发送异常: {ex.Message}，跳过包 {i}");
                     //new LogDAL().AddLog($"2172口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                 }
                  Thread.Sleep(19);
                         i++;
            }
             Console.WriteLine("2172放音完成 " + DateTime.Now+"i:"+i);

        }

        #endregion

		




        /// <summary>
        /// UDP接收音频流转换成RTP格式
        /// </summary>
        /// <param name="LoginName"></param>
        /// <param name="Data"></param>
        private void Parse(string LoginName, byte[] Data)
        {
            using (Stream stream = new MemoryStream(Data))
            {

                var flags = stream.ReadByte();

                byte Version = (byte)(flags >> 6);
                bool Padding = Convert.ToBoolean((flags >> 5) & 0x1);
                bool Extension = Convert.ToBoolean((flags >> 4) & 0x1);
                byte NumberOfCCs = (byte)(flags & 0x1111);

                //Assert.That(Version == 2, () => new InvalidDataException("RTP Packet version must be 2."));
                //Assert.That(Extension == false, () => new InvalidDataException("RTP Header extensions are not supported"));

                flags = stream.ReadByte();

                bool Marker = Convert.ToBoolean((flags >> 7) & 0x1);
                byte PayloadType = (byte)(flags & 0x7F);


                ushort SequenceNumber = (ushort)((ReadUInt16(stream) + 36000) % (ushort.MaxValue + 1));
                uint Timestamp = ReadUInt32(stream);
                uint SyncSourceId = ReadUInt32(stream);

                List<uint> _contributingSourceIds = new List<uint>();
                for (var i = 0; i < NumberOfCCs; i++)
                    _contributingSourceIds.Add(ReadUInt32(stream));

                int PayloadStartPosition = (int)stream.Position;
                int PayloadLength = (int)(Data.Count() - stream.Position);

                //list.First(a => a.LoginName == LoginName).Rpk.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                switch (LoginName)
                {
					                    case "2005":
                        Rpk2005.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                        break;
					                    case "2006":
                        Rpk2006.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                        break;
					                    case "2007":
                        Rpk2007.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                        break;
					                    case "2008":
                        Rpk2008.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                        break;
					                    case "2009":
                        Rpk2009.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                        break;
					                    case "2010":
                        Rpk2010.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                        break;
					                    case "2011":
                        Rpk2011.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                        break;
					                    case "2012":
                        Rpk2012.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                        break;
					                    case "2013":
                        Rpk2013.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                        break;
					                    case "2014":
                        Rpk2014.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                        break;
					                    case "2015":
                        Rpk2015.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                        break;
					                    case "2016":
                        Rpk2016.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                        break;
					                    case "2017":
                        Rpk2017.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                        break;
					                    case "2018":
                        Rpk2018.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                        break;
					                    case "2019":
                        Rpk2019.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                        break;
					                    case "2020":
                        Rpk2020.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                        break;
					                    case "2033":
                        Rpk2033.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                        break;
					                    case "2034":
                        Rpk2034.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                        break;
					                    case "2035":
                        Rpk2035.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                        break;
					                    case "2036":
                        Rpk2036.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                        break;
					                    case "2041":
                        Rpk2041.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                        break;
					                    case "2042":
                        Rpk2042.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                        break;
					                    case "2043":
                        Rpk2043.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                        break;
					                    case "2044":
                        Rpk2044.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                        break;
					                    case "2073":
                        Rpk2073.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                        break;
					                    case "2074":
                        Rpk2074.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                        break;
					                    case "2075":
                        Rpk2075.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                        break;
					                    case "2076":
                        Rpk2076.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                        break;
					                    case "2085":
                        Rpk2085.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                        break;
					                    case "2086":
                        Rpk2086.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                        break;
					                    case "2087":
                        Rpk2087.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                        break;
					                    case "2088":
                        Rpk2088.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                        break;
					                    case "2109":
                        Rpk2109.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                        break;
					                    case "2110":
                        Rpk2110.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                        break;
					                    case "2111":
                        Rpk2111.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                        break;
					                    case "2112":
                        Rpk2112.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                        break;
					                    case "2145":
                        Rpk2145.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                        break;
					                    case "2146":
                        Rpk2146.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                        break;
					                    case "2147":
                        Rpk2147.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                        break;
					                    case "2148":
                        Rpk2148.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                        break;
					                    case "2149":
                        Rpk2149.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                        break;
					                    case "2150":
                        Rpk2150.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                        break;
					                    case "2151":
                        Rpk2151.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                        break;
					                    case "2152":
                        Rpk2152.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                        break;
					                    case "2157":
                        Rpk2157.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                        break;
					                    case "2158":
                        Rpk2158.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                        break;
					                    case "2159":
                        Rpk2159.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                        break;
					                    case "2160":
                        Rpk2160.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                        break;
					                    case "2169":
                        Rpk2169.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                        break;
					                    case "2170":
                        Rpk2170.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                        break;
					                    case "2171":
                        Rpk2171.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                        break;
					                    case "2172":
                        Rpk2172.Add(new RtpPacket { _contributingSourceIds = _contributingSourceIds, Extension = Extension, Marker = Marker, NumberOfCCs = NumberOfCCs, Padding = Padding, PayloadLength = PayloadLength, PayloadStartPosition = PayloadStartPosition, PayloadType = PayloadType, SequenceNumber = SequenceNumber, SyncSourceId = SyncSourceId, Timestamp = Timestamp, Version = Version, data = Data });
                        break;
					                    
                }


            }
        }

		public Form1()
        {

            Task task = new Task(() =>
            {
                timer1_Tick(null,null);
            });
            //启动任务,并安排到当前任务队列线程中执行任务(System.Threading.Tasks.TaskScheduler)
            task.Start();
			
			 Task task1 = new Task(() =>
            {
                timer2_Tick(null,null);
            });
            //启动任务,并安排到当前任务队列线程中执行任务(System.Threading.Tasks.TaskScheduler)
            task1.Start();

			            list.Add(new FXO { LoginName = "2005", localrtpPort = 20000 });
			            list.Add(new FXO { LoginName = "2006", localrtpPort = 20001 });
			            list.Add(new FXO { LoginName = "2007", localrtpPort = 20002 });
			            list.Add(new FXO { LoginName = "2008", localrtpPort = 20003 });
			            list.Add(new FXO { LoginName = "2009", localrtpPort = 20004 });
			            list.Add(new FXO { LoginName = "2010", localrtpPort = 20005 });
			            list.Add(new FXO { LoginName = "2011", localrtpPort = 20006 });
			            list.Add(new FXO { LoginName = "2012", localrtpPort = 20007 });
			            list.Add(new FXO { LoginName = "2013", localrtpPort = 20008 });
			            list.Add(new FXO { LoginName = "2014", localrtpPort = 20009 });
			            list.Add(new FXO { LoginName = "2015", localrtpPort = 20010 });
			            list.Add(new FXO { LoginName = "2016", localrtpPort = 20011 });
			            list.Add(new FXO { LoginName = "2017", localrtpPort = 20012 });
			            list.Add(new FXO { LoginName = "2018", localrtpPort = 20013 });
			            list.Add(new FXO { LoginName = "2019", localrtpPort = 20014 });
			            list.Add(new FXO { LoginName = "2020", localrtpPort = 20015 });
			            list.Add(new FXO { LoginName = "2033", localrtpPort = 20016 });
			            list.Add(new FXO { LoginName = "2034", localrtpPort = 20017 });
			            list.Add(new FXO { LoginName = "2035", localrtpPort = 20018 });
			            list.Add(new FXO { LoginName = "2036", localrtpPort = 20019 });
			            list.Add(new FXO { LoginName = "2041", localrtpPort = 20020 });
			            list.Add(new FXO { LoginName = "2042", localrtpPort = 20021 });
			            list.Add(new FXO { LoginName = "2043", localrtpPort = 20022 });
			            list.Add(new FXO { LoginName = "2044", localrtpPort = 20023 });
			            list.Add(new FXO { LoginName = "2073", localrtpPort = 20024 });
			            list.Add(new FXO { LoginName = "2074", localrtpPort = 20025 });
			            list.Add(new FXO { LoginName = "2075", localrtpPort = 20026 });
			            list.Add(new FXO { LoginName = "2076", localrtpPort = 20027 });
			            list.Add(new FXO { LoginName = "2085", localrtpPort = 20028 });
			            list.Add(new FXO { LoginName = "2086", localrtpPort = 20029 });
			            list.Add(new FXO { LoginName = "2087", localrtpPort = 20030 });
			            list.Add(new FXO { LoginName = "2088", localrtpPort = 20031 });
			            list.Add(new FXO { LoginName = "2109", localrtpPort = 20032 });
			            list.Add(new FXO { LoginName = "2110", localrtpPort = 20033 });
			            list.Add(new FXO { LoginName = "2111", localrtpPort = 20034 });
			            list.Add(new FXO { LoginName = "2112", localrtpPort = 20035 });
			            list.Add(new FXO { LoginName = "2145", localrtpPort = 20036 });
			            list.Add(new FXO { LoginName = "2146", localrtpPort = 20037 });
			            list.Add(new FXO { LoginName = "2147", localrtpPort = 20038 });
			            list.Add(new FXO { LoginName = "2148", localrtpPort = 20039 });
			            list.Add(new FXO { LoginName = "2149", localrtpPort = 20040 });
			            list.Add(new FXO { LoginName = "2150", localrtpPort = 20041 });
			            list.Add(new FXO { LoginName = "2151", localrtpPort = 20042 });
			            list.Add(new FXO { LoginName = "2152", localrtpPort = 20043 });
			            list.Add(new FXO { LoginName = "2157", localrtpPort = 20044 });
			            list.Add(new FXO { LoginName = "2158", localrtpPort = 20045 });
			            list.Add(new FXO { LoginName = "2159", localrtpPort = 20046 });
			            list.Add(new FXO { LoginName = "2160", localrtpPort = 20047 });
			            list.Add(new FXO { LoginName = "2169", localrtpPort = 20048 });
			            list.Add(new FXO { LoginName = "2170", localrtpPort = 20049 });
			            list.Add(new FXO { LoginName = "2171", localrtpPort = 20050 });
			            list.Add(new FXO { LoginName = "2172", localrtpPort = 20051 });
			
            Thread checkSendThread = new Thread(new ThreadStart(udp8888));
            checkSendThread.Start();

						Thread checkSendThread2005 = new Thread(udpRTP2005);
            checkSendThread2005.Start();
						Thread checkSendThread2006 = new Thread(udpRTP2006);
            checkSendThread2006.Start();
						Thread checkSendThread2007 = new Thread(udpRTP2007);
            checkSendThread2007.Start();
						Thread checkSendThread2008 = new Thread(udpRTP2008);
            checkSendThread2008.Start();
						Thread checkSendThread2009 = new Thread(udpRTP2009);
            checkSendThread2009.Start();
						Thread checkSendThread2010 = new Thread(udpRTP2010);
            checkSendThread2010.Start();
						Thread checkSendThread2011 = new Thread(udpRTP2011);
            checkSendThread2011.Start();
						Thread checkSendThread2012 = new Thread(udpRTP2012);
            checkSendThread2012.Start();
						Thread checkSendThread2013 = new Thread(udpRTP2013);
            checkSendThread2013.Start();
						Thread checkSendThread2014 = new Thread(udpRTP2014);
            checkSendThread2014.Start();
						Thread checkSendThread2015 = new Thread(udpRTP2015);
            checkSendThread2015.Start();
						Thread checkSendThread2016 = new Thread(udpRTP2016);
            checkSendThread2016.Start();
						Thread checkSendThread2017 = new Thread(udpRTP2017);
            checkSendThread2017.Start();
						Thread checkSendThread2018 = new Thread(udpRTP2018);
            checkSendThread2018.Start();
						Thread checkSendThread2019 = new Thread(udpRTP2019);
            checkSendThread2019.Start();
						Thread checkSendThread2020 = new Thread(udpRTP2020);
            checkSendThread2020.Start();
						Thread checkSendThread2033 = new Thread(udpRTP2033);
            checkSendThread2033.Start();
						Thread checkSendThread2034 = new Thread(udpRTP2034);
            checkSendThread2034.Start();
						Thread checkSendThread2035 = new Thread(udpRTP2035);
            checkSendThread2035.Start();
						Thread checkSendThread2036 = new Thread(udpRTP2036);
            checkSendThread2036.Start();
						Thread checkSendThread2041 = new Thread(udpRTP2041);
            checkSendThread2041.Start();
						Thread checkSendThread2042 = new Thread(udpRTP2042);
            checkSendThread2042.Start();
						Thread checkSendThread2043 = new Thread(udpRTP2043);
            checkSendThread2043.Start();
						Thread checkSendThread2044 = new Thread(udpRTP2044);
            checkSendThread2044.Start();
						Thread checkSendThread2073 = new Thread(udpRTP2073);
            checkSendThread2073.Start();
						Thread checkSendThread2074 = new Thread(udpRTP2074);
            checkSendThread2074.Start();
						Thread checkSendThread2075 = new Thread(udpRTP2075);
            checkSendThread2075.Start();
						Thread checkSendThread2076 = new Thread(udpRTP2076);
            checkSendThread2076.Start();
						Thread checkSendThread2085 = new Thread(udpRTP2085);
            checkSendThread2085.Start();
						Thread checkSendThread2086 = new Thread(udpRTP2086);
            checkSendThread2086.Start();
						Thread checkSendThread2087 = new Thread(udpRTP2087);
            checkSendThread2087.Start();
						Thread checkSendThread2088 = new Thread(udpRTP2088);
            checkSendThread2088.Start();
						Thread checkSendThread2109 = new Thread(udpRTP2109);
            checkSendThread2109.Start();
						Thread checkSendThread2110 = new Thread(udpRTP2110);
            checkSendThread2110.Start();
						Thread checkSendThread2111 = new Thread(udpRTP2111);
            checkSendThread2111.Start();
						Thread checkSendThread2112 = new Thread(udpRTP2112);
            checkSendThread2112.Start();
						Thread checkSendThread2145 = new Thread(udpRTP2145);
            checkSendThread2145.Start();
						Thread checkSendThread2146 = new Thread(udpRTP2146);
            checkSendThread2146.Start();
						Thread checkSendThread2147 = new Thread(udpRTP2147);
            checkSendThread2147.Start();
						Thread checkSendThread2148 = new Thread(udpRTP2148);
            checkSendThread2148.Start();
						Thread checkSendThread2149 = new Thread(udpRTP2149);
            checkSendThread2149.Start();
						Thread checkSendThread2150 = new Thread(udpRTP2150);
            checkSendThread2150.Start();
						Thread checkSendThread2151 = new Thread(udpRTP2151);
            checkSendThread2151.Start();
						Thread checkSendThread2152 = new Thread(udpRTP2152);
            checkSendThread2152.Start();
						Thread checkSendThread2157 = new Thread(udpRTP2157);
            checkSendThread2157.Start();
						Thread checkSendThread2158 = new Thread(udpRTP2158);
            checkSendThread2158.Start();
						Thread checkSendThread2159 = new Thread(udpRTP2159);
            checkSendThread2159.Start();
						Thread checkSendThread2160 = new Thread(udpRTP2160);
            checkSendThread2160.Start();
						Thread checkSendThread2169 = new Thread(udpRTP2169);
            checkSendThread2169.Start();
						Thread checkSendThread2170 = new Thread(udpRTP2170);
            checkSendThread2170.Start();
						Thread checkSendThread2171 = new Thread(udpRTP2171);
            checkSendThread2171.Start();
						Thread checkSendThread2172 = new Thread(udpRTP2172);
            checkSendThread2172.Start();
			            
        }

        /// <summary>
        /// 8888 接收SIP消息
        /// </summary>
        public void udp8888()
        {
            while (true)
            {
                try
                {
                    Object thisLock = new Object();
                    lock (thisLock)
                    {

                        IPEndPoint ipendpoint = null;
                        byte[] bytes = udpclient.Receive(ref ipendpoint); //停在这等待数据
                        string str = Encoding.UTF8.GetString(bytes, 0, bytes.Length);

                        //接收到注册
                        if (str.IndexOf("REGISTER") == 0)
                        {
                            string[] i = str.Split("\r\n".ToCharArray());
                            // 16行 "Contact: <sip:2005@192.168.8.130:5062>"
                            //数据格式正确
                            if (i.Length > 16 && i[16].IndexOf("Contact") == 0)
                            {
                                string num = Regex.Replace(i[16], @"[a-zA-Z<>]", "");

                                string[] num1 = num.Split('@');
                                //获取登录的帐号
                                string loginName = Regex.Replace(num1[0], @"[:]", "").Trim();

                                //Console.WriteLine( loginName + "：发送过来注册信息" + i[16] + "  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");


                                //Console.WriteLine( ipendpoint + "\r\n");

                                //sip ip
                                string endip = num1[1].Split(':')[0].Trim();
                                //sip port
                                int endport = Int32.Parse(num1[1].Split(':')[1].Substring(0,4));

                                if (list.Select(a => a.LoginName == loginName).Count() > 0)
                                {
                                     // FXO f = list.First(a => a.LoginName == loginName);
                                     FXO f = list.FirstOrDefault(a => a.LoginName == loginName);
                                     if (f == null)
                                     {
                                         Console.WriteLine($"loginName={loginName}不在列表中（可能已被移除），跳过注册处理");
                                         continue;
                                      }
                                    f.updateTime = DateTime.Now;
                                    f.IP = ipendpoint.Address.ToString();
                                    f.sipPort = ipendpoint.Port;
                                }
                                else
                                {
                                    continue;
                                }

                                string msg =
                                    "SIP/2.0 200 OK\r\n" +
                                    "Via: SIP/2.0/UDP " + endip + ":" + endport + ";" + i[2].Substring(i[2].IndexOf("branch=")).Split(';')[0] + ";received=" + endip + ";rport=" + endport + "\r\n"
                                    + i[6] + "\r\n"
                                    + i[4] + "\r\n"
                                    + i[10] + "\r\n"
                                    + i[8] + "\r\n"
                                    + "Allow: ACK, BYE, CANCEL, INFO, INVITE, MESSAGE, NOTIFY, OPTIONS, REFER, REGISTER, SUBSCRIBE\r\nUser-Agent: LiuzhengSIPServer V1 build 20170401\r\n"
                                    + i[16] + "\r\n"
                                    + i[14] + "\r\n"
                                    + "Content-Length: 0\r\n";


                                //Console.WriteLine( loginName + "：服务器回复注册信息  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");
                                byte[] bytes1 = Encoding.UTF8.GetBytes(msg);
                                IPEndPoint ip = new IPEndPoint(ipendpoint.Address, ipendpoint.Port);
                                udpclient.Send(bytes1, bytes1.Length, ip);
                            }
                        }

                        //接收到来电
                        else if (str.IndexOf("INVITE") == 0)
                        {


                            string[] i = str.Split("\r\n".ToCharArray());
                            // 16行 "Contact: <sip:2005@192.168.8.130:5062>"
                            //数据格式正确
                            if (i.Length > 38 && i[6].IndexOf("From") == 0)
                            {


                                string num = Regex.Replace(i[6], "[a-zA-Z<>:\"]", "");

                                string loginName = Regex.Replace(i[6].Split('<')[0], "[a-zA-Z<>:\"]", "").Trim();

                                string Tel = Regex.Replace(i[6].Split('<')[1].Split('>')[0].Split('@')[0], "[a-zA-Z<>:\"]", "");
                                //string[] num1 = num.Split('@');

                                Console.WriteLine(loginName + "：发送过来振铃信息，来电号码" + Tel + "  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");
                                new LogDAL().AddLog(loginName + "：发送过来振铃信息，来电号码:" + Tel + "\r\n", loginName);
                                //Console.WriteLine( str);


                                string ipaddress = list.First(a => a.LoginName == loginName).IP;
                                int sipPort = list.First(a => a.LoginName == loginName).sipPort;
                                int rtpPort = 0;
                                try
                                {
                                    rtpPort = Int32.Parse(Regex.Replace(i[38].Substring(0, i[38].IndexOf("RTP")), "[a-zA-Z<>:\"=]", ""));

                                    //TAG值
                                    list.First(a => a.LoginName == loginName).TAG = MD5Encrypt(DateTime.Now.ToString()).Substring(0, 8);
                                    //发送声音的端口
                                    list.First(a => a.LoginName == loginName).rtpPort = rtpPort;

                                    //callID
                                    list.First(a => a.LoginName == loginName).CallID = i[8];
                                    //清除上回的音频信息
                                    //  list.First(a => a.LoginName == loginName).Rpk.Clear();

                                    //来电号码
                                    list.First(a => a.LoginName == loginName).TEL = Tel;

                                    //主动挂机需要的数据
                                    list.First(a => a.LoginName == loginName).byeTag = i[6].Split(';')[1];

                                    //branch
                                    list.First(a => a.LoginName == loginName).branch = i[2].Substring(i[2].IndexOf("branch=")).Split(';')[0];



                                }
                                catch (Exception ex)
                                {
                                    new LogDAL().AddLog(loginName + "：异常信息" + ":" + ex.ToString() + "\r\n", loginName + "异常信息");
                                    continue;
                                }

                                if (string.IsNullOrEmpty(list.First(a => a.LoginName == loginName).IP))
                                {
                                    continue;
                                }


                                Console.WriteLine(loginName + "：回复信息" + ipaddress + ":" + sipPort + "  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");
                                new LogDAL().AddLog(loginName + "：回复信息" + ipaddress + ":" + sipPort + "\r\n", loginName);
                                string msg =
                                "SIP/2.0 100 Trying\r\n" +
                                "Via: SIP/2.0/UDP " + ipaddress + ":" + sipPort + ";" + i[2].Substring(i[2].IndexOf("branch=")).Split(';')[0] + ";received=" + ipaddress + ";rport=" + sipPort + "\r\n" +
                                i[6] + "\r\n" +
                                i[4] + "\r\n" +
                                i[10] + "\r\n" +
                                i[8] + "\r\n" +
                                "Allow: ACK, BYE, CANCEL, INFO, INVITE, MESSAGE, NOTIFY, OPTIONS, REFER, REGISTER, SUBSCRIBE\r\n" +
                                "Content-Length: 0\r\n";

                                byte[] bytes1 = Encoding.UTF8.GetBytes(msg);
                                IPEndPoint ip = new IPEndPoint(ipendpoint.Address, ipendpoint.Port);
                                udpclient.Send(bytes1, bytes1.Length, ip);


                                string time = GetTimeStamp();

                                string msg1 = "SIP/2.0 200 OK\r\n" +
                                "Via: SIP/2.0/UDP " + ipaddress + ":" + sipPort + ";" + i[2].Substring(i[2].IndexOf("branch=")).Split(';')[0] + ";received=" + ipaddress + ";rport=" + sipPort + "\r\n" +
                                i[6] + "\r\n" +
                                i[4] + ";tag=" + list.First(a => a.LoginName == loginName).TAG + "\r\n" +
                                 i[10] + "\r\n" +
                                 i[8] + "\r\n" +
                                "Allow: ACK, BYE, CANCEL, INFO, INVITE, MESSAGE, NOTIFY, OPTIONS, REFER, REGISTER, SUBSCRIBE\r\n" +
                                "User-Agent: LiuzhengSIPServer V1 build 20170401\r\n" +
                                "Contact: \"8001\"<sip:8001@" + Serveripp + ">\r\n" +
                                "Content-Type: application/sdp\r\n" +
                                "Content-Length: 194\r\n\r\n" +

                                "v=0\r\n" +
                                "o=- " + time + " " + time + " IN IP4 " + Serverip + "\r\n" +
                                "s=mss\r\n" +
                                "c=IN IP4 " + Serverip + "\r\n" +
                                "t=0 0\r\n" +
                                "m=audio " + list.First(a => a.LoginName == loginName).localrtpPort + " RTP/AVP 8 101\r\n" +
                                    //"a=rtpmap:18 G729/8000\r\n" +
                                    //"a=ptime:20\r\n" +
                                "a=rtpmap:8 PCMA/8000\r\n" +
                                "a=ptime:20\r\n" +
                                "a=sendrecv\r\n";
                                //a=rtpmap:8 PCMA/8000
                                //Console.WriteLine( msg1);
                                byte[] bytes2 = Encoding.UTF8.GetBytes(msg1);
                                udpclient.Send(bytes2, bytes2.Length, ip);

                                //接电话之前先清除上次的费语音
                                //   list.First(a => a.LoginName == loginName).Rpk.Clear();

                                switch (loginName)
                                {
									                                    case "2005":
                                        play2005 = 0;
                                        Rpk2005.Clear();
										isRing2005 = Tel;

                                        break;
									                                    case "2006":
                                        play2006 = 0;
                                        Rpk2006.Clear();
										isRing2006 = Tel;

                                        break;
									                                    case "2007":
                                        play2007 = 0;
                                        Rpk2007.Clear();
										isRing2007 = Tel;

                                        break;
									                                    case "2008":
                                        play2008 = 0;
                                        Rpk2008.Clear();
										isRing2008 = Tel;

                                        break;
									                                    case "2009":
                                        play2009 = 0;
                                        Rpk2009.Clear();
										isRing2009 = Tel;

                                        break;
									                                    case "2010":
                                        play2010 = 0;
                                        Rpk2010.Clear();
										isRing2010 = Tel;

                                        break;
									                                    case "2011":
                                        play2011 = 0;
                                        Rpk2011.Clear();
										isRing2011 = Tel;

                                        break;
									                                    case "2012":
                                        play2012 = 0;
                                        Rpk2012.Clear();
										isRing2012 = Tel;

                                        break;
									                                    case "2013":
                                        play2013 = 0;
                                        Rpk2013.Clear();
										isRing2013 = Tel;

                                        break;
									                                    case "2014":
                                        play2014 = 0;
                                        Rpk2014.Clear();
										isRing2014 = Tel;

                                        break;
									                                    case "2015":
                                        play2015 = 0;
                                        Rpk2015.Clear();
										isRing2015 = Tel;

                                        break;
									                                    case "2016":
                                        play2016 = 0;
                                        Rpk2016.Clear();
										isRing2016 = Tel;

                                        break;
									                                    case "2017":
                                        play2017 = 0;
                                        Rpk2017.Clear();
										isRing2017 = Tel;

                                        break;
									                                    case "2018":
                                        play2018 = 0;
                                        Rpk2018.Clear();
										isRing2018 = Tel;

                                        break;
									                                    case "2019":
                                        play2019 = 0;
                                        Rpk2019.Clear();
										isRing2019 = Tel;

                                        break;
									                                    case "2020":
                                        play2020 = 0;
                                        Rpk2020.Clear();
										isRing2020 = Tel;

                                        break;
									                                    case "2033":
                                        play2033 = 0;
                                        Rpk2033.Clear();
										isRing2033 = Tel;

                                        break;
									                                    case "2034":
                                        play2034 = 0;
                                        Rpk2034.Clear();
										isRing2034 = Tel;

                                        break;
									                                    case "2035":
                                        play2035 = 0;
                                        Rpk2035.Clear();
										isRing2035 = Tel;

                                        break;
									                                    case "2036":
                                        play2036 = 0;
                                        Rpk2036.Clear();
										isRing2036 = Tel;

                                        break;
									                                    case "2041":
                                        play2041 = 0;
                                        Rpk2041.Clear();
										isRing2041 = Tel;

                                        break;
									                                    case "2042":
                                        play2042 = 0;
                                        Rpk2042.Clear();
										isRing2042 = Tel;

                                        break;
									                                    case "2043":
                                        play2043 = 0;
                                        Rpk2043.Clear();
										isRing2043 = Tel;

                                        break;
									                                    case "2044":
                                        play2044 = 0;
                                        Rpk2044.Clear();
										isRing2044 = Tel;

                                        break;
									                                    case "2073":
                                        play2073 = 0;
                                        Rpk2073.Clear();
										isRing2073 = Tel;

                                        break;
									                                    case "2074":
                                        play2074 = 0;
                                        Rpk2074.Clear();
										isRing2074 = Tel;

                                        break;
									                                    case "2075":
                                        play2075 = 0;
                                        Rpk2075.Clear();
										isRing2075 = Tel;

                                        break;
									                                    case "2076":
                                        play2076 = 0;
                                        Rpk2076.Clear();
										isRing2076 = Tel;

                                        break;
									                                    case "2085":
                                        play2085 = 0;
                                        Rpk2085.Clear();
										isRing2085 = Tel;

                                        break;
									                                    case "2086":
                                        play2086 = 0;
                                        Rpk2086.Clear();
										isRing2086 = Tel;

                                        break;
									                                    case "2087":
                                        play2087 = 0;
                                        Rpk2087.Clear();
										isRing2087 = Tel;

                                        break;
									                                    case "2088":
                                        play2088 = 0;
                                        Rpk2088.Clear();
										isRing2088 = Tel;

                                        break;
									                                    case "2109":
                                        play2109 = 0;
                                        Rpk2109.Clear();
										isRing2109 = Tel;

                                        break;
									                                    case "2110":
                                        play2110 = 0;
                                        Rpk2110.Clear();
										isRing2110 = Tel;

                                        break;
									                                    case "2111":
                                        play2111 = 0;
                                        Rpk2111.Clear();
										isRing2111 = Tel;

                                        break;
									                                    case "2112":
                                        play2112 = 0;
                                        Rpk2112.Clear();
										isRing2112 = Tel;

                                        break;
									                                    case "2145":
                                        play2145 = 0;
                                        Rpk2145.Clear();
										isRing2145 = Tel;

                                        break;
									                                    case "2146":
                                        play2146 = 0;
                                        Rpk2146.Clear();
										isRing2146 = Tel;

                                        break;
									                                    case "2147":
                                        play2147 = 0;
                                        Rpk2147.Clear();
										isRing2147 = Tel;

                                        break;
									                                    case "2148":
                                        play2148 = 0;
                                        Rpk2148.Clear();
										isRing2148 = Tel;

                                        break;
									                                    case "2149":
                                        play2149 = 0;
                                        Rpk2149.Clear();
										isRing2149 = Tel;

                                        break;
									                                    case "2150":
                                        play2150 = 0;
                                        Rpk2150.Clear();
										isRing2150 = Tel;

                                        break;
									                                    case "2151":
                                        play2151 = 0;
                                        Rpk2151.Clear();
										isRing2151 = Tel;

                                        break;
									                                    case "2152":
                                        play2152 = 0;
                                        Rpk2152.Clear();
										isRing2152 = Tel;

                                        break;
									                                    case "2157":
                                        play2157 = 0;
                                        Rpk2157.Clear();
										isRing2157 = Tel;

                                        break;
									                                    case "2158":
                                        play2158 = 0;
                                        Rpk2158.Clear();
										isRing2158 = Tel;

                                        break;
									                                    case "2159":
                                        play2159 = 0;
                                        Rpk2159.Clear();
										isRing2159 = Tel;

                                        break;
									                                    case "2160":
                                        play2160 = 0;
                                        Rpk2160.Clear();
										isRing2160 = Tel;

                                        break;
									                                    case "2169":
                                        play2169 = 0;
                                        Rpk2169.Clear();
										isRing2169 = Tel;

                                        break;
									                                    case "2170":
                                        play2170 = 0;
                                        Rpk2170.Clear();
										isRing2170 = Tel;

                                        break;
									                                    case "2171":
                                        play2171 = 0;
                                        Rpk2171.Clear();
										isRing2171 = Tel;

                                        break;
									                                    case "2172":
                                        play2172 = 0;
                                        Rpk2172.Clear();
										isRing2172 = Tel;

                                        break;
									                                }
                            }
                        }

                        //收到挂机消息
                        else if (str.IndexOf("BYE") == 0)
                        {

                            string[] i = str.Split("\r\n".ToCharArray());


                            string loginName = i[6].Split("\"".ToCharArray())[1].Split("\"".ToCharArray())[0];

                            // FXO f = list.First(a => a.LoginName == loginName);
                            FXO f = list.FirstOrDefault(a => a.LoginName == loginName);
                            if (f == null)
                            {
                                Console.WriteLine($"loginName={loginName}不在列表中（可能已被移除），跳过挂机处理");
                                continue;
                            }
                            string msg1 =
                                "SIP/2.0 200 OK\r\n" +
                                i[2] + "\r\n" +
                                i[6] + "\r\n" +
                                i[4] + "\r\n" +
                                i[10] + "\r\n" +
                                i[8] + "\r\n" +
                                "Allow: ACK, BYE, CANCEL, INFO, INVITE, MESSAGE, NOTIFY, OPTIONS, REFER, REGISTER, SUBSCRIBE\r\n" +
                                "User-Agent: LiuzhengSIPServer V1 build 20170401\r\n" +
                                "Contact: \"8001\"<sip:8001@" + Serveripp + ">\r\n" +
                                "Content-Length: 0\r\n";

                            byte[] bytes1 = Encoding.UTF8.GetBytes(msg1);
                            IPEndPoint ip = new IPEndPoint(ipendpoint.Address, ipendpoint.Port);
                            udpclient.Send(bytes1, bytes1.Length, ip);

                            Console.WriteLine( loginName + "：发送过来挂机信息  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");
                            new LogDAL().AddLog(loginName + "：发送过来挂机信息" + "\r\n", loginName);
                            Console.WriteLine( loginName + "：回复信息BYE  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");
                            new LogDAL().AddLog(loginName + "：回复信息BYE  " + "\r\n", loginName);
                            #region 接收序列生成录音文件



                            int SkipCount = 0;
                            //如果没放完就挂了  那么就不记录一次来电
                            switch (loginName)
                            {

								                                case "2005":
                                    if (Rpk2005.Count < play2005 + 50)
                                    {
                                        continue;
                                    }
                                    SkipCount = play2005;
                                    Rpk2005 = Rpk2005.OrderBy(a => a.Timestamp).Skip(SkipCount + 50).ToList();
                                    SaveFile(loginName, f.TEL, "yuxiantongda", 25, Rpk2005);
                                    break;
								                                case "2006":
                                    if (Rpk2006.Count < play2006 + 50)
                                    {
                                        continue;
                                    }
                                    SkipCount = play2006;
                                    Rpk2006 = Rpk2006.OrderBy(a => a.Timestamp).Skip(SkipCount + 50).ToList();
                                    SaveFile(loginName, f.TEL, "yuxiantongda", 25, Rpk2006);
                                    break;
								                                case "2007":
                                    if (Rpk2007.Count < play2007 + 50)
                                    {
                                        continue;
                                    }
                                    SkipCount = play2007;
                                    Rpk2007 = Rpk2007.OrderBy(a => a.Timestamp).Skip(SkipCount + 50).ToList();
                                    SaveFile(loginName, f.TEL, "yuxiantongda", 25, Rpk2007);
                                    break;
								                                case "2008":
                                    if (Rpk2008.Count < play2008 + 50)
                                    {
                                        continue;
                                    }
                                    SkipCount = play2008;
                                    Rpk2008 = Rpk2008.OrderBy(a => a.Timestamp).Skip(SkipCount + 50).ToList();
                                    SaveFile(loginName, f.TEL, "yuxiantongda", 25, Rpk2008);
                                    break;
								                                case "2009":
                                    if (Rpk2009.Count < play2009 + 50)
                                    {
                                        continue;
                                    }
                                    SkipCount = play2009;
                                    Rpk2009 = Rpk2009.OrderBy(a => a.Timestamp).Skip(SkipCount + 50).ToList();
                                    SaveFile(loginName, f.TEL, "ningyang", 69, Rpk2009);
                                    break;
								                                case "2010":
                                    if (Rpk2010.Count < play2010 + 50)
                                    {
                                        continue;
                                    }
                                    SkipCount = play2010;
                                    Rpk2010 = Rpk2010.OrderBy(a => a.Timestamp).Skip(SkipCount + 50).ToList();
                                    SaveFile(loginName, f.TEL, "ningyang", 69, Rpk2010);
                                    break;
								                                case "2011":
                                    if (Rpk2011.Count < play2011 + 50)
                                    {
                                        continue;
                                    }
                                    SkipCount = play2011;
                                    Rpk2011 = Rpk2011.OrderBy(a => a.Timestamp).Skip(SkipCount + 50).ToList();
                                    SaveFile(loginName, f.TEL, "ningyang", 69, Rpk2011);
                                    break;
								                                case "2012":
                                    if (Rpk2012.Count < play2012 + 50)
                                    {
                                        continue;
                                    }
                                    SkipCount = play2012;
                                    Rpk2012 = Rpk2012.OrderBy(a => a.Timestamp).Skip(SkipCount + 50).ToList();
                                    SaveFile(loginName, f.TEL, "ningyang", 69, Rpk2012);
                                    break;
								                                case "2013":
                                    if (Rpk2013.Count < play2013 + 50)
                                    {
                                        continue;
                                    }
                                    SkipCount = play2013;
                                    Rpk2013 = Rpk2013.OrderBy(a => a.Timestamp).Skip(SkipCount + 50).ToList();
                                    SaveFile(loginName, f.TEL, "zhonglian", 54, Rpk2013);
                                    break;
								                                case "2014":
                                    if (Rpk2014.Count < play2014 + 50)
                                    {
                                        continue;
                                    }
                                    SkipCount = play2014;
                                    Rpk2014 = Rpk2014.OrderBy(a => a.Timestamp).Skip(SkipCount + 50).ToList();
                                    SaveFile(loginName, f.TEL, "zhonglian", 54, Rpk2014);
                                    break;
								                                case "2015":
                                    if (Rpk2015.Count < play2015 + 50)
                                    {
                                        continue;
                                    }
                                    SkipCount = play2015;
                                    Rpk2015 = Rpk2015.OrderBy(a => a.Timestamp).Skip(SkipCount + 50).ToList();
                                    SaveFile(loginName, f.TEL, "zhonglian", 54, Rpk2015);
                                    break;
								                                case "2016":
                                    if (Rpk2016.Count < play2016 + 50)
                                    {
                                        continue;
                                    }
                                    SkipCount = play2016;
                                    Rpk2016 = Rpk2016.OrderBy(a => a.Timestamp).Skip(SkipCount + 50).ToList();
                                    SaveFile(loginName, f.TEL, "zhonglian", 54, Rpk2016);
                                    break;
								                                case "2017":
                                    if (Rpk2017.Count < play2017 + 50)
                                    {
                                        continue;
                                    }
                                    SkipCount = play2017;
                                    Rpk2017 = Rpk2017.OrderBy(a => a.Timestamp).Skip(SkipCount + 50).ToList();
                                    SaveFile(loginName, f.TEL, "shuyangwanda", 86, Rpk2017);
                                    break;
								                                case "2018":
                                    if (Rpk2018.Count < play2018 + 50)
                                    {
                                        continue;
                                    }
                                    SkipCount = play2018;
                                    Rpk2018 = Rpk2018.OrderBy(a => a.Timestamp).Skip(SkipCount + 50).ToList();
                                    SaveFile(loginName, f.TEL, "shuyangwanda", 86, Rpk2018);
                                    break;
								                                case "2019":
                                    if (Rpk2019.Count < play2019 + 50)
                                    {
                                        continue;
                                    }
                                    SkipCount = play2019;
                                    Rpk2019 = Rpk2019.OrderBy(a => a.Timestamp).Skip(SkipCount + 50).ToList();
                                    SaveFile(loginName, f.TEL, "shuyangwanda", 86, Rpk2019);
                                    break;
								                                case "2020":
                                    if (Rpk2020.Count < play2020 + 50)
                                    {
                                        continue;
                                    }
                                    SkipCount = play2020;
                                    Rpk2020 = Rpk2020.OrderBy(a => a.Timestamp).Skip(SkipCount + 50).ToList();
                                    SaveFile(loginName, f.TEL, "shuyangwanda", 86, Rpk2020);
                                    break;
								                                case "2033":
                                    if (Rpk2033.Count < play2033 + 50)
                                    {
                                        continue;
                                    }
                                    SkipCount = play2033;
                                    Rpk2033 = Rpk2033.OrderBy(a => a.Timestamp).Skip(SkipCount + 50).ToList();
                                    SaveFile(loginName, f.TEL, "zhanchi", 29, Rpk2033);
                                    break;
								                                case "2034":
                                    if (Rpk2034.Count < play2034 + 50)
                                    {
                                        continue;
                                    }
                                    SkipCount = play2034;
                                    Rpk2034 = Rpk2034.OrderBy(a => a.Timestamp).Skip(SkipCount + 50).ToList();
                                    SaveFile(loginName, f.TEL, "zhanchi", 29, Rpk2034);
                                    break;
								                                case "2035":
                                    if (Rpk2035.Count < play2035 + 50)
                                    {
                                        continue;
                                    }
                                    SkipCount = play2035;
                                    Rpk2035 = Rpk2035.OrderBy(a => a.Timestamp).Skip(SkipCount + 50).ToList();
                                    SaveFile(loginName, f.TEL, "zhanchi", 29, Rpk2035);
                                    break;
								                                case "2036":
                                    if (Rpk2036.Count < play2036 + 50)
                                    {
                                        continue;
                                    }
                                    SkipCount = play2036;
                                    Rpk2036 = Rpk2036.OrderBy(a => a.Timestamp).Skip(SkipCount + 50).ToList();
                                    SaveFile(loginName, f.TEL, "zhanchi", 29, Rpk2036);
                                    break;
								                                case "2041":
                                    if (Rpk2041.Count < play2041 + 50)
                                    {
                                        continue;
                                    }
                                    SkipCount = play2041;
                                    Rpk2041 = Rpk2041.OrderBy(a => a.Timestamp).Skip(SkipCount + 50).ToList();
                                    SaveFile(loginName, f.TEL, "yongnianwanda", 85, Rpk2041);
                                    break;
								                                case "2042":
                                    if (Rpk2042.Count < play2042 + 50)
                                    {
                                        continue;
                                    }
                                    SkipCount = play2042;
                                    Rpk2042 = Rpk2042.OrderBy(a => a.Timestamp).Skip(SkipCount + 50).ToList();
                                    SaveFile(loginName, f.TEL, "yongnianwanda", 85, Rpk2042);
                                    break;
								                                case "2043":
                                    if (Rpk2043.Count < play2043 + 50)
                                    {
                                        continue;
                                    }
                                    SkipCount = play2043;
                                    Rpk2043 = Rpk2043.OrderBy(a => a.Timestamp).Skip(SkipCount + 50).ToList();
                                    SaveFile(loginName, f.TEL, "yongnianwanda", 85, Rpk2043);
                                    break;
								                                case "2044":
                                    if (Rpk2044.Count < play2044 + 50)
                                    {
                                        continue;
                                    }
                                    SkipCount = play2044;
                                    Rpk2044 = Rpk2044.OrderBy(a => a.Timestamp).Skip(SkipCount + 50).ToList();
                                    SaveFile(loginName, f.TEL, "yongnianwanda", 85, Rpk2044);
                                    break;
								                                case "2073":
                                    if (Rpk2073.Count < 200)
                                    {
                                        continue;
                                    }
                                    SkipCount = play2073;
                                    Rpk2073 = Rpk2073.OrderBy(a => a.Timestamp).Skip(180).Take(400).ToList();

                                    SaveFile(loginName, f.TEL, "beian", 43, Rpk2073, 2);

                                    break;

								                                case "2074":
                                    if (Rpk2074.Count < 200)
                                    {
                                        continue;
                                    }
                                    SkipCount = play2074;
                                    Rpk2074 = Rpk2074.OrderBy(a => a.Timestamp).Skip(180).Take(400).ToList();

                                    SaveFile(loginName, f.TEL, "beian", 43, Rpk2074, 2);

                                    break;

								                                case "2075":
                                    if (Rpk2075.Count < 200)
                                    {
                                        continue;
                                    }
                                    SkipCount = play2075;
                                    Rpk2075 = Rpk2075.OrderBy(a => a.Timestamp).Skip(180).Take(400).ToList();

                                    SaveFile(loginName, f.TEL, "beian", 43, Rpk2075, 2);

                                    break;

								                                case "2076":
                                    if (Rpk2076.Count < 200)
                                    {
                                        continue;
                                    }
                                    SkipCount = play2076;
                                    Rpk2076 = Rpk2076.OrderBy(a => a.Timestamp).Skip(180).Take(400).ToList();

                                    SaveFile(loginName, f.TEL, "beian", 43, Rpk2076, 2);

                                    break;

								                                case "2085":
                                    if (Rpk2085.Count < play2085 + 50)
                                    {
                                        continue;
                                    }
                                    SkipCount = play2085;
                                    Rpk2085 = Rpk2085.OrderBy(a => a.Timestamp).Skip(SkipCount + 50).ToList();
                                    SaveFile(loginName, f.TEL, "hw20180703", 49, Rpk2085);
                                    break;
								                                case "2086":
                                    if (Rpk2086.Count < play2086 + 50)
                                    {
                                        continue;
                                    }
                                    SkipCount = play2086;
                                    Rpk2086 = Rpk2086.OrderBy(a => a.Timestamp).Skip(SkipCount + 50).ToList();
                                    SaveFile(loginName, f.TEL, "hw20180703", 49, Rpk2086);
                                    break;
								                                case "2087":
                                    if (Rpk2087.Count < play2087 + 50)
                                    {
                                        continue;
                                    }
                                    SkipCount = play2087;
                                    Rpk2087 = Rpk2087.OrderBy(a => a.Timestamp).Skip(SkipCount + 50).ToList();
                                    SaveFile(loginName, f.TEL, "hw20180703", 49, Rpk2087);
                                    break;
								                                case "2088":
                                    if (Rpk2088.Count < play2088 + 50)
                                    {
                                        continue;
                                    }
                                    SkipCount = play2088;
                                    Rpk2088 = Rpk2088.OrderBy(a => a.Timestamp).Skip(SkipCount + 50).ToList();
                                    SaveFile(loginName, f.TEL, "hw20180703", 49, Rpk2088);
                                    break;
								                                case "2109":
                                    if (Rpk2109.Count < play2109 + 50)
                                    {
                                        continue;
                                    }
                                    SkipCount = play2109;
                                    Rpk2109 = Rpk2109.OrderBy(a => a.Timestamp).Skip(SkipCount + 50).ToList();
                                    SaveFile(loginName, f.TEL, "hw2109z2112", 58, Rpk2109);
                                    break;
								                                case "2110":
                                    if (Rpk2110.Count < play2110 + 50)
                                    {
                                        continue;
                                    }
                                    SkipCount = play2110;
                                    Rpk2110 = Rpk2110.OrderBy(a => a.Timestamp).Skip(SkipCount + 50).ToList();
                                    SaveFile(loginName, f.TEL, "hw2109z2112", 58, Rpk2110);
                                    break;
								                                case "2111":
                                    if (Rpk2111.Count < play2111 + 50)
                                    {
                                        continue;
                                    }
                                    SkipCount = play2111;
                                    Rpk2111 = Rpk2111.OrderBy(a => a.Timestamp).Skip(SkipCount + 50).ToList();
                                    SaveFile(loginName, f.TEL, "hw2109z2112", 58, Rpk2111);
                                    break;
								                                case "2112":
                                    if (Rpk2112.Count < play2112 + 50)
                                    {
                                        continue;
                                    }
                                    SkipCount = play2112;
                                    Rpk2112 = Rpk2112.OrderBy(a => a.Timestamp).Skip(SkipCount + 50).ToList();
                                    SaveFile(loginName, f.TEL, "hw2109z2112", 58, Rpk2112);
                                    break;
								                                case "2145":
                                    if (Rpk2145.Count < 200)
                                    {
                                        continue;
                                    }
                                    SkipCount = play2145;
                                    Rpk2145 = Rpk2145.OrderBy(a => a.Timestamp).Skip(180).Take(250).ToList();

                                    SaveFile(loginName, f.TEL, "gannan", 66, Rpk2145, 2);

                                    break;

								                                case "2146":
                                    if (Rpk2146.Count < 200)
                                    {
                                        continue;
                                    }
                                    SkipCount = play2146;
                                    Rpk2146 = Rpk2146.OrderBy(a => a.Timestamp).Skip(180).Take(250).ToList();

                                    SaveFile(loginName, f.TEL, "gannan", 66, Rpk2146, 2);

                                    break;

								                                case "2147":
                                    if (Rpk2147.Count < 200)
                                    {
                                        continue;
                                    }
                                    SkipCount = play2147;
                                    Rpk2147 = Rpk2147.OrderBy(a => a.Timestamp).Skip(180).Take(250).ToList();

                                    SaveFile(loginName, f.TEL, "gannan", 66, Rpk2147, 2);

                                    break;

								                                case "2148":
                                    if (Rpk2148.Count < 200)
                                    {
                                        continue;
                                    }
                                    SkipCount = play2148;
                                    Rpk2148 = Rpk2148.OrderBy(a => a.Timestamp).Skip(180).Take(250).ToList();

                                    SaveFile(loginName, f.TEL, "gannan", 66, Rpk2148, 2);

                                    break;

								                                case "2149":
                                    if (Rpk2149.Count < 200)
                                    {
                                        continue;
                                    }
                                    SkipCount = play2149;
                                    Rpk2149 = Rpk2149.OrderBy(a => a.Timestamp).Skip(230).Take(250).ToList();

                                    SaveFile(loginName, f.TEL, "gannan", 67, Rpk2149, 2);

                                    break;

								                                case "2150":
                                    if (Rpk2150.Count < 200)
                                    {
                                        continue;
                                    }
                                    SkipCount = play2150;
                                    Rpk2150 = Rpk2150.OrderBy(a => a.Timestamp).Skip(230).Take(250).ToList();

                                    SaveFile(loginName, f.TEL, "gannan", 67, Rpk2150, 2);

                                    break;

								                                case "2151":
                                    if (Rpk2151.Count < 200)
                                    {
                                        continue;
                                    }
                                    SkipCount = play2151;
                                    Rpk2151 = Rpk2151.OrderBy(a => a.Timestamp).Skip(230).Take(250).ToList();

                                    SaveFile(loginName, f.TEL, "gannan", 67, Rpk2151, 2);

                                    break;

								                                case "2152":
                                    if (Rpk2152.Count < 200)
                                    {
                                        continue;
                                    }
                                    SkipCount = play2152;
                                    Rpk2152 = Rpk2152.OrderBy(a => a.Timestamp).Skip(230).Take(250).ToList();

                                    SaveFile(loginName, f.TEL, "gannan", 67, Rpk2152, 2);

                                    break;

								                                case "2157":
                                    if (Rpk2157.Count < play2157 + 50)
                                    {
                                        continue;
                                    }
                                    SkipCount = play2157;
                                    Rpk2157 = Rpk2157.OrderBy(a => a.Timestamp).Skip(SkipCount + 50).ToList();
                                    SaveFile(loginName, f.TEL, "juluxian", 72, Rpk2157);
                                    break;
								                                case "2158":
                                    if (Rpk2158.Count < play2158 + 50)
                                    {
                                        continue;
                                    }
                                    SkipCount = play2158;
                                    Rpk2158 = Rpk2158.OrderBy(a => a.Timestamp).Skip(SkipCount + 50).ToList();
                                    SaveFile(loginName, f.TEL, "juluxian", 72, Rpk2158);
                                    break;
								                                case "2159":
                                    if (Rpk2159.Count < play2159 + 50)
                                    {
                                        continue;
                                    }
                                    SkipCount = play2159;
                                    Rpk2159 = Rpk2159.OrderBy(a => a.Timestamp).Skip(SkipCount + 50).ToList();
                                    SaveFile(loginName, f.TEL, "juluxian", 72, Rpk2159);
                                    break;
								                                case "2160":
                                    if (Rpk2160.Count < play2160 + 50)
                                    {
                                        continue;
                                    }
                                    SkipCount = play2160;
                                    Rpk2160 = Rpk2160.OrderBy(a => a.Timestamp).Skip(SkipCount + 50).ToList();
                                    SaveFile(loginName, f.TEL, "juluxian", 72, Rpk2160);
                                    break;
								                                case "2169":
                                    if (Rpk2169.Count < play2169 + 50)
                                    {
                                        continue;
                                    }
                                    SkipCount = play2169;
                                    Rpk2169 = Rpk2169.OrderBy(a => a.Timestamp).Skip(SkipCount + 50).ToList();
                                    SaveFile(loginName, f.TEL, "hw2169z2172", 77, Rpk2169);
                                    break;
								                                case "2170":
                                    if (Rpk2170.Count < play2170 + 50)
                                    {
                                        continue;
                                    }
                                    SkipCount = play2170;
                                    Rpk2170 = Rpk2170.OrderBy(a => a.Timestamp).Skip(SkipCount + 50).ToList();
                                    SaveFile(loginName, f.TEL, "hw2169z2172", 77, Rpk2170);
                                    break;
								                                case "2171":
                                    if (Rpk2171.Count < play2171 + 50)
                                    {
                                        continue;
                                    }
                                    SkipCount = play2171;
                                    Rpk2171 = Rpk2171.OrderBy(a => a.Timestamp).Skip(SkipCount + 50).ToList();
                                    SaveFile(loginName, f.TEL, "hw2169z2172", 77, Rpk2171);
                                    break;
								                                case "2172":
                                    if (Rpk2172.Count < play2172 + 50)
                                    {
                                        continue;
                                    }
                                    SkipCount = play2172;
                                    Rpk2172 = Rpk2172.OrderBy(a => a.Timestamp).Skip(SkipCount + 50).ToList();
                                    SaveFile(loginName, f.TEL, "hw2169z2172", 77, Rpk2172);
                                    break;
								
                            }



                            #endregion
                        }


                        else
                        {
                            //Console.WriteLine( str + "\r\n");
                        }

                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.ToString());
                }

            }
        }



	}
}



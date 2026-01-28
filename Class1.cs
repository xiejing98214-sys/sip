using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using NAudio.Wave;
using System.Net;
using System.Net.Sockets;

namespace SIP
{
    public partial class Form1
    {



        //加载孙吴县语音到内存中
        static byte[] sunwuxianwav = new byte[0];

        //加载甘南县语音到内存中
        static byte[] gannanwav = new byte[0];

        //加载孙吴县的方法
        public void GetSunwuxianWav()
        {
            if (sunwuxianwav.Length != 0)
            {

            }
            else
            {
                //读取要播放的音频文件
                WaveFileReader Reader = new WaveFileReader("sunwuxian5.wav");

                sunwuxianwav = new byte[Reader.Length];
                //读取音频文件的字节
                Reader.Read(sunwuxianwav, 0, sunwuxianwav.Count());

            }


        }

        //加载甘南县的方法
        public void GetGannanWav()
        {
            if (gannanwav.Length != 0)
            {

            }
            else
            {
                //读取要播放的音频文件
                WaveFileReader Reader = new WaveFileReader("gannan1.wav");

                gannanwav = new byte[Reader.Length];
                //读取音频文件的字节
                Reader.Read(gannanwav, 0, gannanwav.Count());

            }


        }


        #region 2073口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2073()
        {
            try
            {
                udpclient2073.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024 * 1024 * 2);
                udpclient2073.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024 * 1024 * 2);
                if (udpclient2073.Client.SendBufferSize < 1024 * 512)
                {
                    Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
                    lock (objlock2073)
                    {
                        //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                        byte[] bytes = udpclient2073.Receive(ref ipendpoint2073);//停在这里等数据

                        //程序接收到IP盒子发来的语音信息，开始执行放音工作
                        if (play2073 == 0)
                        {
                            play2073++;
                            Thread t2073 = new Thread(PlayWav2073);
                            t2073.IsBackground = true;
                            t2073.Start();
                        }

                        //将收到的音频数据存入集合中
                        Parse("2073", bytes);

                        FXO o = list.First(a => a.LoginName == "2073");
                        //Console.WriteLine("2073：接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2073.Count);
                        //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                        //play2073 是2073这个口放音使用的音频文件的Rpk包长度
                        if (Rpk2073.Count > play2073 + 50)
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

                            Rpk2073 = Rpk2073.OrderBy(a => a.Timestamp).Skip(180).Take(400).ToList();

                            SaveFile("2073", o.TEL, "beian", 43, Rpk2073, 3);

                            //清除接收的音频数据
                            Rpk2073.Clear();

                            Console.WriteLine("2073：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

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
        ///  2073口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2073()
        {
            //2073开始播放
            play2073++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("beian.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2073 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("2073开始放音  " + DateTime.Now+"p:"+p);

            while (i < p)
            {
                try
                {
                    byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                    SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);

                    //udpclient2073.Connect(ipendpoint2073);
                    udpclient2073.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2073);

                }
                catch (SocketException sex)
                {
                    // 如果是缓冲区满的错误，等待一段时间再重试
                    if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                    {
                        Console.WriteLine($"2073口缓冲区已满，等待后重试 ");
                        //new LogDAL().AddLog("2073口缓冲区已满，等待后重试 ", "错误日志");
                        Thread.Sleep(100); // 等待时间逐渐增加
                    }
                    else
                    {
                        // 其他Socket错误，直接跳出重试循环
                        Console.WriteLine($"2073口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                        //new LogDAL().AddLog($"2073口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}", "错误日志");
                        break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"2073口发送异常: {ex.Message}，跳过包 {i}");
                   // new LogDAL().AddLog($"2073口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                }
                Thread.Sleep(19);
                i++;

            }
            Console.WriteLine("2073完成放音  " + DateTime.Now+"i:" + i);

        }

        #endregion

        #region 2074口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2074()
        {
            try
            {
                udpclient2074.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024 * 1024 * 2);
                udpclient2074.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024 * 1024 * 2);
                if (udpclient2074.Client.SendBufferSize < 1024 * 512)
                {
                    Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
                    lock (objlock2074)
                    {
                        //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                        byte[] bytes = udpclient2074.Receive(ref ipendpoint2074);//停在这里等数据

                        //程序接收到IP盒子发来的语音信息，开始执行放音工作
                        if (play2074 == 0)
                        {
                            play2074++;
                            Thread t2074 = new Thread(PlayWav2074);
                            t2074.IsBackground = true;
                            t2074.Start();
                        }

                        //将收到的音频数据存入集合中
                        Parse("2074", bytes);

                        FXO o = list.First(a => a.LoginName == "2074");
                        //Console.WriteLine("2074:接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2074.Count);
                        //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                        //play2074 是2074这个口放音使用的音频文件的Rpk包长度
                        if (Rpk2074.Count > play2074 + 50)
                        {
                            Console.WriteLine("2074:10秒Rpk包  " + DateTime.Now);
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

                            Rpk2074 = Rpk2074.OrderBy(a => a.Timestamp).Skip(180).Take(400).ToList();

                            SaveFile("2074", o.TEL, "beian", 43, Rpk2074, 3);

                            //清除接收的音频数据
                            Rpk2074.Clear();

                            Console.WriteLine("2074：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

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
        ///  2074口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2074()
        {
            //2074开始播放
            play2074++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("beian.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2074 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("2074开始放音  " + DateTime.Now + "p:" + p);

            while (i < p)
            {
                try
                {
                    byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                    SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);

                    //udpclient2074.Connect(ipendpoint2074);
                    udpclient2074.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2074);

                }
                catch (SocketException sex)
                {
                    // 如果是缓冲区满的错误，等待一段时间再重试
                    if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                    {
                        Console.WriteLine($"2074口缓冲区已满，等待后重试 ");
                       // new LogDAL().AddLog("2074口缓冲区已满，等待后重试 ", "错误日志");
                        Thread.Sleep(100); // 等待时间逐渐增加
                    }
                    else
                    {
                        // 其他Socket错误，直接跳出重试循环
                        Console.WriteLine($"2074口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                       // new LogDAL().AddLog($"2074口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}", "错误日志");
                        break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"2074口发送异常: {ex.Message}，跳过包 {i}");
                   // new LogDAL().AddLog($"2074口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                }
                Thread.Sleep(19);
                i++;

            }
            Console.WriteLine("2074完成放音  " + DateTime.Now + "i:" + i);

        }

        #endregion

        #region 2075口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2075()
        {
            try
            {
                udpclient2075.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024 * 1024 * 2);
                udpclient2075.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024 * 1024 * 2);
                if (udpclient2075.Client.SendBufferSize < 1024 * 512)
                {
                    Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {

                    lock (objlock2075)
                    {
                        //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                        byte[] bytes = udpclient2075.Receive(ref ipendpoint2075);//停在这里等数据

                        //程序接收到IP盒子发来的语音信息，开始执行放音工作
                        if (play2075 == 0)
                        {
                            play2075++;
                            Thread t2075 = new Thread(PlayWav2075);
                            t2075.IsBackground = true;
                            t2075.Start();
                        }

                        //将收到的音频数据存入集合中
                        Parse("2075", bytes);

                        FXO o = list.First(a => a.LoginName == "2075");
                       // Console.WriteLine("2075:接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2075.Count);
                        //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                        //play2075 是2075这个口放音使用的音频文件的Rpk包长度
                        if (Rpk2075.Count > play2075 + 50)
                        {
                            Console.WriteLine("2075:10秒Rpk包  " + DateTime.Now);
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

                            Rpk2075 = Rpk2075.OrderBy(a => a.Timestamp).Skip(180).Take(400).ToList();

                            SaveFile("2075", o.TEL, "beian", 43, Rpk2075, 3);

                            //清除接收的音频数据
                            Rpk2075.Clear();

                            Console.WriteLine("2075：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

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
        ///  2075口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2075()
        {
            //2075开始播放
            play2075++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("beian.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2075 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("2075开始放音  " + DateTime.Now + "p:" + p);

            while (i < p)
            {
                try
                {
                    byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                    SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);

                    //udpclient2075.Connect(ipendpoint2075);
                    udpclient2075.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2075);
                }
                catch (SocketException sex)
                {
                    // 如果是缓冲区满的错误，等待一段时间再重试
                    if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                    {
                        Console.WriteLine($"2075口缓冲区已满，等待后重试 ");
                       // new LogDAL().AddLog("2075口缓冲区已满，等待后重试 ", "错误日志");
                        Thread.Sleep(100); // 等待时间逐渐增加
                    }
                    else
                    {
                        // 其他Socket错误，直接跳出重试循环
                        Console.WriteLine($"2075口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                       // new LogDAL().AddLog($"2075口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}", "错误日志");
                        break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"2075口发送异常: {ex.Message}，跳过包 {i}");
                    //new LogDAL().AddLog($"2075口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                }
                Thread.Sleep(19);
                i++;
            }
            Console.WriteLine("2075完成放音  " + DateTime.Now + "i:" + i);

        }

        #endregion

        #region 2076口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2076()
        {
            try
            {
                udpclient2076.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024 * 1024 * 2);
                udpclient2076.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024 * 1024 * 2);
                if (udpclient2076.Client.SendBufferSize < 1024 * 512)
                {
                    Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {

                    lock (objlock2076)
                    {
                        //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                        byte[] bytes = udpclient2076.Receive(ref ipendpoint2076);//停在这里等数据

                        //程序接收到IP盒子发来的语音信息，开始执行放音工作
                        if (play2076 == 0)
                        {

                            play2076++;
                            Thread t2076 = new Thread(PlayWav2076);
                            t2076.IsBackground = true;
                            t2076.Start();
                        }

                        //将收到的音频数据存入集合中
                        Parse("2076", bytes);

                        FXO o = list.First(a => a.LoginName == "2076");
                        //Console.WriteLine("2076:接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2076.Count);
                        //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                        //play2076 是2076这个口放音使用的音频文件的Rpk包长度
                        if (Rpk2076.Count > play2076 + 50)
                        {
                            Console.WriteLine("2076:10秒Rpk包  " + DateTime.Now);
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

                            Rpk2076 = Rpk2076.OrderBy(a => a.Timestamp).Skip(180).Take(400).ToList();

                            SaveFile("2076", o.TEL, "beian", 43, Rpk2076, 3);

                            //清除接收的音频数据
                            Rpk2076.Clear();

                            Console.WriteLine("2076：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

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
        ///  2076口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2076()
        {
            //2076开始播放
            play2076++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("beian.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2076 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("2076开始放音  " + DateTime.Now + "p:" + p);

            while (i < p)
            {
                try
                {
                    byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                    SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);

                    //udpclient2076.Connect(ipendpoint2076);
                    udpclient2076.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2076);

                }
                catch (SocketException sex)
                {
                    // 如果是缓冲区满的错误，等待一段时间再重试
                    if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                    {
                        Console.WriteLine($"2076口缓冲区已满，等待后重试 ");
                       // new LogDAL().AddLog("2076口缓冲区已满，等待后重试 ", "错误日志");
                        Thread.Sleep(100); // 等待时间逐渐增加
                    }
                    else
                    {
                        // 其他Socket错误，直接跳出重试循环
                        Console.WriteLine($"2076口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                        //new LogDAL().AddLog($"2076口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}", "错误日志");
                        break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"2076口发送异常: {ex.Message}，跳过包 {i}");
                    //new LogDAL().AddLog($"2076口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                }
                Thread.Sleep(19);
                i++;
            }
            Console.WriteLine("2076完成放音  " + DateTime.Now + "i:" + i);

        }

        #endregion


        #region 2145口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2145()
        {
            try
            {
                udpclient2145.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024 * 1024*2);
                udpclient2145.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024 * 1024 * 2);
                if (udpclient2145.Client.SendBufferSize < 1024 * 512)
                {
                    Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
                    lock (objlock2145)
                    {
                        //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                        byte[] bytes = udpclient2145.Receive(ref ipendpoint2145);//停在这里等数据

                        //程序接收到IP盒子发来的语音信息，开始执行放音工作
                        if (play2145 == 0)
                        {
                            play2145++;
                            Thread t2145 = new Thread(PlayWav2145);
                            t2145.IsBackground = true;
                            t2145.Start();
                        }

                        //将收到的音频数据存入集合中
                        Parse("2145", bytes);

                        FXO o = list.First(a => a.LoginName == "2145");
                       // Console.WriteLine("2145:接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2145.Count);
                        //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                        //play2145 是2145这个口放音使用的音频文件的Rpk包长度
                        if (Rpk2145.Count > play2145 + 50)
                        {
                            Console.WriteLine("2145:10秒Rpk包  " + DateTime.Now);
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

                            Rpk2145 = Rpk2145.OrderBy(a => a.Timestamp).Skip(180).Take(250).ToList();

                            SaveFile("2145", o.TEL, "gannan", 66, Rpk2145, 3);

                            //清除接收的音频数据
                            Rpk2145.Clear();

                            Console.WriteLine("2145：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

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
        ///  2145口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2145()
        {

            GetGannanWav();
            //2145开始播放
            play2145++;

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = gannanwav.Count() % 160 == 0 ? gannanwav.Count() / 160 : (gannanwav.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2145 = p;
            //读取音频文件的字节

            Console.WriteLine("2145开始放音  " + DateTime.Now + "p:" + p);

            while (i < p)
            {
                try
                {
                    byte[] msg = gannanwav.Skip(i * 160).Take(160).ToArray();
                    SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);

                    //udpclient2145.Connect(ipendpoint2145);
                    udpclient2145.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2145);
                }
                catch (SocketException sex)
                {
                    // 如果是缓冲区满的错误，等待一段时间再重试
                    if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                    {
                        Console.WriteLine($"2145口缓冲区已满，等待后重试 ");
                        //new LogDAL().AddLog("2145口缓冲区已满，等待后重试 ", "错误日志");
                        Thread.Sleep(100); // 等待时间逐渐增加
                    }
                    else
                    {
                        // 其他Socket错误，直接跳出重试循环
                        Console.WriteLine($"2145口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                        //new LogDAL().AddLog($"2145口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}", "错误日志");
                        break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"2145口发送异常: {ex.Message}，跳过包 {i}");
                   // new LogDAL().AddLog($"2145口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                }
                Thread.Sleep(19);
                i++;
            }
            Console.WriteLine("2145完成放音  " + DateTime.Now + "i:" + i);
        }

        #endregion

        #region 2146口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2146()
        {
            try
            {
                udpclient2146.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024 * 1024*2);
                udpclient2146.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024 * 1024 * 2);
                if (udpclient2146.Client.SendBufferSize < 1024 * 512)
                {
                    Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
                    lock (objlock2146)
                    {
                        //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                        byte[] bytes = udpclient2146.Receive(ref ipendpoint2146);//停在这里等数据

                        //程序接收到IP盒子发来的语音信息，开始执行放音工作
                        if (play2146 == 0)
                        {
                            play2146++;
                            Thread t2146 = new Thread(PlayWav2146);
                            t2146.IsBackground = true;
                            t2146.Start();
                        }

                        //将收到的音频数据存入集合中
                        Parse("2146", bytes);

                        FXO o = list.First(a => a.LoginName == "2146");
                        //Console.WriteLine("2146:接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2146.Count);
                        //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                        //play2146 是2146这个口放音使用的音频文件的Rpk包长度
                        if (Rpk2146.Count > play2146 + 50)
                        {
                            Console.WriteLine("2146:10秒Rpk包  " + DateTime.Now);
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

                            Rpk2146 = Rpk2146.OrderBy(a => a.Timestamp).Skip(180).Take(250).ToList();

                            SaveFile("2146", o.TEL, "gannan", 66, Rpk2146, 3);

                            //清除接收的音频数据
                            Rpk2146.Clear();

                            Console.WriteLine("2146：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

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
        ///  2146口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2146()
        {
            GetGannanWav();
            //2146开始播放
            play2146++;

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = gannanwav.Count() % 160 == 0 ? gannanwav.Count() / 160 : (gannanwav.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2146 = p;

            Console.WriteLine("2146开始放音  " + DateTime.Now + "p:" + p);

            while (i < p)
            {
                try
                {
                    byte[] msg = gannanwav.Skip(i * 160).Take(160).ToArray();
                    SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);

                    //udpclient2146.Connect(ipendpoint2146);
                    udpclient2146.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2146);

                }
                catch (SocketException sex)
                {
                    // 如果是缓冲区满的错误，等待一段时间再重试
                    if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                    {
                        Console.WriteLine($"2146口缓冲区已满，等待后重试 ");
                       // new LogDAL().AddLog("2146口缓冲区已满，等待后重试 ", "错误日志");
                        Thread.Sleep(100); // 等待时间逐渐增加
                    }
                    else
                    {
                        // 其他Socket错误，直接跳出重试循环
                        Console.WriteLine($"2146口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                       // new LogDAL().AddLog($"2146口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}", "错误日志");
                        break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"2146口发送异常: {ex.Message}，跳过包 {i}");
                   // new LogDAL().AddLog($"2146口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                }
                Thread.Sleep(19);
                i++;
            }
            Console.WriteLine("2146完成放音  " + DateTime.Now + "i:" + i);

        }

        #endregion

        #region 2147口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2147()
        {
            try
            {
                udpclient2147.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024 * 1024*2);
                udpclient2147.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024 * 1024 * 2);
                if (udpclient2147.Client.SendBufferSize < 1024 * 512)
                {
                    Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
                    lock (objlock2147)
                    {
                        //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                        byte[] bytes = udpclient2147.Receive(ref ipendpoint2147);//停在这里等数据

                        //程序接收到IP盒子发来的语音信息，开始执行放音工作
                        if (play2147 == 0)
                        {
                            play2147++;
                            Thread t2147 = new Thread(PlayWav2147);
                            t2147.IsBackground = true;
                            t2147.Start();
                        }

                        //将收到的音频数据存入集合中
                        Parse("2147", bytes);

                        FXO o = list.First(a => a.LoginName == "2147");
                      //  Console.WriteLine("2147:接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2147.Count);
                        //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                        //play2147 是2147这个口放音使用的音频文件的Rpk包长度
                        if (Rpk2147.Count > play2147 + 50)
                        {
                            Console.WriteLine("2147:10秒Rpk包  " + DateTime.Now);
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

                            Rpk2147 = Rpk2147.OrderBy(a => a.Timestamp).Skip(180).Take(250).ToList();

                            SaveFile("2147", o.TEL, "gannan", 66, Rpk2147, 3);

                            //清除接收的音频数据
                            Rpk2147.Clear();

                            Console.WriteLine("2147：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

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
        ///  2147口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2147()
        {
            GetGannanWav();
            //2147开始播放
            play2147++;

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = gannanwav.Count() % 160 == 0 ? gannanwav.Count() / 160 : (gannanwav.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2147 = p;

            Console.WriteLine("2147开始放音  " + DateTime.Now + "p:" + p);

            while (i < p)
            {
                try
                {
                    byte[] msg = gannanwav.Skip(i * 160).Take(160).ToArray();
                    SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);

                    //udpclient2147.Connect(ipendpoint2147);
                    udpclient2147.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2147);
                }
                catch (SocketException sex)
                {
                    // 如果是缓冲区满的错误，等待一段时间再重试
                    if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                    {
                        Console.WriteLine($"2147口缓冲区已满，等待后重试 ");
                        //new LogDAL().AddLog("2147口缓冲区已满，等待后重试 ", "错误日志");
                        Thread.Sleep(100); // 等待时间逐渐增加
                    }
                    else
                    {
                        // 其他Socket错误，直接跳出重试循环
                        Console.WriteLine($"2147口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                     //   new LogDAL().AddLog($"2147口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}", "错误日志");
                        break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"2147口发送异常: {ex.Message}，跳过包 {i}");
                    //new LogDAL().AddLog($"2147口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                }
                Thread.Sleep(19);
                i++;
            }
            Console.WriteLine("2147完成放音  " + DateTime.Now + "i:" + i);

        }

        #endregion

        #region 2148口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2148()
        {
            try
            {
                udpclient2148.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024 * 1024*2);
                udpclient2148.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024 * 1024 * 2);
                if (udpclient2148.Client.SendBufferSize < 1024 * 512)
                {
                    Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {

                    lock (objlock2148)
                    {
                        //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                        byte[] bytes = udpclient2148.Receive(ref ipendpoint2148);//停在这里等数据

                        //程序接收到IP盒子发来的语音信息，开始执行放音工作
                        if (play2148 == 0)
                        {
                            play2148++;
                            Thread t2148 = new Thread(PlayWav2148);
                            t2148.IsBackground = true;
                            t2148.Start();
                        }

                        //将收到的音频数据存入集合中
                        Parse("2148", bytes);

                        FXO o = list.First(a => a.LoginName == "2148");
                      //  Console.WriteLine("2148:接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2148.Count);
                        //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                        //play2148 是2148这个口放音使用的音频文件的Rpk包长度
                        if (Rpk2148.Count > play2148 + 50)
                        {
                            Console.WriteLine("2148:10秒Rpk包  " + DateTime.Now);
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

                            Rpk2148 = Rpk2148.OrderBy(a => a.Timestamp).Skip(180).Take(250).ToList();

                            SaveFile("2148", o.TEL, "gannan", 66, Rpk2148, 3);

                            //清除接收的音频数据
                            Rpk2148.Clear();

                            Console.WriteLine("2148：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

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
        ///  2148口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2148()
        {
            GetGannanWav();
            //2148开始播放
            play2148++;

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = gannanwav.Count() % 160 == 0 ? gannanwav.Count() / 160 : (gannanwav.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2148 = p;

            Console.WriteLine("2148开始放音  " + DateTime.Now + "p:" + p);

            while (i < p)
            {
                byte[] msg = gannanwav.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                {
                    //udpclient2148.Connect(ipendpoint2148);
                    udpclient2148.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2148);
                }
                catch (SocketException sex)
                {
                    // 如果是缓冲区满的错误，等待一段时间再重试
                    if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                    {
                        Console.WriteLine($"2148口缓冲区已满，等待后重试 ");
                        //new LogDAL().AddLog("2148口缓冲区已满，等待后重试 ", "错误日志");
                        Thread.Sleep(100); // 等待时间逐渐增加
                    }
                    else
                    {
                        // 其他Socket错误，直接跳出重试循环
                        Console.WriteLine($"2148口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                       // new LogDAL().AddLog($"2148口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}", "错误日志");
                        break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"2148口发送异常: {ex.Message}，跳过包 {i}");
                  //  new LogDAL().AddLog($"2148口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                }
                Thread.Sleep(19);
                i++;
            }
            Console.WriteLine("2148完成放音  " + DateTime.Now + "i:" + i);
        }

        #endregion


        #region 2149口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2149()
        {
            try
            {
                udpclient2149.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024 * 1024*2);
                udpclient2149.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024 * 1024 * 2);
                if (udpclient2149.Client.SendBufferSize < 1024 * 512)
                {
                    Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
                    lock (objlock2149)
                    {
                        //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                        byte[] bytes = udpclient2149.Receive(ref ipendpoint2149);//停在这里等数据

                        //程序接收到IP盒子发来的语音信息，开始执行放音工作
                        if (play2149 == 0)
                        {
                            play2149++;
                            Thread t2149 = new Thread(PlayWav2149);
                            t2149.IsBackground = true;
                            t2149.Start();
                        }

                        //将收到的音频数据存入集合中
                        Parse("2149", bytes);

                        FXO o = list.First(a => a.LoginName == "2149");
                       // Console.WriteLine("2149:接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2149.Count);
                        //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                        //play2149 是2149这个口放音使用的音频文件的Rpk包长度
                        if (Rpk2149.Count > play2149 + 50)
                        {
                            Console.WriteLine("2149:10秒Rpk包  " + DateTime.Now);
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

                            Rpk2149 = Rpk2149.OrderBy(a => a.Timestamp).Skip(230).Take(250).ToList();

                            SaveFile("2149", o.TEL, "gannan", 67, Rpk2149, 3);

                            //清除接收的音频数据
                            Rpk2149.Clear();

                            Console.WriteLine("2149：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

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
        ///  2149口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2149()
        {
            //2149开始播放
            play2149++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("gannan2zu.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2149 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("2149开始放音  " + DateTime.Now + "p:" + p);

            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                {
                    //udpclient2149.Connect(ipendpoint2149);
                    udpclient2149.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2149);
                }
                catch (SocketException sex)
                {
                    // 如果是缓冲区满的错误，等待一段时间再重试
                    if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                    {
                        Console.WriteLine($"2149口缓冲区已满，等待后重试 ");
                        //new LogDAL().AddLog("2149口缓冲区已满，等待后重试 ", "错误日志");
                        Thread.Sleep(100); // 等待时间逐渐增加
                    }
                    else
                    {
                        // 其他Socket错误，直接跳出重试循环
                        Console.WriteLine($"2149口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                       // new LogDAL().AddLog($"2149口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}", "错误日志");
                        break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"2149口发送异常: {ex.Message}，跳过包 {i}");
                   // new LogDAL().AddLog($"2149口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                }
                Thread.Sleep(19);
                i++;
            }
            Reader.Close();

            Console.WriteLine("2149完成放音  " + DateTime.Now + "i:" + i);


        }

        #endregion

        #region 2150口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2150()
        {
            try
            {
                udpclient2150.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024 * 1024*2);
                udpclient2150.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024 * 1024 * 2);
                if (udpclient2150.Client.SendBufferSize < 1024 * 512)
                {
                    Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
                    lock (objlock2150)
                    {
                        //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                        byte[] bytes = udpclient2150.Receive(ref ipendpoint2150);//停在这里等数据

                        //程序接收到IP盒子发来的语音信息，开始执行放音工作
                        if (play2150 == 0)
                        {
                            play2150++;
                            Thread t2150 = new Thread(PlayWav2150);
                            t2150.IsBackground = true;
                            t2150.Start();
                        }

                        //将收到的音频数据存入集合中
                        Parse("2150", bytes);

                        FXO o = list.First(a => a.LoginName == "2150");
                       // Console.WriteLine("2150:接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2150.Count);
                        //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                        //play2150 是2150这个口放音使用的音频文件的Rpk包长度
                        if (Rpk2150.Count > play2150 + 50)
                        {
                            Console.WriteLine("2150:10秒Rpk包  " + DateTime.Now);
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

                            Rpk2150 = Rpk2150.OrderBy(a => a.Timestamp).Skip(230).Take(250).ToList();

                            SaveFile("2150", o.TEL, "gannan", 67, Rpk2150, 3);

                            //清除接收的音频数据
                            Rpk2150.Clear();

                            Console.WriteLine("2150：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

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
        ///  2150口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2150()
        {
            //2150开始播放
            play2150++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("gannan2zu2.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2150 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("2150开始放音  " + DateTime.Now + "p:" + p);

            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                {
                    //udpclient2150.Connect(ipendpoint2150);
                    udpclient2150.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2150);
                }
                catch (SocketException sex)
                {
                    // 如果是缓冲区满的错误，等待一段时间再重试
                    if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                    {
                        Console.WriteLine($"2150口缓冲区已满，等待后重试 ");
                        //new LogDAL().AddLog("2150口缓冲区已满，等待后重试 ", "错误日志");
                        Thread.Sleep(100); // 等待时间逐渐增加
                    }
                    else
                    {
                        // 其他Socket错误，直接跳出重试循环
                        Console.WriteLine($"2150口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                       // new LogDAL().AddLog($"2150口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}", "错误日志");
                        break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"2150口发送异常: {ex.Message}，跳过包 {i}");
                    //new LogDAL().AddLog($"2150口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                }
                Thread.Sleep(19);
                i++;
            }
            Reader.Close();
            Console.WriteLine("2150完成放音  " + DateTime.Now + "i:" + i);
        }

        #endregion

        #region 2151口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2151()
        {
            try
            {
                udpclient2151.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024 * 1024*2);
                udpclient2151.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024 * 1024 * 2);
                if (udpclient2151.Client.SendBufferSize < 1024 * 512)
                {
                    Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
                    lock (objlock2151)
                    {
                        //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                        byte[] bytes = udpclient2151.Receive(ref ipendpoint2151);//停在这里等数据

                        //程序接收到IP盒子发来的语音信息，开始执行放音工作
                        if (play2151 == 0)
                        {
                            play2151++;
                            Thread t2151 = new Thread(PlayWav2151);
                            t2151.IsBackground = true;
                            t2151.Start();
                        }

                        //将收到的音频数据存入集合中
                        Parse("2151", bytes);

                        FXO o = list.First(a => a.LoginName == "2151");
                       // Console.WriteLine("2151:接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2151.Count);
                        //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                        //play2151 是2151这个口放音使用的音频文件的Rpk包长度
                        if (Rpk2151.Count > play2151 + 50)
                        {
                            Console.WriteLine("2151:10秒Rpk包  " + DateTime.Now);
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

                            Rpk2151 = Rpk2151.OrderBy(a => a.Timestamp).Skip(230).Take(250).ToList();

                            SaveFile("2151", o.TEL, "gannan", 67, Rpk2151, 3);

                            //清除接收的音频数据
                            Rpk2151.Clear();

                            Console.WriteLine("2151：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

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
        ///  2151口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2151()
        {
            //2151开始播放
            play2151++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("gannan2zu3.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2151 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("2151开始放音  " + DateTime.Now + "p:" + p);

            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                {
                    //udpclient2151.Connect(ipendpoint2151);
                    udpclient2151.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2151);
                }
                catch (SocketException sex)
                {
                    // 如果是缓冲区满的错误，等待一段时间再重试
                    if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                    {
                        Console.WriteLine($"2151口缓冲区已满，等待后重试 ");
                       // new LogDAL().AddLog("2151口缓冲区已满，等待后重试 ", "错误日志");
                        Thread.Sleep(100); // 等待时间逐渐增加
                    }
                    else
                    {
                        // 其他Socket错误，直接跳出重试循环
                        Console.WriteLine($"2151口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                      //  new LogDAL().AddLog($"2151口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}", "错误日志");
                        break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"2151口发送异常: {ex.Message}，跳过包 {i}");
                   // new LogDAL().AddLog($"2151口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                }
                Thread.Sleep(19);
                i++;
            }
            Reader.Close();
            Console.WriteLine("2151完成放音  " + DateTime.Now + "i:" + i);
        }

        #endregion

        #region 2152口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2152()
        {
            try
            {
                udpclient2152.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024 * 1024*2);
                udpclient2152.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024 * 1024 * 2);
                if (udpclient2152.Client.SendBufferSize < 1024 * 512)
                {
                    Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {

                    lock (objlock2152)
                    {
                        //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                        byte[] bytes = udpclient2152.Receive(ref ipendpoint2152);//停在这里等数据

                        //程序接收到IP盒子发来的语音信息，开始执行放音工作
                        if (play2152 == 0)
                        {
                            play2152++;
                            Thread t2152 = new Thread(PlayWav2152);
                            t2152.IsBackground = true;
                            t2152.Start();
                        }

                        //将收到的音频数据存入集合中
                        Parse("2152", bytes);

                        FXO o = list.First(a => a.LoginName == "2152");
                       // Console.WriteLine("2152:接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2152.Count);
                        //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                        //play2152 是2152这个口放音使用的音频文件的Rpk包长度
                        if (Rpk2152.Count > play2152 + 50)
                        {
                            Console.WriteLine("2152:10秒Rpk包  " + DateTime.Now);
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

                            Rpk2152 = Rpk2152.OrderBy(a => a.Timestamp).Skip(230).Take(250).ToList();

                            SaveFile("2152", o.TEL, "gannan", 67, Rpk2152, 3);

                            //清除接收的音频数据
                            Rpk2152.Clear();

                            Console.WriteLine("2152：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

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
        ///  2152口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2152()
        {
            //2152开始播放
            play2152++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("gannan2zu4.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2152 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("2152开始放音  " + DateTime.Now + "p:" + p);

            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                {
                    //udpclient2152.Connect(ipendpoint2152);
                    udpclient2152.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2152);
                }
                catch (SocketException sex)
                {
                    // 如果是缓冲区满的错误，等待一段时间再重试
                    if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                    {
                        Console.WriteLine($"2152口缓冲区已满，等待后重试 ");
                       // new LogDAL().AddLog("2152口缓冲区已满，等待后重试 ", "错误日志");
                        Thread.Sleep(100); // 等待时间逐渐增加
                    }
                    else
                    {
                        // 其他Socket错误，直接跳出重试循环
                        Console.WriteLine($"2152口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                       // new LogDAL().AddLog($"2152口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}", "错误日志");
                        break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"2152口发送异常: {ex.Message}，跳过包 {i}");
                   // new LogDAL().AddLog($"2152口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                }
                Thread.Sleep(19);
                i++;
            }
            Reader.Close();
            Console.WriteLine("2152完成放音  " + DateTime.Now + "i:" + i);
        }

        #endregion


        /** 2010-2014口
         * 

        #region 2010-2014口 2101口的挂机和放音操作

        /// <summary>
        /// 2010-2014 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2101()
        {
            try
            {
                udpclient2101.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024 * 1024*2);
                udpclient2101.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024 * 1024 * 2);
                if (udpclient2101.Client.SendBufferSize < 1024 * 512)
                {
                    Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
                    lock (objlock2101)
                    {
                        //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                        byte[] bytes = udpclient2101.Receive(ref ipendpoint2101);//停在这里等数据

                        //程序接收到IP盒子发来的语音信息，开始执行放音工作
                        if (play2101 == 0)
                        {
                            play2101++;
                            Thread t2101 = new Thread(PlayWav2101);
                            t2101.IsBackground = true;
                            t2101.Start();
                        }

                        //将收到的音频数据存入集合中
                        Parse("2101", bytes);

                        FXO o = list.First(a => a.LoginName == "2101");
                        //Console.WriteLine("接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2101.Count);
                        //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                        //play2101 是2101这个口放音使用的音频文件的Rpk包长度
                        if (Rpk2101.Count > play2101 + 50)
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

                            Rpk2101 = Rpk2101.OrderBy(a => a.Timestamp).Skip(370).Take(350).ToList();

                            SaveFile("2101", o.TEL, "hw2101z2104", 55, Rpk2101);

                            //清除接收的音频数据
                            Rpk2101.Clear();

                            Console.WriteLine("2101：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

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
        ///  2101口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2101()
        {
            //2101开始播放
            play2101++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("eleme.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2101 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("2101开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                {
                    //udpclient2101.Connect(ipendpoint2101);
                    udpclient2101.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2101);
                }
                catch (SocketException sex)
                {
                    // 如果是缓冲区满的错误，等待一段时间再重试
                    if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                    {
                        Console.WriteLine($"2101口缓冲区已满，等待后重试 ");
                        //new LogDAL().AddLog("2101口缓冲区已满，等待后重试 ", "错误日志");
                        Thread.Sleep(100); // 等待时间逐渐增加
                    }
                    else
                    {
                        // 其他Socket错误，直接跳出重试循环
                        Console.WriteLine($"2101口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                       // new LogDAL().AddLog($"2101口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}", "错误日志");
                        break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"2101口发送异常: {ex.Message}，跳过包 {i}");
                    //new LogDAL().AddLog($"2101口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                }
                Thread.Sleep(19);
                i++;
            }


        }

        #endregion

        #region 2102口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2102()
        {
            try
            {
                udpclient2102.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024 * 1024*2);
                udpclient2102.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024 * 1024 * 2);
                if (udpclient2102.Client.SendBufferSize < 1024 * 512)
                {
                    Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {

                    lock (objlock2102)
                    {
                        //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                        byte[] bytes = udpclient2102.Receive(ref ipendpoint2102);//停在这里等数据

                        //程序接收到IP盒子发来的语音信息，开始执行放音工作
                        if (play2102 == 0)
                        {

                            play2102++;
                            Thread t2102 = new Thread(PlayWav2102);
                            t2102.IsBackground = true;
                            t2102.Start();
                        }

                        //将收到的音频数据存入集合中
                        Parse("2102", bytes);

                        FXO o = list.First(a => a.LoginName == "2102");
                        //Console.WriteLine("接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2102.Count);
                        //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                        //play2102 是2102这个口放音使用的音频文件的Rpk包长度
                        if (Rpk2102.Count > play2102 + 50)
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

                            Rpk2102 = Rpk2102.OrderBy(a => a.Timestamp).Skip(370).Take(350).ToList();

                            SaveFile("2102", o.TEL, "hw2101z2104", 55, Rpk2102);

                            //清除接收的音频数据
                            Rpk2102.Clear();

                            Console.WriteLine("2102：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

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
        ///  2102口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2102()
        {
            //2102开始播放
            play2102++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("eleme.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2102 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("2102开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                {
                    //udpclient2102.Connect(ipendpoint2102);
                    udpclient2102.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2102);
                }
                catch (SocketException sex)
                {
                    // 如果是缓冲区满的错误，等待一段时间再重试
                    if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                    {
                        Console.WriteLine($"2102口缓冲区已满，等待后重试 ");
                       // new LogDAL().AddLog("2102口缓冲区已满，等待后重试 ", "错误日志");
                        Thread.Sleep(100); // 等待时间逐渐增加
                    }
                    else
                    {
                        // 其他Socket错误，直接跳出重试循环
                        Console.WriteLine($"2102口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                       // new LogDAL().AddLog($"2102口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}", "错误日志");
                        break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"2102口发送异常: {ex.Message}，跳过包 {i}");
                    //new LogDAL().AddLog($"2102口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                }
                Thread.Sleep(19);
                i++;
            }


        }

        #endregion

        #region 2103口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2103()
        {
            try
            {
                udpclient2103.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024 * 1024*2);
                udpclient2103.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024 * 1024 * 2);
                if (udpclient2103.Client.SendBufferSize < 1024 * 512)
                {
                    Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {

                    lock (objlock2103)
                    {
                        //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                        byte[] bytes = udpclient2103.Receive(ref ipendpoint2103);//停在这里等数据

                        //程序接收到IP盒子发来的语音信息，开始执行放音工作
                        if (play2103 == 0)
                        {
                            play2103++;
                            Thread t2103 = new Thread(PlayWav2103);
                            t2103.IsBackground = true;
                            t2103.Start();
                        }

                        //将收到的音频数据存入集合中
                        Parse("2103", bytes);

                        FXO o = list.First(a => a.LoginName == "2103");
                        //Console.WriteLine("接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2103.Count);
                        //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                        //play2103 是2103这个口放音使用的音频文件的Rpk包长度
                        if (Rpk2103.Count > play2103 + 50)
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

                            Rpk2103 = Rpk2103.OrderBy(a => a.Timestamp).Skip(370).Take(350).ToList();

                            SaveFile("2103", o.TEL, "hw2101z2104", 55, Rpk2103);

                            //清除接收的音频数据
                            Rpk2103.Clear();

                            Console.WriteLine("2103：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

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
        ///  2103口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2103()
        {
            //2103开始播放
            play2103++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("eleme.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2103 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("2103开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                {
                    //udpclient2103.Connect(ipendpoint2103);
                    udpclient2103.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2103);
                }
                catch (SocketException sex)
                {
                    // 如果是缓冲区满的错误，等待一段时间再重试
                    if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                    {
                        Console.WriteLine($"2103口缓冲区已满，等待后重试 ");
                        //new LogDAL().AddLog("2103口缓冲区已满，等待后重试 ", "错误日志");
                        Thread.Sleep(100); // 等待时间逐渐增加
                    }
                    else
                    {
                        // 其他Socket错误，直接跳出重试循环
                        Console.WriteLine($"2103口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                       // new LogDAL().AddLog($"2103口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}", "错误日志");
                        break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"2103口发送异常: {ex.Message}，跳过包 {i}");
                   // new LogDAL().AddLog($"2103口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                }
                Thread.Sleep(19);
                i++;
            }


        }

        #endregion

        #region 2104口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2104()
        {
            try
            {
                udpclient2104.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024 * 1024*2);
                udpclient2104.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024 * 1024 * 2);
                if (udpclient2104.Client.SendBufferSize < 1024 * 512)
                {
                    Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {

                    lock (objlock2104)
                    {
                        //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                        byte[] bytes = udpclient2104.Receive(ref ipendpoint2104);//停在这里等数据

                        //程序接收到IP盒子发来的语音信息，开始执行放音工作
                        if (play2104 == 0)
                        {
                            play2104++;
                            Thread t2104 = new Thread(PlayWav2104);
                            t2104.IsBackground = true;
                            t2104.Start();
                        }

                        //将收到的音频数据存入集合中
                        Parse("2104", bytes);

                        FXO o = list.First(a => a.LoginName == "2104");
                        //Console.WriteLine("接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2104.Count);
                        //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                        //play2104 是2104这个口放音使用的音频文件的Rpk包长度
                        if (Rpk2104.Count > play2104 + 50)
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

                            Rpk2104 = Rpk2104.OrderBy(a => a.Timestamp).Skip(370).Take(350).ToList();

                            SaveFile("2104", o.TEL, "hw2101z2104", 55, Rpk2104);

                            //清除接收的音频数据
                            Rpk2104.Clear();

                            Console.WriteLine("2104：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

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
        ///  2104口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2104()
        {
            //2104开始播放
            play2104++;

            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("eleme.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2104 = p;
            //读取音频文件的字节
            Reader.Read(b, 0, b.Count());

            Console.WriteLine("2104开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = b.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                {
                    //udpclient2104.Connect(ipendpoint2104);
                    udpclient2104.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2104);
                }
                catch (SocketException sex)
                {
                    // 如果是缓冲区满的错误，等待一段时间再重试
                    if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                    {
                        Console.WriteLine($"2104口缓冲区已满，等待后重试 ");
                       // new LogDAL().AddLog("2104口缓冲区已满，等待后重试 ", "错误日志");
                        Thread.Sleep(100); // 等待时间逐渐增加
                    }
                    else
                    {
                        // 其他Socket错误，直接跳出重试循环
                        Console.WriteLine($"2104口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                        //new LogDAL().AddLog($"2104口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}", "错误日志");
                        break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"2104口发送异常: {ex.Message}，跳过包 {i}");
                    //new LogDAL().AddLog($"2104口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                }
                Thread.Sleep(19);
                i++;
            }


        }

        #endregion

        **/

        /**   2161-2164

        #region 2161-2164 2161口的挂机和放音操作

        /// <summary>
        /// 2161-2164 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2161()
        {
            try
            {
                udpclient2161.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024 * 1024*2);
                udpclient2161.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024 * 1024 * 2);
                if (udpclient2161.Client.SendBufferSize < 1024 * 512)
                {
                    Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
                    lock (objlock2161)
                    {

                        //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                        byte[] bytes = udpclient2161.Receive(ref ipendpoint2161);//停在这里等数据

                        //程序接收到IP盒子发来的语音信息，开始执行放音工作
                        if (play2161 == 0)
                        {
                            play2161++;
                            Thread t2161 = new Thread(PlayWav2161);
                            t2161.IsBackground = true;
                            t2161.Start();
                        }

                        //将收到的音频数据存入集合中
                        Parse("2161", bytes);

                        FXO o = list.First(a => a.LoginName == "2161");
                        //Console.WriteLine("接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2161.Count);
                        //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                        //play2161 是2161这个口放音使用的音频文件的Rpk包长度
                        if (Rpk2161.Count > play2161 + 50)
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

                            Rpk2161 = Rpk2161.OrderBy(a => a.Timestamp).Skip(180).Take(300).ToList();

                            SaveFile("2161", o.TEL, "sunwuxian", 73, Rpk2161);

                            //清除接收的音频数据
                            Rpk2161.Clear();

                            Console.WriteLine("2161：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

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
        ///  2161口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2161()
        {
            GetSunwuxianWav();

            //2161开始播放
            play2161++;

            //设置单声道 8000Hz
            //WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = sunwuxianwav.Count() % 160 == 0 ? sunwuxianwav.Count() / 160 : (sunwuxianwav.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2161 = p;

            Console.WriteLine("2161开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = sunwuxianwav.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                {
                    //udpclient2161.Connect(ipendpoint2161);
                    udpclient2161.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2161);
                }
                catch (SocketException sex)
                {
                    // 如果是缓冲区满的错误，等待一段时间再重试
                    if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                    {
                        Console.WriteLine($"2161口缓冲区已满，等待后重试 ");
                        //new LogDAL().AddLog("2161口缓冲区已满，等待后重试 ", "错误日志");
                        Thread.Sleep(100); // 等待时间逐渐增加
                    }
                    else
                    {
                        // 其他Socket错误，直接跳出重试循环
                        Console.WriteLine($"2161口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                        //new LogDAL().AddLog($"2161口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}", "错误日志");
                        break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"2161口发送异常: {ex.Message}，跳过包 {i}");
                   // new LogDAL().AddLog($"2161口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                }
                Thread.Sleep(19);
                i++;
            }


        }

        #endregion

        #region 2162口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2162()
        {
            try
            {
                udpclient2162.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024 * 1024*2);
                udpclient2162.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024 * 1024 * 2);
                if (udpclient2162.Client.SendBufferSize < 1024 * 512)
                {
                    Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
                    lock (objlock2162)
                    {
                        //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                        byte[] bytes = udpclient2162.Receive(ref ipendpoint2162);//停在这里等数据

                        //程序接收到IP盒子发来的语音信息，开始执行放音工作
                        if (play2162 == 0)
                        {
                            play2162++;
                            Thread t2162 = new Thread(PlayWav2162);
                            t2162.IsBackground = true;
                            t2162.Start();
                        }

                        //将收到的音频数据存入集合中
                        Parse("2162", bytes);

                        FXO o = list.First(a => a.LoginName == "2162");
                        //Console.WriteLine("接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2162.Count);
                        //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                        //play2162 是2162这个口放音使用的音频文件的Rpk包长度
                        if (Rpk2162.Count > play2162 + 50)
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

                            Rpk2162 = Rpk2162.OrderBy(a => a.Timestamp).Skip(180).Take(300).ToList();

                            SaveFile("2162", o.TEL, "sunwuxian", 73, Rpk2162);

                            //清除接收的音频数据
                            Rpk2162.Clear();

                            Console.WriteLine("2162：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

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
        ///  2162口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2162()
        {

            GetSunwuxianWav();

            //2162开始播放
            play2162++;

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = sunwuxianwav.Count() % 160 == 0 ? sunwuxianwav.Count() / 160 : (sunwuxianwav.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2162 = p;

            Console.WriteLine("2162开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = sunwuxianwav.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                {
                    //udpclient2162.Connect(ipendpoint2162);
                    udpclient2162.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2162);
                }
                catch (SocketException sex)
                {
                    // 如果是缓冲区满的错误，等待一段时间再重试
                    if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                    {
                        Console.WriteLine($"2162口缓冲区已满，等待后重试 ");
                        //new LogDAL().AddLog("2162口缓冲区已满，等待后重试 ", "错误日志");
                        Thread.Sleep(100); // 等待时间逐渐增加
                    }
                    else
                    {
                        // 其他Socket错误，直接跳出重试循环
                        Console.WriteLine($"2162口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                       // new LogDAL().AddLog($"2162口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}", "错误日志");
                        break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"2162口发送异常: {ex.Message}，跳过包 {i}");
                    //new LogDAL().AddLog($"2162口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                }
                Thread.Sleep(19);
                i++;
            }


        }

        #endregion

        #region 2163口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2163()
        {
            try
            {
                udpclient2163.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024 * 1024*2);
                udpclient2163.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024 * 1024 * 2);
                if (udpclient2163.Client.SendBufferSize < 1024 * 512)
                {
                    Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
                    lock (objlock2163)
                    {
                        //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                        byte[] bytes = udpclient2163.Receive(ref ipendpoint2163);//停在这里等数据

                        //程序接收到IP盒子发来的语音信息，开始执行放音工作
                        if (play2163 == 0)
                        {
                            play2163++;
                            Thread t2163 = new Thread(PlayWav2163);
                            t2163.IsBackground = true;
                            t2163.Start();
                        }

                        //将收到的音频数据存入集合中
                        Parse("2163", bytes);

                        FXO o = list.First(a => a.LoginName == "2163");
                        //Console.WriteLine("接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2163.Count);
                        //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                        //play2163 是2163这个口放音使用的音频文件的Rpk包长度
                        if (Rpk2163.Count > play2163 + 50)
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

                            Rpk2163 = Rpk2163.OrderBy(a => a.Timestamp).Skip(180).Take(300).ToList();

                            SaveFile("2163", o.TEL, "sunwuxian", 73, Rpk2163);

                            //清除接收的音频数据
                            Rpk2163.Clear();

                            Console.WriteLine("2163：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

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
        ///  2163口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2163()
        {

            GetSunwuxianWav();
            //2163开始播放
            play2163++;


            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = sunwuxianwav.Count() % 160 == 0 ? sunwuxianwav.Count() / 160 : (sunwuxianwav.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2163 = p;

            Console.WriteLine("2163开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = sunwuxianwav.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                {
                    //udpclient2163.Connect(ipendpoint2163);
                    udpclient2163.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2163);
                }
                catch (SocketException sex)
                {
                    // 如果是缓冲区满的错误，等待一段时间再重试
                    if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                    {
                        Console.WriteLine($"2163口缓冲区已满，等待后重试 ");
                        //new LogDAL().AddLog("2163口缓冲区已满，等待后重试 ", "错误日志");
                        Thread.Sleep(100); // 等待时间逐渐增加
                    }
                    else
                    {
                        // 其他Socket错误，直接跳出重试循环
                        Console.WriteLine($"2163口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                       // new LogDAL().AddLog($"2163口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}", "错误日志");
                        break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"2163口发送异常: {ex.Message}，跳过包 {i}");
                    //new LogDAL().AddLog($"2163口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                }
                Thread.Sleep(19);
                i++;
            }


        }

        #endregion

        #region 2164口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2164()
        {
            try
            {
                udpclient2164.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024 * 1024*2);
                udpclient2164.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024 * 1024 * 2);
                if (udpclient2164.Client.SendBufferSize < 1024 * 512)
                {
                    Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {

                    lock (objlock2164)
                    {
                        //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                        byte[] bytes = udpclient2164.Receive(ref ipendpoint2164);//停在这里等数据

                        //程序接收到IP盒子发来的语音信息，开始执行放音工作
                        if (play2164 == 0)
                        {
                            play2164++;
                            Thread t2164 = new Thread(PlayWav2164);
                            t2164.IsBackground = true;
                            t2164.Start();
                        }

                        //将收到的音频数据存入集合中
                        Parse("2164", bytes);

                        FXO o = list.First(a => a.LoginName == "2164");
                        //Console.WriteLine("接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2164.Count);
                        //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                        //play2164 是2164这个口放音使用的音频文件的Rpk包长度
                        if (Rpk2164.Count > play2164 + 50)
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

                            Rpk2164 = Rpk2164.OrderBy(a => a.Timestamp).Skip(180).Take(300).ToList();

                            SaveFile("2164", o.TEL, "sunwuxian", 73, Rpk2164);

                            //清除接收的音频数据
                            Rpk2164.Clear();

                            Console.WriteLine("2164：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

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
        ///  2164口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2164()
        {

            GetSunwuxianWav();
            //2164开始播放
            play2164++;

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = sunwuxianwav.Count() % 160 == 0 ? sunwuxianwav.Count() / 160 : (sunwuxianwav.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2164 = p;

            Console.WriteLine("2164开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = sunwuxianwav.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                {
                    //udpclient2164.Connect(ipendpoint2164);
                    udpclient2164.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2164);
                }
                catch (SocketException sex)
                {
                    // 如果是缓冲区满的错误，等待一段时间再重试
                    if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                    {
                        Console.WriteLine($"2164口缓冲区已满，等待后重试 ");
                        //new LogDAL().AddLog("2164口缓冲区已满，等待后重试 ", "错误日志");
                        Thread.Sleep(100); // 等待时间逐渐增加
                    }
                    else
                    {
                        // 其他Socket错误，直接跳出重试循环
                        Console.WriteLine($"2164口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                        //new LogDAL().AddLog($"2164口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}", "错误日志");
                        break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"2164口发送异常: {ex.Message}，跳过包 {i}");
                   // new LogDAL().AddLog($"2164口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                }
                Thread.Sleep(19);
                i++;
            }


        }

        #endregion

        **/
        /**  2173-2176

        #region 2173-2176 2173口的挂机和放音操作

        /// <summary>
        /// 2173-2176 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2173()
        {
            try
            {
                udpclient2173.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024 * 1024*2);
                udpclient2173.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024 * 1024 * 2);
                if (udpclient2173.Client.SendBufferSize < 1024 * 512)
                {
                    Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
                    lock (objlock2173)
                    {

                        //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                        byte[] bytes = udpclient2173.Receive(ref ipendpoint2173);//停在这里等数据

                        //程序接收到IP盒子发来的语音信息，开始执行放音工作
                        if (play2173 == 0)
                        {
                            play2173++;
                            Thread t2173 = new Thread(PlayWav2173);
                            t2173.IsBackground = true;
                            t2173.Start();
                        }

                        //将收到的音频数据存入集合中
                        Parse("2173", bytes);

                        FXO o = list.First(a => a.LoginName == "2173");
                        //Console.WriteLine("接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2173.Count);
                        //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                        //play2173 是2173这个口放音使用的音频文件的Rpk包长度
                        if (Rpk2173.Count > play2173 + 50)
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

                            Rpk2173 = Rpk2173.OrderBy(a => a.Timestamp).Skip(180).Take(300).ToList();

                            SaveFile("2173", o.TEL, "sunwuxian", 73, Rpk2173);

                            //清除接收的音频数据
                            Rpk2173.Clear();

                            Console.WriteLine("2173：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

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
        ///  2173口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2173()
        {
            GetSunwuxianWav();

            //2173开始播放
            play2173++;

            //设置单声道 8000Hz
            //WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = sunwuxianwav.Count() % 160 == 0 ? sunwuxianwav.Count() / 160 : (sunwuxianwav.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2173 = p;

            Console.WriteLine("2173开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = sunwuxianwav.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                {
                    //udpclient2173.Connect(ipendpoint2173);
                    udpclient2173.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2173);
                }
                catch (SocketException sex)
                {
                    // 如果是缓冲区满的错误，等待一段时间再重试
                    if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                    {
                        Console.WriteLine($"2173口缓冲区已满，等待后重试 ");
                       // new LogDAL().AddLog("2173口缓冲区已满，等待后重试 ", "错误日志");
                        Thread.Sleep(100); // 等待时间逐渐增加
                    }
                    else
                    {
                        // 其他Socket错误，直接跳出重试循环
                        Console.WriteLine($"2173口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                       // new LogDAL().AddLog($"2173口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}", "错误日志");
                        break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"2173口发送异常: {ex.Message}，跳过包 {i}");
                   // new LogDAL().AddLog($"2173口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                }
                Thread.Sleep(19);
                i++;
            }


        }

        #endregion

        #region 2174口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2174()
        {
            try
            {
                udpclient2174.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024 * 1024*2);
                udpclient2174.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024 * 1024 * 2);
                if (udpclient2174.Client.SendBufferSize < 1024 * 512)
                {
                    Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
                    lock (objlock2174)
                    {
                        //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                        byte[] bytes = udpclient2174.Receive(ref ipendpoint2174);//停在这里等数据

                        //程序接收到IP盒子发来的语音信息，开始执行放音工作
                        if (play2174 == 0)
                        {
                            play2174++;
                            Thread t2174 = new Thread(PlayWav2174);
                            t2174.IsBackground = true;
                            t2174.Start();
                        }

                        //将收到的音频数据存入集合中
                        Parse("2174", bytes);

                        FXO o = list.First(a => a.LoginName == "2174");
                        //Console.WriteLine("接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2174.Count);
                        //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                        //play2174 是2174这个口放音使用的音频文件的Rpk包长度
                        if (Rpk2174.Count > play2174 + 50)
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

                            Rpk2174 = Rpk2174.OrderBy(a => a.Timestamp).Skip(180).Take(300).ToList();

                            SaveFile("2174", o.TEL, "sunwuxian", 73, Rpk2174);

                            //清除接收的音频数据
                            Rpk2174.Clear();

                            Console.WriteLine("2174：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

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
        ///  2174口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2174()
        {

            GetSunwuxianWav();

            //2174开始播放
            play2174++;

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = sunwuxianwav.Count() % 160 == 0 ? sunwuxianwav.Count() / 160 : (sunwuxianwav.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2174 = p;

            Console.WriteLine("2174开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = sunwuxianwav.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                {
                    //udpclient2174.Connect(ipendpoint2174);
                    udpclient2174.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2174);
                }
                catch (SocketException sex)
                {
                    // 如果是缓冲区满的错误，等待一段时间再重试
                    if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                    {
                        Console.WriteLine($"2174口缓冲区已满，等待后重试 ");
                       // new LogDAL().AddLog("2174口缓冲区已满，等待后重试 ", "错误日志");
                        Thread.Sleep(100); // 等待时间逐渐增加
                    }
                    else
                    {
                        // 其他Socket错误，直接跳出重试循环
                        Console.WriteLine($"2174口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                        //new LogDAL().AddLog($"2174口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}", "错误日志");
                        break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"2174口发送异常: {ex.Message}，跳过包 {i}");
                   // new LogDAL().AddLog($"2174口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                }
                Thread.Sleep(19);
                i++;
            }


        }

        #endregion

        #region 2175口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2175()
        {
            try
            {
                udpclient2175.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024 * 1024*2);
                udpclient2175.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024 * 1024 * 2);
                if (udpclient2175.Client.SendBufferSize < 1024 * 512)
                {
                    Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {
                    lock (objlock2175)
                    {
                        //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                        byte[] bytes = udpclient2175.Receive(ref ipendpoint2175);//停在这里等数据

                        //程序接收到IP盒子发来的语音信息，开始执行放音工作
                        if (play2175 == 0)
                        {
                            play2175++;
                            Thread t2175 = new Thread(PlayWav2175);
                            t2175.IsBackground = true;
                            t2175.Start();
                        }

                        //将收到的音频数据存入集合中
                        Parse("2175", bytes);

                        FXO o = list.First(a => a.LoginName == "2175");
                        //Console.WriteLine("接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2175.Count);
                        //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                        //play2175 是2175这个口放音使用的音频文件的Rpk包长度
                        if (Rpk2175.Count > play2175 + 50)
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

                            Rpk2175 = Rpk2175.OrderBy(a => a.Timestamp).Skip(180).Take(300).ToList();

                            SaveFile("2175", o.TEL, "sunwuxian", 73, Rpk2175);

                            //清除接收的音频数据
                            Rpk2175.Clear();

                            Console.WriteLine("2175：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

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
        ///  2175口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2175()
        {

            GetSunwuxianWav();
            //2175开始播放
            play2175++;


            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = sunwuxianwav.Count() % 160 == 0 ? sunwuxianwav.Count() / 160 : (sunwuxianwav.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2175 = p;

            Console.WriteLine("2175开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = sunwuxianwav.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                {
                    //udpclient2175.Connect(ipendpoint2175);
                    udpclient2175.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2175);
                }
                catch (SocketException sex)
                {
                    // 如果是缓冲区满的错误，等待一段时间再重试
                    if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                    {
                        Console.WriteLine($"2175口缓冲区已满，等待后重试 ");
                        //new LogDAL().AddLog("2175口缓冲区已满，等待后重试 ", "错误日志");
                        Thread.Sleep(100); // 等待时间逐渐增加
                    }
                    else
                    {
                        // 其他Socket错误，直接跳出重试循环
                        Console.WriteLine($"2175口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                       // new LogDAL().AddLog($"2175口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}", "错误日志");
                        break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"2175口发送异常: {ex.Message}，跳过包 {i}");
                    //new LogDAL().AddLog($"2175口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                }
                Thread.Sleep(19);
                i++;
            }


        }

        #endregion

        #region 2176口的挂机和放音操作

        /// <summary>
        /// 接收盒子发过来的音频数据
        /// </summary>
        /// <param name="obj"></param>
        public void udpRTP2176()
        {
            try
            {
                udpclient2176.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 1024 * 1024*2);
                udpclient2176.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 1024 * 1024 * 2);
                if (udpclient2176.Client.SendBufferSize < 1024 * 512)
                {
                    Console.WriteLine("缓冲区设置过小，考虑修改注册表");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("设置缓冲区大小时出错: " + ex.Message);
            }
            while (true)
            {
                try
                {

                    lock (objlock2176)
                    {
                        //Console.WriteLine("卡住等数据  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   ");
                        byte[] bytes = udpclient2176.Receive(ref ipendpoint2176);//停在这里等数据

                        //程序接收到IP盒子发来的语音信息，开始执行放音工作
                        if (play2176 == 0)
                        {
                            play2176++;
                            Thread t2176 = new Thread(PlayWav2176);
                            t2176.IsBackground = true;
                            t2176.Start();
                        }

                        //将收到的音频数据存入集合中
                        Parse("2176", bytes);

                        FXO o = list.First(a => a.LoginName == "2176");
                        //Console.WriteLine("接收Rpk包  " + DateTime.Now.ToString("HH:mm:ss.fff") + "   " + Rpk2176.Count);
                        //超过10秒  主动发送挂机  8000hz 20毫秒一个160字节包  所以1秒就是50个Rpk包
                        //play2176 是2176这个口放音使用的音频文件的Rpk包长度
                        if (Rpk2176.Count > play2176 + 50)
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

                            Rpk2176 = Rpk2176.OrderBy(a => a.Timestamp).Skip(180).Take(300).ToList();

                            SaveFile("2176", o.TEL, "sunwuxian", 73, Rpk2176);

                            //清除接收的音频数据
                            Rpk2176.Clear();

                            Console.WriteLine("2176：10秒已到，主动挂机  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n");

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
        ///  2176口播放语音
        /// </summary>
        /// <param name="ipp"></param>
        public void PlayWav2176()
        {

            GetSunwuxianWav();
            //2176开始播放
            play2176++;

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = sunwuxianwav.Count() % 160 == 0 ? sunwuxianwav.Count() / 160 : (sunwuxianwav.Count() / 160) + 1;
            //当前音频文件的长度传给静态变量
            play2176 = p;

            Console.WriteLine("2176开始放音  " + DateTime.Now);

            while (i < p)
            {
                byte[] msg = sunwuxianwav.Skip(i * 160).Take(160).ToArray();
                SendRtpPacket srp = new SendRtpPacket(8, i + 1, 360000 + (i * 160), msg, msg.Length);
                try
                {
                    //udpclient2176.Connect(ipendpoint2176);
                    udpclient2176.Send(srp.ToArray(), srp.ToArray().Length, ipendpoint2176);
                }
                catch (SocketException sex)
                {
                    // 如果是缓冲区满的错误，等待一段时间再重试
                    if (sex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
                    {
                        Console.WriteLine($"2176口缓冲区已满，等待后重试 ");
                        //new LogDAL().AddLog("2176口缓冲区已满，等待后重试 ", "错误日志");
                        Thread.Sleep(100); // 等待时间逐渐增加
                    }
                    else
                    {
                        // 其他Socket错误，直接跳出重试循环
                        Console.WriteLine($"2176口Socket错误: {sex.SocketErrorCode}，跳过包 {i}");
                       // new LogDAL().AddLog($"2176口Socket错误 : {sex.SocketErrorCode}，跳过包 {i}", "错误日志");
                        break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"2176口发送异常: {ex.Message}，跳过包 {i}");
                    //new LogDAL().AddLog($"2176口发送异常 : {ex.Message}，跳过包 {i}", "错误日志");
                    break;
                }
                Thread.Sleep(19);
                i++;
            }


        }


        #endregion
        **/

    }
}

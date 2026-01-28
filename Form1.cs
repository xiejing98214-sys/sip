using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Net.Sockets;
using System.Net;
using System.Threading;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Security.Cryptography;
using System.IO;
using NAudio.Wave;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace SIP
{
    public partial class Form1
    {


        List<FXO> list = new List<FXO>();

        //收到的注册消息
        //REGISTER sip:192.168.8.33 SIP/2.0
        //Via: SIP/2.0/UDP 192.168.8.130:5064;rport;branch=z9hG4bK--211336172869498123
        //To: "2005" <sip:2005@192.168.8.33>
        //From: "2005" <sip:2005@192.168.8.33>;tag=6889864-1
        //Call-ID: 68898300588221-0@192.168.8.130
        //CSeq: 33 REGISTER
        //Proxy-Authorization: Digest algorithm=MD5,nonce="4FF95C47486B300517975E74470F73DA",realm="myvoipapp.com",response="7cbd6c5d5c2246bd9623fe4d2dc6fc0b",uri="sip:192.168.8.33",username="2005"
        //Max-Forwards: 70
        //Expires: 600
        //Contact: <sip:2005@192.168.8.130:5064>
        //User-Agent: MX8A-8FXO VER.1.9.82.344.2/UA 2.0
        //Content-Length: 0



        //回复的注册消息
        //SIP/2.0 200 OK
        //Via: SIP/2.0/UDP 192.168.8.130:5065;branch=z9hG4bK--211336172814906843681490681315;received=192.168.8.130;rport=5065
        //From: "2005" <sip:2005@192.168.8.25>;tag=14906816271490680983-1
        //To: "2005" <sip:2005@192.168.8.25>;tag=2ea712dc
        //CSeq: 168 REGISTER
        //Call-ID: 14906816271029726780-0@192.168.8.130
        //Allow: ACK, BYE, CANCEL, INFO, INVITE, MESSAGE, NOTIFY, OPTIONS, REFER, REGISTER, SUBSCRIBE
        //User-Agent: miniSIPServer V30 (20 clients) build 20170303
        //Contact: <sip:2005@192.168.8.130:5065>
        //Expires: 60
        //Content-Length: 0


        //收到来电话的消息
        //INVITE sip:8001@192.168.8.25 SIP/2.0
        //Via: SIP/2.0/UDP 192.168.8.130:5063;rport;branch=z9hG4bK--211336172814906917561490681556
        //To: <sip:8001@192.168.8.25>
        //From: "2005" <sip:18630191901@192.168.8.25>;tag=14906917561490681555-1
        //Call-ID: 14906917561851498116-0@192.168.8.130
        //CSeq: 100040 INVITE
        //Max-Forwards: 70
        //Expires: 60000
        //Contact: <sip:2005@192.168.8.130:5063>
        //Allow: INVITE,ACK,CANCEL,BYE,OPTIONS,INFO,REFER,NOTIFY,PRACK,UPDATE
        //User-Agent: MX8A-8FXO VER.1.9.82.344.2/UA 2.0
        //Content-Type: application/sdp
        //Content-Length: 250

        //v=0
        //o=- 1490691756 817052 IN IP4 192.168.8.130
        //s=-
        //c=IN IP4 192.168.8.130
        //t=0 0
        //m=audio 10012 RTP/AVP 18 0 8 101
        //a=ptime:20
        //a=rtpmap:18 G729/8000
        //a=rtpmap:0 PCMU/8000
        //a=rtpmap:8 PCMA/8000
        //a=rtpmap:101 telephone-event/8000
        //a=fmtp:101 0-15
        //AAAAAAAA



        //服务器应答
        //SIP/2.0 100 Trying
        //Via: SIP/2.0/UDP 192.168.8.130:5063;branch=z9hG4bK--211336172814906917561490681556;received=192.168.8.130;rport=5063
        //From: "2005" <sip:18630191901@192.168.8.25>;tag=14906917561490681555-1
        //To: <sip:8001@192.168.8.25>
        //CSeq: 100040 INVITE
        //Call-ID: 14906917561851498116-0@192.168.8.130
        //Allow: ACK, BYE, CANCEL, INFO, INVITE, MESSAGE, NOTIFY, OPTIONS, REFER, REGISTER, SUBSCRIBE
        //Content-Length: 0


        //rtp发送
        //m=audio 10012



        //服务器应答
        //SIP/2.0 200 OK
        //Via: SIP/2.0/UDP 192.168.8.130:5063;branch=z9hG4bK--211336172814906917561490681556;received=192.168.8.130;rport=5063
        //From: "2005" <sip:18630191901@192.168.8.25>;tag=14906917561490681555-1
        //To: <sip:8001@192.168.8.25>;tag=084e67d1
        //CSeq: 100040 INVITE
        //Call-ID: 14906917561851498116-0@192.168.8.130
        //Allow: ACK, BYE, CANCEL, INFO, INVITE, MESSAGE, NOTIFY, OPTIONS, REFER, REGISTER, SUBSCRIBE
        //User-Agent: miniSIPServer V30 (20 clients) build 20170303
        //Contact: "8001"<sip:8001@192.168.8.25>
        //Content-Type: application/sdp
        //Content-Length: 194

        //v=0
        //o=- 1490692068 1490692068 IN IP4 192.168.8.25
        //s=mss
        //c=IN IP4 192.168.8.25
        //t=0 0
        //m=audio 10002 RTP/AVP 8 101
        //a=fmtp:101 0-15
        //a=rtpmap:101 telephone-event/8000
        //a=sendrecv
        //a=ptime:20
        // hm.baid

        /// <summary>
        /// sip 总服务接口   不可动
        /// </summary>
        static UdpClient udpclient = new UdpClient(8888);


        //string Serveripp = "121.22.5.81:5199";
        //string Serverip = "121.22.5.81";

        /// <summary>
        /// 服务器的IP和端口设置
        /// </summary>
        //string Serveripp = "39.98.203.122:8888";
        //string Serverip = "39.98.203.122";

        string Serveripp = "172.16.28.235:8888";
        string Serverip = "172.16.28.235";

        #region 每隔1秒检测一下  各个口的在线状态


        /// <summary>
        /// 每隔1秒检测一下  各个口的在线状态
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void timer1_Tick(object sender, EventArgs e)
        {
            while (true)
            {
               

                #region 检测正常
                IPEndPoint ip = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 1235);
                Socket server = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
                byte[] bytes = System.Text.Encoding.UTF8.GetBytes("asd");
                server.SendTo(bytes, ip);
                server.Close();
                #endregion
                Console.WriteLine("\n------------------------------------------------------------------");

                //Console.Write("测试平台：2005");



                for (int i = 0; i < list.Count; i++)
                {

                    if (i % 4 == 0)
                    {
                        Console.Write("\n");
                    }

                    if ((DateTime.Now - list[i].updateTime).TotalSeconds > 70)
                    {
                        //for (int j = 0; j < i % 4; j++)
                        //{
                        //    Console.Write("    ");
                        //}

                        Console.Write("    " + list[i].LoginName + "-离线");
                        //for (int j = (list[i].LoginName + "-离线").Length; j < 20; j++)
                        //{
                        //    Console.Write(" ");
                        //}
                    }
                    else
                    {
                        //for (int j = 0; j < i % 4; j++)
                        //{
                        //    Console.Write("    ");
                        //}
                        Console.Write("    " + list[i].LoginName + "-在线");
                        //Console.Write(list[i].LoginName + "-在线-" + list[i].IP + "-" + list[i].sipPort + "-" + list[i].rtpPort);
                        //for (int j = (list[i].LoginName + "-在线-" + list[i].IP + "-" + list[i].sipPort + "-" + list[i].rtpPort).Length; j < 20; j++)
                        //{
                        //    Console.Write(" ");
                        //}
                    }


                }
                Console.WriteLine();
                Thread.Sleep(10000);
            }
        }
        #endregion

        #region 每隔1秒检测一下  各个口的在线状态


        /// <summary>
        /// 每隔120秒检测一下  各个口的在线状态 修改数据库状态
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void timer2_Tick(object sender, EventArgs e)
        {
            while (true)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    if ((DateTime.Now - list[i].updateTime).TotalSeconds > 70)
                    {

                        // list[i].LoginName不在线

                    }
                    else
                    {

                        try
                        {
                            string connString = "server=.;uid=sa;pwd=xxh123!@#;database=CallTaxV3Test";
                            SqlConnection conn = new SqlConnection(connString);
                            SqlCommand cmd = new SqlCommand(" update Tax_CheckOnline set CreatTime=getdate(),IsOnline=1 where PortID=" + list[i].LoginName, conn);
                            conn.Open();
                            cmd.ExecuteNonQuery();
                            conn.Close();
                        }
                        catch (Exception)
                        {

                        }

                    }
                }
                Thread.Sleep(120000);
            }
        }
        #endregion

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net.Sockets;

namespace SIP
{
    public class FXO
    {
        /// <summary>
        /// 登录的用户名
        /// </summary>
        public string LoginName { get; set; }
        /// <summary>
        /// IP盒子的IP地址
        /// </summary>
        public string IP { get; set; }
        /// <summary>
        /// sip的登录端口
        /// </summary>
        public int sipPort { get; set; }
        /// <summary>
        /// 上次注册的时间
        /// </summary>
        public DateTime updateTime { get; set; }
        /// <summary>
        /// 盒子RTP的端口
        /// </summary>
        public int rtpPort { get; set; }

        /// <summary>
        /// 本地RTP的端口
        /// </summary>
        public int localrtpPort { get; set; }

        /// <summary>
        /// 当前通讯的TAG
        /// </summary>
        public string TAG { get; set; }

        /// <summary>
        /// 当前的CallID
        /// </summary>
        public string CallID { get; set; }

        /// <summary>
        /// 当前的TEL
        /// </summary>
        public string TEL { get; set; }


        /// <summary>
        /// bye用到的tag值  
        /// From: "2002" <sip:5630024@121.22.5.81:5099>;tag=1491217243164996-1
        /// 的tag
        /// </summary>
        public string byeTag { get; set; }

        /// <summary>
        /// branch
        /// </summary>
        public string branch { get; set; }


    }
}

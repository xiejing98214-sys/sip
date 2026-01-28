using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace SIP
{
    public class LogDAL
    {
        private static readonly object LogLock = new object();
        /// <summary>
        /// 插入错误日志
        /// </summary>
        /// <param name="content">错误日志</param>
        /// <param name="loginNo">端口号</param>
        public void AddLog(string content, string loginNo)
        {
            ////StreamWriter log = new StreamWriter(System.AppDomain.CurrentDomain.BaseDirectory +"/日志/"+ DateTime.Now.ToString("yyyy-MM-dd") + "-" + loginNo + ".txt", true);
            ////log.WriteLine("time:" + DateTime.Now.ToString("hh:mm:ss"));
            ////log.WriteLine(content);
            ////log.Close();
            // 拼接日志文件路径
            string logFilePath = System.AppDomain.CurrentDomain.BaseDirectory +
                                 "/日志/" +
                                 DateTime.Now.ToString("yyyy-MM-dd") + "-" +
                                 loginNo + ".txt";

            // 2. 加锁，保证多线程下文件操作的原子性
            lock (LogLock)
            {
                // 3. using包裹StreamWriter，自动释放资源
                using (StreamWriter log = new StreamWriter(logFilePath, true))
                {
                    log.WriteLine("time:" + DateTime.Now.ToString("hh:mm:ss"));
                    log.WriteLine(content);
                    // 无需手动调用 log.Close()，using会自动处理
                }
            }
        }
    }
}

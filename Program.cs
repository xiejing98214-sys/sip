using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.Threading;

namespace SIP
{
    static class Program
    {
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        /// 
        public delegate bool ControlCtrlDelegate(int CtrlType);
        [DllImport("kernel32.dll")]
        private static extern bool SetConsoleCtrlHandler(ControlCtrlDelegate HandlerRoutine, bool Add);
        private static ControlCtrlDelegate cancelHandler = new ControlCtrlDelegate(HandlerRoutine);

        public static bool HandlerRoutine(int CtrlType)
        {
            switch (CtrlType)
            {
                case 0:
                    Console.WriteLine("0工具被强制关闭"); //Ctrl+C关闭
                    break;
                case 2:
                    Console.WriteLine("2工具被强制关闭");//按控制台关闭按钮关闭
                    break;
            }
            Console.ReadLine();
            return false;
        }


        static void Main()
        {
            SetConsoleCtrlHandler(cancelHandler, true);
            // 注册全局异常处理
            //Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            //Application.ThreadException += Application_ThreadException;
            //Application.ThreadException += (sender, e) =>
            //{
            //    Console.WriteLine($"捕获到UI线程异常: {e.Exception.Message}");
            //    MessageBox.Show($"程序异常: {e.Exception.Message}\n即将重启...");
            //    RestartApplication();
            //};
            //AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
            //AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
            //{
            //    if (e.ExceptionObject is Exception ex)
            //    {
            //        Console.WriteLine($"捕获到非UI线程异常: {ex.Message}");
            //        MessageBox.Show($"程序异常: {ex.Message}\n即将重启...");
            //        RestartApplication();
            //    }
            //};
            //Application.EnableVisualStyles();
            //Application.SetCompatibleTextRenderingDefault(false);
            //Application.Run();
            new Form1();
        }
        // UI 线程异常处理
        private static void Application_ThreadException(object sender, ThreadExceptionEventArgs e)
        {
            HandleException(e.Exception);
        }

        // 非UI线程异常处理
        private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            if (e.ExceptionObject is Exception ex)
            {
                HandleException(ex);
            }
        }

        private static void HandleException(Exception ex)
        {
            // 记录异常日志
            LogException(ex);

            // 显示错误信息（可选）
            MessageBox.Show($"程序发生异常，即将重启:\n{ex.Message}", "错误",
                           MessageBoxButtons.OK, MessageBoxIcon.Error);

            // 重启应用程序
            RestartApplication();
        }

        private static void LogException(Exception ex)
        {
            // 这里可以记录异常到文件或日志系统
            string logMessage = $"[{DateTime.Now}] 异常: {ex.Message}\n堆栈跟踪: {ex.StackTrace}\n\n";
            System.IO.File.AppendAllText("error.log", logMessage);
        }

        private static void RestartApplication()
        {
            // 获取当前进程的可执行文件路径
            string applicationPath = Process.GetCurrentProcess().MainModule.FileName;

            // 启动新进程
            Process.Start(applicationPath);

            // 退出当前进程
            Environment.Exit(1);
        }
    }
}

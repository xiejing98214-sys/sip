using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Security.Cryptography;
using NAudio.Wave;

namespace SIP
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Text =  GetTimeStamp();
        }
        public static string GetTimeStamp()
        {
            TimeSpan ts = DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, 0);
            return Convert.ToInt64(ts.TotalSeconds).ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            byte[] result = Encoding.Default.GetBytes(this.textBox2.Text.Trim());    //tbPass为输入密码的文本框  
            MD5 md5 = new MD5CryptoServiceProvider();
            byte[] output = md5.ComputeHash(result);
            this.textBox2.Text = BitConverter.ToString(output).Replace("-", "").Substring(0,8);  //tbMd5pass为输出加密文本的
        }

        private void button3_Click(object sender, EventArgs e)
        {
            GetMp3sc("17515cc8-7cac-4a22-a502-6abf5aa9348f.wav");
            //设置单声道 8000Hz
            WaveFormat wf = WaveFormat.CreateALawFormat(8000, 1);
            //读取要播放的音频文件
            WaveFileReader Reader = new WaveFileReader("cixian.wav");

            byte[] b = new byte[Reader.Length];

            //当前页码，每页160个字节
            int i = 0;

            //总共页数
            int p = b.Count() % 160 == 0 ? b.Count() / 160 : (b.Count() / 160) + 1;
        }


        private static long GetMp3sc(string file)
        {
            try
            {

                long time = 10;

                //读取wav文件
                WaveFileReader r = new WaveFileReader(file);

                //获取文件的字节长度  除以8000 就是秒数
                long i = r.Length;

                //读取到一个字节数组中
                byte[] b = null;

                //如果大于10秒  则只读取前10秒的
                if (i > 80000)
                {
                    b = new byte[80000];
                    r.Read(b, 0, 80000);
                }
                else
                {
                    b = new byte[i];
                    r.Read(b, 0, Int32.Parse(i.ToString()));
                }

                //小于1秒 则返回时长是1
                if (b.Length < 10000)
                {
                    time = 1;
                }
                else
                {
                    for (int j = 0; j < b.Length - 2000; j++)
                    {
                        int num = 0;
                        for (int z = j; z < j + 2000; z++)
                        {
                            int rtn = yanzheng(b, z);
                            if (rtn >= 10)
                            {
                                z += rtn;
                            }
                            else
                            {
                                num += 1;
                            }
                            if (num > 300)
                            {
                                break;
                            }
                        }
                        if (num < 300)
                        {
                            Console.WriteLine(num + "----" + j);
                        }
                        if (num < 300)
                        {
                            i = j;
                            break;
                        }


                    }

                    byte[] dest = new byte[i];

                    // 将数组 src 中元素 2,3,4,5 复制到 dest  
                    Array.Copy(b, 0, dest, 0, i);

                    NAudio.Wave.WaveFileWriter wfw = new WaveFileWriter(file.Substring(0, file.Length - 4) + "1" + ".wav", r.WaveFormat);
                    wfw.Write(dest, 0, dest.Length);
                    wfw.Flush();
                    wfw.Close();

                    time = i / 8000;

                    return time;
                }

            }
            catch (Exception ex)
            {
                return -1;
            }

            return -1;
        }

        private static int yanzheng(byte[] b, int z)
        {
            try
            {


                int da = 0;
                for (int i = 0; i < 12; i++)
                {

                    if (b[z + i] > 110)
                    {
                        da = i;
                    }
                    else
                    {
                        break;
                    }
                }
                //至少6个连续大
                if (da >= 5)
                {
                    int xiao = 0;
                    for (int j = 0; j < 10; j++)
                    {
                        if (b[z + da + j + 1] < 110)
                        {
                            xiao = j;
                        }
                        else
                        {
                            break;
                        }
                    }
                    //且至少连续6个小
                    if (xiao >= 5)
                    {
                        return da + xiao;
                    }
                }

                return 0;
            }
            catch (Exception e)
            {
                return 99;
            }

        }  
    }
}

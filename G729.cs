using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;
using System.IO;

namespace SIP
{
    public class G729
    {
        [DllImport("libg729a.dll")]
        public static extern void va_g729a_init_encoder();
        [DllImport("libg729a.dll")]
        public static extern void va_g729a_init_decoder();
        [DllImport("libg729a.dll")]
        public static extern void va_g729a_encoder(byte[] inputByte, byte[] outputByte);
        [DllImport("libg729a.dll")]
        public static extern void va_g729a_decoder(byte[] inputByte, byte[] outputByte);


        ////G729初始化//G729编码
        //byte[] temp = capturedata;
        ////已经得到的本地音频流            
        //va_g729a_encoder(temp, capturedata);
        ////G729解码
        //va_g729a_decoder(temp, capturedata);
        public static void convert(string file)
        {
            FileStream fs = new FileStream(file, FileMode.Open, FileAccess.Read);
            byte[] buffByte = new byte[fs.Length];
            byte[] result = new byte[fs.Length];
            fs.Read(buffByte, 0, (int)fs.Length);
            va_g729a_init_encoder();
            va_g729a_decoder(buffByte, result);
            System.IO.MemoryStream ms = new System.IO.MemoryStream(result);
            fs.Close();

        }

    }
}

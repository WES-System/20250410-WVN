using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace TcpServer
{
    interface CommucationInterface
    {
        int SendString(string Msg, Socket oo);
        int Sendint(int Msg, Socket oo);
        int Sendbool(bool Msg, Socket oo);

        ///// <summary>
        ///// 發送byte數組
        ///// </summary>
        ///// <param name="Msg">bye數組</param>
        ///// <returns>返回0成功，返回1失敗</returns>
        //int SendByte(byte[] Msg );
        ///// <summary>
        ///// 接收byte數組
        ///// </summary>
        ///// <param name="Msg">byte數組</param>
        ///// <returns>返回0成功，返回1失敗</returns>
        //int ReceiveByte(out byte[] Msg);
        ///// <summary>
        ///// 發送字符串
        ///// </summary>
        ///// <param name="str">字符串</param>
        ///// <returns>返回0成功，返回1失敗</returns>
        //int SendString(string str);
        ///// <summary>
        /////接受字符串
        ///// </summary>
        ///// <param name="str">字符串</param>
        ///// <returns>返回0成功，返回1失敗</returns>
        //int ReceiveString(out string str);
        ///// <summary>
        ///// 發送布爾量
        ///// </summary>
        ///// <param name="bo">布爾量</param>
        ///// <returns>返回0成功，返回1失敗</returns>
        //int SendBool(bool bo);
        ///// <summary>
        ///// 接受bool量
        ///// </summary>
        ///// <param name="bo">布爾量</param>
        ///// <returns>返回0成功，返回1失敗</returns>
        //int ReceiveBool(out bool bo);

    }
}

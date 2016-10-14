using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Lexus.Omotenashi.Common.Util.PushNotify
{
    #region データ
    public abstract class PushDataBase
    {
        /// <summary>
        /// 送信元
        /// </summary>
        public string From { get; set; }

        /// <summary>
        /// 送信先
        /// </summary>
        public string To { get; set; }
        
        /// <summary>
        /// Fromプロパティ、Toプロパティを参照しメッセージ基本部分を生成
        /// </summary>
        /// <param name="fromApp"></param>
        /// <param name="toApp"></param>
        /// <returns></returns>
        protected XDocument CreateHeader(string fromApp, string toApp)
        {
            // 送信項目
            var xml = new XDocument(
                new XDeclaration("1.0", "utf-8", "yes"),
                new XElement("CommonCommunication"));
            var header = new XElement("Head");

            var origin = new XElement("Origin");
            origin.Add(new XElement("UserID", From));
            origin.Add(new XElement("ApplicationID", fromApp));

            var dest = new XElement("Destination");
            dest.Add(new XElement("UserID", To));
            dest.Add(new XElement("ApplicationID", toApp));

            var opt = new XElement("TransferOptions");
            opt.Add(new XElement("APNsText"));
            opt.Add(new XElement("APNsPayload"));
            opt.Add(new XElement("IsTransmit"));
            opt.Add(new XElement("Root", "Server"));

            header.Add(origin);
            header.Add(dest);
            header.Add(opt);
            xml.Root.Add(header);

            return xml;
        }
    }

    // PUSH通知データ
    public class PushData : PushDataBase
    {
        private Dictionary<string, string> _items = new Dictionary<string, string>();
        /// <summary>
        /// 送信項目
        /// </summary>
        public Dictionary<string, string> Items
        {
            get
            {
                return _items;
            }
        }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public PushData()
        {
        }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        public PushData(string from, string to)
        {
            this.From = from;
            this.To = to;
        }

        /// <summary>
        /// 文字列で電文を出力
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            string result;

            var doc = CreateHeader("iCROP", "iCROP");
            var detail = new XElement("Detail");
            var icrop = new XElement("iCROP");
            // TODO: 通知本文フォーマット
            foreach (var kv in this.Items)
            {
                icrop.Add(new XElement(kv.Key, kv.Value));
            }
            detail.Add(icrop);
            doc.Root.Add(detail);

            using (var ms = new MemoryStream())
            {
                using (var sw = new StreamWriter(ms, Encoding.UTF8))
                {
                    doc.Save(sw);
                    result = Encoding.UTF8.GetString(ms.ToArray());
                }
            }
            return result;
        }
    }

    /// <summary>
    /// ログインデータ
    /// </summary>
    public class LoginData : PushDataBase
    {
        public LoginData(string from)
        {
            From = from;
            To = "#PushService#";
        }

        public override string ToString()
        {
            string result;

            var doc = CreateHeader("iCROP", "Push");
            var detail = new XElement("Detail");
            var push = new XElement("push");
            var login = new XElement("FunctionID", "Login");
            push.Add(login);
            detail.Add(push);
            doc.Root.Add(detail);

            using (var ms = new MemoryStream())
            {
                using (var sw = new StreamWriter(ms, Encoding.UTF8))
                {
                    doc.Save(sw);
                    result = Encoding.UTF8.GetString(ms.ToArray());
                }
            }
            return result;
        }
    }

    /// <summary>
    /// ログアウトデータ
    /// </summary>
    public class LogoutData : PushDataBase
    {
        public LogoutData(string from)
        {
            From = from;
            To = "#PushService#";
        }

        public override string ToString()
        {
            string result;

            var doc = CreateHeader("iCROP", "Push");
            var detail = new XElement("Detail");
            var push = new XElement("push");
            var logout = new XElement("FunctionID", "Logout");
            push.Add(logout);
            detail.Add(push);
            doc.Root.Add(detail);

            using (var ms = new MemoryStream())
            {
                using (var sw = new StreamWriter(ms, Encoding.UTF8))
                {
                    doc.Save(sw);
                    result = Encoding.UTF8.GetString(ms.ToArray());
                }
            }
            return result;
        }
    }

    public class ApnData : PushDataBase
    {
    }
    #endregion

    /// <summary>
    /// PUSH通知クライアント
    /// </summary>
    public class PushClient : IDisposable
    {
        private ClientWebSocket _ws;

        /// <summary>
        /// ログインユーザー
        /// </summary>
        private string _user;

        /// <summary>
        /// 接続状態
        /// </summary>
        public WebSocketState State
        {
            get
            {
                return _ws.State;
            }
        }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="user">ログインユーザー</param>
        public PushClient(string user)
        {
            _ws = new ClientWebSocket();
            _user = user;
        }

        /// <summary>
        /// 接続
        /// </summary>
        /// <param name="url"></param>
        public async Task<bool> Connect(string url)
        {
            try
            {
                await _ws.ConnectAsync(new Uri(url), CancellationToken.None);
                foreach(var i in Enumerable.Range(0, 5))
                {
                    var ret = await Login();
                    if (ret)
                        break;
                    Thread.Sleep(1000);
                }
            }
            catch (Exception)
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// ログイン処理
        /// </summary>
        /// <returns></returns>
        private async Task<bool> Login()
        {
            var doc = new LoginData(_user);
            var ret = await SendMessage(doc.ToString());

            return ret;
        }

        /// <summary>
        /// メッセージ受信
        /// </summary>
        /// <param name="msg"></param>
        public async Task<string> ReceiveMessage()
        {
            string msg = string.Empty;
            while (_ws.State == WebSocketState.Open)
            {
                var recvBuf = WebSocket.CreateClientBuffer(8192, 8192);
                var recv = await _ws.ReceiveAsync(recvBuf, CancellationToken.None);
                msg = Encoding.UTF8.GetString(recvBuf.Array, 0, recv.Count);
            }
            return msg;
        }

        /// <summary>
        /// メッセージ送信
        /// </summary>
        /// <param name="msg"></param>
        public async Task<bool> SendMessage(string msg)
        {
            var sendBuf = new ArraySegment<byte>(Encoding.UTF8.GetBytes(msg));
            try
            {
                await _ws.SendAsync(sendBuf, WebSocketMessageType.Text, true, CancellationToken.None);
            }
            catch (Exception)
            {
                // TODO: エラーログ
                return false;
            }
            return true;
        }

        /// <summary>
        /// 切断
        /// </summary>
        public async Task<bool> Close()
        {
            try
            {
                return await Close(WebSocketCloseStatus.NormalClosure);
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// 切断
        /// </summary>
        /// <param name="status">切断理由</param>
        /// <returns></returns>
        public async Task<bool> Close(WebSocketCloseStatus status)
        {
            try
            {
                var logout = new LogoutData(_user);
                foreach(var i in Enumerable.Range(0, 5))
                {
                    var ret = await SendMessage(logout.ToString());
                    if (ret)
                        break;
                    Thread.Sleep(1000);
                }

                await _ws.CloseAsync(status, status.ToString(), CancellationToken.None);
            }
            catch (Exception)
            {
                return false;
            }
            return true;
        }

        public async void Dispose()
        {
            if (_ws.State != WebSocketState.Closed)
            {
                await Close();
            }
        }
    }
}

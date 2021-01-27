using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.Common.Util;
using System.Reflection;

namespace Lexus.Omotenashi.L0Biz.Service
{
    class GetMessageService : BaseService<L0ServiceContext, L0DbAccessContext>, IGetMessageService
    {
        public GetMessageService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        private static Dictionary<string, Dictionary<string, Dictionary<string, string>>> messages = null;

        /// <summary>
        /// ロック用オブジェクト
        /// </summary>
        private static Object lockObject = new Object();

        public string GetMessage(Msg message, string cdKaisya, string cdTenpo)
        {
            // GetAllMessages(L0DbAccessContext)を複数呼び出さないようにロックをかける
            lock (lockObject)
            {
                if (messages == null)
                {
                    GetAllMessages(this.DbContext);
                }
                else
                {
                    var currentMethod = MethodBase.GetCurrentMethod();
                    var sb = new StringBuilder();
                    sb.Append(this.GetType().FullName + ".");
                    sb.Append(currentMethod.Name + ": ");
                    sb.Append("メッセージ情報は取得済みであるため、データ取得処理をスキップします");
                    sb.Append("(message:").Append(message.ToString());
                    sb.Append(", cdKaisya:").Append(cdKaisya);
                    sb.Append(", cdTenpo:").Append(cdTenpo).Append(")");

                    Log.Info(sb.ToString());
                }
            }

            string msgstr = message.ToString();
            Dictionary<string, Dictionary<string, string>> messageNode;
            if (!messages.TryGetValue(message.ToString(), out messageNode))
            {
                return null;
            }
            Dictionary<string, string> kaisyaNode;
            if (!messageNode.TryGetValue(cdKaisya, out kaisyaNode))
            {
                if (!messageNode.TryGetValue("* ", out kaisyaNode))
                {
                    return null;
                }
            }
            string ret;
            if (!kaisyaNode.TryGetValue(cdTenpo, out ret))
            {
                if (!kaisyaNode.TryGetValue("*  ", out ret))
                {
                    return null;
                }
            }

            return ret;
        }

        private static void GetAllMessages(L0DbAccessContext dbContext)
        {
            messages = new Dictionary<string, Dictionary<string, Dictionary<string, string>>>();

            List<MessageDTO> messageList = dbContext.GetMessage.GetAllMessages();

            foreach (MessageDTO dto in messageList)
            {
                Dictionary<string, Dictionary<string, string>> node;
                if (!messages.TryGetValue(dto.CdMessage, out node))
                {
                    node = new Dictionary<string, Dictionary<string, string>>();
                    messages.Add(dto.CdMessage, node);
                }
                Dictionary<string, string> kaisyaNode;
                if (!node.TryGetValue(dto.CdKaisya, out kaisyaNode))
                {
                    kaisyaNode = new  Dictionary<string, string>();
                    node.Add(dto.CdKaisya, kaisyaNode);
                }
                kaisyaNode.Add(dto.CdTenpo, dto.MjMessage);
            }
        }
    }
}

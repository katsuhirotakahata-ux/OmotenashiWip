using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Constant;
using CD_MOKUTEKI = Lexus.Omotenashi.Common.Constant.L3Constant.DB_L2.CD_MOKUTEKI;
using CD_STTSWORK = Lexus.Omotenashi.Common.Constant.L3Constant.DB.CD_STTSWORK;

namespace Lexus.Omotenashi.L0Biz.Util
{
    /// <summary>
    /// 変換ユーティリティ
    /// </summary>
    public static class ConvUtil
    {
        private static Dictionary<Tuple<string, string>, string> _msgDict = null;

        /// <summary>
        /// メッセージテーブル
        /// </summary>
        public static Dictionary<Tuple<string, string>, string> MsgDict
        {
            get
            {
                if (_msgDict == null)
                {
                    _msgDict = new Dictionary<Tuple<string, string>, string>();
                    #region サービス
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.SERVICE, CD_STTSWORK.MAINTENANCE_WAIT), "整備待ち");
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.SERVICE, CD_STTSWORK.MAINTENANCE_IN), "整備中");
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.SERVICE, CD_STTSWORK.MAINTENANCE_COMPLETE), "洗車待ち");
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.SERVICE, CD_STTSWORK.WASH_WAIT), "洗車待ち");
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.SERVICE, CD_STTSWORK.WASH_IN), "洗車中");
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.SERVICE, CD_STTSWORK.WASH_COMPLETE), "拭上待ち");
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.SERVICE, CD_STTSWORK.WIPE_WAIT), "拭上待ち");
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.SERVICE, CD_STTSWORK.WIPE_IN), "拭上中");
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.SERVICE, CD_STTSWORK.WIPE_COMPLETE), "完了");
                    #endregion
                    #region 洗車
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.WASH, CD_STTSWORK.MAINTENANCE_WAIT), "洗車待ち");
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.WASH, CD_STTSWORK.WASH_WAIT), "洗車待ち");
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.WASH, CD_STTSWORK.WASH_IN), "洗車中");
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.WASH, CD_STTSWORK.WASH_COMPLETE), "拭上待ち");
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.WASH, CD_STTSWORK.WIPE_WAIT), "拭上待ち");
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.WASH, CD_STTSWORK.WIPE_IN), "拭上中");
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.WASH, CD_STTSWORK.WIPE_COMPLETE), "完了");
                    #endregion
                    #region サービス飛び込み
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.SERVICE_INTERRUPT, CD_STTSWORK.MAINTENANCE_WAIT), "待ち");
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.SERVICE_INTERRUPT, CD_STTSWORK.WASH_IN), "洗車中");
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.SERVICE_INTERRUPT, CD_STTSWORK.WASH_COMPLETE), "拭上待ち");
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.SERVICE_INTERRUPT, CD_STTSWORK.WIPE_WAIT), "拭上待ち");
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.SERVICE_INTERRUPT, CD_STTSWORK.WIPE_IN), "拭上中");
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.SERVICE_INTERRUPT, CD_STTSWORK.WIPE_COMPLETE), "完了");
                    #endregion
                    #region 洗車(内装清掃)
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.CLEANING, CD_STTSWORK.MAINTENANCE_WAIT), "清掃待ち");
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.CLEANING, CD_STTSWORK.WASH_WAIT), "清掃待ち");
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.CLEANING, CD_STTSWORK.WASH_IN), "清掃待ち");
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.CLEANING, CD_STTSWORK.WASH_COMPLETE), "清掃待ち");
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.CLEANING, CD_STTSWORK.WIPE_WAIT), "清掃待ち");
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.CLEANING, CD_STTSWORK.WIPE_IN), "清掃中");
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.CLEANING, CD_STTSWORK.WIPE_COMPLETE), "完了");
                    #endregion
                }
                return _msgDict;
            }
        }

        /// <summary>
        /// 作業状況テキスト取得
        /// </summary>
        /// <param name="purposeCode"></param>
        /// <param name="workStatusCode"></param>
        /// <returns></returns>
        public static string GetWorkStatusText(string purposeCode, string workStatusCode)
        {
            var key = Tuple.Create(purposeCode, workStatusCode);
            if (MsgDict.ContainsKey(key))
            {
                return MsgDict[key];
            }
            else
            {
                return string.Empty;
            }
        }
    }
}

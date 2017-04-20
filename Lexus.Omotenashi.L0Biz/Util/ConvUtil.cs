using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Constant;
using CD_MOKUTEKI = Lexus.Omotenashi.Common.Constant.L3Constant.DB_L2.CD_MOKUTEKI;
using CD_STTSWORK = Lexus.Omotenashi.Common.Constant.L3Constant.DB.CD_STTSWORK;
using CD_MAINTSTAT = Lexus.Omotenashi.Common.Constant.L3Constant.DB.CD_MAINTSTAT;
using CD_WASHSTAT = Lexus.Omotenashi.Common.Constant.L3Constant.DB.CD_WASHSTAT;
using CD_WIPESTAT = Lexus.Omotenashi.Common.Constant.L3Constant.DB.CD_WIPESTAT;

namespace Lexus.Omotenashi.L0Biz.Util
{
    /// <summary>
    /// 変換ユーティリティ
    /// </summary>
    public static class ConvUtil
    {
        private static Dictionary<Tuple<string, string, Boolean>, string> _msgDict = null;
        private static Dictionary<Tuple<string, string, string, string, Boolean>, string> _msgDictJisseki = null;

        /// <summary>
        /// メッセージテーブル
        /// </summary>
        public static Dictionary<Tuple<string, string, Boolean>, string> MsgDict
        {
            get
            {
                if (_msgDict == null)
                {
                    _msgDict = new Dictionary<Tuple<string, string, Boolean>, string>();
                    #region サービス
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.SERVICE, CD_STTSWORK.MAINTENANCE_WAIT, false), "整備待ち");
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.SERVICE, CD_STTSWORK.MAINTENANCE_IN, false), "整備中");
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.SERVICE, CD_STTSWORK.MAINTENANCE_COMPLETE, false), "整備完了"); // 日跨ぎが無い場合
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.SERVICE, CD_STTSWORK.MAINTENANCE_COMPLETE, true), "洗車待ち");  // 日跨ぎが有る場合
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.SERVICE, CD_STTSWORK.WASH_WAIT, false), "洗車待ち");
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.SERVICE, CD_STTSWORK.WASH_IN, false), "洗車中");
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.SERVICE, CD_STTSWORK.WASH_COMPLETE, false), "拭上待ち");
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.SERVICE, CD_STTSWORK.WIPE_WAIT, false), "拭上待ち");
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.SERVICE, CD_STTSWORK.WIPE_IN, false), "拭上中");
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.SERVICE, CD_STTSWORK.WIPE_COMPLETE, false), "完了");
                    #endregion
                    #region 洗車
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.WASH, CD_STTSWORK.MAINTENANCE_WAIT, false), "洗車待ち");
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.WASH, CD_STTSWORK.WASH_WAIT, false), "洗車待ち");
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.WASH, CD_STTSWORK.WASH_IN, false), "洗車中");
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.WASH, CD_STTSWORK.WASH_COMPLETE, false), "拭上待ち");
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.WASH, CD_STTSWORK.WIPE_WAIT, false), "拭上待ち");
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.WASH, CD_STTSWORK.WIPE_IN, false), "拭上中");
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.WASH, CD_STTSWORK.WIPE_COMPLETE, false), "完了");
                    #endregion
                    #region サービス飛び込み
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.SERVICE_INTERRUPT, CD_STTSWORK.MAINTENANCE_WAIT, false), "待ち");
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.SERVICE_INTERRUPT, CD_STTSWORK.WASH_IN, false), "洗車中");
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.SERVICE_INTERRUPT, CD_STTSWORK.WASH_COMPLETE, false), "拭上待ち");
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.SERVICE_INTERRUPT, CD_STTSWORK.WIPE_WAIT, false), "拭上待ち");
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.SERVICE_INTERRUPT, CD_STTSWORK.WIPE_IN, false), "拭上中");
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.SERVICE_INTERRUPT, CD_STTSWORK.WIPE_COMPLETE, false), "完了");
                    #endregion
                    #region 洗車(内装清掃)
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.CLEANING, CD_STTSWORK.MAINTENANCE_WAIT, false), "清掃待ち");
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.CLEANING, CD_STTSWORK.WASH_WAIT, false), "清掃待ち");
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.CLEANING, CD_STTSWORK.WASH_IN, false), "清掃待ち");
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.CLEANING, CD_STTSWORK.WASH_COMPLETE, false), "清掃待ち");
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.CLEANING, CD_STTSWORK.WIPE_WAIT, false), "清掃待ち");
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.CLEANING, CD_STTSWORK.WIPE_IN, false), "清掃中");
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.CLEANING, CD_STTSWORK.WIPE_COMPLETE, false), "完了");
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
        /// <param name="strideDayFlag">日跨ぎ判定</param>
        /// <returns></returns>
        public static string GetWorkStatusText(string purposeCode, string workStatusCode, bool strideDayFlag = false)
        {
            var key = Tuple.Create(purposeCode, workStatusCode, strideDayFlag);
            if (MsgDict.ContainsKey(key))
            {
                return MsgDict[key];
            }
            else
            {
                return string.Empty;
            }
        }


        /// <summary>
        /// メッセージテーブル
        /// </summary>
        public static Dictionary<Tuple<string, string, string, string, Boolean>, string> MsgDictJisseki
        {
            get
            {
                if (_msgDictJisseki == null)
                {
                    _msgDictJisseki = new Dictionary<Tuple<string, string, string, string, Boolean>, string>();
                    #region サービス（当日）
                    _msgDictJisseki.Add(Tuple.Create(CD_MOKUTEKI.SERVICE, CD_MAINTSTAT.WAIT    , CD_WASHSTAT.WAIT    , CD_WIPESTAT.WAIT    , false), "整備待ち");
                    _msgDictJisseki.Add(Tuple.Create(CD_MOKUTEKI.SERVICE, CD_MAINTSTAT.WORKING , CD_WASHSTAT.WAIT    , CD_WIPESTAT.WAIT    , false), "整備中");
                    _msgDictJisseki.Add(Tuple.Create(CD_MOKUTEKI.SERVICE, CD_MAINTSTAT.WORKING , CD_WASHSTAT.WORKING , CD_WIPESTAT.WAIT    , false), "洗車中");
                    _msgDictJisseki.Add(Tuple.Create(CD_MOKUTEKI.SERVICE, CD_MAINTSTAT.WORKING , CD_WASHSTAT.COMPLETE, CD_WIPESTAT.WAIT    , false), "拭上待ち");
                    _msgDictJisseki.Add(Tuple.Create(CD_MOKUTEKI.SERVICE, CD_MAINTSTAT.WORKING , CD_WASHSTAT.COMPLETE, CD_WIPESTAT.WORKING , false), "拭上中");
                    _msgDictJisseki.Add(Tuple.Create(CD_MOKUTEKI.SERVICE, CD_MAINTSTAT.WORKING , CD_WASHSTAT.COMPLETE, CD_WIPESTAT.COMPLETE, false), "拭上完了");
                    _msgDictJisseki.Add(Tuple.Create(CD_MOKUTEKI.SERVICE, CD_MAINTSTAT.COMPLETE, CD_WASHSTAT.COMPLETE, CD_WIPESTAT.COMPLETE, false), "完了");
                    #endregion

                    #region サービス（翌日以降）
                    _msgDictJisseki.Add(Tuple.Create(CD_MOKUTEKI.SERVICE, CD_MAINTSTAT.WAIT    , CD_WASHSTAT.WAIT    , CD_WIPESTAT.WAIT    , true ), "整備待ち");
                    _msgDictJisseki.Add(Tuple.Create(CD_MOKUTEKI.SERVICE, CD_MAINTSTAT.WORKING , CD_WASHSTAT.WAIT    , CD_WIPESTAT.WAIT    , true ), "整備中");
                    _msgDictJisseki.Add(Tuple.Create(CD_MOKUTEKI.SERVICE, CD_MAINTSTAT.COMPLETE, CD_WASHSTAT.WAIT    , CD_WIPESTAT.WAIT    , true ), "洗車待ち");
                    _msgDictJisseki.Add(Tuple.Create(CD_MOKUTEKI.SERVICE, CD_MAINTSTAT.COMPLETE, CD_WASHSTAT.WORKING , CD_WIPESTAT.WAIT    , true ), "洗車中");
                    _msgDictJisseki.Add(Tuple.Create(CD_MOKUTEKI.SERVICE, CD_MAINTSTAT.COMPLETE, CD_WASHSTAT.COMPLETE, CD_WIPESTAT.WAIT    , true ), "拭上待ち");
                    _msgDictJisseki.Add(Tuple.Create(CD_MOKUTEKI.SERVICE, CD_MAINTSTAT.COMPLETE, CD_WASHSTAT.COMPLETE, CD_WIPESTAT.WORKING , true ), "拭上中");
                    _msgDictJisseki.Add(Tuple.Create(CD_MOKUTEKI.SERVICE, CD_MAINTSTAT.COMPLETE, CD_WASHSTAT.COMPLETE, CD_WIPESTAT.COMPLETE, true ), "完了");
                    #endregion

                    #region サービス飛込み
                    _msgDictJisseki.Add(Tuple.Create(CD_MOKUTEKI.SERVICE_INTERRUPT, CD_MAINTSTAT.WAIT, CD_WASHSTAT.WAIT    , CD_WIPESTAT.WAIT    , false), "整備待ち");
                    _msgDictJisseki.Add(Tuple.Create(CD_MOKUTEKI.SERVICE_INTERRUPT, CD_MAINTSTAT.WAIT, CD_WASHSTAT.WORKING , CD_WIPESTAT.WAIT    , false), "洗車中");
                    _msgDictJisseki.Add(Tuple.Create(CD_MOKUTEKI.SERVICE_INTERRUPT, CD_MAINTSTAT.WAIT, CD_WASHSTAT.COMPLETE, CD_WIPESTAT.WAIT    , false), "拭上待ち");
                    _msgDictJisseki.Add(Tuple.Create(CD_MOKUTEKI.SERVICE_INTERRUPT, CD_MAINTSTAT.WAIT, CD_WASHSTAT.COMPLETE, CD_WIPESTAT.WORKING , false), "拭上中");
                    _msgDictJisseki.Add(Tuple.Create(CD_MOKUTEKI.SERVICE_INTERRUPT, CD_MAINTSTAT.WAIT, CD_WASHSTAT.COMPLETE, CD_WIPESTAT.COMPLETE, false), "整備待ち");
                    #endregion

                    #region 洗車
                    _msgDictJisseki.Add(Tuple.Create(CD_MOKUTEKI.WASH             , CD_MAINTSTAT.WAIT, CD_WASHSTAT.WAIT    , CD_WIPESTAT.WAIT    , false), "洗車待ち");
                    _msgDictJisseki.Add(Tuple.Create(CD_MOKUTEKI.WASH             , CD_MAINTSTAT.WAIT, CD_WASHSTAT.WORKING , CD_WIPESTAT.WAIT    , false), "洗車中");
                    _msgDictJisseki.Add(Tuple.Create(CD_MOKUTEKI.WASH             , CD_MAINTSTAT.WAIT, CD_WASHSTAT.COMPLETE, CD_WIPESTAT.WAIT    , false), "拭上待ち");
                    _msgDictJisseki.Add(Tuple.Create(CD_MOKUTEKI.WASH             , CD_MAINTSTAT.WAIT, CD_WASHSTAT.COMPLETE, CD_WIPESTAT.WORKING , false), "拭上中");
                    _msgDictJisseki.Add(Tuple.Create(CD_MOKUTEKI.WASH             , CD_MAINTSTAT.WAIT, CD_WASHSTAT.COMPLETE, CD_WIPESTAT.COMPLETE, false), "完了");
                    #endregion
                }
                return _msgDictJisseki;
            }
        }

        /// <summary>
        /// 作業状況テキスト取得
        /// </summary>
        /// <param name="purposeCode"></param>
        /// <param name="workStatusCode"></param>
        /// <param name="strideDayFlag">日跨ぎ判定</param>
        /// <returns></returns>
        public static string GetJissekiWorkStatusText(string purposeCode, string cdMntStatus, string cdWashStatus, string cdWipeStatus, bool strideDayFlag = false)
        {
            var key = Tuple.Create(purposeCode, cdMntStatus, cdWashStatus, cdWipeStatus, strideDayFlag);

            if (MsgDictJisseki.ContainsKey(key))
            {
                return MsgDictJisseki[key];
            }
            else
            {
                return string.Empty;
            }
        }

    }
}

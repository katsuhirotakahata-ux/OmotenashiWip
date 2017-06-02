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
        private static Dictionary<Tuple<string, string, string, string>, string> _msgDictJisseki = null;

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
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.SERVICE, CD_STTSWORK.MAINTENANCE_COMPLETE, false), "完了"); // 日跨ぎが無い場合
                    _msgDict.Add(Tuple.Create(CD_MOKUTEKI.SERVICE, CD_STTSWORK.MAINTENANCE_COMPLETE, true), "完了");  // 日跨ぎが有る場合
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
        public static Dictionary<Tuple<string, string, string, string>, string> MsgDictJisseki
        {
            get
            {
                if (_msgDictJisseki == null)
                {
                    _msgDictJisseki = new Dictionary<Tuple<string, string, string, string>, string>();
                    #region サービス
                    _msgDictJisseki.Add(Tuple.Create(CD_MOKUTEKI.SERVICE, CD_MAINTSTAT.WAIT    , CD_WASHSTAT.WAIT    , CD_WIPESTAT.WAIT    ), "整備待ち");
                    _msgDictJisseki.Add(Tuple.Create(CD_MOKUTEKI.SERVICE, CD_MAINTSTAT.WORKING , CD_WASHSTAT.WAIT    , CD_WIPESTAT.WAIT    ), "整備中");
                    _msgDictJisseki.Add(Tuple.Create(CD_MOKUTEKI.SERVICE, CD_MAINTSTAT.WORKING , CD_WASHSTAT.WORKING , CD_WIPESTAT.WAIT    ), "洗車中");
                    _msgDictJisseki.Add(Tuple.Create(CD_MOKUTEKI.SERVICE, CD_MAINTSTAT.WORKING , CD_WASHSTAT.COMPLETE, CD_WIPESTAT.WAIT    ), "拭上待ち");
                    _msgDictJisseki.Add(Tuple.Create(CD_MOKUTEKI.SERVICE, CD_MAINTSTAT.WORKING , CD_WASHSTAT.COMPLETE, CD_WIPESTAT.WORKING ), "拭上中");
                    _msgDictJisseki.Add(Tuple.Create(CD_MOKUTEKI.SERVICE, CD_MAINTSTAT.WORKING , CD_WASHSTAT.COMPLETE, CD_WIPESTAT.COMPLETE), "拭上完了");
                    _msgDictJisseki.Add(Tuple.Create(CD_MOKUTEKI.SERVICE, CD_MAINTSTAT.COMPLETE, CD_WASHSTAT.WAIT    , CD_WIPESTAT.WAIT    ), "洗車待ち");
                    _msgDictJisseki.Add(Tuple.Create(CD_MOKUTEKI.SERVICE, CD_MAINTSTAT.COMPLETE, CD_WASHSTAT.WORKING , CD_WIPESTAT.WAIT    ), "洗車中");
                    _msgDictJisseki.Add(Tuple.Create(CD_MOKUTEKI.SERVICE, CD_MAINTSTAT.COMPLETE, CD_WASHSTAT.COMPLETE, CD_WIPESTAT.WAIT    ), "拭上待ち");
                    _msgDictJisseki.Add(Tuple.Create(CD_MOKUTEKI.SERVICE, CD_MAINTSTAT.COMPLETE, CD_WASHSTAT.COMPLETE, CD_WIPESTAT.WORKING ), "拭上中");
                    _msgDictJisseki.Add(Tuple.Create(CD_MOKUTEKI.SERVICE, CD_MAINTSTAT.COMPLETE, CD_WASHSTAT.COMPLETE, CD_WIPESTAT.COMPLETE), "完了");
                    #endregion

                    #region サービス飛込み
                    _msgDictJisseki.Add(Tuple.Create(CD_MOKUTEKI.SERVICE_INTERRUPT, CD_MAINTSTAT.WAIT, CD_WASHSTAT.WAIT    , CD_WIPESTAT.WAIT    ), "整備待ち");
                    _msgDictJisseki.Add(Tuple.Create(CD_MOKUTEKI.SERVICE_INTERRUPT, CD_MAINTSTAT.WAIT, CD_WASHSTAT.WORKING , CD_WIPESTAT.WAIT    ), "洗車中");
                    _msgDictJisseki.Add(Tuple.Create(CD_MOKUTEKI.SERVICE_INTERRUPT, CD_MAINTSTAT.WAIT, CD_WASHSTAT.COMPLETE, CD_WIPESTAT.WAIT    ), "拭上待ち");
                    _msgDictJisseki.Add(Tuple.Create(CD_MOKUTEKI.SERVICE_INTERRUPT, CD_MAINTSTAT.WAIT, CD_WASHSTAT.COMPLETE, CD_WIPESTAT.WORKING ), "拭上中");
                    _msgDictJisseki.Add(Tuple.Create(CD_MOKUTEKI.SERVICE_INTERRUPT, CD_MAINTSTAT.WAIT, CD_WASHSTAT.COMPLETE, CD_WIPESTAT.COMPLETE), "整備待ち");
                    #endregion

                    #region 洗車
                    _msgDictJisseki.Add(Tuple.Create(CD_MOKUTEKI.WASH             , CD_MAINTSTAT.WAIT, CD_WASHSTAT.WAIT    , CD_WIPESTAT.WAIT    ), "洗車待ち");
                    _msgDictJisseki.Add(Tuple.Create(CD_MOKUTEKI.WASH             , CD_MAINTSTAT.WAIT, CD_WASHSTAT.WORKING , CD_WIPESTAT.WAIT    ), "洗車中");
                    _msgDictJisseki.Add(Tuple.Create(CD_MOKUTEKI.WASH             , CD_MAINTSTAT.WAIT, CD_WASHSTAT.COMPLETE, CD_WIPESTAT.WAIT    ), "拭上待ち");
                    _msgDictJisseki.Add(Tuple.Create(CD_MOKUTEKI.WASH             , CD_MAINTSTAT.WAIT, CD_WASHSTAT.COMPLETE, CD_WIPESTAT.WORKING ), "拭上中");
                    _msgDictJisseki.Add(Tuple.Create(CD_MOKUTEKI.WASH             , CD_MAINTSTAT.WAIT, CD_WASHSTAT.COMPLETE, CD_WIPESTAT.COMPLETE), "完了");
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
        public static string GetJissekiWorkStatusText(string purposeCode, string cdMntStatus, string cdWashStatus, string cdWipeStatus)
        {
            var key = Tuple.Create(purposeCode, cdMntStatus, cdWashStatus, cdWipeStatus);

            if (MsgDictJisseki.ContainsKey(key))
            {
                return MsgDictJisseki[key];
            }
            else
            {
                return string.Empty;
            }
        }

        /// <summary>
        /// 作業完了チェック処理
        /// </summary>
        /// <returns></returns>
        public static bool IsWorkComplete(string cdMokuteki, string cdMaintStatus, string cdWashStatus, string cdWipeStatus)
        {
            bool IsWorkComp = false;

            switch (cdMokuteki)
            {
                case L3Constant.DB_L2.CD_MOKUTEKI.SERVICE:
                    // サービス      (整備/洗車/拭上　全ての完了をチェック)
                    if (cdMaintStatus == L3Constant.DB.CD_MNTSTAT.COMPLETE &&
                        cdWashStatus == L3Constant.DB.CD_WASHSTAT.COMPLETE &&
                        cdWipeStatus == L3Constant.DB.CD_WIPESTAT.COMPLETE)
                    {
                        IsWorkComp = true;
                    }
                    break;
                case L3Constant.DB_L2.CD_MOKUTEKI.WASH:
                    // 洗車          (洗車/拭上　全ての完了をチェック)
                    if (cdWashStatus == L3Constant.DB.CD_WASHSTAT.COMPLETE &&
                        cdWipeStatus == L3Constant.DB.CD_WIPESTAT.COMPLETE)
                    {
                        IsWorkComp = true;
                    }
                    break;
                case L3Constant.DB_L2.CD_MOKUTEKI.SERVICE_INTERRUPT:
                    // サービス飛込　(とりあえず今はスルー)
                    break;
            }
            return IsWorkComp;
        }
    }
}

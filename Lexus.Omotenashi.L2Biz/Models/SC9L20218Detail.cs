using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0Biz.Models.VehicleWash;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L2Biz.Models
{
    /// <summary>
    /// 洗車一覧ボード詳細
    /// </summary>
    public class SC9L20218Detail : WashVehicleInfo
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L20218Detail()
        {
        }

        /// <summary>
        /// 洗車車両情報で初期化
        /// </summary>
        /// <param name="info"></param>
        public SC9L20218Detail(WashVehicleInfo info)
        {
            rowNum = info.rowNum;
            kentiTime = info.kentiTime;
            uketsukeTime = info.uketsukeTime;
            noWash = info.noWash;
            noWorkAct = info.noWorkAct;
            cdVcl = info.cdVcl;
            rttId = info.rttId;
            CdStatus = info.CdStatus;
            mjStatus = info.mjStatus;
            userSei = info.userSei;
            userMei = info.userMei;
            user = info.user;
            model = info.model;
            riksim = info.riksim;
            kbsyasyu = info.kbsyasyu;
            gyotai = info.gyotai;
            addNumber = info.addNumber;
            mjMokuteki = info.mjMokuteki;
            mjSensya = info.mjSensya;
            mjMatigaisyutsu = info.mjMatigaisyutsu;
            Hikiwatasi = info.Hikiwatasi;
            ryui = info.ryui;
            Sntagyme = info.Sntagyme;
            workStartTime = info.workStartTime;
            workActStartTime = info.workActStartTime;
            workEndTime = info.workEndTime;
            workActEndTime = info.workActEndTime;
            maintStartTime = info.maintStartTime;
            maintEndTime = info.maintEndTime;
            washStartTime = info.washStartTime;
            washEndTime = info.washEndTime;
            wipeStartTime = info.wipeStartTime;
            wipeEndTime = info.wipeEndTime;
            mainteFlg = info.mainteFlg;
            FgExpress = info.FgExpress;
            IsChangeExpress = info.IsChangeExpress;
            disabledTime = info.disabledTime;
            IsCancelable = info.IsCancelable;
            IsCanceled = info.IsCanceled;
            IsRestore = info.IsRestore;
        }

        /// <summary>
        /// ステータスに応じたクラスを取得
        /// </summary>
        public string StatusClass
        {
            get
            {
                if (CdStatus == L3Constant.API_CONST.CD_WASHLIST.WAIT_WASH)
                {
                    if (IsCanceled)
                    {
                        return "status-complete";
                    }
                    return "status-wait";
                }
                if (CdStatus == L3Constant.API_CONST.CD_WASHLIST.WASH_IN ||
                    CdStatus == L3Constant.API_CONST.CD_WASHLIST.WASH_COMP ||
                    CdStatus == L3Constant.API_CONST.CD_WASHLIST.WIPE_IN)
                {
                    return "status-working";
                }
                if (CdStatus == L3Constant.API_CONST.CD_WASHLIST.WIPE_COMP)
                {
                    return "status-complete";
                }
                return string.Empty;
            }
        }

        /// <summary>
        /// 陸支名＋車種コード＋業態コードを取得
        /// </summary>
        public string syaban1
        {
            get
            {
                string re = string.Empty;
                if (!string.IsNullOrEmpty(riksim))
                {
                    re += riksim + " ";
                }
                if (!string.IsNullOrEmpty(kbsyasyu))
                {
                    re += kbsyasyu + " ";
                }
                if (!string.IsNullOrEmpty(gyotai))
                {
                    re += gyotai;
                }
                return re;
            }
        }

        /// <summary>
        /// 引渡し時間を文字列で取得
        /// </summary>
        public string HikiwatasiText
        {
            get
            {
                if (!string.IsNullOrEmpty(Hikiwatasi))
                {
                    if (Hikiwatasi.Length == 4)
                    {
                        return Hikiwatasi.Substring(0, 2) + ":" + Hikiwatasi.Substring(2, 2);
                    }
                    else
                    {
                        return Hikiwatasi;
                    }
                }
                return string.Empty;
            }
        }

        /// <summary>
        /// 留意事項・ご用命のリストを取得
        /// </summary>
        public List<string> RyuiGoyomeiList
        {
            get
            {
                List<string> list = new List<string>();

                if (!string.IsNullOrEmpty(ryui))
                {
                    foreach (var s in ryui.Split(','))
                    {
                        if (!string.IsNullOrWhiteSpace(s))
                        {
                            list.Add(s);
                        }
                    }
                }

                if (!string.IsNullOrEmpty(Sntagyme))
                {
                    foreach (var s in Sntagyme.Split(','))
                    {
                        if (!string.IsNullOrWhiteSpace(s))
                        {
                            list.Add(s);
                        }
                    }
                }

                return list;
            }
        }

        /// <summary>
        /// 留意事項・ご用命の先頭3項目を取得
        /// </summary>
        public List<string> RyuiGoyomeiFirst3
        {
            get
            {
                var list = RyuiGoyomeiList;
                while (list.Count > 3)
                {
                    list.RemoveAt(3);
                }
                return list;
            }
        }

        /// <summary>
        /// 時刻を文字列で取得します。
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        public string GetTimeText(DateTime? time)
        {
            if (time == null)
            {
                return string.Empty;
            }
            else
            {
                return time.Value.ToString("HH:mm");
            }
        }

        /// <summary>
        /// 洗車開始時間のクラス名を取得
        /// </summary>
        public string WashStartClass
        {
            get
            {
                if (workActStartTime.HasValue)
                {
                    return "resultWashComp";
                }
                else
                {
                    return string.Empty;
                }
            }
        }

        /// <summary>
        /// 洗車終了時間のクラス名を取得
        /// </summary>
        public string WashEndClass
        {
            get
            {
                if (workActEndTime.HasValue)
                {
                    return "resultWashComp";
                }
                else
                {
                    return string.Empty;
                }
            }
        }
    }
}

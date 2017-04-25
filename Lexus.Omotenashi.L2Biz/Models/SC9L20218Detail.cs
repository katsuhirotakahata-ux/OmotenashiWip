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
    public class SC9L20218Detail : WashWaitVehicleInfo
    {
        /// <summary>
        /// ステータス名を取得
        /// </summary>
        public string StatusName
        {
            get
            {
                switch (CdStatus)
                {
                    case "10":
                        return "整備待ち";

                    case "11":
                        return "整備中";

                    case "12":
                        return "整備完了";

                    case "20":
                        return "洗車待ち";

                    case "21":
                        return "洗車中";

                    case "22":
                        return "洗車完了";

                    case "30":
                        return "拭上待ち";

                    case "31":
                        return "拭上中";

                    case "32":
                        return "拭上完了";
                }
                return "着工待ち";
            }
        }

        /// <summary>
        /// ステータスに応じたクラスを取得
        /// </summary>
        public string StatusClass
        {
            get
            {
                switch (CdStatus)
                {
                    case "10":
                    case "11":
                    case "12":
                    case "20":
                    case "21":
                    case "22":
                    case "30":
                    case "31":
                        return "status-working";

                    case "32":
                        return "status-complete";
                }
                return "status-wait";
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
        /// 作業完了実績時間
        /// </summary>
        public DateTime? workActEndTime { get; set; }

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

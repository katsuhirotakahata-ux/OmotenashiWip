using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// SC9L09943_通知一覧画面モデル
    /// </summary>
    public class SC9L09914NotificationHistory
    {
        /// <summary>
        /// 通知ID
        /// </summary>
        public string TutiId { get; set; }

        /// <summary>
        /// 作業報告区分
        /// </summary>
        public string OtaiKbn { get; set; }

        /// <summary>
        /// 通知タイトル
        /// </summary>
        public string TutiTitle { get; set; }

        /// <summary>
        /// 通知時刻
        /// </summary>
        public string TutiTime { get; set; }

        /// <summary>
        /// 名前
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 車種
        /// </summary>
        public string Syasyu { get; set; }

        /// <summary>
        /// 車両情報
        /// </summary>
        public string CarInfo { get; set; }

        /// <summary>
        /// 色
        /// </summary>
        public string Iro { get; set; }

        /// <summary>
        /// 来店目的
        /// </summary>
        public string MjMokuteki { get; set; }

        /// <summary>
        /// 担当SC
        /// </summary>
        public string MjTanto { get; set; }

        /// <summary>
        /// 留意事項
        /// </summary>
        public string MjRyuui { get; set; }

        /// <summary>
        /// 作業完了予定
        /// </summary>
        public string DtWorkComp { get; set; }

        /// <summary>
        /// 所在
        /// </summary>
        public string Shozai { get; set; }

        /// <summary>
        /// 作業完了時刻
        /// </summary>
        public string DtWipeed { get; set; }

        /// <summary>
        /// 先回呈茶時刻
        /// </summary>
        public string DtTjisseki { get; set; }

        /// <summary>
        /// 先回呈茶名
        /// </summary>
        public string JissekiTeaName { get; set; }

        /// <summary>
        /// 経過時間
        /// </summary>
        public string DtTimeTea { get; set; }
    }
}

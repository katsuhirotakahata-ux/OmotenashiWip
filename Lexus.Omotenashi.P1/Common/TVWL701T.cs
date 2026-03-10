using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OmotenashiPortalSite.Common
{
    public class TVWL701T
    {
        /// <summary>
        /// 通知コード
        /// </summary>
        public string CD_TUTI { get; set; }
        /// <summary>
        /// 通知分類
        /// </summary>
        public string KB_TUTIBUN { get; set; }
        /// <summary>
        /// 通知対象販売店
        /// </summary>
        public string MJ_TAISHOHANBAITEN { get; set; }
        /// <summary>
        /// 通知件名
        /// </summary>
        public string MJ_TUTITLE { get; set; }
        /// <summary>
        /// 通知内容
        /// </summary>
        public string MJ_TUTIMESSAGE { get; set; }
        /// <summary>
        /// 通知期間From
        /// </summary>
        public string DD_TUTIFROM { get; set; }
        /// <summary>
        /// 通知期間To
        /// </summary>
        public string DD_TUTITO { get; set; }
        /// <summary>
        /// 削除フラグ
        /// </summary>
        public string MJ_DELFLG { get; set; }
        /// <summary>
        /// データ作成日時
        /// </summary>
        public string DT_SAKUSEI { get; set; }
        /// <summary>
        /// データ更新日時
        /// </summary>
        public string DT_KOSIN { get; set; }
        /// <summary>
        /// 作成ユーザＩＤ
        /// </summary>
        public string CD_SKSISYA { get; set; }
        /// <summary>
        /// 更新ユーザＩＤ
        /// </summary>
        public string CD_KSNSYA { get; set; }
        /// <summary>
        /// 作成アプリＩＤ
        /// </summary>
        public string CD_SKSIAPP { get; set; }
        /// <summary>
        /// 更新アプリＩＤ
        /// </summary>
        public string CD_KSNAPP { get; set; }
    }
}
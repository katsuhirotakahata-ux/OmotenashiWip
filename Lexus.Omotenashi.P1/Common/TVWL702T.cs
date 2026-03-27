using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OmotenashiPortalSite.Common
{
    public class TVWL702T
    {
        /// <summary>
        /// ファイルコード
        /// </summary>
        public string CD_FILE { get; set; }
        /// <summary>
        /// ファイル区分
        /// </summary>
        public string KB_FILE { get; set; }
        /// <summary>
        /// ファイルタイトル
        /// </summary>
        public string MJ_FILETITLE { get; set; }
        /// <summary>
        /// 添付ファイル名
        /// </summary>
        public string MJ_TENPFILE { get; set; }
        /// <summary>
        /// ファイル用途
        /// </summary>
        public string MJ_YOUTO { get; set; }
        /// <summary>
        /// 送付先区分
        /// </summary>
        public string KB_SOUHU { get; set; }
        /// <summary>
        /// 削除フラグ
        /// </summary>
        public string MJ_DELFLG { get; set; }
        /// <summary>
        /// 受付端末フラグ
        /// </summary>
        public string UKTK_FLG { get; set; }
        /// <summary>
        /// AppleWatchフラグ
        /// </summary>
        public string WATCH_FLG { get; set; }
        /// <summary>
        /// 洗車端末フラグ
        /// </summary>
        public string SENSYA_FLG { get; set; }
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
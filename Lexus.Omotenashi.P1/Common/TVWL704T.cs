using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OmotenashiPortalSite.Common
{
    public class TVWL704T
    {
        /// <summary>
        /// 販売店コード
        /// </summary>
        public string CD_HANBAITEN { get; set; }
        /// <summary>
        /// 会社コード
        /// </summary>
        public string CD_KAISYA { get; set; }
        /// <summary>
        /// 社員コード
        /// </summary>
        public string CD_SYAIN { get; set; }
        /// <summary>
        /// 通知コード
        /// </summary>
        public string CD_TUTI { get; set; }
        /// <summary>
        /// 既読フラグ
        /// </summary>
        public string FL_KIDOKU { get; set; }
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
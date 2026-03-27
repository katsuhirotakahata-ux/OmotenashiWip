using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OmotenashiPortalSite.Common
{
    public class TVWL703T
    {
        /// <summary>
        /// 送付先区分
        /// </summary>
        public string KB_SOUHU { get; set; }
        /// <summary>
        /// 送付先名
        /// </summary>
        public string MJ_SOUHUNAME { get; set; }
        /// <summary>
        /// 送付先メールアドレス
        /// </summary>
        public string MJ_SOUHUMAIL { get; set; }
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
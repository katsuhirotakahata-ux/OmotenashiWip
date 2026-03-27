namespace OmotenashiPortalSite.Common
{
    public class TVWL706T
    {
        /// <summary>
        /// 通知コード
        /// </summary>
        public string CD_TUTI { get; set; }
        /// <summary>
        /// 連番
        /// </summary>
        public string CD_LOG { get; set; }
        /// <summary>
        /// 添付ファイル名
        /// </summary>
        public string MJ_TENPFILE { get; set; }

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
namespace Lexus.Omotenashi.BC9L09906Biz.Models
{
    /// <summary>
    /// 
    /// </summary>
    public class BC9L09906Model
    {
        /// <summary>
        /// 代表会社コード
        /// </summary>
        public string CdKaisyaTop { get; set; }

        /// <summary>
        /// 該当会社コード(配列)
        /// </summary>
        public string[] CdKaisyaAry { get; set; }

        /// <summary>
        /// 該当会社コードの複数指定フラグ
        /// </summary>
        public bool CdKaisyaIsMultiple { get; set; }

        /// <summary>
        /// 同期するスケジュールの日数
        /// </summary>
        public int BatchSyncDays { get; set; }

        /// <summary>
        /// リトライカウント
        /// </summary>
        public int RetryCount { get; set; }

        /// <summary>
        /// TNSリスナーエラーコード
        /// </summary>
        public string TnsLstnrErrCode { get; set; }
    }

    public class BC9L09906Ai21ScheduleModel
    {
        /// <summary>
        /// 会社コード
        /// </summary>
        public string CdKaisya { get; set; }

        /// <summary>
        /// オンライン終了日
        /// </summary>
        public string DtOnlnEd { get; set; }

        /// <summary>
        /// オンライン終了時間
        /// </summary>
        public string TmOnlnEd { get; set; }

        /// <summary>
        /// オンライン稼働異常フラグ
        /// </summary>
        public string FlOnlnFail { get; set; }

        /// <summary>
        /// オンライン終日停止フラグ
        /// </summary>
        public string FlOnlnStop { get; set; }

        /// <summary>
        /// データ作成日時
        /// </summary>
        public string DtSakusei { get; set; }

        /// <summary>
        /// テータ更新日時
        /// </summary>
        public string DtKosin { get; set; }

        /// <summary>
        /// データ作成ユーザーID
        /// </summary>
        public string CdSksisya { get; set; }

        /// <summary>
        /// データ更新ユーザーID
        /// </summary>
        public string CdKsnsya { get; set; }

        /// <summary>
        /// データ作成アプリＩＤ
        /// </summary>
        public string CdSksikino { get; set; }

        /// <summary>
        /// データ更新アプリＩＤ
        /// </summary>
        public string CdKsnkino { get; set; }
    }

    public class BC9L09906OmtnsScheduleModel
    {
        /// <summary>
        /// 会社コード
        /// </summary>
        public string CdKaisya { get; set; }

        /// <summary>
        /// オンライン終了日
        /// </summary>
        public string DtOnlnEd { get; set; }

        /// <summary>
        /// オンライン終了時間
        /// </summary>
        public string TmOnlnEd { get; set; }

        /// <summary>
        /// オンライン稼働異常フラグ
        /// </summary>
        public string FlOnlnFail { get; set; }

        /// <summary>
        /// オンライン終日停止フラグ
        /// </summary>
        public string FlOnlnStop { get; set; }

        /// <summary>
        /// データ作成日時
        /// </summary>
        public string DtSakusei { get; set; }

        /// <summary>
        /// テータ更新日時
        /// </summary>
        public string DtKosin { get; set; }

        /// <summary>
        /// データ作成ユーザーID
        /// </summary>
        public string CdSksisya { get; set; }

        /// <summary>
        /// データ更新ユーザーID
        /// </summary>
        public string CdKsnsya { get; set; }

        /// <summary>
        /// データ作成アプリＩＤ
        /// </summary>
        public string CdSksikino { get; set; }

        /// <summary>
        /// データ更新アプリＩＤ
        /// </summary>
        public string CdKsnkino { get; set; }
    }
}

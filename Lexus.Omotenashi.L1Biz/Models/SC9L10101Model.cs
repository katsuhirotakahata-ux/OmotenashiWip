using Lexus.Omotenashi.L1DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L1Biz.Models
{
    /// <summary>
    /// SC9L10101_来店予定リストのモデルクラス
    /// </summary>
    public class SC9L10101Model
    {
        /// <summary>
        /// 会社コード
        /// </summary>
        public string CdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        public string CdTenpo { get; set; }

        /// <summary>
        /// 予約年月日
        /// </summary>
        public string DtYoyaku { get; set; }

        /// <summary>
        /// 来店予定の合計件数
        /// </summary>
        public int totalReservation { get; set; }

        /// <summary>
        /// 洗車の合計件数
        /// </summary>
        public int totalSensya { get; set; }

        /// <summary>
        /// ｻｰﾋﾞｽの合計件数
        /// </summary>
        public int totalService { get; set; }

        /// <summary>
        /// 商談の合計件数
        /// </summary>
        public int totalSyoudan { get; set; }

        /// <summary>
        /// その他の合計件数
        /// </summary>
        public int totalSonota { get; set; }

        /// <summary>
        /// 来店予定リスト
        /// </summary>
        public List<SC9L10101DTO> reservationList { get; set; }

        /// <summary>
        /// ステータスフィルター
        /// </summary>
        public List<FilterDTO> statusFilter { get; set; }

        /// <summary>
        /// 来店目的フィルター
        /// </summary>
        public List<FilterDTO> mokutekiFilter { get; set; }

        /// <summary>
        /// 入出庫区分フィルター
        /// </summary>
        public List<FilterDTO> katudoFilter { get; set; }

        /// <summary>
        /// 担当SCフィルター
        /// </summary>
        public List<FilterDTO> tantoFilter { get; set; }

        /// <summary>
        /// サービスフィルター
        /// </summary>
        public List<FilterDTO> serviceFilter { get; set; }

        /// <summary>
        /// データ更新日時
        /// </summary>
        public string DtKosin { get; set; }

        /// <summary>
        /// サービス表示区分
        /// </summary>
        public string KbService { get; set; }

        /// <summary>
        /// 来店予定(NoShow)までの間隔
        /// </summary>
        public int noShowInterval { get; set; }

        /// <summary>
        /// プッシュ通知ユーザID（[機能ID]@[会社コード][店舗コード]）
        /// </summary>
        public string PushUserId { get; set; }

        /// <summary>
        /// 洗車管理有無区分
        /// </summary>
        public string KbWashManage { get; set; }

        /// <summary>
        /// 重要メモ表示区分
        /// </summary>
        public string ZyuyoFlg { get; set; }

        /// <summary>
        /// CSV最大出力期間
        /// </summary>
        public int CsvMaxOutputDate { get; set; }

        /// <summary>
        /// 逆転メッセージ
        /// </summary>
        public string GyakutenMessage { get; set; }

        /// <summary>
        /// 最大出力期間メッセージ
        /// </summary>
        public string MaxDateOverMessage { get; set; }

        ///<summary>
        /// カレンダー過去日付選択不可期間
        /// </summary>
        public string CalendarNotSelectDate { get; set; }

        ///<summary>
        /// 販売店コード
        /// </summary>
        public string CdHanbaiten { get; set; }

        /// <summary>
        /// 共通通知基板サーバ
        /// </summary>
        public string commonSvName { get; set; }
    }
}

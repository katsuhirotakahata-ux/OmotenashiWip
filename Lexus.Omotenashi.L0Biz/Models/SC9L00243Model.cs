using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using System.Collections.Generic;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 来店詳細モデル
    /// </summary>
    public class SC9L00243Model : BaseModel
    {
        /// <summary>
        /// 来店通知ID
        /// </summary>
        public decimal CdRtt { get; set; }

        /// <summary>
        /// チップNO
        /// </summary>
        public decimal ChipNo { get; set; }

        /// <summary>
        /// 戻りURL（クエリ付き）
        /// </summary>
        public string BackUrl { get; set; }

        /// <summary>
        /// 目的動作モード（1:参照、2:編集）
        /// </summary>
        public string ModeM { get; set; }

        /// <summary>
        /// 同伴者動作モード（1:参照、2:編集）
        /// </summary>
        public string ModeD { get; set; }

        /// <summary>
        /// ご用命動作モード（1:参照、2:編集）
        /// </summary>
        public string ModeG { get; set; }

        /// <summary>
        /// 申し送り作モード（1:参照、2:編集）
        /// </summary>
        public string ModeT { get; set; }

        /// <summary>
        /// 留意事項動作モード（1:参照、2:編集）
        /// </summary>
        public string ModeR { get; set; }

        /// <summary>
        /// 呈茶実績動作モード（1:参照、2:編集）
        /// </summary>
        public string ModeC { get; set; }

        /// <summary>
        /// 顧客ID
        /// </summary>
        public decimal CstmrCd { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        public decimal VclCd { get; set; }

        /// <summary>
        /// 会社コード
        /// </summary>
        public string CdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        public string CdTenpo { get; set; }
        
        /// <summary>
        /// 初期JSONデータ
        /// </summary>
        public string InitJsonData { get; set; }

        /// <summary>
        /// 初期呈茶データ
        /// </summary>
        public string InitTeicyaJsonData { get; set; }

        /// <summary>
        /// 詳細画面共通ヘッダモデル
        /// </summary>
        public OC9L00229Model DetailCommonHeader { get; set; }

        /// <summary>
        /// 予約情報
        /// </summary>
        public SC9L00243Reservation Reservation { get; set; }

        /// <summary>
        /// 来店者情報
        /// </summary>
        public SC9L00243Comstore Comstore { get; set; }

        /// <summary>
        /// 呈茶情報
        /// </summary>
        public SC9L00243Teicya Teicya { get; set; }

        /// <summary>
        /// Jsonデータ
        /// </summary>
        public SC9L00243JsonData Json { get; set; }

        /// <summary>
        /// ご用命リスト
        /// </summary>
        public GoyomeiListModel GoyomeiList { get; set; }

        /// <summary>
        /// 申し送りリスト
        /// </summary>
        public TransferOfListModel TransferOfList { get; set; }

        /// <summary>
        /// 留意事項リスト
        /// </summary>
        public CautionListModel CautionList { get; set; }
        
        /// <summary>
        /// 重要メモリスト
        /// </summary>
        public ZyuyoMemoListModel ZyuyoMemoModelList { get; set; }

        /// <summary>
        /// 次期J連携区分
        /// </summary>
        public string JikiJRenkeiKbn;

        /// <summary>
        /// 重要メモのレコードIDを含んだ次期J画面のURL
        /// </summary>
        public string ZyuyoMemoRecordJikiJUrl;

        /// <summary>
        /// 次期Jアクセス失敗時のメッセージ
        /// </summary>
        public string JikiJErrorMessage;

        /// <summary>
        /// 優先表示項目上限のエラーメッセージ
        /// </summary>
        public string LimitMessage;
    }
}
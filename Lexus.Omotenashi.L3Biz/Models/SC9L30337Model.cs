using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L3Biz.Common.Enums;

namespace Lexus.Omotenashi.L3Biz.Models
{
    /// <summary>
    /// チップデータ
    /// </summary>
    public class SC9L30337Model
    {
        #region 主キー

        /// <summary>
        /// 来店通知ID
        /// </summary>
        public decimal Id { get; set; }
        /// <summary>
        /// チップNo
        /// </summary>
        public decimal ChipNo { get; set; }

        #endregion 主キー

        /// <summary>
        /// カスタマーNO
        /// </summary>
        public decimal CustomerNo { get; set; }

        /// <summary>
        /// 名義人の顧客ID
        /// </summary>
        public decimal MCustomerNo { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        public decimal VehicleId { get; set; }

        /// <summary>
        /// チップ種別
        /// </summary>
        public string ChipType { get; set; }

        /// <summary>
        /// フロアコード
        /// </summary>
        public string FloorCode { get; set; }

        /// <summary>
        /// フロア区分
        /// </summary>
        public string FloorKb { get; set; }

        /// <summary>
        /// 店内エリアコード
        /// </summary>
        public string AreaCode { get; set; }

        /// <summary>
        /// 店内エリア区分
        /// </summary>
        public string AreaKb { get; set; }

        /// <summary>
        /// テーブルNo
        /// </summary>
        public string TableNo { get; set; }

        /// <summary>
        /// 顔画像パス
        /// </summary>
        public string ImagePath { get; set; }

        /// <summary>
        /// 名前
        /// </summary>
        public string Name { get; set; }
        
        /// <summary>
        /// 車名
        /// </summary>
        public string Vehicle { get; set; }

        /// <summary>
        /// 整理番号
        /// </summary>
        public string Number { get; set; }

        /// <summary>
        /// 応対SC社員コード
        /// </summary>
        public string ScCode { get; set; }

        /// <summary>
        /// 応対SC社員名
        /// </summary>
        public string ScName { get; set; }

        /// <summary>
        /// 特記事項
        /// </summary>
        public string Note { get; set; }

        /// <summary>
        /// 来店目的コード
        /// </summary>
        public string PurposeCode { get; set; }

        /// <summary>
        /// 来店目的名称
        /// </summary>
        public string MjPurpose { get; set; }

        /// <summary>
        /// 受付日時
        /// </summary>
        public DateTime InTime { get; set; }

        /// <summary>
        /// 検知日時
        /// </summary>
        public DateTime KentiTime { get; set; }

        /// <summary>
        /// 受付時待ち外出区分
        /// </summary>
        public string kbMatiGaisyutu { get; set; }

        /// <summary>
        /// 戻り時間
        /// </summary>
        public DateTime? RetTime { get; set; }

        /// <summary>
        /// 戻り日付
        /// </summary>
        public string DdRetTime { get; set; }

        /// <summary>
        /// 戻り時間
        /// </summary>
        public string tmRetTime { get; set; }

        /// <summary>
        /// 作業完了日時
        /// </summary>
        public DateTime? SagyoEd { get; set; }

        /// <summary>
        /// 作業完了日付
        /// </summary>
        public string DdSagyoEd { get; set; }

        /// <summary>
        /// 作業完了時間
        /// </summary>
        public string TmSagyoEd { get; set; }

        /// <summary>
        /// 引渡予定
        /// </summary>
        public DateTime? OutTime { get; set; }

        /// <summary>
        /// 作業完了日時
        /// </summary>
        public DateTime? dtWorkComp { get; set; }

        /// <summary>
        /// 作業完了フラグ
        /// </summary>
        public bool IsCompleted { get; set; }

        /// <summary>
        /// お客様名色変更フラグ
        /// </summary>
        public bool IsNameColorChanged { get; set; }

        /// <summary>
        /// 次回呈茶時間
        /// </summary>
        public DateTime? NextTeaTime { get; set; }

        /// <summary>
        /// 作業チェックフラグ
        /// </summary>
        public bool IsWork { get; set; }

        /// <summary>
        /// 作業完了(各ステータスをチェック)
        /// </summary>
        public bool WorkComp { get; set; }

        /// <summary>
        /// 作業完了チェックフラグ
        /// </summary>
        public bool IsCheckCompleted { get; set; }

        /// <summary>
        /// 作業遅延チェックフラグ
        /// </summary>
        public bool IsCheckDelayed { get; set; }

        /// <summary>
        /// 呈茶チェックフラグ
        /// </summary>
        public string IsCheckTeaTime { get; set; }

        /// <summary>
        /// 再呈茶遅延通知フラグ
        /// </summary>
        public bool IsCheckTeaTimeInfo { get; set; }

        /// <summary>
        /// 作業遅延報告通知フラグ
        /// </summary>
        public bool IsCheckDelayedInfo { get; set; }

        /// <summary>
        /// 作業完了報告通知フラグ
        /// </summary>
        public bool IsCheckCompletedInfo { get; set; }

        /// <summary>
        /// 再呈茶応対社員コード
        /// </summary>
        public string ScCodeTea { get; set; }

        /// <summary>
        /// 作業遅延報告社員コード
        /// </summary>
        public string ScCodeDelayed { get; set; }

        /// <summary>
        /// 作業完了報告社員コード
        /// </summary>
        public string ScCodeCompleted { get; set; }

        /// <summary>
        /// 整備終了実績日時
        /// </summary>
        public DateTime? MaintEndTime { get; set; }

        /// <summary>
        /// 拭き上げ終了実績日時
        /// </summary>
        public DateTime? WipeEndTime { get; set; }

        /// <summary>
        /// 再呈茶指示経過時間
        /// </summary>
        public DateTime? ElapseTimeTea { get; set; }

        /// <summary>
        /// 作業遅延経過時間
        /// </summary>
        public DateTime? ElapseTimeDelay { get; set; }

        /// <summary>
        /// 作業完了経過時間
        /// </summary>
        public DateTime? ElapseTimeComplete { get; set; }

        /// <summary>
        /// 入店日時
        /// </summary>
        public DateTime? VisitingTime { get; set; }

        /// <summary>
        /// 外出フラグ
        /// </summary>
        public bool IsOuted { get; set; }

        /// <summary>
        /// 新規お客様フラグ
        /// </summary>
        public bool IsNew { get; set; }

        /// <summary>
        /// 来店目的警告表示フラグ
        /// </summary>
        public bool IsWarningPurpose { get; set; }

        /// <summary>
        /// メモ有無
        /// </summary>
        public bool HasMemo { get; set; }

        /// <summary>
        /// メモ
        /// </summary>
        public string Memo { get; set; }

        /// <summary>
        /// 呈茶お好み
        /// </summary>
        public bool Hasfavorite { get; set; }

        /// <summary>
        /// 洗車キャンセル時間
        /// </summary>
        public bool WashCancel { get; set; }

        /// <summary>
        /// 同伴者画像リスト
        /// </summary>
        public IEnumerable<SC9L30337Companion> Companions { get; set; }

        /// <summary>
        /// 通知禁止フラグ
        /// </summary>
        public int IsNotice { get; set; }

        /// <summary>
        /// 呈茶アラート表示区分
        /// </summary>
        public string TeicyaAlertKb { get; set; }

        /// <summary>
        /// 呈茶同一エリア区分
        /// </summary>
        public string TeicyaAreaKb { get; set; }

        /// <summary>
        /// 呈茶/再呈茶アラート表示フラグ
        /// </summary>
        public string NTeicyaFlg { get; set; }

        /// <summary>
        /// 初回呈茶指示フラグ
        /// </summary>
        public string FTeicyaFlg { get; set; }

        /// <summary>
        /// 洗車管理有無区分  0:洗車なし 1:洗車あり
        /// </summary>
        public string WashManagementKb { get; set; }

        /// <summary>
        /// 完了通知区分(対象:PC&Watch) 0:通知しない 1:通知する
        /// </summary>
        public string NoticeCompletedKb { get; set; }

        /// <summary>
        /// 遅延通知区分(対象:PC&Watch) 0:通知しない 1:通知する
        /// </summary>
        public string NoticeDelayKb { get; set; }

        /// <summary>
        /// 洗車RFIDタグ情報
        /// </summary>
        public string MjTagInfo { get; set; }

        /// <summary>
        /// セルフ洗車紐づけ日時
        /// </summary>
        public string DtRfidLink { get; set; }

        /// <summary>
        /// KbLtcフラグ
        /// </summary>
        public string KbLtc { get; set; }

        /// <summary>
        /// 重要メモ表示区分
        /// </summary>
        public string ZyuyoFlg { get; set; }

        /// <summary>
        /// 最新の重要メモ
        /// </summary>
        public string ZyuyoMemo { get; set; }
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30337Model()
        {
            Companions = new List<SC9L30337Companion>();
        }
    }

    /// <summary>
    /// 同伴者データ
    /// </summary>
    public class SC9L30337Companion
    {
        /// <summary>
        /// カスタマーNO
        /// </summary>
        public decimal CustomerNo { get; set; }

        /// <summary>
        /// 顔画像パス
        /// </summary>
        public string ImagePath { get; set; }



        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30337Companion()
        {
        }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30337Companion(decimal CustomerNo, string ImagePath)
        {
            this.CustomerNo = CustomerNo;
            this.ImagePath = ImagePath;
        }
    }
}

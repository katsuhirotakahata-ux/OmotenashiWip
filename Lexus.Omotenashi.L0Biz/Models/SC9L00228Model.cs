using System;
using System.Collections.Generic;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 予約登録モデル
    /// </summary>
    public class SC9L00228Model : BaseModel
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L00228Model()
        {
            MokutekiMasterList = new List<MokutekiMasterModel>();
            OtherMokutekiMasterList = new List<OtherMokutekiMasterModel>();
            PurposeList = new List<PurposeModel>();
        }

        /// <summary>
        /// 会社コード
        /// </summary>
        public string CdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        public string CdTenpo { get; set; }

        /// <summary>
        /// 顧客ID
        /// </summary>
        public decimal CdCstmr { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        public decimal CdVcl { get; set; }

        /// <summary>
        /// 予約年月日
        /// </summary>
        public string DtYoyaku { get; set; }

        /// <summary>
        /// 予約時間
        /// </summary>
        public string TmYotei { get; set; }

        /// <summary>
        /// 予約年月日（画面初期表示時）
        /// </summary>
        public string OldDtYoyaku { get; set; }

        /// <summary>
        /// 予約時間（画面初期表示時）
        /// </summary>
        public string OldTmYotei { get; set; }

        /// <summary>
        /// 予約ID
        /// </summary>
        public decimal CdYoyaku { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        public decimal CdRtt { get; set; }

        /// <summary>
        /// チップNo
        /// </summary>
        public decimal ChipNo { get; set; }

        /// <summary>
        /// 予約画面呼び出しフラグ
        /// </summary>
        public string FgCallResave { get; set; }

        /// <summary>
        /// 詳細画面共通ヘッダモデル
        /// </summary>
        public OC9L00229Model DetailCommonHeader { get; set; }

        /// <summary>
        /// 来店目的マスタリスト
        /// </summary>
        public List<MokutekiMasterModel> MokutekiMasterList { get; set; }

        /// <summary>
        /// その他目的入力補助マスタリスト
        /// </summary>
        public List<OtherMokutekiMasterModel> OtherMokutekiMasterList { get; set; }

        /// <summary>
        /// 来店目的情報リスト
        /// </summary>
        public List<PurposeModel> PurposeList { get; set; }

        /// <summary>
        /// 時間表示間隔
        /// </summary>
        public int TimeInterval { get; set; }

        /// <summary>
        /// 洗車待ち時間
        /// </summary>
        public int WashWaitTime { get; set; }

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
        /// 車種リスト
        /// </summary>
        public List<SyameiModel> CatNameList { get; set; }

        /// <summary>
        /// 試乗車リスト
        /// </summary>
        public List<FacilityModel> TestCarList { get; set; }

        /// <summary>
        /// 試乗車予約リスト
        /// </summary>
        public List<FacilityReservationModel> TestCarReservationList { get; set; }

        /// <summary>
        /// 納車ルームリスト
        /// </summary>
        public List<FacilityModel> DeliveryCarRoomList { get; set; }

        /// <summary>
        /// 納車ルーム予約リスト
        /// </summary>
        public List<FacilityReservationModel> DeliveryCarRoomReservationList { get; set; }

        /// <summary>
        /// ラウンジリスト
        /// </summary>
        public List<FacilityModel> LoungeList { get; set; }

        /// <summary>
        /// ラウンジ予約リスト
        /// </summary>
        public List<FacilityReservationModel> LoungeReservationList { get; set; }

        /// <summary>
        /// お好み
        /// </summary>
        public string Okonomi;

        /// <summary>
        /// SMBで作成された洗車です。<br>編集する場合は、SMBを変更してください。
        /// </summary>
        public string MSG00228004 { get; set; }

        /// <summary>
        /// 優先表示項目上限のエラーメッセージ
        /// </summary>
        public string LimitMessage;

        #region 公開関数

        /// <summary>
        /// サービス飛び込みに改行コードを付けて変換
        /// </summary>
        /// <param name="MjMokuteki">目的名（サービス飛び込み）</param>
        /// <returns>画面表示用文字</returns>
        public string GetWaikInService(string MjMokuteki)
        {
            string service = MjMokuteki.Substring(0, 5) + "<br />" + MjMokuteki.Substring(5, 2);
            return service;
        }

        /// <summary>
        /// Miraieｶﾌｪに改行コードを付けて変換
        /// </summary>
        /// <param name="MjMokuteki">目的名（Miraieｶﾌｪ）</param>
        /// <returns>画面表示用文字</returns>
        public string GetMiraieCafe(string MjMokuteki)
        {
            string service = MjMokuteki.Substring(0, 6) + "<br />" + MjMokuteki.Substring(6, 3);
            return service;
        }

        /// <summary>
        /// Miraieｲﾍﾞに改行コードを付けて変換
        /// </summary>
        /// <param name="MjMokuteki">目的名（Miraieｲﾍﾞ）</param>
        /// <returns>画面表示用文字</returns>
        public string GetMiraieEvent(string MjMokuteki)
        {
            string service = MjMokuteki.Substring(0, 6) + "<br />" + MjMokuteki.Substring(6, 3);
            return service;
        }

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

        #endregion
    }
}

using System;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L3DbAccess.DTO
{
    /// <summary>
    /// お客様チップ
    /// </summary>
    public class SC9L30337_DTO
    {
    }

    #region お客様チップ情報
    /// <summary>
    /// お客様チップ情報
    /// </summary>
    public class CSTMR_DTO
    {
        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column("CD_RTT")]
        public decimal rttId { get; set; }

        /// <summary>
        /// 来店通知の名義人の顧客ID
        /// </summary>
        [Column("CD_MCSTMR")]
        public decimal cdMCstmr { get; set; }

        /// <summary>
        /// お客様名称
        /// </summary>
        [Column("KJ_OKYAKUM")]
        public string mjOkyaku { get; set; }

        /// <summary>
        /// 新規フラグ
        /// </summary>
        [Column("FG_NEW")]
        public string flNew { get; set; }

        /// <summary>
        /// 車種
        /// </summary>
        [Column("MJ_SYASYU")]
        public string mjSyasyu { get; set; }

        /// <summary>
        /// 登録No
        /// </summary>
        [Column("NO_NOSEIRI")]
        public string noSeiri { get; set; }

        /// <summary>
        /// 応対SCコード
        /// </summary>
        [Column("CD_OUTAISC")]
        public string cdOutaiSc { get; set; }

        /// <summary>
        /// 応対SC社員名称
        /// </summary>
        [Column("KJ_SYAINMEI")]
        public string mjOutaiSc { get; set; }

        /// <summary>
        /// 特記事項
        /// </summary>
        [Column("NOTE")]
        public string mjNote { get; set; }

        /// <summary>
        /// 来店目的
        /// </summary>
        [Column("CD_UMOKUTEKI")]
        public string cdUMokuteki { get; set; }

        /// <summary>
        /// 来店目的名称
        /// </summary>MJ_UMOKUTEKI
        [Column("MJ_UMOKUTEKI")]
        public string mjUMokuteki { get; set; }

        /// <summary>
        /// 受付日時
        /// </summary>
        [Column("DT_UKETSIKE")]
        public DateTime dtUketuke { get; set; }

        /// <summary>
        /// 検知日時
        /// </summary>
        [Column("DT_KENTI")]
        public DateTime dtKenti { get; set; }

        /// <summary>
        /// 外出戻り日時
        /// </summary>
        [Column("DT_GMODORI")]
        public DateTime? dtGmodori { get; set; }

        /// <summary>
        /// 外出フラグ
        /// </summary>
        [Column("FL_RETURN")]
        public string flReturn { get; set; }

        /// <summary>
        /// 受付時待ち外出区分
        /// </summary>
        [Column("KB_UMATIGAISYUTU")]
        public string kbMatiGaisyutu { get; set; }

        /// <summary>
        /// 戻り日
        /// </summary>
        [Column("DD_UMODORI")]
        public string ddUModori { get; set; }
        
        /// <summary>
        /// 作業完了日付
        /// </summary>
        [Column("DD_SGYOED")]
        public string DdSagyoEd { get; set; }

        /// <summary>
        /// 作業完了時間
        /// </summary>
        [Column("TM_SGYOED")]
        public string TmSagyoEd { get; set; }

        /// <summary>
        /// 戻り時間
        /// </summary>
        [Column("TM_UMODORI")]
        public string tmUModori { get; set; }

        /// <summary>
        /// 引き渡し日
        /// </summary>
        [Column("DD_HKYOTEI")]
        public string ddHkyotei { get; set; }

        /// <summary>
        /// 引き渡し時間
        /// </summary>
        [Column("TM_HKYOTEI")]
        public string tmHkyotei { get; set; }

        /// <summary>
        /// 作業完了時間
        /// </summary>
        [Column("DT_WORKCOMP")]
        public DateTime? dtWorkComp { get; set; }

        /// <summary>
        /// サービス/洗車ありフラグ
        /// </summary>
        [Column("FL_WORK")]
        public string flWork { get; set; }

        /// <summary>
        /// 顧客文字
        /// </summary>
        [Column("CSTMR_COLOR")]
        public string cstmrColor { get; set; }

        /// <summary>
        /// チップの顧客ID
        /// </summary>
        [Column("CD_CCSTMR")]
        public decimal cdCCstmr { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        [Column("CD_VCL")]
        public decimal cdVcl { get; set; }

        /// <summary>
        /// チップ区分
        /// </summary>
        [Column("KB_RCHIP")]
        public string kbChip { get; set; }

        /// <summary>
        /// チップ番号
        /// </summary>
        [Column("NO_RCHIP")]
        public decimal noChip { get; set; }

        /// <summary>
        /// チップの画像
        /// </summary>
        [Column("MJ_SKAOIMG")]
        public string mjKaoImage { get; set; }

        /// <summary>
        /// 呈茶指示区分
        /// </summary>
        [Column("KB_TSIJI")]
        public string kbTSiji { get; set; }

        /// <summary>
        /// 次回呈茶日時
        /// </summary>
        [Column("DT_NTEICYA")]
        public DateTime? dtNextTeicya { get; set; }

        /// <summary>
        /// フロアコード
        /// </summary>
        [Column("CD_TFLOOR")]
        public string cdTFloor { get; set; }

        /// <summary>
        /// エリアコード
        /// </summary>
        [Column("CD_TAREA")]
        public string cdTArea { get; set; }

        /// <summary>
        /// エリア区分
        /// </summary>
        [Column("KB_TAREA")]
        public string kbTArea { get; set; }

        /// <summary>
        /// テーブルNo
        /// </summary>
        [Column("CD_TABLENO")]
        public string cdTableNo { get; set; }

        /// <summary>
        /// 呈茶アラート表示区分
        /// </summary>
        [Column("KB_TEICYAALERT")]
        public string kbTeicyaAlert { get; set; }

        /// <summary>
        /// 呈茶同一エリア区分
        /// </summary>
        [Column("KB_TEICYAAREA")]
        public string kbTeicyaArea { get; set; }

        /// <summary>
        /// 呈茶/再呈茶アラート表示フラグ 
        /// </summary>
        [Column("FL_NTEICYA")]
        public string flNTeicya { get; set; }

        /// <summary>
        /// 初回呈茶指示フラグ
        /// </summary>
        [Column("FL_FTEICYA")]
        public string flFTeicya { get; set; }

        /// <summary>
        /// 同伴者
        /// </summary>
        [Column("COMPANION_CNT")]
        public int companion { get; set; }

        /// <summary>
        /// 呈茶不要フラグ
        /// </summary>
        [Column("TEICYA_HUYO")]
        public string fuyoTeicya { get; set; }

        /// <summary>
        /// 作業遅延フラグ確認
        /// </summary>
        [Column("KB_YOTEI")]
        public string kbWorkDealy { get; set; }

        /// <summary>
        /// 作業完了フラグ確認
        /// </summary>
        [Column("KB_KANRYO")]
        public string kbWorkComp { get; set; }

        /// <summary>
        /// 再呈茶遅延通知フラグ
        /// </summary>
        [Column("FL_TSIJI")]
        public string flTSiji { get; set; }

        /// <summary>
        /// 再呈茶応対社員コード
        /// </summary>
        [Column("CD_TSIJISC")]
        public string cdTSijiSc { get; set; }

        /// <summary>
        /// 作業遅延報告通知フラグ
        /// </summary>
        [Column("FL_WDELAYPH")]
        public string flWDelayPh { get; set; }

        /// <summary>
        /// 作業遅延報告社員コード
        /// </summary>
        [Column("CD_WDELAYSC")]
        public string cdWDelaySc { get; set; }

        /// <summary>
        /// 作業完了報告通知フラグ
        /// </summary>
        [Column("FL_WCOMPPH")]
        public string flWCompPh { get; set; }

        /// <summary>
        /// 作業完了報告社員コード
        /// </summary>
        [Column("CD_WCOMPSC")]
        public string cdWCompSc { get; set; }

        /// <summary>
        /// 整備終了実績日時
        /// </summary>
        [Column("DT_MAINTED")]
        public DateTime? dtMaintEd { get; set; }

        /// <summary>
        /// 洗車終了実績日時
        /// </summary>
        [Column("DT_WIPEED")]
        public DateTime? dtWipeEd { get; set; }

        /// <summary>
        /// 申し送り有無
        /// </summary>
        [Column("CD_TODOID")]
        public int CdTodoId { get; set; }

        /// <summary>
        /// 申し送り事項
        /// </summary>
        [Column("MJ_MOUSI")]
        public string MjMousi { get; set; }

        /// <summary>
        /// 呈茶お好み
        /// </summary>
        [Column("MJ_RTMEMO")]
        public string MjRtMemo { get; set; }

        /// <summary>
        /// 整備ステータス
        /// </summary>
        [Column("CD_MAINTSTAT")]
        public string cdMainteStatus { get; set; }

        /// <summary>
        /// 洗車ステータス
        /// </summary>
        [Column("CD_WASHSTAT")]
        public string cdWashStatus { get; set; }

        /// <summary>
        /// 拭上ステータス
        /// </summary>
        [Column("CD_WIPESTAT")]
        public string cdWipeStatus { get; set; }

        /// <summary>
        /// 洗車キャンセル日
        /// </summary>
        [Column("DT_WASHCANCEL")]
        public DateTime? dtWashCancel { get; set; }


        /// <summary>
        /// 通知禁止 
        /// </summary>
        [Column("FG_TUTIKINSI")]
        public int IsNotice { get; set; }

        /// <summary>
        /// 洗車RFIDタグ情報
        /// </summary>
        [Column("MJ_TAGINFO")]
        public string MjTagInfo { get; set; }

        /// <summary>
        /// セルフ洗車紐づけ日時
        /// </summary>
        [Column("DT_RFIDLINK")]
        public string DtRfidLink { get; set; }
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
        public CSTMR_DTO()
        {
        }
    }
    #endregion

    #region 同伴者情報
    /// <summary>
    /// 同伴者データ
    /// </summary>
    public class COMPANION_DTO
    {
        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column("CD_RTT")]
        public decimal CdRtt { get; set; }

        /// <summary>
        /// カスタマーNO
        /// </summary>
        [Column("CD_CSTMR")]
        public decimal cdCstmr { get; set; }

        /// <summary>
        /// 顔画像パス
        /// </summary>
        [Column("MJ_SKAOIMG")]
        public string MjSkaoImg { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public COMPANION_DTO()
        {
        }
    }
    #endregion
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L3Biz.Models
{
    /// <summary>
    /// 顧客情報を保持するデータクラス
    /// </summary>
    public class IC9L30329CustomerInfoData
    {
        /// <summary>
        /// 顧客ID
        /// </summary>
        [Column("CD_CSTMR")]
        public string CustomerID { get; set; }

        /// <summary>
        /// 顧客表示名称（姓ｶﾅ）
        /// </summary>
        [Column("KN_OKYAKUSE")]
        public string DispNameKanaSei { get; set; }

        /// <summary>
        /// 顧客表示名称（名ｶﾅ）
        /// </summary>
        [Column("KN_OKYAKUME")]
        public string DispNameKanaMei { get; set; }

        /// <summary>
        /// 顧客表示名称（漢字）
        /// </summary>
        [Column("KJ_OKYAKUM")]
        public string DispNameKanji { get; set; }

        /// <summary>
        /// 新規フラグ
        /// </summary>
        [Column("FG_NEW")]
        public string NewFlg { get; set; }

        /// <summary>
        /// 担当SC名
        /// </summary>
        [Column("KJ_TANSCMEI")]
        public string TantoSCMei { get; set; }

        /// <summary>
        /// 担当TS名
        /// </summary>
        [Column("KJ_MEKA")]
        public string TantoTSMei { get; set; }

        /// <summary>
        /// 担当SCコード
        /// </summary>
        [Column("CD_STAFF")]
        public string TantoSCCd { get; set; }

        /// <summary>
        /// 担当SCペア名
        /// </summary>
        [Column("KJ_TANSCPMEI")]
        public string TantoSCPMei { get; set; }

        /// <summary>
        /// 顔画像
        /// </summary>
        [Column("MJ_SKAOIMG")]
        public string KaoImag { get; set; }

        /// <summary>
        /// 特記事項
        /// </summary>
        [Column("TOKKIJIKO")]
        public string TokkiJiko { get; set; }

        /// <summary>
        /// 留意事項
        /// </summary>
        [Column("MJ_RYUUI")]
        public string Ryui { get; set; }

        /// <summary>
        /// ご用命
        /// </summary>
        [Column("MJ_SNTAGYME")]
        public string Goyomei { get; set; }

        /// <summary>
        /// メモ
        /// </summary>
        [Column("MJ_MOUSI")]
        public string MjMemo { get; set; }

        /// <summary>
        /// 来店目的
        /// </summary>
        [Column("MJ_UMOKUTEKI")]
        public string MokutekiMei { get; set; }

        /// <summary>
        /// 名義人
        /// </summary>
        [Column("VCL_CUSTOMR")]
        public decimal vclCustomr { get; set; }

        /// <summary>
        /// 代車
        /// </summary>
        [Column("MJ_DAISYAME")]
        public string Daisyame { get; set; }


        /// <summary>
        /// 呈茶日時（最新）
        /// </summary>
        [Column("DT_TJISSEKI")]
        public DateTime? TJisseki { get; set; }

        /// <summary>
        /// 呈茶メモ
        /// </summary>
        [Column("MJ_RTMEMO")]
        public string RTMemo { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        [Column("CD_VCL")]
        public decimal cdVcl { get; set; }

        /// <summary>
        /// 車両名
        /// </summary>
        [Column("MJ_SYASYU")]
        public string mjSyasyu { get; set; }

        /// <summary>
        /// 車両カラー名称
        /// </summary>
        [Column("MJ_COLOR")]
        public string mjColor { get; set; }

        /// <summary>
        /// 登録ＮＯ整理番号
        /// </summary>
        [Column("NO_NOSEIRI")]
        public string noNoseiri { get; set; }

        /// <summary>
        /// 予約年月日
        /// </summary>
        [Column("DT_YOYAKU")]
        public string DtYoyaku { get; set; }

        /// <summary>
        /// 予約時間
        /// </summary>
        [Column("TM_YOTEI")]
        public string TmYoyaku { get; set; }

        /// <summary>
        /// 整備ステータス
        /// </summary>
        [Column("CD_MAINTSTAT")]
        public string cdSttsmaint { get; set; }

        /// <summary>
        /// 洗車ステータス
        /// </summary>
        [Column("CD_WASHSTAT")]
        public string cdSttswash { get; set; }

        /// <summary>
        /// 拭き上げステータス
        /// </summary>
        [Column("CD_WIPESTAT")]
        public string cdSttswipe { get; set; }

        /// <summary>
        /// 受付時来店目的コード
        /// </summary>
        [Column("CD_UMOKUTEKI")]
        public string Mokuteki { get; set; }

        /// <summary>
        /// 作業開始年月日
        /// </summary>
        [Column("DD_SGYOST")]
        public string ddSgyostart { get; set; }

        /// <summary>
        /// 作業開始時間
        /// </summary>
        [Column("TM_SGYOST")]
        public string tmSgyostart { get; set; }

        /// <summary>
        /// 作業完了年月日
        /// </summary>
        [Column("DD_SGYOED")]
        public string ddSgyoend { get; set; }

        /// <summary>
        /// 作業完了時間
        /// </summary>
        [Column("TM_SGYOED")]
        public string tmSgyoend { get; set; }

        /// <summary>
        /// 受付時待ち外出区分
        /// </summary>
        [Column("KB_UMATIGAISYUTU")]
        public string kbUmatigaisyutu { get; set; }

        // おもてなし-1278 add start
        /// <summary>
        /// 休憩外出区分
        /// </summary>
        [Column("FG_KYUKEIGAISYUTU")]
        public string fgKyukeigaisyutu { get; set; }
        // おもてなし-1278 add end

        /// <summary>
        /// 戻り予定年月日
        /// </summary>
        [Column("DD_UMODORI")]
        public string ddUmodori { get; set; }

        /// <summary>
        /// 戻り予定時間
        /// </summary>
        [Column("TM_UMODORI")]
        public string tmUmodori { get; set; }

        /// <summary>
        /// 引渡日時(受付)
        /// </summary>
        [Column("DD_UHKYOTEI")]
        public string ddUHkyotei { get; set; }

        /// <summary>
        /// 引渡時間(受付)
        /// </summary>
        [Column("TM_UHKYOTEI")]
        public string tmUHkyotei { get; set; }

        /// <summary>
        /// 引渡日時(予約)
        /// </summary>
        [Column("DD_YHKYOTEI")]
        public string ddYHkyotei { get; set; }

        /// <summary>
        /// 引渡時間(予約)
        /// </summary>
        [Column("TM_YHKYOTEI")]
        public string tmYHkyotei { get; set; }

        /// <summary>
        /// 駐車エリアコード
        /// </summary>
        [Column("CD_PAREA")]
        public string cdPArea { get; set; }

        /// <summary>
        /// その他ご用命
        /// </summary>
        [Column("MJ_SNTAGYME")]
        public string MjGoyomei { get; set; }

        /// <summary>
        /// 入出庫区分
        /// </summary>
        [Column("CD_NYUSYUKKO")]
        public string CdNyusyukko { get; set; }

        /// <summary>
        /// SMB予約ID
        /// </summary>
        [Column("CD_SMBYOYAKU")]
        public string CdSmbyoyaku { get; set; }

        /// <summary>
        /// 洗車リスト削除指定日時
        /// </summary>
        [Column("DT_DISABLED")]
        public DateTime? DtWashDisabled { get; set; }

        /// <summary>
        /// 作業完了前通知年月日(YYYYMMDDHHMM)
        /// </summary>
        public string WorkCompletionBeforeTime { get; set; }

        /// <summary>
        /// 呈茶情報リスト
        /// </summary>
        public List<IC9L30329DrinkCustomerInfo> DrinkCustomerInfo { get; set; }

        /// <summary>
        /// 呈茶実績
        /// </summary>
        public List<IC9L30329DrinkInfoData> DrinkInfoDataList { get; set; }

        /// <summary>
        /// サービス表示区分(設定値マスタ)
        /// </summary>
        public string KbServiceDisp { get; set; }

        public IC9L30329CustomerInfoData()
        {
            DrinkCustomerInfo = new List<IC9L30329DrinkCustomerInfo>();
        }

        /// <summary>
        /// ロケーション
        /// </summary>
        public string CarLocation { get; set; }

        /// <summary>
        /// セルフ洗車フラグ
        /// </summary>
        public string SelfCarWashFlg { get; set; }
        /// <summary>
        /// LTCフラグ
        /// </summary>
        public string LtcFlg { get; set; }

        /// <summary>
        /// 重要メモ
        /// </summary>
        public string JuyoMemo { get; set; }

        /// <summary>
        /// 重要メモ複数存在フラグ
        /// </summary>
        public string FgJms { get; set; }
        /// <summary>
        /// 車両画像
        /// </summary>
        [Column("MJ_VCLPICNM")]
        public string Vclpicnm { get; set; }    }

    /// <summary>
    /// 呈茶情報リスト
    /// </summary>
    public class IC9L30329DrinkCustomerInfo
    {
        /// <summary>
        /// 顧客ID
        /// </summary>
        [Column("CD_CSTMR")]
        public decimal CdCstmr { get; set; }

        /// <summary>
        /// お客様カナ姓
        /// </summary>
        [Column("KN_OKYAKUSE")]
        public string KnOkyakuse { get; set; }

        /// <summary>
        /// お客様カナ名
        /// </summary>
        [Column("KN_OKYAKUME")]
        public string KnOkyakume { get; set; }

        /// <summary>
        /// お客さま名漢字
        /// </summary>
        [Column("KJ_OKYAKUM")]
        public string KjOkyakum { get; set; }

        /// <summary>
        /// 顔画像URL
        /// </summary>
        [Column("MJ_SSKAOIMG")]
        public string MjSskaoimg { get; set; }

        /// <summary>
        /// 続柄区分
        /// </summary>
        [Column("KB_ZOKUGARA")]
        public string KbZokugara { get; set; }

        /// <summary>
        /// 呈茶実績
        /// </summary>
        public List<IC9L30329DrinkInfoData> DrinkInfoDataList { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public IC9L30329DrinkCustomerInfo()
        {
            DrinkInfoDataList = new List<IC9L30329DrinkInfoData>();
        }
    }

    /// <summary>
    /// 呈茶履歴を保持するデータクラス
    /// </summary>
    public class IC9L30329DrinkInfoData
    {
        /// <summary>
        /// 呈茶日時
        /// </summary>
        [Column("DT_TEICYA")]
        public DateTime TeicyaDate { get; set; }

        /// <summary>
        /// ドリンク名
        /// </summary>
        [Column("MJ_DNAMEA")]
        public string DrinkName { get; set; }


        /// <summary>
        /// ドリンク名2(呈茶2個目)
        /// </summary>
        [Column("MJ_DNAMEA2")]
        public string DrinkName2 { get; set; }
    }
}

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
        /// お客様姓カナ
        /// </summary>
        [Column("KN_OKYAKUSE")]
        public string OkyakuSei { get; set; }

        /// <summary>
        /// お客様名カナ
        /// </summary>
        [Column("KN_OKYAKUME")]
        public string OkyakuMei { get; set; }

        /// <summary>
        /// 使用者姓カナ
        /// </summary>
        [Column("KN_SIYOSEI")]
        public string SiyosyaSei { get; set; }

        /// <summary>
        /// 使用者名カナ
        /// </summary>
        [Column("KN_SIYOMEI")]
        public string SiyosyaMei { get; set; }

        /// <summary>
        /// 担当SC名
        /// </summary>
        [Column("KJ_TANSCMEI")]
        public string TantoSCMei { get; set; }

        /// <summary>
        /// 担当SCペア名
        /// </summary>
        [Column("KJ_TANSCPMEI")]
        public string TantoSCPMei { get; set; }

        /// <summary>
        /// 受付ステータス
        /// </summary>
        [Column("CD_UKEST")]
        public string UketsukeStatus { get; set; }

        /// <summary>
        /// 受付時来店目的コード
        /// </summary>
        [Column("CD_UMOKUTEKI")]
        public string Mokuteki { get; set; }

        /// <summary>
        /// 受付時来店目的名称
        /// </summary>
        [Column("MJ_UMOKUTEKI")]
        public string MokutekiMei { get; set; }

        /// <summary>
        /// 受付時待ち外出区分
        /// </summary>
        [Column("KB_UMATIGAISYUTU")]
        public string kbUmatigaisyutu { get; set; }

        /// <summary>
        /// 受付時戻り予定時間
        /// </summary>
        [Column("TM_UMODORI")]
        public string tmUmodori { get; set; }

        /// <summary>
        /// 引渡時間
        /// </summary>
        [Column("TM_HKYOTEI")]
        public string tmHkyotei { get; set; }

        /// <summary>
        /// 顔画像
        /// </summary>
        [Column("MJ_SKAOIMG")]
        public string KaoImag { get; set; }

        /// <summary>
        /// 留意事項
        /// </summary>
        [Column("MJ_RYUUI")]
        public string Ryui { get; set; }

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
        /// 商談メモ
        /// </summary>
        [Column("SYODAN_MEMO")]
        public string SDMemo { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        [Column("CD_VCL")]
        public decimal cdVcl { get; set; }

        /// <summary>
        /// 車種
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
        /// 車両ステータス
        /// </summary>
        [Column("CD_STTSWORK")]
        public string cdSttswork { get; set; }

        /// <summary>
        /// 駐車エリアコード
        /// </summary>
        [Column("CD_PAREA")]
        public string cdPArea { get; set; }

        /// <summary>
        /// 引渡日
        /// </summary>
        [Column("RECV_DATE")]
        public string recvDate { get; set; }

        /// <summary>
        /// 引渡時間
        /// </summary>
        [Column("RECV_TIME")]
        public string recvTime { get; set; }

        /// <summary>
        /// 作業終了日時
        /// </summary>
        [Column("TM_SGYOED")]
        public string tmSgyoend { get; set; }

        /// <summary>
        /// 呈茶実績
        /// </summary>
        public List<IC9L30329DrinkInfoData> DrinkInfoDataList { get; set; }

        /// <summary>
        /// 予約情報
        /// </summary>
        public List<ReservationModel> Reservation { get; set; }

        /// <summary>
        /// 入出庫区分名称リスト
        /// </summary>
        public List<IC9L30329NyusyukkoData> Nyusyukko { get; set; }

        public IC9L30329CustomerInfoData() 
        {
            this.Reservation = new List<ReservationModel>();
            this.Nyusyukko = new List<IC9L30329NyusyukkoData>();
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
    }

    /// <summary>
    /// 入出庫区分のリストを保持するデータクラス
    /// </summary>
    public class IC9L30329NyusyukkoData
    {
        /// <summary>
        /// 入出庫区分
        /// </summary>
        [Column("CD_NYUSYUKKO")]
        public string cdNyusyukko { get; set; }

        /// <summary>
        /// 入出庫区分名称
        /// </summary>
        [Column("MJ_NYUSYUKKO")]
        public string mjNyusyukko { get; set; }
    }


}

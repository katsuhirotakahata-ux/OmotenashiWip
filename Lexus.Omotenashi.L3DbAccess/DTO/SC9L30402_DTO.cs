using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L3DbAccess.DTO
{
    public class SC9L30402_DTO
    {
        public class AreaInfo
        {
            /// <summary>
            /// エリア名称
            /// </summary>
            [Column("MJ_PANAMEP")]
            public string AreaName { get; set; }
            /// <summary>
            /// エリアコード
            /// </summary>
            [Column("CD_PAREA")]
            public string PAreaCd { get; set; }
            /// <summary>
            /// エリア区分
            /// </summary>
            [Column("KB_PAREA")]
            public string PAreaKb { get; set; }
            /// <summary>
            /// キャパシティ表示区分
            /// </summary>
            [Column("KB_DISPCAPA")]
            public string DispCapa { get; set; }
            /// <summary>
            /// 駐車場キャパシティ
            /// </summary>
            [Column("NU_CAPACITY")]
            public int Capacity { get; set; }
            /// <summary>
            /// 駐車不可台数
            /// </summary>
            [Column("NU_DISABLE")]
            public int DisableAmount { get; set; }
            /// <summary>
            /// 表示順
            /// </summary>
            [Column("NU_PAREAORD")]
            public int DispOrder { get; set; }
        }

        public class VehicleData
        {
            #region TVWL306T
            /// <summary>
            /// 来店通知ID
            /// </summary>
            [Column("CD_RTT")]
            public decimal CdRtt { get; set; }
            /// <summary>
            /// 車両ID
            /// </summary>
            [Column("CD_VCL")]
            public decimal VehicleId { get; set; }
            /// <summary>
            /// 駐車場エリアID
            /// </summary>
            [Column("CD_PAREA")]
            public string PAreaCd { get; set; }
            /// <summary>
            /// 作業ステータス
            /// </summary>
            [Column("CD_STTSWORK")]
            public string WorkStatus { get; set; }
            /// <summary>
            /// 回送ステータス
            /// </summary>
            [Column("KB_KAISOST")]
            public string KaisoStatus { get; set; }
            /// <summary>
            /// 回送指示日時
            /// </summary>
            [Column("DT_KSIJI")]
            public DateTime KaisoSijiDate { get; set; }
            /// <summary>
            /// 回送社員コード
            /// </summary>
            [Column("CD_KASYAIN")]
            public string KaisoSyain { get; set; }
            #endregion

            #region TVWL310T
            /// <summary>
            /// 退店日時
            /// </summary>
            [Column("DD_TAITEN")]
            public DateTime? DdTaiten { get; set; }
            #endregion

            #region TVWL301M
            /// <summary>
            /// 店内エリア区分
            /// </summary>
            [Column("KB_TAREA")]
            public string TAreaKb { get; set; }
            #endregion

            #region TVWL225T
            /// <summary>
            /// 車両モデル
            /// </summary>
            [Column("MJ_SYASYU")]
            public string CarModel { get; set; }
            /// <summary>
            /// 車色
            /// </summary>
            [Column("MJ_COLOR")]
            public string CarColor { get; set; }
            /// <summary>
            /// 整理番号
            /// </summary>
            [Column("NO_NOSEIRI")]
            public string CarNumber { get; set; }
            /// <summary>
            /// 使用者名同一フラグ
            /// </summary>
            [Column("KB_ONAJI")]
            public string IsSameCustomer { get; set; }
            /// <summary>
            /// お客様名漢字
            /// </summary>
            [Column("KJ_OKYAKUM")]
            public string KjOkyakum { get; set; }
            /// <summary>
            /// お客様姓
            /// </summary>
            [Column("KN_OKYAKUSE")]
            public string CustomerSei { get; set; }
            /// <summary>
            /// お客様名
            /// </summary>
            [Column("KN_OKYAKUME")]
            public string CustomerMei { get; set; }
            /// <summary>
            /// 使用者姓
            /// </summary>
            [Column("KN_SIYOSEI")]
            public string UserSei { get; set; }
            /// <summary>
            /// 使用者名
            /// </summary>
            [Column("KN_SIYOMEI")]
            public string UserMei { get; set; }
            /// <summary>
            /// 来店通知来店目的
            /// </summary>
            [Column("MJ_RTMOKUTEKI")]
            public string Rtmokuteki { get; set; }
            /// <summary>
            /// 受付来店目的
            /// </summary>
            [Column("MJ_UMOKUTEKI")]
            public string Umokuteki { get; set; }
            /// <summary>
            /// 戻り予定日
            /// </summary>
            [Column("DD_UMODORI")]
            public string ReturnDate { get; set; }
            /// <summary>
            /// 戻り予定時間
            /// </summary>
            [Column("TM_UMODORI")]
            public string ReturnTime { get; set; }

            #endregion
            #region TVWL101T
            /// <summary>
            /// 来店目的コード
            /// </summary>
            [Column("CD_NYUSYUKKO")]
            public string MokutekiCode { get; set; }
            /// <summary>
            /// 入出庫区分コード
            /// </summary>
            [Column("CD_NYUSYUKKO")]
            public string NyusyukkoCode { get; set; }
            #endregion
        }

        public class KaisoData
        {
            #region TVWL306T
            /// <summary>
            /// 車両ID
            /// </summary>
            [Column("CD_VCL")]
            public decimal VehicleId { get; set; }
            /// <summary>
            /// 駐車場エリアID
            /// </summary>
            [Column("CD_PAREA")]
            public string PAreaCd { get; set; }
            /// <summary>
            /// 作業ステータス
            /// </summary>
            [Column("CD_STTSWORK")]
            public string WorkStatus { get; set; }
            /// <summary>
            /// 回送ステータス
            /// </summary>
            [Column("KB_KAISOST")]
            public string KaisoStatus { get; set; }

            /// <summary>
            /// 回送指示日時
            /// </summary>
            [Column("DT_KSIJI")]
            public DateTime KaisoSijiDate { get; set; }

            /// <summary>
            /// 回送社員コード
            /// </summary>
            [Column("CD_KASYAIN")]
            public string KaisoSyain { get; set; }
            #endregion

            #region TVWL225T
            /// <summary>
            /// 車両モデル
            /// </summary>
            [Column("MJ_SYASYU")]
            public string CarModel { get; set; }
            /// <summary>
            /// 車色
            /// </summary>
            [Column("MJ_COLOR")]
            public string CarColor { get; set; }
            /// <summary>
            /// 整理番号
            /// </summary>
            [Column("NO_NOSEIRI")]
            public string CarNumber { get; set; }
            /// <summary>
            /// お客様姓
            /// </summary>
            [Column("KN_OKYAKUSE")]
            public string CustomerSei { get; set; }
            /// <summary>
            /// お客様名
            /// </summary>
            [Column("KN_OKYAKUME")]
            public string CustomerMei { get; set; }
            /// <summary>
            /// 使用者姓
            /// </summary>
            [Column("KN_SIYOSEI")]
            public string UserSei { get; set; }
            /// <summary>
            /// 使用者名
            /// </summary>
            [Column("KN_SIYOMEI")]
            public string UserMei { get; set; }
            /// <summary>
            /// 来店目的
            /// </summary>
            [Column("MJ_UMOKUTEKI")]
            public string Purpose { get; set; }
            /// <summary>
            /// 戻り予定日
            /// </summary>
            [Column("DD_UMODORI")]
            public string ReturnDate { get; set; }
            /// <summary>
            /// 戻り予定時間
            /// </summary>
            [Column("TM_UMODORI")]
            public string ReturnTime { get; set; }
            #endregion
        }
    }
}

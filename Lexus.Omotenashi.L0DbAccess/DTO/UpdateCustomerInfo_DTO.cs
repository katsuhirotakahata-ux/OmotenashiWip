using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    public class UpdateCustomerInfo_DTO
    {
        /// <summary>
        /// 顧客ID
        /// </summary>
        [Column("CD_CSTMR")]
        public string CustomerID { get; set; }

        /// <summary>
        /// 店内エリアコード
        /// </summary>
        [Column("CD_TAREA")]
        public string TAreaCd { get; set; }

        /// <summary>
        /// テーブルNo
        /// </summary>
        [Column("CD_TABLENO")]
        public string TableNo { get; set; }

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
        /// 受付時来店目的コード
        /// </summary>
        [Column("CD_UMOKUTEKI")]
        public string Mokuteki { get; set; }

        /// <summary>
        /// 顔画像
        /// </summary>
        [Column("MJ_SKAOIMG")]
        public string KaoImag { get; set; }

        /// <summary>
        /// 留意事項フラグ
        /// </summary>
        [Column("FG_RYUUI")]
        public string RyuiFlag { get; set; }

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
        /// 車両の名義人の顧客ID
        /// </summary>
        [Column("VCL_CUSTOMR")]
        public decimal vclCustomr { get; set; }
    }
}

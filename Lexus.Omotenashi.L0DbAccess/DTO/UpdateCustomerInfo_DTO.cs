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
        /// チップ番号
        /// </summary>
        [Column("NO_RCHIP")]
        public decimal NoRChip { get; set; }

        /// <summary>
        /// 顧客ID
        /// </summary>
        [Column("CD_CSTMR")]
        public decimal? CustomerID { get; set; }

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
        /// お客様名カナ姓
        /// </summary>
        [Column("KN_OKYAKUSE")]
        public string OkyakuSei { get; set; }

        /// <summary>
        /// お客様名カナ名
        /// </summary>
        [Column("KN_OKYAKUME")]
        public string OkyakuMei { get; set; }

        /// <summary>
        /// お客さま名漢字
        /// </summary>
        [Column("KJ_OKYAKUM")]
        public string OkyakuKanji { get; set; }

        /// <summary>
        /// 新規フラグ
        /// </summary>
        [Column("FG_NEW")]
        public string newFlag { get; set; }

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
        /// 車両ID
        /// </summary>
        [Column("CD_VCL")]
        public decimal cdVcl { get; set; }

        /// <summary>
        /// 車両の名義人の顧客ID
        /// </summary>
        [Column("VCL_CUSTOMR")]
        public decimal vclCustomr { get; set; }

        /// <summary>
        /// 削除フラグ
        /// </summary>
        [Column("KB_DELETE")]
        public string kbDelete { get; set; }

        /// <summary>
        /// 退店日
        /// </summary>
        [Column("DD_TAITEN")]
        public DateTime? ddTaiten { get; set; }
    }
}

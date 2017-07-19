using Lexus.Omotenashi.Common.DbUtil.Attribute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L1DbAccess.DTO
{
    public class BatchTBSA005GDTO
    {
        //ストール予約明細DB TBSA005G

        ///<summary>
        /// 会社コード
        ///</summary>
        [Column("CD_KAISYA")]
        public string CD_KAISYA { get; set; }

        ///<summary>
        /// 店舗コード
        ///</summary>
        [Column("CD_TENPO")]
        public string CD_TENPO { get; set; }

        ///<summary>
        /// 予約ＩＤ
        ///</summary>
        [Column("NO_YOYAKUID")]
        public decimal NO_YOYAKUID { get; set; }

        ///<summary>
        /// 予約明細ＩＤ
        ///</summary>
        [Column("CD_YOYKMSAI")]
        public int CD_YOYKMSAI { get; set; }

        ///<summary>
        /// 明細枝番最大番号
        ///</summary>
        [Column("NO_MSAIEDMX")]
        public int NO_MSAIEDMX { get; set; }

        ///<summary>
        /// ＳＭＢ商品番号
        ///</summary>
        [Column("NO_SYOHIN")]
        public string NO_SYOHIN { get; set; }

        ///<summary>
        /// 定点整備コード
        ///</summary>
        [Column("CD_TEITENSB")]
        public string CD_TEITENSB { get; set; }

        ///<summary>
        /// ストール番号
        ///</summary>
        [Column("NO_STALL")]
        public int NO_STALL { get; set; }

        ///<summary>
        /// 工程区分
        ///</summary>
        [Column("KB_KOUTEI")]
        public string KB_KOUTEI { get; set; }

        ///<summary>
        /// 作業順
        ///</summary>
        [Column("NO_SAGYJUN")]
        public string NO_SAGYJUN { get; set; }

        ///<summary>
        /// 使用開始日時
        ///</summary>
        [Column("DT_SIYOST")]
        public DateTime DT_SIYOST { get; set; }

        ///<summary>
        /// 使用終了日時
        ///</summary>
        [Column("DT_SIYOED")]
        public DateTime DT_SIYOED { get; set; }

        ///<summary>
        /// 使用所要時間
        ///</summary>
        [Column("TM_SIYOTIME")]
        public string TM_SIYOTIME { get; set; }

        ///<summary>
        /// 入庫区分
        ///</summary>
        [Column("KB_NYUUKO")]
        public string KB_NYUUKO { get; set; }

        ///<summary>
        /// 更新日時	
        ///</summary>
        [Column("DT_KOSIN")]
        public DateTime DT_KOSIN { get; set; }
    }
}

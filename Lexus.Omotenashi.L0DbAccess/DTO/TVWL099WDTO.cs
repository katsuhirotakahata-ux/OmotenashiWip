using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    /// <summary> 
    /// 顧客車両取込ワークテーブルDTO
    /// </summary> 
    public class TVWL099WDTO
    {
        /// <summary>
        /// 会社コード
        /// </summary>
        [Column("CD_KAISYA")]
        public string cdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        [Column("CD_TENPO")]
        public string cdTenpo { get; set; }

        /// <summary>
        /// 連番
        /// </summary>
        [Column("CD_RNBAN")]
        public decimal cdRnban { get; set; }

        /// <summary>
        /// 陸支名称
        /// </summary>
        [Column("KJ_RIKUSIM")]
        public string kjRikusim { get; set; }

        /// <summary>
        /// 車種区分
        /// </summary>
        [Column("KB_NOSYASYU")]
        public string kbNosyasyu { get; set; }

        /// <summary>
        /// 業態コード
        /// </summary>
        [Column("CD_NOGYOTAI")]
        public string cdNogyotai { get; set; }

        /// <summary>
        /// 整理番号
        /// </summary>
        [Column("NO_NOSEIRI")]
        public string noNoseiri { get; set; }

        /// <summary>
        /// 車名
        /// </summary>
        [Column("MJ_SYAMEI")]
        public string mjSyamei { get; set; }

        /// <summary>
        /// お客さま名漢字
        /// </summary>
        [Column("KJ_OKYAKUM")]
        public string kjOkyakum { get; set; }

        /// <summary>
        /// お客様カナ姓
        /// </summary>
        [Column("KN_OKYAKUSE")]
        public string knOkyakuse { get; set; }

        /// <summary>
        /// お客様カナ名
        /// </summary>
        [Column("KN_OKYAKUME")]
        public string knOkyakume { get; set; }

        /// <summary>
        /// お好み
        /// </summary>
        [Column("MJ_OKONOMI")]
        public string mjOkonomi { get; set; }

        /// <summary>
        /// 実行済みフラグ
        /// </summary>
        [Column("KB_JIKKO")]
        public string kbJikko { get; set; }

        /// <summary>
        /// おもてなし車両ID
        /// </summary>
        [Column("CD_VCL")]
        public decimal? cdVcl { get; set; }

        /// <summary>
        /// おもてなし顧客ID
        /// </summary>
        [Column("CD_CSTMR")]
        public decimal? cdCstmr { get; set; }


        // 2018/09/06 おもてなし-一宮点導入対応 ken.takeuchi START
        /// <summary>
        /// 留意事項1
        /// </summary>
        [Column("MJ_RYUUI1")]
        public string mjRyuui1 { get; set; }

        /// <summary>
        /// 留意事項2
        /// </summary>
        [Column("MJ_RYUUI2")]
        public string mjRyuui2 { get; set; }

        /// <summary>
        /// 留意事項3
        /// </summary>
        [Column("MJ_RYUUI3")]
        public string mjRyuui3 { get; set; }

        /// <summary>
        /// 留意事項4
        /// </summary>
        [Column("MJ_RYUUI4")]
        public string mjRyuui4 { get; set; }

        /// <summary>
        /// 留意事項5
        /// </summary>
        [Column("MJ_RYUUI5")]
        public string mjRyuui5 { get; set; }
        // 2018/09/06 おもてなし-一宮点導入対応 ken.takeuchi END
    }
}

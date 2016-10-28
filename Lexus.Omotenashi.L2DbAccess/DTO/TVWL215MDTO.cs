using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L2DbAccess.DTO
{
    /// <summary> 
    /// おもてなし_顧客基本DTO
    /// </summary> 
    public class TVWL215MDTO
    {
        /// <summary>
        /// 顧客ID
        /// </summary>
        [Column("CD_CSTMR")]
        public decimal CdCstmr { get; set; }

        /// <summary>
        /// 基幹顧客ID
        /// </summary>
        [Column("CD_DCSTMR")]
        public string CdDcstmr { get; set; }

        /// <summary>
        /// 会社コード
        /// </summary>
        [Column("CD_KAISYA")]
        public string CdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        [Column("CD_TENPO")]
        public string CdTenpo { get; set; }

        /// <summary>
        /// 氏名カナ
        /// </summary>
        [Column("KN_SIMEI")]
        public string KnOkyakuse { get; set; }

        /// <summary>
        /// 姓カナ
        /// </summary>
        [Column("KN_OKYAKUSE")]
        public string KnOkyakume { get; set; }

        /// <summary>
        /// 名カナ
        /// </summary>
        [Column("KN_OKYAKUME")]
        public string KnSimei { get; set; }

        /// <summary>
        /// 氏名漢字
        /// </summary>
        [Column("KJ_SIMEI")]
        public string KjSimei { get; set; }

        /// <summary>
        /// 担当SCコード
        /// </summary>
        [Column("CD_TNTSC")]
        public string CdTntsc { get; set; }

        /// <summary>
        /// 担当SC
        /// </summary>
        [Column("KJ_TNTSC")]
        public string KjTntsc { get; set; }

        /// <summary>
        /// 電話番号
        /// </summary>
        [Column("NO_TEL")]
        public string NoTel { get; set; }

        /// <summary>
        /// 繋がり度
        /// </summary>
        [Column("MJ_TUNAGARI")]
        public string MjTunagari { get; set; }

        /// <summary>
        /// 重要度
        /// </summary>
        [Column("MJ_JUYO")]
        public string MjJuyo { get; set; }

        /// <summary>
        /// 顔登録ID
        /// </summary>
        [Column("CD_KAOTOROKU")]
        public decimal CdKaotoroku { get; set; }

        /// <summary>
        /// 顔画像(S)パス
        /// </summary>
        [Column("MJ_SKAOIMG")]
        public string MjSkaoimg { get; set; }

        /// <summary>
        /// 顔画像(L)パス
        /// </summary>
        [Column("MJ_LKAOIMG")]
        public string MjLkaoimg { get; set; }

        /// <summary>
        /// データ作成日時
        /// </summary>
        [Column("DT_SAKUSEI")]
        public DateTime DtSakusei { get; set; }

        /// <summary>
        /// テータ更新日時
        /// </summary>
        [Column("DT_KOSIN")]
        public DateTime DtKosin { get; set; }

        /// <summary>
        /// データ作成ユーザーID
        /// </summary>
        [Column("CD_SKSISYA")]
        public string CdSksisya { get; set; }

        /// <summary>
        /// データ更新ユーザーID
        /// </summary>
        [Column("CD_KSNSYA")]
        public string CdKsnsya { get; set; }

        /// <summary>
        /// データ作成アプリＩＤ
        /// </summary>
        [Column("CD_SKSIKINO")]
        public string CdSksikino { get; set; }

        /// <summary>
        /// データ更新アプリＩＤ
        /// </summary>
        [Column("CD_KSNKINO")]
        public string CdKsnkino { get; set; }

    }
}


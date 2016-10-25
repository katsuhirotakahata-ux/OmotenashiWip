using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L2DbAccess.DTO
{
    /// <summary> 
    /// 来店通知_顧客DTO
    /// </summary> 
    public class TVWL203TDTO
    {
        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column("CD_RTT")]
        public decimal CdRtt { get; set; }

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
        /// 顧客ＩＤ
        /// </summary>
        [Column("ID_CSTMR")]
        public string IdCstmr { get; set; }

        /// <summary>
        /// 顔写真
        /// </summary>
        [Column("MJ_SHASIN")]
        public string MjShasin { get; set; }

        /// <summary>
        /// お客様名カナ
        /// </summary>
        [Column("KN_MEIGIME")]
        public string KnMeigime { get; set; }

        /// <summary>
        /// お客様名漢字
        /// </summary>
        [Column("KJ_MEIGIME")]
        public string KjMeigime { get; set; }

        /// <summary>
        /// 担当SCコード
        /// </summary>
        [Column("CD_TNTSC")]
        public string CdTntsc { get; set; }

        /// <summary>
        /// 担当SC名称
        /// </summary>
        [Column("KJ_TNTSC")]
        public string KjTntsc { get; set; }

        /// <summary>
        /// 担当サービスコード
        /// </summary>
        [Column("CD_TNTSV")]
        public string CdTntsv { get; set; }

        /// <summary>
        /// 担当サービス名
        /// </summary>
        [Column("KJ_TNTSV")]
        public string KjTntsv { get; set; }

        /// <summary>
        /// 購入店舗
        /// </summary>
        [Column("MJ_KONYUTENPO")]
        public string MjKonyutenpo { get; set; }

        /// <summary>
        /// 性別
        /// </summary>
        [Column("CD_SEIBETU")]
        public string CdSeibetu { get; set; }

        /// <summary>
        /// 年代
        /// </summary>
        [Column("NU_NENDAI")]
        public decimal NuNendai { get; set; }

        /// <summary>
        /// 同伴者数_男性
        /// </summary>
        [Column("NU_DHDANSEI")]
        public decimal NuDhdansei { get; set; }

        /// <summary>
        /// 同伴者数_女性
        /// </summary>
        [Column("NU_DHJOSEI")]
        public decimal NuDhjosei { get; set; }

        /// <summary>
        /// 同伴者数_子供
        /// </summary>
        [Column("NU_DHKODOMO")]
        public decimal NuDhkodomo { get; set; }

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
        /// お客様名漢字１
        /// </summary>
        [Column("KJ_OKYAKUM1")]
        public string KjOkyakum1 { get; set; }

        /// <summary>
        /// お客様名漢字２
        /// </summary>
        [Column("KJ_OKYAKUM2")]
        public string KjOkyakum2 { get; set; }
    }
}


using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L2DbAccess.DTO
{
    /// <summary> 
    /// 来訪リストDTO
    /// </summary> 
    public class TVWL223TDTO
    {
        /// <summary>
        /// 来訪リストID
        /// </summary>
        [Column("CD_RAIHOID")]
        public decimal CdRaihoid { get; set; }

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
        /// 来店予定日時
        /// </summary>
        [Column("DT_RTYOTEI")]
        public DateTime DtRtyotei { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        [Column("CD_VCL")]
        public decimal CdVcl { get; set; }

        /// <summary>
        /// 顧客ID
        /// </summary>
        [Column("CD_CSTMR")]
        public decimal CdCstmr { get; set; }

        /// <summary>
        /// 来店目的コード
        /// </summary>
        [Column("CD_MOKUTEKI")]
        public string CdMokuteki { get; set; }

        /// <summary>
        /// 来店目的名称
        /// </summary>
        [Column("MJ_MOKUTEKI")]
        public string MjMokuteki { get; set; }

        /// <summary>
        /// 活動
        /// </summary>
        [Column("MJ_KATUDO")]
        public string MjKatudo { get; set; }

        /// <summary>
        /// 引渡予定日時
        /// </summary>
        [Column("TM_OUT")]
        public DateTime TmOut { get; set; }

        /// <summary>
        /// その他ご用命
        /// </summary>
        [Column("MJ_GOYOUMEI")]
        public string MjGoyoumei { get; set; }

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
        /// 待ち預かり区分
        /// </summary>
        [Column("KB_MATIAZUKARI")]
        public string KbMatiazukari { get; set; }

        /// <summary>
        /// ご用命
        /// </summary>
        [Column("KB_SHSVC")]
        public string KbShsvc { get; set; }

        /// <summary>
        /// 引渡希望日時
        /// </summary>
        [Column("TM_MODORI")]
        public DateTime TmModori { get; set; }

        /// <summary>
        /// 引取フラグ
        /// </summary>
        [Column("MJ_HIKITORI")]
        public string MjHikitori { get; set; }

        /// <summary>
        /// 代車登録ＮＯ陸支名称
        /// </summary>
        [Column("KJ_DRIKUSIM")]
        public string KjDrikusim { get; set; }

        /// <summary>
        /// 代車登録ＮＯ車種区分
        /// </summary>
        [Column("KB_DNOSYASYU")]
        public string KbDnosyasyu { get; set; }

        /// <summary>
        /// 代車登録ＮＯ業態コード
        /// </summary>
        [Column("CD_DNOGYOTAI")]
        public string CdDnogyotai { get; set; }

        /// <summary>
        /// 代車登録ＮＯ整理番号
        /// </summary>
        [Column("NO_DNOSEIRI")]
        public string NoDnoseiri { get; set; }

        /// <summary>
        /// 代車車名
        /// </summary>
        [Column("MJ_DAISHA")]
        public string MjDaisha { get; set; }

        /// <summary>
        /// 代車色
        /// </summary>
        [Column("MJ_DAISHA_COLOR")]
        public string MjDaishaColor { get; set; }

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


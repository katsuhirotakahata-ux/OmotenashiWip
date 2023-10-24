using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    /// <summary> 
    /// おもてなし_車両基本DTO
    /// </summary> 
    public class TVWL011TDTO
    {
        /// <summary>
        /// 車両ID
        /// </summary>
        [Column("CD_VCL")]
        public decimal? CdVcl { get; set; }

        /// <summary>
        /// 顧客ID
        /// </summary>
        [Column("CD_CSTMR")]
        public decimal? CdCstmr { get; set; }

        /// <summary>
        /// 会社コード
        /// </summary>
        [Column("CD_KAISYA")]
        public string CdKaisya { get; set; }

        /// <summary>
        /// 登録ＮＯ陸支コード
        /// </summary>
        [Column("CD_NORIKUSI")]
        public string CdNorikusi { get; set; }

        /// <summary>
        /// 登録ＮＯ陸支名称
        /// </summary>
        [Column("KJ_RIKUSIM")]
        public string KjRikusim { get; set; }

        /// <summary>
        /// 登録ＮＯ車種区分
        /// </summary>
        [Column("KB_NOSYASYU")]
        public string KbNosyasyu { get; set; }

        /// <summary>
        /// 登録ＮＯ業態コード
        /// </summary>
        [Column("CD_NOGYOTAI")]
        public string CdNogyotai { get; set; }

        /// <summary>
        /// 登録ＮＯ業態コード(表示)
        /// </summary>
        [Column("CD_NOGYOTAID")]
        public string CdNogyotaid { get; set; }

        /// <summary>
        /// 登録ＮＯ整理番号
        /// </summary>
        [Column("NO_NOSEIRI")]
        public string NoNoseiri { get; set; }

        /// <summary>
        /// 車名
        /// </summary>
        [Column("MJ_SYAMEI")]
        public string MjSyamei { get; set; }

        /// <summary>
        /// カラー名称
        /// </summary>
        [Column("MJ_COLOR")]
        public string MjColor { get; set; }

        /// <summary>
        /// 初度登録年月日
        /// </summary>
        [Column("DD_SYOTORO")]
        public DateTime? DdSyotoro { get; set; }

        /// <summary>
        /// 販売会社
        /// </summary>
        [Column("CD_HANKAISY")]
        public string CdHankaisy { get; set; }

        /// <summary>
        /// 販売店舗コード
        /// </summary>
        [Column("CD_HANTENPO")]
        public string CdHantenpo { get; set; }

        /// <summary>
        /// フレーム型式
        /// </summary>
        [Column("MJ_FRAMEKAT")]
        public string MjFramekat { get; set; }

        /// <summary>
        /// フレームＮＯ
        /// </summary>
        [Column("NO_FRAME")]
        public string NoFrame { get; set; }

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
        /// データ取得先区分（0：おもてなし、1：基幹）
        /// </summary>
        [Column("KB_SYUTOKU")]
        public string KbSyutoku { get; set; }

        /// <summary>
        /// 車両識別区分
        /// </summary>
        [Column("KB_SYRYSKBT")]
        public string KbSyryskbt { get; set; }

        /// <summary>
        /// 仮フラグ
        /// </summary>
        [Column("KB_TEMP")]
        public string KbTemp { get; set; }

    }
}

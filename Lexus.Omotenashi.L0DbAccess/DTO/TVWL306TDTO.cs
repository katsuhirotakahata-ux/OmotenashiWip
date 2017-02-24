using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    /// <summary> 
    /// 車両ステータス
    /// </summary> 
    public class TVWL306TDTO
    {
        /// <summary>
        /// 会社コード
        /// </summary>
        [Column("CD_KAISYA")]
        public string cdKaisya { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        [Column("CD_VCL")]
        public decimal vclId { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        [Column("CD_TENPO")]
        public string cdTenpo { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column("CD_RTT")]
        public decimal? rttId { get; set; }

        /// <summary>
        /// 駐車エリアコード
        /// </summary>
        [Column("CD_PAREA")]
        public string cdPArea { get; set; }

        /// <summary>
        /// 作業ステータスコード
        /// </summary>
        [Column("CD_STTSWORK")]
        public string cdSagyoStatus { get; set; }

        /// <summary>
        /// 回送ステータス区分
        /// </summary>
        [Column("KB_KAISOST")]
        public string kbKaisoSiji { get; set; }
        
        /// <summary>
        /// 納車時駐車エリアコード
        /// </summary>
        [Column("CD_PANOUSYA")]
        public string cdPAreaNosya { get; set; }

        /// <summary>
        /// 納車日
        /// </summary>
        [Column("DT_DELIVERY")]
        public DateTime? dtDelivery { get; set; }

        /// <summary>
        /// 回送指示日時
        /// </summary>
        [Column("DT_KSIJI")]
        public DateTime? dtKaisoSiji { get; set; }

        /// <summary>
        /// 回送元駐車エリアコード
        /// </summary>
        [Column("CD_ORGPAREA")]
        public string cdOrgPArea { get; set; }

        /// <summary>
        /// 回送先駐車エリアコード
        /// </summary>
        [Column("CD_DSTPAREA")]
        public string cdDstPArea { get; set; }

        /// <summary>
        /// 回送応対社員コード
        /// </summary>
        [Column("CD_KASYAIN")]
        public string cdKaisoSyain { get; set; }

        /// <summary>
        /// SMB連携区分
        /// </summary>
        [Column("KB_SMBLINK")]
        public string kbSmbLink { get; set; }

        /// <summary>
        /// 作業実績Ｎｏ
        /// </summary>
        [Column("NO_WORKACT")]
        public int noWorkAct { get; set; }

        /// <summary>
        /// 洗車計画日
        /// </summary>
        [Column("DD_WASHPLAN")]
        public string ddWashPlan { get; set; }

        /// <summary>
        /// 洗車No
        /// </summary>
        [Column("NO_WASH")]
        public decimal? noWash { get; set; }

        /// <summary>
        /// テータ新規日時
        /// </summary>
        [Column("DT_SAKUSEI")]
        public DateTime DtSakusei { get; set; }

        /// <summary>
        /// テータ更新日時
        /// </summary>
        [Column("DT_KOSIN")]
        public DateTime? DtKosin { get; set; }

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

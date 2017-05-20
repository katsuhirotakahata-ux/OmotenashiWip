using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO.Table
{

    #region 車両ステータス(TVWL306T)    
    /// <summary>
    /// 車両ステータス
    /// </summary> 
    public class TVWL306T_DTO
    {

        /// <summary>
        /// 取得件数
        /// </summary>
        public decimal rCnt { get; set; }

        /// <summary>
        /// 会社コード
        /// </summary>
        [Column("CD_KAISYA")]
        public string cdKaisya { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        [Column("CD_VCL")]
        public decimal cdVcl { get; set; }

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
        /// 回送ステータス区分
        /// </summary>
        [Column("KB_KAISOST")]
        public string kbKaisoStatus { get; set; }

        /// <summary>
        /// 回送指示日時
        /// </summary>
        [Column("DT_KSIJI")]
        public DateTime? dtKaisoSiji { get; set; }

        /// <summary>
        /// 回送元駐車エリアコード
        /// </summary>
        [Column("CD_ORGPAREA")]
        public string cdOrgKaisoPArea { get; set; }

        /// <summary>
        /// 回送先駐車エリアコード
        /// </summary>
        [Column("CD_DSTPAREA")]
        public string cdDstKaisoPArea { get; set; }

        /// <summary>
        /// 回送応対社員コード
        /// </summary>
        [Column("CD_KASYAIN")]
        public string cdKaisoSyain { get; set; }

        /// <summary>
        /// SMB連携区分
        /// </summary>
        [Column("KB_SMBLINK")]
        public string kbSMBLink { get; set; }

        /// <summary>
        /// 納車時駐車エリアコード
        /// </summary>
        [Column("CD_PANOUSYA")]
        public string cdNousyaPArea { get; set; }

        /// <summary>
        /// 納車日
        /// </summary>
        [Column("DT_DELIVERY")]
        public DateTime? ddDelivery { get; set; }

        /// <summary>
        /// 作業実績番号
        /// </summary>
        [Column("NO_WORKACT")]
        public decimal? noActual { get; set; }

        /// <summary>
        /// 洗車計画日
        /// </summary>
        [Column("DD_WASHPLAN")]
        public string ddWashPlan { get; set; }

        /// <summary>
        /// 洗車計画日
        /// </summary>
        [Column("NO_WASH")]
        public decimal? noWash { get; set; }

        /// <summary>
        /// 鍵区分
        /// </summary>
        [Column("KB_VEKEY")]
        public string kbVehicleKey { get; set; }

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

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL306T_DTO()
        {
        }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL306T_DTO(string user = null, string program = null)
        {
            this.CdKsnsya = user;
            this.CdSksisya = user;

            this.CdSksikino = program;
            this.CdKsnkino = program;
        }
    }

    #endregion

    #region 作業実績(TVWL313T)
    /// <summary> 
    /// 作業実績
    /// </summary> 
    public class TVWL313TDTO
    {
        /// <summary>
        /// 取得件数
        /// </summary>
        public decimal rCnt { get; set; }

        /// <summary>
        /// 会社コード
        /// </summary>
        [Column("CD_KAISYA")]
        public string cdKaisya { get; set; }
        
        /// <summary>
        /// 車両ID
        /// </summary>
        [Column("CD_VCL")]
        public decimal cdVcl { get; set; }

        /// <summary>
        /// 作業実績番号
        /// </summary>
        [Column("NO_WORKACT")]
        public decimal? noActual { get; set; }
        
        /// <summary>
        /// 店舗コード
        /// </summary>
        [Column("CD_TENPO")]
        public string cdTenpo { get; set; }

        /// <summary>
        /// 予約ID
        /// </summary>
        [Column("CD_YOYAKU")]
        public decimal? cdYoyaku { get; set; }
        
        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column("CD_RTT")]
        public decimal? rttId { get; set; }
        
        /// <summary>
        /// 来店通知ID (旧)
        /// </summary>
        [Column("CD_RTTOLD")]
        public decimal? oldRttId { get; set; }
        
        /// <summary>
        /// 整備開始時間
        /// </summary>
        [Column("DT_MAINTST")]
        public DateTime? dtMainteStart { get; set; }
        
        /// <summary>
        /// 整備終了時間
        /// </summary>
        [Column("DT_MAINTED")]
        public DateTime? dtMainteEnd { get; set; }
        
        /// <summary>
        /// 整備ステータス
        /// </summary>
        [Column("CD_MAINTSTAT")]
        public string cdMainteStatus { get; set; }
        
        /// <summary>
        /// 洗車計画日
        /// </summary>
        [Column("DD_WASHPLAN")]
        public string ddWashPlan { get; set; }
        
        /// <summary>
        /// 洗車計画日
        /// </summary>
        [Column("NO_WASH")]
        public decimal? noWash { get; set; }
        
        /// <summary>
        /// 洗車開始時間
        /// </summary>
        [Column("DT_WASHST")]
        public DateTime? dtWashStart { get; set; }
        
        /// <summary>
        /// 洗車終了時間
        /// </summary>
        [Column("DT_WASHED")]
        public DateTime? dtWashEnd { get; set; }
        
        /// <summary>
        /// 洗車ステータス
        /// </summary>
        [Column("CD_WASHSTAT")]
        public string cdWashStatus { get; set; }
        
        /// <summary>
        /// 拭上作業者
        /// </summary>
        [Column("CD_WASHSYAIN")]
        public string cdWashSyain { get; set; }
        
        /// <summary>
        /// 拭上開始時間
        /// </summary>
        [Column("DT_WIPEST")]
        public DateTime? dtWipeStart { get; set; }
        
        /// <summary>
        /// 拭上終了時間
        /// </summary>
        [Column("DT_WIPEED")]
        public DateTime? dtWipeEnd { get; set; }
        
        /// <summary>
        /// 拭上ステータス
        /// </summary>
        [Column("CD_WIPESTAT")]
        public string cdWipeStatus { get; set; }
        
        /// <summary>
        /// 拭上作業者
        /// </summary>
        [Column("CD_WIPESYAIN")]
        public string cdWipeSyain { get; set; }
        
        /// <summary>
        /// 作業ステータス
        /// </summary>
        [Column("CD_STTSWORK")]
        public string cdWorkStatus { get; set; }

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

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL313TDTO()
        {
        }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL313TDTO(string user = null, string program = null) 
        {
            this.CdKsnsya = user;
            this.CdSksisya = user;

            this.CdSksikino = program;
            this.CdKsnkino = program;
        }
    }
    #endregion
}

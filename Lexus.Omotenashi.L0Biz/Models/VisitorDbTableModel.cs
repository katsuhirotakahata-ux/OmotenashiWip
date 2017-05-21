using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0DbAccess.DTO.Table;

namespace Lexus.Omotenashi.L0Biz.Models.Table
{

    #region 車両ステータス(TVWL306T)    
    /// <summary>
    /// 車両ステータス
    /// </summary> 
    public class TVWL306TModel
    {
        /// <summary>
        /// 取得件数
        /// </summary>
        public decimal rCnt { get; set; }

        /// <summary>
        /// 会社コード
        /// </summary>
        public string cdKaisya { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        public decimal cdVcl { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        public string cdTenpo { get; set; }
        
        /// <summary>
        /// 来店通知ID
        /// </summary>
        public decimal? rttId { get; set; }

        /// <summary>
        /// 駐車エリアコード
        /// </summary>
        public string cdPArea { get; set; }
        
        /// <summary>
        /// 回送ステータス区分
        /// </summary>
        public string kbKaisoStatus { get; set; }

        /// <summary>
        /// 回送指示日時
        /// </summary>
        public DateTime? dtKaisoSiji { get; set; }

        /// <summary>
        /// 回送元駐車エリアコード
        /// </summary>
        public string cdOrgKaisoPArea { get; set; }

        /// <summary>
        /// 回送先駐車エリアコード
        /// </summary>
        public string cdDstKaisoPArea { get; set; }

        /// <summary>
        /// 回送応対社員コード
        /// </summary>
        public string cdKaisoSyain { get; set; }

        /// <summary>
        /// SMB連携区分
        /// </summary>
        public string kbSMBLink { get; set; }

        /// <summary>
        /// 駐車エリアコード
        /// </summary>
        public string cdNousyaPArea { get; set; }
        
        /// <summary>
        /// 納車日
        /// </summary>
        public DateTime? ddDelivery { get; set; }
        
        /// <summary>
        /// 作業実績番号
        /// </summary>
        public decimal? noActual { get; set; }
        
        /// <summary>
        /// 洗車計画日
        /// </summary>
        public string ddWashPlan { get; set; }

        /// <summary>
        /// 洗車計画日
        /// </summary>
        public decimal? noWash { get; set; }

        /// <summary>
        /// 鍵区分
        /// </summary>
        public string kbVehicleKey { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL306TModel()
        {
        }

        /// <summary>
        /// DTO作成
        /// </summary>
        public TVWL306T_DTO cnvDto()
        {
            TVWL306T_DTO dto = new TVWL306T_DTO();
            dto.rCnt = this.rCnt;
            dto.cdKaisya = this.cdKaisya;
            dto.cdVcl = this.cdVcl;
            dto.cdTenpo = this.cdTenpo;
            dto.rttId = this.rttId;
            dto.cdPArea = this.cdPArea;
            dto.kbKaisoStatus = this.kbKaisoStatus;
            dto.dtKaisoSiji = this.dtKaisoSiji;
            dto.cdOrgKaisoPArea = this.cdOrgKaisoPArea;
            dto.cdDstKaisoPArea = this.cdDstKaisoPArea;
            dto.cdKaisoSyain = this.cdKaisoSyain;
            dto.kbSMBLink = this.kbSMBLink;
            dto.cdNousyaPArea = this.cdNousyaPArea;
            dto.ddDelivery = this.ddDelivery;
            dto.noActual = this.noActual;
            dto.ddWashPlan = this.ddWashPlan;
            dto.noWash = this.noWash;
            dto.kbVehicleKey = this.kbVehicleKey;
            return dto;
        }

        /// <summary>
        /// モデルにセット
        /// </summary>
        public void setModel(TVWL306T_DTO dto)
        {
            this.rCnt = dto.rCnt;
            this.cdKaisya = dto.cdKaisya;
            this.cdVcl = dto.cdVcl;
            this.cdTenpo = dto.cdTenpo;
            this.rttId = dto.rttId;
            this.cdPArea = dto.cdPArea;
            this.kbKaisoStatus = dto.kbKaisoStatus;
            this.dtKaisoSiji = dto.dtKaisoSiji;
            this.cdOrgKaisoPArea = dto.cdOrgKaisoPArea;
            this.cdDstKaisoPArea = dto.cdDstKaisoPArea;
            this.cdKaisoSyain = dto.cdKaisoSyain;
            this.kbSMBLink = dto.kbSMBLink;
            this.cdNousyaPArea = dto.cdNousyaPArea;
            this.ddDelivery = dto.ddDelivery;
            this.noActual = dto.noActual;
            this.ddWashPlan = dto.ddWashPlan;
            this.noWash = dto.noWash;
            this.kbVehicleKey = dto.kbVehicleKey;
        }
    }

    #endregion

    #region 作業実績(TVWL313T)
    /// <summary> 
    /// 作業実績
    /// </summary> 
    public class TVWL313TModel
    {
        /// <summary>
        /// 取得件数
        /// </summary>
        public decimal rCnt { get; set; }

        /// <summary>
        /// 会社コード
        /// </summary>
        public string cdKaisya { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        public decimal cdVcl { get; set; }

        /// <summary>
        /// 作業実績番号
        /// </summary>
        public decimal? noActual { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        public string cdTenpo { get; set; }

        /// <summary>
        /// 予約ID
        /// </summary>
        public decimal? cdYoyaku { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        public decimal? rttId { get; set; }

        /// <summary>
        /// 来店通知ID (旧)
        /// </summary>
        public decimal? oldRttId { get; set; }

        /// <summary>
        /// 整備開始時間
        /// </summary>
        public DateTime? dtMainteStart { get; set; }

        /// <summary>
        /// 整備終了時間
        /// </summary>
        public DateTime? dtMainteEnd { get; set; }

        /// <summary>
        /// 整備ステータス
        /// </summary>
        public string cdMainteStatus { get; set; }

        /// <summary>
        /// 洗車計画日
        /// </summary>
        public string ddWashPlan { get; set; }

        /// <summary>
        /// 洗車計画日
        /// </summary>
        public decimal? noWash { get; set; }

        /// <summary>
        /// 洗車開始時間
        /// </summary>
        public DateTime? dtWashStart { get; set; }

        /// <summary>
        /// 洗車終了時間
        /// </summary>
        public DateTime? dtWashEnd { get; set; }

        /// <summary>
        /// 洗車ステータス
        /// </summary>
        public string cdWashStatus { get; set; }

        /// <summary>
        /// 拭上作業者
        /// </summary>
        public string cdWashSyain { get; set; }

        /// <summary>
        /// 拭上開始時間
        /// </summary>
        public DateTime? dtWipeStart { get; set; }

        /// <summary>
        /// 拭上終了時間
        /// </summary>
        public DateTime? dtWipeEnd { get; set; }

        /// <summary>
        /// 拭上ステータス
        /// </summary>
        public string cdWipeStatus { get; set; }

        /// <summary>
        /// 拭上作業者
        /// </summary>
        public string cdWipeSyain { get; set; }

        /// <summary>
        /// 作業ステータス
        /// </summary>
        public string cdWorkStatus { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL313TModel()
        {
        }        
        
        /// <summary>
        /// DTO作成
        /// </summary>
        public TVWL313TDTO cnvDto()
        {
            TVWL313TDTO dto = new TVWL313TDTO();
            dto.rCnt = this.rCnt;
            dto.cdKaisya = this.cdKaisya;
            dto.cdVcl = this.cdVcl;
            dto.noActual = this.noActual;
            dto.cdTenpo = this.cdTenpo;
            dto.cdYoyaku = this.cdYoyaku;
            dto.rttId = this.rttId;
            dto.oldRttId = this.oldRttId;
            dto.dtMainteStart = this.dtMainteStart;
            dto.dtMainteEnd = this.dtMainteEnd;
            dto.cdMainteStatus = this.cdMainteStatus;
            dto.ddWashPlan = this.ddWashPlan;
            dto.noWash = this.noWash;
            dto.dtWashStart = this.dtWashStart;
            dto.dtWashEnd = this.dtWashEnd;
            dto.cdWashStatus = this.cdWashStatus;
            dto.cdWashSyain = this.cdWashSyain;
            dto.dtWipeStart = this.dtWipeStart;
            dto.dtWipeEnd = this.dtWipeEnd;
            dto.cdWipeStatus = this.cdWipeStatus;
            dto.cdWipeSyain = this.cdWipeSyain;
            dto.cdWorkStatus = this.cdWorkStatus;
            return dto;
        }

        /// <summary>
        /// モデルにセット
        /// </summary>
        public void setModel(TVWL313TDTO dto)
        {
            this.rCnt = dto.rCnt;
            this.cdKaisya = dto.cdKaisya;
            this.cdVcl = dto.cdVcl;
            this.noActual = dto.noActual;
            this.cdTenpo = dto.cdTenpo;
            this.cdYoyaku = dto.cdYoyaku;
            this.rttId = dto.rttId;
            this.oldRttId = dto.oldRttId;
            this.dtMainteStart = dto.dtMainteStart;
            this.dtMainteEnd = dto.dtMainteEnd;
            this.cdMainteStatus = dto.cdMainteStatus;
            this.ddWashPlan = dto.ddWashPlan;
            this.noWash = dto.noWash;
            this.dtWashStart = dto.dtWashStart;
            this.dtWashEnd = dto.dtWashEnd;
            this.cdWashStatus = dto.cdWashStatus;
            this.cdWashSyain = dto.cdWashSyain;
            this.dtWipeStart = dto.dtWipeStart;
            this.dtWipeEnd = dto.dtWipeEnd;
            this.cdWipeStatus = dto.cdWipeStatus;
            this.cdWipeSyain = dto.cdWipeSyain;
            this.cdWorkStatus = dto.cdWorkStatus;
        }
    }
    #endregion

}

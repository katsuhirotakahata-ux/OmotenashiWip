using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0DbAccess.DTO.Table;

namespace Lexus.Omotenashi.L0Biz.Models.Table
{
    public abstract class BasicModel
    {
        public DateTime? DtSakusei { get; set; }
        public DateTime? DtKosin { get; set; }
        public string CdSksiSya { get; set; }
        public string CdKsnSya { get; set; }
        public string CdSksiKino { get; set; }
        public string CdKsnKino { get; set; }

        protected void setModel<T>(T dto) where T : BasicDTO
        {
            DtSakusei = dto.DtSakusei;
            DtKosin = dto.DtKosin;
            CdSksiSya = dto.CdSksisya;
            CdKsnSya = dto.CdKsnsya;
            CdSksiKino = dto.CdSksikino;
            CdKsnKino = dto.CdKsnkino;
        }

        protected T convDto<T>() where T : BasicDTO, new()
        {
            var dto = new T();
            dto.DtSakusei = DtSakusei;
            dto.DtKosin = DtKosin;
            dto.CdSksisya = CdSksiSya;
            dto.CdKsnsya = CdKsnSya;
            dto.CdSksikino = CdSksiKino;
            dto.CdKsnkino = CdKsnKino;
            return dto;
        }
    }

    #region 来店者/同伴者ステータス(TVWL301T)
    /// <summary>
    /// 来店者/同伴者ステータス
    /// </summary> 
    public class TVWL301TModel
    {
        /// <summary>
        /// 取得件数
        /// </summary>
        public decimal rCnt { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL301TModel()
        {
        }

        /// <summary>
        /// DTO作成
        /// </summary>
        public TVWL301TDTO cnvDto()
        {
            TVWL301TDTO dto = new TVWL301TDTO();
            return dto;
        }

        /// <summary>
        /// モデルにセット
        /// </summary>
        public void setModel(TVWL301TDTO dto)
        {
        }
    }
    #endregion

    #region 呈茶実績履歴(TVWL303T)
    /// <summary>
    /// 呈茶実績履歴
    /// </summary> 
    public class TVWL303TModel
    {
        /// <summary>
        /// 取得件数
        /// </summary>
        public decimal rCnt { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL303TModel()
        {
        }

        /// <summary>
        /// DTO作成
        /// </summary>
        public TVWL303TDTO cnvDto()
        {
            TVWL303TDTO dto = new TVWL303TDTO();
            return dto;
        }

        /// <summary>
        /// モデルにセット
        /// </summary>
        public void setModel(TVWL303TDTO dto)
        {
        }
    }
    #endregion
    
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

    #region 作業報告実績(TVWL307T)
    /// <summary>
    /// 作業報告実績
    /// </summary> 
    public class TVWL307TModel
    {
        /// <summary>
        /// 取得件数
        /// </summary>
        public decimal rCnt { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL307TModel()
        {
        }

        /// <summary>
        /// DTO作成
        /// </summary>
        public TVWL307TDTO cnvDto()
        {
            TVWL307TDTO dto = new TVWL307TDTO();
            return dto;
        }

        /// <summary>
        /// モデルにセット
        /// </summary>
        public void setModel(TVWL307TDTO dto)
        {
        }
    }
    #endregion

    #region 店内情報(TVWL310T)
    /// <summary>
    /// 店内情報
    /// </summary> 
    public class TVWL310TModel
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
        /// 店舗コード
        /// </summary>
        public string cdTenpo { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        public decimal cdRtt { get; set; }

        /// <summary>
        /// チップNo
        /// </summary>
        public int noRChip { get; set; }

        /// <summary>
        /// 顧客ID
        /// </summary>
        public decimal cdCustomer { get; set; }

        /// <summary>
        /// チップ区分
        /// </summary>
        public string kbRChip { get; set; }


        /// <summary>
        /// 店内エリアCD
        /// </summary>
        public string cdTArea { get; set; }

        /// <summary>
        /// テーブルNo
        /// </summary>
        public string cdTableNo { get; set; }

        /// <summary>
        /// 呈茶指示フラグ
        /// </summary>
        public string kbTSiji { get; set; }

        /// <summary>
        /// 再呈茶遅延通知フラグ
        /// </summary>
        public string flTSiji { get; set; }

        /// <summary>
        /// 再呈茶遅延応対社員コード
        /// </summary>
        public string cdTSijiSc { get; set; }

        /// <summary>
        /// 次回呈茶予定日時
        /// </summary>
        public DateTime? dtNextTeicya { get; set; }

        /// <summary>
        /// 削除フラグ
        /// </summary>
        public string kbDelete { get; set; }

        /// <summary>
        /// 退店日
        /// </summary>
        public DateTime? ddTaiten { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL310TModel()
        {
        }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL310TModel(TVWL310TDTO dto)
        {
            this.setModel(dto);
        }

        /// <summary>
        /// DTO作成
        /// </summary>
        public TVWL310TDTO cnvDto()
        {
            TVWL310TDTO dto = new TVWL310TDTO();
            dto.rCnt = this.rCnt;
            dto.CdKaisya = this.cdKaisya;
            dto.CdTenpo = this.cdTenpo;
            dto.CdRtt = this.cdRtt;
            dto.NoRChip = this.noRChip;
            dto.CdCustomer = this.cdCustomer;
            dto.KbRChip = this.kbRChip;
            dto.CdTArea = this.cdTArea;
            dto.CdTableNo = this.cdTableNo;
            dto.KbTSiji = this.kbTSiji;
            dto.FlTSiji = this.flTSiji;
            dto.CdTSijiSc = this.cdTSijiSc;
            dto.DtNextTeicya = this.dtNextTeicya;
            dto.KbDelete = this.kbDelete;
            dto.DdTaiten = this.ddTaiten;
            
            return dto;
        }

        /// <summary>
        /// モデルにセット
        /// </summary>
        public void setModel(TVWL310TDTO dto)
        {
            this.rCnt = dto.rCnt;
            this.cdKaisya = dto.CdKaisya;
            this.cdTenpo = dto.CdTenpo;
            this.cdRtt = dto.CdRtt;
            this.noRChip = dto.NoRChip;
            this.cdCustomer = dto.CdCustomer;
            this.kbRChip = dto.KbRChip;
            this.cdTArea = dto.CdTArea;
            this.cdTableNo = dto.CdTableNo;
            this.kbTSiji = dto.KbTSiji;
            this.flTSiji = dto.FlTSiji;
            this.cdTSijiSc = dto.CdTSijiSc;
            this.dtNextTeicya = dto.DtNextTeicya;
            this.kbDelete = dto.KbDelete;
            this.ddTaiten = dto.DdTaiten;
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

    #region 洗車リスト(TVWL315T)
    /// <summary>
    /// 洗車リスト
    /// </summary> 
    public class TVWL315TModel : BasicModel
    {
        /// <summary>
        /// 取得件数
        /// </summary>
        public decimal rCnt { get; set; }

        /// <summary>
        /// 会社コード
        /// </summary>
        public string CdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        public string CdTenpo { get; set; }

        /// <summary>
        /// 洗車計画日
        /// </summary>
        public string DdWashplan { get; set; }

        /// <summary>
        /// 洗車No
        /// </summary>
        public int NoWash { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        public decimal CdVcl { get; set; }

        /// <summary>
        /// 予約ID
        /// </summary>
        public decimal? CdYoyaku { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        public decimal? CdRtt { get; set; }

        /// <summary>
        /// 予約区分
        /// </summary>
        public string KbReserv { get; set; }

        /// <summary>
        /// 連携区分
        /// </summary>
        public string KbLink { get; set; }

        /// <summary>
        /// SC応援区分
        /// </summary>
        public string KbScSupport { get; set; }

        /// <summary>
        /// 作業完了予定時間
        /// </summary>
        public DateTime DtWorkComp { get; set; }

        /// <summary>
        /// 削除区分
        /// </summary>
        public string KbDelete { get; set; }

        /// <summary>
        /// 作業終了年月日
        /// </summary>
        public string DdSgyoEd { get; set; }

        /// <summary>
        /// 作業終了時間
        /// </summary>
        public string TmSgyoEd { get; set; }

        /// <summary>
        /// 特急設定時間
        /// </summary>
        public DateTime? DtSetExpr { get; set; }

        /// <summary>
        /// SMB引渡年月日
        /// </summary>
        public string DdHkYotei { get; set; }

        /// <summary>
        /// SMB引渡時間
        /// </summary>
        public string TmHkYotei { get; set; }

        /// <summary>
        /// SMB実績ステータス
        /// </summary>
        public string CdJissekiSt { get; set; }

        /// <summary>
        /// 削除設定時間
        /// </summary>
        public DateTime? DtDisabled { get; set; }

        /// <summary>
        /// 復元フラグ
        /// </summary>
        public string FlRestore { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL315TModel()
        {
            FlRestore = L3Constant.DB.FL_RESTORE.NONE;
        }

        /// <summary>
        /// DTO作成
        /// </summary>
        public TVWL315TDTO cnvDto()
        {
            TVWL315TDTO dto = base.convDto<TVWL315TDTO>();
            dto.CdKaisya = CdKaisya;
            dto.CdTenpo = CdTenpo;
            dto.DdWashplan = DdWashplan;
            dto.NoWash = NoWash;
            dto.CdVcl = CdVcl;
            dto.CdYoyaku = CdYoyaku;
            dto.CdRtt = CdRtt;
            dto.KbReserv = KbReserv;
            dto.KbLink = KbLink;
            dto.KbScSupport = KbScSupport;
            dto.DtWorkComp = DtWorkComp;
            dto.KbDelete = KbDelete;
            dto.DdSgyoEd = DdSgyoEd;
            dto.TmSgyoEd = TmSgyoEd;
            dto.DtSetExpr = DtSetExpr;
            dto.DdHkYotei = DdHkYotei;
            dto.TmHkYotei = TmHkYotei;
            dto.CdJissekiSt = CdJissekiSt;
            dto.DtDisabled = DtDisabled;
            dto.FlRestore = FlRestore;
            return dto;
        }

        /// <summary>
        /// モデルにセット
        /// </summary>
        public void setModel(TVWL315TDTO dto)
        {
            CdKaisya = dto.CdKaisya;
            CdTenpo = dto.CdTenpo;
            DdWashplan = dto.DdWashplan;
            NoWash = dto.NoWash;
            CdVcl = dto.CdVcl;
            CdYoyaku = dto.CdYoyaku;
            CdRtt = dto.CdRtt;
            KbReserv = dto.KbReserv;
            KbLink = dto.KbLink;
            KbScSupport = dto.KbScSupport;
            DtWorkComp = dto.DtWorkComp;
            KbDelete = dto.KbDelete;
            DdSgyoEd = dto.DdSgyoEd;
            TmSgyoEd = dto.TmSgyoEd;
            DtSetExpr = dto.DtSetExpr;
            DdHkYotei = dto.DdHkYotei;
            TmHkYotei = dto.TmHkYotei;
            CdJissekiSt = dto.CdJissekiSt;
            DtDisabled = dto.DtDisabled;
            FlRestore = dto.FlRestore;
            base.setModel<TVWL315TDTO>(dto);
        }
    }
    #endregion

    #region スタッフスケジュール(TVWL317T)
    /// <summary>
    /// スタッフスケジュール
    /// </summary> 
    public class TVWL317TModel
    {
        /// <summary>
        /// 取得件数
        /// </summary>
        public decimal rCnt { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL317TModel()
        {
        }

        /// <summary>
        /// DTO作成
        /// </summary>
        public TVWL317TDTO cnvDto()
        {
            TVWL317TDTO dto = new TVWL317TDTO();
            return dto;
        }

        /// <summary>
        /// モデルにセット
        /// </summary>
        public void setModel(TVWL317TDTO dto)
        {
        }
    }
    #endregion

    #region SC応対リスト(TVWL318T)
    /// <summary>
    /// SC応対リスト
    /// </summary> 
    public class TVWL318TModel
    {
        /// <summary>
        /// 取得件数
        /// </summary>
        public decimal rCnt { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL318TModel()
        {
        }

        /// <summary>
        /// DTO作成
        /// </summary>
        public TVWL318TDTO cnvDto()
        {
            TVWL318TDTO dto = new TVWL318TDTO();
            return dto;
        }

        /// <summary>
        /// モデルにセット
        /// </summary>
        public void setModel(TVWL318TDTO dto)
        {
        }
    }
    #endregion

    #region ドリンクマスタ(TVWL303M)
    /// <summary>
    /// ドリンクマスタ
    /// </summary> 
    public class TVWL303MModel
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
        /// 店舗コード
        /// </summary>
        public string cdTenpo { get; set; }

        /// <summary>
        /// ドリンクコード
        /// </summary>
        public string cdDrink { get; set; }

        /// <summary>
        /// ドリンク名称（PC）
        /// </summary>
        public string mjDrinkPC { get; set; }

        /// <summary>
        /// ドリンク名称（AW）
        /// </summary>
        public string mjDrinkAW { get; set; }

        /// <summary>
        /// 表示順
        /// </summary>
        public int nuDisporder { get; set; }

        /// <summary>
        /// 表示区分
        /// </summary>
        public string kbDisp { get; set; }

        /// <summary>
        /// 削除区分
        /// </summary>
        public string kbDelete { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL303MModel()
        {
        }

        /// <summary>
        /// DTO作成
        /// </summary>
        public TVWL303MDTO cnvDto()
        {
            TVWL303MDTO dto = new TVWL303MDTO();
            dto.rCnt = this.rCnt;
            dto.CdKaisya = this.cdKaisya;
            dto.CdTenpo = this.cdTenpo;
            dto.cdDrink = this.cdDrink;
            dto.mjDrinkPC = this.mjDrinkPC;
            dto.mjDrinkAW = this.mjDrinkAW;
            dto.nuDisporder = this.nuDisporder;
            dto.kbDisp = this.kbDisp;
            dto.kbDelete = this.kbDelete;
            return dto;
        }

        /// <summary>
        /// モデルにセット
        /// </summary>
        public void setModel(TVWL303MDTO dto)
        {
            this.rCnt = dto.rCnt;
            this.cdKaisya = dto.CdKaisya;
            this.cdTenpo = dto.CdTenpo;
            this.cdDrink = dto.cdDrink;
            this.mjDrinkPC = dto.mjDrinkPC;
            this.mjDrinkAW = dto.mjDrinkAW;
            this.nuDisporder = dto.nuDisporder;
            this.kbDisp = dto.kbDisp;
            this.kbDelete = dto.kbDelete;
        }
    }
    #endregion

    #region 顧客タブマスタ(TVWL315M)
    public class TVWL315MModel
    {
        /// <summary>
        /// 会社コード
        /// </summary>
        public string CdKaisya { get; set; }
        /// <summary>
        /// 店舗コード
        /// </summary>
        public string CdTenpo { get; set; }
        /// <summary>
        /// タブID
        /// </summary>
        public string CdVtab { get; set; }
        /// <summary>
        /// タブ名称
        /// </summary>
        public string MjVtab { get; set; }
        /// <summary>
        /// タブ順序
        /// </summary>
        public string NoDispOrdr { get; set; }
        /// <summary>
        /// タブURL
        /// </summary>
        public string MjVtabUrl { get; set; }
        /// <summary>
        /// タイトル詳細
        /// </summary>
        public string MjVmTitle { get; set; }
        /// <summary>
        /// バッジ表示区分
        /// </summary>
        public string KbBadge { get; set; }
        /// <summary>
        /// タブ区分
        /// </summary>
        public string KbVtab { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL315MModel()
        {
        }

        /// <summary>
        /// DTOへ変換
        /// </summary>
        /// <returns></returns>
        public TVWL315MDTO ToDTO()
        {
            var dto = new TVWL315MDTO();
            dto.CdKaisya = CdKaisya;
            dto.CdTenpo = CdTenpo;
            dto.CdVtab = CdVtab;
            dto.MjVmTitle = MjVtab;
            dto.NoDispOrdr = NoDispOrdr;
            dto.MjVtabUrl = MjVtabUrl;
            dto.MjVmTitle = MjVmTitle;
            dto.KbBadge = KbBadge;
            dto.KbVtab = KbVtab;
            return dto;
        }

        /// <summary>
        /// DTOの内容をセット
        /// </summary>
        /// <param name="dto"></param>
        public TVWL315MModel FromDTO(TVWL315MDTO dto)
        {
            CdKaisya = dto.CdKaisya;
            CdTenpo = dto.CdTenpo;
            CdVtab = dto.CdVtab;
            MjVmTitle = dto.MjVtab;
            NoDispOrdr = dto.NoDispOrdr;
            MjVtabUrl = dto.MjVtabUrl;
            MjVmTitle = dto.MjVmTitle;
            KbBadge = dto.KbBadge;
            KbVtab = dto.KbVtab;

            return this;
        }
    }
    #endregion

    #region 洗車時間枠マスタ(TVWL314M)
    /// <summary>
    /// 洗車時間枠マスタ
    /// </summary> 
    public class TVWL314MModel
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
        /// 店舗コード
        /// </summary>
        public string cdTenpo { get; set; }

        /// <summary>
        /// 洗車計画日
        /// </summary>
        public string ddWashPlan { get; set; }

        /// <summary>
        /// 洗車計画時間
        /// </summary>
        public int tmWashHour { get; set; }

        /// <summary>
        /// 1時間あたりの洗車台数
        /// </summary>
        public int noHourSpec { get; set; }

        /// <summary>
        /// 1時間あたりの作業人数
        /// </summary>
        public int noWPeople { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL314MModel()
        {
        }

        /// <summary>
        /// DTO作成
        /// </summary>
        public TVWL314MDTO cnvDto()
        {
            TVWL314MDTO dto = new TVWL314MDTO();
            dto.rCnt = this.rCnt;
            dto.CdKaisya = this.cdKaisya;
            dto.CdTenpo = this.cdTenpo;
            dto.DdWashplan = this.ddWashPlan;
            dto.TmWashHour = this.tmWashHour;
            dto.NoHourSpec = this.noHourSpec;
            dto.NoWPeople = this.noWPeople;
            return dto;
        }

        /// <summary>
        /// モデルにセット
        /// </summary>
        public void setModel(TVWL314MDTO dto)
        {
            this.rCnt = dto.rCnt;
            this.cdKaisya = dto.CdKaisya;
            this.cdTenpo = dto.CdTenpo;
            this.ddWashPlan = dto.DdWashplan;
            this.tmWashHour = dto.TmWashHour;
            this.noHourSpec = dto.NoHourSpec;
            this.noWPeople = dto.NoWPeople;
        }
    }
    #endregion

    #region 洗車作業人数マスタ(TVWL320M)
    /// <summary>
    /// 洗車作業人数マスタ
    /// </summary> 
    public class TVWL320MModel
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
        /// 店舗コード
        /// </summary>
        public string cdTenpo { get; set; }

        /// <summary>
        /// 1時間あたりの作業人数
        /// </summary>
        public decimal noWashPeople { get; set; }

        /// <summary>
        /// 1時間あたりの洗車台数
        /// </summary>
        public decimal noHourSpec { get; set; }

        /// <summary>
        /// 基本設定フラグ
        /// </summary>
        public string flWashDefault { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL320MModel()
        {
        }

        /// <summary>
        /// DTO作成
        /// </summary>
        public TVWL320MDTO cnvDto()
        {
            TVWL320MDTO dto = new TVWL320MDTO();
            dto.rCnt = this.rCnt;
            dto.cdKaisya = this.cdKaisya;
            dto.cdTenpo = this.cdTenpo;
            dto.noWashPeople = this.noWashPeople;
            dto.noHourSpec = this.noHourSpec;
            dto.flWashDefault = this.flWashDefault;

            return dto;
        }

        /// <summary>
        /// モデルにセット
        /// </summary>
        public void setModel(TVWL320MDTO dto)
        {
            this.rCnt = dto.rCnt;
            this.cdKaisya = dto.cdKaisya;
            this.cdTenpo = dto.cdTenpo;
            this.noWashPeople = dto.noWashPeople;
            this.noHourSpec = dto.noHourSpec;
        }
    }
    #endregion

    #region 洗車作業時間マスタ(TVWL321M)
    /// <summary>
    /// 洗車作業時間マスタ
    /// </summary> 
    public class TVWL321MModel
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
        /// 店舗コード
        /// </summary>
        public string cdTenpo { get; set; }

        /// <summary>
        /// 洗車枠計画日
        /// </summary>
        public string ddWashSpec { get; set; }

        /// <summary>
        /// 洗車枠設定番号
        /// </summary>
        public decimal noWashSetting { get; set; }

        /// <summary>
        /// 基本設定フラグ
        /// </summary>
        public string flWashDefault { get; set; }

        /// <summary>
        /// 洗車枠開始時間
        /// </summary>
        public string tmWashSpecStart { get; set; }

        /// <summary>
        /// 洗車枠終了時間
        /// </summary>
        public string tmWashSpecEnd { get; set; }

        /// <summary>
        /// 1台当たりの人数
        /// </summary>
        public decimal noWashPeople { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL321MModel()
        {
        }

        /// <summary>
        /// DTO作成
        /// </summary>
        public TVWL321MDTO cnvDto()
        {
            TVWL321MDTO dto = new TVWL321MDTO();
            dto.rCnt = this.rCnt;
            dto.cdKaisya = this.cdKaisya;
            dto.cdTenpo = this.cdTenpo;
            dto.ddWashSpec = this.ddWashSpec;
            dto.noWashSetting = this.noWashSetting;
            dto.flWashDefault = this.flWashDefault;
            dto.tmWashSpecStart = this.tmWashSpecStart;
            dto.tmWashSpecEnd = this.tmWashSpecEnd;
            dto.noWashPeople = this.noWashPeople;
            return dto;
        }

        /// <summary>
        /// モデルにセット
        /// </summary>
        public void setModel(TVWL321MDTO dto)
        {
            this.rCnt = dto.rCnt;
            this.cdKaisya = dto.cdKaisya;
            this.cdTenpo = dto.cdTenpo;
            this.ddWashSpec = dto.ddWashSpec;
            this.noWashSetting = dto.noWashSetting;
            this.flWashDefault = dto.flWashDefault;
            this.tmWashSpecStart = dto.tmWashSpecStart;
            this.tmWashSpecEnd = dto.tmWashSpecEnd;
            this.noWashPeople = dto.noWashPeople;
        }
    }
    #endregion
}

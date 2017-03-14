using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L2DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L2Biz.Models
{
    public class SC9L20117Model : BaseModel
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
        /// 明細部
        /// </summary>
        public List<SC9L20117Detail> detail { get; set; }

    }
    public class SC9L20117Detail
    {
        /// <summary>
        /// No.
        /// </summary>
        [Column("ROWNUM")]
        public decimal Rownum { get; set; }

        /// <summary>
        /// ゲートカメラ検知時間
        /// </summary>
        [Column("DT_KENTI")]
        public string DtKenti { get; set; }

        /// <summary>
        /// 来店通知ID_洗車リスト
        /// </summary>
        [Column("CD_RTT_WASHL")]
        public decimal CdRttWashL { get; set; }

        /// <summary>
        /// 来店通知ID_車両ステータス
        /// </summary>
        [Column("CD_RTT_CARS")]
        public decimal CdRttCarS { get; set; }

        /// <summary>
        /// 受付時来店目的名称
        /// </summary>
        [Column("MJ_UMOKUTEKI")]
        public string MjUmokuteki { get; set; }

        /// <summary>
        /// 受付日時
        /// </summary>
        [Column("DT_UKETSIKE")]
        public string DtUketsike { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        [Column("CD_VCL")]
        public string CdVcl { get; set; }

        /// <summary>
        /// 陸支
        /// </summary>
        [Column("KJ_RIKUSIM")]
        public string KjRikusim { get; set; }

        /// <summary>
        /// 車種
        /// </summary>
        [Column("KB_NOSYASYU")]
        public string KbNosyasyu { get; set; }

        /// <summary>
        /// 業態
        /// </summary>
        [Column("CD_NOGYOTAI")]
        public string CdNogyotai { get; set; }

        /// <summary>
        /// 登録No
        /// </summary>
        [Column("NO_NOSEIRI")]
        public string NoNoseiri { get; set; }

        /// <summary>
        /// 洗車No
        /// </summary>
        [Column("NO_WASH")]
        public string NoWash { get; set; }

        /// <summary>
        /// 洗車計画日
        /// </summary>
        [Column("DD_WASHPLAN")]
        public string DdWashplan { get; set; }

        /// <summary>
        /// 予約ID
        /// </summary>
        [Column("CD_YOYAKU")]
        public string CdYoyaku { get; set; }

        /// <summary>
        /// 予約区分
        /// </summary>
        [Column("KB_YOYAKU")]
        public string KbYoyaku { get; set; }

        /// <summary>
        /// 連携区分
        /// </summary>
        [Column("KB_LINK")]
        public string KbLink { get; set; }

        /// <summary>
        /// 作業完了予定時間
        /// </summary>
        [Column("DT_WORKCOMP")]
        public string DtWorkcomp { get; set; }

        /// <summary>
        /// 作業ステータスコード
        /// </summary>
        [Column("CD_STTSWORK")]
        public string CdSttswork { get; set; }

        /// <summary>
        /// 作業実績Ｎｏ
        /// </summary>
        [Column("NO_WORKACT")]
        public string NoWorkact { get; set; }

        /// <summary>
        /// 整備開始実績日時
        /// </summary>
        [Column("DT_MAINTST")]
        public string DtMaintst { get; set; }

        /// <summary>
        /// 整備終了実績日時
        /// </summary>
        [Column("DT_MAINTED")]
        public string DtMainted { get; set; }

        /// <summary>
        /// 整備ステータス
        /// </summary>
        [Column("CD_MAINTSTAT")]
        public string CdMaintstat { get; set; }

        /// <summary>
        /// 洗車開始実績日時
        /// </summary>
        [Column("DT_WASHST")]
        public string DtWashst { get; set; }

        /// <summary>
        /// 洗車終了実績日時
        /// </summary>
        [Column("DT_WASHED")]
        public string DtWashed { get; set; }

        /// <summary>
        /// 洗車ステータス
        /// </summary>
        [Column("CD_WASHSTAT")]
        public string CdWashstat { get; set; }

        /// <summary>
        /// 洗車作業社員コード
        /// </summary>
        [Column("CD_WASHSYAIN")]
        public string CdWashsyain { get; set; }
        /// <summary>
        /// 洗車作業社員
        /// </summary>
        [Column("KJ_WASHSYAIN")]
        public string KjWashsyain { get; set; }

        /// <summary>
        /// 拭き上げ開始実績日時
        /// </summary>
        [Column("DT_WIPEST")]
        public string DtWipest { get; set; }

        /// <summary>
        /// 拭き上げ終了実績日時
        /// </summary>
        [Column("DT_WIPEED")]
        public string DtWipeed { get; set; }

        /// <summary>
        /// 拭き上げステータス
        /// </summary>
        [Column("CD_WIPESTAT")]
        public string CdWipestat { get; set; }

        /// <summary>
        /// 拭き上げ作業社員コード
        /// </summary>
        [Column("CD_WIPESYAIN")]
        public string CdWipesyain { get; set; }

        /// <summary>
        /// 拭き上げ作業社員
        /// </summary>
        [Column("KJ_WIPESYAIN")]
        public string KjWipesyain { get; set; }

    }
}

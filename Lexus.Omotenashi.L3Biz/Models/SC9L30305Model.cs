using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3DbAccess.Common;

namespace Lexus.Omotenashi.L3Biz.Models
{

    /// <summary>
    /// 退店リストモデル
    /// </summary>
    public class SC9L30305Model
    {
        #region 変数

        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column("CD_RTT")]
        public int CdRtt { get; set; }
        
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
        /// 車種
        /// </summary>
        [Column("MJ_SYASYU")]
        public string MJSyasyu { get; set; }

        /// <summary>
        /// 登録ＮＯ整理番号
        /// </summary>
        [Column("NO_NOSEIRI")]
        public string NoNoseiri { get; set; }

        /// <summary>
        /// 同伴者数_男性
        /// </summary>
        [Column("NU_DHDANSEI")]
        public int NuDhdansei { get; set; }
        
        /// <summary>
        /// 同伴者数_女性
        /// </summary>
        [Column("NU_DHJOSEI")]
        public int NuDhjosei { get; set; }
        
        /// <summary>
        /// 同伴者数_子供
        /// </summary>
        [Column("NU_DHKODOMO")]
        public int NuDhkodomo { get; set; }
        
        /// <summary>
        /// 受付日時
        /// </summary>
        [Column("DT_UKETSIKE")]
        public string DtUketsike { get; set; }
        
        /// <summary>
        /// 来店予定日時
        /// </summary>
        [Column("DT_RTYOTEI")]
        public string DtRtyotei { get; set; }
        
        /// <summary>
        /// 引渡予定日時
        /// </summary>
        [Column("TM_OUT")]
        public string TmOut { get; set; }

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
        /// 顔写真
        /// </summary>
        [Column("MJ_SHASIN")]
        public string MjShasin { get; set; }
        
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
        /// 店内エリアコード
        /// </summary>
        [Column("CD_TAREA")]
        public string CdTarea { get; set; }

        /// <summary>
        /// カラー名称
        /// </summary>
        [Column("MJ_COLOR")]
        public string MjColor { get; set; }

        /// <summary>
        /// 納車時駐車エリアコード (移動前駐車エリア)
        /// </summary>
        [Column("CD_PANOUSYA")]
        public string CdPanousya { get; set; }

        /// <summary>
        /// 留意事項区分
        /// </summary>
        [Column("KB_RYUUI")]
        public string KbRyuui { get; set; }
        #endregion
    }
}

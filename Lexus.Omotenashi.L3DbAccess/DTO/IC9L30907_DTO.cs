using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L3DbAccess.Common.Attribute;
using System.Data;

namespace Lexus.Omotenashi.L3DbAccess.DTO.IC9L30907
{
   /// <summary>
    /// 洗車情報を保持するデータクラス
    /// </summary>
    public class IC9L30907CarWashInfoDataDTO
    {
        /// <summary>
        /// 車両ID
        /// </summary>
        [Column("CD_VCL")]
        public string CD_VCL { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column("CD_RTT")]
        public string CD_RTT { get; set; }

        /// <summary>
        /// 作業ステータスコード
        /// </summary>
        [Column("CD_STATUS")]
        public string CD_STATUS { get; set; }  // TODO:取得元不明

        /// <summary>
        /// お客様姓
        /// </summary>
        [Column("KN_OKYAKUSE")]
        public string KN_OKYAKUSE { get; set; }

        /// <summary>
        /// お客様名
        /// </summary>
        [Column("KN_OKYAKUME")]
        public string KN_OKYAKUME { get; set; }

        /// <summary>
        /// 使用者姓
        /// </summary>
        [Column("KN_SIYOSEI")]
        public string KN_SIYOSEI { get; set; }

        /// <summary>
        /// 使用者名
        /// </summary>
        [Column("KN_SIYOMEI")]
        public string KN_SIYOMEI { get; set; }

        /// <summary>
        /// 作業開始時間
        /// </summary>
        [Column("DT_SAGYOKAISI")]
        public string DT_SAGYOKAISI { get; set; } // TODO:取得元不明

        /// <summary>
        /// 車名
        /// </summary>
        [Column("MJ_SYAMEI")]
        public string MJ_SYAMEI { get; set; }

        /// <summary>
        /// カラー名称
        /// </summary>
        [Column("MJ_COLOR")]
        public string MJ_COLOR { get; set; }

        /// <summary>
        /// 登録ＮＯ陸支名称
        /// </summary>
        [Column("KJ_RIKUSIM")]
        public string KJ_RIKUSIM { get; set; }

        /// <summary>
        /// 登録ＮＯ車種区分
        /// </summary>
        [Column("KB_NOSYASYU")]
        public string KB_NOSYASYU { get; set; }

        /// <summary>
        /// 登録ＮＯ業態コード(表示)
        /// </summary>
        [Column("CD_NOGYOTAID")]
        public string CD_NOGYOTAID { get; set; }

        /// <summary>
        /// 登録ＮＯ整理番号
        /// </summary>
        [Column("NO_NOSEIRI")]
        public string NO_NOSEIRI { get; set; }
        
        /// <summary>
        /// 留意事項
        /// </summary>
        [Column("MJ_RYUUI")]
        public string MJ_RYUUI { get; set; }

        /// <summary>
        /// 室内清掃のみフラグ
        /// </summary>
        [Column("FG_SITSUSEISO")]
        public string FG_SITSUSEISO { get; set; }// TODO:取得元不明
    }

    /// <summary>
    /// 拭上情報を保持するデータクラス
    /// </summary>
    public class IC9L30907WipeUpInfoDataDTO
    {
        /// <summary>
        /// 車両ID
        /// </summary>
        [Column("CD_VCL")]
        public string CD_VCL { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column("CD_RTT")]
        public string CD_RTT { get; set; }

        /// <summary>
        /// 作業ステータスコード
        /// </summary>
        [Column("CD_STATUS")]
        public string CD_STATUS { get; set; }  // TODO:取得元不明

        /// <summary>
        /// お客様姓
        /// </summary>
        [Column("KN_OKYAKUSE")]
        public string KN_OKYAKUSE { get; set; }

        /// <summary>
        /// お客様名
        /// </summary>
        [Column("KN_OKYAKUME")]
        public string KN_OKYAKUME { get; set; }

        /// <summary>
        /// 使用者姓
        /// </summary>
        [Column("KN_SIYOSEI")]
        public string KN_SIYOSEI { get; set; }

        /// <summary>
        /// 使用者名
        /// </summary>
        [Column("KN_SIYOMEI")]
        public string KN_SIYOMEI { get; set; }

        /// <summary>
        /// 作業開始時間
        /// </summary>
        [Column("DT_SAGYOKAISI")]
        public string DT_SAGYOKAISI { get; set; } // TODO:取得元不明

        /// <summary>
        /// 車名
        /// </summary>
        [Column("MJ_SYAMEI")]
        public string MJ_SYAMEI { get; set; }

        /// <summary>
        /// カラー名称
        /// </summary>
        [Column("MJ_COLOR")]
        public string MJ_COLOR { get; set; }

        /// <summary>
        /// 登録ＮＯ陸支名称
        /// </summary>
        [Column("KJ_RIKUSIM")]
        public string KJ_RIKUSIM { get; set; }

        /// <summary>
        /// 登録ＮＯ車種区分
        /// </summary>
        [Column("KB_NOSYASYU")]
        public string KB_NOSYASYU { get; set; }

        /// <summary>
        /// 登録ＮＯ業態コード(表示)
        /// </summary>
        [Column("CD_NOGYOTAID")]
        public string CD_NOGYOTAID { get; set; }

        /// <summary>
        /// 登録ＮＯ整理番号
        /// </summary>
        [Column("NO_NOSEIRI")]
        public string NO_NOSEIRI { get; set; }

        /// <summary>
        /// 留意事項
        /// </summary>
        [Column("MJ_RYUUI")]
        public string MJ_RYUUI { get; set; }
    }
}
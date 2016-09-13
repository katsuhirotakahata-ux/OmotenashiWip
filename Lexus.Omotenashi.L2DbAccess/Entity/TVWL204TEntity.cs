using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L2DbAccess.Entity
{
    /// <summary> 
    /// 来店通知_予定Entity
    /// </summary> 
    public class TVWL204TEntity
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
        /// 来店予定ID
        /// </summary>
        [Column("CD_YOTEI")]
        public string CdYotei { get; set; }

        /// <summary>
        /// 来店目的コード
        /// </summary>
        [Column("CD_MOKUTEKI")]
        public string CdMokuteki { get; set; }

        /// <summary>
        /// 来店目的
        /// </summary>
        [Column("MJ_MOKUTEKI")]
        public string MjMokuteki { get; set; }

        /// <summary>
        /// 来店予定日時
        /// </summary>
        [Column("DT_RTYOTEI")]
        public DateTime DtRtyotei { get; set; }

        /// <summary>
        /// 作業開始予定時刻
        /// </summary>
        [Column("TM_WORKST")]
        public string TmWorkst { get; set; }

        /// <summary>
        /// 作業終了予定時刻
        /// </summary>
        [Column("TM_WORKED")]
        public string TmWorked { get; set; }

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
        /// 担当者名
        /// </summary>
        [Column("MJ_TNTMEI")]
        public string MjTntmei { get; set; }

        /// <summary>
        /// 場所
        /// </summary>
        [Column("MJ_BASYO")]
        public string MjBasyo { get; set; }

        /// <summary>
        /// 担当メカ
        /// </summary>
        [Column("MJ_MEKA")]
        public string MjMeka { get; set; }

        /// <summary>
        /// 活動
        /// </summary>
        [Column("MJ_KATUDO")]
        public string MjKatudo { get; set; }

        /// <summary>
        /// 代車
        /// </summary>
        [Column("MJ_DAISHA")]
        public string MjDaisha { get; set; }

        /// <summary>
        /// 駐車場位置
        /// </summary>
        [Column("MJ_ITI")]
        public string MjIti { get; set; }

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
        /// メモ
        /// </summary>
        [Column("MJ_MEMO")]
        public string MjMemo { get; set; }

        /// <summary>
        /// 引取入庫フラグ
        /// </summary>
        [Column("MJ_HIKITORI")]
        public string MjHikitori { get; set; }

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


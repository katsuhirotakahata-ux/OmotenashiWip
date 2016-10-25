using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L2DbAccess.DTO
{
    /// <summary>
    /// 顔通知履歴DTO
    /// </summary>
    public class TVWL213TDTO
    {
        /// <summary>
        /// 顔通知ID
        /// </summary>
        [Column("CD_KAOTUTI")]
        public int CD_KAOTUTI { get; set; }

        /// <summary>
        /// 会社コード
        /// </summary>
        [Column("CD_KAISYA")]
        public string CD_KAISYA { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        [Column("CD_TENPO")]
        public string CD_TENPO { get; set; }

        /// <summary>
        /// 顔通知日時
        /// </summary>
        [Column("DT_KAOTUTI")]
        public DateTime DT_KAOTUTI { get; set; }

        /// <summary>
        /// 顔登録ID
        /// </summary>
        [Column("CD_KAOTOROKU")]
        public int CD_KAOTOROKU { get; set; }

        /// <summary>
        /// 顔画像(S)パス
        /// </summary>
        [Column("MJ_SKAOIMG")]
        public string MJ_SKAOIMG { get; set; }

        /// <summary>
        /// 顔画像(L)パス
        /// </summary>
        [Column("MJ_LKAOIMG")]
        public string MJ_LKAOIMG { get; set; }

        /// <summary>
        /// 状態区分
        /// </summary>
        [Column("KB_ZYOUTAI")]
        public string KB_ZYOUTAI { get; set; }

        /// <summary>
        /// データ作成日時
        /// </summary>
        [Column("DT_SAKUSEI")]
        public DateTime DT_SAKUSEI { get; set; }

        /// <summary>
        /// データ更新日時
        /// </summary>
        [Column("DT_KOSIN")]
        public DateTime DT_KOSIN { get; set; }

        /// <summary>
        /// データ作成ユーザーID
        /// </summary>
        [Column("CD_SKSISYA")]
        public string CD_SKSISYA { get; set; }

        /// <summary>
        /// データ更新ユーザーID
        /// </summary>
        [Column("CD_KSNSYA")]
        public string CD_KSNSYA { get; set; }

        /// <summary>
        /// データ作成アプリID
        /// </summary>
        [Column("CD_SKSIKINO")]
        public string CD_SKSIKINO { get; set; }

        /// <summary>
        /// データ更新アプリID
        /// </summary>
        [Column("CD_KSNKINO")]
        public string CD_KSNKINO { get; set; }

    }
}

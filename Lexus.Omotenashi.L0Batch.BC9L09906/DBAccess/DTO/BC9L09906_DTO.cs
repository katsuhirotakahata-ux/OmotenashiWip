using Lexus.Omotenashi.BC9L09906Common.DbUtil.Attribute;
using System;

namespace Lexus.Omotenashi.BC9L09906DBAccess.DTO
{
    public class BC9L09906TVWL041TDTO
    {
        /// <summary>
        /// システム区分
        /// </summary>
        [Column("KB_SYSTEM")]
        public string KbSystem { get; set; }

        /// <summary>
        /// オンライン稼働異常フラグ
        /// </summary>
        [Column("FL_ONLN_FAIL")]
        public string FlOnlnFail { get; set; }

        /// <summary>
        /// 結果更新日時
        /// </summary>
        [Column("DT_KEKKA_KOSIN")]
        public DateTime DtKekkaKosin { get; set; }

        /// <summary>
        /// データ作成日時
        /// </summary>
        [Column("DT_SAKUSEI")]
        public string DtSakusei { get; set; }

        /// <summary>
        /// テータ更新日時
        /// </summary>
        [Column("DT_KOSIN")]
        public string DtKosin { get; set; }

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

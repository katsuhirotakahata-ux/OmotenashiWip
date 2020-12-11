using System;
using System.Collections.Generic;
using System.Linq;
using Lexus.Omotenashi.L0DbAccess.DTO;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    public class BC9L09909DTO
    {
    }

    public class BC9L09909TVWL041TDTO
    {
        /// <summary>
        /// 会社コード
        /// </summary>
        [Column("CD_KAISYA")]
        public string CdKaisya { get; set; }

        /// <summary>
        /// オンライン終了日
        /// </summary>
        [Column("DT_ONLN_ED")]
        public string DtOnlnEd { get; set; }

        /// <summary>
        /// オンライン終了時間
        /// </summary>
        [Column("TM_ONLN_ED")]
        public string TmOnlnEd { get; set; }

        /// <summary>
        /// オンライン稼働異常フラグ
        /// </summary>
        [Column("FL_ONLN_FAIL")]
        public string FlOnlnFail { get; set; }

        /// <summary>
        /// オンライン終日停止フラグ
        /// </summary>
        [Column("FL_ONLN_STOP")]
        public string FlOnlnStop { get; set; }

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

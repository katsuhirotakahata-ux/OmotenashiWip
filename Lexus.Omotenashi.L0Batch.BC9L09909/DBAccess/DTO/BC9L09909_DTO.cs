using System;
using Lexus.Omotenashi.BC9L09909Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.BC9L09909DBAccess.DTO
{
    public class BC9L09909TVWL041TDTO
    {
        /// <summary>
        /// オンライン稼働異常フラグ
        /// </summary>
        [Column("FL_ONLN_FAIL")]
        public string FlOnlnFail { get; set; }
        
        /// <summary>
        /// 結果更新日時
        /// </summary>
        [Column("DT_KEKKA_KOSIN")]
        public string dtKekkaKosin { get; set; }
    }
}
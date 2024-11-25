using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    public class OC9L00216DTO
    {
        /// <summary>
        /// 座席情報DTO
        /// </summary>
        public class OC9L00216_MyLocation_DTO
        {
            /// <summary>
            /// 店内エリアコード
            /// </summary>
            [Column("CD_TAREA")]
            public string CdTarea { get; set; }

            /// <summary>
            /// 店内エリア名
            /// </summary>
            [Column("MJ_TANAME")]
            public string MjTaname { get; set; }

            /// <summary>
            /// テーブルNO
            /// </summary>
            [Column("CD_TABLENO")]
            public string CdTableNo { get; set; }

            /// <summary>
            /// 呈茶指示フラグ
            /// </summary>
            [Column("KB_TSIJI")]
            public string KbTsiji { get; set; }

        }

        /// <summary>
        /// 顧客情報DTO
        /// </summary>
        public class OC9L00216_Visitor_DTO
        {
            /// <summary>
            /// 顧客ID
            /// </summary>
            [Column("CSTMR")]
            public decimal CdCstmr { get; set; }

            /// <summary>
            /// 顔画像(S)パス
            /// </summary>
            [Column("KAO_IMG")]
            public string MjSkaoimg { get; set; }

            /// <summary>
            /// 続柄
            /// </summary>
            [Column("ZOKUGARA")]
            public string KbZokugara { get; set; }

            /// <summary>
            /// 呈茶不要フラグ
            /// </summary>
            [Column("THUYO")]
            public string KbThuyo { get; set; }

            ///// <summary>
            ///// ドリンクID
            ///// </summary>
            //[Column("CD_DRINK")]
            //public string CdDrink { get; set; }

        }

        /// <summary>
        /// 呈茶マスタリストDTO
        /// </summary>
        public class OC9L00216_Drink_DTO
        {
            /// <summary>
            /// ドリンクID
            /// </summary>
            [Column("CD_DRINK")]
            public string cdDrink { get; set; }

            /// <summary>
            /// ドリンク名称
            /// </summary>
            [Column("MJ_DNAME")]
            public string drinkName { get; set; }

            /// <summary>
            /// ドリンク名称(AppleWatch)
            /// </summary>
            [Column("MJ_DNAMEA")]
            public string drinkNameA { get; set; }
        }

        /// <summary>
        /// テーブルNOリストDTO
        /// </summary>
        public class OC9L00216_TableNo_DTO
        {
            /// <summary>
            /// テーブルNO
            /// </summary>
            [Column("CD_TABLENO")]
            public string noTable { get; set; }
        }

    }
}

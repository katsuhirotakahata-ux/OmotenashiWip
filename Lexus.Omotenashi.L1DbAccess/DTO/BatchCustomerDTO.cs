using Lexus.Omotenashi.Common.DbUtil.Attribute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L1DbAccess.DTO
{
    /// <summary>
    /// 来店予定取得バッチ機能の顧客情報のDTOクラス
    /// </summary>
    public class BatchCustomerDTO : ReservationBatchBaseDTO
    {
        //顧客基本DB	TBAZ000M    TBTEC04G

        ///<summary>
        /// 会社コード	
        ///</summary>
        [Column("CD_KAISYA")]
        public string CD_KAISYA { get; set; }

        ///<summary>
        /// お客コード	
        ///</summary>
        [Column("CD_OKYAKU")]
        public string CD_OKYAKU { get; set; }

        ///<summary>
        /// お客様カナ姓	
        ///</summary>
        [Column("KN_OKYAKUSE")]
        public string KN_OKYAKUSE { get; set; }

        ///<summary>
        /// お客様カナ名	
        ///</summary>
        [Column("KN_OKYAKUME")]
        public string KN_OKYAKUME { get; set; }

        ///<summary>
        /// お客さま名漢字1	
        ///</summary>
        [Column("KJ_OKYAKUM1")]
        public string KJ_OKYAKUM1 { get; set; }

        ///<summary>
        /// お客さま名漢字2	
        ///</summary>
        [Column("KJ_OKYAKUM2")]
        public string KJ_OKYAKUM2 { get; set; }

        ///<summary>
        /// 電話番号	
        ///</summary>
        [Column("NO_TEL")]
        public string NO_TEL { get; set; }

        ///<summary>
        /// 顧客抹消区分	
        ///</summary>
        [Column("KB_KYAMASYO")]
        public string KB_KYAMASYO { get; set; }

        ///<summary>
        /// 更新日時	
        ///</summary>
        [Column("DT_KOSIN")]
        public string DT_KOSIN { get; set; }


        //顧客付加DB TBAZ001M   TBTEC08G

        ///<summary>
        /// 性別区分	
        ///</summary>
        [Column("KB_SEIBETU")]
        public string KB_SEIBETU { get; set; }

        ///<summary>
        /// 携帯電話番号	
        ///</summary>
        [Column("NO_KEITAI")]
        public string NO_KEITAI { get; set; }

        ///<summary>
        /// 生年月日	
        ///</summary>
        [Column("DD_SEINEN")]
        public string DD_SEINEN { get; set; }



        //顧客担当DB TBAZ006M

        ///<summary>
        /// スタッフ店舗コード	
        ///</summary>
        [Column("CD_STAFFTEN")]
        public string CD_STAFFTEN { get; set; }

        ///<summary>
        /// スタッフコード	
        ///</summary>
        [Column("CD_STAFF")]
        public string CD_STAFF { get; set; }

        ///<summary>
        /// サービス店舗コード	
        ///</summary>
        [Column("CD_SVTENPO")]
        public string CD_SVTENPO { get; set; }


        /// <summary>
        /// 担当社員名
        /// </summary>
        [Column("KJ_SYAINMEI")]
        public string KJ_SYAINMEI { get; set; }


        //顧客メモDB TBAZ015M   TBTEC13G
        ///<summary>
        /// 顧客予備区分１ 	
        ///</summary>
        [Column("KB_KYAYOBI1")]
        public string KB_KYAYOBI1 { get; set; }

        ///<summary>
        /// 顧客予備区分２ 	
        ///</summary>
        [Column("KB_KYAYOBI2")]
        public string KB_KYAYOBI2 { get; set; }

        ///<summary>
        /// 顧客予備区分３ 	
        ///</summary>
        [Column("KB_KYAYOBI3")]
        public string KB_KYAYOBI3 { get; set; }

        ///<summary>
        /// 顧客予備区分４ 	
        ///</summary>
        [Column("KB_KYAYOBI4")]
        public string KB_KYAYOBI4 { get; set; }

        ///<summary>
        /// 顧客予備区分５ 	
        ///</summary>
        [Column("KB_KYAYOBI5")]
        public string KB_KYAYOBI5 { get; set; }

        ///<summary>
        /// 顧客予備区分６ 	
        ///</summary>
        [Column("KB_KYAYOBI6")]
        public string KB_KYAYOBI6 { get; set; }

        ///<summary>
        /// 顧客予備区分７ 	
        ///</summary>
        [Column("KB_KYAYOBI7")]
        public string KB_KYAYOBI7 { get; set; }

        ///<summary>
        /// 顧客予備区分８ 	
        ///</summary>
        [Column("KB_KYAYOBI8")]
        public string KB_KYAYOBI8 { get; set; }

        ///<summary>
        /// 顧客予備区分９ 	
        ///</summary>
        [Column("KB_KYAYOBI9")]
        public string KB_KYAYOBI9 { get; set; }

        ///<summary>
        /// 顧客予備区分１０ 	
        ///</summary>
        [Column("KB_KYAYOB10")]
        public string KB_KYAYOB10 { get; set; }


        /// <summary>
        /// 家族情報のリスト
        /// </summary>
        public List<string> FMLBTHS { get; set; }


        /// <summary>
        /// ソースシステム
        /// 1:ai, 2:ICJ, 3:Noa
        /// </summary>
        [Column("CD_SRCSYS")]
        public int CD_SRCSYS { get; set; }
    }
}

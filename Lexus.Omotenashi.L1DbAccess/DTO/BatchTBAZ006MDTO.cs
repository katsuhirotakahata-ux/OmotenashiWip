using Lexus.Omotenashi.Common.DbUtil.Attribute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L1DbAccess.DTO
{
    public class BatchTBAZ006MDTO
    {
        //顧客担当DB TBAZ006M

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
        /// 担当区分	
        ///</summary>
        [Column("KB_TANTOBUN")]

        public string KB_TANTOBUN { get; set; }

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

    }
}

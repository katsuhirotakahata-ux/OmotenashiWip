using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L3DbAccess.DTO
{
    /// <summary>
    /// 回送車両情報
    /// </summary>
    public class SC9L30604_DTO
    {

        /// <summary>
        /// 車名
        /// </summary>
        [Column("MJ_SYAMEI")]
        public string vclName { get; set; }

        /// <summary>
        /// 車色
        /// </summary>
        [Column("MJ_COLOR")]
        public string vclColor { get; set; }
        
        /// <summary>
        /// 登録Ｎｏ陸運支局名称
        /// </summary>
        [Column("KJ_RIKUSIM")]
        public string vclRikusim { get; set; }
        
        /// <summary>
        /// 登録Ｎｏ車種区分
        /// </summary>
        [Column("KB_NOSYASYU")]
        public string vclNoSyasyu { get; set; }
        
        /// <summary>
        /// 登録Ｎｏ業態コード
        /// </summary>
        [Column("CD_NOGYOTAID")]
        public string vclGyoutai { get; set; }
        
        /// <summary>
        /// 登録Ｎｏ整理番号
        /// </summary>
        [Column("NO_NOSEIRI")]
        public string vclNoSeiri { get; set; }

        /// <summary>
        /// 回送元駐車場エリアコード
        /// </summary>
        [Column("CD_ORGPAREA")]
        public string cdOrgParkingArea { get; set; }

        /// <summary>
        /// 回送元駐車場エリア名称
        /// </summary>
        [Column("ORG_PA_NAME")]
        public string mjOrgParkingArea { get; set; }

        /// <summary>
        /// 回送元駐車場エリアコード
        /// </summary>
        [Column("CD_DSTPAREA")]
        public string cdDstParkingArea { get; set; }

        /// <summary>
        /// 回送元駐車場エリア名称
        /// </summary>
        [Column("DST_PA_NAME")]
        public string mjDstParkingArea { get; set; }

        /// <summary>
        /// 引渡し予定日
        /// </summary>
        [Column("DD_UMODORI")]
        public string ddUmodori { get; set; }

        /// <summary>
        /// 引渡し予定時間
        /// </summary>
        [Column("TM_UMODORI")]
        public string tmUmodori { get; set; }

        /// <summary>
        /// 回送指示日時
        /// </summary>
        [Column("KAISO_SIJI")]
        public string dtKaisoSiji { get; set; }

        /// <summary>
        /// 回送応対社員コード
        /// </summary>
        [Column("CD_KASYAIN")]
        public string cdKSyain { get; set; }

        /// <summary>
        /// 回送応対社員名
        /// </summary>
        [Column("KJ_SYAINMEI")]
        public string kjSyainMei { get; set; }

        /// <summary>
        /// 回送ステータス区分
        /// </summary>
        [Column("KB_KAISOST")]
        public string kbKaisoSt { get; set; }
    }
}

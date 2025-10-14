using Lexus.Omotenashi.Common.DbUtil.Attribute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L1DbAccess.DTO
{
    /// <summary>
    /// 来店予定取得バッチ機能の車両情報のDTOクラス
    /// </summary>
    public class BatchCarInfoDTO : ReservationBatchBaseDTO
    {
        //車両基本DB	TBAZ017M    TBTEC05G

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


        /// <summary>
        /// 登録NO陸支コード
        /// </summary>
        [Column("CD_NORIKUSI")]
        public string CD_NORIKUSI { get; set; }

        /// <summary>
        /// 登録NO陸支名称
        /// </summary>
        [Column("KJ_RIKUSIM")]
        public string KJ_RIKUSIM { get; set; }

        /// <summary>
        /// 登録NO車種コード
        /// </summary>
        [Column("KB_NOSYASYU")]
        public string KB_NOSYASYU { get; set; }

        /// <summary>
        /// 登録NO業態コード
        /// </summary>
        [Column("CD_NOGYOTAI")]
        public string CD_NOGYOTAI { get; set; }

        /// <summary>
        /// 登録NO整理番号
        /// </summary>
        [Column("NO_NOSEIRI")]
        public string NO_NOSEIRI { get; set; }

        /// <summary>
        /// 車名
        /// </summary>
        [Column("MJ_SYAMEI")]
        public string MJ_SYAMEI { get; set; }

        /// <summary>
        /// カラーコード
        /// </summary>
        [Column("CD_COLOR")]
        public string CD_COLOR { get; set; }

        /// <summary>
        /// 顧客分類（新中区分）
        /// </summary>
        [Column("KB_SINCYU")]
        public string KB_SINCYU { get; set; }


        /// <summary>
        /// 初度登録年月日
        /// </summary>
        [Column("DD_SYODOTOR")]
        public string DD_SYODOTOR { get; set; }

        /// <summary>
        /// 車検満了日
        /// </summary>
        [Column("DD_SYKNMANR")]
        public string DD_SYKNMANR { get; set; }


        /// <summary>
        /// 走行キロ
        /// </summary>
        [Column("NU_SOUKOUKM")]
        public string NU_SOUKOUKM { get; set; }

        /// <summary>
        /// 納車日
        /// </summary>
        [Column("DD_NOUSYA")]
        public string DD_NOUSYA { get; set; }

        /// <summary>
        /// フレーム型式
        /// </summary>
        [Column("MJ_FRAMEKAT")]
        public string MJ_FRAMEKAT { get; set; }

        /// <summary>
        /// フレームＮＯ
        /// </summary>
        [Column("NO_FRAME")]
        public string NO_FRAME { get; set; }

        /// <summary>
        /// 販売会社
        /// </summary>
        [Column("CD_HANKAISY")]
        public string CD_HANKAISY { get; set; }

        /// <summary>
        /// 販売店舗コード
        /// </summary>
        [Column("CD_HANTENPO")]
        public string CD_HANTENPO { get; set; }

        /// <summary>
        /// 使用者
        /// </summary>
        [Column("MJ_SIYOSYA")]
        public string MJ_SIYOSYA { get; set; }

        /// <summary>
        /// 車両識別区分
        /// </summary>
        [Column("KB_SYRYSKBT")]
        public string KB_SYRYSKBT { get; set; }

        /// <summary>
        /// 販売店舗名称
        /// </summary>
        [Column("KJ_TENTANMS")]
        public string KJ_TENTANMS { get; set; }


        ///<summary>
        /// 車両抹消区分	
        ///</summary>
        [Column("KB_SYAMASSY")]
        public string KB_SYAMASSY { get; set; }

        ///<summary>
        /// 更新日時	
        ///</summary>
        [Column("DT_KOSIN")]
        public string DT_KOSIN { get; set; }


        /// <summary>
        /// ソースシステム
        /// 1:ai, 2:ICJ, 3:Noa
        /// </summary>
        [Column("CD_SRCSYS")]
        public int CD_SRCSYS { get; set; }

        //車両メモDB TBAZ020M   TBTEC12G
        ///<summary>
        /// 車両予備区分１ 	
        ///</summary>
        [Column("KB_SYAYOBI1")]
        public string KB_SYAYOBI1 { get; set; }

        ///<summary>
        /// 車両予備区分２ 	
        ///</summary>
        [Column("KB_SYAYOBI2")]
        public string KB_SYAYOBI2 { get; set; }

        ///<summary>
        /// 車両予備区分３ 	
        ///</summary>
        [Column("KB_SYAYOBI3")]
        public string KB_SYAYOBI3 { get; set; }

        ///<summary>
        /// 車両予備区分４ 	
        ///</summary>
        [Column("KB_SYAYOBI4")]
        public string KB_SYAYOBI4 { get; set; }

        ///<summary>
        /// 車両予備区分５ 	
        ///</summary>
        [Column("KB_SYAYOBI5")]
        public string KB_SYAYOBI5 { get; set; }

        ///<summary>
        /// 車両予備区分６ 	
        ///</summary>
        [Column("KB_SYAYOBI6")]
        public string KB_SYAYOBI6 { get; set; }

        ///<summary>
        /// 車両予備区分７ 	
        ///</summary>
        [Column("KB_SYAYOBI7")]
        public string KB_SYAYOBI7 { get; set; }

        ///<summary>
        /// 車両予備区分８ 	
        ///</summary>
        [Column("KB_SYAYOBI8")]
        public string KB_SYAYOBI8 { get; set; }

        ///<summary>
        /// 車両予備区分９ 	
        ///</summary>
        [Column("KB_SYAYOBI9")]
        public string KB_SYAYOBI9 { get; set; }

        ///<summary>
        /// 車両予備区分１０ 	
        ///</summary>
        [Column("KB_SYAYOB10")]
        public string KB_SYAYOB10 { get; set; }


    }
}

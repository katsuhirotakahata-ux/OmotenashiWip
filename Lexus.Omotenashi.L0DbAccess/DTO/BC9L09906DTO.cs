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
    public class BC9L09906DTO
    {
    }

    public class BC9L09906TVWL041TDTO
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

    public class BC9L09906TBZS001MDTO
    {
        /// <summary>
        /// 会社コード
        /// </summary>
        [Column("CD_KAISYA")]
        public string CdKaisya { get; set; }

        /// <summary>
        /// 西暦
        /// </summary>
        [Column("NU_SEIREKI")]
        public string NuSeireki { get; set; }

        /// <summary>
        /// 月
        /// </summary>
        [Column("NU_TUKI")]
        public string NuTuki { get; set; }

        /// <summary>
        /// 日付数
        /// </summary>
        [Column("SU_HIZUKE")]
        public string SuHizuke { get; set; }

        /// <summary>
        /// 日中パターン１日
        /// </summary>
        [Column("MJ_NITIPT1")]
        public string MjNitipt1 { get; set; }

        /// <summary>
        /// 夜間パターン１日
        /// </summary>
        [Column("MJ_YORUPT1")]
        public string MjYorupt1 { get; set; }

        /// <summary>
        /// 電源状態１日
        /// </summary>
        [Column("KB_POWJTA1")]
        public string KbPowjta1 { get; set; }

        /// <summary>
        /// 日中パターン２日
        /// </summary>
        [Column("MJ_NITIPT2")]
        public string MjNitipt2 { get; set; }

        /// <summary>
        /// 夜間パターン２日
        /// </summary>
        [Column("MJ_YORUPT2")]
        public string MjYorupt2 { get; set; }

        /// <summary>
        /// 電源状態２日
        /// </summary>
        [Column("KB_POWJTA2")]
        public string KbPowjta2 { get; set; }

        /// <summary>
        /// 日中パターン３日
        /// </summary>
        [Column("MJ_NITIPT3")]
        public string MjNitipt3 { get; set; }

        /// <summary>
        /// 夜間パターン３日
        /// </summary>
        [Column("MJ_YORUPT3")]
        public string MjYorupt3 { get; set; }

        /// <summary>
        /// 電源状態３日
        /// </summary>
        [Column("KB_POWJTA3")]
        public string KbPowjta3 { get; set; }

        /// <summary>
        /// 日中パターン４日
        /// </summary>
        [Column("MJ_NITIPT4")]
        public string MjNitipt4 { get; set; }

        /// <summary>
        /// 夜間パターン４日
        /// </summary>
        [Column("MJ_YORUPT4")]
        public string MjYorupt4 { get; set; }

        /// <summary>
        /// 電源状態４日
        /// </summary>
        [Column("KB_POWJTA4")]
        public string KbPowjta4 { get; set; }

        /// <summary>
        /// 日中パターン５日
        /// </summary>
        [Column("MJ_NITIPT5")]
        public string MjNitipt5 { get; set; }

        /// <summary>
        /// 夜間パターン５日
        /// </summary>
        [Column("MJ_YORUPT5")]
        public string MjYorupt5 { get; set; }

        /// <summary>
        /// 電源状態５日
        /// </summary>
        [Column("KB_POWJTA5")]
        public string KbPowjta5 { get; set; }

        /// <summary>
        /// 日中パターン６日
        /// </summary>
        [Column("MJ_NITIPT6")]
        public string MjNitipt6 { get; set; }

        /// <summary>
        /// 夜間パターン６日
        /// </summary>
        [Column("MJ_YORUPT6")]
        public string MjYorupt6 { get; set; }

        /// <summary>
        /// 電源状態６日
        /// </summary>
        [Column("KB_POWJTA6")]
        public string KbPowjta6 { get; set; }

        /// <summary>
        /// 日中パターン７日
        /// </summary>
        [Column("MJ_NITIPT7")]
        public string MjNitipt7 { get; set; }

        /// <summary>
        /// 夜間パターン７日
        /// </summary>
        [Column("MJ_YORUPT7")]
        public string MjYorupt7 { get; set; }

        /// <summary>
        /// 電源状態７日
        /// </summary>
        [Column("KB_POWJTA7")]
        public string KbPowjta7 { get; set; }

        /// <summary>
        /// 日中パターン８日
        /// </summary>
        [Column("MJ_NITIPT8")]
        public string MjNitipt8 { get; set; }

        /// <summary>
        /// 夜間パターン８日
        /// </summary>
        [Column("MJ_YORUPT8")]
        public string MjYorupt8 { get; set; }

        /// <summary>
        /// 電源状態８日
        /// </summary>
        [Column("KB_POWJTA8")]
        public string KbPowjta8 { get; set; }

        /// <summary>
        /// 日中パターン９日
        /// </summary>
        [Column("MJ_NITIPT9")]
        public string MjNitipt9 { get; set; }

        /// <summary>
        /// 夜間パターン９日
        /// </summary>
        [Column("MJ_YORUPT9")]
        public string MjYorupt9 { get; set; }

        /// <summary>
        /// 電源状態９日
        /// </summary>
        [Column("KB_POWJTA9")]
        public string KbPowjta9 { get; set; }

        /// <summary>
        /// 日中パターン１０日
        /// </summary>
        [Column("MJ_NITIPT10")]
        public string MjNitipt10 { get; set; }

        /// <summary>
        /// 夜間パターン１０日
        /// </summary>
        [Column("MJ_YORUPT10")]
        public string MjYorupt10 { get; set; }

        /// <summary>
        /// 電源状態１０日
        /// </summary>
        [Column("KB_POWJTA10")]
        public string KbPowjta10 { get; set; }

        /// <summary>
        /// 日中パターン１１日
        /// </summary>
        [Column("MJ_NITIPT11")]
        public string MjNitipt11 { get; set; }

        /// <summary>
        /// 夜間パターン１１日
        /// </summary>
        [Column("MJ_YORUPT11")]
        public string MjYorupt11 { get; set; }

        /// <summary>
        /// 電源状態１１日
        /// </summary>
        [Column("KB_POWJTA11")]
        public string KbPowjta11 { get; set; }

        /// <summary>
        /// 日中パターン１２日
        /// </summary>
        [Column("MJ_NITIPT12")]
        public string MjNitipt12 { get; set; }

        /// <summary>
        /// 夜間パターン１２日
        /// </summary>
        [Column("MJ_YORUPT12")]
        public string MjYorupt12 { get; set; }

        /// <summary>
        /// 電源状態１２日
        /// </summary>
        [Column("KB_POWJTA12")]
        public string KbPowjta12 { get; set; }

        /// <summary>
        /// 日中パターン１３日
        /// </summary>
        [Column("MJ_NITIPT13")]
        public string MjNitipt13 { get; set; }

        /// <summary>
        /// 夜間パターン１３日
        /// </summary>
        [Column("MJ_YORUPT13")]
        public string MjYorupt13 { get; set; }

        /// <summary>
        /// 電源状態１３日
        /// </summary>
        [Column("KB_POWJTA13")]
        public string KbPowjta13 { get; set; }

        /// <summary>
        /// 日中パターン１４日
        /// </summary>
        [Column("MJ_NITIPT14")]
        public string MjNitipt14 { get; set; }

        /// <summary>
        /// 夜間パターン１４日
        /// </summary>
        [Column("MJ_YORUPT14")]
        public string MjYorupt14 { get; set; }

        /// <summary>
        /// 電源状態１４日
        /// </summary>
        [Column("KB_POWJTA14")]
        public string KbPowjta14 { get; set; }

        /// <summary>
        /// 日中パターン１５日
        /// </summary>
        [Column("MJ_NITIPT15")]
        public string MjNitipt15 { get; set; }

        /// <summary>
        /// 夜間パターン１５日
        /// </summary>
        [Column("MJ_YORUPT15")]
        public string MjYorupt15 { get; set; }

        /// <summary>
        /// 電源状態１５日
        /// </summary>
        [Column("KB_POWJTA15")]
        public string KbPowjta15 { get; set; }

        /// <summary>
        /// 日中パターン１６日
        /// </summary>
        [Column("MJ_NITIPT16")]
        public string MjNitipt16 { get; set; }

        /// <summary>
        /// 夜間パターン１６日
        /// </summary>
        [Column("MJ_YORUPT16")]
        public string MjYorupt16 { get; set; }

        /// <summary>
        /// 電源状態１６日
        /// </summary>
        [Column("KB_POWJTA16")]
        public string KbPowjta16 { get; set; }

        /// <summary>
        /// 日中パターン１７日
        /// </summary>
        [Column("MJ_NITIPT17")]
        public string MjNitipt17 { get; set; }

        /// <summary>
        /// 夜間パターン１７日
        /// </summary>
        [Column("MJ_YORUPT17")]
        public string MjYorupt17 { get; set; }

        /// <summary>
        /// 電源状態１７日
        /// </summary>
        [Column("KB_POWJTA17")]
        public string KbPowjta17 { get; set; }

        /// <summary>
        /// 日中パターン１８日
        /// </summary>
        [Column("MJ_NITIPT18")]
        public string MjNitipt18 { get; set; }

        /// <summary>
        /// 夜間パターン１８日
        /// </summary>
        [Column("MJ_YORUPT18")]
        public string MjYorupt18 { get; set; }

        /// <summary>
        /// 電源状態１８日
        /// </summary>
        [Column("KB_POWJTA18")]
        public string KbPowjta18 { get; set; }

        /// <summary>
        /// 日中パターン１９日
        /// </summary>
        [Column("MJ_NITIPT19")]
        public string MjNitipt19 { get; set; }

        /// <summary>
        /// 夜間パターン１９日
        /// </summary>
        [Column("MJ_YORUPT19")]
        public string MjYorupt19 { get; set; }

        /// <summary>
        /// 電源状態１９日
        /// </summary>
        [Column("KB_POWJTA19")]
        public string KbPowjta19 { get; set; }

        /// <summary>
        /// 日中パターン２０日
        /// </summary>
        [Column("MJ_NITIPT20")]
        public string MjNitipt20 { get; set; }

        /// <summary>
        /// 夜間パターン２０日
        /// </summary>
        [Column("MJ_YORUPT20")]
        public string MjYorupt20 { get; set; }

        /// <summary>
        /// 電源状態２０日
        /// </summary>
        [Column("KB_POWJTA20")]
        public string KbPowjta20 { get; set; }

        /// <summary>
        /// 日中パターン２１日
        /// </summary>
        [Column("MJ_NITIPT21")]
        public string MjNitipt21 { get; set; }

        /// <summary>
        /// 夜間パターン２１日
        /// </summary>
        [Column("MJ_YORUPT21")]
        public string MjYorupt21 { get; set; }

        /// <summary>
        /// 電源状態２１日
        /// </summary>
        [Column("KB_POWJTA21")]
        public string KbPowjta21 { get; set; }

        /// <summary>
        /// 日中パターン２２日
        /// </summary>
        [Column("MJ_NITIPT22")]
        public string MjNitipt22 { get; set; }

        /// <summary>
        /// 夜間パターン２２日
        /// </summary>
        [Column("MJ_YORUPT22")]
        public string MjYorupt22 { get; set; }

        /// <summary>
        /// 電源状態２２日
        /// </summary>
        [Column("KB_POWJTA22")]
        public string KbPowjta22 { get; set; }

        /// <summary>
        /// 日中パターン２３日
        /// </summary>
        [Column("MJ_NITIPT23")]
        public string MjNitipt23 { get; set; }

        /// <summary>
        /// 夜間パターン２３日
        /// </summary>
        [Column("MJ_YORUPT23")]
        public string MjYorupt23 { get; set; }

        /// <summary>
        /// 電源状態２３日
        /// </summary>
        [Column("KB_POWJTA23")]
        public string KbPowjta23 { get; set; }

        /// <summary>
        /// 日中パターン２４日
        /// </summary>
        [Column("MJ_NITIPT24")]
        public string MjNitipt24 { get; set; }

        /// <summary>
        /// 夜間パターン２４日
        /// </summary>
        [Column("MJ_YORUPT24")]
        public string MjYorupt24 { get; set; }

        /// <summary>
        /// 電源状態２４日
        /// </summary>
        [Column("KB_POWJTA24")]
        public string KbPowjta24 { get; set; }

        /// <summary>
        /// 日中パターン２５日
        /// </summary>
        [Column("MJ_NITIPT25")]
        public string MjNitipt25 { get; set; }

        /// <summary>
        /// 夜間パターン２５日
        /// </summary>
        [Column("MJ_YORUPT25")]
        public string MjYorupt25 { get; set; }

        /// <summary>
        /// 電源状態２５日
        /// </summary>
        [Column("KB_POWJTA25")]
        public string KbPowjta25 { get; set; }

        /// <summary>
        /// 日中パターン２６日
        /// </summary>
        [Column("MJ_NITIPT26")]
        public string MjNitipt26 { get; set; }

        /// <summary>
        /// 夜間パターン２６日
        /// </summary>
        [Column("MJ_YORUPT26")]
        public string MjYorupt26 { get; set; }

        /// <summary>
        /// 電源状態２６日
        /// </summary>
        [Column("KB_POWJTA26")]
        public string KbPowjta26 { get; set; }

        /// <summary>
        /// 日中パターン２７日
        /// </summary>
        [Column("MJ_NITIPT27")]
        public string MjNitipt27 { get; set; }

        /// <summary>
        /// 夜間パターン２７日
        /// </summary>
        [Column("MJ_YORUPT27")]
        public string MjYorupt27 { get; set; }

        /// <summary>
        /// 電源状態２７日
        /// </summary>
        [Column("KB_POWJTA27")]
        public string KbPowjta27 { get; set; }

        /// <summary>
        /// 日中パターン２８日
        /// </summary>
        [Column("MJ_NITIPT28")]
        public string MjNitipt28 { get; set; }

        /// <summary>
        /// 夜間パターン２８日
        /// </summary>
        [Column("MJ_YORUPT28")]
        public string MjYorupt28 { get; set; }

        /// <summary>
        /// 電源状態２８日
        /// </summary>
        [Column("KB_POWJTA28")]
        public string KbPowjta28 { get; set; }

        /// <summary>
        /// 日中パターン２９日
        /// </summary>
        [Column("MJ_NITIPT29")]
        public string MjNitipt29 { get; set; }

        /// <summary>
        /// 夜間パターン２９日
        /// </summary>
        [Column("MJ_YORUPT29")]
        public string MjYorupt29 { get; set; }

        /// <summary>
        /// 電源状態２９日
        /// </summary>
        [Column("KB_POWJTA29")]
        public string KbPowjta29 { get; set; }

        /// <summary>
        /// 日中パターン３０日
        /// </summary>
        [Column("MJ_NITIPT30")]
        public string MjNitipt30 { get; set; }

        /// <summary>
        /// 夜間パターン３０日
        /// </summary>
        [Column("MJ_YORUPT30")]
        public string MjYorupt30 { get; set; }

        /// <summary>
        /// 電源状態３０日
        /// </summary>
        [Column("KB_POWJTA30")]
        public string KbPowjta30 { get; set; }

        /// <summary>
        /// 日中パターン３１日
        /// </summary>
        [Column("MJ_NITIPT31")]
        public string MjNitipt31 { get; set; }

        /// <summary>
        /// 夜間パターン３１日
        /// </summary>
        [Column("MJ_YORUPT31")]
        public string MjYorupt31 { get; set; }

        /// <summary>
        /// 電源状態３１日
        /// </summary>
        [Column("KB_POWJTA31")]
        public string KbPowjta31 { get; set; }
    }

    public class BC9L09906TBWP001MDTO
    {
        /// <summary>
        /// 会社コード
        /// </summary>
        [Column("CD_KAISYA")]
        public string CdKaisya { get; set; }
        
        /// <summary>
        /// パターン
        /// </summary>
        [Column("MJ_PATTREN")]
        public string MjPattren { get; set; }
        
        /// <summary>
        /// 電源ＯＮ時間
        /// </summary>
        [Column("TM_POWON")]
        public string TmPowon { get; set; }
        
        /// <summary>
        /// 電源ＯＦＦ有無
        /// </summary>
        [Column("KB_POWOFFUM")]
        public string KbPowoffum { get; set; }
        
        /// <summary>
        /// オンライン終了時間
        /// </summary>
        [Column("TM_ONLINEEN")]
        public string TmOnlineen { get; set; }
        
        /// <summary>
        /// 自動運転開始時間
        /// </summary>
        [Column("TM_JIDUNTNK")]
        public string TmJiduntnk { get; set; }
        
        /// <summary>
        /// 自動運転終了時間
        /// </summary>
        [Column("TM_JIDUNTNS")]
        public string TmJiduntns { get; set; }
        
        /// <summary>
        /// リブート時間
        /// </summary>
        [Column("TM_REBUTO")]
        public string TmRebuto { get; set; }
        
        /// <summary>
        /// リブート有無
        /// </summary>
        [Column("KB_REBUTOUM")]
        public string KbRebutoum { get; set; }
        
        /// <summary>
        /// 更新有無
        /// </summary>
        [Column("KB_KOSIUM")]
        public string KbKosium { get; set; }
        
        /// <summary>
        /// 店舗オンライン終了時間
        /// </summary>
        [Column("TM_TENONEND")]
        public string TmTenonend { get; set; }
    }
}

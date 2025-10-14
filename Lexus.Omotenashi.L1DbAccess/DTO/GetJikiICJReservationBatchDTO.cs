using Lexus.Omotenashi.Common.DbUtil.Attribute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L1DbAccess.DTO
{
    /// <summary>
    /// 次期i-CROP-J来店予定情報のDTOクラス
    /// </summary>
    public class GetJikiICJReservationBatchDTO
    {
        /// <summary>
        /// カスタムオブジェクトID
        /// </summary>
        [Column("Id")]
        public string Id { get; set; }

        /// <summary>
        /// 終日
        /// </summary>
        [Column("tcrm__ShujitsuFlg__c")]
        public bool ShujitsuFlg { get; set; }

        /// <summary>
        /// 活動開始日
        /// </summary>
        [Column("tcrm__KatsudoKaishiBi__c")]
        public string KatsudoKaishiBi { get; set; }

        /// <summary>
        /// 活動開始時間
        /// </summary>
        [Column("tcrm__KatsudoKaishiJikan__c")]
        public string KatsudoKaishiJikan { get; set; }

        /// <summary>
        /// 活動終了日
        /// </summary>
        [Column("tcrm__KatsudoShuryoBi__c")]
        public string KatsudoShuryoBi { get; set; }

        /// <summary>
        /// 活動終了時間
        /// </summary>
        [Column("tcrm__KatsudoShuryoJikan__c")]
        public string KatsudoShuryoJikan { get; set; }

        /// <summary>
        /// 区分コード
        /// </summary>
        [Column("tcrm__NyukoKubunMei__r.tcrm__KubunCode__c")]
        public string KubunCode { get; set; }

        /// <summary>
        /// お客様コード
        /// </summary>
        [Column("tcrm__Okyakusama__r.tcrm__OkyakusamaCode__c")]
        public string OkyakusamaCode { get; set; }

        /// <summary>
        /// 陸支コード(納期CS以外)
        /// </summary>
        [Column("tcrm__Sharyo__r.tcrm__TorokuNoRikushiMeisho__r.tcrm__RikushiCode__c")]
        public string RikushiCode1 { get; set; }

        /// <summary>
        /// 陸支コード(納期CS)
        /// </summary>
        [Column("tcrm__NokiCs__r.tcrm__TorokuNoRikushiMeisho__r.tcrm__RikushiCode__c")]
        public string RikushiCode2 { get; set; }

        /// <summary>
        /// 登録ＮＯ車種区分(納期CS以外)
        /// </summary>
        [Column("tcrm__Sharyo__r.tcrm__TorokuNoShashuKubun__c")]
        public string TorokuNoShashuKubun1 { get; set; }

        /// <summary>
        /// 登録ＮＯ車種区分(納期CS)
        /// </summary>
        [Column("tcrm__NokiCs__r.tcrm__TorokuNoShashuKubun__c")]
        public string TorokuNoShashuKubun2 { get; set; }

        /// <summary>
        /// 登録ＮＯ業態コード(納期CS以外)
        /// </summary>
        [Column("tcrm__Sharyo__r.tcrm__TorokuNoGyotaiCode__c")]
        public string TorokuNoGyotaiCode1 { get; set; }

        /// <summary>
        /// 登録ＮＯ業態コード(納期CS)
        /// </summary>
        [Column("tcrm__NokiCs__r.tcrm__TorokuNoGyotaiCode__c")]
        public string TorokuNoGyotaiCode2 { get; set; }

        /// <summary>
        /// お客様名カナ姓
        /// </summary>
        [Column("tcrm__Okyakusama__r.tcrm__OkyakusamaKanasei__c")]
        public string OkyakusamaKanasei { get; set; }

        /// <summary>
        /// お客様名カナ名
        /// </summary>
        [Column("tcrm__Okyakusama__r.tcrm__OkyakusamaKanamei__c")]
        public string OkyakusamaKanamei { get; set; }

        /// <summary>
        /// お客様名カナ(納期CS)
        /// </summary>
        [Column("tcrm__NokiCs__r.tcrm__OkyakusamaMeiKana__c")]
        public string OkyakusamaMeiKana { get; set; }

        /// <summary>
        /// お客様名漢字１
        /// </summary>
        [Column("tcrm__Okyakusama__r.tcrm__OkyakusamaMeiKanji1__c")]
        public string OkyakusamaMeiKanji1 { get; set; }

        /// <summary>
        /// お客様名漢字２
        /// </summary>
        [Column("tcrm__Okyakusama__r.tcrm__OkyakusamaMeiKanji2__c")]
        public string OkyakusamaMeiKanji2 { get; set; }

        /// <summary>
        /// お客様名漢字(納期CS)
        /// </summary>
        [Column("tcrm__NokiCs__r.tcrm__OkyakusamaMeiKanji__c")]
        public string OkyakusamaMeiKanji { get; set; }

        /// <summary>
        /// 登録ＮＯ整理番号(納期CS以外)
        /// </summary>
        [Column("tcrm__Sharyo__r.tcrm__TorokuNoSeiriBango__c")]
        public string TorokuNoSeiriBango1 { get; set; }

        /// <summary>
        /// 登録ＮＯ整理番号(納期CS)
        /// </summary>
        [Column("tcrm__NokiCs__r.tcrm__TorokuNoSeiriBango__c")]
        public string TorokuNoSeiriBango2 { get; set; }

        /// <summary>
        /// 社員コード
        /// </summary>
        [Column("tcrm__KatsudoStaff__r.tcrm__StaffCode__c")]
        public string StaffCode { get; set; }

        /// <summary>
        /// 会社コード
        /// </summary>
        [Column("tcrm__KatsudoTenpo__r.tcrm__KaishaCode__c")]
        public string KaishaCode { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        [Column("tcrm__KatsudoTenpo__r.tcrm__TenpoCode__c")]
        public string TenpoCode { get; set; }

        /// <summary>
        /// 予約ＩＤ
        /// </summary>
        [Column("tcrm__YoyakuID__c")]
        public string YoyakuID { get; set; }

        /// <summary>
        /// 最終更新日
        /// </summary>
        [Column("LastModifiedDate")]
        public string LastModifiedDate { get; set; }

        /// <summary>
        /// 陸支名称(納期CS以外)
        /// </summary>
        [Column("tcrm__Sharyo__r.tcrm__TorokuNoRikushiMeisho__r.Name")]
        public string RikushiName1 { get; set; }

        /// <summary>
        /// 陸支名称(納期CS)
        /// </summary>
        [Column("tcrm__NokiCs__r.tcrm__TorokuNoRikushiMeisho__r.Name")]
        public string RikushiName2 { get; set; }

        /// <summary>
        /// 店舗名称
        /// </summary>
        [Column("tcrm__KatsudoTenpo__r.Name")]
        public string TenpoName { get; set; }

        /// <summary>
        /// 店舗短縮名
        /// </summary>
        [Column("tcrm__KatsudoTenpo__r.tcrm__TenpoTanshukuMeisho__c")]
        public string TenpoTanshukuMeisho { get; set; }

        /// <summary>
        /// 活動種類
        /// </summary>
        [Column("tcrm__KatsudoNoShurui_ChuBunrui__c")]
        public string KatsudoNoShurui { get; set; }

        /// <summary>
        /// 目的
        /// </summary>
        [Column("tcrm__Mokuteki__c")]
        public string Mokuteki { get; set; }

        /// <summary>
        /// 納車区分
        /// </summary>
        public string KbNousya { get; set; }

        /// <summary>
        /// 納車名称
        /// </summary>
        public string MjNousya { get; set; }

        /// <summary>
        /// ソースシステム
        /// </summary>
        public int CdSrcsys { get; set; }
    }
}

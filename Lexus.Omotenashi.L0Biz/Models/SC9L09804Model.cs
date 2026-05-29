using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// SC9L09804_スタッフ登録画面モデル
    /// </summary>
    public class SC9L09804Model
    {
        /// <summary>
        /// 処理結果コード
        /// </summary>
        public string ResultCode { get; set; }


        /// <summary>
        /// staff役職表示区分
        /// </summary>
        [JsonProperty(PropertyName = "StaffPosionValue")]
        public string StaffPosionValue { get; set; }

        /// <summary>
        /// 役職リスト
        /// </summary>
        public List<SC9L09804PostInformation> PostInformationList { get; set; }

        /// <summary>
        /// 社員情報リスト
        /// </summary>
        public List<SC9L09804StaffInformation> StaffInformationList { get; set; }
    }

    /// <summary>
    /// 役職情報モデル
    /// </summary>
    public class SC9L09804PostInformation
    {
        /// <summary>
        /// 役職区分
        /// </summary>
        [Column("CD_YAKUSYOKU")]
        public string CdYakusyoku { get; set; }

        /// <summary>
        /// 役職名称
        /// </summary>
        [Column("MJ_YAKUSYOKU")]
        public string MjYakusyoku { get; set; }
    }

    /// <summary>
    /// 社員情報モデル
    /// </summary>
    public class SC9L09804StaffInformation
    {
        /// <summary>
        /// 社員コード
        /// </summary>
        [Column("CD_SYAIN")]
        [JsonProperty(PropertyName = "CdSyain")]
        public string CdSyain { get; set; }

        /// <summary>
        /// 社員名
        /// </summary>
        [Column("KJ_SYAINMEI")]
        public string KjSyainmei { get; set; }

        /// <summary>
        /// 社員名カナ（読み上げ文言）
        /// </summary>
        [Column("KN_SYAINMEI")]
        public string KnSyainmei { get; set; }

        /// <summary>
        /// 役職区分
        /// </summary>
        [Column("CD_YAKUSYOKU")]
        public string CdYakusyoku { get; set; }

        /// <summary>
        /// 役職名称
        /// </summary>
        [Column("MJ_YAKUSYOKU")]
        public string MjYakusyoku { get; set; }

        /// <summary>
        /// メールアドレス
        /// </summary>
        [Column("MJ_MAIL")]
        public string MjMail { get; set; }

        /// <summary>
        /// グループID
        /// </summary>
        [Column("NO_GROUP")]
        public string NoGroup { get; set; }

        /// <summary>
        /// 並び順(変更前)
        /// </summary>
        public string NoDispodrBef { get; set; }

        /// <summary>
        /// 並び順
        /// </summary>
        [Column("NO_DISPODR")]
        public string NoDispodr { get; set; }

        /// <summary>
        /// データタイプ
        /// </summary>
        public string KbDataType { get; set; }
    }
}

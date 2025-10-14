using System;
using System.Collections.Generic;
using System.Globalization;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L3Biz.Models.ScStaff
{
    /// <summary>
    /// SCスタッフモデル
    /// </summary>
    public class ScStaffModel
    {
        /// <summary>
        /// 社員コード
        /// </summary>
        [Column("CD_SYAIN")]
        public string CdSyain { get; set; }

        /// <summary>
        /// 社員名(役職付)
        /// </summary>
        [Column("SYAINSEIYAKU")]
        public string KjSyainMeiYaku { get; set; }

        /// <summary>
        /// 社員グループ
        /// </summary>
        [Column("SYAIN_GROUP")]
        public string SyainGroupId { get; set; }

        /// <summary>
        /// 行動区分
        /// </summary>
        [Column("KB_ACTION")]
        public string KbAction { get; set; }

        /// <summary>
        /// 戻り区分(0:当日,1:日跨ぎ)
        /// </summary>
        [Column("KB_SCMODORI")]
        public string KbScModori { get; set; }

        /// <summary>
        /// 戻り日時
        /// </summary>
        [Column("DT_SCMODORI")]
        public DateTime? dtScModori { get; set; }

        /// <summary>
        /// 戻り日時(文字列)
        /// </summary>
        public string mjScModori { get; set; }

        /// <summary>
        /// 行動名称
        /// </summary>
        [Column("MJ_ACTION")]
        public string MjAction { get; set; }

        /// <summary>
        /// 背景色
        /// </summary>
        [Column("KB_COLOR")]
        public string kbColor { get; set; }

        /// <summary>
        /// 詳細項目2
        /// </summary>
        [Column("KB_DETAIL2")]
        public string kbDetail2 { get; set; }

    }

    /// <summary>
    /// スタッフ行動モデル
    /// </summary>
    public class StaffActionModel
    {
        /// <summary>
        /// 行動区分
        /// </summary>
        [Column("KB_ACTION")]
        public string KbAction { get; set; }

        /// <summary>
        /// 行動名称
        /// </summary>
        [Column("MJ_ACTION")]
        public string MjAction { get; set; }

        /// <summary>
        /// 詳細項目2
        /// </summary>
        [Column("KB_DETAIL2")]
        public string KbDetail2 { get; set; }
    }

    /// <summary>
    /// 登録するSCのリスト
    /// </summary>
    public class SetScInfo
    {
        /// <summary>
        /// 社員コード
        /// </summary>
        public string cdSyain { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SetScInfo(string aSyainCd) 
        {
            this.cdSyain = aSyainCd;
        }
    }

    /// <summary>
    /// 外出時戻り時刻
    /// </summary>
    public class OutTimeModel
    {
        /// <summary>
        /// 戻り区分
        /// </summary>
        public string ModoriKb { get; set; }

        /// <summary>
        /// 戻り日時
        /// </summary>
        public string ModoriTime { get; set; }
    }

    /// <summary>
    /// 外出時戻り時間リスト
    /// </summary>
    public class OutTimeScheduleModel
    {
        /// <summary>
        /// 日跨ぎ:0用スケジュール
        /// </summary>
        public List<OutTimeModel> OutTimeModelHour { get; set; }

        /// <summary>
        /// 日跨ぎ:1用スケジュール
        /// </summary>
        public List<OutTimeModel> OutTimeModelDate { get; set; }
    }

    /// <summary>
    /// スタッフリスト
    /// </summary>
    public class StaffList
    {
        /// <summary>
        /// スタッフ情報
        /// </summary>
        public List<ScStaffModel> staff { get; set; }

        /// <summary>
        /// スタッフステータス一覧
        /// </summary>
        public List<StaffActionModel> actionList { get; set; }

        /// <summary>
        /// 外出時戻り時間一覧
        /// </summary>
        public OutTimeScheduleModel outTimeList { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public StaffList()
        {
            staff = new List<ScStaffModel>();
            actionList = new List<StaffActionModel>();
            outTimeList = new OutTimeScheduleModel();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L2DbAccess.DTO;

namespace Lexus.Omotenashi.L2Biz.Models
{
    /// <summary>
    /// SC9L20115のチップ情報を保持するクラス
    /// </summary>
    public class SC9L20115AreaData : BaseModel
    {
        #region 公開プロパティ

        /// <summary>
        /// 表示エリアタイプ
        /// </summary>
        public string dispAreaType { get; set; }

        /// <summary>
        /// 来店通知情報リスト
        /// </summary>
        public List<SC9L20115VisitChipData> VisitChipList { get; set; }

        /// <summary>
        /// 来店目的マスタリスト
        /// </summary>
        public List<TVWL206MDTO> RaitenMokutekiList { get; set; }

        #endregion

        #region 公開メソッド

        /// <summary>
        /// 顧客名のStyleClass名を取得
        /// </summary>
        /// <param name="KbOnaji">名義人同一フラグ</param>
        /// <returns></returns>
        public string GetCstNameClassName(string KbOnaji)
        {
            if (KbOnaji.Equals("0"))
            {
                return "visCstInfoArea visCstName-Company";
            } 
            else
            {
                return "visCstInfoArea";
            }
        }

        /// <summary>
        /// 引取予定日時を表示用に「mm/dd」形式で取得
        /// </summary>
        /// <param name="target">引取予定日時</param>
        /// <returns>加工後の引取予定日時</returns>
        public string GetHikitoriDate(DateTime target)
        {
            if (target == DateTime.MinValue)
            {
                return GetDisplayValueOfDay(DateTime.Now);
            }

            return GetDisplayValueOfDay(target);
        }

        /// <summary>
        /// 引取予定日時を表示用に「hh：㎜」形式で取得
        /// </summary>
        /// <param name="target">引取予定日時</param>
        /// <returns>加工後の引取予定日時</returns>
        public string GetHikitoriTime(DateTime target)
        {
            if (target == DateTime.MinValue)
            {
                return string.Empty;
            }

            string ret = GetDisplayValueOfTime(target);

            if (ret.Equals("00:00"))
            {
                return string.Empty;
            }

            return ret;
        }


        #endregion
    }
}

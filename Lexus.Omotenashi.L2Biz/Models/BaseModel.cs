using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L2Biz.Models
{
    /// <summary>
    /// 基本モデルクラス
    /// </summary>
    public class BaseModel
    {
        #region 公開プロパティ

        /// <summary>
        /// プッシュ通知ユーザID（[機能ID]@[会社コード][店舗コード]）
        /// </summary>
        public string PushUserId { get; set; }

        /// <summary>
        /// 共通通知基板サーバ
        /// </summary>
        public string commonSvName { get; set; }


        #endregion

        #region 定数

        /// <summary>
        /// 表示文言がない場合の表示文字
        /// </summary>
        private const string NoValueWord = "－";
 
	    #endregion

        #region 公開関数

        /// <summary>
        /// 画面表示用の文字列を取得
        /// </summary>
        /// <param name="target">評価対象文字</param>
        /// <returns>画面表示用文字</returns>
        public string GetDisplayValue(string target) {

            if (string.IsNullOrWhiteSpace(target))
            {
                return NoValueWord;
            }
        
            return target;
        }

        /// <summary>
        /// DateTime型を画面表示用に「mm/dd」形式に変換します。
        /// </summary>
        /// <param name="target">変換対象のDateTime</param>
        /// <returns>返還後のDateTime</returns>
        public string GetDisplayValueOfDay(DateTime target)
        {
            if (target == null)
            {
                return string.Empty;
            }
            return target.ToString("MM/dd");
        }

        /// <summary>
        /// DateTime型を画面表示用に「hh:mm」形式に変換します。
        /// </summary>
        /// <param name="target">変換対象のDateTime</param>
        /// <returns>返還後のDateTime</returns>
        public string GetDisplayValueOfTime(DateTime target) 
        { 
            if(target == null){
                    return string.Empty;
            }
            return target.ToString("HH:mm");
        }

        /// <summary>
        /// DateTime型を画面表示用に「mm/dd hh:mm」形式に変換します。
        /// </summary>
        /// <param name="target">変換対象のDateTime</param>
        /// <returns>返還後の文字列(mm/dd hh:mm)</returns>
        public string GetDisplayValueOfDateTime(DateTime? target)
        {
            if (target == null)
            {
                return string.Empty;
            }

            // 本日の場合
            if (target.Value.ToString("yyyyMMdd") == DateTime.Now.ToString("yyyyMMdd"))
            {
                return target.Value.ToString("HH:mm");
            }
            else
            {
                return target.Value.ToString("MM/dd HH:mm");
            }
        }

        /// <summary>
        /// DateTime型を画面表示用に「yyyy/MM/dd HH:mm:ss」形式に変換します。
        /// </summary>
        /// <param name="target">変換対象のDateTime</param>
        /// <returns>返還後の文字列(mm/dd hh:mm)</returns>
        public string GetDisplayValueOfDateTimeYMD(DateTime? target)
        {
            if (target == null)
            {
                return string.Empty;
            }
            return target.Value.ToString("yyyy/MM/dd HH:mm:ss");
        }

        /// <summary>
        /// 登録ＮＯ整理番号を画面表示用に0埋め形式に変換します。
        /// </summary>
        /// <param name="target">登録ＮＯ整理番号</param>
        /// <returns>返還後の登録ＮＯ整理番号</returns>
        public string GetDisplayValueOfSeiriNo(string target)
        {
            if (string.IsNullOrWhiteSpace(target))
            {
                return string.Empty;
            }
            return target.PadLeft(4, '0');
        }

        /// <summary>
        /// 担当SC情報を画面表示用に加工変換します。
        /// </summary>
        /// <param name="tanscmei">担当SC名称</param>
        /// <param name="tanscpmei">担当SC名称(ペア)</param>
        /// <returns>返還後のDateTime</returns>
        public string GetDisplayValueOfScName(string tanscmei, string tanscpmei)
        {
            if (string.IsNullOrWhiteSpace(tanscmei) && string.IsNullOrWhiteSpace(tanscpmei))
            {
                return NoValueWord;
            }
            else if (!string.IsNullOrWhiteSpace(tanscmei) && string.IsNullOrWhiteSpace(tanscpmei))
            {
                return GetStaffNameOfSei(tanscmei);
            }
            else
            {
                return GetStaffNameOfSei(tanscmei) + "(" + GetStaffNameOfSei(tanscpmei) + ")";
            }
        }

        /// <summary>
        /// 画面表示用に顧客氏名を成形します。
        /// </summary>
        /// <param name="sei">姓</param>
        /// <param name="mei">名</param>
        /// <returns>表示用の顧客氏名</returns>
        public string GetKokyakuMei(string sei, string mei)
        {
            if (string.IsNullOrWhiteSpace(sei) && string.IsNullOrWhiteSpace(mei))
            {
                return string.Empty;
            }

            return sei + " " + mei;
        }

        /// <summary>
        /// スタッフ名を画面表示用に加工する。
        /// </summary>
        /// <param name="tanscmei">変換対象のスタッフ</param>
        /// <returns>表示用のスタッフ名</returns>
        public string GetStaffNameOfSei(string tanscmei)
        {
            if (string.IsNullOrWhiteSpace(tanscmei)) 
            {
                return string.Empty;
            }

            string rep = tanscmei.Replace('　', ' ');
            string[] name = rep.Split(' ');

            if (name.Length == 0)
            {
                return string.Empty;
            }

            return name[0];
        }

        /// <summary>
        /// ご用命事項を画面表示用に加工する。
        /// </summary>
        /// <param name="tanscmei">変換対象のスタッフ</param>
        /// <returns>表示用のスタッフ名</returns>
        public string GetGoyoumei(string goyoumei)
        {
            if (string.IsNullOrWhiteSpace(goyoumei))
            {
                return string.Empty;
            }

            string ret = goyoumei.Replace(',', '/');
            return System.Web.HttpUtility.HtmlDecode(ret);
        }
        #endregion

    }
}

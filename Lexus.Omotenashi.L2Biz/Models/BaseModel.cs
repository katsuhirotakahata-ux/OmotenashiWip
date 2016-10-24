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

        #endregion

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface ISC9L09803Service
    {
        /// <summary>
        /// スタッフ行動マスタを取得する(表示用)
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>表示スタッフ行動マスタリスト</returns>
        L09803_ActionData GetActionMaserDisp(CommonParameter cp);

        /// <summary>
        /// 削除対象の行動を行っているスタッフに対して「出勤」を設定する
        /// </summary>
        /// <param name="JsonDelActionList">マスタに登録するスタッフ行動リスト</param>
        /// <returns>表示スタッフ行動マスタリスト</returns>
        int CancelScStaffAction(CommonParameter cp, string JsonDelActionList);
        
        /// <summary>
        /// スタッフ行動マスタへ登録する
        /// </summary>
        /// <param name="JsonDrinkList">マスタに登録するスタッフ行動リスト</param>
        /// <returns>表示スタッフ行動マスタリスト</returns>
        int RegistActionMaster(CommonParameter cp, string JsonActionList);
    
        /// <summary>
        /// 入力文字列チェック
        /// </summary>
        /// <param name="actionName">スタッフ行動名</param>
        /// <returns>0:OK 11:文字数NG 12:不正文字</returns>
        int CheckinputActionName(string actionName);
    }
}

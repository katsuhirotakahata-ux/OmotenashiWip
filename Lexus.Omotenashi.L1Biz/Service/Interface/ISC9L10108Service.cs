using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L1Biz.Models;

namespace Lexus.Omotenashi.L1Biz.Service.Interface
{
    /// <summary>
    /// SC9L10108 来店グラフ画面のサービスインタフェースクラス
    /// </summary>
    public interface ISC9L10108Service
    {
        /// <summary>
        /// グラフのラベル情報を取得
        /// </summary>
        /// <returns></returns>
        /// <param name="model">モデル</param>
        void SetGraphLabelData(SC9L10108Model model);

        /// <summary>
        /// 来店予定情報を取得
        /// </summary>
        /// <param name="model">モデル</param>
        /// <param name="displayDate">取得対象日</param>
        /// <param name="displayTime">取得対象時間</param>
        void GetPlanData(SC9L10108Model model, string cdKaisya, string cdTenpo, string displayDate, string displayTime);

        /// <summary>
        /// 来店実績情報を取得
        /// </summary>
        /// <param name="model">モデル</param>
        /// <param name="stDate">取得対象開始日時</param>
        /// <param name="edDate">取得対象終了日時</param>
        void GetActualData(SC9L10108Model model, string cdKaisya, string cdTenpo, DateTime stDate, DateTime edDate);
    }
}

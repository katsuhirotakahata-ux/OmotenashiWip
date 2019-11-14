using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Models.SC9L09814;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    /// <summary>
    /// 洗車マスタメンテ
    /// </summary>
    public interface ISC9L09814Service
    {
        /// <summary>
        /// タブマスタの情報取得
        /// </summary>
        /// <param name="cp"></param>
        /// <returns></returns>
        IList<TabItem> GetTabMaster(CommonParameter cp);

        /// <summary>
        /// エリアマスタの情報取得
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="cdFloor"></param>
        /// <param name="cdLayout"></param>
        /// <returns></returns>
        SC9L09814Model GetDispLayoutData(CommonParameter cp, string cdFloor, string cdLayout);

        /// <summary>
        /// エリアテーブルとフロアレイアウトデータ登録
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="cdFloor"></param>
        /// <param name="cdLayout"></param>
        /// <returns></returns>
        bool SetLayoutData(CommonParameter cp, string cdFloor, string cdLayout, List<DispArea> regModel);

    }
}

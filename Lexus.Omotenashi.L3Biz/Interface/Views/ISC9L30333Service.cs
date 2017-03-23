using System.Collections.Generic;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Models.SC9L30333;
using Lexus.Omotenashi.L3Biz.Service;
using Lexus.Omotenashi.L3Biz.Service.Interface;

namespace Lexus.Omotenashi.L3Biz.Interface.Views
{
    /// <summary>
    /// お客様行先管理画面(フロア管理タブ)
    /// </summary>
    public interface ISC9L30333Service
    {
        SC9L30336Model GetTabMaster(CommonKey ck);

        /// <summary>
        /// レイアウト取得
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="floor"></param>
        /// <param name="layoutId"></param>
        /// <returns></returns>
        Layout GetLayout(CommonKey ck, string floor, string layoutId);

        /// <summary>
        /// レイアウトID取得
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="syainCd"></param>
        /// <returns></returns>
        string GetLayoutId(CommonKey ck, string syainCd);

        /// <summary>
        /// 退店登録
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="ro"></param>
        /// <returns></returns>
        int RegistOutside(CommonKey ck, RegistOutside ro);

        /// <summary>
        /// 移動ボタン取得
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="floor"></param>
        /// <returns></returns>
        IEnumerable<Button> GetButtons(CommonKey ck, string floor);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="layoutId"></param>
        /// <returns></returns>
        IEnumerable<Lexus.Omotenashi.L3Biz.Models.SC9L30333.Area> GetAllAreaData(CommonKey ck, string layoutId);
    }
}

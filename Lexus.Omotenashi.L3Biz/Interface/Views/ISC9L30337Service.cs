using System;
using System.Collections.Generic;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service;

namespace Lexus.Omotenashi.L3Biz.Service.Interface
{
    /// <summary>
    /// お客様チップ
    /// </summary>
    public interface ISC9L30337Service
    {
        /// <summary>
        /// 店内全てのお客様情報を取得
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        List<SC9L30337Model> GetAllCstmrInfo(CommonParameter cp, string order = null);

        /// <summary>
        /// 各フロアのお客様情報を取得
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="cdTFloor"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        List<SC9L30337Model> GetTFloorCstmrInfo(CommonParameter cp, string cdTFloor, string order = null);

        /// <summary>
        /// 各エリアのお客様情報を取得
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="cdTArea"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        List<SC9L30337Model> GetTAreaCstmrInfo(CommonParameter cp, string cdTArea, string order = null);

        /// <summary>
        /// 各エリアテーブルのお客様情報を取得
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="cdTArea"></param>
        /// <param name="NoTable"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        List<SC9L30337Model> GetTAreaTableCstmrInfo(CommonParameter cp, string cdTArea, string NoTable, string order = null);

        /// <summary>
        /// 各来店通知IDのお客様情報を取得
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="rttId"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        List<SC9L30337Model> GetRttCstmrInfo(CommonParameter cp, decimal rttId, string order = null);

        /// <summary>
        /// 各お客様チップのお客様情報を取得
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        SC9L30337Model GetChipCstmrInfo(CommonParameter cp, decimal rttId, decimal chipNo, string order = null);

        /// <summary>
        /// 同伴者のリストを取得
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        List<SC9L30337Companion> GetCompanions(CommonParameter cp, decimal rttId);
    }
}

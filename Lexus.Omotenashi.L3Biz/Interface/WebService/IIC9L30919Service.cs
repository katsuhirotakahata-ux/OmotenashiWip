﻿using System;
using System.Collections.Generic;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L0Biz.Models.VehicleWash;

namespace Lexus.Omotenashi.L3Biz.Service.Interface
{
    public interface IIC9L30919Service
    {
        /// <summary>
        /// 洗車枠時間取得
        /// </summary>
        /// <param name="KaisyaCode"></param>
        /// <param name="TenpoCode"></param>
        /// <returns></returns>
        int GetWashHourSpec(string KaisyaCode, string TenpoCode);

        /// <summary>
        /// 時間枠ごとの洗車対象の取得
        /// </summary>
        /// <param name="KaisyaCode"></param>
        /// <param name="TenpoCode"></param>
        /// <param name="washTime"></param>
        /// <returns></returns>
        WashWaitList GetVechileWashInfoList(string KaisyaCode, string TenpoCode, int washTime);

        /// <summary>
        /// 投入車予定時間リストの取得
        /// </summary>
        /// <param name="KaisyaCode"></param>
        /// <param name="TenpoCode"></param>
        /// <param name="washWaitList"></param>
        /// <returns></returns>
        List<IC9L30919WashInfoData> GetWashWaitDataList(string KaisyaCode, string TenpoCode, WashWaitList washWaitList);


        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="retCode">終了コード</param>
        /// <param name="msg">メッセージ</param>
        /// <param name="washWaitDataList">洗車情報リスト</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        IC9L30919ResponseXmlData CreateResponseXml(string retCode, string msg, List<IC9L30919WashInfoData> washWaitDataList, DateTime rcvDate);


        /// <summary>
        /// プロパティに読み込んだ要求XML設定値をチェックする
        /// </summary>
        /// <param name="xmlData">Xmlデータ</param>
        /// <returns>無し</returns>
        /// <exception cref="AppException">XML項目がチェックに違反した場合に送出する。</exception>
        void CheckXmlData(IC9L30919RequestXmlData xmlData);

    }
}

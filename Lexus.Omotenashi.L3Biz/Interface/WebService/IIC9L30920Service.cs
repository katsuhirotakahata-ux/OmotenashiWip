﻿using System;
using System.Collections.Generic;
using Lexus.Omotenashi.L3Biz.Models;

namespace Lexus.Omotenashi.L3Biz.Service.Interface
{
    public interface IIC9L30920Service
    {
        /// <summary>
        /// 要求XMLをチェックする
        /// </summary>
        /// <param name="xmlData">Xmlデータ</param>
        /// <returns>無し</returns>
        /// <exception cref="AppException">XML項目がチェックに違反した場合に送出する。</exception>
        void CheckXmlData(IC9L30920RequestXmlData xmlData);

        /// <summary>
        /// 洗車予約の有効無効を切り替える
        /// </summary>
        /// <param name="xmlData">Xmlデータ</param>
        /// <returns>無し</returns>
        /// <exception cref="AppException">XML項目がチェックに違反した場合に送出する。</exception>
        void DisableCarWash(IC9L30920RequestXmlData xmlData);

        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="retCode">終了コード</param>
        /// <param name="msg">メッセージ</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        IC9L30920ResponseXmlData CreateResponseXml(string retCode, string msg, DateTime rcvDate);
    }
}

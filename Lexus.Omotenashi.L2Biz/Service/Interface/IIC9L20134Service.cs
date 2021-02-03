using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Models.VehicleWash;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.L2DbAccess.DTO;

namespace Lexus.Omotenashi.L2Biz.Service.Interface
{
    /// <summary>
    /// IC9L20134_お出迎え回答受信IFのインターフェイス
    /// </summary>
    public interface IIC9L20134Service
    {
        /// <summary>
        /// お出迎え対応スタッフ情報を更新する
        /// </summary>
        /// <param name="xmlData">入力XMLデータ</param>
        /// <returns></returns>
        string UpdateWelcomeStaffInfo(IC9L20134RequestXmlData xmlData);

        /// <summary>
        /// お出迎え対応スタッフ情報を更新する
        /// </summary>
        /// <param name="notifyVisitId">来店通知ID</param>
        /// <returns></returns>
        string UpdateWelcomeStaffInfo(string notifyVisitId);

        /// <summary>
        /// 来店通知情報を取得する
        /// </summary>
        /// <param name="notifyVisitId">来店通知ID</param>
        /// <param name="haitaFlg">排他フラグ</param>
        /// <returns>来店通知情報</returns>
        TVW240VDTO GetNotifyVisitInfo(string notifyVisitId, ref bool haitaFlg);
        
        /// <summary>
        /// 応対中かどうか判定する
        /// </summary>
        /// <param name="welcomeStaffCode">お出迎えスタッフコード</param>
        /// <returns>応対中かどうか</returns>
        bool IsWelcoming(string welcomeStaffCode);

        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="retCode">終了コード</param>
        /// <param name="msg">メッセージ</param>
        /// <param name="tmSagyoed">作業終了時間</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        IC9L20134ResponseXmlData CreateResponseXml(string retCode, string msg, string tmSagyoed, DateTime rcvDate);

        /// <summary>
        /// 来店通知テーブルの無料洗車予約情報を更新する
        /// </summary>
        /// <param name="notifyVisitId">来店通知ID</param>
        /// <param name="waitInfo">洗車情報</param>
        /// <param name="isCancel">キャンセルか否か</param>
        /// <returns></returns>
        void UpdateCarWashInfo(decimal notifyVisitId, WashWaitInfo waitInfo, bool isCancel);
    }
}

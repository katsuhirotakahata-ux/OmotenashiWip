using Lexus.Omotenashi.L0DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface IGeneralNotificationRepository
    {
        //おもてなし-979 p.sandymyat 2019/01/07 upd start
        List<NotificationDestinationDTO> GetNotificationDestination(string kaisyaCd, string tenpoCd, string tutiCd, string subKbn);
        //おもてなし-979 p.sandymyat 2019/01/07 upd end

        /// <summary>
        /// エリア名を取得します。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="areaCd">エリアコード</param>
        /// <returns>エリア名</returns>
        string GetBoothName(string kaisyaCd, string tenpoCd, string areaCd);

        /// <summary>
        /// 顧客情報取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cdNotifyVisit">来店通知ID</param>
        /// <param name="customerId">顧客ID</param>
        /// <returns>顧客情報</returns>
        CustomerInfoDTO GetCustomerInfo(string kaisyaCd, string tenpoCd, string cdNotifyVisit, string customerId);

        /// <summary>
        /// 顧客情報を取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cdNotifyVisit">来店通知ID</param>
        /// <param name="customerId">顧客ID</param>
        /// <returns>顧客情報</returns>
        CustomerInfoDTO GetCustomerInfoMeigi(string kaisyaCd, string tenpoCd, string cdNotifyVisit, string customerId);

        /// <summary>
        /// 呈茶実績情報を取得する
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cdNotifyVisit">来店通知ID</param>
        /// <param name="customerId">顧客ID</param>
        /// <returns>呈茶実績情報</returns>
        List<DrinkInfoDataDTO> GetDrinkInfo(string kaisyaCd, string tenpoCd, string cdNotifyVisit, decimal customerId);

        /// <summary>
        /// 来店通知IDより来店者リストを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rttId">来店通知ID</param>
        /// <returns></returns>
        List<CustomerVisitorDTO> GetTeicyaCustomer(string kaisyaCd, string tenpoCd, string rttId);

        /// <summary>
        /// APNsプッシュでのお出迎え通知の対象ユーザー情報
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="notificationTantoCode">担当コード</param>
        /// <param name="notificationCameraCode">通知カメラコード</param>
        /// <returns>結果</returns>
        List<PushAPNsUserDTO> GetPushAPNsWelcomeInsertTargetUserList(string kaisyaCd, string tenpoCd, string notificationTantoCode, string notificationCameraCode);

        /// <summary>
        /// APNsプッシュでのお見送り通知の対象ユーザー情報
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>結果</returns>
        List<PushAPNsUserDTO> GetPushAPNsSendOffInsertTargetUserList(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// APNsプッシュでの店内移動通知の対象ユーザー情報
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="notificationAreaCode">通知エリアコード</param>
        /// <returns>結果</returns>
        List<PushAPNsUserDTO> GetPushAPNsCustomerUpdateTargetUserList(string kaisyaCd, string tenpoCd, string notificationAreaCode);

        /// <summary>
        /// APNsプッシュでの作業通知の対象ユーザー情報
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="notificationNoticeCode">通知作業通知コード</param>
        /// <param name="notificationAreaCode">通知エリアコード</param>
        /// <param name="notificationVisitPurposeType">通知来店目的タイプ</param>
        /// <returns>結果</returns>
        List<PushAPNsUserDTO> GetPushAPNsWorkInsertTargetUserList(string kaisyaCd, string tenpoCd, string notificationNoticeCode, string notificationAreaCode, NotificationVisitPurposeTypes notificationVisitPurposeType);

        /// <summary>
        /// APNsプッシュでの作業完了前通知の対象ユーザー情報
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="notificationTantoCode">通知担当コード</param>
        /// <returns>結果</returns>
        List<PushAPNsUserDTO> GetPushAPNsBeforeCompleteNotifyTargetUserList(string kaisyaCd, string tenpoCd, string notificationTantoCode);

        /// <summary>
        /// お出迎え用の顧客情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="cdStaff">担当SCコード</param>
        /// <returns>顧客情報</returns>
        IncomeWelcomeCustomerInfoDTO GetIncomeWelcomeCustomerInfo(string kaisyaCd, string tenpoCd, string cdRtt, string cdStaff);

        /// <summary>
        /// お出迎え以外の顧客情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>顧客情報</returns>
        IncomeNotWelcomeCustomerInfoDTO GetIncomeNotWelcomeCustomerInfo(string kaisyaCd, string tenpoCd, string cdRtt);

        /// <summary>
        /// インカム通知情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tutiCd">インカム通知コード</param>
        /// <param name="ltcFlg">LTCフラグ</param>
        /// <returns>インカム通知</returns>
        IncomeMasterDTO GetIncomeMaster(string kaisyaCd, string tenpoCd, string tutiCd, string ltcFlg);

        /// <summary>
        /// ユーザー情報を取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdRtt"></param>
        /// <returns></returns>
        ApnsCustomerInfoDTO GetCustomerInfo(string cdKaisya, string cdTenpo, string cdRtt);

        /// <summary>
        /// 来店通知IDを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="customerId">顧客ID</param>
        /// <returns></returns>
        string GetCdRtt(string kaisyaCd, string tenpoCd, string customerId);

        /// <summary>
        /// テーブル名を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="areaId">エリアID</param>
        /// <param name="tableId">テーブルID</param>
        /// <returns></returns>
        CdTableDTO GetCdTable(string kaisyaCd, string tenpoCd, string areaId, string tableId);

        /// <summary>
        /// 来店目的カナを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="mjMiraiyotei">未来来店予定目的</param>
        /// <returns></returns>
        string GetKnMokutekiByName(string kaisyaCd, string tenpoCd, List<string> mjMiraiyotei);

        /// <summary>
        /// 来店目的カナを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cdMokteki">受付時来店目的コード全部</param>
        /// <returns></returns>
        string GetKnMokutekiByCode(string kaisyaCd, string tenpoCd, List<string> cdMokteki);
    }
}

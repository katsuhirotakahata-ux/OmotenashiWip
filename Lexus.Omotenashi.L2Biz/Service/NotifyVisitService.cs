using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.L2Biz.Service.Interface;
using Lexus.Omotenashi.L2DbAccess;
using Lexus.Omotenashi.L2DbAccess.DTO;
using Lexus.Omotenashi.L2DbAccess.L2DataSetTableAdapters;

namespace Lexus.Omotenashi.L2Biz.Service
{
    /// <summary>
    /// 来店通知サービス
    /// </summary>
    public class NotifyVisitService : BaseService<L2ServiceContext, L2DbAccessContext>, INotifyVisitService
    {
        #region コンストラクタ
        
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public NotifyVisitService(L2ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        #endregion

        #region 非公開定数

        /// <summary>
        /// 終了コード：正常
        /// </summary>
        private const string ResultCodeSuccess = "0";

        /// <summary>
        /// 終了コード：データ更新エラー(来店通知)
        /// </summary>
        private const string ResultCodeNotificationDbUpdate = "9001";

        /// <summary>
        /// 終了コード：データ更新エラー(来店通知_車両)
        /// </summary>
        private const string ResultCodeVehicleInfoDbUpdate = "9002";

        /// <summary>
        /// 終了コード：データ更新エラー(来店通知_顧客)
        /// </summary>
        private const string ResultCodeCustomerInfoDbUpdate = "9003";

        /// <summary>
        /// 終了コード：データ更新エラー(来店通知_予定)
        /// </summary>
        private const string ResultCodePlanInfoDbUpdate = "9004";

        /// <summary>
        /// 終了コード：データ更新エラー(来店通知_eケア)
        /// </summary>
        private const string ResultCodeEcareInfosDbUpdate = "9005";

        #endregion

        #region 公開関数

        /// <summary>
        /// 来店通知関連処理用のインターフェース
        /// </summary>
        /// <param name="info">来店通知情報データクラス</param>
        /// <returns>終了コード</returns>
        public string Notify(NotifyVisitInfo info)
        {
            // 入力チェック
            if (!InputCheck(info))
            {
                return ResultCodeNotificationDbUpdate;
            }

            string retResultCode = string.Empty;

            // 来店情報の登録
            retResultCode = RegistNotifyVisitinfo(info);




            return retResultCode;
        }


        #endregion

        #region 非公開関数

        /// <summary>
        /// 入力項目のチェック処理
        /// </summary>
        /// <param name="info">来店通知情報データクラス</param>
        /// <returns>チェック結果 True:正常 False:入力エラー</returns>
        private bool InputCheck(NotifyVisitInfo info)
        {
            // 来店通知テーブル
            if (info == null || info.Notification == null)
            {
                return false;
            }

            // 上記以外は任意項目の為、チェックしない。
            return true;
        }

        /// <summary>
        /// 来店情報の登録処理
        /// </summary>
        /// <param name="info">来店通知情報データクラス</param>
        /// <returns>終了コード</returns>
        private string RegistNotifyVisitinfo(NotifyVisitInfo info)
        {

            TVWP210MTableAdapter ap = new TVWP210MTableAdapter();



            return ResultCodeSuccess;
        }




        #endregion
    }
}

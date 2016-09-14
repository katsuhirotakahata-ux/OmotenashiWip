using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L2Biz.DTO;
using Lexus.Omotenashi.L2Biz.Service.Interface;
using Lexus.Omotenashi.L2DbAccess;
using System;
using System.Data;

namespace Lexus.Omotenashi.L2Biz.Service
{
    /// <summary>
    /// C9L20101_ナンバー通知API
    /// </summary>
    class IC9L20101Service : BaseService<L2ServiceContext, L2DbAccessContext>, IIC9L20101Service
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public IC9L20101Service(L2ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion
        #region 公開関数
        /// <summary>
        /// 受信ナンバーを来店通知_非通知車両と照合する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">登録NO陸支名称</param>
        /// <param name="noSyasyuKb">登録NO車種区分</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <returns>来店通知_非通知車両情報</returns>
        public TVWL208TDTO GetNonNotificationVehicleInfo(string kaisyaCd, string tenpoCd, string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo)
        {
            // 来店通知_非通知車両情報を取得
            DataTable dt = this.DbContext.C9L20101Repository.GetNonNotificationVehicle(kaisyaCd, tenpoCd, rikusimKj, noSyasyuKb, noGyotaiCd, noSeiriNo);

            if (dt.Rows.Count < 1)
            {
                return null;
            }

            TVWL208TDTO result = new TVWL208TDTO();
            CommonUtil.SetDTOValueFromDataTable(result, dt);

            return result;
        }

        /// <summary>
        /// 来店通知情報の登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tohoFg">徒歩来店フラグ</param>
        /// <param name="kentiDt">検知日時</param>
        /// <param name="uketsikeDt">受付日時</param>
        /// <param name="rikusimKj">登録ＮＯ陸支名称</param>
        /// <param name="noSyasyuKb">登録ＮＯ車種区分</param>
        /// <param name="noGyotaiCd">登録ＮＯ業態コード</param>
        /// <param name="noSeiriNo">登録ＮＯ整理番号</param>
        /// <param name="gKameraCd">ゲートカメラコード</param>
        /// <param name="syasyuKb">車種区分</param>
        /// <param name="rttKb">通知区分</param>
        /// <param name="ukestCd">受付ステータス</param>
        /// <param name="ukesyaCd">受付ユーザーID</param>
        /// <param name="sksisyaCd">データ作成ユーザーID</param>
        /// <param name="ksnsyaCd">データ更新ユーザーID</param>
        /// <param name="sksikinoCd">データ作成アプリID</param>
        /// <param name="ksnkinoCd">データ更新アプリID</param>
        /// <returns>処理結果</returns>
        public int CreateNonNotificationVehicleInfo(string kaisyaCd, string tenpoCd, string tohoFg, 
            DateTime kentiDt, DateTime uketsikeDt, string rikusimKj, string noSyasyuKb, string noGyotaiCd, 
            string noSeiriNo, string gKameraCd, string syasyuKb, string rttKb, string ukestCd, string ukesyaCd, 
            string sksisyaCd, string ksnsyaCd, string sksikinoCd, string ksnkinoCd)
        {
            // 非通知車両IDを取得
            decimal rttCd = this.DbContext.C9L20101Repository.GetRttCd();

            // 非通知車両情報の登録
            int result = this.DbContext.C9L20101Repository.GetNonNotificationVehicle(rttCd, kaisyaCd, tenpoCd, 
                tohoFg, kentiDt, uketsikeDt, rikusimKj, noSyasyuKb, noGyotaiCd, noSeiriNo, gKameraCd, syasyuKb, 
                rttKb, ukestCd, ukesyaCd, sksisyaCd, ksnsyaCd, sksikinoCd, ksnkinoCd);
            
            return result;
        }
        #endregion
    }
}

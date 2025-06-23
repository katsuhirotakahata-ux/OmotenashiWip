using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.L2Biz.Service.Interface;
using Lexus.Omotenashi.L2DbAccess;
using Lexus.Omotenashi.L2DbAccess.DTO;

namespace Lexus.Omotenashi.L2Biz.Service
{
    /// <summary>
    /// SC9L20125_非通知設定管理画面サービス
    /// </summary>
    public class SC9L20125Service : BaseService<L2ServiceContext, L2DbAccessContext>, ISC9L20125Service
    {
        #region コンストラクタ
        
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public SC9L20125Service(L2ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        #endregion

        #region 公開関数

        /// <summary>
        /// 初期表示用の画面表示情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        public SC9L20125Model GetInitData(string kaisyaCd, string tenpoCd) 
        {
            SC9L20125Model model = new SC9L20125Model();

            // 非通知種別リスト取得
            model.NonNotifyTypeList = GetNonNotifyTypeList(kaisyaCd, tenpoCd);

            // 非通知車両リスト取得
            model.NonNotifyVclList = GetNonNotifyVclList(kaisyaCd, tenpoCd, string.Empty, string.Empty, string.Empty);

            return model;
        }

        /// <summary>
        /// 検索時の画面表示情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        public SC9L20125Model GetSearchData(string kaisyaCd, string tenpoCd, string nonNotifyType, string memo, string regNumber)
        {
            SC9L20125Model model = new SC9L20125Model();

            // 非通知車両リスト取得
            model.NonNotifyVclList = GetNonNotifyVclList(kaisyaCd, tenpoCd, nonNotifyType, memo, regNumber);

            return model;
        }

        /// <summary>
        /// 非通知車両情報を削除
        /// </summary>
        /// <param name="htsyaryoCd">非通知車両ID</param>
        /// <returns>処理結果</returns>
        public int DeleteNonNotifyVcl(decimal htsyaryoCd)
        {
            return this.DbContext.SC9L20125Repository.DeleteNonNotifyInfo(htsyaryoCd);
        }

        /// <summary>
        /// 非通知車両情報から来店通知情報を取得
        /// </summary>
        /// <param name="htsyaryoCd">非通知車両ID</param>
        /// <returns>処理結果</returns>
        public SC9L20125VisitInfoModel GetRaitenTuti(decimal htsyaryoCd)
        {
            // 来店通知情報取得
            DataTable dt = this.DbContext.SC9L20125Repository.GetRaitenTuti(htsyaryoCd);

            if (dt.Rows.Count < 1)
            {
                return null;
            }


            SC9L20125VisitInfoModel model = new SC9L20125VisitInfoModel();
            CommonUtil.SetDTOValueFromDataTable(model, dt);

            return model;
        }

        /// <summary>
        /// 来店通知情報を更新する
        /// </summary>
        /// <param name="raintenTutiId">来店通知ID</param>
        /// <param name="UketukeStatus">受付ｽﾃｰﾀｽ</param>
        /// <returns>処理結果</returns>
        public int UpdateRaitenTuti(decimal raintenTutiId, string uketukeStatus)
        {
            return this.DbContext.SC9L20125Repository.UpdateRaitenTuti(raintenTutiId, uketukeStatus);
        }

        /// <summary>
        /// Push通知処理を実施します。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="raitenInfo">来店通知情報</param>
        public void ExecutPush(string kaisyaCd, string tenpoCd, SC9L20125VisitInfoModel raitenInfo)
        {
            L0ServiceContext l0SvcCnt = new L0ServiceContext(this.ProgramId, this.ServiceContext.HanbaitenCd);

            // 来店通知情報が存在する場合
            if (raitenInfo != null)
            {
                // SC9L20115 来店表示(管理モニター)へのPush通知
                SendPushToSC9L20115(l0SvcCnt, kaisyaCd, tenpoCd, "2260", raitenInfo.CdGcamera);

                // SC9L30302 お客様行先管理へのPush通知
                SendPushToSC9L30302(l0SvcCnt, kaisyaCd, tenpoCd, "4220", raitenInfo.CdRtt);
                //Watchへの通知：4260を送信します
                l0SvcCnt.SendNotifyUpdateCustomerInfoService.SendNotifyDeleteCustomerInfo(kaisyaCd, tenpoCd, raitenInfo.CdRtt);
            }

            // SC9L20125 非通知管理設定へのPush通知
            l0SvcCnt.GeneralPurposeNotification.Notify(kaisyaCd, tenpoCd, "2310", null);
        }

        #endregion

        #region 非公開関数

        /// <summary>
        /// 非通知種別情報リストを取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>非通知種別情報リスト</returns>
        private List<NonNotifyTypeData> GetNonNotifyTypeList(string kaisyaCd, string tenpoCd)
        {
            // 非通知種別情報を取得
            DataTable dt = this.DbContext.SC9L20125Repository.GetNonNotificationTypeInfo(kaisyaCd, tenpoCd);

            if (dt.Rows.Count < 1)
            {
                return null;
            }

            List<NonNotifyTypeData> list = new List<NonNotifyTypeData>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);

            return list;
        }

        /// <summary>
        /// 非通知車両情報リストを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="nonNotifyType">非通知種別</param>
        /// <param name="memo">メモ</param>
        /// <param name="regNumber">登録No</param>
        /// <returns>非通知車両情報リスト</returns>
        private List<SC9L20125ChipData> GetNonNotifyVclList(string kaisyaCd, string tenpoCd, string nonNotifyType, string memo, string regNumber)
        {
            // 非通知車両情報を取得
            DataTable dt = this.DbContext.SC9L20125Repository.GetNonNotifyVclList(kaisyaCd, tenpoCd, nonNotifyType, memo, regNumber);

            List<SC9L20125ChipData> list = new List<SC9L20125ChipData>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);

            return list;
        }

        /// <summary>
        /// 共通通知処理
        /// </summary>
        /// <param name="svcCon">L0ServiceContext</param>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tutiId">通知ID</param>
        private void SendPushCommon(L0ServiceContext svcCon, string kaisyaCd, string tenpoCd, string tutiId, Dictionary<string, string> param)
        {
            // Push通知
            svcCon.GeneralPurposeNotification.Notify(kaisyaCd, tenpoCd, tutiId, param);
        }

        /// <summary>
        /// SC9L20115 来店表示(管理モニター)への通知処理
        /// </summary>
        /// <param name="svcCon">L0ServiceContext</param>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tutiId">通知ID</param>
        /// <param name="cameraCode">ゲートカメラコード</param>
        private void SendPushToSC9L20115(L0ServiceContext svcCon, string kaisyaCd, string tenpoCd, string tutiId, string cameraCode)
        {
            // パラメータ作成
            Dictionary<string, string> param = new Dictionary<string, string>();

            // ゲートカメラコード
            param.Add("CAMERACODE", cameraCode);

            // Push通知
            SendPushCommon(svcCon, kaisyaCd, tenpoCd, tutiId, param);
        }

        /// <summary>
        /// SC9L30302 お客様行先管理への通知処理
        /// </summary>
        /// <param name="svcCon">L0ServiceContext</param>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tutiId">通知ID</param>
        /// <param name="raitenTutiId">来店通知ID</param>
        private void SendPushToSC9L30302(L0ServiceContext svcCon, string kaisyaCd, string tenpoCd, string tutiId, decimal raitenTutiId)
        {
            // パラメータ作成
            Dictionary<string, string> param = new Dictionary<string, string>();

            // 会社コード
            param.Add("kaisyaCd", kaisyaCd);

            // 店舗コード
            param.Add("tenpoCd", tenpoCd);

            // 来店通知ID
            param.Add("rttCd", raitenTutiId.ToString());

            // 削除区分
            param.Add("deleteKb", "0");

            // Push通知
            SendPushCommon(svcCon, kaisyaCd, tenpoCd, tutiId, param);
        }

        /// <summary>
        /// AppleWatchへの通知処理
        /// </summary>
        /// <param name="svcCon">L0ServiceContext</param>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tutiId">通知ID</param>
        /// <param name="raitenTutiId">来店通知ID</param>
        private void SendPushToAppleWatch(L0ServiceContext svcCon, string kaisyaCd, string tenpoCd, string tutiId, decimal raitenTutiId)
        {
            // パラメータ作成
            Dictionary<string, string> param = new Dictionary<string, string>();

            // 来店通知ID
            param.Add("TUTI", raitenTutiId.ToString());

            // Push通知
            SendPushCommon(svcCon, kaisyaCd, tenpoCd, tutiId, param);
        }
        #endregion
    }
}

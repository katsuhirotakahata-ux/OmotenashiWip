using System;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.L2Biz.Service.Interface;
using Lexus.Omotenashi.L2DbAccess;
using Lexus.Omotenashi.L2DbAccess.L2DataSetTableAdapters;
using Lexus.Omotenashi.Common.Util;
using System.Text;
using System.Collections.Generic;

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
            l0ServiceContent = new L0ServiceContext("AC9L20102");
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
        private const string ResultCodeCheckError = "1001";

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

        /// <summary>
        /// 機能ID(管理モニター（受付PC）)
        /// </summary>
        private const string FunctionCodeUkePc = "SC9A20115";

        /// <summary>
        /// 機能ID(受付iPad)
        /// </summary>
        private const string FunctionCodeUkeiPad = "SC9A20104";

        /// <summary>
        /// 機能ID(iPhone（AppleWatch用))
        /// </summary>
        private const string FunctionCodeUkeAppleWatch = "SC9A20127";

        #endregion

        #region プロパティ
        /// <summary>
        /// L0サービスコンテキスト
        /// </summary>
        private L0ServiceContext l0ServiceContent = null;
        #endregion

        #region 公開関数

        /// <summary>
        /// 来店通知関連処理用のインターフェース
        /// 来店通知情報を作成し、各種端末へ来店通知を実施する
        /// </summary>
        /// <param name="info">来店通知情報データクラス</param>
        /// <returns>終了コード</returns>
        public string Notify(NotifyVisitInfo info)
        {
            Log.Info(" 来店通知関連処理用のインターフェース 開始");

            // 1)	入力チェック	
            if (!InputCheck(info))
            {
                return ResultCodeCheckError;
            }

            //終了コード
            string retResultCode = string.Empty;

            //来店通知情報
            var notifyEntity = info.Notification;

            // 2)	来店情報の登録
            retResultCode = RegistNotifyVisitinfo(info);

            //登録に失敗した場合、終了コードを返却して終了する		
            if (retResultCode != ResultCodeSuccess)
            {
                return retResultCode;
            }

            //3)	各種端末に通知	
            //店舗全部端末設定情報を取得
            var deviceInfos = GetAllDeviceInfos(notifyEntity.CdKaisya, notifyEntity.CdTenpo);

            //3-1.	管理モニター（受付PC）へ来店通知する
            //管理モニター（受付PC）端末情報
            var ukePc = deviceInfos.Select("CD_KINOU = '" + FunctionCodeUkePc + "' AND CD_ZYOGAI NOT LIKE '%|" + notifyEntity.CdGkamera + "|%'");
            foreach (var item in ukePc)
            {
                // Push_Ipad(item["CD_TANMATU"].ToString());
                // TODO 通知IDは要設定
                SendPush(item["CD_KAISYA"].ToString(), item["CD_TENPO"].ToString(), "通知ID", item["CD_TANMATU"].ToString());
            }

            //3-2.	受付iPadへ来店通知する
            //受付iPad端末情報
            var ukeiPad = deviceInfos.Select("CD_KINOU = '" + FunctionCodeUkeiPad + "' AND CD_ZYOGAI NOT LIKE '%|" + notifyEntity.CdGkamera + "|%'");
            foreach (var item in ukeiPad)
            {
                Push_Ipad(item["CD_TANMATU"].ToString());
                // TODO 通知IDは要設定
                SendPush(item["CD_KAISYA"].ToString(), item["CD_TENPO"].ToString(), "通知ID", item["CD_TANMATU"].ToString());
            }

            //3-3.	来店通知eMailを送信する									
	        // ＜条件＞顧客情報の担当SCに宛てて送信する
            // TODO 未実装

            //3-4.	iPhone（SC用)へ来店通知する
            //Phone（SC用)端末情報
            //送信先ID	=	引数.担当SCユーザーコード＠{引数.会社コード}{引数.店舗コード}	
            if (info.CustomerInfo != null)
            {
                var iPhoneDevice = info.CustomerInfo.CdTntsc + "@" + notifyEntity.CdKaisya + notifyEntity.CdTenpo;
                // TODO 通知ID、パラメータは要設定
                SendPush(notifyEntity.CdKaisya, notifyEntity.CdTenpo, "通知ID", null, null);
            }

            //3-5.	iPhone（AppleWatch用)へ来店通知する		
            //Phone（SC用)端末情報
            var appleWatch = deviceInfos.Select("CD_KINOU = '" + FunctionCodeUkeAppleWatch + "' AND CD_ZYOGAI NOT LIKE '%|" + notifyEntity.CdGkamera + "|%'");
            foreach (var item in appleWatch)
            {
                // Push_Ipad(item["CD_TANMATU"].ToString());
                // TODO 通知IDは要設定
                SendPush(item["CD_KAISYA"].ToString(), item["CD_TENPO"].ToString(), "通知ID", item["CD_TANMATU"].ToString());
            }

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
            Log.Info(" 来店通知IF 入力項目のチェック処理 開始");
            // 来店通知テーブル
            if (info == null || info.Notification == null)
            {
                return false;
            }

            // 上記以外は任意項目の為、チェックしない。
            Log.Info(" 来店通知IF 入力項目のチェック処理 終了");
            return true;
        }

        /// <summary>
        /// 来店情報の登録処理
        /// </summary>
        /// <param name="info">来店通知情報データクラス</param>
        /// <returns>終了コード</returns>
        private string RegistNotifyVisitinfo(NotifyVisitInfo info)
        {
            Log.Info(" 来店通知IF 来店情報の登録処理 開始");

            var notifyEntity = info.Notification;
            var carEntity = info.VehicleInfo;
            var customerEntity = info.CustomerInfo;
            var reservationEntity = info.PlanInfo;
            var ecareEntity = info.EcareInfos;
            try
            {

                if (DbContext.Connection.State != System.Data.ConnectionState.Open)
                {
                    DbContext.Connection.Open();
                }
            using (var transaction = DbContext.Connection.BeginTransaction())
            {

                //来店通知ID採番
                var seq = this.DbContext.IC9L20101Repository.GetRttCd(transaction);
                //来店通知
                try
                {
                    TVWL201TTableAdapter tvwl201tAp = new TVWL201TTableAdapter();
                    var tvwl201tCnt = tvwl201tAp.Insert(seq,
                                                        notifyEntity.CdKaisya,
                                                        notifyEntity.CdTenpo,
                                                        notifyEntity.FgToho,
                                                        notifyEntity.DtKenti,
                                                        notifyEntity.DtUketsike,
                                                        notifyEntity.KjRikusim,
                                                        notifyEntity.KbNosyasyu,
                                                        notifyEntity.CdNogyotai,
                                                        notifyEntity.NoNoseiri,
                                                        notifyEntity.CdGkamera,
                                                        notifyEntity.KbSyasyu,
                                                        notifyEntity.MjVclpicnm,
                                                        notifyEntity.KbRtt,
                                                        notifyEntity.CdUkest,
                                                        notifyEntity.CdUkesya,
                                                        notifyEntity.DtSakusei,
                                                        notifyEntity.DtKosin,
                                                        notifyEntity.CdSksisya,
                                                        notifyEntity.CdKsnsya,
                                                        notifyEntity.CdSksikino,
                                                        notifyEntity.CdKsnkino);

                    if (tvwl201tCnt == 0)
                    {
                        transaction.Rollback();
                        return ResultCodeNotificationDbUpdate;
                    }
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    return ResultCodeNotificationDbUpdate;
                }

                //来店通知_車両
                //TODO 存在有無確認方法は要確認
                if (carEntity.IdVhc != 0)
                {
                    try
                    {
                        TVWL202TTableAdapter tvwl202tAp = new TVWL202TTableAdapter();
                        var tvwl202tCnt = tvwl202tAp.Insert(seq,
                                                            carEntity.CdKaisya,
                                                            carEntity.CdTenpo,
                                                            carEntity.IdVhc,
                                                            carEntity.MjSyasyu,
                                                            carEntity.CdColor,
                                                            carEntity.MjColor,
                                                            carEntity.DtSakusei,
                                                            carEntity.DtKosin,
                                                            carEntity.CdSksisya,
                                                            carEntity.CdKsnsya,
                                                            carEntity.CdSksikino,
                                                            carEntity.CdKsnkino);
                        if (tvwl202tCnt == 0)
                        {
                            transaction.Rollback();
                            return ResultCodeVehicleInfoDbUpdate;
                        }
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                        return ResultCodeVehicleInfoDbUpdate;
                    }
                }

                //来店通知_顧客
                //TODO 存在有無確認方法は要確認
                if (!string.IsNullOrEmpty(customerEntity.IdCstmr))
                {
                    try
                    {
                        TVWL203TTableAdapter tvwl203tAp = new TVWL203TTableAdapter();
                        var tvwl203tCnt = tvwl203tAp.Insert(seq,
                                                            customerEntity.CdKaisya,
                                                            customerEntity.CdTenpo,
                                                            customerEntity.IdCstmr,
                                                            customerEntity.MjShasin,
                                                            customerEntity.KnMeigime,
                                                            customerEntity.KjMeigime,
                                                            customerEntity.KjTntsc,
                                                            customerEntity.CdSeibetu,
                                                            customerEntity.NuNendai,
                                                            customerEntity.NuDhdansei,
                                                            customerEntity.NuDhjosei,
                                                            customerEntity.NuDhkodomo,
                                                            customerEntity.DtSakusei,
                                                            customerEntity.DtKosin,
                                                            customerEntity.CdSksisya,
                                                            customerEntity.CdKsnsya,
                                                            customerEntity.CdSksikino,
                                                            customerEntity.CdKsnkino,
                                                            customerEntity.CdTntsc,
                                                            customerEntity.CdTntsv,
                                                            customerEntity.KjTntsv,
                                                            customerEntity.MjKonyutenpo);
                        if (tvwl203tCnt == 0)
                        {
                            transaction.Rollback();
                            return ResultCodeCustomerInfoDbUpdate;
                        }
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                        return ResultCodeCustomerInfoDbUpdate;
                    }
                }

                //来店通知_予定
                //TODO 存在有無確認方法は要確認
                if (!string.IsNullOrEmpty(reservationEntity.CdYotei))
                {
                    try
                    {
                        TVWL204TTableAdapter tvwl204tAp = new TVWL204TTableAdapter();
                        var tvwl204tCnt = tvwl204tAp.Insert(seq,
                                                            reservationEntity.CdKaisya,
                                                            reservationEntity.CdTenpo,
                                                            reservationEntity.CdYotei,
                                                            reservationEntity.CdMokuteki,
                                                            reservationEntity.MjMokuteki,
                                                            reservationEntity.DtRtyotei,
                                                            reservationEntity.TmWorkst,
                                                            reservationEntity.TmWorked,
                                                            reservationEntity.TmOut,
                                                            reservationEntity.MjGoyoumei,
                                                            reservationEntity.MjTntmei,
                                                            reservationEntity.MjBasyo,
                                                            reservationEntity.MjMeka,
                                                            reservationEntity.MjKatudo,
                                                            reservationEntity.MjDaisha,
                                                            reservationEntity.MjIti,
                                                            reservationEntity.KbMatiazukari,
                                                            reservationEntity.KbShsvc,
                                                            reservationEntity.MjMemo,
                                                            reservationEntity.MjHikitori,
                                                            reservationEntity.DtSakusei,
                                                            reservationEntity.DtKosin,
                                                            reservationEntity.CdSksisya,
                                                            reservationEntity.CdKsnsya,
                                                            reservationEntity.CdSksikino,
                                                            reservationEntity.CdKsnkino);
                        if (tvwl204tCnt == 0)
                        {
                            transaction.Rollback();
                            return ResultCodePlanInfoDbUpdate;
                        }
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                        return ResultCodePlanInfoDbUpdate;
                    }
                }

                //来店通知_eケア
                //TODO 存在有無確認方法は要確認
                if (ecareEntity != null && ecareEntity.Count != 0)
                {
                    try
                    {
                        TVWL205TTableAdapter tvwl205tAp = new TVWL205TTableAdapter();
                        for (int i = 0; i < ecareEntity.Count; i++)
                        {
                            var item = ecareEntity[i];
                            var tvwl205tCnt = tvwl205tAp.Insert(seq,
                                                                item.CdEcare,
                                                                item.CdKaisya,
                                                                item.CdTenpo,
                                                                item.MjMeisyo,
                                                                item.MjCstren,
                                                                item.DtSakusei,
                                                                item.DtKosin,
                                                                item.CdSksisya,
                                                                item.CdKsnsya,
                                                                item.CdSksikino,
                                                                item.CdKsnkino);
                            if (tvwl205tCnt == 0)
                            {
                                transaction.Rollback();
                                return ResultCodeEcareInfosDbUpdate;
                            }
                        }
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                        return ResultCodeEcareInfosDbUpdate;
                    }
                }
                transaction.Commit();
                }
            }
            catch (Exception) {
                return "9999";
            }
            finally{
                if (DbContext.Connection.State != System.Data.ConnectionState.Closed)
                {
                    DbContext.Connection.Close();
                }
            }
            Log.Info(" 来店通知IF 来店情報の登録処理 終了");
            return ResultCodeSuccess;
        }

        /// <summary>
        /// 全店舗の端末設定情報を取得
        /// </summary>
        /// <param name="CdKaisya">会社コード</param>
        /// <param name="CdTenpo">店舗コード</param>
        /// <returns>端末設定情報</returns>
        private L2DataSet.TVWL212TDataTable GetAllDeviceInfos(string CdKaisya, string CdTenpo)
        {
            Log.Info(" 来店通知IF 端末設定取得 開始");

            TVWL212TTableAdapter ap = new TVWL212TTableAdapter();
            var dt = ap.GetDataByCdKaisyaAndCdTenpo(CdKaisya, CdTenpo);

            Log.Info(" 来店通知IF 端末設定取得 終了");
            return dt;
        }

        /// <summary>
        /// 通知共通（PC、IPAD）
        /// </summary>
        /// <param name="deviceId">端末</param>
        private void Push_Ipad(string deviceId)
        {
            // 結果Xmlストリングビルダ
            StringBuilder sbXml = new StringBuilder();
            sbXml.AppendLine("<CommonCommunication>");
            sbXml.AppendLine("    <Head>");
            sbXml.AppendLine("        <Origin>");
            sbXml.AppendLine(string.Format("            <UserID>{0}</UserID>", ProgramId));
            sbXml.AppendLine("        </Origin>");
            sbXml.AppendLine("        <Destination>");

            // 受け側のユーザID  
            sbXml.AppendLine(string.Format("            <UserID>{0}</UserID>", deviceId));
            sbXml.AppendLine("        </Destination>");
            sbXml.AppendLine("    </Head>");
            sbXml.AppendLine("   <Detail>");
            sbXml.AppendLine("   	<iCROPXML>");
            sbXml.AppendLine("   	</iCROPXML>");
            sbXml.AppendLine("   </Detail>");
            sbXml.AppendLine("</CommonCommunication>");

            // プッシュ送信処理
            PushUtility send = new PushUtility();
            send.SendPush(sbXml.ToString(), 0);
        }

        /// <summary>
        /// プッシュ送信
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tutiCd">通知コード</param>
        /// <param name="deviceId">端末ID</param>
        /// <param name="parameters">パラメータ</param>
        private void SendPush(string kaisyaCd, string tenpoCd, string tutiCd, string deviceId, Dictionary<string, string> parameters = null)
        {
            l0ServiceContent.GeneralPurposeNotification.Notify(kaisyaCd, tenpoCd, tutiCd, parameters);
        }

        #endregion
    }
}

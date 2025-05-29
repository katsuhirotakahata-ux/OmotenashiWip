using System;
using System.Collections.Generic;
using System.Text;
using System.Data.Common;
using System.Data;
using System.Diagnostics;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class RFtagInfoService : BaseService<L0ServiceContext, L0DbAccessContext>, IRFtagInfoService
    {
        #region "定数"

        /// <summary>
        /// 通知ID:4390  RFID変更通知
        /// </summary>
        const string PUSHID_RFID_UPDATE = "4390";

        /// <summary>
        /// 会社コード
        /// </summary>
        public const string KAISYA_CD = "kaisyaCd";

        /// <summary>
        /// 店舗コード
        /// </summary>
        public const string TENPO_CD = "tenpoCd";

        /// <summary>
        /// 来店通知ID
        /// </summary>
        public const string RTT_CD = "rttCd";

        #endregion

        public RFtagInfoService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        /// <summary>
        /// RFIDが更新可能かチェック(※DB内の重複チェック)
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="mjTagInfo">RFIDタグ情報</param>
        /// <returns>true:更新可能(重複なし) false:更新不可(重複あり)</returns>
        public bool IsUpdateRFID(string cdKaisya, string cdTenpo, string mjTagInfo)
        {
            // 会社コード
            if (string.IsNullOrEmpty(cdKaisya))
                throw new ArgumentException("Argment Err (RFtagInfo:GetInitParameter  kaisyaCd)");

            // 店舗コード
            if (string.IsNullOrEmpty(cdTenpo))
                throw new ArgumentException("Argment Err (RFtagInfo:GetInitParameter  CdTenpo)");

            // RFIDタグ情報
            if (string.IsNullOrEmpty(mjTagInfo))
                throw new ArgumentException("Argment Err (RFtagInfo:GetInitParameter  mjTagInfo)");

            int result;
            result = DbContext.RFtagInfo.CheckDuplicationRFID(cdKaisya, cdTenpo, mjTagInfo);

            return result > 0 ? false : true;
        }

        /// <summary>
        /// RFID登録情報更新
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="mjTagInfo">RFIDタグ情報</param>
        /// <param name="func_id">プログラムID</param>
        /// <returns>True:成功 False:失敗</returns>
        public bool UpdateRFID(string cdKaisya, string cdTenpo, decimal cdRtt, string mjTagInfo, string func_id)
        {
            try
            {
                // 会社コード
                if (string.IsNullOrEmpty(cdKaisya))
                    throw new ArgumentException("Argment Err (RFtagInfo:GetInitParameter  kaisyaCd)");

                // 店舗コード
                if (string.IsNullOrEmpty(cdTenpo))
                    throw new ArgumentException("Argment Err (RFtagInfo:GetInitParameter  CdTenpo)");

                // 来店通知コード
                if (cdRtt==null)
                    throw new ArgumentException("Argment Err (RFtagInfo:GetInitParameter  cdRtt)");

                // RFIDタグ情報
                if (string.IsNullOrEmpty(mjTagInfo))
                    throw new ArgumentException("Argment Err (RFtagInfo:GetInitParameter  mjTagInfo)");

                // プログラムID
                if (func_id==null)
                    throw new ArgumentException("Argment Err (RFtagInfo:GetInitParameter  func_id)");


                if (IsUpdateRFID(cdKaisya, cdTenpo, mjTagInfo))
                {
                    var watch = Stopwatch.StartNew();


                    Log.Trace(string.Format("Begin. CdKaisya:{0}, CdTenpo:{1}, CdRtt:{2}, mjTagInfo:{3}",
                                             cdKaisya,
                                             cdTenpo,
                                             cdRtt,
                                             mjTagInfo));

                    this.ServiceContext.Start();

                    int result;
                    result = DbContext.RFtagInfo.UpdateRFID(cdKaisya, cdTenpo, cdRtt, mjTagInfo);

                    this.ServiceContext.Success();

                    Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

                    //通知ID：4390(RFID変更通知)を送信
                    if (result > 0)
                    {
                        SendNotify(cdKaisya, cdTenpo, cdRtt, func_id);
                    }
                    
                
                }
                else
                {
                    return false;
                }
            }
            catch (ArgumentException ex)
            {
                Log.Error(ex);
                return false;
            }    
            catch (Exception ex)
            {
                this.ServiceContext.Abort();
                Log.Error(ex);
                return false;
            }
            
            return true;
        }

        /// <summary>
        /// RFID登録情報削除
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>True:成功 False:失敗</returns>
        public bool DeleteRFID(string cdKaisya, string cdTenpo, decimal cdRtt, string func_id)
        {
            try 
            {
                // 会社コード
                if (string.IsNullOrEmpty(cdKaisya))
                    throw new ArgumentException("Argment Err (RFtagInfo:GetInitParameter  kaisyaCd)");

                // 店舗コード
                if (string.IsNullOrEmpty(cdTenpo))
                    throw new ArgumentException("Argment Err (RFtagInfo:GetInitParameter  CdTenpo)");

                // 来店通知コード
                if (cdRtt == null)
                    throw new ArgumentException("Argment Err (RFtagInfo:GetInitParameter  cdRtt)");

                // プログラムID
                if (func_id == null)
                    throw new ArgumentException("Argment Err (RFtagInfo:GetInitParameter  func_id)");


                var watch = Stopwatch.StartNew();


                Log.Trace(string.Format("Begin. CdKaisya:{0}, CdTenpo:{1}, CdRtt:{2}",
                                         cdKaisya,
                                         cdTenpo,
                                         cdRtt));

                this.ServiceContext.Start();

                int result;
                result = DbContext.RFtagInfo.UpdateRFID(cdKaisya, cdTenpo, cdRtt, null);

                this.ServiceContext.Success();

                Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

                //通知ID：4390(RFID変更通知)を送信
                if (result > 0)
                {
                    SendNotify(cdKaisya, cdTenpo, cdRtt, func_id);
                }
                

            }
            catch (ArgumentException ex)
            {
                Log.Error(ex);
                return false;
            }  
            catch (Exception ex)
            {
                this.ServiceContext.Abort();
                Log.Error(ex);
                return false;
            }

            return true;
        }

        /// <summary>
        /// RFID削除処理(通知・トランザクションを発生させない)
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>True:成功 False:失敗</returns>
        public bool DeleteRFIDNotSendNotify(string cdKaisya, string cdTenpo, decimal cdRtt)
        {
            try
            {
                // 会社コード
                if (string.IsNullOrEmpty(cdKaisya))
                    throw new ArgumentException("Argment Err (RFtagInfo:GetInitParameter  kaisyaCd)");

                // 店舗コード
                if (string.IsNullOrEmpty(cdTenpo))
                    throw new ArgumentException("Argment Err (RFtagInfo:GetInitParameter  CdTenpo)");

                // 来店通知コード
                if (cdRtt == null)
                    throw new ArgumentException("Argment Err (RFtagInfo:GetInitParameter  cdRtt)");

                DbContext.RFtagInfo.UpdateRFID(cdKaisya, cdTenpo, cdRtt, null);
            }
            catch (ArgumentException ex)
            {
                Log.Error(ex);
                return false;
            }  
            catch (Exception ex)
            {
                Log.Error(ex);
                return false;
            }
            
            return true;
        }

        /// <summary>
        /// プッシュ通知送信処理
        /// </summary>
        private void SendNotify(string cdKaisya, string cdTenpo, decimal cdRtt,string func_id)
        {
            var param = new Dictionary<string, string>();
            param[KAISYA_CD] = cdKaisya;
            param[TENPO_CD] = cdTenpo;
            param[RTT_CD] = cdRtt.ToString();

            try
            {
                // 通知送信
                var context = new L0ServiceContext(func_id, this.ServiceContext.HanbaitenCd);

                context.GeneralPurposeNotification.Notify(cdKaisya, cdTenpo, PUSHID_RFID_UPDATE, param);
                Log.Info(String.Format("Push Notify Send Complete (Id:" + PUSHID_RFID_UPDATE + ")"));
            }
            catch (Exception ex)
            {
                Log.Error(String.Format("Push Notify Send Err pushId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}", PUSHID_RFID_UPDATE, this.UserId, ex.Message, ex.StackTrace));
            }
        }


    }
}

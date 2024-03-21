using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Reflection;
using System.Diagnostics;
using System.Text;
using Newtonsoft.Json;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0Biz.Service;

namespace Lexus.Omotenashi.L0Web.Controllers
{
    /// <summary>
    /// SC9L09804_スタッフ登録画面
    /// </summary>
    public class SC9L09804Controller : BaseController<SC9L09804Model>
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L09804Controller()
            : base(new SC9L09804Model())
        {

        }

        #endregion

        #region 公開定数

        /// <summary>
        /// 終了コード
        /// </summary>
        public static class ResultCode
        {
            /// <summary>
            /// 正常終了
            /// </summary>
            public static readonly string Success = "0";

            /// <summary>
            /// 必須入力エラー
            /// </summary>
            public static readonly string InputError = "1001";

            /// <summary>
            /// システムエラー
            /// </summary>
            public static readonly string SystemError = "9999";
        }

        #endregion

        #region 公開関数

        /// <summary>
        /// 初期表示処理
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            var watch = Stopwatch.StartNew();

            try
            {
                Log.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

                // エラーメッセージを取得
                SetErrMsg();
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                throw;
            }
            
            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));

            return View(this.Model);
        }

        /// <summary>
        /// 読込処理
        /// </summary>
        /// <returns></returns>
        public ActionResult Load()
        {
            var watch = Stopwatch.StartNew();

            ActionResult ret;
            SC9L09804Model data = new SC9L09804Model();
            L0ServiceContext l0Context = new L0ServiceContext("SC9L09804", this.Context);
            try
            {
                Log.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));
                
                // 役職情報取得
                data.PostInformationList = this.Context.SC9L09804.GetPostInformationList(UserInfo.CdKaisya, UserInfo.CdSyozoTen);

                // 社員情報取得
                data.StaffInformationList = this.Context.SC9L09804.GetStaffInformationList(UserInfo.CdKaisya, UserInfo.CdSyozoTen);

                // staff役職表示区分を設定値マスタから取得
                SettingMasterModel setting = l0Context.SettingMaster.GetSettingMaster(UserInfo.CdKaisya, UserInfo.CdSyozoTen, "L00", "0049");
                data.StaffPosionValue = setting.SettingValue;

                data.ResultCode = ResultCode.Success;
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);

                data.ResultCode = ResultCode.SystemError;
            }

            ret = Content(JsonConvert.SerializeObject(data), "application/json");

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));

            return ret;
        }

        /// <summary>
        /// 検索処理
        /// </summary>
        /// <param name="cdSyain">社員番号</param>
        /// <returns></returns>
        public ActionResult Search(string cdSyain)
        {
            var watch = Stopwatch.StartNew();

            string resCode = ResultCode.Success;
            string message = string.Empty;
            SC9L09804StaffInformation staffInfo = null;

            string cdSyainDecode = Uri.UnescapeDataString(cdSyain);

            try
            {
                string param = string.Format("(param:cdSyain=[{0}])", cdSyainDecode);
                Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

                if (string.IsNullOrWhiteSpace(cdSyainDecode))
                {
                    resCode = ResultCode.InputError;
                    message = Message[Msg.MSG09804001];
                }
                else
                {
                    // 社員情報取得
                    staffInfo = this.Context.SC9L09804.GetStaffInformation(UserInfo.CdKaisya, UserInfo.CdSyozoTen, cdSyainDecode);
                }
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                resCode = ResultCode.SystemError;
            }

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));

            return Json(new { ResultCode = resCode, Message = message, Data = staffInfo });
        }

        /// <summary>
        /// 追加時の入力値チェック
        /// </summary>
        /// <param name="addData">追加対象スタッフデータ</param>
        /// <returns></returns>
        public ActionResult InputCheck(SC9L09804StaffInformation addData)
        {
            var watch = Stopwatch.StartNew();

            string resCode = ResultCode.Success;
            string message = string.Empty;

            try
            {
                string param = string.Format("(param:addData=[{0}])", CreateLogMassage(addData));
                Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

                // 各種入力値のチェックを行う
                if (string.IsNullOrWhiteSpace(addData.KjSyainmei))
                {
                    resCode = ResultCode.InputError;
                    message = Message[Msg.MSG09804002];
                }
                else if (Encoding.GetEncoding("Shift_JIS").GetByteCount(Uri.UnescapeDataString(addData.KjSyainmei)) > 30)
                {
                    resCode = ResultCode.InputError;
                    message = Message[Msg.MSG09804003];
                }
                else if (string.IsNullOrWhiteSpace(addData.CdYakusyoku) || addData.CdYakusyoku == "XX")
                {
                    resCode = ResultCode.InputError;
                    message = Message[Msg.MSG09804004];
                }
                else if (string.IsNullOrWhiteSpace(addData.NoGroup))
                {
                    resCode = ResultCode.InputError;
                    message = Message[Msg.MSG09804005];
                }

                // 別店舗での登録有無チェック
                if (this.Context.SC9L09804.CheckStaffOfTenpo(UserInfo.CdKaisya, UserInfo.CdSyozoTen, addData.CdSyain))
                {
                    resCode = ResultCode.Success;
                    message = Message[Msg.MSG09804008];
                }
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                resCode = ResultCode.SystemError;
            }

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));

            return Json(new { ResultCode = resCode, Message = message });
        }

        /// <summary>
        /// 登録処理処理
        /// </summary>
        /// <param name="staffInfoList">スタッフリスト</param>
        /// <param name="staffInfoDelList">削除スタッフリスト</param>
        /// <returns></returns>
        public ActionResult Registration(List<SC9L09804StaffInformation> staffInfoList, List<SC9L09804StaffInformation> staffInfoDelList)
        {
            var watch = Stopwatch.StartNew();
            string resCode = ResultCode.Success;
            string message = string.Empty;
            string param = string.Empty;

            try
            {
                // トランザクション開始
                this.Context.Start();

                string logMsg1 = CreateLogMassage(staffInfoList);
                string logMsg2 = CreateLogMassage(staffInfoDelList);

                param = string.Format("(param:staffInfoList=[{0}], staffInfoDelList=[{1}])", logMsg1, logMsg2);
                Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

                // スタッフ情報の削除
                this.Context.SC9L09804.DeleteStaffInfo(UserInfo.CdKaisya, UserInfo.CdSyozoTen, staffInfoDelList);

                // スタッフ情報の作成更新
                this.Context.SC9L09804.CreateAndUpdateStaffInfo(UserInfo.CdKaisya, UserInfo.CdSyozoTen, UserInfo.CdDealer, staffInfoList);

                // トランザクション終了[コミット]
                this.Context.Success();
            }
            catch (Exception e)
            {
                // トランザクション終了[ロールバック]
                this.Context.Abort();

                Log.Error(e);
                Log.Error(e.StackTrace);
                Log.Error(string.Format("{0} SystemError. {1}", MethodBase.GetCurrentMethod().Name, param));

                resCode = ResultCode.SystemError;
                message = WebUtil.GetErrorMessage(2, "スタッフ情報", string.Empty); ;
            }

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));

            return Json(new { ResultCode = resCode, Message = message });
        }
        /// <summary>
        /// スタッフ役職表示区分処理
        /// </summary>
        /// <param name="settingValue">スタッフ役職表示区分</param>
        /// <returns></returns>
        public ActionResult ChangeStaffName(string settingValue)
        {
            var watch = Stopwatch.StartNew();
            string resCode = ResultCode.Success;
            string message = string.Empty;
            if (settingValue == null)
            {
                resCode = ResultCode.InputError;
                message = Message[Msg.MSG09804002];
                Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
                return Json(new { ResultCode = resCode, Message = message });
            }
            L0ServiceContext l0Context = new L0ServiceContext("SC9L09804", this.Context);
            try
            {
                // トランザクション開始
                this.Context.Start();
                Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, settingValue));

                // スタッフ役職表示区分の更新
                l0Context.SettingMaster.SetSettingMaster(UserInfo.CdKaisya, UserInfo.CdSyozoTen, "L00", "0049", settingValue);
                this.Context.SC9L09804.UpdateStaffInformation(UserInfo.CdKaisya, UserInfo.CdSyozoTen, settingValue);
                // トランザクション終了[コミット]
                this.Context.Success();
            }
            catch (Exception e)
            {
                // トランザクション終了[ロールバック]
                this.Context.Abort();

                Log.Error(e);
                Log.Error(e.StackTrace);
                Log.Error(string.Format("{0} SystemError. {1}", MethodBase.GetCurrentMethod().Name, settingValue));

                resCode = ResultCode.SystemError;
                message = WebUtil.GetErrorMessage(2, "スタッフ役職表示区分", string.Empty); 
            }

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));

            return Json(new { ResultCode = resCode, Message = message });
        }

        #endregion

        #region 非公開関数

        /// <summary>
        /// 指定のメッセージを複数取得
        /// </summary>
        private void SetErrMsg()
        {
            ViewBag.errMsg1 = Message[Msg.MSG09804001];    // 入力エラー：社員番号
            ViewBag.errMsg2 = Message[Msg.MSG09804002];    // 入力エラー：社員名称
            ViewBag.errMsg3 = Message[Msg.MSG09804003];    // 入力エラー：社員名称
            ViewBag.errMsg4 = Message[Msg.MSG09804004];    // 入力エラー：役職
            ViewBag.errMsg5 = Message[Msg.MSG09804005];    // 入力エラー：グループ
            ViewBag.errMsg6 = Message[Msg.MSG09804006];    // 登録エラー
            ViewBag.errMsg7 = Message[Msg.MSG09804007];    // 入力エラー：数字以外が入力
        }

        /// <summary>
        /// ログ出力用文字列を作成
        /// </summary>
        /// <param name="list">スタッフ情報リスト</param>
        /// <returns>ログ出力用文字列</returns>
        private string CreateLogMassage(List<SC9L09804StaffInformation> list) 
        {
            if (list == null)
            {
                return string.Empty;
            }

            StringBuilder sb = new StringBuilder();
            foreach (var item in list)
            {
                sb.Append("[");
                sb.AppendFormat("CdSyain:{0},", item.CdSyain);
                sb.AppendFormat("KjSyainmei:{0},", item.KjSyainmei);
                sb.AppendFormat("CdYakusyoku:{0},", item.CdYakusyoku);
                sb.AppendFormat("MjYakusyoku:{0},", item.MjYakusyoku);
                sb.AppendFormat("MjMail:{0},", item.MjMail);
                sb.AppendFormat("NoGroup:{0},", item.NoGroup);
                sb.AppendFormat("NoDispodr:{0},", item.NoDispodr);
                sb.AppendFormat("KbDataType:{0}", item.KbDataType);
                sb.AppendLine("],");
            }

            return sb.ToString();
        }

        /// <summary>
        /// ログ出力用文字列を作成
        /// </summary>
        /// <param name="data">スタッフ情報</param>
        /// <returns>ログ出力用文字列</returns>
        private string CreateLogMassage(SC9L09804StaffInformation data)
        {
            if (data == null)
            {
                return string.Empty;
            }

            StringBuilder sb = new StringBuilder();
            sb.Append("[");
            sb.AppendFormat("CdSyain:{0},", data.CdSyain);
            sb.AppendFormat("KjSyainmei:{0},", data.KjSyainmei);
            sb.AppendFormat("CdYakusyoku:{0},", data.CdYakusyoku);
            sb.AppendFormat("MjYakusyoku:{0},", data.MjYakusyoku);
            sb.AppendFormat("MjMail:{0},", data.MjMail);
            sb.AppendFormat("NoGroup:{0},", data.NoGroup);
            sb.AppendFormat("NoDispodr:{0},", data.NoDispodr);
            sb.AppendFormat("KbDataType:{0}", data.KbDataType);
            sb.AppendLine("]");

            return sb.ToString();
        }
        #endregion
    }
}

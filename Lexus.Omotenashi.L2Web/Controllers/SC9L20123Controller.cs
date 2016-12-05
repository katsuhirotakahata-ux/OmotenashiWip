using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.L2Biz.Util;
using Lexus.Omotenashi.L2Biz;
using Lexus.Omotenashi.L2Biz.Service;
using System.Text.RegularExpressions;
using System.Text;
using Lexus.Omotenashi.Common.Util;

namespace Lexus.Omotenashi.L2Web.Controllers
{
    /// <summary>
    /// 顧客車両情報検索コントロール
    /// </summary>
    public class SC9L20123Controller : BaseController<SC9L20123Model>
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L20123Controller()
            : base(new SC9L20123Model())
        {

        }

        #endregion

        #region 非公開定数

        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FUNC_ID = "SC9L20123";

        #endregion

        #region 公開関数

        /// <summary>
        /// 初期表示処理
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            try
            {
                Log.Info("顧客車両情報検索： 初期表示処理 開始");

                // プッシュID登録
                if (this.Model != null)
                {
                    this.Model.PushUserId = FUNC_ID + "@" + UserInfo.CdKaisya + UserInfo.CdSyozoTen.PadRight(3, ' ');
                }

                //引数：画面表示モード
                this.Model.displayMode = Request.Params["displayMode"];
                this.Model.flgToho = "0";

                Log.Info("顧客車両情報検索： 初期表示処理 終了");
                return View(this.Model);
            }
            catch (Exception e)
            {
                Log.Error(e);
                throw;
            }
        }

        /// <summary>
        /// 検索
        /// </summary>
        /// <returns></returns>
        public ActionResult Search(string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo, string KnOkyakuse, string KnOkyakume, string KjOkyakum, string NoTel)
        {
            Model.Detail = this.Context.SC9L20123Service.SearchDetail(UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' '), rikusimKj, noSyasyuKb, noGyotaiCd, noSeiriNo, KnOkyakuse, KnOkyakume, KjOkyakum, NoTel);
            return PartialView("_Detail", Model);
        }

        /// <summary>
        /// 新規
        /// </summary>
        /// <returns></returns>
        public string Create(string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo, string KnOkyakuse, string KnOkyakume, string KjOkyakum, string NoTel, string CdDcstmr, string flgToho, string visitPurposeSel, string mode)
        {
            //チェック
            // 車番エンジン認識陸支名称
            //陸支コードDB存在チェック
            if (!string.IsNullOrEmpty(rikusimKj))
            {
                int rikushCount = this.Context.IC9L20101Service.CheckRikush(rikusimKj);

                if (rikushCount < 1)
                {
                    return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"陸支名がマスタに存在しません。\"" + "})";
                }
            }

            // 車番エンジン認識車種区分
            if (!string.IsNullOrEmpty(noSyasyuKb))
            {
                Regex regex = new Regex(@"^[0-9]+$");
                if (!regex.IsMatch(noSyasyuKb))
                {
                    return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"車両区分は数字で入力してください。\"" + "})";
                }
            }

            // 車番エンジン認識業態コード
            if (!string.IsNullOrEmpty(noGyotaiCd))
            {
                Regex regex = new Regex(@"^[a-zA-Zあ-を]+$");
                if (!regex.IsMatch(noGyotaiCd))
                {
                    return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"業態コードはひらがな・英字で入力してください。\"" + "})";
                }
            }

            // 車番エンジン認識整理番号
            if (!string.IsNullOrEmpty(noSeiriNo))
            {
                Regex regex = new Regex(@"^[0-9]+$");
                if (!regex.IsMatch(noSeiriNo))
                {
                    return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"整理番号は数字で入力してください。\"" + "})";
                }
            }
            else
            {
                return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"整理番号は必須です。\"" + "})";
            }

            //カナ氏名（性）
            if (!string.IsNullOrEmpty(KnOkyakuse))
            {
                Regex regex = new Regex(@"^[ア-ヲ]+$");
                if (!regex.IsMatch(KnOkyakuse))
                {
                    return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"カナ氏名(性)はカタカナで入力してください。\"" + "})";
                }
                if (Encoding.GetEncoding("Shift_JIS").GetByteCount(KnOkyakuse) > 30)
                {
                    return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"カナ氏名(性)は30バイト以内で入力してください。\"" + "})";
                }
            }

            //カナ氏名（名）
            if (!string.IsNullOrEmpty(KnOkyakume))
            {
                Regex regex = new Regex(@"^[ア-ヲ]+$");
                if (!regex.IsMatch(KnOkyakume))
                {
                    return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"カナ氏名(名)はカタカナで入力してください。\"" + "})";
                }
                if (Encoding.GetEncoding("Shift_JIS").GetByteCount(KnOkyakume) > 30)
                {
                    return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"ナ氏名(名)は30バイト以内で入力してください。\"" + "})";
                }
            }

            //漢字氏名
            if (!string.IsNullOrEmpty(KjOkyakum))
            {
                string[] notShitJis;
                if (!Validator.IsShiftJIS(KjOkyakum, out notShitJis))
                {
                    var str = string.Empty;
                    foreach (var item in notShitJis)
                    {
                        str = str + "," + item;
                    }
                    return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"" + string.Format("漢字氏名で登録できない文字「{0}」が含まれています。", str.Substring(1)) + "\"" + "})";
                }
                if (Encoding.GetEncoding("Shift_JIS").GetByteCount(KjOkyakum) > 120)
                {
                    return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"漢字氏名は120バイト以内で入力してください。\"" + "})";
                }
            }

            //電話番号
            if (!string.IsNullOrEmpty(NoTel))
            {
              if (Encoding.GetEncoding("Shift_JIS").GetByteCount(NoTel) > 20)
                {
                    return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"電話番号は20バイト以内で入力してください。\"" + "})";
                }
            }

            //登録したの車両番号と顧客番号
            decimal? OutCdVcl = null;
            decimal? OutCdCstmr = null;

            var ResultCode = this.Context.SC9L20123Service.CreateNewCustomer(UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' '), UserInfo.CdSyain + "@" + UserInfo.CdDealer, rikusimKj, noSyasyuKb, noGyotaiCd, noSeiriNo, KnOkyakuse, KnOkyakume, KjOkyakum, NoTel, CdDcstmr, flgToho, visitPurposeSel, mode, ref OutCdVcl, ref OutCdCstmr);

            if (ResultCode != WebServiceUtil.Succeed)
            {
                return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"通知登録に失敗しました。\"" + "})";
            }
            return "({" + "\"ResultCode\":\"" + WebServiceUtil.Succeed + "\",\"CdVcl\":\"" + OutCdVcl + "\",\"CdCstmr\":\"" + OutCdCstmr + "\"})";
        }
        #endregion
    }
}

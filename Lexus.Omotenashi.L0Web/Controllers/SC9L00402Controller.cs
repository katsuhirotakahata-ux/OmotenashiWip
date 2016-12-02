using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Reflection;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Text;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.Common.Util;

namespace Lexus.Omotenashi.L0Web.Controllers
{
    /// <summary>
    /// 顧客車両情報検索コントロール
    /// </summary>
    public class SC9L00402Controller : BaseController<SC9L00402Model>
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L00402Controller()
            : base(new SC9L00402Model())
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
                var watch = Stopwatch.StartNew();
                Log.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

                // プッシュID登録
                if (this.Model != null)
                {
                    this.Model.PushUserId = FUNC_ID + "@" + UserInfo.CdKaisya + UserInfo.CdSyozoTen.PadRight(3, ' ');
                }

                //引数：画面表示モード
                this.Model.displayMode = Request.Params["displayMode"];
                this.Model.flgToho = "0";

                Log.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
                return View(this.Model);
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                throw;
            }
        }

        /// <summary>
        /// 検索
        /// </summary>
        /// <returns></returns>
        public ActionResult Search(string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo, string KnOkyakuse, string KnOkyakume, string KjOkyakum, string NoTel)
        {
            try
            {
                var watch = Stopwatch.StartNew();

                string param = string.Format("(param:rikusimKj=[{0}],noSyasyuKb=[{1}],noGyotaiCd=[{2}],noSeiriNo=[{3}],KnOkyakuse=[{4}],KnOkyakume=[{5}],KjOkyakum=[{6}],NoTel=[{7}])"
                    , rikusimKj, noSyasyuKb, noGyotaiCd, noSeiriNo, KnOkyakuse, KnOkyakuse, KnOkyakume, KjOkyakum, NoTel);
                Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

                Model.Detail = this.Context.SC9L00402Service.SearchDetail(UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' '), rikusimKj, noSyasyuKb, noGyotaiCd, noSeiriNo, KnOkyakuse, KnOkyakume, KjOkyakum, NoTel);

                Log.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
                
                return PartialView("_Detail", Model);
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                throw;
            }
        }

        /// <summary>
        /// 新規ボタン押下時の処理
        /// </summary>
        /// <returns></returns>
        public string CreateNew(string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo, string KnOkyakuse, string KnOkyakume, string KjOkyakum, string NoTel, string CdDcstmr, string flgToho, string visitPurposeSel, string mode)
        {
            try
            {
                var watch = Stopwatch.StartNew();

                string param = string.Format("(param:rikusimKj=[{0}],noSyasyuKb=[{1}],noGyotaiCd=[{2}],noSeiriNo=[{3}],KnOkyakuse=[{4}],KnOkyakume=[{5}],KjOkyakum=[{6}],NoTel=[{7}],CdDcstmr=[{8}],flgToho=[{9}],visitPurposeSel=[{10}],mode=[{11}])"
                    , rikusimKj, noSyasyuKb, noGyotaiCd, noSeiriNo, KnOkyakuse, KnOkyakuse, KnOkyakume, KjOkyakum, NoTel, CdDcstmr, flgToho, visitPurposeSel, mode);
                Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

                // 新規の場合のみ入力値のチェック処理を実施する
                if (flgToho == "0")
                {
                    // 車番エンジン認識陸支名称
                    //陸支コードDB存在チェック
                    if (!string.IsNullOrEmpty(rikusimKj))
                    {
                        int rikushCount = this.Context.NotifyVisitService.CheckRikush(rikusimKj);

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
                }

                //カナ氏名（性）
                if (!string.IsNullOrEmpty(KnOkyakuse))
                {
                    Regex regex = new Regex(@"^[ｦ-ﾟｰア-ヲ]+$");
                    if (!regex.IsMatch(KnOkyakuse))
                    {
                        return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"カナ氏名(姓)はカタカナで入力してください。\"" + "})";
                    }
                    if (Encoding.GetEncoding("Shift_JIS").GetByteCount(KnOkyakuse) > 30)
                    {
                        return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"カナ氏名(姓)は30バイト以内で入力してください。\"" + "})";
                    }
                }

                //カナ氏名（名）
                if (!string.IsNullOrEmpty(KnOkyakume))
                {
                    Regex regex = new Regex(@"^[ｦ-ﾟｰア-ヲ]+$");
                    if (!regex.IsMatch(KnOkyakume))
                    {
                        return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"カナ氏名(名)はカタカナで入力してください。\"" + "})";
                    }
                    if (Encoding.GetEncoding("Shift_JIS").GetByteCount(KnOkyakume) > 30)
                    {
                        return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"カナ氏名(名)は30バイト以内で入力してください。\"" + "})";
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

                var ResultCode = this.Context.SC9L00402Service.CreateVclAndCustFromNew(UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' '), UserInfo.CdSyain + "@" + UserInfo.CdDealer, rikusimKj, noSyasyuKb, noGyotaiCd, noSeiriNo, KnOkyakuse, KnOkyakume, KjOkyakum, NoTel, CdDcstmr, flgToho, visitPurposeSel, mode, ref OutCdVcl, ref OutCdCstmr);

                if (ResultCode != "0")
                {
                    return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"通知登録に失敗しました。\"" + "})";
                }

                Log.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
                return "({" + "\"ResultCode\":\"" + "0" + "\",\"CdVcl\":\"" + OutCdVcl + "\",\"CdCstmr\":\"" + OutCdCstmr + "\"})";
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                throw;
            }
        }

        /// <summary>
        /// 顧客車両情報リストの行選択
        /// </summary>
        /// <returns></returns>
        public string SelctCstVdlListRow(string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo, string KnOkyakuse, string KnOkyakume, string KjOkyakum, string NoTel, string CdDcstmr, string flgToho, string visitPurposeSel, string mode, string newKbn)
        {
            try
            {
                var watch = Stopwatch.StartNew();

                string param = string.Format("(param:rikusimKj=[{0}],noSyasyuKb=[{1}],noGyotaiCd=[{2}],noSeiriNo=[{3}],KnOkyakuse=[{4}],KnOkyakume=[{5}],KjOkyakum=[{6}],NoTel=[{7}],CdDcstmr=[{8}],flgToho=[{9}],visitPurposeSel=[{10}],mode=[{11}])"
                    , rikusimKj, noSyasyuKb, noGyotaiCd, noSeiriNo, KnOkyakuse, KnOkyakuse, KnOkyakume, KjOkyakum, NoTel, CdDcstmr, flgToho, visitPurposeSel, mode);
                Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

                //登録したの車両番号と顧客番号
                decimal? OutCdVcl = null;
                decimal? OutCdCstmr = null;

                var ResultCode = this.Context.SC9L00402Service.CreateNewCustomer(UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' '), UserInfo.CdSyain + "@" + UserInfo.CdDealer, rikusimKj, noSyasyuKb, noGyotaiCd, noSeiriNo, KnOkyakuse, KnOkyakume, KjOkyakum, NoTel, CdDcstmr, flgToho, visitPurposeSel, mode, ref OutCdVcl, ref OutCdCstmr);

                string ret = "";
                if (ResultCode != "0")
                {
                    ret = "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"通知登録に失敗しました。\"" + "})";
                }
                else
                {
                    ret = "({" + "\"ResultCode\":\"" + "0" + "\",\"CdVcl\":\"" + OutCdVcl + "\",\"CdCstmr\":\"" + OutCdCstmr + "\"})";
                }

                Log.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
                return ret;
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                throw;
            }
        }
        #endregion
    }
}

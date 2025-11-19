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
using Lexus.Omotenashi.L0Biz.Service.Interface;

namespace Lexus.Omotenashi.L2Web.Controllers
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
                    this.Model.PushUserId = FUNC_ID + "@" + UserInfo.CdHanbaiten + UserInfo.CdKaisya + UserInfo.CdSyozoTen.PadRight(3, ' ');
                }

                //引数：画面表示モード
                this.Model.displayMode = Request.Params["displayMode"];
                this.Model.flgToho = "0";
                this.Model.MSG20123013 = Message[Msg.MSG20123013];
                this.Model.MSG20123014 = Message[Msg.MSG20123014];

                string parmaCamaraList = Request.Params["CameraList"];
                string[] jamaraList = null; 
                if (!string.IsNullOrWhiteSpace(parmaCamaraList))
                {
                    jamaraList = parmaCamaraList.Split(',');
                }

                L0ServiceContext l0SvcContext = new L0ServiceContext("SC9L00402", this.Context);
                this.Model.ItemList = l0SvcContext.SC9L00402Service.GetInitData(UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' '), jamaraList);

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

                L0ServiceContext l0SvcContext = new L0ServiceContext("SC9L00402", this.Context);
                Model.Detail = l0SvcContext.SC9L00402Service.SearchDetail(UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' '), rikusimKj, noSyasyuKb, noGyotaiCd, noSeiriNo, KnOkyakuse, KnOkyakume, KjOkyakum, NoTel);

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

                L0ServiceContext l0SvcContext = new L0ServiceContext("SC9L00402", this.Context);

                // 新規の場合のみ入力値のチェック処理を実施する
                // 来店通知作成時かつ徒歩でない場合のみチェックする
                if (mode == "1" && flgToho == "0")
                {
                    // 車番エンジン認識陸支名称
                    //陸支コードDB存在チェック
                    if (!string.IsNullOrEmpty(rikusimKj))
                    {
                        int rikushCount = l0SvcContext.NotifyVisitService.CheckRikush(rikusimKj);

                        if (rikushCount < 1)
                        {
                            return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"" + Message[Msg.MSG20123001] + "\"" + "})";
                        }
                    }

                    // 車番エンジン認識車種区分
                    if (!string.IsNullOrEmpty(noSyasyuKb))
                    {
                        Regex regex = new Regex(@"^[0-9０-９a-zA-ZＡ-Ｚ]+$");
                        if (!regex.IsMatch(noSyasyuKb))
                        {
                            return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"" + Message[Msg.MSG20123002] + "\"" + "})";
                        }
                        noSyasyuKb = Microsoft.VisualBasic.Strings.StrConv(noSyasyuKb,
                            Microsoft.VisualBasic.VbStrConv.Uppercase | Microsoft.VisualBasic.VbStrConv.Narrow,
                            0x411);
                    }

                    // 車番エンジン認識業態コード
                    if (!string.IsNullOrEmpty(noGyotaiCd))
                    {
                        Regex regex = new Regex(@"^[a-zA-Zあ-をＡ-Ｚ]+$");
                        if (!regex.IsMatch(noGyotaiCd))
                        {
                            return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"" + Message[Msg.MSG20123003] + "\"" + "})";
                        }
                        noGyotaiCd = Microsoft.VisualBasic.Strings.StrConv(noGyotaiCd,
                        Microsoft.VisualBasic.VbStrConv.Uppercase | Microsoft.VisualBasic.VbStrConv.Wide,
                            0x411);
                    }

                    // 車番エンジン認識整理番号
                    if (!string.IsNullOrEmpty(noSeiriNo))
                    {
                        Regex regex = new Regex(@"^[0-9０-９]+$");
                        if (!regex.IsMatch(noSeiriNo))
                        {
                            return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"" + Message[Msg.MSG20123004] + "\"" + "})";
                        }
                        noSeiriNo = Microsoft.VisualBasic.Strings.StrConv(noSeiriNo,
                            Microsoft.VisualBasic.VbStrConv.Uppercase | Microsoft.VisualBasic.VbStrConv.Narrow,
                            0x411);
                    }
                    else
                    {
                        return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"" + Message[Msg.MSG20123005] + "\"" + "})";
                    }
                }
                else if (mode == "1" && flgToho == "1")
                {
                    rikusimKj = string.Empty;
                    noSyasyuKb = string.Empty;
                    noGyotaiCd = string.Empty;
                    noSeiriNo = string.Empty;
                }
                else
                {
                    // 車番エンジン認識整理番号
                    if (!string.IsNullOrEmpty(noSeiriNo))
                    {
                        Regex regex = new Regex(@"^[0-9０-９]+$");
                        if (!regex.IsMatch(noSeiriNo))
                        {
                            return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"" + Message[Msg.MSG20123004] + "\"" + "})";
                        }
                        noSeiriNo = Microsoft.VisualBasic.Strings.StrConv(noSeiriNo,
                            Microsoft.VisualBasic.VbStrConv.Uppercase | Microsoft.VisualBasic.VbStrConv.Narrow,
                            0x411);
                    }
                }

                //カナ氏名（性）
                if (!string.IsNullOrEmpty(KnOkyakuse))
                {
                    Regex regex = new Regex(@"^[\p{IsKatakana}\u31F0-\u31FF\u3099-\u309C\uFF65-\uFF9F]+$");
                    if (!regex.IsMatch(KnOkyakuse))
                    {
                        return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"" + Message[Msg.MSG20123006] + "\"" + "})";
                    }
                    if (Encoding.GetEncoding("Shift_JIS").GetByteCount(KnOkyakuse) > 30)
                    {
                        return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"" + Message[Msg.MSG20123007] + "\"" + "})";
                    }
                }
                else
                {
                    // 共通モードの場合は、カナ姓を必須とする
                    if (string.IsNullOrWhiteSpace(mode) || mode == "0")
                    {
                        return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"" + Message[Msg.MSG20123015] + "\"" + "})";
                    }
                }

                //カナ氏名（名）
                if (!string.IsNullOrEmpty(KnOkyakume))
                {
                    Regex regex = new Regex(@"^[\p{IsKatakana}\u31F0-\u31FF\u3099-\u309C\uFF65-\uFF9F]+$");
                    if (!regex.IsMatch(KnOkyakume))
                    {
                        return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"" + Message[Msg.MSG20123008] + "\"" + "})";
                    }
                    if (Encoding.GetEncoding("Shift_JIS").GetByteCount(KnOkyakume) > 30)
                    {
                        return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"" + Message[Msg.MSG20123009] + "\"" + "})";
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
                        return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"" + string.Format(Message[Msg.MSG20123010], str.Substring(1)) + "\"" + "})";
                    }
                    if (Encoding.GetEncoding("Shift_JIS").GetByteCount(KjOkyakum) > 120)
                    {
                        return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"" + Message[Msg.MSG20123011] + "\"" + "})";
                    }
                }

                //電話番号
                if (!string.IsNullOrEmpty(NoTel))
                {
                    if (Encoding.GetEncoding("Shift_JIS").GetByteCount(NoTel) > 20)
                    {
                        return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"" + Message[Msg.MSG20123012] + "\"" + "})";
                    }
                }

                //登録したの車両番号と顧客番号
                decimal? OutCdVcl = null;
                decimal? OutCdCstmr = null;

                var ResultCode = l0SvcContext.SC9L00402Service.CreateVclAndCustFromNew(UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' '), UserInfo.CdSyain + "@" + UserInfo.CdDealer, rikusimKj, noSyasyuKb, noGyotaiCd, noSeiriNo, KnOkyakuse, KnOkyakume, KjOkyakum, NoTel, CdDcstmr, flgToho, visitPurposeSel, mode, ref OutCdVcl, ref OutCdCstmr);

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
        public string SelctCstVdlListRow(string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo, string KnOkyakuse, string KnOkyakume, string KjOkyakum, string NoTel, string CdDcstmr, string CdCstmr, string CdVcl, string flgToho, string visitPurposeSel, string mode, string newKbn)
        {
            try
            {
                var watch = Stopwatch.StartNew();

                string param = string.Format("(param:rikusimKj=[{0}],noSyasyuKb=[{1}],noGyotaiCd=[{2}],noSeiriNo=[{3}],KnOkyakuse=[{4}],KnOkyakume=[{5}],KjOkyakum=[{6}],NoTel=[{7}],CdDcstmr=[{8}],flgToho=[{9}],visitPurposeSel=[{10}],mode=[{11}])"
                    , rikusimKj, noSyasyuKb, noGyotaiCd, noSeiriNo, KnOkyakuse, KnOkyakuse, KnOkyakume, KjOkyakum, NoTel, CdDcstmr, flgToho, visitPurposeSel, mode);
                Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

                L0ServiceContext l0SvcContext = new L0ServiceContext("SC9L00402", this.Context);

                //登録したの車両番号と顧客番号
                decimal? OutCdVcl = null;
                decimal? OutCdCstmr = null;

                var ResultCode = l0SvcContext.SC9L00402Service.CreateNewCustomer(UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' '), UserInfo.CdSyain + "@" + UserInfo.CdDealer, rikusimKj, noSyasyuKb, noGyotaiCd, noSeiriNo, KnOkyakuse, KnOkyakume, KjOkyakum, NoTel, CdDcstmr, CdCstmr, CdVcl, flgToho, visitPurposeSel, mode, ref OutCdVcl, ref OutCdCstmr);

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

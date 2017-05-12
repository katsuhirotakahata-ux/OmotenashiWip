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

namespace Lexus.Omotenashi.L0Web.Controllers
{
    /// <summary>
    /// 新規登録・お客様検索コントロール
    /// </summary>
    public class SC9L00225Controller : BaseController<SC9L00225Model>
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L00225Controller()
            : base(new SC9L00225Model())
        {

        }

        #endregion

        #region 非公開定数

        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FUNC_ID = "SC9L00225";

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

                L0ServiceContext l0SvcContext = new L0ServiceContext("SC9L00225", this.Context);
                this.Model = l0SvcContext.SC9L00225Service.GetInitData(UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' '));

                // プッシュID登録
                if (this.Model != null)
                {
                    this.Model.PushUserId = FUNC_ID + "@" + UserInfo.CdKaisya + UserInfo.CdSyozoTen.PadRight(3, ' ');
                }

                //引数：画面表示モード
                this.Model.displayMode = Request.Params["displayMode"];
                this.Model.MSG20123013 = Message[Msg.MSG20123013];
                this.Model.MSG20123014 = Message[Msg.MSG20123014];

                string parmaCamaraList = Request.Params["CameraList"];
                string[] jamaraList = null;
                if (!string.IsNullOrWhiteSpace(parmaCamaraList))
                {
                    jamaraList = parmaCamaraList.Split(',');
                }

                Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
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
        /// <param name="noSeiriNo">登録No整理番号</param>
        /// <param name="KnOkyakuse">カナ姓</param>
        /// <param name="KnOkyakume">カナ名</param>
        /// <param name="NoTel">電話番号</param>
        /// <param name="NoSaysyu">車種名</param>
        /// <param name="CdTantoSc">担当SCコード</param>
        /// <returns>検索結果</returns>
        public ActionResult Search(string noSeiriNo, string KnOkyakuse, string KnOkyakume, string NoTel, string NoSaysyu, string CdTantoSc)
        {
            try
            {
                var watch = Stopwatch.StartNew();
                string param = string.Format("(param:noSeiriNo=[{0}],KnOkyakuse=[{1}],KnOkyakume=[{2}],NoTel=[{3}],NoSaysyu=[{4}],CdTantoSc=[{5}])"
                    , noSeiriNo, KnOkyakuse, KnOkyakume, NoTel, NoSaysyu, CdTantoSc);
                Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

                L0ServiceContext l0SvcContext = new L0ServiceContext(FUNC_ID, this.Context);
                Model.Detail = l0SvcContext.SC9L00225Service.SearchDetail(UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' '), noSeiriNo, KnOkyakuse, KnOkyakume, NoTel, NoSaysyu, CdTantoSc);

                Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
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
        /// <param name="noSeiriNo">登録No整理番号</param>
        /// <param name="KnOkyakuse">カナ姓</param>
        /// <param name="KnOkyakume">カナ名</param>
        /// <param name="NoTel">電話番号</param>
        /// <param name="flgToho">徒歩フラグ</param>
        /// <param name="mode">モード</param>
        /// <param name="NoSaysyu">車種名</param>
        /// <param name="CdTantoSc">担当SCコード</param>
        /// <returns>処理結果</returns>
        public string CreateNew(string noSeiriNo, string KnOkyakuse, string KnOkyakume, string NoTel, string flgToho, string mode, string NoSaysyu, string CdTantoSc)
        {
            try
            {
                var watch = Stopwatch.StartNew();

                string param =
                    string.Format("(param:noSeiriNo=[{0}],KnOkyakuse=[{1}],KnOkyakume=[{2}],KjOkyakum=[{3}],NoTel=[{4}]," +
                                  "flgToho=[{5}],mode=[{6}],NoSaysyu=[{7}],CdTantoSc=[{8}])"
                    , noSeiriNo, KnOkyakuse, KnOkyakuse, KnOkyakume, NoTel, flgToho, mode, NoSaysyu, CdTantoSc);
                Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

                L0ServiceContext l0SvcContext = new L0ServiceContext("SC9L00225", this.Context);

                // 新規の場合のみ入力値のチェック処理を実施する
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

                // カナ氏名（性）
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
                    return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"" + Message[Msg.MSG20123015] + "\"" + "})";
                }

                // カナ氏名（名）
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

                // 電話番号
                if (!string.IsNullOrEmpty(NoTel))
                {
                    if (Encoding.GetEncoding("Shift_JIS").GetByteCount(NoTel) > 20)
                    {
                        return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"" + Message[Msg.MSG20123012] + "\"" + "})";
                    }
                }

                // 車種
                if (!string.IsNullOrEmpty(NoSaysyu))
                {
                    if (Encoding.GetEncoding("Shift_JIS").GetByteCount(NoSaysyu) > 20)
                    {
                        return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"" + Message[Msg.MSG20123016] + "\"" + "})";
                    }
                }

                //登録したの車両番号と顧客番号
                decimal? OutCdVcl = null;
                decimal? OutCdCstmr = null;

                var ResultCode =
                    l0SvcContext.SC9L00225Service.CreateVclAndCustFromNew(UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' ')
                        , UserInfo.CdSyain + "@" + UserInfo.CdDealer, noSeiriNo, KnOkyakuse, KnOkyakume, NoTel, flgToho, mode, NoSaysyu
                        , CdTantoSc, ref OutCdVcl, ref OutCdCstmr);

                if (ResultCode != "0")
                {
                    return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"通知登録に失敗しました。\"" + "})";
                }

                Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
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
        /// <param name="rikusimKj">登録No陸支名称</param>
        /// <param name="noSyasyuKb">登録No車種区分</param>
        /// <param name="noGyotaiCd">登録No業態コード</param>
        /// <param name="noSeiriNo">登録No整理番号</param>
        /// <param name="KnOkyakuse">カナ姓</param>
        /// <param name="KnOkyakume">カナ名</param>
        /// <param name="KjOkyakum">漢字名</param>
        /// <param name="NoTel">電話番号</param>
        /// <param name="CdDcstmr">基幹顧客コード</param>
        /// <param name="CdCstmr">顧客ID</param>
        /// <param name="CdVcl">車両ID</param>
        /// <param name="flgToho">徒歩フラグ</param>
        /// <param name="visitPurposeSel">来店目的</param>
        /// <param name="mode">モード</param>
        /// <param name="newKbn">新規区分</param>
        /// <returns></returns>
        public string SelctCstVdlListRow(string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo, string KnOkyakuse
            , string KnOkyakume, string KjOkyakum, string NoTel, string CdDcstmr, string CdCstmr, string CdVcl, string flgToho
            , string visitPurposeSel, string mode, string newKbn)
        {
            try
            {
                var watch = Stopwatch.StartNew();

                string param = string.Format("(param:rikusimKj=[{0}],noSyasyuKb=[{1}],noGyotaiCd=[{2}],noSeiriNo=[{3}],KnOkyakuse=[{4}],KnOkyakume=[{5}],KjOkyakum=[{6}],NoTel=[{7}],CdDcstmr=[{8}],flgToho=[{9}],visitPurposeSel=[{10}],mode=[{11}])"
                    , rikusimKj, noSyasyuKb, noGyotaiCd, noSeiriNo, KnOkyakuse, KnOkyakuse, KnOkyakume, KjOkyakum, NoTel, CdDcstmr, flgToho, visitPurposeSel, mode);
                Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

                L0ServiceContext l0SvcContext = new L0ServiceContext("SC9L00225", this.Context);

                //登録したの車両番号と顧客番号
                decimal? OutCdVcl = null;
                decimal? OutCdCstmr = null;

                var ResultCode = l0SvcContext.SC9L00225Service.CreateNewCustomer(UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' '), UserInfo.CdSyain + "@" + UserInfo.CdDealer, rikusimKj, noSyasyuKb, noGyotaiCd, noSeiriNo, KnOkyakuse, KnOkyakume, KjOkyakum, NoTel, CdDcstmr, CdCstmr, CdVcl, flgToho, visitPurposeSel, mode, ref OutCdVcl, ref OutCdCstmr);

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

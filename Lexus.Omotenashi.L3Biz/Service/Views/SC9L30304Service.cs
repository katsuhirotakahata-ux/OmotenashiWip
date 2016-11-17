using System;
using System.Collections.Generic;
using System.Data;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Service.Interface.Views;
using Lexus.Omotenashi.L3Biz.Service.Views;
using Lexus.Omotenashi.L3DbAccess;

namespace Lexus.Omotenashi.L3Biz.Service
{
    public partial class L3ServiceContext
    {
        private ISC9L30304Service _SC9L30304 = null;

        public ISC9L30304Service SC9L30304
        {
            get { return _SC9L30304 ?? (_SC9L30304 = new SC9L30304Service((L3ServiceContext)this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3Biz.Service.Views
{
    class SC9L30304Service : BaseService<L3ServiceContext, L3DbAccessContext>, ISC9L30304Service
    {
        #region 定数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "SC9L30304";
        #endregion

        #region コンストラクタ/初期設定
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext">サービスコンテキスト</param>
        public SC9L30304Service(L3ServiceContext serviceContext) : base(serviceContext)
        {
        }
        #endregion

        #region メソッド
        /// <summary>
        /// 呈茶実績画面の画面情報取得
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="tAreaCd">店内エリアコード</param>
        /// <returns>呈茶実績登録画面モデル</returns>
        public SC9L30304Model GetTeicyaJissekiInfo(CommonKey ck, int rttCd, string tAreaCd)
        {
            SC9L30304Model model = new SC9L30304Model();
            // 入力チェック
            if (ck == null ||
                Util.IsNullOrEmpty(ck.KaisyaCd) ||
                Util.IsNullOrEmpty(ck.TenpoCd)) //||
                /*kaotutiCds == null)*/
            {
                model.Result = ReturnCode.ERR_ARG;
                return model;
            }

            try
            {
                // 呈茶マスタ情報の取得
                Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetTeicyaMaster"));
                DataTable teicyaMaster = DbContext.SC9L30304.GetTeicyaMaster(ck.KaisyaCd, ck.TenpoCd);
                Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, FUNC_ID + "-GetTeicyaMaster"));

                var drinkData = new List<L30304_Drink>(0);
                if (teicyaMaster.Rows.Count > 0)
                {
                    CommonUtil.SetDTOListValueFromDataTable(drinkData, teicyaMaster);
                }

                // 来店者情報の取得
                Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetCustomerData"));
                DataTable customerData = DbContext.SC9L30304.GetCustomerData(ck.KaisyaCd, ck.TenpoCd, rttCd/*, kaotutiCds*/);
                Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, FUNC_ID + "-GetCustomerData"));

                var customerList = new List<L30304_Visitor>();
                if (teicyaMaster.Rows.Count > 0)
                {
                    //CommonUtil.SetDTOListValueFromDataTable(customerList, customerData);
                    for (int i = 0; i < customerData.Rows.Count; i++)
                    {
                        L30304_Visitor customer = new L30304_Visitor();
                        customer.mjSkaoimg = customerData.Rows[i]["MJ_SKAOIMG"].ToString();
                        customer.kbZokugara = ConfigureRelationship(customerData.Rows[i]["KB_ZOKUGARA"].ToString());
                        customer.cdDrink = customerData.Rows[i]["CD_DRINK"].ToString();
                        customerList.Add(customer);
                    }
                }

                // テーブルNoの取得

                model.DrinkData = drinkData.ToArray();
                model.VisitorData = customerList.ToArray();
                model.Result = ReturnCode.SUCCESS;
            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateSequenceErrMsg(FUNC_ID, UserId, ReturnCode.ERR_SEQUENCE, ex));
            }
            return model;
        }

        /// <summary>
        /// 続柄の設定
        /// </summary>
        /// <param name="zokugara">続柄区分</param>
        /// <returns>続柄名称</returns>
        private String ConfigureRelationship(string zokugara)
        {
            string relationship = "";
            switch (zokugara) // TODO: L2の定数で実装されると考えられる
            {
                case "0":
                    relationship = "ご本人";
                    break;
                case "1":
                    relationship = "配偶者";
                    break;
                case "2":
                    relationship = "お子様";
                    break;
                case "3":
                    relationship = "ご両親";
                    break;
                case "4":
                    relationship = "ご友人";
                    break;
                default:
                    relationship = "その他";
                    break;
            }
            return relationship;
        }
        #endregion
    }
}

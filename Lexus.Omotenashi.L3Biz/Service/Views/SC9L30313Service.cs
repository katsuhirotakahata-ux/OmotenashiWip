using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.IO;
using System.Runtime.Serialization.Json;
using System.Text;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.DTO;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Service.Interface.Views;
using Lexus.Omotenashi.L3Biz.Service.Views;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.Common;


namespace Lexus.Omotenashi.L3Biz.Service
{
    public partial class L3ServiceContext
    {
        private ISC9L30313Service _SC9L30313 = null;

        public ISC9L30313Service SC9L30313
        {
            get { return _SC9L30313 ?? (_SC9L30313 = new SC9L30313Service((L3ServiceContext)this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3Biz.Service.Views
{
    /// <summary>
    /// 車両検索結果一覧画面のサービス
    /// </summary>
    public class SC9L30313Service : BaseService<L3ServiceContext, L3DbAccessContext>, ISC9L30313Service
    {

        #region 定数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "SC9L30313";
        #endregion

        #region 変数
        #endregion

        #region コンストラクタ/初期設定
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext">サービスコンテキスト</param>
        public SC9L30313Service(L3ServiceContext serviceContext) : base(serviceContext)
        {
        }
        #endregion

        #region 共通処理
        /// <summary>
        /// 共通パラメータのチェック
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        private bool IsCmnParameter(CommonKey cmnkey)
        {
            bool err = true;

            // 会社コード
            if (Util.IsNullOrEmpty(cmnkey.KaisyaCd, true))
                err = false;

            // 店舗コード
            if (Util.IsNullOrEmpty(cmnkey.TenpoCd, true))
                err = false;

            return err;
        }
        #endregion

        #region 飲み物マスタ取得
        /// <summary>
        /// 飲み物マスタを取得する(表示用)
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>表示飲み物マスタリスト</returns>
        public L30313_DrinkData GetTeicyaMasterDisp(CommonKey cmnkey) 
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            // 表示用の飲み物マスタを取得する
            L30313_DrinkData drinkList = GetTeicyaMaster(cmnkey, false);

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return drinkList;
        }

        /// <summary>
        /// 飲み物マスタを取得する(全て)
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>表示飲み物マスタリスト</returns>
        public L30313_DrinkData GetTeicyaMasterAll(CommonKey cmnkey)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            // DB全ての飲み物マスタを取得する
            L30313_DrinkData drinkList = GetTeicyaMaster(cmnkey, true);

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return drinkList;
        }

        /// <summary>
        /// 飲み物マスタを取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>表示飲み物マスタリスト</returns>
        private L30313_DrinkData GetTeicyaMaster(CommonKey cmnkey, bool scopeAll)
        {
            L30313_DrinkData drinkList = new L30313_DrinkData();
            drinkList.Result = ReturnCode.ERR_SEQUENCE;
            
            // 必須項目の入力があるか確認する
            if (!IsCmnParameter(cmnkey))
            {
                drinkList.Result = ReturnCode.ERR_ARG;
                return drinkList;
            }

            try {

                DataTable dt = null;
                Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetTeicyaMaster", (scopeAll == true ? "All" : "Part")));
                dt = this.DbContext.SC9L30313.GetTeicyaMaster(cmnkey.KaisyaCd, cmnkey.TenpoCd, scopeAll);
                Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, FUNC_ID + "-GetTeicyaMaster", (scopeAll == true ? "All" : "Part")));

                // DataTableから詰め替える
                var wDrinkList = new List<L30313_Drink>(0);
                if (dt.Rows.Count > 0)
                {
                    CommonUtil.SetDTOListValueFromDataTable(wDrinkList, dt);
                }

                drinkList.DrinkList = wDrinkList.ToArray();
                drinkList.Result = ReturnCode.SUCCESS;
            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateSequenceErrMsg(FUNC_ID, UserId, ReturnCode.ERR_SEQUENCE, ex));
            }

            return drinkList;
        }
        #endregion

        #region マスタ登録取得
        /// <summary>
        /// 飲み物マスタへ登録する
        /// </summary>
        /// <param name="JsonDrinkList">マスタに登録するドリンクリスト</param>
        /// <returns>表示飲み物マスタリスト</returns>
        public int RegistDrinkMaster(CommonKey cmnkey, string JsonDrinkList)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            // 登録する飲み物マスタをJsonからキャストする
            DataContractJsonSerializer serializer = new DataContractJsonSerializer(typeof(L30313_REGIST_DRINK[]));
            byte[] bytes = Encoding.UTF8.GetBytes(JsonDrinkList);
            MemoryStream ms = new MemoryStream(bytes);
            L30313_REGIST_DRINK[] infoc = (L30313_REGIST_DRINK[])serializer.ReadObject(ms);


            DbTransaction txn = null;
            try 
            {
                DbContext.Connection.Open();
                txn = DbContext.Connection.BeginTransaction();

                // 既存の呈茶マスタの取得
                DataTable dt = null;
                Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetTeicyaMasterAll"));
                dt = this.DbContext.SC9L30313.GetTeicyaMaster(cmnkey.KaisyaCd, cmnkey.TenpoCd, true, txn);
                Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, FUNC_ID + "-GetTeicyaMasterAll"));

                DateTime now = DateTime.Now;

                // 呈茶マスタの削除フラグを立てる
                UpdateTeicyaMasterKbnDelete(cmnkey, now, txn);

                // DB側の呈茶マスタとの比較
                for (var i = 0; i < infoc.Length; i++)
                {
                    var listData = infoc[i].drinkName;
                    var j = 0;
                    for (j = 0; j < dt.Rows.Count; j++)
                    {
                        var dbData = dt.Rows[j][1];
                        // ドリンク名が一致した場合
                        if(listData.Equals(dbData))
                        {
                            // ドリンク情報の更新
                            UpdateTeicyaMaster(cmnkey, infoc[i], dt.Rows[j][0].ToString(), now, txn);
                            break;
                        }
                    }
                    // ドリンク名が一致せず繰り返し処理を終えた場合
                    if (j == dt.Rows.Count)
                    {
                        // ドリンクIDの最大値を取得
                        Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetMaxTeicyaMasterSeqNo"));
                        DataTable seq = this.DbContext.SC9L30313.GetMaxTeicyaMasterSeqNo(FUNC_ID, cmnkey.KaisyaCd, cmnkey.TenpoCd, txn);
                        Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, FUNC_ID + "-GetMaxTeicyaMasterSeqNo"));
                        string drinkCd = "";

                        if (listData != "呈茶不要")
                        {
                            // ドリンクIDの最大値 + 1を設定
                            drinkCd = String.Format("{0:D2}", int.Parse(seq.Rows[0][0].ToString()) + 1);
                        }
                        else
                        {
                            // ドリンクIDの最大値
                            drinkCd = String.Format("{0:D2}", int.Parse(seq.Rows[0][0].ToString()));
                        }
                        // ドリンク情報の登録
                        InsertTeicyaMaster(cmnkey, infoc[i], drinkCd, now, txn);
                    }
                }
                txn.Commit();
                DbContext.Connection.Close();
            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateSequenceErrMsg(FUNC_ID, UserId, ReturnCode.ERR_SEQUENCE, ex));
                if (txn != null)
                    txn.Rollback();
                return ReturnCode.ERR_SEQUENCE;
            }

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return ReturnCode.SUCCESS;
        }

        /// <summary>
        /// 既存の呈茶マスタの削除フラグを立てる
        /// </summary>
        /// <param name="cmnkey">共通キークラス</param>
        /// <param name="now">現在時刻</param>
        /// <param name="txn">トランザクション</param>
        private void UpdateTeicyaMasterKbnDelete(CommonKey cmnkey, DateTime now, DbTransaction txn)
        {
            var updateData = new DrinkM_DTO(FUNC_ID, UserId);
            // 更新対象
            updateData.DtKosin = now;
            updateData.KbDelete = L3Constant.DB.KB_DELETE.DELETE;
            // 更新条件
            updateData.CdKaisya = cmnkey.KaisyaCd;
            updateData.CdTenpo = cmnkey.TenpoCd;

            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-UpdateTeicyaMasterKbnDelete"));
            DbContext.Update<DrinkM_DTO>(updateData, false, DbContext.TransactionHolder.Transaction);
            Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, FUNC_ID + "-UpdateTeicyaMasterKbnDelete"));
        }

        /// <summary>
        /// 既存飲み物の更新
        /// </summary>
        /// <param name="cmnkey">共通キークラス</param>
        /// <param name="infoc">飲み物情報</param>
        /// <param name="drinkCd">飲み物ID</param>
        /// <param name="now">現在時刻</param>
        /// <param name="txn">トランザクション</param>
        private void UpdateTeicyaMaster(CommonKey cmnkey, L30313_REGIST_DRINK infoc, string drinkCd, DateTime now, DbTransaction txn)
        {
            var updateData = new DrinkM_DTO(FUNC_ID, UserId);
            // 更新対象
            updateData.KbDisp = infoc.dispEnable;
            updateData.KbOrder = infoc.dispNo;
            updateData.DtKosin = now;
            updateData.KbDelete = L3Constant.DB.KB_DELETE.NO_DELETE;
            
            // 更新条件
            updateData.CdKaisya = cmnkey.KaisyaCd;
            updateData.CdTenpo = cmnkey.TenpoCd;
            updateData.CdDrink = drinkCd;

            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-UpdateTeicyaMaster"));
            DbContext.Update<DrinkM_DTO>(updateData, false, DbContext.TransactionHolder.Transaction);
            Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, FUNC_ID + "-UpdateTeicyaMaster"));
        }

        /// <summary>
        /// 新しい飲み物の追加
        /// </summary>
        /// <param name="cmnkey">共通キークラス</param>
        /// <param name="infoc">飲み物情報</param>
        /// <param name="drinkCd">飲み物ID</param>
        /// <param name="now">現在時刻</param>
        /// <param name="txn">トランザクション</param>
        private void InsertTeicyaMaster(CommonKey cmnkey, L30313_REGIST_DRINK infoc, string drinkCd, DateTime now, DbTransaction txn)
        {
            var insertData = new DrinkM_DTO(FUNC_ID, UserId);
            insertData.CdKaisya = cmnkey.KaisyaCd;
            insertData.CdTenpo = cmnkey.TenpoCd;
            insertData.CdDrink = drinkCd;
            insertData.MjDname = infoc.drinkName;
            insertData.KbDisp = infoc.dispEnable;
            insertData.KbOrder = infoc.dispNo;
            insertData.DtSakusei = now;
            insertData.DtKosin = now;
            insertData.KbDelete = L3Constant.DB.KB_DELETE.NO_DELETE;

            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-InsertTeicyaMaster"));
            DbContext.Insert<DrinkM_DTO>(insertData, false, DbContext.TransactionHolder.Transaction);
            Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, FUNC_ID + "-InsertTeicyaMaster"));
        }

        #endregion
    }
}

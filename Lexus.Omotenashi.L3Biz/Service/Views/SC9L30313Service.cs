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
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.Common;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30313;

namespace Lexus.Omotenashi.L3Biz.Service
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


        #region 呈茶マスタ関連
        /// <summary>
        /// PC用ドリンク名最大バイト数
        /// </summary>
        private readonly int PC_DRINK_LENGTH = 32;  

        /// <summary>
        /// WATCH用ドリンク名最大バイト数
        /// </summary>
        private readonly int WATCH_DRINK_LENGTH = 12;

        /// <summary>
        /// エラー無し
        /// </summary>
        private readonly int DRINK_SUCCESS = 0;

        /// <summary>
        /// PC用ドリンク名称文字数超過
        /// </summary>
        private readonly int DRINK_PC_OVER_LENGTH = 11;

        /// <summary>
        /// PC用ドリンク名称不正文字
        /// </summary>
        private readonly int DRINK_PC_INVALID_CHAR = 12;

        /// <summary>
        /// WATCH用ドリンク名称文字数超過
        /// </summary>
        private readonly int DRINK_WATCH_OVER_LENGTH = 21;

        /// <summary>
        /// WATCH用ドリンク名称不正文字
        /// </summary>
        private readonly int DRINK_WATCH_INVALID_CHAR = 22;
        #endregion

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
        private void IsParameter(CommonKey cmnkey)
        {
            // 会社コード
            if (Util.IsNullOrEmpty(cmnkey.KaisyaCd, true))
                throw new ArgumentException("Argment Err (kaisyaCd)");

            // 店舗コード
            if (Util.IsNullOrEmpty(cmnkey.TenpoCd, true))
                throw new ArgumentException("Argment Err (tenpoCd)");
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
            // 必須項目の確認
            IsParameter(cmnkey);

            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, "GetTeicyaMaster", (scopeAll == true ? "All" : "Part")));
            List<SC9L30313_DTO> List = this.DbContext.SC9L30313.GetTeicyaMaster(cmnkey.KaisyaCd, cmnkey.TenpoCd, scopeAll);

            // データをモデル詰め替える
            L30313_DrinkData drinkList = new L30313_DrinkData();
            drinkList.SetRepository(List);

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

            // 必須項目の確認
            IsParameter(cmnkey);

            // 既存の呈茶マスタの取得
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, "GetTeicyaMasterAll"));
            List<SC9L30313_DTO> List = this.DbContext.SC9L30313.GetTeicyaMaster(cmnkey.KaisyaCd, cmnkey.TenpoCd, true);

            DateTime now = DateTime.Now;

            // 呈茶マスタの削除フラグを立てる
            UpdateTeicyaMasterKbnDelete(cmnkey, now);

            // DB側の呈茶マスタとの比較
            int i, j = 0;
            for (i = 0; i < infoc.Length; i++)
            {
                var listData = infoc[i].drinkName.Trim();
                for (j = 0; j < List.Count; j++)
                {
                    // ドリンク名が一致した場合
                    if(listData.Equals(List[j].drinkName))
                    {
                        // ドリンク情報の更新
                        UpdateTeicyaMaster(cmnkey, infoc[i], List[j].cdDrink, now);
                        break;
                    }
                }
                // ドリンク名が一致せず繰り返し処理を終えた場合
                if (j == List.Count)
                {
                    // ドリンクIDの最大値を取得
                    Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, "GetMaxTeicyaMasterSeqNo"));
                    int seq = this.DbContext.SC9L30313.GetMaxTeicyaMasterSeqNo(FUNC_ID, cmnkey.KaisyaCd, cmnkey.TenpoCd);
                    Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, "GetMaxTeicyaMasterSeqNo"));

                    if (listData != "呈茶不要")
                        seq ++;
                    
                    // ドリンク情報の登録
                    InsertTeicyaMaster(cmnkey, infoc[i], String.Format("{0:D2}", seq), now);
                }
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
        private void UpdateTeicyaMasterKbnDelete(CommonKey cmnkey, DateTime now)
        {
            var updateData = new DrinkM_DTO(FUNC_ID, UserId);
            // 更新対象
            updateData.DtKosin = now;
            updateData.KbDelete = L3Constant.DB.KB_DELETE.DELETE;
            // 更新条件
            updateData.CdKaisya = cmnkey.KaisyaCd;
            updateData.CdTenpo = cmnkey.TenpoCd;

            DbContext.Update<DrinkM_DTO>(updateData, false, DbContext.TransactionHolder.Transaction);
        }

        /// <summary>
        /// 既存飲み物の更新
        /// </summary>
        /// <param name="cmnkey">共通キークラス</param>
        /// <param name="infoc">飲み物情報</param>
        /// <param name="drinkCd">飲み物ID</param>
        /// <param name="now">現在時刻</param>
        /// <param name="txn">トランザクション</param>
        private void UpdateTeicyaMaster(CommonKey cmnkey, L30313_REGIST_DRINK infoc, string drinkCd, DateTime now)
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

            DbContext.Update<DrinkM_DTO>(updateData, false, DbContext.TransactionHolder.Transaction);
        }

        /// <summary>
        /// 新しい飲み物の追加
        /// </summary>
        /// <param name="cmnkey">共通キークラス</param>
        /// <param name="infoc">飲み物情報</param>
        /// <param name="drinkCd">飲み物ID</param>
        /// <param name="now">現在時刻</param>
        /// <param name="txn">トランザクション</param>
        private void InsertTeicyaMaster(CommonKey cmnkey, L30313_REGIST_DRINK infoc, string drinkCd, DateTime now)
        {
            var insertData = new DrinkM_DTO(FUNC_ID, UserId);
            insertData.CdKaisya = cmnkey.KaisyaCd;
            insertData.CdTenpo = cmnkey.TenpoCd;
            insertData.CdDrink = drinkCd;
            insertData.MjDname = infoc.drinkName;
            insertData.MjDnameAW = infoc.drinkNameAW;
            insertData.KbDisp = infoc.dispEnable;
            insertData.KbOrder = infoc.dispNo;
            insertData.DtSakusei = now;
            insertData.DtKosin = now;
            insertData.KbDelete = L3Constant.DB.KB_DELETE.NO_DELETE;

            DbContext.Insert<DrinkM_DTO>(insertData, false, DbContext.TransactionHolder.Transaction);
        }

        /// <summary>
        /// 入力文字列チェック
        /// </summary>
        /// <param name="drinkNamePC">PC用ドリンク名</param>
        /// <param name="drinkNameWatch">Watch用ドリンク名</param>
        /// <returns>0:OK 11:PC文字数NG 12:PC不正文字 21:Watch文字数NG 22:Watch不正文字 </returns>
        public int CheckinputDrinkName(string drinkNamePC, string drinkNameWatch)
        {
            #region 文字数チェック 
            Encoding sjisEnc = Encoding.GetEncoding("Shift_JIS");

            //文字数チェック PC
            if (sjisEnc.GetByteCount(drinkNamePC) > PC_DRINK_LENGTH)
            {
                return DRINK_PC_OVER_LENGTH;
            }

            //文字数チェック Watch
            if (sjisEnc.GetByteCount(drinkNameWatch) > WATCH_DRINK_LENGTH)
            {
                return DRINK_WATCH_OVER_LENGTH;
            }

            #endregion

            #region 不正文字列チェック
            // ドリンク名称（PC用）の不正文字チェック
            string[] badCharsPCs = new string[drinkNamePC.Length];
            if (Validator.IsShiftJIS(drinkNamePC, out badCharsPCs) == false)
            {
                // 不正文字を文字列に変換する
                foreach (var data in badCharsPCs)
                {
                    byte[] resultBytes = Encoding.UTF8.GetBytes(data);
                    Log.Error(String.Format("  *** 呈茶ドリンク名(PC) 不正文字列  ***  badCharsPC:{0}", string.Join(",", resultBytes)));
                }
                return DRINK_PC_INVALID_CHAR;
            }

            // ドリンク名称（Watch用）の不正文字チェック
            string[] badCharsWatchs = new string[drinkNameWatch.Length];
            if (Validator.IsShiftJIS(drinkNameWatch, out badCharsWatchs) == false)
            {
                // 不正文字を文字列に変換する
                foreach (var data in badCharsWatchs)
                {
                    byte[] resultBytes = Encoding.UTF8.GetBytes(data);
                    Log.Error(String.Format(" *** 呈茶ドリンク名(Watch) 不正文字列 *** badCharsWatch:{0}", string.Join(",", badCharsWatchs)));
                }
                return DRINK_WATCH_INVALID_CHAR;
            }
            #endregion 

            return DRINK_SUCCESS;
        }

        #endregion
    }
}

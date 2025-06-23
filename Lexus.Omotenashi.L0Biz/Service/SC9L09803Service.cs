using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Diagnostics;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class SC9L09803Service : BaseService<L0ServiceContext, L0DbAccessContext>, ISC9L09803Service
    {
        #region 定数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "SC9L09803";

        /// <summary>
        /// 正常終了
        /// </summary>
        public const int SUCCESS = 0;

        #endregion

        #region スタッフ行動設定関連
        /// <summary>
        /// スタッフ活動名最大バイト数
        /// </summary>
        private readonly int ACTION_NAME_LENGTH = 20;

        /// <summary>
        /// エラー無し
        /// </summary>
        private readonly int ACTION_SUCCESS = 0;

        /// <summary>
        /// スタッフ行動名称文字数超過
        /// </summary>
        private readonly int ACTION_NAME_OVER_LENGTH = 11;

        /// <summary>
        /// スタッフ行動名称不正文字
        /// </summary>
        private readonly int ACTION_NAME_INVALID_CHAR = 12;

        #endregion

        #region 変数
        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public SC9L09803Service(L0ServiceContext context)
            : base(context)
        {
        }
        #endregion

        #region 共通処理
        /// <summary>
        /// Null、空文字チェック
        /// </summary>
        /// <param name="str">対象文字列</param>
        /// <param name="isTrim">対象文字列をトリムしてからチェックするかどうか</param>
        /// <returns>Null、空文字の場合：true／それ以外：false</returns>
        public static bool IsNullOrEmpty(string str, bool isTrim = false)
        {
            var target = str;
            if (target == null)
            {
                return true;
            }

            if (isTrim)
            {
                target = target.Trim();
            }
            return (target == string.Empty);
        }

        /// <summary>
        /// 共通パラメータのチェック
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        private void IsParameter(CommonParameter cp)
        {
            // 会社コード
            if (IsNullOrEmpty(cp.cdKaisya, true))
                throw new ArgumentException("Argment Err (cdKaisya)");

            // 店舗コード
            if (IsNullOrEmpty(cp.cdTenpo, true))
                throw new ArgumentException("Argment Err (cdTenpo)");
        }
        #endregion

        #region スタッフ行動マスタ取得
        /// <summary>
        /// スタッフ行動マスタを取得する(表示用)
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>表示スタッフ行動マスタリスト</returns>
        public L09803_ActionData GetActionMaserDisp(CommonParameter cp)
        {
            L09803_ActionData actionList = new L09803_ActionData();

            // パラメータチェック
            IsParameter(cp);

            // 表示用のスタッフ行動マスタを取得する
            actionList = GetActionMaster(cp);

            return actionList;
        }

        /// <summary>
        /// スタッフ行動マスタを取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>表示スタッフ行動マスタリスト</returns>
        private L09803_ActionData GetActionMaster(CommonParameter cp)
        {
            // スタッフ行動マスタのDTOを取得
            List<SC9L09803DTO> List = this.DbContext.SC9L09803Repository.GetActionMaster(cp.cdKaisya, cp.cdTenpo);

            // データをモデルに詰める
            L09803_ActionData actionList = new L09803_ActionData();

            actionList.SetRepository(List);
            
            return actionList;
        }


        #endregion

        #region 削除行動無害化

        /// <summary>
        /// 削除対象の行動を行っているスタッフに対して「出勤」を設定する
        /// </summary>
        /// <param name="JsonDrinkList">マスタに登録するスタッフ行動リスト</param>
        /// <returns>表示スタッフ行動マスタリスト</returns>
        public int CancelScStaffAction(CommonParameter cp, string JsonDelActionList)
        {
            // 登録するスタッフ行動マスタをJsonからキャストする
            DataContractJsonSerializer serializer = new DataContractJsonSerializer(typeof(List<string>));
            byte[] bytes = Encoding.UTF8.GetBytes(JsonDelActionList);
            MemoryStream ms = new MemoryStream(bytes);
            List<string> infoc = (List<string>)serializer.ReadObject(ms);

            // 必須項目の確認
            IsParameter(cp);

            // 削除された行動が1つ以上ある場合
            if (infoc.Count > 0)
            {
                // SCスタッフ行動の変更
                DbContext.SC9L09803Repository.CancelScStaffAction(cp.cdKaisya, cp.cdTenpo, infoc);
            }

            return SUCCESS;

        }

        #endregion

        #region マスタ登録

        /// <summary>
        /// スタッフ行動マスタへ登録する
        /// </summary>
        /// <param name="JsonDrinkList">マスタに登録するスタッフ行動リスト</param>
        /// <returns>表示スタッフ行動マスタリスト</returns>
        public int RegistActionMaster(CommonParameter cp, string JsonActionList)
        {

            // 登録するスタッフ行動マスタをJsonからキャストする
            DataContractJsonSerializer serializer = new DataContractJsonSerializer(typeof(L09803_REGIST_ACTION[]));
            byte[] bytes = Encoding.UTF8.GetBytes(JsonActionList);
            MemoryStream ms = new MemoryStream(bytes);
            L09803_REGIST_ACTION[] infoc = (L09803_REGIST_ACTION[])serializer.ReadObject(ms);

            // 必須項目の確認
            IsParameter(cp);

            DateTime now = DateTime.Now;

            // スタッフ行動マスタの削除
            DbContext.SC9L09803Repository.DeleteActionMaster(cp.cdKaisya, cp.cdTenpo);

            // 使用済みスタッフ行動区分
            var ids = infoc.Where(f => f.actionCode.Length == 2).Select(e => e.actionCode).ToList();

            // スタッフ行動情報の登録
            foreach (var i in infoc)
            {
                if (i.actionCode.StartsWith("ADDED"))
                {
                    // 追加行にスタッフ行動区分を割り振り
                    var diff = Enumerable.Except(Enumerable.Range(1, 99).Select(d => d.ToString("00")), ids);
                    i.actionCode = diff.Min();
                    ids.Add(i.actionCode);   // 新たに割り振ったIDをリストに追加
                }
                InsertActionMaster(cp, i, i.actionCode, now);
            }

            return SUCCESS;
        }

        /// <summary>
        /// 新しいスタッフ行動区分の追加
        /// </summary>
        /// <param name="cmnkey">共通キークラス</param>
        /// <param name="infoc">スタッフ行動情報</param>
        /// <param name="drinkCd">スタッフ行動区分</param>
        /// <param name="now">現在時刻</param>
        /// <param name="txn">トランザクション</param>
        private void InsertActionMaster(CommonParameter cp, L09803_REGIST_ACTION infoc, string kbAction, DateTime now)
        {
            var insertData = new StaffActionMasterDTO(FUNC_ID, UserId);
            insertData.hanbaitenCd = this.ServiceContext.HanbaitenCd;
            insertData.CdKaisya = cp.cdKaisya;
            insertData.CdTenpo = cp.cdTenpo;
            insertData.KbAction = kbAction;
            insertData.MjAction = infoc.actionName;
            insertData.KbColor = infoc.colorCode;
            insertData.KbUsed = "1";
            insertData.NoOrder = infoc.dispNo;
            insertData.KbDetail1 = null;
            insertData.KbDetail2 = infoc.detail2Enable;
            insertData.DtSakusei = now;
            insertData.DtKosin = now;

            DbContext.Insert<StaffActionMasterDTO>(insertData, false, DbContext.TransactionHolder.Transaction);
        }

        /// <summary>
        /// 入力文字列チェック
        /// </summary>
        /// <param name="actionName">スタッフ行動名</param>
        /// <returns>0:OK 11:文字数NG 12:不正文字</returns>
        public int CheckinputActionName(string actionName)
        {
            #region 文字数チェック
            Encoding sjisEnc = Encoding.GetEncoding("Shift_JIS");

            //文字数チェック スタッフ行動名称
            if (sjisEnc.GetByteCount(actionName) > ACTION_NAME_LENGTH)
            {
                return ACTION_NAME_OVER_LENGTH;
            }

            #endregion

            #region 不正文字列チェック
            // スタッフ行動名称の不正文字チェック
            string[] badCharsPCs = new string[actionName.Length];
            if (Validator.IsShiftJIS(actionName, out badCharsPCs) == false)
            {
                // 不正文字を文字列に変換する
                foreach (var data in badCharsPCs)
                {
                    byte[] resultBytes = Encoding.UTF8.GetBytes(data);
                    Log.Error(String.Format("  *** スタッフ活動名 不正文字列  ***  badChars:{0}", string.Join(",", resultBytes)));
                }
                return ACTION_NAME_INVALID_CHAR;
            }
            #endregion

            return ACTION_SUCCESS;
        }

        #endregion
    }
}

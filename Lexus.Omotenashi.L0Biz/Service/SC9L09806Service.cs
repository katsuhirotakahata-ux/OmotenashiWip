using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Service
{
    /// <summary>
    /// SC9L09806_メモ設定画面サービス
    /// </summary>
    public class SC9L09806Service : BaseService<L0ServiceContext, L0DbAccessContext>, ISC9L09806Service
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public SC9L09806Service(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        #endregion

        #region 公開関数

        /// <summary>
        /// メモ情報リスト取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>メモ情報リスト</returns>
        public List<SC9L09806MemoInformation> GetMemoInformationList(string cdKaisya, string cdTenpo)
        {
            DataTable memoInfo = this.DbContext.SC9L09806.GetMemoInfoList(cdKaisya, cdTenpo);

            List<SC9L09806MemoInformation> list = new List<SC9L09806MemoInformation>();

            if (memoInfo.Rows.Count > 0)
            {
                CommonUtil.SetDTOListValueFromDataTable(list, memoInfo);

                foreach (var item in list)
                {
                    item.KbDataType = "0";
                    if (string.IsNullOrEmpty(item.MjValue))
                    {
                        item.MjValue = string.Empty;
                    }
                }
            }

            return list;
        }
        
        /// <summary>
        /// メモ情報をマスタより削除する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="targetList">削除対象のリスト</param>
        public void DeleteMemoInfo(string cdKaisya, string cdTenpo, List<SC9L09806MemoInformation> targetList)
        {
            if (targetList == null || !targetList.Any())
            {
                return;
            }

            foreach (var item in targetList)
            {
                if (string.IsNullOrWhiteSpace(item.CdMousi))
                {
                    continue;
                }

                // 申し送り入力マスタを削除
                DbContext.SC9L09806.DeleteMemoMaster(cdKaisya, cdTenpo, item.CdMousi);

                // 申し送りリストを更新(固定選択項目をフリー項目へ変更)
                DbContext.SC9L09806.ChangeFreeItemMemoList(cdKaisya, cdTenpo, item.CdMousi);
            }
        }

        /// <summary>
        /// メモ情報を各種マスタへ作成/更新する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="targetList">削除対象のリスト</param>
        public void CreateAndUpdateMemoInfo(string cdKaisya, string cdTenpo, List<SC9L09806MemoInformation> targetList)
        {
            if (targetList == null || !targetList.Any())
            {
                return;
            }

            bool isCreate = false;
            foreach (var item in targetList)
            {
                isCreate = false;
                if (string.IsNullOrWhiteSpace(item.CdMousi) && item.KbDataType != "1")
                {
                    // 新規追加以外でご用命コードが未指定の場合は処理しない。
                    continue;
                }
                else if (string.IsNullOrWhiteSpace(item.CdMousi) && item.KbDataType == "1")
                {
                    // 新規追加の場合
                    isCreate = true;
                }
                else
                {
                    // メモマスタの存在チェック
                    TransferOfMasterDTO mstData =
                        this.DbContext.TransferOfMaster.GetTransferOfMaster(cdKaisya, cdTenpo, item.CdMousi);

                    if (mstData == null)
                    {
                        isCreate = true;
                    }
                }

                if (isCreate)
                {
                    // 作成
                    string cdMousi = DbContext.SC9L09806.GetMemoCode(cdKaisya, cdTenpo);
                    DbContext.SC9L09806.CreateMemoMaster(cdKaisya, cdTenpo, cdMousi, item.MjValue, item.CdSort);
                }
                else
                {
                    // 更新
                    DbContext.SC9L09806.UpdateMemoMaster(cdKaisya, cdTenpo, item.CdMousi, item.MjValue, item.CdSort);
                }
            }

        }
        
        #endregion

        #region 非公開関数

        #endregion
    }
}

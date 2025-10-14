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
    /// SC9L09805_ご用命設定画面サービス
    /// </summary>
    public class SC9L09805Service : BaseService<L0ServiceContext, L0DbAccessContext>, ISC9L09805Service
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public SC9L09805Service(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        #endregion

        #region 公開関数

        /// <summary>
        /// ご用命情報リスト取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>ご用命情報リスト</returns>
        public List<SC9L09805GoyomeiInformation> GetGoyomeiInformationList(string cdKaisya, string cdTenpo)
        {
            // ご用命情報取得
            DataTable goyoumeiInfo = this.DbContext.SC9L09805.GetGoyoumeiInfoList(cdKaisya, cdTenpo);

            List<SC9L09805GoyomeiInformation> list = new List<SC9L09805GoyomeiInformation>();

            if (goyoumeiInfo.Rows.Count > 0)
            {
                CommonUtil.SetDTOListValueFromDataTable(list, goyoumeiInfo);
            }

            foreach (var item in list)
            {
                item.KbDataType = "0";
                if (string.IsNullOrEmpty(item.MjValue))
                {
                    item.MjValue = string.Empty;
                }
            }

            return list;
        }

        /// <summary>
        /// ご用命情報をマスタより削除する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="targetList">削除対象のリスト</param>
        public void DeleteGoyoumeiInfo(string cdKaisya, string cdTenpo, List<SC9L09805GoyomeiInformation> targetList)
        {
            if (targetList == null || !targetList.Any())
            {
                return;
            }

            foreach (var item in targetList)
            {
                if (string.IsNullOrWhiteSpace(item.CdGoyomei))
                {
                    continue;   
                }

                // ご用命入力補助マスタを削除
                DbContext.SC9L09805.DeleteGoyoumeiMaster(cdKaisya, cdTenpo, item.CdGoyomei);

                // ご用命リストを更新(固定選択項目をフリー項目へ変更)
                DbContext.SC9L09805.ChangeFreeItemGoyoumeiList(cdKaisya, cdTenpo, item.CdGoyomei);

                // ご用命集約情報更新(全体)
                this.ServiceContext.GoyomeiService.UpdateGoyomeiAggregation(cdKaisya, cdTenpo);
            }
        }

        /// <summary>
        /// ご用命情報を各種マスタへ作成/更新する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="targetList">削除対象のリスト</param>
        public void CreateAndUpdateGoyoumeiInfo(string cdKaisya, string cdTenpo, List<SC9L09805GoyomeiInformation> targetList)
        {
            if (targetList == null)
            {
                return;
            }

            bool isCreate = false;
            foreach (var item in targetList)
            {
                isCreate = false;
                if (string.IsNullOrWhiteSpace(item.CdGoyomei) && item.KbDataType != "1")
                {
                    // 新規追加以外でご用命コードが未指定の場合は処理しない。
                    continue;
                }
                else if (string.IsNullOrWhiteSpace(item.CdGoyomei) && item.KbDataType == "1")
                {
                    // 新規追加の場合
                    isCreate = true;
                }
                else
                {
                    // ご用命マスタの存在チェック
                    GoyomeiMasterDTO mstData =
                        this.DbContext.GoyomeiMaster.GetGoyomeiMaster(cdKaisya, cdTenpo, item.CdGoyomei);

                    if (mstData == null)
                    {
                        isCreate = true;
                    }
                }

                if (isCreate)
                {
                    // 作成
                    string cdGyoumei = DbContext.SC9L09805.GetGoyoumeiCode(cdKaisya, cdTenpo);
                    DbContext.SC9L09805.CreateGoyoumeiMaster(cdKaisya, cdTenpo, cdGyoumei, item.MjValue, item.CdSort);
                }
                else
                {
                    // 更新
                    DbContext.SC9L09805.UpdateGoyoumeiMaster(cdKaisya, cdTenpo, item.CdGoyomei, item.MjValue, item.CdSort);
                }
            }
        }
        #endregion

        #region 非公開関数

        #endregion
    }
}

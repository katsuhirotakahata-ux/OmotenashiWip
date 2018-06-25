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
    /// SC9L09807_留意事項設定画面サービス
    /// </summary>
    public class SC9L09807Service : BaseService<L0ServiceContext, L0DbAccessContext>, ISC9L09807Service
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public SC9L09807Service(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        #endregion

        #region 公開関数

        /// <summary>
        /// 留意事項情報リスト取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>留意事項情報リスト</returns>
        public List<SC9L09807RyuuiInformation> GetRyuuiInformationList(string cdKaisya, string cdTenpo)
        {
            // ご用命情報取得
            DataTable ryuuiInfo = this.DbContext.SC9L09807.GetRyuuiInfoList(cdKaisya, cdTenpo);

            List<SC9L09807RyuuiInformation> list = new List<SC9L09807RyuuiInformation>();

            if (ryuuiInfo.Rows.Count > 0)
            {
                CommonUtil.SetDTOListValueFromDataTable(list, ryuuiInfo);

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
        /// 留意事項情報をマスタより削除する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="targetList">削除対象のリスト</param>
        public void DeleteRyuuiInfo(string cdKaisya, string cdTenpo, List<SC9L09807RyuuiInformation> targetList)
        {
            if (targetList == null || !targetList.Any())
            {
                return;
            }

            foreach (var item in targetList)
            {
                if (string.IsNullOrWhiteSpace(item.CdRyuui))
                {
                    continue;
                }

                // ご用命入力補助マスタを削除
                DbContext.SC9L09807.DeleteRyuuiMaster(cdKaisya, cdTenpo, item.CdRyuui);

                // ご用命リストを更新(固定選択項目をフリー項目へ変更)
                DbContext.SC9L09807.ChangeFreeItemOmotenashiRyuui(cdKaisya, cdTenpo, item.CdRyuui);
            }
        }

        /// <summary>
        /// 留意事項情報を各種マスタへ作成/更新する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="targetList">削除対象のリスト</param>
        public void CreateAndUpdateRyuuiInfo(string cdKaisya, string cdTenpo, List<SC9L09807RyuuiInformation> targetList)
        {
            if (targetList == null)
            {
                return;
            }

            bool isCreate = false;
            foreach (var item in targetList)
            {
                isCreate = false;
                if (string.IsNullOrWhiteSpace(item.CdRyuui) && item.KbDataType != "1")
                {
                    // 新規追加以外でご用命コードが未指定の場合は処理しない。
                    continue;
                }
                else if (string.IsNullOrWhiteSpace(item.CdRyuui) && item.KbDataType == "1")
                {
                    // 新規追加の場合
                    isCreate = true;
                }
                else
                {
                    // 留意事項マスタの存在チェック
                    CautionMasterDTO mstData =
                        this.DbContext.CautionMaster.GetCautionMaster(cdKaisya, cdTenpo, item.CdRyuui);

                    if (mstData == null)
                    {
                        isCreate = true;
                    }
                }

                if (isCreate)
                {
                    // 作成
                    string cdRyuui = DbContext.SC9L09807.GetRyuuiCode(cdKaisya, cdTenpo);
                    DbContext.SC9L09807.CreateRyuuiMaster(cdKaisya, cdTenpo, cdRyuui, item.MjValue, item.CdSort);
                }
                else
                {
                    // 更新
                    DbContext.SC9L09807.UpdateRyuuiMaster(cdKaisya, cdTenpo, item.CdRyuui, item.MjValue, item.CdSort);
                }
            }
        }
        #endregion

        #region 非公開関数

        #endregion
    }
}

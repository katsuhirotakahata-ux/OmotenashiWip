using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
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
    /// SC9L09802_表示時間設定
    /// </summary>
    public class SC9L09802Service : BaseService<L0ServiceContext, L0DbAccessContext>, ISC9L09802Service
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public SC9L09802Service(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        #endregion

        #region 公開関数

        /// <summary>
        /// 設定値一覧情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>設定値一覧</returns>
        public List<SC9L09802SettingListInfo> GetSettingListInfo(string cdKaisya, string cdTenpo)
        {
            // 設定値一覧情報を取得
            DataTable settingListInfo = this.DbContext.SC9L09802.GetSettingListInfo(cdKaisya, cdTenpo);

            List<SC9L09802SettingListInfo> list = new List<SC9L09802SettingListInfo>();

            if (settingListInfo.Rows.Count > 0)
            {
                CommonUtil.SetDTOListValueFromDataTable(list, settingListInfo);
            }

            return list;
        }

        /// <summary>
        /// 設定値マスタを更新
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="targetList">更新対象のリスト</param>
        public void UpdateSettingMaster(string cdKaisya, string cdTenpo, List<SC9L09802SettingMaster> targetList)
        {
            if (targetList == null)
            {
                return;
            }

            foreach (var item in targetList)
            {
                // 更新
                DbContext.SC9L09802.UpdateSettingMaster(cdKaisya, cdTenpo, item.CdGmblock, item.CdSetting, item.MjSetvalue);
            }
        }

        #endregion

        #region 非公開関数

        #endregion
    }
}

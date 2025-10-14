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
    /// SC9L09801_マスタメンテメニューサービス
    /// </summary>
    public class SC9L09801Service : BaseService<L0ServiceContext, L0DbAccessContext>, ISC9L09801Service
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public SC9L09801Service(L0ServiceContext serviceContext)
            : base(serviceContext)
        {

        }

        #endregion

        #region 公開関数

        /// <summary>
        /// マスタメンテメニューを取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>マスタメンテメニュー</returns>
        public List<SC9L09801MasterMaintMenu> GetMasterMaintMenu(string cdKaisya, string cdTenpo)
        {
            // マスタメンテメニュー取得
            DataTable masterMaintMenu = this.DbContext.SC9L09801.GetMasterMaintMenu(cdKaisya, cdTenpo);

            List<SC9L09801MasterMaintMenu> list = new List<SC9L09801MasterMaintMenu>();

            if (masterMaintMenu.Rows.Count > 0)
            {
                CommonUtil.SetDTOListValueFromDataTable(list, masterMaintMenu);
            }

            return list;
        }

        #endregion

        #region 非公開関数

        #endregion
    }
}

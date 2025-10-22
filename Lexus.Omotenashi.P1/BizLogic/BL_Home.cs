using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using OmotenashiPortalSite.DataAccess;
using OmotenashiPortalSite.Common;

namespace OmotenashiPortalSite.BizLogic
{
    public class BL_Home
    {
        #region 初期処理
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="baseBiz"></param>
        public BL_Home(BaseBizLogic baseBiz)
        {
            _bbl = baseBiz;
        }

        private BaseBizLogic _bbl;

        public BaseBizLogic bbl
        {
            set { this._bbl = value; }
            get { return this._bbl; }
        }
        #endregion

        #region 画面処理
        /// <summary>
        /// お知らせ一覧を取得
        /// </summary>
        /// <returns>お知らせ一覧DT</returns>
        public DataTable GetOshiraseList()
        {
            DBA_Home dbaHome = new DBA_Home();
            DataTable dt = new DataTable();

            dt = dbaHome.GetOshiraseData(bbl.GetConnection);

            return dt;
        }



        #endregion
    }
}
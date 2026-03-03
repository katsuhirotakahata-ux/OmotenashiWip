using OmotenashiPortalSite.Common;
using OmotenashiPortalSite.DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace OmotenashiPortalSite.BizLogic
{
    public class BL_SC9P10102
    {
        #region 初期処理
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="baseBiz"></param>
        public BL_SC9P10102(BaseBizLogic baseBiz)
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
        /// お知らせ詳細情報を取得
        /// </summary>
        /// <returns>お知らせ一覧DT</returns>
        public DataTable GetShosai(string id)
        {
            DBA_SC9P10102 dbaSC9P10102 = new DBA_SC9P10102();
            DataTable dt = new DataTable();

            dt = dbaSC9P10102.GetShosai(bbl.GetConnection, id);

            return dt;
        }

        /// <summary>
        /// お知らせ詳細情報を取得
        /// </summary>
        /// <returns>お知らせ一覧DT</returns>
        public DataTable GetTenpFileData(string id)
        {
            DBA_SC9P10102 dbaSC9P10102 = new DBA_SC9P10102();
            DataTable dt = new DataTable();

            dt = dbaSC9P10102.GetTenpFileData(bbl.GetConnection, id);

            return dt;
        }

        #endregion
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using OmotenashiPortalSite.DataAccess;
using OmotenashiPortalSite.Common;

namespace OmotenashiPortalSite.BizLogic
{
    public class BL_DownloadManual
    {
        #region 初期処理
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="baseBiz"></param>
        public BL_DownloadManual(BaseBizLogic baseBiz)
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


        #region 処理
        /// <summary>
        /// ダウンロードファイル一覧を取得
        /// </summary>
        /// <returns>FAQ一覧DT</returns>
        public DataTable GetDownloadManualList()
        {
            DBA_DownloadManual dbaDownloadManualList = new DBA_DownloadManual();
            DataTable dt = new DataTable();

            dt = dbaDownloadManualList.GetDownloadManualListData(bbl.GetConnection);

            return dt;
        }

        #endregion

    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using OmotenashiPortalSite.DataAccess;
using OmotenashiPortalSite.Common;

namespace OmotenashiPortalSite.BizLogic
{
    public class BL_DownloadFileList
    {
        #region 初期処理
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="baseBiz"></param>
        public BL_DownloadFileList(BaseBizLogic baseBiz)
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
        public DataTable GetDownloadFileList()
        {
            DBA_DownloadFileList dbaDownloadFileList = new DBA_DownloadFileList();
            DataTable dt = new DataTable();

            dt = dbaDownloadFileList.GetDownloadFileListData(bbl.GetConnection);

            return dt;
        }

        #endregion

    }
}
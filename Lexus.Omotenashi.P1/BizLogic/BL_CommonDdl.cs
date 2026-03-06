using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using OmotenashiPortalSite.Common;
using OmotenashiPortalSite.DataAccess;

namespace OmotenashiPortalSite.BizLogic
{
    public class BL_CommonDdl
    {
        #region 初期処理
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="baseBiz"></param>
        public BL_CommonDdl(BaseBizLogic baseBiz)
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

        /// <summary>
        /// 通知分類を取得する
        /// </summary>
        /// <returns>通知分類</returns>
        public DataTable GetTUTIBUN()
        {
            DBA_CommonDdl dbaCommonDdl = new DBA_CommonDdl();
            DataTable dt = new DataTable();

            dt = dbaCommonDdl.GetTUTIBUN(bbl.GetConnection);

            return dt;
        }

        /// <summary>
        /// 送付先名の一覧を取得
        /// </summary>
        /// <returns>送付先名リスト</returns>
        public List<DropDownItem> GetSofusakiList()
        {
            DBA_CommonDdl dbaCommonDdl = new DBA_CommonDdl();

            return dbaCommonDdl.GetSofusakiList(bbl.GetConnection);
        }

        /// <summary>
        /// ファイル区分の一覧を取得
        /// </summary>
        /// <returns>ファイル区分名リスト</returns>
        public List<DropDownItem> GetFileKbn()
        {
            DBA_CommonDdl dbaCommonDdl = new DBA_CommonDdl();

            return dbaCommonDdl.GetFileKbn();
        }
    }
}
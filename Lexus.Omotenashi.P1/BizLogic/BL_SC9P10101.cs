using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using OmotenashiPortalSite.DataAccess;
using OmotenashiPortalSite.Common;

namespace OmotenashiPortalSite.BizLogic
{
    public class BL_SC9P10101
    {
        #region 初期処理
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="baseBiz"></param>
        public BL_SC9P10101(BaseBizLogic baseBiz)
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
        public DataTable GetOshiraseList(string cdHanbaiten, string cdKaisya, string cdSyain, string flgMidoku)
        {
            DBA_SC9P10101 dbaHome = new DBA_SC9P10101();
            DataTable dt = new DataTable();

            dt = dbaHome.GetOshiraseData(bbl.GetConnection, cdHanbaiten, cdKaisya, cdSyain, flgMidoku);

            return dt;
        }

        public Boolean InsertAccountInfo(TVWL704T pTVWL704T)
        {
            DBA_SC9P10101 dbaHome = new DBA_SC9P10101();
            Boolean result;

            result = dbaHome.InsertAccountData(bbl.GetConnection, pTVWL704T);

            return result;
        }

        public Boolean UpDateKidokuFlg(string cdHanbaiten, string cdKaisya, string cdSyain, string cdTuti, string kidokuFlg)
        {
            DBA_SC9P10101 dbaHome = new DBA_SC9P10101();
            Boolean result;

            result = dbaHome.UpDateKidokuFlg(bbl.GetConnection, cdHanbaiten, cdKaisya, cdSyain, cdTuti, kidokuFlg);

            return result;
        }

        #endregion
    }
}
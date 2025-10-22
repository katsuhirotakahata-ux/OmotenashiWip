using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using OmotenashiPortalSite.DataAccess;
using OmotenashiPortalSite.Common;

namespace OmotenashiPortalSite.BizLogic
{
    public class BL_Syosai
    {
        #region 初期処理
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="baseBiz"></param>
        public BL_Syosai(BaseBizLogic baseBiz)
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
        /// 通知情報を取得
        /// </summary>
        /// <param name="Tsuchi_Cd">通知コード</param>
        /// <returns>お知らせ一覧DT</returns>
        public DataTable GetTsuchiList(String Tsuchi_Cd)
        {
            DBA_Syosai dbaSyosai = new DBA_Syosai();
            DataTable dt = new DataTable();

            dt = dbaSyosai.GetTsuchiData(bbl.GetConnection, Tsuchi_Cd);

            return dt;
        }



        #endregion
    }
}
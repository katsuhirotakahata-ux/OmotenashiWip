using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Oracle.ManagedDataAccess.Client;
using System.Text;
using System.Configuration;

namespace OmotenashiPortalSite.Common
{
    public class BaseBizLogic
    {
        #region "メンバ変数"
        private OracleConnection _con;
        #endregion


        /// <summary>
        /// コンストラクタ
        /// </summary>
        public BaseBizLogic()
        {
            // コネクション設定
            SetConnection();
        }

        private BaseBizLogic _bbl;

        public BaseBizLogic bbl
        {
            set { this._bbl = value; }
            get { return this._bbl; }
        }


        #region "DB関連"
        public OracleConnection GetConnection
        {
            get { return this._con; }
        }

        /// <summary>
        /// コネクション設定
        /// </summary>
        private void SetConnection()
        {
            try
            {
                _con = new OracleConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString);
            }
            catch
            {
                // DB接続失敗

            }
        }

        #endregion

    }
}
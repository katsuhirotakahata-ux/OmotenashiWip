using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L1Biz.Service;
//using Lexus.Omotenashi.L1Biz.DTO;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.DTO;

namespace Lexus.Omotenashi.L1Web.Controllers
{
    public class BaseController<TModel> : Controller
    {
        #region 変数定義
        private TModel _model;                        // モデル
        private L1ServiceContext _context;            // サービスコンテキスト
        private LoginDTO _loginDTO;
        #endregion

        #region コンストラクタ
        /// <summary>
        /// コントローラを初期化する
        /// </summary>
        public BaseController(TModel model)
        {
            _model = model;
            _context = new L1ServiceContext();
        }
        #endregion

        #region プロパティ
        /// <summary>
        /// モデルを取得します。
        /// </summary>
        protected TModel Model { get { return _model; } }

        /// <summary>
        /// サービスコンテキストを取得します。
        /// </summary>
        protected L1ServiceContext Context { get { return _context; } }

        /// <summary>
        /// ログイン中のユーザ情報を取得します。
        /// </summary>
        protected LoginDTO UserInfo
        {
            get
            {
                if (_loginDTO != null)
                {
                    return _loginDTO;
                }
                if (Request != null
                    && Request.Cookies["LOmotenashiUserId"] != null)
                {
                    string userId = Request.Cookies["LOmotenashiUserId"].Value;
                    L0ServiceContext l0Context = new L0ServiceContext(this.Context);
                    _loginDTO = l0Context.Login.GetUserInfo(userId);
                }
                return _loginDTO;
            }
        }
        #endregion
    }
}
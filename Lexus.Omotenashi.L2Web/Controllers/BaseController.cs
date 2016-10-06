using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L2Biz.Service;
//using Lexus.Omotenashi.L2Biz.DTO;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L2Web.Controllers
{
    public class BaseController<TModel> : Controller
    {
        #region 変数定義
        private TModel _model;                        // モデル
        private L2ServiceContext _context;            // サービスコンテキスト
        private UserInfo _userInfo;
        #endregion

        #region コンストラクタ
        /// <summary>
        /// コントローラを初期化する
        /// </summary>
        public BaseController(TModel model)
        {
            _model = model;
            _context = new L2ServiceContext(FrameworkUtil.ClassNameToServiceName(this.GetType().Name));

            _context.SetUserIdFunc(() =>
            {
                string userId = "unknown";
                if (Request != null
                    && Request.Cookies["LOmotenashiUserId"] != null)
                {
                    userId = Request.Cookies["LOmotenashiUserId"].Value;
                }
                return userId;
            });
        }
        #endregion

        #region プロパティ
        /// <summary>
        /// モデルを取得または設定します。
        /// </summary>
        protected TModel Model
        {
            get { return _model; }
            set { this._model = value; }
        }

        /// <summary>
        /// サービスコンテキストを取得します。
        /// </summary>
        protected L2ServiceContext Context { get { return _context; } }

        /// <summary>
        /// ログイン中のユーザ情報を取得します。
        /// </summary>
        protected UserInfo UserInfo
        {
            get
            {
                if (_userInfo != null)
                {
                    return _userInfo;
                }
                if (Request != null
                    && Request.Cookies["LOmotenashiUserId"] != null)
                {
                    string userId = Request.Cookies["LOmotenashiUserId"].Value;
                    L0ServiceContext l0Context = new L0ServiceContext("DmyLogin", this.Context);
                    _userInfo = l0Context.Login.GetUserInfo(userId);
                    // 店舗コード不足分に空白追加
                    _userInfo.CdSyozoTen = _userInfo.CdSyozoTen.PadRight(3, ' ');
                }
                return _userInfo;
            }
        }
        #endregion
    }
}
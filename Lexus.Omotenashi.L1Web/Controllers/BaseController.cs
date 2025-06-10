using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L1Biz.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Lexus.Omotenashi.L1Web.Controllers
{
    public class BaseController<TModel> : Controller
    {
        #region 変数定義
        /// <summary>
        /// モデル
        /// </summary>
        private TModel _model;

        /// <summary>
        /// サービスコンテキスト
        /// </summary>
        private L1ServiceContext _context;

        /// <summary>
        /// ユーザ情報
        /// </summary>
        private UserInfo _userInfo;

        /// <summary>
        /// メッセージフォルダ
        /// </summary>
        private MessageFolder _messageFolder;

        /// <summary>
        /// ユーザ情報のセッション名
        /// </summary>
        protected const string UserInfoSessionName = "LOmotenashiUserInfo";

        /// <summary>
        /// ATSC認証されたユーザIDのHTTPヘッダ名
        /// </summary>
        protected const string AtscUserIdName = "X-Iw-User-Id";

        /// <summary>
        /// ATSC認証されたATSC会社コードのHTTPヘッダ名
        /// </summary>
        protected const string AtscCompanyCodeName = "X-Iw-Company-Code";

        /// <summary>
        /// ユーザIDのクッキー名
        /// </summary>
        protected const string UserIdCookieName = "LOmotenashiUserId";

        /// <summary>
        /// 販売店コードのクッキー名
        /// </summary>
        protected const string CdHanbaitenCookieName = "LOmotenashiCdHanbaiten";

        #endregion

        #region コンストラクタ
        /// <summary>
        /// コントローラを初期化する
        /// </summary>
        public BaseController(TModel model)
        {
            _model = model;
            _context = new L1ServiceContext(FrameworkUtil.ClassNameToServiceName(this.GetType().Name));

            _context.SetUserIdFunc(() =>
            {
                string userId = "unknown";
                if (Request != null
                    && Request.Cookies[UserIdCookieName] != null)
                {
                    userId = Request.Cookies[UserIdCookieName].Value;
                }
                return userId;
            });

            _context.SetCdHanbaitenFunc(() =>
            {
                string id = "*****";
                if (Request != null
                    && Request.Cookies[CdHanbaitenCookieName] != null)
                {
                    id = Request.Cookies[CdHanbaitenCookieName].Value;
                }
                return id;
            });

            _context.SetCdKaisyaFunc(() =>
            {
                string id = "**";
                if (_userInfo != null)
                {
                    id = _userInfo.CdKaisya;
                }
                return id;
            });

            _context.SetCdSyozotenFunc(() =>
            {
                string id = "***";
                if (_userInfo != null)
                {
                    id = _userInfo.CdSyozoTen;
                }
                return id;
            });

            _context.SetCdDealerFunc(() =>
            {
                string id = "*****";
                if (_userInfo != null)
                {
                    id = _userInfo.CdDealer;
                }
                return id;
            });

            _messageFolder = new MessageFolder(this);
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
        protected L1ServiceContext Context { get { return _context; } }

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

                // セッション情報にユーザ情報が存在するなら、そのユーザ情報を利用
                if (Session != null)
                {
                    _userInfo = Session[UserInfoSessionName] as UserInfo;
                    if (_userInfo != null)
                    {
                        return _userInfo;
                    }
                }

                if (Request != null)
                {
                    // HTTPヘッダにATSC認証情報が存在するなら、ATSC認証情報からユーザ情報を作成
                    if (Request.Headers[AtscUserIdName] != null && Request.Headers[AtscCompanyCodeName] != null)
                    {
                        string userId = Request.Headers[AtscUserIdName] + "@" + Request.Headers[AtscCompanyCodeName];
                        L0ServiceContext l0context = new L0ServiceContext(FrameworkUtil.ClassNameToServiceName(this.GetType().Name), this.Context);
                        Response.Cookies[UserIdCookieName].Value = userId;
                        _userInfo = l0context.Login.GetUserInfo(userId);
                        if (_userInfo != null)
                        {
                            Session[UserInfoSessionName] = _userInfo;
                            return _userInfo;
                        }
                    }

                    // クッキーにユーザIDが存在するなら、ユーザIDからユーザ情報を作成
                    if (Request.Cookies[UserIdCookieName] != null)
                    {
                        string userId = Request.Cookies[UserIdCookieName].Value;
                        L0ServiceContext l0context = new L0ServiceContext(FrameworkUtil.ClassNameToServiceName(this.GetType().Name), this.Context);
                        _userInfo = l0context.Login.GetUserInfo(userId);
                        if (_userInfo != null)
                        {
                            Session[UserInfoSessionName] = _userInfo;
                            return _userInfo;
                        }
                    }
                }

                return null;
            }
        }
        #endregion

        protected class MessageFolder
        {
            BaseController<TModel> parent;

            public MessageFolder(BaseController<TModel> parent)
            {
                this.parent = parent;
            }

            public string this[Msg msgId]
            {
                get
                {
                    L0ServiceContext l0Context = new L0ServiceContext("GetMesg", parent._context);
                    return l0Context.GetMessage.GetMessage(msgId,
                            parent.UserInfo.CdKaisya, parent.UserInfo.CdSyozoTen);
                }
            }
        }

        protected MessageFolder Message
        {
            get { return _messageFolder; }
        }
    }
}
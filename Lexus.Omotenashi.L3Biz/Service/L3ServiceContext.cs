using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3Biz.Service.Api;
using Lexus.Omotenashi.L3Biz.Service.Interface;

namespace Lexus.Omotenashi.L3Biz.Service
{
    public partial class L3ServiceContext : BaseServiceContext
    {
        #region 変数定義

        #region Views
        //private ISC9L30302Service _SC9L30302 = null;                      // (廃止)顧客管理画面
        //private ISC9L30303Service _SC9L30303 = null;                      // (廃止)お客様詳細画面
        //private ISC9L30305Service _SC9L30305 = null;                      // (廃止)退店画面
        private ISC9L30313Service _SC9L30313 = null;                      // 呈茶マスタ画面
        //private ISC9L30321Service _SC9L30321 = null;                      // (廃止)スタッフスケジュール登録画面
        //private ISC9L30328Service _SC9L30328 = null;                      // (廃止)店内利用状況詳細データの取得画面
        private ISC9L30332Service _SC9L30332 = null;                      // 統合画面
        private ISC9L30333Service _SC9L30333 = null;                      // フロア画面
        private ISC9L30334Service _SC9L30334 = null;                      // 退店一覧画面
        private SC9L30336Service _SC9L30336 = null;                       // タブ画面
        private ISC9L30337Service _SC9L30337 = null;                      // お客様チップ
        private ISC9L30341Service _SC9L30341 = null;                      // 外出一覧画面
        private ISC9L30342Service _SC9L30342 = null;                      // お客様検索結果一覧画面
        private ISC9L30918Service _SC9L30918 = null;                      // 
        #endregion

        #region Batch
        #endregion

        #region Aplication
        private IL3VisitorService _l3Visitor = null;                      // 顧客管理共通処理
        private IScStaffService _scStaff = null;                          // スタッフAPI
        private IVisitorAreaSetPosiService _visitorAreaSetPosi = null;    // 来店者ステータス更新
        private IVisitorTenpoOutService _visitorTenpoOut = null;          // 退店API
        #endregion

        #region WebService
        private IIC9L30326Service _IC9L30326 = null;                      // 店内一覧情報取得WebService
        private IIC9L30327Service _IC9L30327 = null;                      // 店内顧客一覧情報取得WebService
        private IIC9L30329Service _IC9L30329 = null;                      // 店内顧客詳細情報取得WebService
        private IIC9L30330Service _IC9L30330 = null;                      // 店内顧客一覧情報取得(ビーコン)WebService
        private IIC9L30414Service _IC9L30414 = null;                      // 洗車待ち時間取得WebService
        private IIC9L30505Service _IC9L30505 = null;                      // 作業応対登録WebService
        private IIC9L30917Service _IC9L30917 = null;                      // 洗車開始実績登録WebService
        private IIC9L30919Service _IC9L30919 = null;                      // セルフ洗車／サービス洗車一覧取得WebService
        private IIC9L30920Service _IC9L30920 = null;                      // 洗車有無切り替えWebService
        #endregion 

        #endregion

        public L3ServiceContext(string programId)
            : base(programId, new L3DbAccessContext(programId))
        {
        }

        public L3ServiceContext(string programId, BaseDbAccessContext dbContext)
            : base(programId, dbContext)
        {
        }

        #region サービスコンテキスト取得

        #region Views
        ///// <summary>
        ///// 顧客管理画面
        ///// </summary>
        //public ISC9L30302Service SC9L30302
        //{
        //    get { return _SC9L30302 ?? (_SC9L30302 = BizProxy<ISC9L30302Service>.Create(new SC9L30302Service((L3ServiceContext)this))); }
        //}

        ///// <summary>
        ///// お客様詳細画面
        ///// </summary>
        //public ISC9L30303Service SC9L30303
        //{
        //    get { return _SC9L30303 ?? (_SC9L30303 = BizProxy<ISC9L30303Service>.Create(new SC9L30303Service((L3ServiceContext)this))); }
        //}

        ///// <summary>
        ///// 退店画面
        ///// </summary>
        //public ISC9L30305Service SC9L30305
        //{
        //    get { return _SC9L30305 ?? (_SC9L30305 = BizProxy<ISC9L30305Service>.Create(new SC9L30305Service((L3ServiceContext)this))); }
        //}

        /// <summary>
        /// 呈茶マスタ画面
        /// </summary>
        public ISC9L30313Service SC9L30313
        {
            get { return _SC9L30313 ?? (_SC9L30313 = BizProxy<ISC9L30313Service>.Create(new SC9L30313Service((L3ServiceContext)this))); }
        }

        ///// <summary>
        ///// スタッフスケジュール登録画面
        ///// </summary>
        //public ISC9L30321Service SC9L30321
        //{
        //    get { return _SC9L30321 ?? (_SC9L30321 = BizProxy<ISC9L30321Service>.Create(new SC9L30321Service(this))); }
        //}

        ///// <summary>
        ///// 店内利用状況表示画面
        ///// </summary>
        //public ISC9L30328Service SC9L30328
        //{
        //    get { return _SC9L30328 ?? (_SC9L30328 = BizProxy<ISC9L30328Service>.Create(new SC9L30328Service(this))); }
        //}

        /// <summary>
        /// 統合画面
        /// </summary>
        public ISC9L30332Service SC9L30332
        {
            get { return _SC9L30332 ?? (_SC9L30332 = BizProxy<ISC9L30332Service>.Create(new SC9L30332Service((L3ServiceContext)this))); }
        }

        /// <summary>
        /// フロア画面
        /// </summary>
        public ISC9L30333Service SC9L30333
        {
            get { return _SC9L30333 ?? (_SC9L30333 = BizProxy<ISC9L30333Service>.Create(new SC9L30333Service((L3ServiceContext)this))); }
        }

        /// <summary>
        /// 退店一覧
        /// </summary>
        public ISC9L30334Service SC9L30334
        {
            get { return _SC9L30334 ?? (_SC9L30334 = BizProxy<ISC9L30334Service>.Create(new SC9L30334Service((L3ServiceContext)this))); }
        }

        /// <summary>
        /// タブ画面
        /// </summary>
        public SC9L30336Service SC9L30336
        {
            get { return _SC9L30336 ?? (_SC9L30336 = BizProxy<SC9L30336Service>.Create(new SC9L30336Service((L3ServiceContext)this))); }
        }

        /// <summary>
        /// お客様チップ
        /// </summary>
        public ISC9L30337Service SC9L30337
        {
            get { return _SC9L30337 ?? (_SC9L30337 = BizProxy<SC9L30337Service>.Create(new SC9L30337Service((L3ServiceContext)this))); }
        }

        /// <summary>
        /// 外出一覧画面
        /// </summary>
        public ISC9L30341Service SC9L30341
        {
            get { return _SC9L30341 ?? (_SC9L30341 = BizProxy<ISC9L30341Service>.Create(new SC9L30341Service((L3ServiceContext)this))); }
        }

        /// <summary>
        /// お客様検索リスト
        /// </summary>
        public ISC9L30342Service SC9L30342
        {
            get { return _SC9L30342 ?? (_SC9L30342 = BizProxy<ISC9L30342Service>.Create(new SC9L30342Service((L3ServiceContext)this))); }
        }

        /// <summary>
        /// RFIDタグ紐づけ
        /// </summary>
        public ISC9L30918Service SC9L30918
        {
            get { return _SC9L30918 ?? (_SC9L30918 = BizProxy<ISC9L30918Service>.Create(new SC9L30918Service((L3ServiceContext)this))); }
        }
        #endregion


        #region Batch
        #endregion

        #region Aplication
        /// <summary>
        /// 顧客共通処理
        /// </summary>
        public IL3VisitorService L3Visitor
        {
            get { return _l3Visitor ?? (_l3Visitor = new L3VisitorService(this)); }
        }

        /// <summary>
        /// スタッフAPI
        /// </summary>
        public IScStaffService scStaff
        {
            get { return _scStaff ?? (_scStaff = BizProxy<IScStaffService>.Create(new ScStaffService(this))); }
        }

        /// <summary>
        /// 来店者ステータスAPI
        /// </summary>
        public IVisitorAreaSetPosiService VisitorAreaSetPosi
        {
            get { return _visitorAreaSetPosi ?? (_visitorAreaSetPosi = BizProxy<IVisitorAreaSetPosiService>.Create(new VisitorAreaSetPosiService((L3ServiceContext)this))); }
        }

        /// <summary>
        /// 退店API
        /// </summary>
        public IVisitorTenpoOutService visitorTenpoOut
        {
            get { return _visitorTenpoOut ?? (_visitorTenpoOut = BizProxy<IVisitorTenpoOutService>.Create(new VisitorTenpoOutService(this))); }
        }
        #endregion

        #region WebService
        /// <summary>
        /// 店内一覧情報取得WebService
        /// </summary>
        public IIC9L30326Service IC9L30326Service
        {
            get { return _IC9L30326 ?? (_IC9L30326 = BizProxy<IIC9L30326Service>.Create(new IC9L30326Service((L3ServiceContext)this))); }
        }

        /// <summary>
        /// 店内顧客一覧情報取得WevService
        /// </summary>
        public IIC9L30327Service IC9L30327Service
        {
            get { return _IC9L30327 ?? (_IC9L30327 = BizProxy<IIC9L30327Service>.Create(new IC9L30327Service((L3ServiceContext)this))); }
        }

        /// <summary>
        /// 店内顧客詳細情報取得WebService
        /// </summary>
        public IIC9L30329Service IC9L30329Service
        {
            get { return _IC9L30329 ?? (_IC9L30329 = BizProxy<IIC9L30329Service>.Create(new IC9L30329Service((L3ServiceContext)this))); }
        }

        /// <summary>
        /// 店内顧客一覧情報取得(ビーコン)WebService 
        /// </summary>
        public IIC9L30330Service IC9L30330Service
        {
            get { return _IC9L30330 ?? (_IC9L30330 = BizProxy<IIC9L30330Service>.Create(new IC9L30330Service((L3ServiceContext)this))); }
        }

        /// <summary>
        /// 洗車待ち時間取得WebService
        /// </summary>
        public IIC9L30414Service IC9L30414Service
        {
            get { return _IC9L30414 ?? (_IC9L30414 = BizProxy<IIC9L30414Service>.Create(new IC9L30414Service((L3ServiceContext)this))); }
        }

        /// <summary>
        /// 作業応対登録WebService
        /// </summary>
        public IIC9L30505Service IC9L30505Service
        {
            get { return _IC9L30505 ?? (_IC9L30505 = BizProxy<IIC9L30505Service>.Create(new IC9L30505Service((L3ServiceContext)this))); }
        }

        /// <summary>
        /// 洗車開始実績登録WebService
        /// </summary>
        public IIC9L30917Service IC9L30917Service
        {
            get { return _IC9L30917 ?? (_IC9L30917 = BizProxy<IIC9L30917Service>.Create(new IC9L30917Service((L3ServiceContext)this))); }
        }

        /// <summary>
        /// セルフ洗車／サービス洗車一覧取得WebService
        /// </summary>
        public IIC9L30919Service IC9L30919Service
        {
            get { return _IC9L30919 ?? (_IC9L30919 = BizProxy<IIC9L30919Service>.Create(new IC9L30919Service((L3ServiceContext)this))); }
        }

        /// <summary>
        /// 洗車有無切り替えWebService
        /// </summary>
        public IIC9L30920Service IC9L30920Service
        {
            get { return _IC9L30920 ?? (_IC9L30920 = BizProxy<IIC9L30920Service>.Create(new IC9L30920Service((L3ServiceContext)this))); }
        }
        #endregion

        #endregion
    }
}

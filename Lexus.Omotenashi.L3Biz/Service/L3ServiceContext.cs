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
        #endregion

        #region Batch
        #endregion

        #region Aplication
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
        #endregion

        #region Batch
        #endregion

        #region Aplication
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
        #endregion

        #endregion
    }
}

using System;
using System.Data.Common;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3Biz.Service
{
    #region サービスコンテキスト
    public partial class L3ServiceContext
    {
        private IHogeService _hoge = null;
        public IHogeService Hoge
        {
            get { return _hoge ?? (_hoge = new HogeService((L3ServiceContext)this)); }
        }
    }
    #endregion

    class HogeService : BaseService<L3ServiceContext, L3DbAccessContext>, IHogeService
    {
        #region 変数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "IC9L30326";
        #endregion

        #region コンストラクタ
        public HogeService(L3ServiceContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド
        /// <summary>
        /// エリア情報一覧取得
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="arg">来店者位置クラス</param>
        /// <param name="txn">トランザクション</param>
        /// <returns>終了コード</returns>
        //public int Set(CommonKey ck, VisitorAreaInfo arg)
        public int Set()
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));



            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));

            return ReturnCode.SUCCESS;
        }

        #endregion
    }
}

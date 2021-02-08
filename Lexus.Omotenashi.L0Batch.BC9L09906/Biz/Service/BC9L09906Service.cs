using System;
using Lexus.Omotenashi.BC9L09906Common.MVCUtil;
using Lexus.Omotenashi.BC9L09906Common.Util;
using Lexus.Omotenashi.BC9L09906Biz.Models;
using Lexus.Omotenashi.BC9L09906Biz.Interface;
using Lexus.Omotenashi.BC9L09906Biz.Service;
using Lexus.Omotenashi.BC9L09906DBAccess;

using FL_ONLN_FAIL = Lexus.Omotenashi.BC9L09906Common.Constant.L0Constant.TVWL041TConst.FL_ONLN_FAIL;
using L0Constant = Lexus.Omotenashi.BC9L09906Common.Constant.L0Constant;

namespace Lexus.Omotenashi.BC9L09906Biz
{
    #region サービスコンテキスト
    public partial class BC9L09906ServiceContext : BaseServiceContext
    {
        private IBC9L09906Service _BC9L09906Service = null;
        public IBC9L09906Service BC9L09906Service
        {
            get { return _BC9L09906Service ?? (_BC9L09906Service = new BC9L09906Service(this)); }
        }
    }
    #endregion
}

namespace Lexus.Omotenashi.BC9L09906Biz.Service
{
    public class BC9L09906Service : BaseService<BC9L09906ServiceContext, BC9L09906DbAccessContext>, IBC9L09906Service
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext">サービスコンテキスト</param>
        public BC9L09906Service(BC9L09906ServiceContext context)
            : base(context)
        {
        }

        /// <summary>
        /// ai21疎通確認
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="model"></param>
        public void TryConnectToAi21(BC9L09906Model model)
        {
            Log.Info(L0Constant.LOG_PREFIX + "ai21疎通確認開始");

            try
            {
                model.ConnectionResult = true;
                this.DbContext.BC9L09906Repository.SelectKaisyaCodeDB();
            }
            catch (Exception ex)
            {
                // ログ出力しないエラーメッセージか確認
                bool isThrow = true;
                foreach (string msg in model.NoLogErrMsgList)
                {
                    if (ex.Message.Contains(msg))
                    {
                        isThrow = false;
                        model.ConnectionResult = false;
                        break;
                    }
                }
                if (isThrow)
                {
                    // ログ出力しないエラーメッセージではない場合
                    throw ex;
                }
            }
        }

        /// <summary>
        /// ai21疎通結果登録
        /// </summary>
        /// <param name="Ai21ScheduleModelList"></param>
        /// <param name="OmtnsScheduleModelList"></param>
        public void SaveConnectionResult(BC9L09906Model model)
        {
            Log.Info(L0Constant.LOG_PREFIX + "ai21疎通結果登録開始");

            // オンライン稼働異常フラグの登録前後の値取得
            var before = this.DbContext.BC9L09906Repository.GetOnlineFailFlg();
            var after = model.ConnectionResult ? FL_ONLN_FAIL.OK : FL_ONLN_FAIL.NG;

            // 登録
            if (before == null)
            {
                // レコードなしなら追加
                this.DbContext.BC9L09906Repository.InsertAi21Unyo(after);
            }
            else
            {
                // レコードありなら更新
                this.DbContext.BC9L09906Repository.UpdateAi21Unyo(after);
            }

            // ai21疎通結果が変わったらログを出す
            if (before != after)
            {
                if (before == FL_ONLN_FAIL.OK && after == FL_ONLN_FAIL.NG)
                {
                    Log.Info(L0Constant.LOG_PREFIX + "疎通結果がOKからNGに変わりました。");
                }
                else if (before == FL_ONLN_FAIL.NG && after == FL_ONLN_FAIL.OK)
                {
                    Log.Info(L0Constant.LOG_PREFIX + "疎通結果がNGからOKに変わりました。");
                }
            }
        }
    }
}

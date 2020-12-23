using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.BC9L09909Common.MVCUtil;
using Lexus.Omotenashi.BC9L09909Common.Util;
using Lexus.Omotenashi.BC9L09909Biz.Models;
using Lexus.Omotenashi.BC9L09909Biz.Interface;
using Lexus.Omotenashi.BC9L09909Biz.Service;
using Lexus.Omotenashi.BC9L09909DBAccess;
using Lexus.Omotenashi.BC9L09909DBAccess.DTO;

using FL_ONLN_FAIL = Lexus.Omotenashi.BC9L09909Common.Constant.L0Constant.TVWL041TConst.FL_ONLN_FAIL;
using FL_ONLN_STOP = Lexus.Omotenashi.BC9L09909Common.Constant.L0Constant.TVWL041TConst.FL_ONLN_STOP;

namespace Lexus.Omotenashi.BC9L09909Biz
{
    #region サービスコンテキスト
    public partial class BC9L09909ServiceContext : BaseServiceContext
    {
        private IBC9L09909Service _BC9L09909Service = null;
        public IBC9L09909Service BC9L09909Service
        {
            get { return _BC9L09909Service ?? (_BC9L09909Service = new BC9L09909Service(this)); }
        }
    }
    #endregion
}

namespace Lexus.Omotenashi.BC9L09909Biz.Service
{
    public class BC9L09909Service : BaseService<BC9L09909ServiceContext, BC9L09909DbAccessContext>, IBC9L09909Service
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public BC9L09909Service(BC9L09909ServiceContext context)
            : base(context)
        {
        }
        #endregion

        /// <summary>
        /// 終了コード
        /// </summary>
        public static class EXIT_CODE
        {
            /// <summary>
            /// ai21データ不足: 4000
            /// </summary>
            public static readonly Int32 Ai21NoRecord = 4000;

            /// <summary>
            /// DB値不正: 5000
            /// </summary>
            public static readonly Int32 DbValueInvalid = 5000;
        }

        /// <summary>
        /// 当日のおもてなしのスケジュールを確認する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <returns></returns>
        public bool CheckOnOmtnsSchedule(string cdKaisya)
        {
            bool result = false;
            DateTime nowDt = DateTime.Now;
            string dtOnlnEd = nowDt.ToString("yyyyMMdd");

            Log.Info(string.Format("ai21非稼働状態制御(実行) ai21運用情報(おもてなし)確認開始 cdKaisya:{0}, dtOnlnEd:{1}", cdKaisya, dtOnlnEd));

            // 当日のai21運用情報(TVWL041T)を取得する
            BC9L09909TVWL041TDTO TVWL041TDTO = this.DbContext.BC9L09909Repository.SelectTVWL041T(cdKaisya, dtOnlnEd);
            if (TVWL041TDTO != null)
            {
                Log.Info(string.Format("ai21非稼働状態制御(実行) ai21運用情報(おもてなし)取得 cdKaisya:{0}, dtOnlnEd:{1}, TmOnlnEd:{2}, FlOnlnStop:{3}", cdKaisya, dtOnlnEd, TVWL041TDTO.TmOnlnEd, TVWL041TDTO.FlOnlnStop));

                // オンライン稼働異常フラグ及び、オンライン終日停止フラグがオフ
                if (TVWL041TDTO.FlOnlnFail == FL_ONLN_FAIL.Off &&
                    TVWL041TDTO.FlOnlnStop == FL_ONLN_STOP.Off)
                {
                    DateTime endDt;
                    if (DateTime.TryParseExact(dtOnlnEd + TVWL041TDTO.TmOnlnEd, "yyyyMMddHHmm", null, System.Globalization.DateTimeStyles.None, out endDt))
                    {
                        // 現在時刻が当日のオンライン終了時間以下の場合
                        if (nowDt <= endDt)
                        {
                            result = true;
                        }
                    }
                    else
                    {
                        Exception e = new Exception(string.Format("ai21運用情報(TVWL041T)のオンライン終了日時が不正です。 CdKaisya:{0}, DtOnlnEd:{1}, TmOnlnEd:{2}", cdKaisya, TVWL041TDTO.DtOnlnEd, TVWL041TDTO.TmOnlnEd));
                        e.Data.Add("ExitCode", EXIT_CODE.DbValueInvalid);
                        throw e;
                    }
                }
            }
            else
            {
                Exception e = new Exception(string.Format("ai21運用情報(TVWL041T)が取得できませんでした。 CdKaisya:{0}", cdKaisya));
                e.Data.Add("ExitCode", EXIT_CODE.Ai21NoRecord);
                throw e;
            }

            return result;
        }
    }
}

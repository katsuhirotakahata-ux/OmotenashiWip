using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Threading.Tasks;
using System.Diagnostics;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class VisitorTableService : BaseService<L0ServiceContext, L0DbAccessContext>, IVisitorTableService
    {

        #region コンストラクタ
        public VisitorTableService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        #region 定数
        public enum ErrCode { 
            OK = 0,
            ERR_ARG = 1000,
            ERR_CHIP_OVER = 5000,
            ERR_EXCEPTION = 9300
        }

        /// <summary>
        /// チップコピー
        /// </summary>
        public const string OPERATION_COPY = "0";

        /// <summary>
        /// チップ統合
        /// </summary>
        public const string OPERATION_MARGE = "1";

        #endregion

        #region メソッド

        /// <summary>
        /// 店内エリアの情報を登録する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="ChipNo"></param>
        /// <param name="TAreaCd"></param>
        /// <param name="TableNo"></param>
        /// <returns></returns>
        int Set(string kaisyaCd, string tenpoCd, int RttCd, int ChipNo, string TAreaCd, int TableNo)
        {
            int err = (int)ErrCode.OK;

            var watch = Stopwatch.StartNew();
            Log.Info(string.Format("SetCopyChip Begin. kaisyaCd:{0}, tenpoCd:{1}, rttCd:{2}, ChipNo:{3}, TAreaCd:{4}, TableNo:{5}"
                                    , kaisyaCd, tenpoCd, RttCd, ChipNo, TAreaCd, TableNo));

            // 必須項目エラー
            this.IsStringEmpty(kaisyaCd, "kaisyaCd");
            this.IsStringEmpty(tenpoCd, "tenpoCd");
            this.IsStringEmpty(RttCd.ToString(), "RttCd");
            this.IsStringEmpty(ChipNo.ToString(), "ChipNo");
            if (!TAreaCd.Equals(OPERATION_COPY) &&
                 !TAreaCd.Equals(OPERATION_MARGE))
            {
                throw new ArgumentException("oparationKb");
            }


            Log.Info(string.Format("SetCopyChip End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return err;
        }

        /// <summary>
        /// 必須項目のチェック
        /// </summary>
        /// <param name="arg"></param>
        /// <param name="paraName"></param>
        private void IsStringEmpty(string arg, string paraName) 
        {
            if (String.IsNullOrEmpty(arg))
            {
                throw new ArgumentException(paraName);
            }
        }

        #endregion
    }
}

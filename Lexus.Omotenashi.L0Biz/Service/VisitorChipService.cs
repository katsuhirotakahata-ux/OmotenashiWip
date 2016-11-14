using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class VisitorChipService : BaseService<L0ServiceContext, L0DbAccessContext>, IVisitorChipService
    {

        #region コンストラクタ
        public VisitorChipService(L0ServiceContext serviceContext)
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
        /// お客様チップを複製、統合する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="gmblockCd"></param>
        /// <param name="oparationKb"></param>
        /// <param name="rttCd"></param>
        /// <param name="CstmrCd"></param>
        /// <returns></returns>
        public int SetCopyChip(string kaisyaCd, string tenpoCd, int rttCd, int CstmrCd, int ChipNo, string oparationKb)
        {
            int err = (int)ErrCode.OK;

            var watch = Stopwatch.StartNew();
            Log.Info(string.Format("SetCopyChip Begin. kaisyaCd:{0}, tenpoCd:{1}, rttCd:{2}, CstmrCd:{3}, ChipNo:{4}, oparationKb:{5}"
                                    , kaisyaCd, tenpoCd, rttCd, CstmrCd, ChipNo, oparationKb));

            // 必須項目エラー
            this.IsStringEmpty(kaisyaCd, "kaisyaCd");
            this.IsStringEmpty(tenpoCd, "tenpoCd");
            this.IsStringEmpty(oparationKb, "oparationKb");
            if ( !oparationKb.Equals(OPERATION_COPY) &&
                 !oparationKb.Equals(OPERATION_MARGE))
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

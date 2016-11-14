using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.OracleClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3Biz.DTO;
using Lexus.Omotenashi.L3DbAccess.Common;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.Interface.Views;
using Lexus.Omotenashi.L3DbAccess.Repository.Views;


namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private ISC9L30305Repository _SC9L30305 = null;
        public ISC9L30305Repository ISC9L30305
        {
            get { return _SC9L30305 ?? (_SC9L30305 = new SC9L30305Repository(this)); }
        }
    }
}


namespace Lexus.Omotenashi.L3DbAccess.Repository.Views
{
    public class SC9L30305Repository : L3BaseRepository, ISC9L30305Repository
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId"></param>
        /// <param name="user"></param>
        /// <param name="conn"></param>
        public SC9L30305Repository(L3DbAccessContext context)
            : base(context)
        {
        }
        #endregion


        #region メソッド

        /// <summary>
        /// 退店客リスト情報の取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        public DataTable GetAllClosedCustomer(string kaisyaCd, string tenpoCd)
        {
            var cmd = this.Connection.CreateCommand();

            cmd.CommandText =
                @"-- 退店客リスト画面(SC9L30305)
                  SELECT
                    L310T.CD_RTT,
                    L310T.CD_KAISYA, 
                    L310T.CD_TENPO,
                    L225T.MJ_SYASYU,
                    L225T.NO_NOSEIRI,
                    L225T.DT_UKETSIKE,
                    TO_CHAR(L223T.DT_RTYOTEI, 'HH24:MI') DT_RTYOTEI,
                    TO_CHAR(L223T.TM_OUT,     'HH24:MI') TM_OUT,
                    L215M.KN_SIMEI KN_MEIGIME,
                    L215M.KJ_SIMEI KJ_MEIGIME,
                    L215M.MJ_SKAOIMG MJ_SHASIN,
                    L223T.CD_MOKUTEKI,
                    L223T.MJ_MOKUTEKI,
                    L310T.CD_TAREA,
                    L225T.MJ_COLOR,
                    L306T.CD_PANOUSYA 
                  FROM 
                    TVWL310T L310T, 
                    TVWL225T L225T, 
                    TVWL215M L215M, 
                    TVWL223T L223T,
                    TVWL306T L306T 
                  WHERE  
                    L310T.CD_RTT = L225T.CD_RTT(+)
                    AND L225T.CD_CSTMR = L215M.CD_CSTMR(+)
                    AND L225T.CD_RAITENID = L223T.CD_RAIHOID(+)
                    AND L310T.CD_KAISYA = L306T.CD_KAISYA (+)
                    AND L310T.CD_TENPO = L306T.CD_TENPO (+)
                    AND L310T.CD_RTT = L306T.CD_RTT(+)
                    AND L310T.DT_SAKUSEI >= TO_DATE(TO_CHAR(SYSDATE,    'YYYY-MM-DD'), 'YYYY-MM-DD')
                    AND L310T.DT_SAKUSEI  < TO_DATE(TO_CHAR(SYSDATE +1, 'YYYY-MM-DD'), 'YYYY-MM-DD')
                    AND L310T.KB_ZAITEN   = :ZAITEN
                    AND L310T.CD_KAISYA   = :kaisyaCd
                    AND L310T.CD_TENPO    = :tenpoCd
                  ORDER BY TO_CHAR(L223T.TM_OUT,     'HH24:MI')
            ";

            #region 変更前スクリプト
                  //SELECT
                  //  L201T.CD_RTT,
                  //  L204T.CD_KAISYA,
                  //  L204T.CD_TENPO, 
                  //  TRIM(L202T.MJ_SYASYU) MJ_SYASYU,
                  //  L201T.NO_NOSEIRI,
                  //  L203T.NU_DHDANSEI,
                  //  L203T.NU_DHJOSEI,
                  //  L203T.NU_DHKODOMO,
                  //  L201T.DT_UKETSIKE, 
                  //  TO_CHAR(L204T.DT_RTYOTEI, 'HH24:MI') DT_RTYOTEI,
                  //  TO_CHAR(L204T.TM_OUT,     'HH24:MI') TM_OUT,
                  //  L203T.KN_MEIGIME,
                  //  L203T.KJ_MEIGIME,
                  //  L203T.MJ_SHASIN,
                  //  L204T.CD_MOKUTEKI,
                  //  L206M.MJ_MOKUTEKI,
                  //  L310T.CD_TAREA,
                  //  L202T.MJ_COLOR,
                  //  L306T.CD_PANOUSYA,
                  //  L206T.KB_RYUUI
                  //FROM
                  //  TVWL310T L310T,
                  //  TVWL201T L201T,
                  //  TVWL202T L202T,
                  //  TVWL203T L203T,
                  //  TVWL204T L204T,
                  //  TVWL206M L206M,
                  //  TVWL306T L306T, 
                  //  TVWL206T L206T
                  //WHERE
                  //      L310T.CD_RTT      = L201T.CD_RTT(+)
                  //  AND L310T.CD_KAISYA   = L201T.CD_KAISYA(+)
                  //  AND L310T.CD_TENPO    = L201T.CD_TENPO(+)
                  //  AND L310T.CD_RTT      = L202T.CD_RTT(+)
                  //  AND L310T.CD_KAISYA   = L202T.CD_KAISYA(+)
                  //  AND L310T.CD_TENPO    = L202T.CD_TENPO(+)
                  //  AND L310T.CD_RTT      = L203T.CD_RTT(+)
                  //  AND L310T.CD_KAISYA   = L203T.CD_KAISYA(+)
                  //  AND L310T.CD_TENPO    = L203T.CD_TENPO(+)
                  //  AND L310T.CD_RTT      = L204T.CD_RTT(+)
                  //  AND L310T.CD_KAISYA   = L204T.CD_KAISYA(+)
                  //  AND L310T.CD_TENPO    = L204T.CD_TENPO(+)
                  //  AND L310T.CD_KAISYA   = L206M.CD_KAISYA(+)
                  //  AND L310T.CD_TENPO    = L206M.CD_TENPO(+)
                  //  AND L204T.CD_MOKUTEKI = L206M.CD_MOKUTEKI(+)
                  //  AND L310T.CD_KAISYA   = L306T.CD_KAISYA(+)
                  //  AND L310T.CD_TENPO    = L306T.CD_TENPO(+)
                  //  AND L310T.CD_RTT      = L306T.CD_RTT(+)
                  //  AND L310T.CD_KAISYA   = L206T.CD_KAISYA(+)
                  //  AND L310T.CD_TENPO    = L206T.CD_TENPO(+)
                  //  AND L310T.CD_RTT      = L206T.CD_RTT(+)
                  //  AND L310T.DT_SAKUSEI >= TO_DATE(TO_CHAR(SYSDATE,    'YYYY-MM-DD'), 'YYYY-MM-DD')
                  //  AND L310T.DT_SAKUSEI  < TO_DATE(TO_CHAR(SYSDATE +1, 'YYYY-MM-DD'), 'YYYY-MM-DD')
                  //  AND L310T.KB_ZAITEN   = :ZAITEN
                  //  AND L204T.CD_KAISYA   = :kaisyaCd
                  //  AND L204T.CD_TENPO    = :tenpoCd

            #endregion


            //cmd.Parameters.Add(new OracleParameter(":ZAITEN", L3Constant.DB.KB_ZAITEN.OUT));
            cmd.Parameters.Add(new OracleParameter(":kaisyaCd", kaisyaCd));
            cmd.Parameters.Add(new OracleParameter(":tenpoCd", tenpoCd));

            DataTable dt = new DataTable();
            this.Fill(dt, cmd);
            return dt;
        }

        #endregion
    }
}

using System.Collections.Generic;
using System.Data;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.Interface.Views;
using Lexus.Omotenashi.L3DbAccess.Repository.Views;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private ISC9L30604Repository _SC9L30604 = null;
        public ISC9L30604Repository SC9L30604
        {
            get { return _SC9L30604 ?? (_SC9L30604 = new SC9L30604Repository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.Views
{
    public class SC9L30604Repository : L3BaseRepository, ISC9L30604Repository
    {

        #region 定数
        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FUNC_ID = "SC9L30604";
        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30604Repository(L3DbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド
        /// <summary>
        /// 回送車両情報取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="idVehicle"></param>
        /// <returns></returns>
        public SC9L30604_DTO GetKaisoViechleInfo(string kaisyaCd, string tenpoCd, decimal idVehicle)
        {
            var cmd = Connection.CreateCommand();

            cmd.CommandText =
                @"-- 回送車両情報取得(SC9L30604)
                  SELECT L011T.MJ_SYAMEI
                       , L011T.MJ_COLOR
                       , L011T.KJ_RIKUSIM
                       , L011T.KB_NOSYASYU
                       , L011T.CD_NOGYOTAID
                       , L011T.NO_NOSEIRI
                       , L306T.CD_ORGPAREA
                       , L306T.KB_KAISOST
                       , L306M_ORG.MJ_PANAMEP AS ORG_PA_NAME
                       , L306T.CD_DSTPAREA
                       , L306M_DST.MJ_PANAMEP AS DST_PA_NAME
                       , L225T.DD_UMODORI
                       , L225T.TM_UMODORI
                       , TO_CHAR(L306T.DT_KSIJI, 'MM/DD HH24:MI') AS KAISO_SIJI
                       , L306T.CD_KASYAIN
                       , L224V.KJ_SYAINMEI
                    FROM TVWL306T L306T
               LEFT JOIN TVWL225T L225T
                      ON L225T.CD_RTT      = L306T.CD_RTT
               LEFT JOIN TVWL306M L306M_ORG
                      ON L306T.CD_KAISYA   = L306M_ORG.CD_KAISYA
                     AND L306T.CD_TENPO    = L306M_ORG.CD_TENPO
                     AND L306T.CD_ORGPAREA = L306M_ORG.CD_PAREA
               LEFT JOIN TVWL306M L306M_DST
                      ON L306T.CD_KAISYA   = L306M_DST.CD_KAISYA
                     AND L306T.CD_TENPO    = L306M_DST.CD_TENPO
                     AND L306T.CD_DSTPAREA = L306M_DST.CD_PAREA
               LEFT JOIN TVWL224V L224V
                      ON L306T.CD_KAISYA   = L224V.CD_KAISYA
                     AND L306T.CD_TENPO    = L224V.CD_TENPO
                     AND L306T.CD_KASYAIN  = L224V.CD_SYAIN
               LEFT JOIN TVWL011T L011T
                      ON L306T.CD_VCL      = L011T.CD_VCL
                   WHERE L306T.CD_KAISYA   = :CD_KAISYA
                     AND L306T.CD_TENPO    = :CD_TENPO
                     AND L306T.CD_VCL      = :CD_VCL";

            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd);
            cmd.Add(":CD_VCL", idVehicle);

            DataTable dt = new DataTable();
            Fill(dt, cmd);

            SC9L30604_DTO tData = new SC9L30604_DTO();
            CommonUtil.SetDTOValueFromDataTable(tData, dt);

            return tData;
        }
        #endregion
    }
}

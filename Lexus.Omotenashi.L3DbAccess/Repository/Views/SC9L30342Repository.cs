using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.Interface.Views;
using Lexus.Omotenashi.L3DbAccess.Repository.Views;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30342;
using Lexus.Omotenashi.Common.Constant;
using System.Text;
using System;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private ISC9L30342Repository _SC9L30342 = null;
        public ISC9L30342Repository SC9L30342
        {
            get { return _SC9L30342 ?? (_SC9L30342 = DbProxy<ISC9L30342Repository>.Create(new SC9L30342Repository(this))); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.Views
{
    /// <summary>
    /// お客様検索結果リスト
    /// </summary>
    public class SC9L30342Repository : L3BaseRepository, ISC9L30342Repository
    {

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30342Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 定数
        private enum sMode 
        { 
            cstmrName = 0,
            noSeiri = 1,
        }
        #endregion

        #region お客様チップ検索
        /// <summary>
        /// お客様名称で検索
        /// </summary>
        /// <returns></returns>
        public List<SC9L30342_DTO> GetSearchCstmrInfoCstmrName(string cdKaisya, string cdTenpo, string cstmrName, bool isKanji) 
        {
            return this.GetSearchCstmrInfo(cdKaisya, cdTenpo, sMode.cstmrName, cstmrName, null, isKanji);
        }

        /// <summary>
        /// 登録番号で検索
        /// </summary>
        /// <returns></returns>
        public List<SC9L30342_DTO> GetSearchCstmrInfoNoSeiri(string cdKaisya, string cdTenpo, string noSeiri)
        {
            return this.GetSearchCstmrInfo(cdKaisya, cdTenpo, sMode.noSeiri, null, noSeiri, null);
        }

        /// <summary>
        /// お客様検索結果リスト
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="isKanji">漢字フラグ</param>
        /// <returns></returns>
        private List<SC9L30342_DTO> GetSearchCstmrInfo(string cdKaisya, string cdTenpo, sMode mode, string cstmrName, string noSeiri, bool? isKanji)
        {
            var sb = new StringBuilder();
            sb.AppendLine(" -- お客様検索結果リスト(SC9L30342) --");
            sb.AppendLine(" SELECT                               ");
            sb.AppendLine("        L310T.CD_RTT                  ");
            sb.AppendLine("      , L310T.NO_RCHIP                ");
            sb.AppendLine("      , L240V.KJ_OKYAKUM                ");
            sb.AppendLine("      , L240V.MJ_UMOKUTEKI            ");
            sb.AppendLine("      , L316M.CD_TFLOOR               ");
            sb.AppendLine("      , L310T.CD_TAREA                ");
            sb.AppendLine("      , L310T.CD_TABLENO              ");
            sb.AppendLine("      , CASE WHEN L310T.DD_TAITEN IS NOT NULL THEN '退店'                     ");
            sb.AppendLine("             WHEN L301M.KB_TAREA IN ('03', '05', '06') THEN L316M.MJ_TFLOORP  ");
            sb.AppendLine("             ELSE L316M.MJ_TFLOORP || ' ' || L301M.MJ_TANAME || ' ' || L302M.MJ_TABLENO ");
            sb.AppendLine("             END NOW_AREA_NAME        ");
            sb.AppendLine("      , TRIM (TRIM (L240V.KJ_RIKUSIM) || ' ' || L240V.KB_NOSYASYU || ' ' || L240V.CD_NOGYOTAI || ' ' || L240V.NO_NOSEIRI) AS VE_NUMBER ");
            sb.AppendLine("      , CASE WHEN  L310T.DD_TAITEN IS NOT NULL THEN L315M_T.MJ_VTABURL        ");
            sb.AppendLine("            ELSE L315M.MJ_VTABURL END LINK_URL ");
            sb.AppendLine("   FROM TVWL310T L310T                ");
            sb.AppendLine("  INNER JOIN TVWL240V L240V           ");
            sb.AppendLine("     ON L310T.CD_RTT = L240V.CD_RTT   ");
            sb.AppendLine("  LEFT JOIN TVWL301M L301M   -- 店内エリアマスタ    ");
            sb.AppendLine("     ON L310T.CD_KAISYA = L301M.CD_KAISYA           ");
            sb.AppendLine("    AND L310T.CD_TENPO  = L301M.CD_TENPO            ");
            sb.AppendLine("    AND L310T.CD_TAREA  = L301M.CD_TAREA            ");
            sb.AppendLine("  LEFT JOIN TVWL302M L302M   -- 店内テーブルマスタ  ");
            sb.AppendLine("     ON L310T.CD_KAISYA = L302M.CD_KAISYA           ");
            sb.AppendLine("    AND L310T.CD_TENPO  = L302M.CD_TENPO            ");
            sb.AppendLine("    AND L310T.CD_TAREA  = L302M.CD_TAREA            ");
            sb.AppendLine("    AND L310T.CD_TABLENO  = L302M.CD_TABLENO        ");
            sb.AppendLine("  LEFT JOIN TVWL316M L316M   -- 店内フロアマスタ    ");
            sb.AppendLine("     ON L301M.CD_KAISYA = L316M.CD_KAISYA           ");
            sb.AppendLine("    AND L301M.CD_TENPO  = L316M.CD_TENPO            ");
            sb.AppendLine("    AND L301M.CD_TFLOOR = L316M.CD_TFLOOR           ");
            sb.AppendLine("  LEFT JOIN TVWL315M L315M   -- タブ                ");
            sb.AppendLine("     ON L316M.CD_KAISYA = L315M.CD_KAISYA           ");
            sb.AppendLine("    AND L316M.CD_TENPO  = L315M.CD_TENPO            ");
            sb.AppendLine("    AND L316M.CD_VTAB = L315M.CD_VTAB               ");
            sb.AppendLine("  LEFT JOIN TVWL315M L315M_T   -- タブ              ");
            sb.AppendLine("     ON L316M.CD_KAISYA = L315M_T.CD_KAISYA         ");
            sb.AppendLine("    AND L316M.CD_TENPO  = L315M_T.CD_TENPO          ");
            sb.AppendLine("    AND L315M_T.KB_VTAB = :KB_VTAB_TAITEN           ");
            sb.AppendLine("  WHERE L310T.CD_KAISYA = :CD_KAISYA      ");
            sb.AppendLine("    AND L310T.CD_TENPO  = :CD_TENPO       ");
            sb.AppendLine("    AND L310T.KB_RCHIP  = :KB_RCHIP       ");
            sb.AppendLine("    AND L310T.KB_DELETE = :KB_DELETE      ");
            sb.AppendLine("    AND (L310T.DT_SAKUSEI >= :DT_SAKUSEI_DAY ");
            sb.AppendLine("         OR ( L310T.DD_TAITEN IS NULL AND L301M.KB_TAREA = :KB_TAREA_OUT)           ");
            sb.AppendLine("         OR ( L310T.DD_TAITEN IS NOT NULL AND L310T.DD_TAITEN >= :DT_SAKUSEI_DAY))           ");

            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                switch (mode) 
                {
                    case sMode.cstmrName:
                        if (isKanji == true)
                        {
                            sb.AppendLine("   AND L240V.KJ_OKYAKUM   LIKE :KJ_OKYAKUM   ");
                        }
                        else
                        {
                            sb.AppendLine("   AND (L240V.KN_OKYAKUSE   LIKE :KJ_OKYAKUM ");
                            sb.AppendLine("   OR L240V.KN_OKYAKUME   LIKE :KJ_OKYAKUM ) ");
                        }
                        cmd.Add(":KJ_OKYAKUM", "%" + cstmrName + "%");
                        break;  

                    case sMode.noSeiri:
                        sb.AppendLine("   AND L240V.NO_NOSEIRI LIKE :NO_NOSEIRI ");
                        cmd.Add(":NO_NOSEIRI", "%" + noSeiri + "%");
                        break;
                }

                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", cdKaisya);
                cmd.Add(":CD_TENPO", cdTenpo);

                cmd.Add(":KB_RCHIP", L3Constant.DB.KB_RCHIP.PARENT);
                cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);
                cmd.Add(":KB_TAREA_OUT", L3Constant.DB.KB_TAREA.TENPO_OUT);
                cmd.Add(":KB_VTAB_TAITEN", L3Constant.DB.KB_VTAB.TAITEN_DISP);
                cmd.Add(":DT_SAKUSEI_DAY", DateTime.Parse(DateTime.Now.ToString("yyyy/MM/dd")));

                List<SC9L30342_DTO> list = new List<SC9L30342_DTO>();
                DataTable dt = new DataTable();
                this.Fill(dt, cmd);
                CommonUtil.SetDTOListValueFromDataTable(list, dt);

                return list;
            }
        }

        #endregion
    }
}

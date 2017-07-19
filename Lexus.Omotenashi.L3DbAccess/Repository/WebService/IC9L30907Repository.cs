using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.Interface;
using Lexus.Omotenashi.L3DbAccess.Repository.WebService;
using Lexus.Omotenashi.L3DbAccess.DTO.IC9L30907;

namespace Lexus.Omotenashi.L3DbAccess
{

    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private IC9L30907Repository _IC9L30907 = null;
        public IC9L30907Repository IC9L30907
        {
            get { return _IC9L30907 ?? (_IC9L30907 = new IC9L30907Repository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.WebService
{
    /// <summary>
    /// IC9L30907_エリア情報一覧取得IFのデータアクセスクラス
    /// </summary>
    public class IC9L30907Repository : BaseRepository, IIC9L30907Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public IC9L30907Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 公開関数
        /// <summary>
        /// 洗車情報一覧を取得する
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>洗車情報</returns>
        public List<IC9L30907CarWashInfoDataDTO> GetCarWashInfo(string kaisyaCd, string tenpoCd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                // TODO:SQL要修正
                //sql.AppendLine("-- エリア情報一覧取得(IC9L30907)");
                //sql.AppendLine("SELECT ");
                //sql.AppendLine("  T1.CD_TAREA, ");
                //sql.AppendLine("  T1.KB_TAREA, ");
                //sql.AppendLine("  T1.MJ_TANAME, ");
                //sql.AppendLine("  ROW_NUMBER() OVER (ORDER BY T1.CD_TAREA ASC) NO_DISPODR, ");
                //sql.AppendLine("  CASE WHEN T1.KB_DISPCAPA = '0' THEN '' ELSE TO_CHAR(COUNT(T1.CD_TAREA)) END CAPACITY_TABLE, ");
                //sql.AppendLine("  CASE WHEN T1.KB_DISPCAPA = '0' THEN '' ELSE TO_CHAR(SUM(CASE WHEN T2.CD_KAISYA IS NULL THEN '1' ELSE '0' END)) END EMPTY_TABLE, ");
                //sql.AppendLine("  T1.KB_MANSEKI ");
                //sql.AppendLine("FROM ");
                //sql.AppendLine("  ( ");
                //sql.AppendLine("    SELECT ");
                //sql.AppendLine("      L301M.CD_KAISYA, ");
                //sql.AppendLine("      L301M.CD_TENPO, ");
                //sql.AppendLine("      L301M.CD_TAREA, ");
                //sql.AppendLine("      L301M.KB_TAREA, ");
                //sql.AppendLine("      L301M.MJ_TANAME, ");
                //sql.AppendLine("      L301M.KB_DISPCAPA,  ");
                //sql.AppendLine("      L301M.KB_MANSEKI, ");
                //sql.AppendLine("      L302M.CD_TABLENO ");
                //sql.AppendLine("    FROM ");
                //sql.AppendLine("      TVWL301M L301M ");
                //sql.AppendLine("    LEFT JOIN TVWL302M L302M ");
                //sql.AppendLine("      ON  L301M.CD_KAISYA   = L302M.CD_KAISYA ");
                //sql.AppendLine("      AND L301M.CD_TENPO    = L302M.CD_TENPO ");
                //sql.AppendLine("      AND L301M.CD_TAREA    = L302M.CD_TAREA ");
                //sql.AppendLine("    WHERE ");
                //sql.AppendLine("        L301M.CD_KAISYA     = :CD_KAISYA ");
                //sql.AppendLine("    AND L301M.CD_TENPO      = :CD_TENPO ");
                //sql.AppendLine("  ) T1 ");
                //sql.AppendLine("  LEFT JOIN ( SELECT ");
                //sql.AppendLine("                L310T.CD_KAISYA, ");
                //sql.AppendLine("                L310T.CD_TENPO, ");
                //sql.AppendLine("                L310T.CD_TAREA, ");
                //sql.AppendLine("                L310T.CD_TABLENO ");
                //sql.AppendLine("              FROM ");
                //sql.AppendLine("                TVWL310T L310T ");
                //sql.AppendLine("              WHERE ");
                //sql.AppendLine("                  L310T.CD_KAISYA   = :CD_KAISYA ");
                //sql.AppendLine("              AND L310T.CD_TENPO    = :CD_TENPO ");
                //sql.AppendLine("              AND L310T.KB_DELETE   = :KB_DELETE ");
                //sql.AppendLine("              AND L310T.DD_TAITEN IS NULL ");
                //sql.AppendLine("              AND L310T.DT_SAKUSEI >= TO_DATE(TO_CHAR(SYSDATE,   'YYYY-MM-DD'), 'YYYY-MM-DD')");
                //sql.AppendLine("              AND L310T.DT_SAKUSEI <  TO_DATE(TO_CHAR(SYSDATE +1,'YYYY-MM-DD'), 'YYYY-MM-DD')");
                //sql.AppendLine("              GROUP BY L310T.CD_KAISYA, L310T.CD_TENPO, L310T.CD_TAREA, L310T.CD_TABLENO");
                //sql.AppendLine("  ) T2 ");
                //sql.AppendLine("  ON ");
                //sql.AppendLine("      T1.CD_KAISYA  = T2.CD_KAISYA ");
                //sql.AppendLine("  AND T1.CD_TENPO   = T2.CD_TENPO ");
                //sql.AppendLine("  AND T1.CD_TAREA   = T2.CD_TAREA ");
                //sql.AppendLine("  AND T1.CD_TABLENO = T2.CD_TABLENO ");
                //sql.AppendLine("GROUP BY ");
                //sql.AppendLine("  T1.CD_TAREA, T1.KB_TAREA, T1.MJ_TANAME, T1.KB_DISPCAPA, T1.KB_MANSEKI  ");
                //sql.AppendLine("ORDER BY ");
                //sql.AppendLine("    NO_DISPODR ");
                
                //command.CommandText = sql.ToString();

                //// パラメータ構築
                //command.Add(":CD_KAISYA", kaisyaCd);
                //command.Add(":CD_TENPO", tenpoCd);
                //command.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);

                // 実行
                this.Fill(dt, command);
            }

            List<IC9L30907CarWashInfoDataDTO> list = new List<IC9L30907CarWashInfoDataDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);

            return list;
        }

        /// <summary>
        /// 拭上情報一覧を取得する
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>拭上情報</returns>
        public List<IC9L30907WipeUpInfoDataDTO> GetWipeUpInfo(string kaisyaCd, string tenpoCd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                // TODO:SQL要修正
                //sql.AppendLine("-- エリア情報一覧取得(IC9L30907)");
                //sql.AppendLine("SELECT ");
                //sql.AppendLine("  T1.CD_TAREA, ");
                //sql.AppendLine("  T1.KB_TAREA, ");
                //sql.AppendLine("  T1.MJ_TANAME, ");
                //sql.AppendLine("  ROW_NUMBER() OVER (ORDER BY T1.CD_TAREA ASC) NO_DISPODR, ");
                //sql.AppendLine("  CASE WHEN T1.KB_DISPCAPA = '0' THEN '' ELSE TO_CHAR(COUNT(T1.CD_TAREA)) END CAPACITY_TABLE, ");
                //sql.AppendLine("  CASE WHEN T1.KB_DISPCAPA = '0' THEN '' ELSE TO_CHAR(SUM(CASE WHEN T2.CD_KAISYA IS NULL THEN '1' ELSE '0' END)) END EMPTY_TABLE, ");
                //sql.AppendLine("  T1.KB_MANSEKI ");
                //sql.AppendLine("FROM ");
                //sql.AppendLine("  ( ");
                //sql.AppendLine("    SELECT ");
                //sql.AppendLine("      L301M.CD_KAISYA, ");
                //sql.AppendLine("      L301M.CD_TENPO, ");
                //sql.AppendLine("      L301M.CD_TAREA, ");
                //sql.AppendLine("      L301M.KB_TAREA, ");
                //sql.AppendLine("      L301M.MJ_TANAME, ");
                //sql.AppendLine("      L301M.KB_DISPCAPA,  ");
                //sql.AppendLine("      L301M.KB_MANSEKI, ");
                //sql.AppendLine("      L302M.CD_TABLENO ");
                //sql.AppendLine("    FROM ");
                //sql.AppendLine("      TVWL301M L301M ");
                //sql.AppendLine("    LEFT JOIN TVWL302M L302M ");
                //sql.AppendLine("      ON  L301M.CD_KAISYA   = L302M.CD_KAISYA ");
                //sql.AppendLine("      AND L301M.CD_TENPO    = L302M.CD_TENPO ");
                //sql.AppendLine("      AND L301M.CD_TAREA    = L302M.CD_TAREA ");
                //sql.AppendLine("    WHERE ");
                //sql.AppendLine("        L301M.CD_KAISYA     = :CD_KAISYA ");
                //sql.AppendLine("    AND L301M.CD_TENPO      = :CD_TENPO ");
                //sql.AppendLine("  ) T1 ");
                //sql.AppendLine("  LEFT JOIN ( SELECT ");
                //sql.AppendLine("                L310T.CD_KAISYA, ");
                //sql.AppendLine("                L310T.CD_TENPO, ");
                //sql.AppendLine("                L310T.CD_TAREA, ");
                //sql.AppendLine("                L310T.CD_TABLENO ");
                //sql.AppendLine("              FROM ");
                //sql.AppendLine("                TVWL310T L310T ");
                //sql.AppendLine("              WHERE ");
                //sql.AppendLine("                  L310T.CD_KAISYA   = :CD_KAISYA ");
                //sql.AppendLine("              AND L310T.CD_TENPO    = :CD_TENPO ");
                //sql.AppendLine("              AND L310T.KB_DELETE   = :KB_DELETE ");
                //sql.AppendLine("              AND L310T.DD_TAITEN IS NULL ");
                //sql.AppendLine("              AND L310T.DT_SAKUSEI >= TO_DATE(TO_CHAR(SYSDATE,   'YYYY-MM-DD'), 'YYYY-MM-DD')");
                //sql.AppendLine("              AND L310T.DT_SAKUSEI <  TO_DATE(TO_CHAR(SYSDATE +1,'YYYY-MM-DD'), 'YYYY-MM-DD')");
                //sql.AppendLine("              GROUP BY L310T.CD_KAISYA, L310T.CD_TENPO, L310T.CD_TAREA, L310T.CD_TABLENO");
                //sql.AppendLine("  ) T2 ");
                //sql.AppendLine("  ON ");
                //sql.AppendLine("      T1.CD_KAISYA  = T2.CD_KAISYA ");
                //sql.AppendLine("  AND T1.CD_TENPO   = T2.CD_TENPO ");
                //sql.AppendLine("  AND T1.CD_TAREA   = T2.CD_TAREA ");
                //sql.AppendLine("  AND T1.CD_TABLENO = T2.CD_TABLENO ");
                //sql.AppendLine("GROUP BY ");
                //sql.AppendLine("  T1.CD_TAREA, T1.KB_TAREA, T1.MJ_TANAME, T1.KB_DISPCAPA, T1.KB_MANSEKI  ");
                //sql.AppendLine("ORDER BY ");
                //sql.AppendLine("    NO_DISPODR ");

                //command.CommandText = sql.ToString();

                //// パラメータ構築
                //command.Add(":CD_KAISYA", kaisyaCd);
                //command.Add(":CD_TENPO", tenpoCd);
                //command.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);

                // 実行
                this.Fill(dt, command);
            }

            List<IC9L30907WipeUpInfoDataDTO> list = new List<IC9L30907WipeUpInfoDataDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);

            return list;
        }
        
        #endregion
    }
}

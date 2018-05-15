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
using Lexus.Omotenashi.L3DbAccess.DTO.IC9L30326;

namespace Lexus.Omotenashi.L3DbAccess.Repository.WebService
{
    public class IC9L30919Repository : BaseRepository, IIC9L30919Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public IC9L30919Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド
        /// <summary>
        /// PIM/Watch用洗車待ち時間取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>IC9L30919_PIM/Watch用洗車待ち時間取得モデルDTOリスト</returns>
        public List<IC9L30919WaitWashListDTO> GetWaitWashList(string kaisyaCd, string tenpoCd)
        {
            var cmd = Connection.CreateCommand();

            var sb = new StringBuilder();

            sb.AppendLine("--PIM/Watch用洗車待ち時間取得-1                                                                       ");
            sb.AppendLine("SELECT                                                                                                ");
            sb.AppendLine("      L315T.DD_WASHPLAN  --洗車計画日                                                                 ");
            sb.AppendLine("     ,L315T.NO_WASH      --洗車No                                                                     ");
            sb.AppendLine("     ,L315T.CD_VCL       --車両ID                                                                     ");
            sb.AppendLine("     ,L315T.CD_YOYAKU    --予約ID                                                                      ");
            sb.AppendLine("     ,L315T.CD_RTT       --来店通知ID                                                                  ");
            sb.AppendLine("     ,L315T.KB_RESERV    --予約区分                                                                    ");
            sb.AppendLine("     ,L315T.KB_LINK      --連携区分                                                                    ");
            sb.AppendLine("     ,L315T.DT_WORKCOMP  --作業完了予定日                                                              ");
            sb.AppendLine("     ,L315T.DT_RFIDLINK  --セルフ洗車紐付け日時                                                        ");
            sb.AppendLine("     ,L315T.MJ_TAGINFO   --洗車RFタグ情報                                                             ");
            sb.AppendLine("     ,L105M.MJ_NYUSYUKKO --入出庫区分名称                                                             ");
            sb.AppendLine("     ,CASE WHEN L315T.KB_LINK = :KB_LINK_OMOTENASHI THEN CONCAT('洗車', L315T.MJ_TAGINFO)            ");
            sb.AppendLine("         ELSE L105M.MJ_NYUSYUKKO                                                                     ");
            sb.AppendLine("      END AS TAGNAME     --チップタイトル                                                             ");
            sb.AppendLine("FROM TVWL315T L315T                                                                                  ");
            sb.AppendLine("LEFT JOIN TVWL313T L313T                                                                             ");
            sb.AppendLine("     ON L315T.CD_KAISYA = L313T.CD_KAISYA                                                            ");
            sb.AppendLine("     AND L315T.CD_TENPO = L313T.CD_TENPO                                                             ");
            sb.AppendLine("     AND L315T.NO_WASH = L313T.NO_WASH                                                               ");
            sb.AppendLine("     AND L315T.DD_WASHPLAN = L313T.DD_WASHPLAN                                                       ");
            sb.AppendLine("LEFT JOIN TVWL101T L101T                                                                             ");
            sb.AppendLine("     ON L315T.CD_KAISYA = L101T.CD_KAISYA                                                            ");
            sb.AppendLine("     AND L315T.CD_TENPO = L101T.CD_TENPO                                                             ");
            sb.AppendLine("     AND L315T.CD_YOYAKU = L101T.CD_YOYAKU                                                           ");
            sb.AppendLine("LEFT JOIN TVWL105M L105M                                                                             ");
            sb.AppendLine("     ON L101T.CD_KAISYA = L105M.CD_KAISYA                                                            ");
            sb.AppendLine("     AND L101T.CD_TENPO = L105M.CD_TENPO                                                             ");
            sb.AppendLine("     AND L101T.CD_NYUSYUKKO = L105M.CD_NYUSYUKKO                                                     ");
            sb.AppendLine("WHERE                                                                                                ");
            sb.AppendLine("     L315T.CD_KAISYA = :CD_KAISYA                                                                    ");
            sb.AppendLine("     AND L315T.CD_TENPO = :CD_TENPO                                                                  ");
            sb.AppendLine("     AND L315T.DD_WASHPLAN = TO_CHAR(SYSDATE,   'YYYYMMDD')                                          ");
            sb.AppendLine("     AND L313T.CD_WASHSTAT = :CD_WASHSTAT_WAIT                                                       ");
            sb.AppendLine("     AND L315T.KB_DELETE = :KB_DELETE                                                                ");
            sb.AppendLine("AND (                                                                                                ");
            sb.AppendLine("        (                                                                                            ");
            sb.AppendLine("            L315T.KB_LINK = :KB_LINK_OMOTENASHI                                                      ");
            sb.AppendLine("            AND L315T.DT_RFIDLINK = TO_CHAR(SYSDATE, 'YYYYMMDD')                                     ");
            sb.AppendLine("        )                                                                                            ");
            sb.AppendLine("        OR L315T.KB_LINK = :KB_LINK_SMB                                                              ");
            sb.AppendLine("    )                                                                                                ");

            cmd.CommandText = sb.ToString();

            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd);
            cmd.Add(":CD_WASHSTAT_WAIT", L3Constant.DB.CD_WASHSTAT.WAIT);
            cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);
            cmd.Add(":KB_LINK_OMOTENASHI",L3Constant.DB.KB_LINK.OMOTENASHI);
            cmd.Add(":KB_LINK_SMB", L3Constant.DB.KB_LINK.SMB);

            var dt = new DataTable();
            Fill(dt, cmd);

            var listDTO = new List<IC9L30919WaitWashListDTO>();
            CommonUtil.SetDTOListValueFromDataTable<IC9L30919WaitWashListDTO>(listDTO, dt);
            return listDTO;
        }

        /// <summary>
        /// PIM/Watch用洗車待ち時間取得(洗車中)
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>IC9L30919_PIM/Watch用洗車待ち時間取得(洗車中)モデルDTO</returns>
        public IC9L30919StartedWashInfoDTO GetStartedWashInfo(string kaisyaCd, string tenpoCd)
        {
            var cmd = Connection.CreateCommand();

            var sb = new StringBuilder();

            sb.AppendLine("--PIM/Watch用洗車待ち時間取得2                                                     ");
            sb.AppendLine("SELECT                                                                            ");
            sb.AppendLine("     CURRENTWASH.DT_WASHST                                                        ");
            sb.AppendLine("FROM (                                                                            ");
            sb.AppendLine("     SELECT                                                                       ");
            sb.AppendLine("     L313T.DT_WASHST    --洗車開始実績日時                                         ");
            sb.AppendLine("     FROM TVWL315T L315T                                                          ");
            sb.AppendLine("     LEFT JOIN TVWL313T L313T                                                     ");
            sb.AppendLine("       ON L315T.CD_KAISYA = L313T.CD_KAISYA                                       ");
            sb.AppendLine("       AND L315T.CD_TENPO = L313T.CD_TENPO                                        ");
            sb.AppendLine("       AND L315T.NO_WASH = L313T.NO_WASH                                          ");
            sb.AppendLine("       AND L315T.DD_WASHPLAN = L313T.DD_WASHPLAN                                  ");
            sb.AppendLine("     WHERE                                                                        ");
            sb.AppendLine("     L315T.CD_KAISYA = :CD_KAISYA                                                 ");
            sb.AppendLine("     AND L315T.CD_TENPO = :CD_TENPO                                               ");
            sb.AppendLine("     AND L315T.DD_WASHPLAN = TO_CHAR(SYSDATE,   'YYYYMMDD')                       ");
            sb.AppendLine("     AND L313T.CD_WASHSTAT = :CD_WASHSTAT  --10:作業中                            ");
            sb.AppendLine("     AND L315T.KB_DELETE = :KB_DELETE                                             ");
            sb.AppendLine("     AND (                                                                        ");
            sb.AppendLine("             (                                                                    ");
            sb.AppendLine("                 L315T.KB_LINK = :KB_LINK_OMOTENASHI                              ");
            sb.AppendLine("                 AND L315T.DT_RFIDLINK = TO_CHAR(SYSDATE,   'YYYYMMDD')           ");
            sb.AppendLine("             ) OR L315T.KB_LINK = :KB_LINK_SMB                                    ");
            sb.AppendLine("         )                                                                        ");
            sb.AppendLine("     ORDER BY L313T.DT_WASHST DESC                                                ");
            sb.AppendLine(") CURRENTWASH                                                                     ");
            sb.AppendLine("WHERE                                                                             ");
            sb.AppendLine("     ROWNUM = 1                                                                   ");


            cmd.CommandText = sb.ToString();

            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd);
            cmd.Add(":CD_WASHSTAT_WAIT", L3Constant.DB.CD_WASHSTAT.WORKING);
            cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);
            cmd.Add(":KB_LINK_OMOTENASHI", L3Constant.DB.KB_LINK.OMOTENASHI);
            cmd.Add(":KB_LINK_SMB", L3Constant.DB.KB_LINK.SMB);

            var dt = new DataTable();
            Fill(dt, cmd);

            var DTO = new IC9L30919StartedWashInfoDTO();
            CommonUtil.SetDTOValueFromDataTable(DTO, dt);
            return DTO;
        }

        /// <summary>
        /// 1時間あたりの洗車可能台数取得
        /// </summary>
        /// /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="washMinute">洗車時間帯</param>
        /// <returns>IC9L30919_1時間あたりの洗車可能台数取得モデルDTO</returns>
        public IC9L30919GetHourSpecDTO GetHourSpec(string kaisyaCd, string tenpoCd, int washMinute)
        {
            var cmd = Connection.CreateCommand();

            var sb = new StringBuilder();

            sb.AppendLine("-- 車両作業実績テーブルから1時間あたりの洗車可能台数取得");
            sb.AppendLine(" SELECT");
            sb.AppendLine("          L314M.NO_HOURSPEC");
            sb.AppendLine(" FROM     TVWL314M L314M");
            sb.AppendLine(" WHERE    L314M.CD_KAISYA  = :CD_KAISYA");
            sb.AppendLine(" AND      L314M.CD_TENPO   = :CD_TENPO");
            sb.AppendLine(" AND      '*' = TRIM(L314M.DD_WASHPLAN)");
            sb.AppendLine(" AND      L314M.TM_WASHHOUR = :TM_WASHHOUR");
            cmd.CommandText = sb.ToString();

            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd);
            cmd.Add(":TM_WASHHOUR", washMinute);

            var dt = new DataTable();
            Fill(dt, cmd);

            var DTO = new IC9L30919GetHourSpecDTO();
            CommonUtil.SetDTOValueFromDataTable(DTO, dt);
            return DTO;
        }
        #endregion
    }
}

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
        public List<IC9L30919WaitWashListDTO> GetWaitWashList(string kaisyaCd,string tenpoCd)
        {
            var cmd = Connection.CreateCommand();

            var sb = new StringBuilder();

            sb.AppendLine("--PIM/Watch用洗車待ち時間取得-1                                                                      ");
            sb.AppendLine("select                                                                                                            ");
            sb.AppendLine("rownum,                                                                                                        ");
            sb.AppendLine(" L315T.DD_WASHPLAN  --洗車計画日                                                                 ");
            sb.AppendLine(",L315T.NO_WASH      --洗車No                                                                          ");
            sb.AppendLine(",L315T.CD_VCL       --車両ID                                                                             ");
            sb.AppendLine(",L315T.CD_YOYAKU    --予約ID                                                                          ");
            sb.AppendLine(",L315T.CD_RTT       --来店通知ID                                                                       ");
            sb.AppendLine(",L315T.KB_RESERV    --予約区分                                                                        ");
            sb.AppendLine(",L315T.KB_LINK      --連携区分                                                                          ");
            sb.AppendLine(",L315T.DT_WORKCOMP  --作業完了予定日                                                           ");
            sb.AppendLine(",L315T.DT_RFIDLINK  --セルフ洗車紐付け日時                                                      ");
            sb.AppendLine(",L315T.MJ_TAGINFO   --洗車RFタグ情報                                                              ");
            sb.AppendLine(",L105M.MJ_NYUSYUKKO --入出庫区分名称                                                           ");
            sb.AppendLine(",CASE WHEN L315T.KB_RESERV = '01' THEN CONCAT('洗車', L315T.MJ_TAGINFO) ");
            sb.AppendLine("      ELSE L105M.MJ_NYUSYUKKO                                                                    ");
            sb.AppendLine(" END AS TAGNAME     --チップタイトル                                                            ");
            sb.AppendLine(",CASE WHEN L315T.KB_RESERV = '01' THEN L315T.DT_WORKCOMP + 4/1440      ");
            sb.AppendLine("      ELSE L315T.DT_WORKCOMP                                                                     ");
            sb.AppendLine(" END AS DT_CALC_WORKCOMP      --作業完了時間(計算値)                                 ");
            sb.AppendLine("From tvwl315T L315T                                                                                    ");
            sb.AppendLine("left join tvwl313t L313T                                                                                 ");
            sb.AppendLine("  on L315T.CD_KAISYA = L313T.CD_KAISYA                                                     ");
            sb.AppendLine("  and L315T.CD_TENPO = L313T.CD_TENPO                                                      ");
            sb.AppendLine("  and L315T.NO_WASH = L313T.NO_WASH                                                       ");
            sb.AppendLine("  and L315T.DD_WASHPLAN = L313T.DD_WASHPLAN                                        ");
            sb.AppendLine("left join tvwl101T L101T                                                                                 ");
            sb.AppendLine("  on L315T.CD_KAISYA = L101T.CD_KAISYA                                                     ");
            sb.AppendLine("  and L315T.CD_TENPO = L101T.CD_TENPO                                                      ");
            sb.AppendLine("  and L315T.CD_YOYAKU = L101T.CD_YOYAKU                                                 ");
            sb.AppendLine("left join tvwl105M L105M                                                                                ");
            sb.AppendLine("  on L101T.CD_KAISYA = L105M.CD_KAISYA                                                    ");
            sb.AppendLine("  and L101T.CD_TENPO = L105M.CD_TENPO                                                     ");
            sb.AppendLine("  and L101T.CD_NYUSYUKKO = L105M.CD_NYUSYUKKO                                    ");
            sb.AppendLine("where                                                                                                          ");
            sb.AppendLine("L315T.cd_kaisya = :CD_KAISYA                                                                           ");
            sb.AppendLine("and L315T.cd_tenpo = :CD_TENPO                                                                       ");
            sb.AppendLine("and L315T.dd_washplan = TO_CHAR(SYSDATE,   'YYYYMMDD')                                                              ");
            sb.AppendLine("and L313T.CD_WASHSTAT = :CD_WASHSTAT_WAIT                                                                     ");
            sb.AppendLine("and L315T.kb_delete = :KB_DELETE                                                                               ");
            sb.AppendLine("and ((L315T.KB_RESERV = :KB_RESERV_FREE and L315T.DT_RFIDLINK = TO_CHAR(SYSDATE,   'YYYYMMDD')) or L315T.KB_RESERV = KB_RESERV_YOYAKU);");

            cmd.CommandText = sb.ToString();

            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd);
            cmd.Add(":CD_WASHSTAT_WAIT", L3Constant.DB.CD_WASHSTAT.WAIT);
            cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);
            cmd.Add(":KB_RESERV_FREE", L3Constant.DB.KB_RESERV.FREE);
            cmd.Add(":KB_RESERV_YOYAKU", L3Constant.DB.KB_RESERV.RESERV);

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
        /// <returns>IC9L30919_PIM/Watch用洗車待ち時間取得(洗車中)モデルDTOリスト</returns>
        public List<IC9L30919StartedWashListDTO> GetStartedWashList(string kaisyaCd, string tenpoCd)
        {
            var cmd = Connection.CreateCommand();

            var sb = new StringBuilder();

            sb.AppendLine("--PIM/Watch用洗車待ち時間取得2                                                                                                ");
            sb.AppendLine("select * from (                                                                                                                        ");
            sb.AppendLine("select                                                                                                                                     ");
            sb.AppendLine("L313T.DT_WASHST    --洗車開始実績日時                                                                                    ");
            sb.AppendLine("From tvwl315T L315T                                                                                                              ");
            sb.AppendLine("left join tvwl313t L313T                                                                                                           ");
            sb.AppendLine("  on L315T.CD_KAISYA = L313T.CD_KAISYA                                                                               ");
            sb.AppendLine("  and L315T.CD_TENPO = L313T.CD_TENPO                                                                                ");
            sb.AppendLine("  and L315T.NO_WASH = L313T.NO_WASH                                                                                ");
            sb.AppendLine("  and L315T.DD_WASHPLAN = L313T.DD_WASHPLAN                                                                  ");
            sb.AppendLine("where                                                                                                                                    ");
            sb.AppendLine("L315T.cd_kaisya = :CD_KAISYA                                                                                               ");
            sb.AppendLine("and L315T.cd_tenpo = :CD_TENPO                                                                                        ");
            sb.AppendLine("and L315T.dd_washplan = TO_CHAR(SYSDATE,   'YYYYMMDD')                                                 ");
            sb.AppendLine("and L313T.CD_WASHSTAT = :CD_WASHSTAT  --10:作業中                                                                             ");
            sb.AppendLine("and L315T.kb_delete = :KB_DELETE                                                                                                        ");
            sb.AppendLine("and ((L315T.KB_RESERV = :KB_RESERV_FREE and L315T.DT_RFIDLINK = TO_CHAR(SYSDATE,   'YYYYMMDD')) or L315T.KB_RESERV = :KB_RESERV_YOYAKU)");
            sb.AppendLine("order by L313T.DT_WASHST desc                                                                                             ");
            sb.AppendLine(")                                                                                                                                            ");
            sb.AppendLine("where rownum = 1                                                                                                                  ");


            cmd.CommandText = sb.ToString();

            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd);
            cmd.Add(":CD_WASHSTAT_WAIT", L3Constant.DB.CD_WASHSTAT.WORKING);
            cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);
            cmd.Add(":KB_RESERV_FREE", L3Constant.DB.KB_RESERV.FREE);
            cmd.Add(":KB_RESERV_YOYAKU", L3Constant.DB.KB_RESERV.RESERV);

            var dt = new DataTable();
            Fill(dt, cmd);

            var listDTO = new List<IC9L30919StartedWashListDTO>();
            CommonUtil.SetDTOListValueFromDataTable<IC9L30919StartedWashListDTO>(listDTO, dt);
            return listDTO;
        }
        #endregion
    }
}

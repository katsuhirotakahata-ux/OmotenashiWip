using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;

namespace Lexus.Omotenashi.L0DbAccess
{
    public class OC9L00215Repository : BaseRepository, IOC9L00215Repository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId"></param>
        /// <param name="userId"></param>
        /// <param name="connection"></param>
        public OC9L00215Repository(BaseDbAccessContext context)
            : base(context)
        {
        }

        /// <summary>
        /// テーブル情報を取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        public List<OC9L00215TableInfoDTO> GetTableInfo(string cdKaisya, string cdTenpo)
        {

            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" -- 来店者メモ情報(SC9L00215-1)");
            sb.AppendLine("    SELECT L301M.CD_TAREA  ,   ");
            sb.AppendLine("           L301M.KB_TAREA,     ");
            sb.AppendLine("           L301M.MJ_TANAME ,   ");
            sb.AppendLine("           L302M.CD_TABLENO    ");
            sb.AppendLine("      FROM TVWL301M L301M      ");
            sb.AppendLine(" LEFT JOIN TVWL302M L302M      ");
            sb.AppendLine("        ON L301M.CD_HANBAITEN = L302M.CD_HANBAITEN ");
            sb.AppendLine("       AND L301M.CD_KAISYA = L302M.CD_KAISYA ");
            sb.AppendLine("       AND L301M.CD_TENPO  = L302M.CD_TENPO  ");
            sb.AppendLine("       AND L301M.CD_TAREA  = L302M.CD_TAREA  ");
            sb.AppendLine("   WHERE L301M.CD_HANBAITEN   = :CD_HANBAITEN      ");
            sb.AppendLine("     AND L301M.CD_KAISYA   = :CD_KAISYA      ");
            sb.AppendLine("     AND L301M.CD_TENPO    = :CD_TENPO       ");
            sb.AppendLine("   ORDER BY CD_TAREA , CD_TABLENO            ");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_TENPO", cdTenpo);

            DataTable dt = new DataTable();
            this.Fill(dt, command);

            var data = new List<OC9L00215TableInfoDTO>();
            CommonUtil.SetDTOListValueFromDataTable(data, dt);
            return data;
        }

        /// <summary>
        /// 来店者情報を取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        public OC9L00215VisitorInfoDTO GetVisitorInfo(string cdKaisya, string cdTenpo, decimal cstmrId)
        {

            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" -- 来店者メモ情報(SC9L00215-2)");
            sb.AppendLine("   SELECT L301T.CD_CSTMR       ");
            sb.AppendLine("        , L303M.MJ_DNAME       ");
            sb.AppendLine("        , L301T.DT_TJISSEKI    ");
            sb.AppendLine("        , L010T.MJ_RTMEMO      ");
            sb.AppendLine("     FROM TVWL301T L301T       ");
            sb.AppendLine("LEFT JOIN TVWL303M L303M       ");
            sb.AppendLine("       ON L301T.CD_HANBAITEN = L303M.CD_HANBAITEN ");
            sb.AppendLine("      AND L301T.CD_KAISYA = L303M.CD_KAISYA ");
            sb.AppendLine("      AND L301T.CD_TENPO  = L303M.CD_TENPO  ");
            sb.AppendLine("      AND L301T.CD_DRINK  = L303M.CD_DRINK  ");
            sb.AppendLine("LEFT JOIN TVWL010T L010T       ");
            sb.AppendLine("       ON L301T.CD_HANBAITEN  = L010T.CD_HANBAITEN  ");
            sb.AppendLine("      AND L301T.CD_CSTMR  = L010T.CD_CSTMR  ");
            sb.AppendLine("    WHERE L301T.CD_HANBAITEN = :CD_HANBAITEN      ");
            sb.AppendLine("      AND L301T.CD_KAISYA = :CD_KAISYA      ");
            sb.AppendLine("      AND L301T.CD_TENPO  = :CD_TENPO       ");
            sb.AppendLine("      AND L301T.CD_CSTMR  = :CD_CSTMR       ");
            sb.AppendLine("      AND L301T.DD_RAITEN = :NOW_DATE       ");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_TENPO", cdTenpo);
            command.Add(":CD_CSTMR", cstmrId);
            command.Add(":NOW_DATE", DateTime.Now.ToString(L3Constant.Format.DD_RAITEN));

            DataTable dt = new DataTable();
            this.Fill(dt, command);

            var data = new OC9L00215VisitorInfoDTO();
            CommonUtil.SetDTOValueFromDataTable(data, dt);

            // レコード数を設定する
            data.cnt = dt.Rows.Count;
            return data;
        }

        /// <summary>
        /// チップ情報を取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        public OC9L00215ChipInfoDTO GetChipInfo(string cdKaisya, string cdTenpo, decimal rttId, decimal chipNo)
        {

            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" -- 来店者メモ情報(SC9L00215-3)");
            sb.AppendLine("   SELECT L227T.CD_KAOTUTI ");
            sb.AppendLine("        , L310T.CD_TAREA   ");
            sb.AppendLine("        , L310T.CD_TABLENO ");
            sb.AppendLine("     FROM TVWL310T L310T   ");
            sb.AppendLine("LEFT JOIN TVWL227T L227T   ");
            sb.AppendLine("       ON L310T.CD_HANBAITEN    = L227T.CD_HANBAITEN   ");
            sb.AppendLine("      AND L310T.CD_RTT    = L227T.CD_RTT   ");
            sb.AppendLine("      AND L310T.CD_CSTMR  = L227T.CD_CSTMR ");
            sb.AppendLine("    WHERE L310T.CD_HANBAITEN = :CD_HANBAITEN     ");
            sb.AppendLine("      AND L310T.CD_KAISYA = :CD_KAISYA     ");
            sb.AppendLine("      AND L310T.CD_TENPO  = :CD_TENPO      ");
            sb.AppendLine("      AND L310T.CD_RTT    = :CD_RTT        ");
            sb.AppendLine("      AND L310T.NO_RCHIP  = :NO_RCHIP      ");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_TENPO", cdTenpo);
            command.Add(":CD_RTT", rttId);
            command.Add(":NO_RCHIP", chipNo);

            DataTable dt = new DataTable();
            this.Fill(dt, command);

            var data = new OC9L00215ChipInfoDTO();
            CommonUtil.SetDTOValueFromDataTable(data, dt);
            
            return data;
        }

        /// <summary>
        /// 来店者メモ情報を更新
        /// </summary>
        /// <param name="cstmrId"></param>
        /// <param name="memo"></param>
        /// <returns></returns>
        public int SetVisitorMemo(decimal cstmrId, string memo)
        {

            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" -- 来店者メモ更新(SC9L00215-4)");
            sb.AppendLine(" UPDATE TVWL010T               ");
            sb.AppendLine("    SET MJ_RTMEMO = :MJ_RTMEMO ");
            sb.AppendLine("  WHERE CD_HANBAITEN  = :CD_HANBAITEN  ");
            sb.AppendLine("  AND CD_CSTMR  = :CD_CSTMR  ");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_CSTMR", cstmrId);
            if (memo == null)
            {
                command.Add(":MJ_RTMEMO", DBNull.Value);
            }
            else 
            {
                command.Add(":MJ_RTMEMO", memo);
            }

            return this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// 指定店内エリア内に同じ来店通知IDのチップの数
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <param name="cdTare"></param>
        /// <returns></returns>
        public int GetSameTenpoAreaChipCnt(string cdKaisya, string cdTenpo, decimal rttId, decimal chipNo, string cdTare)
        {

            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" -- 来店者メモ - コピーチップ(SC9L00215-5)");
            sb.AppendLine(" SELECT COUNT(1) AS CNT ");
            sb.AppendLine("   FROM TVWL310T L310T ");
            sb.AppendLine("  WHERE CD_HANBAITEN =  :CD_HANBAITEN ");
            sb.AppendLine("    AND CD_KAISYA =  :CD_KAISYA ");
            sb.AppendLine("    AND CD_TENPO  =  :CD_TENPO  ");
            sb.AppendLine("    AND CD_RTT    =  :CD_RTT    ");
            sb.AppendLine("    AND CD_TAREA  =  :CD_TAREA  ");
            sb.AppendLine("    AND NO_RCHIP  <> :NO_RCHIP  ");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_TENPO", cdTenpo);
            command.Add(":CD_RTT", rttId);
            command.Add(":CD_TAREA", cdTare);
            command.Add(":NO_RCHIP", chipNo);

            DataTable dt = new DataTable();
            this.Fill(dt, command);

            int cnt = 0;
            if ((dt != null) && (dt.Rows.Count > 0)) {
                int.TryParse(dt.Rows[0][0].ToString(), out cnt);
            }

            return cnt;
        }

    }
}

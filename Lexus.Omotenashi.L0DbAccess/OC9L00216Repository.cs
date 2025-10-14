using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;

namespace Lexus.Omotenashi.L0DbAccess
{
    public class OC9L00216Repository : BaseRepository, IOC9L00216Repository
    {
        #region コンストラクタ
        public OC9L00216Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド
        /// <summary>
        /// 呈茶マスタ取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>選択可能な飲物リスト</returns>
        public List<OC9L00216DTO.OC9L00216_Drink_DTO> GetTeicyaMaster(string kaisyaCd, string tenpoCd)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("-- 呈茶実績登録画面(OC9L00216-1)");
            sb.AppendLine("SELECT");
            sb.AppendLine("	CD_DRINK,");
            sb.AppendLine("	MJ_DNAME,");
            sb.AppendLine("	MJ_DNAMEA");
            sb.AppendLine("FROM");
            sb.AppendLine("	TVWL303M");
            sb.AppendLine("WHERE");
            sb.AppendLine("      CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("  AND CD_KAISYA = :CD_KAISYA");
            sb.AppendLine("  AND CD_TENPO  = :CD_TENPO");
            sb.AppendLine("  AND KB_DISP   = :KB_DISP");
            sb.AppendLine("  AND KB_DELETE = :KB_DELETE");
            sb.AppendLine("ORDER BY");
            sb.AppendLine("    NU_DISPORDR");

            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText = sb.ToString();
            cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd);
            cmd.Add(":KB_DISP", L3Constant.DB.KB_DISP.DISP);
            cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);

            var dt = new DataTable();
            this.Fill(dt, cmd);
            var list = new List<OC9L00216DTO.OC9L00216_Drink_DTO>();
            CommonUtil.SetDTOListValueFromDataTable<OC9L00216DTO.OC9L00216_Drink_DTO>(list, dt);
            return list;
        }

        /// <summary>
        /// お客様情報の取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns>お客様情報</returns>
        public List<OC9L00216DTO.OC9L00216_Visitor_DTO> GetCustomerData(string kaisyaCd, string tenpoCd, decimal rttCd)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("-- 呈茶実績登録画面(OC9L00216-2)");
            sb.AppendLine("SELECT ");
            sb.AppendLine("  L227T.CD_CSTMR    AS CSTMR,");
            sb.AppendLine("  L226T.MJ_SKAOIMG  AS KAO_IMG,");
            sb.AppendLine("  L227T.KB_ZOKUGARA AS ZOKUGARA, ");
            sb.AppendLine("  NVL ( L301T.KB_THUYO , '0') AS THUYO");
            sb.AppendLine("FROM ");
            sb.AppendLine("  TVWL225T L225T ");
            sb.AppendLine("LEFT JOIN TVWL227T L227T ");
            sb.AppendLine("       ON L225T.CD_HANBAITEN    = L227T.CD_HANBAITEN ");
            sb.AppendLine("      AND L225T.CD_RTT     = L227T.CD_RTT ");
            sb.AppendLine("LEFT JOIN TVWL226T L226T ");
            sb.AppendLine("       ON L226T.CD_HANBAITEN = L227T.CD_HANBAITEN ");
            sb.AppendLine("      AND L226T.CD_KAOTUTI = L227T.CD_KAOTUTI ");
            sb.AppendLine("LEFT JOIN TVWL301T L301T ");
            sb.AppendLine("       ON L301T.CD_HANBAITEN  = L226T.CD_HANBAITEN ");
            sb.AppendLine("      AND L301T.CD_KAISYA  = L226T.CD_KAISYA ");
            sb.AppendLine("      AND L301T.CD_TENPO   = L226T.CD_TENPO ");
            sb.AppendLine("      AND L301T.CD_CSTMR   = L227T.CD_CSTMR ");
            sb.AppendLine("      AND L301T.DD_RAITEN  = :NOW_DATE      ");
            sb.AppendLine("WHERE");
            sb.AppendLine("      L227T.CD_HANBAITEN        = :CD_HANBAITEN");
            sb.AppendLine("      AND L227T.CD_RTT         = :CD_RTT");
            sb.AppendLine("ORDER BY");
            sb.AppendLine("  L227T.KB_ZOKUGARA , L227T.CD_CSTMR");

            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText = sb.ToString();
            cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
            cmd.Add(":CD_RTT", rttCd);
            cmd.Add(":NOW_DATE", DateTime.Now.ToString(L3Constant.Format.DD_RAITEN));

            var dt = new DataTable();
            this.Fill(dt, cmd);
            var list = new List<OC9L00216DTO.OC9L00216_Visitor_DTO>();
            CommonUtil.SetDTOListValueFromDataTable<OC9L00216DTO.OC9L00216_Visitor_DTO>(list, dt);
            return list;
        }
        
        /// <summary>
        /// 座席情報の取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="rchipNo">チップID</param>
        /// <returns>取得結果</returns>
        public OC9L00216DTO.OC9L00216_MyLocation_DTO GetMyLocation(string kaisyaCd, string tenpoCd, decimal rttCd, decimal rchipNo)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("-- 呈茶実績登録画面(OC9L00216-3)");
            sb.AppendLine("SELECT");
            sb.AppendLine("  L301M.CD_TAREA,");
            sb.AppendLine("  L301M.MJ_TANAME,");
            sb.AppendLine("  L310T.CD_TABLENO,");
            sb.AppendLine("  L310T.KB_TSIJI");
            sb.AppendLine("FROM ");
            sb.AppendLine("  TVWL301M L301M");
            sb.AppendLine("INNER JOIN TVWL310T L310T");
            sb.AppendLine("  ON  L301M.CD_HANBAITEN = L310T.CD_HANBAITEN");
            sb.AppendLine("  AND L301M.CD_KAISYA = L310T.CD_KAISYA");
            sb.AppendLine("  AND L301M.CD_TENPO  = L310T.CD_TENPO");
            sb.AppendLine("  AND L301M.CD_TAREA  = L310T.CD_TAREA");
            sb.AppendLine("WHERE");
            sb.AppendLine("      L310T.CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("  AND L310T.CD_KAISYA = :CD_KAISYA");
            sb.AppendLine("  AND L310T.CD_TENPO  = :CD_TENPO");
            sb.AppendLine("  AND L310T.CD_RTT    = :CD_RTT");
            sb.AppendLine("  AND L310T.NO_RCHIP  = :NO_RCHIP");

            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText = sb.ToString();
            cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd);
            cmd.Add(":CD_RTT", rttCd);
            cmd.Add(":NO_RCHIP", rchipNo);

            var dt = new DataTable();
            this.Fill(dt, cmd);
            var obj = new OC9L00216DTO.OC9L00216_MyLocation_DTO();
            CommonUtil.SetDTOValueFromDataTable(obj, dt);
            return obj;
        }

        /// <summary>
        /// 店内エリア内のテーブルNoの取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tAreaCd">店内エリアコード</param>
        /// <returns>テーブルNoのリスト</returns>
        public List<OC9L00216DTO.OC9L00216_TableNo_DTO> GetTableNo(string kaisyaCd, string tenpoCd, decimal rttCd, decimal rchipNo)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("-- 呈茶実績登録画面(OC9L00216-4)");
            sb.AppendLine("SELECT");
            sb.AppendLine("  L302M.CD_TABLENO");
            sb.AppendLine("FROM");
            sb.AppendLine("  TVWL302M L302M ");
            sb.AppendLine("INNER JOIN TVWL310T L310T");
            sb.AppendLine("  ON  L302M.CD_HANBAITEN = L310T.CD_HANBAITEN");
            sb.AppendLine("  AND L302M.CD_KAISYA = L310T.CD_KAISYA");
            sb.AppendLine("  AND L302M.CD_TENPO  = L310T.CD_TENPO");
            sb.AppendLine("  AND L302M.CD_TAREA  = L310T.CD_TAREA");
            sb.AppendLine("WHERE");
            sb.AppendLine("      L310T.CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("  AND L310T.CD_KAISYA = :CD_KAISYA");
            sb.AppendLine("  AND L310T.CD_TENPO  = :CD_TENPO");
            sb.AppendLine("  AND L310T.CD_RTT    = :CD_RTT");
            sb.AppendLine("  AND L310T.NO_RCHIP  = :NO_RCHIP");
            sb.AppendLine("ORDER BY");
            sb.AppendLine("  CD_TABLENO");
            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText = sb.ToString();
            cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd);
            cmd.Add(":CD_RTT", rttCd);
            cmd.Add(":NO_RCHIP", rchipNo);

            var dt = new DataTable();
            this.Fill(dt, cmd);
            var list = new List<OC9L00216DTO.OC9L00216_TableNo_DTO>();
            CommonUtil.SetDTOListValueFromDataTable<OC9L00216DTO.OC9L00216_TableNo_DTO>(list, dt);
            return list;
        }

        /// <summary>
        /// 来店時紐づけ無し時に来店者のデータ取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns>お客様情報</returns>
        public List<OC9L00216DTO.OC9L00216_Visitor_DTO> GetUsedCarCustomerData(string kaisyaCd, string tenpoCd, decimal rttCd)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("-- 呈茶実績登録画面(OC9L00216-5)              ");
            sb.AppendLine("SELECT L310T.CD_CSTMR    AS CSTMR             ");
            sb.AppendLine("     , NULL              AS KAO_IMG           ");
            sb.AppendLine("     , L013T.KB_ZOKUGARA AS ZOKUGARA          ");
            sb.AppendLine("     , NVL ( L301T.KB_THUYO , '0')  AS THUYO  ");
            sb.AppendLine("  FROM TVWL310T L310T                         ");
            sb.AppendLine("LEFT JOIN TVWL301T L301T                      ");
            sb.AppendLine("    ON L310T.CD_HANBAITEN = L301T.CD_HANBAITEN");
            sb.AppendLine("   AND L310T.CD_KAISYA = L301T.CD_KAISYA      ");
            sb.AppendLine("   AND L310T.CD_TENPO  = L301T.CD_TENPO       ");
            sb.AppendLine("   AND L310T.CD_CSTMR  = L301T.CD_CSTMR       ");
            sb.AppendLine("   AND L301T.DD_RAITEN = :NOW_DATE            ");
            sb.AppendLine("LEFT JOIN TVWL225T L225T                      ");
            sb.AppendLine("    ON L310T.CD_HANBAITEN    = L225T.CD_HANBAITEN ");
            sb.AppendLine("   AND L310T.CD_RTT    = L225T.CD_RTT         ");
            sb.AppendLine("LEFT JOIN TVWL013T L013T                      ");
            sb.AppendLine("    ON L225T.CD_HANBAITEN   = L013T.CD_HANBAITEN  ");
            sb.AppendLine("   AND L225T.CD_VCL    = L013T.CD_VCL         ");
            sb.AppendLine("   AND L225T.CD_CSTMR  = L013T.CD_CSTMR       ");
            sb.AppendLine("   AND L310T.CD_CSTMR  = L013T.CD_KANRENCSTMR ");
            sb.AppendLine(" WHERE L310T.CD_HANBAITEN = :CD_HANBAITEN     ");
            sb.AppendLine("   AND L310T.CD_KAISYA = :CD_KAISYA           ");
            sb.AppendLine("   AND L310T.CD_TENPO  = :CD_TENPO            ");
            sb.AppendLine("   AND L310T.CD_RTT    = :CD_RTT              ");
            sb.AppendLine("   AND L310T.KB_RCHIP  = :KB_RCHIP            ");

            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText = sb.ToString();
            cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd);
            cmd.Add(":CD_RTT", rttCd);
            cmd.Add(":KB_RCHIP", L3Constant.DB.KB_RCHIP.PARENT);
            cmd.Add(":NOW_DATE", DateTime.Now.ToString(L3Constant.Format.DD_RAITEN));

            var dt = new DataTable();
            this.Fill(dt, cmd);
            var list = new List<OC9L00216DTO.OC9L00216_Visitor_DTO>();
            CommonUtil.SetDTOListValueFromDataTable<OC9L00216DTO.OC9L00216_Visitor_DTO>(list, dt);
            return list;
        }

        #endregion
    }
}

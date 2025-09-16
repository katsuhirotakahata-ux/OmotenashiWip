using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.Interface;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess
{
    /// <summary>
    /// OC9L00212_受付情報部品 データアクセス
    /// </summary>
    public class OC9L00212Repository : BaseRepository, IOC9L00212Repository
    {
        #region コンストラクタ
        public OC9L00212Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド

        /// <summary>
        /// ご用命入力補助マスタ データ取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>ご用命入力補助マスタ</returns>
        public List<SettingMasterDTO> GetInputAssistanceList(string kaisyaCd, string tenpoCd)
        {

            List<SettingMasterDTO> list = new List<SettingMasterDTO>();
            using (DbCommand command = this.Connection.CreateCommand())
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("SELECT");
                sb.AppendLine("  CD_GOYOMEI AS CD_SETTING");
                sb.AppendLine("  , MJ_TEXT AS MJ_SETTING");
                sb.AppendLine("  , MJ_VALUE AS MJ_SETVALUE");
                sb.AppendLine("  , CD_SORT");
                sb.AppendLine("FROM");
                sb.AppendLine("  TVWL220M");
                sb.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN");
                sb.AppendLine("  AND CD_KAISYA = :CD_KAISYA");
                sb.AppendLine("  AND CD_TENPO = :CD_TENPO");
                sb.AppendLine("  AND MJ_SIYOU = '1'/*1：使用中*/");
                sb.AppendLine("  ORDER BY CD_SORT");

                command.CommandText = sb.ToString();
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);

                DataTable dt = new DataTable();
                // TODO
                this.Fill(dt, command);

                CommonUtil.SetDTOListValueFromDataTable(list, dt);
            }

            return list;
        }

        /// <summary>
        /// 来店目的情報の取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns>来店目的情報</returns>
        public OC9L00212DTO GetOC9L00212(string kaisyaCd, string tenpoCd, decimal rttCd)
        {
           
            OC9L00212DTO dto = new OC9L00212DTO();
            using (DbCommand command = this.Connection.CreateCommand())
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("SELECT");
                sb.AppendLine("  T1.CD_UKEST");
                sb.AppendLine("  , T1.FG_YOTEI");
                sb.AppendLine("  , T2.CD_MOKUTEKI");
                sb.AppendLine("  , TO_CHAR(TO_DATE(T2.DD_HKYOTEI,'YYYYMMDD'),'MM/DD') AS DD_HKYOTEI");
                sb.AppendLine("  , TO_CHAR(TO_DATE(T2.TM_HKYOTEI,'HH24MI'),'HH24:MI') AS TM_HKYOTEI");
                sb.AppendLine("  , T2.MJ_SNTAGYME");
                sb.AppendLine("  , T1.KB_UMATIGAISYUTU");
                sb.AppendLine("  , TO_CHAR(TO_DATE(T1.DD_UMODORI,'YYYYMMDD'),'MM/DD') AS DD_UMODORI");
                sb.AppendLine("  , TO_CHAR(TO_DATE(T1.TM_UMODORI,'HH24MI'),'HH24:MI') AS TM_UMODORI");
                sb.AppendLine("  , T1.MJ_SNTAGYME AS MJ_USNTAGYME");
                sb.AppendLine("  , T1.CD_CSTMR");
                sb.AppendLine("  , T1.CD_VCL");
                sb.AppendLine("FROM");
                sb.AppendLine("  TVWL225T T1");
                sb.AppendLine("  LEFT JOIN TVWL101T T2");
                sb.AppendLine("    ON T1.CD_HANBAITEN = T2.CD_HANBAITEN");
                sb.AppendLine("    AND T1.CD_KAISYA = T2.CD_KAISYA");
                sb.AppendLine("    AND T1.CD_TENPO = T2.CD_TENPO");
                sb.AppendLine("    AND T2.CD_YOYAKU = T1.CD_YOYAKU");
                sb.AppendLine("    AND T2.DT_YOYAKU = TO_CHAR(SYSDATE,'YYYYMMDD')");
                sb.AppendLine("WHERE");
                sb.AppendLine("  T1.CD_HANBAITEN = :CD_HANBAITEN");
                sb.AppendLine("  AND T1.CD_KAISYA = :CD_KAISYA");
                sb.AppendLine("  AND T1.CD_TENPO = :CD_TENPO");
                sb.AppendLine("  AND T1.CD_RTT = :CD_RTT");

                command.CommandText = sb.ToString();
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_RTT", rttCd);
 
                DataTable dt = new DataTable();
                // TODO
                this.Fill(dt, command);
  
                CommonUtil.SetDTOValueFromDataTable(dto, dt);
            }

            return dto;
        }

        /// <summary>
        /// 来店目的情報を更新
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="mokutekiCd">来店目的コード</param>
        /// <param name="mokutekiMj">来店目的名称</param>
        /// <param name="matiazukariKb">待ち/外出区分</param>
        /// <param name="modoriDd">戻り予定日</param>
        /// <param name="modoriTm">戻り予定日時</param>
        /// <param name="sntagymeMj">その他ご用命</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <returns>処理結果</returns>
        public int UpdateOC9L00212(string kaisyaCd, string tenpoCd, decimal rttCd, decimal mokutekiCd, string matiazukariMj, string matiazukariKb
            , string modoriDd, string modoriTm, string sntagymeMj, decimal cdCstmr, decimal cdVcl)
        {
           int ret = 0;

           using (DbCommand command = this.Connection.CreateCommand())
           {
               // SQL構築
               StringBuilder sql = new StringBuilder();

               sql.AppendLine("UPDATE TVWL225T");
               sql.AppendLine("SET");
               sql.AppendLine("  KB_UMATIGAISYUTU = :KB_UMATIGAISYUTU");
               sql.AppendLine("  , DD_UMODORI = :DD_UMODORI");
               sql.AppendLine("  , TM_UMODORI = :TM_UMODORI");
               sql.AppendLine("  , MJ_SNTAGYME = :MJ_SNTAGYME");
               sql.AppendLine("  , DT_KOSIN = SYSDATE");
               sql.AppendLine("  , CD_KSNSYA = :CD_KSNSYA");
               sql.AppendLine("  , CD_KSNKINO = :CD_KSNKINO");

               if (cdCstmr != 0 && cdVcl != 0)
               {
                   sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                   sql.AppendLine("    AND CD_CSTMR = :CD_CSTMR ");
                   sql.AppendLine("    AND CD_VCL = :CD_VCL ");
                   sql.AppendLine("    AND TO_CHAR(DT_KENTI,'yyyymmdd') = TO_CHAR(SYSDATE,'yyyymmdd') ");
                   sql.AppendLine("    AND CD_UKEST IN(:CD_UKEST_00, :CD_UKEST_10, :CD_UKEST_20)");
                   command.Add(":CD_CSTMR", cdCstmr);
                   command.Add(":CD_VCL", cdVcl);
                   command.Add(":CD_UKEST_00", L2Constant.TVWL225TConst.CD_UKEST.Untreated);
                   command.Add(":CD_UKEST_10", L2Constant.TVWL225TConst.CD_UKEST.Welcome);
                   command.Add(":CD_UKEST_20", L2Constant.TVWL225TConst.CD_UKEST.WatchReceptioComplete);
               }
               else
               {
                   sql.AppendLine("WHERE");
                   sql.AppendLine("  CD_HANBAITEN = :CD_HANBAITEN");
                   sql.AppendLine("  AND CD_KAISYA = :CD_KAISYA");
                   sql.AppendLine("  AND CD_TENPO = :CD_TENPO");
                   sql.AppendLine("  AND CD_RTT = :CD_RTT");
                   command.Add(":CD_KAISYA", kaisyaCd);
                   command.Add(":CD_TENPO", tenpoCd);
                   command.Add(":CD_RTT", rttCd);
               }

               command.CommandText = sql.ToString();

               // パラメータ構築
               command.Add(":CD_HANBAITEN", this.HanbaitenCd);
               command.Add(":KB_UMATIGAISYUTU", matiazukariKb ?? "");
               command.Add(":DD_UMODORI", modoriDd);
               command.Add(":TM_UMODORI", modoriTm ?? "");
               command.Add(":MJ_SNTAGYME", sntagymeMj ?? "");
               command.Add(":CD_KSNSYA", this.UserId);
               command.Add(":CD_KSNKINO", this.ProgramId);

               ret = this.ExecuteNonQuery(command);
           }

           return ret;
        }

        #endregion
    }
}

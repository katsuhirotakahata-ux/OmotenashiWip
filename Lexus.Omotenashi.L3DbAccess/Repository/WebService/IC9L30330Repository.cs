using System.Collections.Generic;
using System.Data;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.Repository.WebService;
using Lexus.Omotenashi.L3DbAccess.Interface.WebService;
using Lexus.Omotenashi.Common.Constant;
using System.Text;


namespace Lexus.Omotenashi.L3DbAccess
{

    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private IC9L30330Repository _IC9L30330 = null;
        public IC9L30330Repository IC9L30330
        {
            get { return _IC9L30330 ?? (_IC9L30330 = new IC9L30330Repository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.WebService
{
    /// <summary>
    /// IC9L30330 近辺エリア顧客情報一覧取得
    /// </summary>
    public class IC9L30330Repository : BaseRepository, IIC9L30330Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public IC9L30330Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド
        /// <summary>
        /// AppleWatch向け店内顧客情報取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tAreaCd">店内エリアコード</param>
        /// <returns>IC9L30330_近辺エリア顧客情報一覧取得DTOリスト</returns>
        public List<IC9L30330_DTO> GetCustomerInfo(string kaisyaCd, string tenpoCd, string tAreaCd)
        {
            var cmd = Connection.CreateCommand();

            var sb = new StringBuilder();
            sb.AppendLine("-- 近辺エリア顧客情報一覧取得(IC9L30330)                                                                                                               ");
            sb.AppendLine("SELECT                                                                                                                                               ");
            sb.AppendLine("  L310T.CD_TAREA,                                                                                                                                    ");
            sb.AppendLine("  L301M.MJ_TANAMEA,                                                                                                                                  ");
            sb.AppendLine("  L310T.CD_TABLENO,                                                                                                                                  ");
            sb.AppendLine("  L310T.CD_RTT,                                                                                                                                      ");
            sb.AppendLine("  L310T.CD_CSTMR,                                                                                                                                    ");
            sb.AppendLine("  CASE WHEN L225T.FG_NEW =:FG_NEW THEN '新規お客様' ELSE CASE WHEN L225T.KB_ONAJI =:KB_ONAJI THEN L225T.KN_OKYAKUSE ELSE L225T.KN_SIYOSEI END END SEI,");
            sb.AppendLine("  CASE WHEN L225T.FG_NEW =:FG_NEW THEN ''          ELSE CASE WHEN L225T.KB_ONAJI =:KB_ONAJI THEN L225T.KN_OKYAKUME ELSE L225T.KN_SIYOMEI END END MEI,");
            sb.AppendLine("  NVL(L226T.MJ_SSKAOIMG, '')　MJ_SSKAOIMG,                                                                                                           ");
            sb.AppendLine("  L225T.FG_RYUUI                                                                                                                                     ");
            sb.AppendLine("FROM                                                                                                                                                 ");
            sb.AppendLine("  TVWL310T L310T                                                                                                                                     ");
            sb.AppendLine("INNER JOIN TVWL301M L301M                                                                                                                            ");
            sb.AppendLine("        ON L310T.CD_KAISYA = L301M.CD_KAISYA                                                                                                         ");
            sb.AppendLine("       AND L310T.CD_TENPO  = L301M.CD_TENPO                                                                                                          ");
            sb.AppendLine("       AND L310T.CD_TAREA  = L301M.CD_TAREA                                                                                                          ");
            sb.AppendLine("LEFT JOIN TVWL225T L225T                                                                                                                             ");
            sb.AppendLine("       ON L310T.CD_RTT = L225T.CD_RTT                                                                                                                ");
            sb.AppendLine("LEFT JOIN TVWL227T L227T                                                                                                                             ");
            sb.AppendLine("       ON L225T.CD_RTT   = L227T.CD_RTT                                                                                                              ");
            sb.AppendLine("      AND L310T.CD_CSTMR = L227T.CD_CSTMR                                                                                                            ");
            sb.AppendLine("LEFT JOIN TVWL226T L226T                                                                                                                             ");
            sb.AppendLine("       ON L227T.CD_KAOTUTI = L226T.CD_KAOTUTI                                                                                                        ");
            sb.AppendLine("WHERE                                                                                                                                                ");
            sb.AppendLine("      L310T.CD_KAISYA = :CD_KAISYA                                                                                                                   ");
            sb.AppendLine("  AND L310T.CD_TENPO  = :CD_TENPO                                                                                                                    ");
            if (!string.IsNullOrEmpty(tAreaCd))
            {
                sb.AppendLine("  AND L310T.CD_TAREA  = :CD_TAREA                                                                                                                ");
                cmd.Add(":CD_TAREA", tAreaCd);
            }
            
            sb.AppendLine("  AND L310T.DD_TAITEN IS NULL                                                                                                                        ");
            sb.AppendLine("  AND L310T.KB_DELETE = :KB_DELETE                                                                                                                   ");
            sb.AppendLine("  AND L310T.DT_SAKUSEI >= TO_DATE(TO_CHAR(SYSDATE,   'YYYY-MM-DD'), 'YYYY-MM-DD')                                                                    ");
            sb.AppendLine("  AND L310T.DT_SAKUSEI <  TO_DATE(TO_CHAR(SYSDATE +1,'YYYY-MM-DD'), 'YYYY-MM-DD')                                                                    ");
            sb.AppendLine("ORDER BY                                                                                                                                             ");
            sb.AppendLine("  L310T.CD_TAREA, L310T.CD_TABLENO, L310T.CD_RTT                                                                                                     ");

            cmd.CommandText = sb.ToString();

            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd);            
            cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);
            cmd.Add(":KB_ONAJI", L2Constant.TVWL225TConst.KB_ONAJI.Same);
            cmd.Add(":FG_NEW", L2Constant.TVWL225TConst.FG_NEW.New);

            var dt = new DataTable();
            Fill(dt, cmd);

            var listDTO = new List<IC9L30330_DTO>();
            CommonUtil.SetDTOListValueFromDataTable<IC9L30330_DTO>(listDTO, dt);
            return listDTO;
        }
        #endregion
    }
}

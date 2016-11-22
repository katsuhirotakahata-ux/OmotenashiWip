using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;

namespace Lexus.Omotenashi.L0DbAccess
{
    class VisitorRepository : BaseRepository, IVisitorRepository
    {
        #region コンストラクタ
        public VisitorRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド
        public int UpdateVisitorDel(string kaisyaCd, string tenpoCd, decimal rttCd, decimal cstmrCd)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("  --来店者情報_削除(AC9L30312) ");
            sb.AppendLine("  UPDATE ");
            sb.AppendLine("  (SELECT L310T.CD_CSTMR L3CSTMR, ");
            sb.AppendLine("          L225T.CD_CSTMR L2CSTMR ");
            sb.AppendLine("     FROM TVWL310T L310T, ");
            sb.AppendLine("          TVWL225T L225T ");
            sb.AppendLine("    WHERE L310T.CD_RTT    = L225T.CD_RTT(+) ");
            sb.AppendLine("      AND L310T.CD_KAISYA = L225T.CD_KAISYA(+) ");
            sb.AppendLine("      AND L310T.CD_TENPO  = L225T.CD_TENPO(+) ");
            sb.AppendLine("      AND L310T.CD_CSTMR  = :CD_CSTMR ");
            sb.AppendLine("      AND L310T.CD_KAISYA =  :CD_KAISYA");
            sb.AppendLine("      AND L310T.CD_TENPO  = :CD_TENPO ");
            sb.AppendLine("      AND L310T.KB_DELETE = :KB_DELETE ");
            sb.AppendLine("      AND L310T.KB_RCHIP  = :KB_RCHIP ");
            sb.AppendLine("      AND L310T.CD_RTT    = :CD_RTT) ");
            sb.AppendLine("   SET L3CSTMR = L2CSTMR ");
          
            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText = sb.ToString();
            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd);
            cmd.Add(":CD_RTT", rttCd);
            cmd.Add(":CD_CSTMR", cstmrCd);
            cmd.Add(":KB_RCHIP", L3Constant.DB.KB_RCHIP.CHILD);
            cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);
            
            int count = this.ExecuteNonQuery(cmd);
            return count;
        }
       

        //顧客情報取得
        public List<VisitorCustomerInfoDTO> GetCustomerData(decimal rttCd)
        {

            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" --顧客情報取得(AC9L30312) ");
            sb.AppendLine(" SELECT ");
            sb.AppendLine("        CD_RTT ");
            sb.AppendLine("       ,CD_CSTMR ");
            sb.AppendLine("       ,KB_ZOKUGARA ");
            sb.AppendLine("       ,DT_SAKUSEI ");
            sb.AppendLine("   FROM TVWL227T  ");
            sb.AppendLine("  WHERE CD_RTT = :CD_RTT");
            sb.AppendLine("  ORDER BY KB_ZOKUGARA ,DT_SAKUSEI");

            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText = sb.ToString();
            cmd.Add(":CD_RTT", rttCd);

            List<VisitorCustomerInfoDTO> data = new List<VisitorCustomerInfoDTO>();
            DataTable dt = new DataTable();
            this.Fill(dt, cmd);

            CommonUtil.SetDTOListValueFromDataTable(data, dt);
            return data;
        }

        //来店者情報更新 最少の続柄の顧客IDで更新
        public int UpdateNearCustomer(string kaisyaCd, string tenpoCd, decimal rttCd, decimal cstmrCd)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" --来店者情報_最少顧客ID更新(AC9L30312)");
            sb.AppendLine(" UPDATE TVWL310T ");
            sb.AppendLine("    SET CD_CSTMR  = :CD_CSTMR ");
            sb.AppendLine("  WHERE CD_KAISYA = :CD_KAISYA ");
            sb.AppendLine("    AND CD_TENPO  = :CD_TENPO ");
            sb.AppendLine("    AND CD_RTT    = :CD_RTT ");
            sb.AppendLine("    AND KB_RCHIP  = :KB_RCHIP ");
           
            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText = sb.ToString();
            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd);
            cmd.Add(":CD_RTT", rttCd);
            cmd.Add(":CD_CSTMR", cstmrCd);
            cmd.Add(":KB_RCHIP", L3Constant.DB.KB_RCHIP.PARENT);

            int count = this.ExecuteNonQuery(cmd);
            return count;
        }

        //来店者情報 メインチップ更新
        public int UpdateMainChipCustomer(string kaisyaCd, string tenpoCd, decimal rttCd)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("  --来店者情報_メインチップ更新(AC9L30312) ");
            sb.AppendLine("  UPDATE ");
            sb.AppendLine("  (SELECT L310T.CD_CSTMR L3CSTMR, ");
            sb.AppendLine("          L225T.CD_CSTMR L2CSTMR ");
            sb.AppendLine("     FROM TVWL310T L310T, ");
            sb.AppendLine("          TVWL225T L225T ");
            sb.AppendLine("    WHERE L310T.CD_RTT    = L225T.CD_RTT(+) ");
            sb.AppendLine("      AND L310T.CD_KAISYA = L225T.CD_KAISYA(+) ");
            sb.AppendLine("      AND L310T.CD_TENPO  = L225T.CD_TENPO(+) ");
            sb.AppendLine("      AND L310T.CD_KAISYA = :CD_KAISYA ");
            sb.AppendLine("      AND L310T.CD_TENPO  = :CD_TENPO ");
            sb.AppendLine("      AND L310T.KB_RCHIP  = :KB_RCHIP ");
            sb.AppendLine("      AND L310T.CD_RTT    = :CD_RTT) ");
            sb.AppendLine("   SET L3CSTMR = L2CSTMR ");

            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText = sb.ToString();
            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd);
            cmd.Add(":CD_RTT", rttCd);
            cmd.Add(":KB_RCHIP", L3Constant.DB.KB_RCHIP.PARENT);
            
            int count = this.ExecuteNonQuery(cmd);
            return count;
        }
        #endregion
    }
}

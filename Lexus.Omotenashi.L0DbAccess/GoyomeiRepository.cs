using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;

namespace Lexus.Omotenashi.L0DbAccess
{
    public class GoyomeiRepository : BaseRepository, IGoyomeiRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public GoyomeiRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

        /// <summary>
        /// ご用命リストを取得します
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        /// <param name="cdRtuke">来店通知ID</param>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="dispMode">予約画面:1, 退店後の受付画面:2</param>
        /// <returns>ご用命リスト</returns>
        public List<GoyomeiDTO> GetGoyomeiList(decimal cdYoyaku, decimal cdRtuke, string cdKaisya, string cdTenpo, decimal cdCstmr, decimal cdVcl, int dispMode)
        {
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT CD_GYMELIST");
            sql.AppendLine("     , CD_RTUKE");
            sql.AppendLine("     , CD_GOYOMEI");
            sql.AppendLine("     , MJ_VALUE");
            sql.AppendLine("     , CD_STATUS");
            sql.AppendLine("     , CD_SKSIKINO");
            sql.AppendLine("  FROM TVWL021T");

            DbCommand command = this.Connection.CreateCommand();

            // 開いた画面で取得する条件を変更する
            if (dispMode == 1)
            {
                sql.AppendLine("WHERE CD_YOYAKU = :CD_YOYAKU");
                command.Add(":CD_YOYAKU", cdYoyaku);
            }
            else if (dispMode == 2)
            {
                sql.AppendLine("WHERE CD_RTUKE = :CD_RTUKE");
                command.Add(":CD_RTUKE", cdRtuke);
            }
            else
            {
                sql.AppendLine("WHERE (   CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("      AND CD_TENPO = :CD_TENPO");
                sql.AppendLine("      AND CD_CSTMR = :CD_CSTMR");
                sql.AppendLine("      AND CD_VCL = :CD_VCL");
                sql.AppendLine("      AND CD_RTUKE IS NULL)");
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);
                command.Add(":CD_CSTMR", cdCstmr);
                command.Add(":CD_VCL", cdVcl);
                if (cdYoyaku != 0)
                {
                    sql.AppendLine("   OR CD_YOYAKU = :CD_YOYAKU");
                    command.Add(":CD_YOYAKU", cdYoyaku);
                }
                if (cdRtuke != 0)
                {
                    sql.AppendLine("   OR CD_RTUKE = :CD_RTUKE");
                    command.Add(":CD_RTUKE", cdRtuke);
                }
            }

            sql.AppendLine("  AND CD_STATUS = :CD_STATUS");
            sql.AppendLine("ORDER BY CD_GYMELIST");
            command.Add(":CD_STATUS", L0Constant.TVWL021TConst.CD_STATUS.Effectiveness);

            command.CommandText = sql.ToString();

            var dt = new DataTable();
            this.Fill(dt, command);

            var list = new List<GoyomeiDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }

        /// <summary>
        /// ご用命リストを作成します
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        /// <param name="cdRtuke">来店通知ID</param>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdGoyomei">ご用命コード</param>
        /// <param name="mjValue">内容</param>
        public void CreateGoyomeiList(decimal cdYoyaku, decimal cdRtuke, string cdKaisya, string cdTenpo, decimal cdCstmr, decimal cdVcl, string cdGoyomei, string mjValue)
        {
            string sql =
                "INSERT INTO TVWL021T( "
              + "       CD_GYMELIST "
              + "     , CD_YOYAKU "
              + "     , CD_RTUKE "
              + "     , CD_KAISYA "
              + "     , CD_TENPO "
              + "     , CD_CSTMR "
              + "     , CD_VCL "
              + "     , CD_GOYOMEI "
              + "     , MJ_VALUE "
              + "     , CD_STATUS "
              + "     , DT_SAKUSEI "
              + "     , DT_KOSIN "
              + "     , CD_SKSISYA "
              + "     , CD_KSNSYA "
              + "     , CD_SKSIKINO "
              + "     , CD_KSNKINO "
              + ") "
              + "VALUES ( "
              + "       TVWL021S.NEXTVAL "
              + "     , :CD_YOYAKU "
              + "     , :CD_RTUKE "
              + "     , :CD_KAISYA "
              + "     , :CD_TENPO "
              + "     , :CD_CSTMR "
              + "     , :CD_VCL "
              + "     , :CD_GOYOMEI "
              + "     , :MJ_VALUE "
              + "     , :CD_STATUS "
              + "     , SYSDATE "
              + "     , SYSDATE "
              + "     , :CD_SKSISYA "
              + "     , :CD_KSNSYA "
              + "     , :CD_SKSIKINO "
              + "     , :CD_KSNKINO "
              + ") ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_YOYAKU", cdYoyaku);
            command.Add(":CD_RTUKE", cdRtuke);
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_TENPO", cdTenpo);
            command.Add(":CD_CSTMR", cdCstmr);
            command.Add(":CD_VCL", cdVcl);
            command.Add(":CD_GOYOMEI", cdGoyomei ?? string.Empty);
            command.Add(":MJ_VALUE", mjValue);
            command.Add(":CD_STATUS", L0Constant.TVWL021TConst.CD_STATUS.Effectiveness);
            command.Add(":CD_SKSISYA", this.UserId);
            command.Add(":CD_KSNSYA", this.UserId);
            command.Add(":CD_SKSIKINO", this.ProgramId);
            command.Add(":CD_KSNKINO", this.ProgramId);

            this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// ご用命リストを更新します
        /// </summary>
        /// <param name="cdRtuke">来店通知ID</param>
        /// <param name="cdStatus">ステータス</param>
        /// <param name="cdGymelist">ご用命リストID</param>
        public void UpdateGoyomeiList(decimal cdRtuke, string cdStatus, decimal cdGymelist)
        {
            string sql =
                "UPDATE TVWL021T "
              + "   SET CD_RTUKE = :CD_RTUKE "
              + "     , CD_STATUS = :CD_STATUS "
              + "     , DT_KOSIN = SYSDATE "
              + "     , CD_KSNSYA = :CD_KSNSYA "
              + "     , CD_KSNKINO = :CD_KSNKINO "
              + " WHERE CD_GYMELIST = :CD_GYMELIST ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_RTUKE", cdRtuke);
            command.Add(":CD_STATUS", cdStatus);
            command.Add(":CD_KSNSYA", this.UserId);
            command.Add(":CD_KSNKINO", this.ProgramId);
            command.Add(":CD_GYMELIST", cdGymelist);

            this.ExecuteNonQuery(command);
        }
    }
}

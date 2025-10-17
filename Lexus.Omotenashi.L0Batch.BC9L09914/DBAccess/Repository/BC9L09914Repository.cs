using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;
using Lexus.Omotenashi.BC9L09914Common.Constant;
using Lexus.Omotenashi.BC9L09914Common.DbUtil;
using Lexus.Omotenashi.BC9L09914DBAccess.DTO;
using Lexus.Omotenashi.BC9L09914DBAccess.Interface;
using Lexus.Omotenashi.BC9L09914DBAccess.Repository;

namespace Lexus.Omotenashi.BC9L09914DBAccess
{
    public partial class BC9L09914DbAccessContext : BaseDbAccessContext
    {
        private IBC9L09914Repository _BC9L09914Repository = null;
        public IBC9L09914Repository BC9L09914Repository
        {
            get { return _BC9L09914Repository ?? (_BC9L09914Repository = new BC9L09914Repository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.BC9L09914DBAccess.Repository
{
    public class BC9L09914Repository : BaseRepository, IBC9L09914Repository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="con"></param>
        public BC9L09914Repository(BaseDbAccessContext context)
            : base(context)
        {
        }

        #region 定数

        /// <summary>
        /// TM東京の販売店コード
        /// </summary>
        private const string TM_TOKYO_CD_HANBAITEN = "03601";

        #endregion

        /// <summary>
        /// 予約・来店データを取得する
        /// </summary>
        /// <returns>連携データ</returns>
        public List<BC9L09914_DTO> SelectTVWL101T225T()
        {
            DataTable dt = new DataTable();
            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("  SELECT");
                sql.AppendLine("    T101.CD_YOYAKU,");
                sql.AppendLine("    T101.CD_KAISYA,");
                sql.AppendLine("    T101.CD_TENPO,");
                sql.AppendLine("    T101.CD_OKYAKU,");
                sql.AppendLine("    T101.DT_YOYAKU,");
                sql.AppendLine("    T101.CD_SMBYOYAKU,");
                sql.AppendLine("    T101.CD_NORIKUSI,");
                sql.AppendLine("    T101.KJ_RIKUSIM,");
                sql.AppendLine("    T101.KB_NOSYASYU,");
                sql.AppendLine("    T101.CD_NOGYOTAI,");
                sql.AppendLine("    T101.CD_MOKUTEKI,");
                sql.AppendLine("    T101.CD_NOGYOTAID,");
                sql.AppendLine("    T101.NO_NOSEIRI,");
                sql.AppendLine("    T101.CD_NYUSYUKKO,");
                sql.AppendLine("    T101.CD_STATUS,");
                sql.AppendLine("    T101.CD_RTT,");
                sql.AppendLine("    T101.DT_SAKUSEI T101_DT_SAKUSEI,");
                sql.AppendLine("    T101.KB_DELETE,");
                sql.AppendLine("    T101.DT_SYUKOYT,");
                sql.AppendLine("    T101.KB_TOROKMOT,");
                sql.AppendLine("    T101.KB_TEMP, ");
                sql.AppendLine("    T101.DT_KOSIN T101_DT_KOSIN,");
                sql.AppendLine("    T225.DT_UKETSIKE,");
                sql.AppendLine("    T225.CD_RTT,");
                sql.AppendLine("    T225.DT_SAKUSEI T225_DT_SAKUSEI,");
                sql.AppendLine("    T225.DT_TAITEN,");
                sql.AppendLine("    T225.DT_KENTI,");
                sql.AppendLine("    T225.DT_KOSIN T225_DT_KOSIN");
                sql.AppendLine("      FROM TVWL101T T101");
                sql.AppendLine("  LEFT JOIN");
                sql.AppendLine("     TVWL225T T225");
                sql.AppendLine("  ON ");
                sql.AppendLine("    T101.CD_HANBAITEN = T225.CD_HANBAITEN");
                sql.AppendLine("    AND T101.CD_KAISYA = T225.CD_KAISYA");
                sql.AppendLine("    AND T101.CD_TENPO = T225.CD_TENPO");
                sql.AppendLine("    AND ( T101.CD_RTT = T225.CD_RTT OR ");
                sql.AppendLine("        T101.CD_YOYAKU = T225.CD_YOYAKU )");
                sql.AppendLine("  WHERE ");
                sql.AppendLine("        T101.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("   AND  ( (T101.DT_KOSIN >= TRUNC(SYSDATE-1)");
                sql.AppendLine("      AND T101.DT_KOSIN < TRUNC(SYSDATE))");
                sql.AppendLine("   OR (T225.DT_KOSIN >= TRUNC(SYSDATE-1)");
                sql.AppendLine("      AND T225.DT_KOSIN < TRUNC(SYSDATE)))");
                sql.AppendLine("   AND  ( T101.CD_RTT IS NOT NULL");
                sql.AppendLine("   OR T225.CD_YOYAKU  IS NOT NULL )");
                sql.AppendLine("    ORDER BY  T101.DT_KOSIN,");
                sql.AppendLine("    T101.CD_KAISYA,");
                sql.AppendLine("    T101.CD_TENPO");
                command.CommandText = sql.ToString();
                command.Add(":CD_HANBAITEN", TM_TOKYO_CD_HANBAITEN);
                // 実行
                this.Fill(dt, command);
            }
            var dtoList = new List<BC9L09914_DTO>();

            if (dt.Rows.Count > 0)
            {
                CommonUtil.SetDTOListValueFromDataTable(dtoList, dt);
            }

            return dtoList;
        }

    }
}

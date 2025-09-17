using System.Collections.Generic;
using System.Data.Common;
using System.Data;
using System.Text;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.Interface;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess
{
    class SC9L00254Repository : BaseRepository, ISC9L00254Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public SC9L00254Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        /// <summary>
        /// 人単位の座席またはエリア使用情報取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="dtMove">移動時間</param>
        /// <returns>人単位の座席またはエリア使用情報</returns>
        public List<SC9L00254DTO> GetSearchClosedCustomerSeatList(string cdKaisya, string cdTenpo, decimal cdRtt, string dtMove)
        {
            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT ");
                sql.AppendLine("  T321.DT_MOVE ");           // 移動時間
                sql.AppendLine("  , M316.MJ_TFLOORP ");      // フロア名(PC)
                sql.AppendLine("  , M301.MJ_TANAME ");       // 店内エリア名(PCモニタ)
                sql.AppendLine("  , M302.MJ_TABLENO ");      // テーブル名称
                sql.AppendLine("  , T225.KJ_OKYAKUM ");      // お客さま名漢字
                sql.AppendLine("  , T321.KB_RCHIP");　　　　 // チップ区分
                sql.AppendLine(" FROM ");
                sql.AppendLine("  TVWL321T T321 ");
                sql.AppendLine("  INNER JOIN TVWL225T T225 ");
                sql.AppendLine("   ON T321.CD_HANBAITEN = T225.CD_HANBAITEN ");
                sql.AppendLine("   AND T321.CD_KAISYA = T225.CD_KAISYA ");
                sql.AppendLine("   AND T321.CD_TENPO = T225.CD_TENPO ");
                sql.AppendLine("   AND T321.CD_RTT = T225.CD_RTT ");
                sql.AppendLine("  LEFT JOIN TVWL302M M302 ");
                sql.AppendLine("    ON T321.CD_HANBAITEN = M302.CD_HANBAITEN ");
                sql.AppendLine("    AND T321.CD_KAISYA = M302.CD_KAISYA ");
                sql.AppendLine("    AND T321.CD_TENPO = M302.CD_TENPO ");
                sql.AppendLine("    AND T321.CD_TAREA = M302.CD_TAREA ");
                sql.AppendLine("    AND T321.CD_TABLENO = M302.CD_TABLENO ");
                sql.AppendLine("  INNER JOIN TVWL316M M316 ");
                sql.AppendLine("   ON T321.CD_HANBAITEN = M316.CD_HANBAITEN ");
                sql.AppendLine("   AND T321.CD_KAISYA = M316.CD_KAISYA ");
                sql.AppendLine("   AND T321.CD_TENPO = M316.CD_TENPO ");
                sql.AppendLine("   AND T321.CD_TFLOOR = M316.CD_TFLOOR ");
                sql.AppendLine("  INNER JOIN TVWL301M M301 ");
                sql.AppendLine("   ON T321.CD_HANBAITEN = M301.CD_HANBAITEN ");
                sql.AppendLine("   AND T321.CD_KAISYA = M301.CD_KAISYA ");
                sql.AppendLine("   AND T321.CD_TENPO = M301.CD_TENPO ");
                sql.AppendLine("   AND T321.CD_TAREA = M301.CD_TAREA ");
                sql.AppendLine(" WHERE ");
                sql.AppendLine("  T321.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("  AND T321.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("  AND T321.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("  AND T321.CD_RTT = :CD_RTT ");
                sql.AppendLine("  AND TRUNC(T321.DT_MOVE) = :DT_MOVE ");
                sql.AppendLine(" ORDER BY ");
                sql.AppendLine("  T321.DT_MOVE DESC, T321.CD_LOG DESC ");

                // パラメータ構築
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", cdKaisya);
                cmd.Add(":CD_TENPO", cdTenpo);
                cmd.Add(":CD_RTT", cdRtt);
                cmd.Add(":DT_MOVE", dtMove);

                cmd.CommandText = sql.ToString();

                Fill(dt, cmd);

                var list = new List<SC9L00254DTO>();
                CommonUtil.SetDTOListValueFromDataTable<SC9L00254DTO>(list, dt);

                return list;
            }
        }
    }
}

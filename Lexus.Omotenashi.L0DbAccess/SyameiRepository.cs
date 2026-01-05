using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.Interface;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess
{
    class SyameiRepository : BaseRepository, ISyameiRepository
    {
        #region コンストラクタ
        public SyameiRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド
        /// <sammary>
        /// TVWL245Cから車名情報を取得する。
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="isLexus">レクサスか否か</param>
        /// </sammary>
        public DataTable GetSyamei(string kaisyaCd, bool isLexus)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("SELECT");
            sb.AppendLine(" replace(KJ_SYAMEKNJ,'　',null) AS KJ_SYAMEKNJ, ");
            sb.AppendLine(" replace(KN_MEISYOU,'　',null) AS KN_MEISYOU, ");
            sb.AppendLine(" replace(KN_HINMEI,'　',null) AS KN_HINMEI, ");
            sb.AppendLine(" MIN(SU_HYOJIJUN)");
            sb.AppendLine(" FROM TVWL245C");
            sb.AppendLine(" WHERE");
            sb.AppendLine("        CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("    AND Trim(CD_KAISYA) = :CD_KAISYA");

            if (isLexus)
            {
                // レクサス
                sb.AppendLine("    AND Trim(KB_OEM) IN('6') ");
            }
            else
            {
                // トヨタ
                sb.AppendLine("    AND Trim(KB_OEM) IN('0', '3') ");
            }

            sb.AppendLine(" GROUP BY");
            sb.AppendLine(" KJ_SYAMEKNJ,KN_MEISYOU,KN_HINMEI");
            sb.AppendLine(" ORDER BY");
            sb.AppendLine(" 4,1,2,3");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", kaisyaCd);

            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }

        /// <summary>
        /// 共通店舗DB
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cdHanbaiten">店舗コード</param>
        /// <returns>共通店舗DB</returns>
        public TBV0201MDTO GetKyotuTenpoDb(string kaisyaCd, string tenpoCd, string cdHanbaiten)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT T1.CD_LEXHAN ");
                sql.AppendLine("      , T1.KB_DUOTENPO ");
                sql.AppendLine("   FROM TBV0201M T1 ");
                sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_TENPO = :CD_TENPO ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", cdHanbaiten);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd.PadRight(3, ' '));

                // 実行
                this.Fill(dt, command);
            }

            if (dt.Rows.Count == 0)
            {
                return null;
            }

            var dto = new TBV0201MDTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);
            return dto;
        }
        #endregion
    }
}

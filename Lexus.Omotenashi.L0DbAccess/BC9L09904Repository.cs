using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;

namespace Lexus.Omotenashi.L0DbAccess
{
    /// <summary>
    /// 顧客車両取込データアクセスクラス
    /// </summary>
    public class BC9L09904Repository : BaseRepository, IBC9L09904Repository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId"></param>
        /// <param name="userId"></param>
        /// <param name="connection"></param>
        public BC9L09904Repository(BaseDbAccessContext context)
            : base(context)
        {
        }

        /// <summary>
        /// 取込対象データ取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="importCnt">取込件数</param>
        /// <returns>取込対象データ</returns>
        public List<TVWL099WDTO> GetImportTarget(string cdKaisya, string cdTenpo, int importCnt)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT ");
                sql.AppendLine("       * ");
                sql.AppendLine("  FROM ( ");
                sql.AppendLine("         SELECT ");
                sql.AppendLine("                CD_KAISYA ");
                sql.AppendLine("              , CD_TENPO ");
                sql.AppendLine("              , CD_RNBAN ");
                sql.AppendLine("              , KJ_RIKUSIM ");
                sql.AppendLine("              , KB_NOSYASYU ");
                sql.AppendLine("              , CD_NOGYOTAI ");
                sql.AppendLine("              , NO_NOSEIRI ");
                sql.AppendLine("              , MJ_SYAMEI ");
                sql.AppendLine("              , KJ_OKYAKUM ");
                sql.AppendLine("              , KN_OKYAKUSE ");
                sql.AppendLine("              , KN_OKYAKUME ");
                sql.AppendLine("              , MJ_OKONOMI ");
                sql.AppendLine("              , KB_JIKKO ");
                sql.AppendLine("              , CD_VCL ");
                sql.AppendLine("              , CD_CSTMR ");

                // 2018/09/06 おもてなし-一宮点導入対応 ken.takeuchi START
                sql.AppendLine("              , MJ_RYUUI1 ");
                sql.AppendLine("              , MJ_RYUUI2 ");
                sql.AppendLine("              , MJ_RYUUI3 ");
                sql.AppendLine("              , MJ_RYUUI4 ");
                sql.AppendLine("              , MJ_RYUUI5 ");
                // 2018/09/06 おもてなし-一宮点導入対応 ken.takeuchi END

                sql.AppendLine("           FROM ");
                sql.AppendLine("                TVWL099W ");
                sql.AppendLine("          WHERE ");
                sql.AppendLine("                CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("            AND CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("            AND CD_TENPO  = :CD_TENPO ");
                sql.AppendLine("            AND KB_JIKKO  = :KB_JIKKO ");
                sql.AppendLine("          ORDER BY ");
                sql.AppendLine("                CD_RNBAN ");
                sql.AppendLine("       ) ");
                sql.AppendLine(" WHERE ");
                sql.AppendLine("       ROWNUM <= :IMPORT_CNT ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo.PadRight(3));
                command.Add(":KB_JIKKO", "0");
                command.Add(":IMPORT_CNT", importCnt);

                // 実行
                this.Fill(dt, command);
            }

            var dtoList = new List<TVWL099WDTO>();

            if (dt.Rows.Count > 0)
            {
                CommonUtil.SetDTOListValueFromDataTable(dtoList, dt);
            }

            return dtoList;
        }

        /// <summary>
        /// おもてなし_顧客基本、おもてなし_車両基本を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="kjRikusim">陸支名称</param>
        /// <param name="kbNosyasyu">車種区分</param>
        /// <param name="cdNogyotai">業態コード</param>
        /// <param name="noNoseiri">整理番号</param>
        /// <returns>おもてなし_顧客基本、おもてなし_車両基本情報</returns>
        public BC9L09904OmotenashiDTO GetOmotenashiInfo(string cdKaisya, string cdTenpo, string kjRikusim, string kbNosyasyu, string cdNogyotai, string noNoseiri)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT ");
                sql.AppendLine("       T011.CD_VCL ");
                sql.AppendLine("     , T011.CD_CSTMR ");
                sql.AppendLine("     , T010.CD_DCSTMR ");
                sql.AppendLine("  FROM ");
                sql.AppendLine("       TVWL011T T011 ");
                sql.AppendLine("         INNER JOIN TVWL010T T010 ");
                sql.AppendLine("           ON  T011.CD_HANBAITEN = T010.CD_HANBAITEN ");
                sql.AppendLine("           AND T011.CD_CSTMR = T010.CD_CSTMR ");
                sql.AppendLine(" WHERE ");
                sql.AppendLine("       T011.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("   AND T011.CD_KAISYA   = :CD_KAISYA ");
                sql.AppendLine("   AND " + CommonUtil.AddTrim("T011.KJ_RIKUSIM") + " = :KJ_RIKUSIM ");
                sql.AppendLine("   AND T011.KB_NOSYASYU = :KB_NOSYASYU ");
                sql.AppendLine("   AND T011.CD_NOGYOTAID = :CD_NOGYOTAID ");
                sql.AppendLine("   AND T011.NO_NOSEIRI  = :NO_NOSEIRI ");
                sql.AppendLine(" ORDER BY ");
                sql.AppendLine("       T011.DT_KOSIN DESC ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                //command.Add(":CD_TENPO", cdTenpo);
                command.Add(":KJ_RIKUSIM", kjRikusim);
                command.Add(":KB_NOSYASYU", kbNosyasyu.PadRight(3));
                command.Add(":CD_NOGYOTAID", cdNogyotai);
                command.Add(":NO_NOSEIRI", noNoseiri.PadLeft(4, '0'));

                // 実行
                this.Fill(dt, command);
            }

            var dto = new BC9L09904OmotenashiDTO();

            if (dt.Rows.Count > 0)
            {
                CommonUtil.SetDTOValueFromDataTable(dto, dt);
            }

            return dto;
        }

        /// <summary>
        /// 来店者メモ更新
        /// </summary>
        /// <param name="cstmrCd">顧客ID</param>
        /// <param name="mjRtmemo">来店者メモ</param>
        /// <returns>更新件数</returns>
        public int UpdateMjRtMemo(decimal cdCstmr, string mjRtmemo)
        {
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine(" UPDATE TVWL010T ");
                    sql.AppendLine("    SET MJ_RTMEMO  = :MJ_RTMEMO ");
                    sql.AppendLine("      , DT_KOSIN   = SYSDATE ");
                    sql.AppendLine("      , CD_KSNSYA  = :CD_KSNSYA ");
                    sql.AppendLine("      , CD_KSNKINO = :CD_KSNKINO ");
                    sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                    sql.AppendLine("    AND CD_CSTMR   = :CD_CSTMR ");

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":MJ_RTMEMO", mjRtmemo ?? string.Empty);
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_KSNKINO", this.ProgramId);
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_CSTMR", cdCstmr);

                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL010T Update Error", ex);
            }

            return ret;

        }

        /// <summary>
        /// お客様名更新
        /// </summary>
        /// <param name="cstmrCd">顧客ID</param>
        /// <param name="knOkyakuse">お客様カナ姓</param>
        /// <param name="knOkyakume">お客様カナ名</param>
        /// <param name="kjOkyakum">お客さま名漢字</param>
        /// <returns>更新件数</returns>
        public int UpdateOkyakumei(decimal cdCstmr, string knOkyakuse, string knOkyakume, string kjOkyakum)
        {
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine(" UPDATE TVWL010T ");
                    sql.AppendLine("    SET KN_OKYAKUSE = :KN_OKYAKUSE ");
                    sql.AppendLine("      , KN_OKYAKUME = :KN_OKYAKUME ");
                    sql.AppendLine("      , KJ_OKYAKUM = :KJ_OKYAKUM ");
                    sql.AppendLine("      , DT_KOSIN   = SYSDATE ");
                    sql.AppendLine("      , CD_KSNSYA  = :CD_KSNSYA ");
                    sql.AppendLine("      , CD_KSNKINO = :CD_KSNKINO ");
                    sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                    sql.AppendLine("    AND CD_CSTMR   = :CD_CSTMR ");

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":KN_OKYAKUSE", knOkyakuse ?? string.Empty);
                    command.Add(":KN_OKYAKUME", knOkyakume ?? string.Empty);
                    command.Add(":KJ_OKYAKUM", kjOkyakum ?? string.Empty);
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_KSNKINO", this.ProgramId);
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_CSTMR", cdCstmr);

                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL010T Update Error", ex);
            }

            return ret;

        }

        /// <summary>
        /// 車名更新
        /// </summary>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="mjSyamei">車名</param>
        /// <returns>更新件数</returns>
        public int UpdateMjSyamei(decimal cdVcl, decimal cdCstmr, string mjSyamei)
        {
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine(" UPDATE TVWL011T ");
                    sql.AppendLine("    SET MJ_SYAMEI  = :MJ_SYAMEI ");
                    sql.AppendLine("      , DT_KOSIN   = SYSDATE ");
                    sql.AppendLine("      , CD_KSNSYA  = :CD_KSNSYA ");
                    sql.AppendLine("      , CD_KSNKINO = :CD_KSNKINO ");
                    sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                    sql.AppendLine("    AND CD_VCL     = :CD_VCL ");
                    sql.AppendLine("    AND CD_CSTMR   = :CD_CSTMR ");

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":MJ_SYAMEI", mjSyamei ?? string.Empty);
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_KSNKINO", this.ProgramId);
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_VCL", cdVcl);
                    command.Add(":CD_CSTMR", cdCstmr);

                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL011T Update Error", ex);
            }

            return ret;

        }

        // 2018/09/06 おもてなし-一宮点導入対応 ken.takeuchi START

        /// <summary>
        /// 留意事項作成
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="mjRyuui">留意事項</param>
        /// <returns>件数</returns>
        public int CreateRyuui(string cdKaisya, string cdTenpo, decimal cdVcl, decimal cdCstmr, string mjRyuui)
        {
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();

                    sql.AppendLine(" INSERT into TVWL012T ");
                    sql.AppendLine(" (CD_HANBAITEN,");
                    sql.AppendLine("  CD_RYUI,");
                    sql.AppendLine("  CD_KAISYA,");
                    sql.AppendLine("  CD_TENPO,");
                    sql.AppendLine("  CD_VCL,");
                    sql.AppendLine("  CD_CSTMR,");
                    sql.AppendLine("  CD_KOTEI,");
                    sql.AppendLine("  MJ_RYUUI,");
                    sql.AppendLine("  DT_SAKUSEI,");
                    sql.AppendLine("  DT_KOSIN,");
                    sql.AppendLine("  CD_SKSISYA,");
                    sql.AppendLine("  CD_KSNSYA,");
                    sql.AppendLine("  CD_SKSIKINO,");
                    sql.AppendLine("  CD_KSNKINO,");
                    sql.AppendLine("  CD_RYUUI)");

                    sql.AppendLine("  VALUES");
                    sql.AppendLine(" (:CD_HANBAITEN,");
                    sql.AppendLine(" TVWL012S.NEXTVAL,");
                    sql.AppendLine(" :CD_KAISYA,");
                    sql.AppendLine(" :CD_TENPO,");
                    sql.AppendLine(" :CD_VCL,");
                    sql.AppendLine(" :CD_CSTMR,");
                    sql.AppendLine(" '5',");
                    sql.AppendLine(" :MJ_RYUUI,");
                    sql.AppendLine(" SYSDATE,");
                    sql.AppendLine(" SYSDATE,");
                    sql.AppendLine(" :CD_SKSISYA,");
                    sql.AppendLine(" :CD_KSNSYA,");
                    sql.AppendLine(" :CD_SKSIKINO,");
                    sql.AppendLine(" :CD_KSNKINO,");
                    sql.AppendLine(" '')");

                    // パラメータ構築
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_KAISYA", cdKaisya);
                    command.Add(":CD_TENPO", cdTenpo);
                    command.Add(":CD_VCL", cdVcl);
                    command.Add(":CD_CSTMR", cdCstmr);
                    command.Add(":MJ_RYUUI", mjRyuui);
                    command.Add(":CD_SKSISYA", this.UserId);
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_SKSIKINO", this.ProgramId);
                    command.Add(":CD_KSNKINO", this.ProgramId);

                    command.CommandText = sql.ToString();

                    ret = this.ExecuteNonQuery(command);
                }
            }

            catch (Exception ex)
            {
                throw new ApplicationException("TVWL012T  Insert Error", ex);
            }
            
            return ret;
        }
        // 2018/09/06 おもてなし-一宮点導入対応 ken.takeuchi END

        /// <summary>
        /// 取込処理を実施済みに更新する
        /// </summary>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdRnban">連番</param>
        /// <returns>更新件数</returns>
        public int UpdateImportDone(decimal cdVcl, decimal cdCstmr, string cdKaisya, string cdTenpo, decimal cdRnban)
        {
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine(" UPDATE TVWL099W ");
                    sql.AppendLine("    SET KB_JIKKO   = :KB_JIKKO ");
                    sql.AppendLine("      , CD_VCL     = :CD_VCL ");
                    sql.AppendLine("      , CD_CSTMR   = :CD_CSTMR ");
                    sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                    sql.AppendLine("    AND CD_KAISYA  = :CD_KAISYA ");
                    sql.AppendLine("    AND CD_TENPO   = :CD_TENPO ");
                    sql.AppendLine("    AND CD_RNBAN   = :CD_RNBAN ");

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":KB_JIKKO", "1");
                    command.Add(":CD_VCL", cdVcl);
                    command.Add(":CD_CSTMR", cdCstmr);
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_KAISYA", cdKaisya);
                    command.Add(":CD_TENPO", cdTenpo);
                    command.Add(":CD_RNBAN", cdRnban);

                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL099W Update Error", ex);
            }

            return ret;

        }
    }
}

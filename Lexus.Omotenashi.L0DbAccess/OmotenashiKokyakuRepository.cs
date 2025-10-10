using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0DbAccess.Interface;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess
{
    /// <summary>
    /// 顧客基本操作API データアクセス
    /// </summary>
    class OmotenashiKokyakuRepository : BaseRepository, IOmotenashiKokyakuRepository
    {
        #region コンストラクタ
        public OmotenashiKokyakuRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 公開関数

        /// <summary>
        /// 顧客IDを新規で採番
        /// </summary>
        /// <returns>顧客ID</returns>
        public decimal GetCdCstmr()
        {
            decimal cdCstmr = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT TVWL010S.NEXTVAL AS CD_CSTMR ");
                sql.AppendLine("  FROM DUAL ");

                command.CommandText = sql.ToString();

                // 実行
                DataTable dt = new DataTable();
                this.Fill(dt, command);

                if (dt.Rows.Count > 0)
                {
                    try
                    {
                        cdCstmr = Convert.ToDecimal(dt.Rows[0]["CD_CSTMR"]);
                    }
                    catch (Exception)
                    {
                        cdCstmr = 0;
                    }
                }
            }

            return cdCstmr;
        }

        /// <summary>
        /// おもてなし_顧客基本の作成処理
        /// </summary>
        /// <param name="dto">おもてなし_顧客基本DTO</param>
        /// <returns>処理結果</returns>
        public int InsertTVWL010T(TVWL010TDTO dto)
        {
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine(" INSERT  ");
                    sql.AppendLine("   INTO TVWL010T ( ");
                    sql.AppendLine("        CD_HANBAITEN ");
                    sql.AppendLine("      , CD_CSTMR ");
                    sql.AppendLine("      , CD_DCSTMR ");
                    sql.AppendLine("      , CD_KAISYA ");
                    sql.AppendLine("      , KN_OKYAKUSE ");
                    sql.AppendLine("      , KN_OKYAKUME ");
                    sql.AppendLine("      , KJ_OKYAKUM ");
                    sql.AppendLine("      , CD_STAFFTEN ");
                    sql.AppendLine("      , CD_STAFF ");
                    sql.AppendLine("      , NO_TEL ");
                    sql.AppendLine("      , NO_KEITAI ");
                    sql.AppendLine("      , KB_SEX ");
                    sql.AppendLine("      , KJ_KYYOBIT1 ");
                    sql.AppendLine("      , KJ_KYAYOBI1 ");
                    sql.AppendLine("      , KJ_KYYOBIT2 ");
                    sql.AppendLine("      , KJ_KYAYOBI2 ");
                    sql.AppendLine("      , CD_KAOTOROKU ");
                    sql.AppendLine("      , MJ_SKAOIMG ");
                    sql.AppendLine("      , MJ_LKAOIMG ");
                    sql.AppendLine("      , MJ_RTMEMO ");
                    sql.AppendLine("      , DT_SAKUSEI ");
                    sql.AppendLine("      , DT_KOSIN ");
                    sql.AppendLine("      , CD_SKSISYA ");
                    sql.AppendLine("      , CD_KSNSYA ");
                    sql.AppendLine("      , CD_SKSIKINO ");
                    sql.AppendLine("      , CD_KSNKINO ");
                    sql.AppendLine("      , MJ_SSKAOIMG ");
                    sql.AppendLine("      , KB_ITIGEN ");
                    sql.AppendLine(" ) ");
                    sql.AppendLine(" VALUES ( ");
                    sql.AppendLine("        :CD_HANBAITEN ");
                    sql.AppendLine("      , :CD_CSTMR ");
                    sql.AppendLine("      , :CD_DCSTMR ");
                    sql.AppendLine("      , :CD_KAISYA ");
                    sql.AppendLine("      , :KN_OKYAKUSE ");
                    sql.AppendLine("      , :KN_OKYAKUME ");
                    sql.AppendLine("      , :KJ_OKYAKUM ");
                    sql.AppendLine("      , :CD_STAFFTEN ");
                    sql.AppendLine("      , :CD_STAFF ");
                    sql.AppendLine("      , :NO_TEL ");
                    sql.AppendLine("      , :NO_KEITAI ");
                    sql.AppendLine("      , :KB_SEX ");
                    sql.AppendLine("      , :KJ_KYYOBIT1 ");
                    sql.AppendLine("      , :KJ_KYAYOBI1 ");
                    sql.AppendLine("      , :KJ_KYYOBIT2 ");
                    sql.AppendLine("      , :KJ_KYAYOBI2 ");
                    sql.AppendLine("      , :CD_KAOTOROKU ");
                    sql.AppendLine("      , :MJ_SKAOIMG ");
                    sql.AppendLine("      , :MJ_LKAOIMG ");
                    sql.AppendLine("      , :MJ_RTMEMO ");
                    sql.AppendLine("      , SYSDATE ");
                    sql.AppendLine("      , SYSDATE ");
                    sql.AppendLine("      , :CD_SKSISYA ");
                    sql.AppendLine("      , :CD_KSNSYA ");
                    sql.AppendLine("      , :CD_SKSIKINO ");
                    sql.AppendLine("      , :CD_KSNKINO ");
                    sql.AppendLine("      , :MJ_SSKAOIMG ");
                    sql.AppendLine("      , :KB_ITIGEN ");
                    sql.AppendLine(" ) ");

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_CSTMR", dto.CdCstmr);
                    command.Add(":CD_DCSTMR", dto.CdDcstmr ?? string.Empty);
                    command.Add(":CD_KAISYA", dto.CdKaisya ?? string.Empty);
                    command.Add(":KN_OKYAKUSE", dto.KnOkyakuse ?? string.Empty);
                    command.Add(":KN_OKYAKUME", dto.KnOkyakume ?? string.Empty);
                    command.Add(":KJ_OKYAKUM", dto.KjOkyakum ?? string.Empty);
                    command.Add(":CD_STAFFTEN", dto.CdStafften ?? string.Empty);
                    command.Add(":CD_STAFF", dto.CdStaff ?? string.Empty);
                    command.Add(":NO_TEL", dto.NoTel ?? string.Empty);
                    command.Add(":NO_KEITAI", dto.NoKeitai ?? string.Empty);
                    command.Add(":KB_SEX", dto.KbSex ?? string.Empty);
                    command.Add(":KJ_KYYOBIT1", dto.KjKyyobit1 ?? string.Empty);
                    command.Add(":KJ_KYAYOBI1", dto.KjKyayobi1 ?? string.Empty);
                    command.Add(":KJ_KYYOBIT2", dto.KjKyyobit2 ?? string.Empty);
                    command.Add(":KJ_KYAYOBI2", dto.KjKyayobi2 ?? string.Empty);
                    command.Add(":CD_KAOTOROKU", ChangeNulltoDBNull(dto.CdKaotoroku));
                    command.Add(":MJ_SKAOIMG", dto.MjSkaoimg ?? string.Empty);
                    command.Add(":MJ_LKAOIMG", dto.MjLkaoimg ?? string.Empty);
                    command.Add(":MJ_RTMEMO", dto.MjRtmemo ?? string.Empty);
                    command.Add(":CD_SKSISYA", this.UserId);
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_SKSIKINO", this.ProgramId);
                    command.Add(":CD_KSNKINO", this.ProgramId);
                    command.Add(":MJ_SSKAOIMG", dto.MjSSkaoimg ?? string.Empty);
                    command.Add(":KB_ITIGEN", dto.KbItigen ?? string.Empty);

                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL010T Insert Error", ex);
            }

            return ret;
        }

        /// <summary>
        /// nullをDBNullに変換して返す
        /// </summary>
        /// <param name="value">object</param>
        /// <returns>object</returns>
        private object ChangeNulltoDBNull(object value)
        {
            if (value == null)
            {
                return DBNull.Value;
            }
            return value;
        }

        /// <summary>
        /// おもてなし_顧客基本の更新処理
        /// </summary>
        /// <param name="dto">おもてなし_顧客基本DTO</param>
        /// <returns>処理結果</returns>
        public int UpdateTVWL010T(TVWL010TDTO dto)
        {
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine(" UPDATE TVWL010T T1 ");
                    sql.AppendLine("    SET KN_OKYAKUSE = :KN_OKYAKUSE ");
                    sql.AppendLine("      , KN_OKYAKUME = :KN_OKYAKUME ");
                    sql.AppendLine("      , KJ_OKYAKUM = :KJ_OKYAKUM ");
                    sql.AppendLine("      , CD_STAFFTEN = :CD_STAFFTEN ");
                    sql.AppendLine("      , CD_STAFF = :CD_STAFF ");
                    sql.AppendLine("      , NO_TEL = :NO_TEL ");
                    sql.AppendLine("      , NO_KEITAI = :NO_KEITAI ");
                    sql.AppendLine("      , KB_SEX = :KB_SEX ");
                    sql.AppendLine("      , KJ_KYYOBIT1 = :KJ_KYYOBIT1 ");
                    sql.AppendLine("      , KJ_KYAYOBI1 = :KJ_KYAYOBI1 ");
                    sql.AppendLine("      , KJ_KYYOBIT2 = :KJ_KYYOBIT2 ");
                    sql.AppendLine("      , KJ_KYAYOBI2 = :KJ_KYAYOBI2 ");
                    sql.AppendLine("      , DT_KOSIN = SYSDATE ");
                    sql.AppendLine("      , CD_KSNSYA = :CD_KSNSYA ");
                    sql.AppendLine("      , CD_KSNKINO = :CD_KSNKINO ");
                    sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                    sql.AppendLine("    AND T1.CD_CSTMR = :CD_CSTMR ");

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":KN_OKYAKUSE", dto.KnOkyakuse ?? string.Empty);
                    command.Add(":KN_OKYAKUME", dto.KnOkyakume ?? string.Empty);
                    command.Add(":KJ_OKYAKUM", dto.KjOkyakum ?? string.Empty);
                    command.Add(":CD_STAFFTEN", dto.CdStafften ?? string.Empty);
                    command.Add(":CD_STAFF", dto.CdStaff ?? string.Empty);
                    command.Add(":NO_TEL", dto.NoTel ?? string.Empty);
                    command.Add(":NO_KEITAI", dto.NoKeitai ?? string.Empty);
                    command.Add(":KB_SEX", dto.KbSex ?? string.Empty);
                    command.Add(":KJ_KYYOBIT1", dto.KjKyyobit1 ?? string.Empty);
                    command.Add(":KJ_KYAYOBI1", dto.KjKyayobi1 ?? string.Empty);
                    command.Add(":KJ_KYYOBIT2", dto.KjKyyobit2 ?? string.Empty);
                    command.Add(":KJ_KYAYOBI2", dto.KjKyayobi2 ?? string.Empty);
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_KSNKINO", this.ProgramId);
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_CSTMR", dto.CdCstmr);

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
        /// おもてなし_顧客基本の更新処理
        /// </summary>
        /// <param name="dto">おもてなし_顧客基本DTO</param>
        /// <returns>処理結果</returns>
        public int UpdateTVWL010T(string KnOkyakuse, string KnOkyakume, string KjOkyakum, decimal CdCstmr)
        {
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine(" UPDATE TVWL010T T1 ");
                    sql.AppendLine("    SET KN_OKYAKUSE = :KN_OKYAKUSE ");
                    sql.AppendLine("      , KN_OKYAKUME = :KN_OKYAKUME ");
                    sql.AppendLine("      , KJ_OKYAKUM = :KJ_OKYAKUM ");
                    sql.AppendLine("      , DT_KOSIN = SYSDATE ");
                    sql.AppendLine("      , CD_KSNSYA = :CD_KSNSYA ");
                    sql.AppendLine("      , CD_KSNKINO = :CD_KSNKINO ");
                    sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                    sql.AppendLine("    AND T1.CD_CSTMR = :CD_CSTMR ");

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":KN_OKYAKUSE", ChangeNulltoDBNull(KnOkyakuse));
                    command.Add(":KN_OKYAKUME", ChangeNulltoDBNull(KnOkyakume));
                    command.Add(":KJ_OKYAKUM", ChangeNulltoDBNull(KjOkyakum));
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_KSNKINO", this.ProgramId);
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_CSTMR", ChangeNulltoDBNull(CdCstmr));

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
        /// 名義人の顔情報をクリアします。
        /// </summary>
        /// <param name="dto">おもてなし_顧客基本DTO</param>
        /// <returns>処理結果</returns>
        public int ClearFaceInfoOfNominee(TVWL010TDTO dto)
        {
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine(" UPDATE TVWL010T T1 ");
                    sql.AppendLine("    SET CD_KAOTOROKU = :CD_KAOTOROKU ");
                    sql.AppendLine("      , MJ_SKAOIMG = :MJ_SKAOIMG ");
                    sql.AppendLine("      , MJ_LKAOIMG = :MJ_LKAOIMG ");
                    sql.AppendLine("      , MJ_SSKAOIMG = :MJ_SSKAOIMG ");
                    sql.AppendLine("      , DT_KOSIN = SYSDATE ");
                    sql.AppendLine("      , CD_KSNSYA = :CD_KSNSYA ");
                    sql.AppendLine("      , CD_KSNKINO = :CD_KSNKINO ");
                    sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                    sql.AppendLine("    AND T1.CD_CSTMR = :CD_CSTMR ");

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":CD_KAOTOROKU", DBNull.Value);
                    command.Add(":MJ_SKAOIMG", DBNull.Value);
                    command.Add(":MJ_LKAOIMG", DBNull.Value);
                    command.Add(":MJ_SSKAOIMG", DBNull.Value);
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_KSNKINO", this.ProgramId);
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_CSTMR", dto.CdCstmr);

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
        /// 顧客関連性の作成処理
        /// </summary>
        /// <param name="cdVcl"></param>
        /// <param name="cdCstmr"></param>
        /// <param name="cdKanrenCstmr"></param>
        /// <returns></returns>
        public int InsertTVWL013T(decimal cdVcl, decimal cdCstmr, decimal cdKanrenCstmr)
        {
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine(" INSERT  ");
                    sql.AppendLine("   INTO TVWL013T ( ");
                    sql.AppendLine("        CD_HANBAITEN ");
                    sql.AppendLine("      , CD_VCL ");
                    sql.AppendLine("      , CD_CSTMR ");
                    sql.AppendLine("      , CD_KANRENCSTMR ");
                    sql.AppendLine("      , KB_ZOKUGARA ");
                    sql.AppendLine("      , DT_SAKUSEI ");
                    sql.AppendLine("      , DT_KOSIN ");
                    sql.AppendLine("      , CD_SKSISYA ");
                    sql.AppendLine("      , CD_KSNSYA ");
                    sql.AppendLine("      , CD_SKSIKINO ");
                    sql.AppendLine("      , CD_KSNKINO ");
                    sql.AppendLine(" ) ");
                    sql.AppendLine(" VALUES ( ");
                    sql.AppendLine("        :CD_HANBAITEN ");
                    sql.AppendLine("      , :CD_VCL ");
                    sql.AppendLine("      , :CD_CSTMR ");
                    sql.AppendLine("      , :CD_KANRENCSTMR ");
                    sql.AppendLine("      , :KB_ZOKUGARA ");
                    sql.AppendLine("      , SYSDATE ");
                    sql.AppendLine("      , SYSDATE ");
                    sql.AppendLine("      , :CD_SKSISYA ");
                    sql.AppendLine("      , :CD_KSNSYA ");
                    sql.AppendLine("      , :CD_SKSIKINO ");
                    sql.AppendLine("      , :CD_KSNKINO ");
                    sql.AppendLine(" ) ");

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_VCL", cdVcl);
                    command.Add(":CD_CSTMR", cdCstmr);
                    command.Add(":CD_KANRENCSTMR", cdKanrenCstmr);
                    command.Add(":KB_ZOKUGARA", L0Constant.TVWL013TConst.KB_ZOKUGARA.Principal);
                    command.Add(":CD_SKSISYA", this.UserId);
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_SKSIKINO", this.ProgramId);
                    command.Add(":CD_KSNKINO", this.ProgramId);

                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL013T Insert Error", ex);
            }

            return ret;
        }

        /// <summary>
        /// 顧客関連性の削除処理
        /// </summary>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <returns></returns>
        public int DeleteTVWL013T(decimal cdVcl, decimal cdCstmr)
        {
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine(" DELETE  ");
                    sql.AppendLine("   FROM TVWL013T T1 ");
                    sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                    sql.AppendLine("    AND T1.CD_VCL = :CD_VCL ");
                    sql.AppendLine("    AND T1.CD_CSTMR = :CD_CSTMR ");
                    sql.AppendLine("    AND T1.KB_ZOKUGARA = :KB_ZOKUGARA ");

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_VCL", cdVcl);
                    command.Add(":CD_CSTMR", cdCstmr);
                    command.Add(":KB_ZOKUGARA", L2Constant.TVWL227TConst.KB_ZOKUGARA.Principal);

                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL013T Delete Error", ex);
            }

            return ret;
        }

        /// <summary>
        /// 顧客関連性の確認
        /// </summary>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <returns></returns>
        public decimal IsHasTVWL013T(decimal cdVcl, decimal cdCstmr)
        {
            decimal cdKanrencstmr = 0;
            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" Select CD_KANRENCSTMR ");
                sql.AppendLine("   FROM TVWL013T T1 ");
                sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_VCL = :CD_VCL ");
                sql.AppendLine("    AND T1.CD_CSTMR = :CD_CSTMR ");
                sql.AppendLine("    AND T1.KB_ZOKUGARA = :KB_ZOKUGARA ");
                sql.AppendLine("    AND T1.CD_CSTMR <> T1.CD_KANRENCSTMR ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_VCL", cdVcl);
                command.Add(":CD_CSTMR", cdCstmr);
                command.Add(":KB_ZOKUGARA", L2Constant.TVWL227TConst.KB_ZOKUGARA.Principal);

                // 実行
                DataTable dt = new DataTable();
                this.Fill(dt, command);

                if (dt.Rows.Count > 0)
                {
                    try
                    {
                        cdKanrencstmr = Convert.ToDecimal(dt.Rows[0]["CD_KANRENCSTMR"]);
                    }
                    catch (Exception)
                    {
                        cdKanrencstmr = 0;
                    }
                }
            }

            return cdKanrencstmr;
        }

        /// <summary>
        /// 顧客ID
        /// </summary>
        /// <param name="cdCstmr">基幹顧客ID</param>
        /// <param name="cdKaisya">会社コード</param>
        /// <returns>顧客ID</returns>
        public decimal GetCdCstmr(string cdDCstmr, string cdKaisya)
        {
            decimal cdCstmr = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("SELECT");
                sb.AppendLine("  CD_CSTMR");
                sb.AppendLine("  , CD_DCSTMR");
                sb.AppendLine("  , CD_KAISYA");
                sb.AppendLine("  , KN_OKYAKUSE");
                sb.AppendLine("  , KN_OKYAKUME");
                sb.AppendLine("  , KJ_OKYAKUM");
                sb.AppendLine("  , CD_STAFFTEN");
                sb.AppendLine("  , CD_STAFF");
                sb.AppendLine("  , NO_TEL");
                sb.AppendLine("  , NO_KEITAI");
                sb.AppendLine("  , KB_SEX");
                sb.AppendLine("  , KJ_KYYOBIT1");
                sb.AppendLine("  , KJ_KYAYOBI1");
                sb.AppendLine("  , KJ_KYYOBIT2");
                sb.AppendLine("  , KJ_KYAYOBI2");
                sb.AppendLine("  , CD_KAOTOROKU");
                sb.AppendLine("  , MJ_SKAOIMG");
                sb.AppendLine("  , MJ_LKAOIMG");
                sb.AppendLine("  , MJ_RTMEMO");
                sb.AppendLine("  , DT_SAKUSEI");
                sb.AppendLine("  , DT_KOSIN");
                sb.AppendLine("  , CD_SKSISYA");
                sb.AppendLine("  , CD_KSNSYA");
                sb.AppendLine("  , CD_SKSIKINO");
                sb.AppendLine("  , CD_KSNKINO");
                sb.AppendLine("  , MJ_SSKAOIMG");
                sb.AppendLine("FROM");
                sb.AppendLine("  TVWL010T");
                sb.AppendLine("WHERE");
                sb.AppendLine("     CD_HANBAITEN = :CD_HANBAITEN");
                sb.AppendLine(" AND CD_KAISYA = :CD_KAISYA");
                sb.AppendLine(" AND TRIM(CD_DCSTMR) = :CD_DCSTMR");
                sb.AppendLine("ORDER BY");
                sb.AppendLine("  CD_CSTMR");

                command.CommandText = sb.ToString();
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_DCSTMR", cdDCstmr);

                // 実行
                DataTable dt = new DataTable();
                this.Fill(dt, command);

                if (dt.Rows.Count > 0)
                {
                    try
                    {
                        cdCstmr = Convert.ToDecimal(dt.Rows[0]["CD_CSTMR"]);
                    }
                    catch (Exception)
                    {
                        cdCstmr = 0;
                    }
                }
            }

            return cdCstmr;
        }

        /// <summary>
        /// 使用者名を取得
        /// </summary>
        /// <param name="CdKaisya">会社コード</param>
        /// <param name="CdOkyaku">お客コード</param>
        /// <param name="CdNorikusi">陸支コード</param>
        /// <param name="KbNosyasyu">車種区分</param>
        /// <param name="CdNogyotai">業態コード</param>
        /// <param name="NoNoseiri">整理No</param>
        /// <returns>使用者名情報</returns>
        public DataTable GetSiyosyaMei(string CdKaisya, string CdOkyaku, string CdNorikusi, string KbNosyasyu, string CdNogyotai, string NoNoseiri)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("SELECT");
                sb.AppendLine("  CD_KAISYA");
                sb.AppendLine("  , CD_OKYAKU");
                sb.AppendLine("  , CD_NORIKUSI");
                sb.AppendLine("  , KB_NOSYASYU");
                sb.AppendLine("  , CD_NOGYOTAI");
                sb.AppendLine("  , NO_NOSEIRI");
                sb.AppendLine("  , MJ_SIYOSYA");
                sb.AppendLine("  , SUBSTRB(KN_SIYOSYA,0,30)||' '||SUBSTRB(KN_SIYOSYA,31) as KN_SIYOSYA");
                sb.AppendLine("FROM");
                sb.AppendLine("  TBAZ082M");
                sb.AppendLine("WHERE");
                sb.AppendLine("  CD_HANBAITEN = :CD_HANBAITEN");
                sb.AppendLine("  and CD_KAISYA = :CD_KAISYA");
                sb.AppendLine("  and CD_OKYAKU = :CD_OKYAKU");
                sb.AppendLine("  and TRIM(CD_NORIKUSI) = TRIM(:CD_NORIKUSI)");
                sb.AppendLine("  and TRIM(KB_NOSYASYU) = TRIM(:KB_NOSYASYU)");
                sb.AppendLine("  and TRIM(CD_NOGYOTAI) = TRIM(:CD_NOGYOTAI)");
                sb.AppendLine("  and TRIM(NO_NOSEIRI) = TRIM(:NO_NOSEIRI)");
                sb.AppendLine("ORDER BY");
                sb.AppendLine("  CD_KAISYA");
                sb.AppendLine("  , NO_SITERUIB");

                command.CommandText = sb.ToString();
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", CdKaisya);
                command.Add(":CD_OKYAKU", CdOkyaku);
                command.Add(":CD_NORIKUSI", CdNorikusi);
                command.Add(":KB_NOSYASYU", KbNosyasyu);
                command.Add(":CD_NOGYOTAI", CdNogyotai);
                command.Add(":NO_NOSEIRI", NoNoseiri);

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// おもてなし_顧客基本を取得します。
        /// </summary>
        /// <param name="cdCstmr">顧客ID</param>
        /// <returns></returns>
        public DataTable GetCustomer(decimal cdCstmr)
        {
            string sql =
                "SELECT CD_CSTMR, CD_DCSTMR, CD_KAISYA, "
              + "KN_OKYAKUSE, KN_OKYAKUME, KJ_OKYAKUM, "
              + "CD_STAFFTEN, CD_STAFF, NO_TEL, NO_KEITAI, KB_SEX, "
              + "KJ_KYYOBIT1, KJ_KYAYOBI1, KJ_KYYOBIT2, KJ_KYAYOBI2, "
              + "CD_KAOTOROKU, MJ_SKAOIMG, MJ_LKAOIMG, MJ_SSKAOIMG, "
              + "MJ_RTMEMO "
              + "FROM TVWL010T "
              + "WHERE CD_HANBAITEN = :CD_HANBAITEN "
              + "AND CD_CSTMR = :CD_CSTMR ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_CSTMR", cdCstmr);

            var dt = new DataTable();
            this.Fill(dt, command);
            return dt;
        }

        /// <summary>
        /// お客様属性の更新
        /// </summary>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="kbType">属性コード</param>
        /// <returns></returns>
        public int UpdateKyakuZokusei(decimal cdCstmr, string kbType)
        {

            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine(" UPDATE TVWL010T T1 ");
                    sql.AppendLine("    SET KB_KYAKUZOKUSEI = :KB_KYAKUZOKUSEI ");
                    sql.AppendLine("      , DT_KOSIN = SYSDATE ");
                    sql.AppendLine("      , CD_KSNSYA = :CD_KSNSYA ");
                    sql.AppendLine("      , CD_KSNKINO = :CD_KSNKINO ");
                    sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                    sql.AppendLine("    AND T1.CD_CSTMR = :CD_CSTMR ");

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":KB_KYAKUZOKUSEI", kbType);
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
        #endregion
    }
}

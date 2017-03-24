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
    /// <summary>
    /// 車両基本操作API データアクセス
    /// </summary>
    class OmotenashiSyaryoRepository : BaseRepository, IOmotenashiSyaryoRepository
    {
        #region コンストラクタ
        public OmotenashiSyaryoRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 公開関数

        /// <summary>
        /// 車両IDを新規で採番
        /// </summary>
        /// <returns>車両ID</returns>
        public decimal GetCdVcl()
        {
            decimal cdVcl = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT TVWL011S.NEXTVAL AS SEQ_CD_VCL ");
                sql.AppendLine("  FROM DUAL ");

                command.CommandText = sql.ToString();

                // 実行
                DataTable dt = new DataTable();
                this.Fill(dt, command);

                if (dt.Rows.Count > 0)
                {
                    try
                    {
                        cdVcl = (decimal)dt.Rows[0]["SEQ_CD_VCL"];
                    }
                    catch (Exception)
                    {
                        cdVcl = 0;
                    }
                }
            }

            return cdVcl;
        
        }

        /// <summary>
        /// おもてなし_車両基本の作成処理
        /// </summary>
        /// <param name="dto">おもてなし_車両基本DTO</param>
        /// <returns>処理結果</returns>
        public int InsertTVWL011T(TVWL011TDTO dto)
        {
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine(" INSERT ");
                    sql.AppendLine("   INTO TVWL011T ( ");
                    sql.AppendLine("        CD_VCL ");
                    sql.AppendLine("      , CD_CSTMR ");
                    sql.AppendLine("      , CD_KAISYA ");
                    sql.AppendLine("      , CD_NORIKUSI ");
                    sql.AppendLine("      , KJ_RIKUSIM ");
                    sql.AppendLine("      , KB_NOSYASYU ");
                    sql.AppendLine("      , CD_NOGYOTAI ");
                    sql.AppendLine("      , CD_NOGYOTAID ");
                    sql.AppendLine("      , NO_NOSEIRI ");
                    sql.AppendLine("      , MJ_SYAMEI ");
                    sql.AppendLine("      , MJ_COLOR ");
                    sql.AppendLine("      , DD_SYOTORO ");
                    sql.AppendLine("      , CD_HANKAISY ");
                    sql.AppendLine("      , CD_HANTENPO ");
                    sql.AppendLine("      , MJ_FRAMEKAT ");
                    sql.AppendLine("      , NO_FRAME ");
                    sql.AppendLine("      , DT_SAKUSEI ");
                    sql.AppendLine("      , DT_KOSIN ");
                    sql.AppendLine("      , CD_SKSISYA ");
                    sql.AppendLine("      , CD_KSNSYA ");
                    sql.AppendLine("      , CD_SKSIKINO ");
                    sql.AppendLine("      , CD_KSNKINO ");
                    sql.AppendLine("      , KB_SYUTOKU ");
                    sql.AppendLine("      , KB_SYRYSKBT ");
                    sql.AppendLine(" ) ");
                    sql.AppendLine(" VALUES ( ");
                    sql.AppendLine("        :CD_VCL ");
                    sql.AppendLine("      , :CD_CSTMR ");
                    sql.AppendLine("      , :CD_KAISYA ");
                    sql.AppendLine("      , :CD_NORIKUSI ");
                    sql.AppendLine("      , :KJ_RIKUSIM ");
                    sql.AppendLine("      , :KB_NOSYASYU ");
                    sql.AppendLine("      , :CD_NOGYOTAI ");
                    sql.AppendLine("      , :CD_NOGYOTAID ");
                    sql.AppendLine("      , :NO_NOSEIRI ");
                    sql.AppendLine("      , :MJ_SYAMEI ");
                    sql.AppendLine("      , :MJ_COLOR ");
                    sql.AppendLine("      , :DD_SYOTORO ");
                    sql.AppendLine("      , :CD_HANKAISY ");
                    sql.AppendLine("      , :CD_HANTENPO ");
                    sql.AppendLine("      , :MJ_FRAMEKAT ");
                    sql.AppendLine("      , :NO_FRAME ");
                    sql.AppendLine("      , SYSDATE ");
                    sql.AppendLine("      , SYSDATE ");
                    sql.AppendLine("      , :CD_SKSISYA ");
                    sql.AppendLine("      , :CD_KSNSYA ");
                    sql.AppendLine("      , :CD_SKSIKINO ");
                    sql.AppendLine("      , :CD_KSNKINO ");
                    sql.AppendLine("      , :KB_SYUTOKU ");
                    sql.AppendLine("      , :KB_SYRYSKBT )");

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":CD_VCL", dto.CdVcl);
                    command.Add(":CD_CSTMR", dto.CdCstmr);
                    command.Add(":CD_KAISYA", dto.CdKaisya ?? string.Empty);
                    command.Add(":CD_NORIKUSI", dto.CdNorikusi ?? string.Empty);
                    command.Add(":KJ_RIKUSIM", dto.KjRikusim ?? string.Empty);
                    command.Add(":KB_NOSYASYU", dto.KbNosyasyu ?? string.Empty);
                    command.Add(":CD_NOGYOTAI", dto.CdNogyotai ?? string.Empty);
                    command.Add(":CD_NOGYOTAID", dto.CdNogyotaid ?? string.Empty);
                    command.Add(":NO_NOSEIRI", dto.NoNoseiri ?? string.Empty);
                    command.Add(":MJ_SYAMEI", dto.MjSyamei ?? string.Empty);
                    command.Add(":MJ_COLOR", dto.MjColor ?? string.Empty);

                    if (dto.DdSyotoro == null)
                    {
                        command.Add(":DD_SYOTORO", DBNull.Value);
                    }
                    else
                    {
                        command.Add(":DD_SYOTORO", dto.DdSyotoro);
                    }

                    command.Add(":CD_HANKAISY", dto.CdHankaisy ?? string.Empty);
                    command.Add(":CD_HANTENPO", dto.CdHantenpo ?? string.Empty);
                    command.Add(":MJ_FRAMEKAT", dto.MjFramekat ?? string.Empty);
                    command.Add(":NO_FRAME", dto.NoFrame ?? string.Empty);
                    command.Add(":CD_SKSISYA", this.UserId);
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_SKSIKINO", this.ProgramId);
                    command.Add(":CD_KSNKINO", this.ProgramId);
                    command.Add(":KB_SYUTOKU", dto.KbSyutoku ?? string.Empty);
                    command.Add(":KB_SYRYSKBT", dto.KbSyryskbt ?? string.Empty);

                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL011T Insert Error", ex);
            }

            return ret;
        }

        /// <summary>
        /// おもてなし_車両基本の更新処理
        /// </summary>
        /// <param name="dto">おもてなし_車両基本DTO</param>
        /// <returns>処理結果</returns>
        public int UpdateTVWL011T(TVWL011TDTO dto)
        {
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine(" UPDATE TVWL011T ");
                    sql.AppendLine("    SET CD_KAISYA    = :CD_KAISYA    ");
                    sql.AppendLine("      , CD_NORIKUSI  = :CD_NORIKUSI  ");
                    sql.AppendLine("      , KJ_RIKUSIM   = :KJ_RIKUSIM   ");
                    sql.AppendLine("      , KB_NOSYASYU  = :KB_NOSYASYU  ");
                    sql.AppendLine("      , CD_NOGYOTAI  = :CD_NOGYOTAI  ");
                    sql.AppendLine("      , CD_NOGYOTAID = :CD_NOGYOTAID ");
                    sql.AppendLine("      , NO_NOSEIRI   = :NO_NOSEIRI   ");
                    sql.AppendLine("      , MJ_SYAMEI    = :MJ_SYAMEI    ");
                    sql.AppendLine("      , MJ_COLOR     = :MJ_COLOR     ");
                    sql.AppendLine("      , DD_SYOTORO   = :DD_SYOTORO   ");
                    sql.AppendLine("      , CD_HANKAISY  = :CD_HANKAISY  ");
                    sql.AppendLine("      , CD_HANTENPO  = :CD_HANTENPO  ");
                    sql.AppendLine("      , MJ_FRAMEKAT  = :MJ_FRAMEKAT  ");
                    sql.AppendLine("      , NO_FRAME     = :NO_FRAME     ");
                    sql.AppendLine("      , DT_KOSIN     = SYSDATE ");
                    sql.AppendLine("      , CD_KSNSYA    = :CD_KSNSYA    ");
                    sql.AppendLine("      , CD_KSNKINO   = :CD_KSNKINO   ");
                    sql.AppendLine("      , KB_SYUTOKU   = :KB_SYUTOKU   ");
                    sql.AppendLine("      , KB_SYRYSKBT  = :KB_SYRYSKBT   ");
                    sql.AppendLine("  WHERE CD_VCL = :CD_VCL  ");
                    sql.AppendLine("    AND CD_CSTMR = :CD_CSTMR "); 

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":CD_KAISYA", dto.CdKaisya ?? string.Empty);
                    command.Add(":CD_NORIKUSI", dto.CdNorikusi ?? string.Empty);
                    command.Add(":KJ_RIKUSIM", dto.KjRikusim ?? string.Empty);
                    command.Add(":KB_NOSYASYU", dto.KbNosyasyu ?? string.Empty);
                    command.Add(":CD_NOGYOTAI", dto.CdNogyotai ?? string.Empty);
                    command.Add(":CD_NOGYOTAID", dto.CdNogyotaid ?? string.Empty);
                    command.Add(":NO_NOSEIRI", dto.NoNoseiri ?? string.Empty);
                    command.Add(":MJ_SYAMEI", dto.MjSyamei ?? string.Empty);
                    command.Add(":MJ_COLOR", dto.MjColor ?? string.Empty);

                    if (dto.DdSyotoro == null)
                    {
                        command.Add(":DD_SYOTORO", DBNull.Value);
                    }
                    else
                    {
                        command.Add(":DD_SYOTORO", dto.DdSyotoro);
                    }

                    command.Add(":CD_HANKAISY", dto.CdHankaisy ?? string.Empty);
                    command.Add(":CD_HANTENPO", dto.CdHantenpo ?? string.Empty);

                    if (!string.IsNullOrEmpty(dto.NoFrame))
                    {
                        dto.NoFrame = dto.NoFrame.PadLeft(9, ' ');
                    }
                    command.Add(":MJ_FRAMEKAT", dto.MjFramekat ?? string.Empty);
                    command.Add(":NO_FRAME", dto.NoFrame ?? string.Empty);
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_KSNKINO", this.ProgramId);
                    command.Add(":CD_VCL", dto.CdVcl);
                    command.Add(":CD_CSTMR", dto.CdCstmr);
                    command.Add(":KB_SYUTOKU", dto.KbSyutoku ?? string.Empty);
                    command.Add(":KB_SYRYSKBT", dto.KbSyryskbt ?? string.Empty);

                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL011T Update Error", ex);
            }

            return ret;

        }

        /// <summary>
        /// 車両ID
        /// </summary>
        /// <returns>車両ID</returns>
        public decimal GetCdVcl(TVWL011TDTO dto)
        {
            decimal cdVcl = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("SELECT");
                sb.AppendLine("  CD_VCL");
                sb.AppendLine("  , CD_CSTMR");
                sb.AppendLine("  , CD_KAISYA");
                sb.AppendLine("  , CD_NORIKUSI");
                sb.AppendLine("  , KJ_RIKUSIM");
                sb.AppendLine("  , KB_NOSYASYU");
                sb.AppendLine("  , CD_NOGYOTAI");
                sb.AppendLine("  , CD_NOGYOTAID");
                sb.AppendLine("  , NO_NOSEIRI");
                sb.AppendLine("  , MJ_SYAMEI");
                sb.AppendLine("  , MJ_COLOR");
                sb.AppendLine("  , DD_SYOTORO");
                sb.AppendLine("  , CD_HANKAISY");
                sb.AppendLine("  , CD_HANTENPO");
                sb.AppendLine("  , MJ_FRAMEKAT");
                sb.AppendLine("  , NO_FRAME");
                sb.AppendLine("  , DT_SAKUSEI");
                sb.AppendLine("  , DT_KOSIN");
                sb.AppendLine("  , CD_SKSISYA");
                sb.AppendLine("  , CD_KSNSYA");
                sb.AppendLine("  , CD_SKSIKINO");
                sb.AppendLine("  , CD_KSNKINO");
                sb.AppendLine("FROM");
                sb.AppendLine("  TVWL011T");
                sb.AppendLine("WHERE");
                sb.AppendLine("  CD_CSTMR = :CD_CSTMR");
                sb.AppendLine("  AND RTRIM(KJ_RIKUSIM,' 　') = :KJ_RIKUSIM");
                sb.AppendLine("  AND TRIM(KB_NOSYASYU) = :KB_NOSYASYU");
                sb.AppendLine("  AND TRIM(CD_NOGYOTAID) = :CD_NOGYOTAID");
                sb.AppendLine("  AND TRIM(NO_NOSEIRI) = :NO_NOSEIRI");
                sb.AppendLine("ORDER BY");
                sb.AppendLine("  CD_VCL");

                command.CommandText = sb.ToString();
                command.Add(":CD_CSTMR", dto.CdCstmr);
                command.Add(":KJ_RIKUSIM", dto.KjRikusim ?? string.Empty);
                command.Add(":KB_NOSYASYU", dto.KbNosyasyu ?? string.Empty);
                command.Add(":CD_NOGYOTAID", dto.CdNogyotaid ?? string.Empty);
                command.Add(":NO_NOSEIRI", dto.NoNoseiri ?? string.Empty);

                // 実行
                DataTable dt = new DataTable();
                this.Fill(dt, command);

                if (dt.Rows.Count > 0)
                {
                    try
                    {
                        cdVcl = (decimal)dt.Rows[0]["CD_VCL"];
                    }
                    catch (Exception)
                    {
                        cdVcl = 0;
                    }
                }
            }

            return cdVcl;

        }
        #endregion
    }
}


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
using Lexus.Omotenashi.Common.Util;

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
                        cdVcl = Convert.ToDecimal(dt.Rows[0]["SEQ_CD_VCL"]);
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
                    sql.AppendLine("        CD_HANBAITEN ");
                    sql.AppendLine("      , CD_VCL ");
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
                    sql.AppendLine("        :CD_HANBAITEN ");
                    sql.AppendLine("      , :CD_VCL ");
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
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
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
                    sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN  ");
                    sql.AppendLine("    AND CD_VCL = :CD_VCL  ");
                    sql.AppendLine("    AND CD_CSTMR = :CD_CSTMR ");

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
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
                // おもてなし-1203 sh.ka 2019/08/28 START
                //throw new ApplicationException("TVWL011T Update Error", ex);
                throw new ApplicationException("TVWL011T Update Error " + string.Format("<CdKaisya:{0},CdVcl:{1},CD_CSTMR:{2},CdNorikusi:{3},KjRikusim:{4},KbNosyasyu:{5},CdNogyotai:{6},CdNogyotaid:{7},\r\n NoNoseiri:{8},MjSyamei:{9},MjColor:{10},DdSyotoro:{11},CdHankaisy:{12},CdHantenpo:{13},NoFrame:{14},MjFramekat:{15},KbSyutoku:{16},KbSyryskbt:{17}>"
                    , dto.CdKaisya, dto.CdVcl, dto.CdCstmr, dto.CdNorikusi, dto.KjRikusim, dto.KbNosyasyu, dto.CdNogyotai, dto.CdNogyotaid, dto.NoNoseiri, dto.MjSyamei, dto.MjColor, dto.DdSyotoro, dto.CdHankaisy, dto.CdHantenpo, dto.NoFrame, dto.MjFramekat, dto.KbSyutoku, dto.KbSyryskbt), ex);
                // おもてなし-1203 sh.ka 2019/08/28 END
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
                sb.AppendLine("  CD_HANBAITEN = :CD_HANBAITEN");
                sb.AppendLine("  AND CD_CSTMR = :CD_CSTMR");
                sb.AppendLine("  AND KJ_RIKUSIM  = :KJ_RIKUSIM ");
                sb.AppendLine("  AND KB_NOSYASYU = :KB_NOSYASYU");
                sb.AppendLine("  AND CD_NOGYOTAID = :CD_NOGYOTAID");
                sb.AppendLine("  AND NO_NOSEIRI = :NO_NOSEIRI");
                sb.AppendLine("ORDER BY");
                sb.AppendLine("  CD_VCL");

                

                command.CommandText = sb.ToString();
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_CSTMR", dto.CdCstmr);
                string keyRikusimKj = (dto.KjRikusim ?? string.Empty).Trim();
                keyRikusimKj = ChangeValue(keyRikusimKj,8);
                command.Add(":KJ_RIKUSIM", keyRikusimKj);
                string keyNoSyasyuKb = (dto.KbNosyasyu ?? string.Empty).Trim().PadRight(3);
                command.Add(":KB_NOSYASYU", keyNoSyasyuKb);
                string cdNogyotaid = (dto.CdNogyotaid ?? string.Empty).Trim();
                cdNogyotaid=ChangeValue(cdNogyotaid,3);
                command.Add(":CD_NOGYOTAID", cdNogyotaid);
                string keyNoSeiriNo = (dto.NoNoseiri ?? string.Empty).Trim().PadLeft(4, '0');
                command.Add(":NO_NOSEIRI", keyNoSeiriNo);

                // 実行
                DataTable dt = new DataTable();
                this.Fill(dt, command);

                if (dt.Rows.Count > 0)
                {
                    try
                    {
                        cdVcl = Convert.ToDecimal(dt.Rows[0]["CD_VCL"]);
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
        /// リコール・キャンペーン有無を取得
        /// </summary>
        /// <param name="CdVcl">車両ID</param>
        /// <param name="CdCstmr">顧客ID</param>
        /// <returns></returns>
        public bool GetRecallSC(decimal CdVcl, decimal CdCstmr)
        {
            bool ret = false;
            decimal cnt = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT ");
                sql.AppendLine("     --有効なリコールSCデータの件数をカウントする ");
                sql.AppendLine("     COUNT( J002.NO_SEIRI ) + COUNT( Y205.NO_SEIRI ) RSCCNT ");
                sql.AppendLine(" FROM ");
                sql.AppendLine("     TVWL011T T011           --おもてなし_車両基本 ");
                sql.AppendLine(" INNER JOIN ");
                sql.AppendLine("     TBFJ001G  J001    --リコールメインDB ");
                sql.AppendLine(" ON  J001.CD_HANBAITEN   = T011.CD_HANBAITEN ");
                sql.AppendLine(" AND  J001.CD_KAISYA   = T011.CD_KAISYA ");
                sql.AppendLine(" AND J001.MJ_FRAMEKAT = SUBSTR(T011.MJ_FRAMEKAT,1,6) ");
                sql.AppendLine(" AND J001.NO_FRAME    = SUBSTR(T011.NO_FRAME,3) ");
                sql.AppendLine(" AND J001.KB_JISSI    = '0' --未実施 ");
                sql.AppendLine(" LEFT JOIN ");
                sql.AppendLine("     TBFJ002G  J002    --リコール管理DB ");
                sql.AppendLine(" ON ");
                sql.AppendLine("     J001.CD_HANBAITEN = J002.CD_HANBAITEN ");
                sql.AppendLine(" AND J001.CD_KAISYA = J002.CD_KAISYA ");
                sql.AppendLine(" AND J001.NO_SEIRI  = J002.NO_SEIRI ");
                sql.AppendLine(" AND J001.NO_SEIRI <> J002.NO_KARISEI    --仮整理NOでないこと ");
                //sql.AppendLine(" AND J002.KB_REKUSASU = 'L'              --レクサスであること ");
                sql.AppendLine(" AND J002.DD_RECALLST <= SYSDATE         --リコール開始していること ");
                sql.AppendLine(" AND J002.DD_RECALLDT <= SYSDATE         --削除されていない事 ");
                sql.AppendLine(" LEFT JOIN ");
                sql.AppendLine("     TBFY205M  Y205 ");
                sql.AppendLine(" ON ");
                sql.AppendLine("     J001.CD_HANBAITEN = Y205.CD_HANBAITEN ");
                sql.AppendLine(" AND J001.CD_KAISYA = Y205.CD_KAISYA ");
                sql.AppendLine(" AND J001.NO_SEIRI  = Y205.NO_SEIRI ");
                sql.AppendLine(" AND J001.MJ_FRAMEKAT = Y205.MJ_FRAMEKAT ");
                sql.AppendLine(" AND Y205.DD_TEKKIKST <= SYSDATE         --適用開始期間内であること ");
                sql.AppendLine(" AND Y205.DD_TEKKIKED >= SYSDATE ");
                sql.AppendLine(" WHERE ");
                sql.AppendLine("     T011.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine(" AND T011.CD_VCL = :CD_VCL ");
                sql.AppendLine(" AND T011.CD_CSTMR = :CD_CSTMR ");
                sql.AppendLine(" AND T011.KB_SYUTOKU = '1'               --基幹取得車両であること ");

                command.CommandText = sql.ToString();

                // 実行
                DataTable dt = new DataTable();
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_VCL", CdVcl);
                command.Add(":CD_CSTMR", CdCstmr);

                this.Fill(dt, command);

                if (dt.Rows.Count > 0)
                {
                    try
                    {
                        cnt = Convert.ToDecimal(dt.Rows[0]["RSCCNT"]);
                    }
                    catch (Exception e)
                    {
                        cnt = 0;
                    }
                }
            }

            if (cnt > 0)
            {
                ret = true;
            }

            return ret;

        }

        /// <summary>
        /// リコールを取得
        /// </summary>
        /// <param name="CdVcl">車両ID</param>
        /// <param name="CdCstmr">顧客ID</param>
        /// <returns></returns>
        public bool GetRecall(decimal CdVcl, decimal CdCstmr)
        {
            bool ret = false;
            decimal cnt = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT COUNT(T3.NO_SEIRI) RSCCNT ");
                sql.AppendLine("   FROM TVWL011T T1 ");
                sql.AppendLine("  INNER JOIN ");
                sql.AppendLine("        TBFJ001G T2 ");
                sql.AppendLine("     ON T2.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND T2.MJ_FRAMEKAT = SUBSTR(T1.MJ_FRAMEKAT, 1, 6) ");
                sql.AppendLine("    AND T2.NO_FRAME = SUBSTR(T1.NO_FRAME, 3) ");
                sql.AppendLine("    AND T2.KB_MASSYO = '0' --登録 ");
                sql.AppendLine("    AND T2.KB_JISSI = '0'  --未実施 ");
                sql.AppendLine("  INNER JOIN ");
                sql.AppendLine("        TBFY205M T3 ");
                sql.AppendLine("     ON T3.CD_HANBAITEN = T2.CD_HANBAITEN ");
                sql.AppendLine("    AND T3.CD_KAISYA = T2.CD_KAISYA ");
                sql.AppendLine("    AND T3.NO_SEIRI = T2.NO_SEIRI ");
                sql.AppendLine("    AND T3.MJ_FRAMEKAT = T2.MJ_FRAMEKAT ");
                sql.AppendLine("    AND T3.DD_WARNINGS <= SYSDATE ");
                sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_VCL = :CD_VCL ");
                sql.AppendLine("    AND T1.CD_CSTMR = :CD_CSTMR ");
                sql.AppendLine("    AND T1.KB_SYUTOKU = '1' ");

                command.CommandText = sql.ToString();

                // 実行
                DataTable dt = new DataTable();
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_VCL", CdVcl);
                command.Add(":CD_CSTMR", CdCstmr);

                this.Fill(dt, command);

                if (dt.Rows.Count > 0)
                {
                    try
                    {
                        cnt = Convert.ToDecimal(dt.Rows[0]["RSCCNT"]);
                    }
                    catch (Exception e)
                    {
                        cnt = 0;
                    }
                }
            }

            if (cnt > 0)
            {
                ret = true;
            }

            return ret;

        }
        private string ChangeValue(string parameter,int length)
        {
            while (System.Text.Encoding.GetEncoding("Shift_JIS").GetByteCount(parameter) < length)
            {
                parameter += " ";
            }
            if (System.Text.Encoding.GetEncoding("Shift_JIS").GetByteCount(parameter) > length)
            {
                while (System.Text.Encoding.GetEncoding("Shift_JIS").GetByteCount(parameter) > length)
                {
                    parameter = parameter.Substring(0, parameter.Length - 1);
                }
            }
            return parameter;
        }
        #endregion
    }
}

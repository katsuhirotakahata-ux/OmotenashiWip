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
    /// 来店通知情報操作API データアクセス
    /// </summary>
    class NotifyVisitInfomationRepository : BaseRepository, INotifyVisitInfomationRepository
    {
        #region コンストラクタ
        public NotifyVisitInfomationRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 公開関数

        /// <summary>
        /// 来店通知テーブルを取得(TVWL225V)
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <returns>来店通知情報</returns>
        public DataTable GetNotifyVisitInfo(decimal NotifyVisitID)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" SELECT * ");
                //sql.AppendLine("   FROM TVWL225T ");
                sql.AppendLine("   FROM TVWL225V ");    //AF対応 View化
                sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN "); 
                sql.AppendLine("  AND CD_RTT = :CD_RTT "); 

                command.CommandText = sql.ToString();
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_RTT", NotifyVisitID);

                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// 来店通知テーブルを取得(TVWL225T)
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <returns>来店通知情報</returns>
        public DataTable GetNotifyVisitInfoOrg(decimal NotifyVisitID)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" SELECT * ");
                sql.AppendLine("   FROM TVWL225T ");
                sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("  AND CD_RTT = :CD_RTT ");

                command.CommandText = sql.ToString();
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_RTT", NotifyVisitID);

                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// 来店通知テーブルの応対SC社員コードを更新
        /// </summary>
        /// <param name="dto">来店通知DTO</param>
        /// <returns>処理結果</returns>
        public int UpdateOutaiSC(TVWL225TDTO dto)
        {
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine(" UPDATE TVWL225T ");
                    sql.AppendLine("    SET CD_OUTAISC = :CD_OUTAISC ");
                    sql.AppendLine("      , DT_KOSIN     = SYSDATE ");
                    sql.AppendLine("      , CD_KSNSYA    = :CD_KSNSYA ");
                    sql.AppendLine("      , CD_KSNKINO   = :CD_KSNKINO ");
                    sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN "); 
                    sql.AppendLine("  AND CD_RTT = :CD_RTT "); 

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    if (string.IsNullOrEmpty(dto.CdOutaisc))
                    {
                        command.Add(":CD_OUTAISC", DBNull.Value);
                    }
                    else
                    {
                        command.Add(":CD_OUTAISC", dto.CdOutaisc);
                    }

                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_KSNKINO", this.ProgramId);
                    command.Add(":CD_RTT", dto.CdRtt);

                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL225T Update Error", ex);
            }

            return ret;
        }

        /// <summary>
        /// 来店通知テーブルの顧客情報に関連する部分を更新
        /// </summary>
        /// <param name="dto">来店通知DTO</param>
        /// <param name="fgSiyosya">使用者情報有無</param>
        /// <returns>処理結果</returns>
        public int UpdateCustomerInfo(TVWL225TDTO dto, bool fgSiyosya)
        {
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine(" UPDATE TVWL225T ");
                    sql.AppendLine("    SET CD_CSTMR     = :CD_CSTMR ");
                    sql.AppendLine("      , KB_ONAJI     = :KB_ONAJI ");
                    sql.AppendLine("      , KN_OKYAKUSE  = :KN_OKYAKUSE ");
                    sql.AppendLine("      , KN_OKYAKUME  = :KN_OKYAKUME ");
                    sql.AppendLine("      , KJ_OKYAKUM   = :KJ_OKYAKUM ");

                    if (fgSiyosya)
                    {
                        sql.AppendLine("      , KN_SIYOSEI   = :KN_SIYOSEI ");
                        sql.AppendLine("      , KN_SIYOMEI   = :KN_SIYOMEI ");
                        sql.AppendLine("      , KJ_SIYOM     = :KJ_SIYOM ");
                    }
                    
                    sql.AppendLine("      , KJ_TANSCMEI  = :KJ_TANSCMEI ");
                    sql.AppendLine("      , KJ_TANSCPMEI = :KJ_TANSCPMEI ");
                    sql.AppendLine("      , KJ_KYYOBIT1  = :KJ_KYYOBIT1 ");
                    sql.AppendLine("      , KJ_KYAYOBI1  = :KJ_KYAYOBI1 ");
                    sql.AppendLine("      , KJ_KYYOBIT2  = :KJ_KYYOBIT2 ");
                    sql.AppendLine("      , KJ_KYAYOBI2  = :KJ_KYAYOBI2 ");
                    sql.AppendLine("      , FG_NEW       = :FG_NEW ");
                    sql.AppendLine("      , FG_TOKUBETU  = :FG_TOKUBETU ");
                    sql.AppendLine("      , DT_KOSIN     = SYSDATE ");
                    sql.AppendLine("      , CD_KSNSYA    = :CD_KSNSYA ");
                    sql.AppendLine("      , CD_KSNKINO   = :CD_KSNKINO ");
                    sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN "); 
                    sql.AppendLine("  AND CD_RTT = :CD_RTT "); 

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":CD_CSTMR", dto.CdCstmr);
                    command.Add(":KB_ONAJI", dto.KbOnaji);
                    command.Add(":KN_OKYAKUSE", dto.KnOkyakuse ?? string.Empty);
                    command.Add(":KN_OKYAKUME", dto.KnOkyakume ?? string.Empty);
                    command.Add(":KJ_OKYAKUM", dto.KjOkyakum ?? string.Empty);

                    if (fgSiyosya)
                    {
                        command.Add(":KN_SIYOSEI", dto.KnSiyosei ?? string.Empty);
                        command.Add(":KN_SIYOMEI", dto.KnSiyomei ?? string.Empty);
                        command.Add(":KJ_SIYOM", dto.KjSiyom ?? string.Empty);
                    }

                    command.Add(":KJ_TANSCMEI", dto.KjTanscmei ?? string.Empty);
                    command.Add(":KJ_TANSCPMEI", dto.KjTanscpmei ?? string.Empty);
                    command.Add(":KJ_KYYOBIT1", dto.KjKyyobit1 ?? string.Empty);
                    command.Add(":KJ_KYAYOBI1", dto.KjKyayobi1 ?? string.Empty);
                    command.Add(":KJ_KYYOBIT2", dto.KjKyyobit2 ?? string.Empty);
                    command.Add(":KJ_KYAYOBI2", dto.KjKyayobi2 ?? string.Empty);
                    command.Add(":FG_NEW", dto.FgNew);
                    command.Add(":FG_TOKUBETU", dto.FgTokubetu);
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_KSNKINO", this.ProgramId);
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_RTT", dto.CdRtt);

                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL225T Update Error", ex);
            }

            return ret;
        }
        
        /// <summary>
        /// 来店_客リスト(ご本人)を取得
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <returns>来店_客リストDTO</returns>
        public TVWL227TDTO GetPrincipalVisitCustomerList(decimal raitenTutiId)
        {
            TVWL227TDTO dto = new TVWL227TDTO();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT * ");
                sql.AppendLine("   FROM TVWL227T ");
                sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND CD_RTT = :CD_RTT ");
                sql.AppendLine("    AND KB_ZOKUGARA = :KB_ZOKUGARA ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_RTT", raitenTutiId);
                command.Add(":KB_ZOKUGARA", L2Constant.TVWL227TConst.KB_ZOKUGARA.Principal);

                DataTable dt = new DataTable();
                this.Fill(dt, command);

                if (dt.Rows.Count > 0)
                {
                    CommonUtil.SetDTOValueFromDataTable(dto, dt);
                }
                else
                {
                    dto = null;
                }
            }

            return dto;
        }

        /// <summary>
        /// 来店_客リストを削除
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="kaoTutiId">顔通知ID</param>
        /// <returns></returns>
        public int DeleteTVWL227T(decimal raitenTutiId, decimal kaoTutiId)
        {
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine(" DELETE  ");
                    sql.AppendLine("   FROM TVWL227T T1 ");
                    sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                    sql.AppendLine("    AND T1.CD_RTT = :CD_RTT ");
                    sql.AppendLine("    AND T1.CD_KAOTUTI = :CD_KAOTUTI ");

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_RTT", raitenTutiId);
                    command.Add(":CD_KAOTUTI", kaoTutiId);

                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL227T Delete Error", ex);
            }
            return ret;
        }

        /// <summary>
        /// 来店客リストを作成する
        /// </summary>
        /// <param name="raitenKyakuDto">来店客リストDTO</param>
        /// <param name="raitenTutiDto">来店通知DTO</param>
        /// <param name="csutomerId">顧客ID</param>
        /// <param name="fgSiyosya">使用者情報有無</param>
        /// <returns></returns>
        public int InsertTVWL227T(TVWL227TDTO raitenKyakuDto, TVWL225TDTO raitenTutiDto, decimal csutomerId, bool fgSiyosya)
        {
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine(" INSERT  ");
                    sql.AppendLine("   INTO TVWL227T ( ");
                    sql.AppendLine("        CD_HANBAITEN ");
                    sql.AppendLine("      , CD_RTT ");
                    sql.AppendLine("      , CD_KAOTUTI ");
                    sql.AppendLine("      , CD_CSTMR ");
                    sql.AppendLine("      , KN_OKYAKUSE ");
                    sql.AppendLine("      , KN_OKYAKUME ");
                    sql.AppendLine("      , KJ_OKYAKUM ");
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
                    sql.AppendLine("      , :CD_RTT ");
                    sql.AppendLine("      , :CD_KAOTUTI ");
                    sql.AppendLine("      , :CD_CSTMR ");
                    sql.AppendLine("      , :KN_OKYAKUSE ");
                    sql.AppendLine("      , :KN_OKYAKUME ");
                    sql.AppendLine("      , :KJ_OKYAKUM ");
                    sql.AppendLine("      , :KB_ZOKUGARA ");
                    sql.AppendLine("      , SYSDATE ");
                    sql.AppendLine("      , SYSDATE ");
                    sql.AppendLine("      , :CD_SKSISYA ");
                    sql.AppendLine("      , :CD_KSNSYA ");
                    sql.AppendLine("      , :CD_SKSIKINO ");
                    sql.AppendLine("      , :CD_KSNKINO ");
                    sql.AppendLine(" ) ");

                    command.CommandText = sql.ToString();

                    // パラメータ構築;
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_RTT", raitenKyakuDto.CdRtt);
                    command.Add(":CD_KAOTUTI", raitenKyakuDto.CdKaotuti);
                    command.Add(":CD_CSTMR", csutomerId);

                    if (fgSiyosya)
                    {
                        command.Add(":KN_OKYAKUSE", raitenTutiDto.KnSiyosei ?? string.Empty);
                        command.Add(":KN_OKYAKUME", raitenTutiDto.KnSiyomei ?? string.Empty);
                        command.Add(":KJ_OKYAKUM", raitenTutiDto.KjSiyom ?? string.Empty);
                    }
                    else
                    {
                        command.Add(":KN_OKYAKUSE", raitenTutiDto.KnOkyakuse ?? string.Empty);
                        command.Add(":KN_OKYAKUME", raitenTutiDto.KnOkyakume ?? string.Empty);
                        command.Add(":KJ_OKYAKUM", raitenTutiDto.KjOkyakum ?? string.Empty);
                    }
                    
                    command.Add(":KB_ZOKUGARA", L2Constant.TVWL227TConst.KB_ZOKUGARA.Principal);
                    command.Add(":CD_SKSISYA", this.UserId);
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_SKSIKINO", this.ProgramId);
                    command.Add(":CD_KSNKINO", this.ProgramId);

                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL227T Insert Error", ex);
            }
            return ret;
        }

        /// <summary>
        /// 来店通知テーブルの車両情報に関連する部分
        /// </summary>
        /// <param name="dto">来店通知DTO</param>
        /// <returns>処理結果</returns>
        public int UpdateVclInfo(TVWL225TDTO dto)
        {
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine(" UPDATE TVWL225T ");
                    sql.AppendLine("    SET CD_VCL        = :CD_VCL ");
                    sql.AppendLine("      , MJ_SYASYU     = :MJ_SYASYU ");
                    sql.AppendLine("      , MJ_COLOR      = :MJ_COLOR ");
                    sql.AppendLine("      , DT_SHODO      = :DT_SHODO ");
                    sql.AppendLine("      , MJ_KONYUTENPO = :MJ_KONYUTENPO ");
                    sql.AppendLine("      , DT_KOSIN      = SYSDATE ");
                    sql.AppendLine("      , CD_KSNSYA     = :CD_KSNSYA ");
                    sql.AppendLine("      , CD_KSNKINO    = :CD_KSNKINO ");
                    sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN "); 
                    sql.AppendLine("  AND CD_RTT = :CD_RTT "); 

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":CD_VCL", dto.CdVcl);
                    command.Add(":MJ_SYASYU", dto.MjSyasyu ?? string.Empty);
                    command.Add(":MJ_COLOR", dto.MjColor ?? string.Empty);

                    if (dto.DtShodo == null)
                    {
                        command.Add(":DT_SHODO", DBNull.Value);
                    }
                    else
                    {
                        command.Add(":DT_SHODO", dto.DtShodo);
                    }

                    command.Add(":MJ_KONYUTENPO", dto.MjKonyutenpo ?? string.Empty);
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_KSNKINO", this.ProgramId);
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_RTT", dto.CdRtt);

                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL225T Update Error", ex);
            }

            return ret;
        }

        /// <summary>
        /// スタッフマスタView取得
        /// </summary>
        /// <param name="CdKaisya">会社コード</param>
        /// <param name="CdTenpo">店舗コード</param>
        /// <param name="CdStuff">スタッフコード</param>
        /// <returns>来店通知情報</returns>
        public DataTable GetStaffMaster(string CdKaisya, string CdTenpo, string CdStuff)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" SELECT T1.KJ_SYAINMEI AS KJ_TANSCMEI ");
                sql.AppendLine("      , T2.KJ_SYAINMEI AS KJ_TANSCPMEI ");
                sql.AppendLine("   FROM TVWL224V T1 ");
                sql.AppendLine("   LEFT JOIN TVWL224V T2 ");
                sql.AppendLine("     ON T1.CD_HANBAITEN = T2.CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_KAISYA = T2.CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_TENPO = T2.CD_TENPO ");
                sql.AppendLine("    AND T1.CD_PEASYAIN = T2.CD_SYAIN ");
                sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("    AND T1.CD_SYAIN = :CD_SYAIN "); 

                command.CommandText = sql.ToString();
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", CdKaisya);
                command.Add(":CD_TENPO", CdTenpo);
                command.Add(":CD_SYAIN", CdStuff);

                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// 共通店舗DB取得
        /// </summary>
        /// <param name="CdKaisya">会社コード</param>
        /// <param name="CdTenpo">店舗コード</param>
        /// <returns>来店通知情報</returns>
        public DataTable GetTenpoInfo(string CdKaisya, string CdTenpo)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" SELECT T1.KJ_TENTANMS  ");
                sql.AppendLine("   FROM TBV0201M T1 ");
                sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_TENPO = :CD_TENPO "); 

                command.CommandText = sql.ToString();
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", CdKaisya);
                command.Add(":CD_TENPO", CdTenpo);

                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// 来店通知テーブルの目的名称と目的コードを更新する
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="mokutekiCd">来店目的コード</param>
        /// <param name="mokutekiMj">来店目的名称</param>
        /// <param name="MjMem">メモ</param>
        /// <returns>処理結果</returns>
        public int UpdateMokutekiInfo(decimal rttCd, string mokutekiCd, string mokutekiMj, string MjMem)
        {
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine("UPDATE TVWL225T");
                    sql.AppendLine("SET");
                    sql.AppendLine("  CD_UMOKUTEKI = :CD_UMOKUTEKI");
                    sql.AppendLine("  , MJ_UMOKUTEKI = :MJ_UMOKUTEKI");
                    sql.AppendLine("  , MJ_MEM = :MJ_MEM");
                    sql.AppendLine("  , DT_KOSIN = SYSDATE");
                    sql.AppendLine("  , CD_KSNSYA = :CD_KSNSYA");
                    sql.AppendLine("  , CD_KSNKINO = :CD_KSNKINO");
                    sql.AppendLine("WHERE");
                    sql.AppendLine("  CD_HANBAITEN = :CD_HANBAITEN");
                    sql.AppendLine("  AND CD_RTT = :CD_RTT");

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_RTT", rttCd);
                    command.Add(":CD_UMOKUTEKI", mokutekiCd ?? "");
                    command.Add(":MJ_UMOKUTEKI", mokutekiMj ?? "");
                    command.Add(":MJ_MEM", MjMem ?? "");
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_KSNKINO", this.ProgramId);

                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL225T Update Error", ex);
            }

            return ret;
        }

        /// <summary>
        /// 来店目的情報に関連する部分を更新する
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="yoyakuCd">予約ID</param>
        /// <param name="yoyakuFg">複数予約フラグ</param>
        /// <param name="rtmokutekiMj">来店通知来店目的名称</param>
        /// <param name="mokutekiCd">来店目的コード</param>
        /// <param name="mokutekiMj">来店目的名称</param>
        /// <param name="todoId">TODOID</param>
        /// <param name="ddSgyoed">作業終了年月日(YYYYMMDD形式)</param>
        /// <param name="tmSgyoed">作業終了時間(HHMM形式)</param>
        /// <returns>処理結果</returns>
        public int UpdateYoteiInfo(decimal rttCd, string yoyakuCd, string yoyakuFg, string rtmokutekiMj, string mokutekiCd, string mokutekiMj, string todoId, string ddSgyoed, string tmSgyoed)
        {
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine("UPDATE TVWL225T");
                    sql.AppendLine("SET");
                    sql.AppendLine("  CD_YOYAKU = :CD_YOYAKU");
                    sql.AppendLine("  , FG_YOYAKU = :FG_YOYAKU");
                    sql.AppendLine("  , MJ_RTMOKUTEKI = :MJ_RTMOKUTEKI");
                    sql.AppendLine("  , CD_UMOKUTEKI = :CD_UMOKUTEKI");
                    sql.AppendLine("  , MJ_UMOKUTEKI = :MJ_UMOKUTEKI");
                    sql.AppendLine("  , CD_TODOID = :CD_TODOID");
                    sql.AppendLine("  , DT_KOSIN = SYSDATE");
                    sql.AppendLine("  , CD_KSNSYA = :CD_KSNSYA");
                    sql.AppendLine("  , CD_KSNKINO = :CD_KSNKINO");
                    sql.AppendLine("  , DD_SGYOED = :DD_SGYOED");
                    sql.AppendLine("  , TM_SGYOED = :TM_SGYOED");
                    sql.AppendLine("WHERE");
                    sql.AppendLine("  CD_HANBAITEN = :CD_HANBAITEN");
                    sql.AppendLine("  AND CD_RTT = :CD_RTT");

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_RTT", rttCd);
                    command.Add(":CD_YOYAKU", yoyakuCd ?? "");
                    command.Add(":FG_YOYAKU", yoyakuFg ?? "");
                    command.Add(":MJ_RTMOKUTEKI", rtmokutekiMj ?? "");
                    command.Add(":CD_UMOKUTEKI", mokutekiCd ?? "");
                    command.Add(":MJ_UMOKUTEKI", mokutekiMj ?? "");
                    if (string.IsNullOrWhiteSpace(todoId))
                    {
                        command.Add(":CD_TODOID", 0);
                    }
                    else
                    {
                        command.Add(":CD_TODOID", todoId);
                    }
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_KSNKINO", this.ProgramId);
                    command.Add(":DD_SGYOED", ddSgyoed ?? "");
                    command.Add(":TM_SGYOED", tmSgyoed ?? "");

                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL225T Update Error", ex);
            }

            return ret;
        }


        /// <summary>
        /// 来店通知テーブルの留意事項有無フラグを更新する
        /// 指定された顧客IDの来店中の来店通知テーブルを更新対象とする。
        /// </summary>
        /// <param name="CdKaisya">会社コード</param>
        /// <param name="CdTenpo">店舗コード</param>
        /// <param name="CdCstmr">顧客ID</param>
        /// <param name="FgRyuui">留意事項有無フラグ</param>
        /// <returns>処理結果コード</returns>
        public int UpdateRyuuiInfo(string CdKaisya, string CdTenpo, decimal CdCstmr, string FgRyuui)
        {
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine("MERGE");
                    sql.AppendLine("INTO TVWL225T T1");
                    sql.AppendLine("  USING (");
                    sql.AppendLine("    SELECT");
                    sql.AppendLine("      TVWL225T.*");
                    sql.AppendLine("    FROM");
                    sql.AppendLine("      TVWL225T");
                    sql.AppendLine("      INNER JOIN TVWL310T");
                    sql.AppendLine("        ON TVWL225T.CD_HANBAITEN = TVWL310T.CD_HANBAITEN");
                    sql.AppendLine("        AND TVWL225T.CD_KAISYA = TVWL310T.CD_KAISYA");
                    sql.AppendLine("        AND TVWL225T.CD_TENPO = TVWL310T.CD_TENPO");
                    sql.AppendLine("        AND TVWL225T.CD_RTT = TVWL310T.CD_RTT");
                    sql.AppendLine("        AND TVWL310T.KB_RCHIP = '1'");
                    sql.AppendLine("        AND TVWL310T.DD_TAITEN IS NULL");
                    sql.AppendLine("    WHERE");
                    sql.AppendLine("      TVWL225T.CD_HANBAITEN = :CD_HANBAITEN");
                    sql.AppendLine("      AND TVWL225T.CD_CSTMR = :CD_CSTMR");
                    sql.AppendLine("      AND TVWL225T.CD_KAISYA = :CD_KAISYA");
                    sql.AppendLine("      AND TVWL225T.CD_TENPO = :CD_TENPO");
                    sql.AppendLine("      AND TVWL225T.DT_KENTI BETWEEN :DT_KAOTUTI1 AND :DT_KAOTUTI2");
                    sql.AppendLine("  ) T2");
                    sql.AppendLine("    ON (T1.CD_HANBAITEN = T2.CD_HANBAITEN AND T1.CD_RTT = T2.CD_RTT) WHEN MATCHED THEN UPDATE");
                    sql.AppendLine("SET");
                    sql.AppendLine("  FG_RYUUI = :FG_RYUUI");
                    sql.AppendLine("  , DT_KOSIN = SYSDATE");
                    sql.AppendLine("  , CD_KSNSYA = :CD_KSNSYA");
                    sql.AppendLine("  , CD_KSNKINO = :CD_KSNKINO");
    
                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_CSTMR", CdCstmr);
                    command.Add(":CD_KAISYA", CdKaisya);
                    command.Add(":CD_TENPO", CdTenpo);
                    command.Add(":DT_KAOTUTI1", DateTime.Today);
                    command.Add(":DT_KAOTUTI2", DateTime.Today.AddDays(1).AddSeconds(-1));
                    command.Add(":FG_RYUUI", FgRyuui ?? "");
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_KSNKINO", this.ProgramId);

                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL225T Update Error", ex);
            }

            return ret;
        }

        /// <summary>
        /// 来店通知テーブルの「作業終了年月日」「作業終了時間」を更新する
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <param name="DdUmodori">受付時戻り予定日(YYYYMMDD形式)</param>
        /// <param name="TmUmodori">受付時戻り予定時間(HHMM形式)</param>
        /// <param name="DdSgyoed">作業終了年月日(YYYYMMDD形式)</param>
        /// <param name="TmSgyoed">作業終了時間(HHMM形式)</param>
        /// <returns>処理結果コード</returns>
        public int UpdateWorkEndDateTimeInfo(decimal NotifyVisitID, string DdUmodori, string TmUmodori, string DdSgyoed, string TmSgyoed)
        {
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine("UPDATE TVWL225T");
                    sql.AppendLine("SET");
                    sql.AppendLine("    DD_UMODORI = NVL(:DD_UMODORI,DD_UMODORI)");
                    sql.AppendLine("  , TM_UMODORI = NVL(:TM_UMODORI,TM_UMODORI)");
                    sql.AppendLine("  , DD_SGYOED = NVL(:DD_SGYOED,DD_SGYOED)");
                    sql.AppendLine("  , TM_SGYOED = NVL(:TM_SGYOED,TM_SGYOED)");
                    sql.AppendLine("  , DT_KOSIN = SYSDATE");
                    sql.AppendLine("  , CD_KSNSYA = :CD_KSNSYA");
                    sql.AppendLine("  , CD_KSNKINO = :CD_KSNKINO");
                    sql.AppendLine("WHERE");
                    sql.AppendLine("  CD_HANBAITEN = :CD_HANBAITEN");
                    sql.AppendLine("  AND CD_RTT = :CD_RTT");

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_RTT", NotifyVisitID);
                    command.Add(":DD_UMODORI", DdUmodori == null ? DBNull.Value : (object)DdUmodori);
                    command.Add(":TM_UMODORI", TmUmodori == null ? DBNull.Value : (object)TmUmodori);
                    command.Add(":DD_SGYOED", DdSgyoed == null ? DBNull.Value : (object)DdSgyoed);
                    command.Add(":TM_SGYOED", TmSgyoed == null ? DBNull.Value : (object)TmSgyoed);
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_KSNKINO", this.ProgramId);

                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL225T Update Error", ex);
            }

            return ret;
        }


        /// <summary>
        /// 来店通知テーブルの「待ち外出区分」「受付時戻り日・時刻」「休憩外出フラグ」を更新する
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <param name="KbMatiGaisyutu">待ち外出区分（１：待ち、２：外出）</param>
        /// <param name="DdUmodori">受付時戻り予定日(YYYYMMDD形式)</param>
        /// <param name="TmUmodori">受付時戻り予定時間(HHMM形式)</param>
        /// <param name="FgKyukeiGaisyutu">休憩外出フラグ（０：休憩外出でない、１：休憩外出である）</param>
        /// <returns>処理結果コード</returns>
        public int UpdateMatiGaisyutu(decimal NotifyVisitID, string KbMatiGaisyutu, string DdUmodori, string TmUmodori, string FgKyukeiGaisyutu)
        {
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine("UPDATE TVWL225T");
                    sql.AppendLine("SET");
                    sql.AppendLine("    DD_UMODORI = :DD_UMODORI");
                    sql.AppendLine("  , TM_UMODORI = :TM_UMODORI");
                    sql.AppendLine("  , KB_UMATIGAISYUTU = :KB_UMATIGAISYUTU");
                    sql.AppendLine("  , FG_KYUKEIGAISYUTU = :FG_KYUKEIGAISYUTU");
                    sql.AppendLine("  , DT_KOSIN = SYSDATE");
                    sql.AppendLine("  , CD_KSNSYA = :CD_KSNSYA");
                    sql.AppendLine("  , CD_KSNKINO = :CD_KSNKINO");
                    sql.AppendLine("WHERE");
                    sql.AppendLine("  CD_HANBAITEN = :CD_HANBAITEN");
                    sql.AppendLine("  AND CD_RTT = :CD_RTT");

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_RTT", NotifyVisitID);
                    command.Add(":DD_UMODORI", string.IsNullOrWhiteSpace(DdUmodori) ? DBNull.Value : (object)DdUmodori);
                    command.Add(":TM_UMODORI", string.IsNullOrWhiteSpace(TmUmodori) ? DBNull.Value : (object)TmUmodori);
                    command.Add(":KB_UMATIGAISYUTU", KbMatiGaisyutu);
                    command.Add(":FG_KYUKEIGAISYUTU", FgKyukeiGaisyutu);
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_KSNKINO", this.ProgramId);

                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL225T Update Error", ex);
            }

            return ret;
        }

        /// <summary>
        /// 来店通知テーブルの洗車予約情報をキャンセルする
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <returns>処理結果コード</returns>
        public int UpdateWashReservationCancel(decimal NotifyVisitID)
        {
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine("UPDATE TVWL225T");
                    sql.AppendLine("SET");
                    sql.AppendLine("    DD_UMODORI = NULL");
                    sql.AppendLine("  , TM_UMODORI = NULL");
                    sql.AppendLine("  , DT_KOSIN = SYSDATE");
                    sql.AppendLine("  , CD_KSNSYA = :CD_KSNSYA");
                    sql.AppendLine("  , CD_KSNKINO = :CD_KSNKINO");
                    sql.AppendLine("  , DD_SGYOED = NULL");
                    sql.AppendLine("  , TM_SGYOED = NULL");
                    sql.AppendLine("  , NO_WASH = NULL");
                    sql.AppendLine("  , KB_WASHMOTO = NULL");
                    sql.AppendLine("WHERE");
                    sql.AppendLine("  CD_HANBAITEN = :CD_HANBAITEN");
                    sql.AppendLine("  AND CD_RTT = :CD_RTT");
                    sql.AppendLine("  AND (NO_WASH IS NOT NULL AND NO_WASH <> 0)");

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_RTT", NotifyVisitID);
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_KSNKINO", this.ProgramId);

                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL225T Update Error", ex);
            }

            return ret;
        }

        /// <summary>
        /// 退店日時を更新する
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <param name="LeaveTime">退店日時</param>
        /// <returns>処理結果コード</returns>
        public int UpdateTaitenDt(decimal NotifyVisitID, DateTime? LeaveTime)
        {
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine("UPDATE TVWL225T");
                    sql.AppendLine("SET");
                    if (LeaveTime == null) 
                    {
                        sql.AppendLine("    DT_TAITEN = null");
                        sql.AppendLine("  , CD_UKEST = '30'");
                    }
                    else
                    {
                        sql.AppendLine("    DT_TAITEN = :DT_TAITEN");
                        sql.AppendLine("  , CD_UKEST = '60'");
                    }
                    sql.AppendLine("  , DT_KOSIN = SYSDATE");
                    sql.AppendLine("  , CD_KSNSYA = :CD_KSNSYA");
                    sql.AppendLine("  , CD_KSNKINO = :CD_KSNKINO");
                    sql.AppendLine("WHERE");
                    sql.AppendLine("  CD_HANBAITEN = :CD_HANBAITEN");
                    sql.AppendLine("  AND CD_RTT = :CD_RTT");

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_RTT", NotifyVisitID);
                    if (LeaveTime != null)
                    {
                        command.Add(":DT_TAITEN", LeaveTime);
                    }
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_KSNKINO", this.ProgramId);

                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL225T Update Error", ex);
            }

            return ret;
        }
        
        /// <summary>
        /// ご用命リストテーブルにステータスを更新する
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <param name="StatusCD">ステータス</param>
        /// <param name="GoyoumeiId">来店通知ID</param>
        /// <returns>処理結果コード</returns>
        public int UpdateTVWL021TStatusCD(decimal NotifyVisitID, string StatusCD, string GoyoumeiId)
        {
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine(" UPDATE TVWL021T T1 ");
                    sql.AppendLine("    SET T1.CD_RTUKE = :CD_RTT ");
                    sql.AppendLine("      , T1.CD_STATUS = :CD_STATUS ");
                    sql.AppendLine("      , T1.DT_KOSIN = SYSDATE ");
                    sql.AppendLine("      , T1.CD_KSNSYA = :CD_KSNSYA ");
                    sql.AppendLine("      , T1.CD_KSNKINO = :CD_KSNKINO ");
                    sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                    sql.AppendLine("  AND T1.CD_GYMELIST = :CD_GYMELIST ");

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_RTT", NotifyVisitID);
                    command.Add(":CD_STATUS", StatusCD);
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_KSNKINO", this.ProgramId);
                    command.Add(":CD_GYMELIST", GoyoumeiId);

                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL021T Update Error", ex);
            }

            return ret;
        
        }

        /// <summary>
        /// ご用命リストテーブルのステータスを更新する（退店処理用）
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <param name="cancel">キャンセル有無</param>
        /// <returns>処理結果コード</returns>
        public int UpdateTVWL021TStatusCDLeave(decimal NotifyVisitID, bool cancel)
        {
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine("UPDATE TVWL021T ");
                    sql.AppendLine("SET");
                    sql.AppendLine("    CD_STATUS = :CD_STATUS");
                    sql.AppendLine("  , DT_KOSIN = SYSDATE");
                    sql.AppendLine("  , CD_KSNSYA = :CD_KSNSYA");
                    sql.AppendLine("  , CD_KSNKINO = :CD_KSNKINO");
                    sql.AppendLine("WHERE");
                    sql.AppendLine("  CD_HANBAITEN = :CD_HANBAITEN");
                    sql.AppendLine("  AND CD_RTUKE = :CD_RTT");

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_RTT", NotifyVisitID);
                    if (cancel)
                    {
                        command.Add(":CD_STATUS", L0Constant.TVWL021TConst.CD_STATUS.Effectiveness);
                    }
                    else
                    {
                        command.Add(":CD_STATUS", L0Constant.TVWL021TConst.CD_STATUS.Complete);
                    }
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_KSNKINO", this.ProgramId);

                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL021T Update Error", ex);
            }

            return ret;

        }

        /// <summary>
        /// 申し送りリストテーブルにステータスを更新する
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <param name="StatusCD">ステータス</param>
        /// <returns>処理結果コード</returns>
        public int UpdateTVWL022TStatusCD(decimal NotifyVisitID, string StatusCD)
        {
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();
                    command.CommandText = sql.ToString();
                    sql.AppendLine("     MERGE INTO TVWL022T T1 ");
                    sql.AppendLine("      USING TVWL225T T2 ");
                    sql.AppendLine("      ON ( ");
                    sql.AppendLine("        T1.CD_HANBAITEN = T2.CD_HANBAITEN ");
                    sql.AppendLine("        AND T1.CD_KAISYA = T2.CD_KAISYA ");
                    sql.AppendLine("        AND T1.CD_TENPO = T2.CD_TENPO ");
                    sql.AppendLine("        AND T1.CD_CSTMR = T2.CD_CSTMR ");
                    sql.AppendLine("        AND T1.CD_VCL = T2.CD_VCL ");
                    sql.AppendLine("        AND ((T1.CD_STATUS IN (:CD_STATUS_00, :CD_STATUS_10) ");
                    sql.AppendLine("              AND T1.KB_TUTI = :KB_TUTI_10) ");
                    sql.AppendLine("            OR (T1.CD_STATUS IN (:CD_STATUS_00, :CD_STATUS_10) ");
                    sql.AppendLine("                AND T1.KB_TUTI = :KB_TUTI_20 ");
                    sql.AppendLine("                AND T1.DD_TUTIED <= TO_CHAR(SYSDATE,'yyyyMMdd'))) ");
                    sql.AppendLine("        AND T2.CD_HANBAITEN = :CD_HANBAITEN ");
                    sql.AppendLine("        AND T2.CD_RTT = :CD_RTT ");
                    sql.AppendLine("      ) ");
                    sql.AppendLine("      WHEN MATCHED THEN UPDATE ");
                    sql.AppendLine("      SET ");
                    sql.AppendLine("        T1.CD_RTUKE = :CD_RTT ");
                    sql.AppendLine("      , T1.CD_STATUS = CASE WHEN T1.CD_STATUS = :CD_STATUS_00 THEN :CD_STATUS_90 ");
                    sql.AppendLine("                            WHEN T1.CD_STATUS = :CD_STATUS_10 THEN :CD_STATUS_91 ");
                    sql.AppendLine("                            ELSE T1.CD_STATUS  ");
                    sql.AppendLine("                       END ");
                    sql.AppendLine("      , T1.DT_KOSIN = SYSDATE ");
                    sql.AppendLine("      , T1.CD_KSNSYA = :CD_KSNSYA ");
                    sql.AppendLine("      , T1.CD_KSNKINO = :CD_KSNKINO "); 

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_RTT", NotifyVisitID);
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_KSNKINO", this.ProgramId);
                    command.Add(":CD_STATUS_00", L0Constant.TVWL022TConst.CD_STATUS.Effectiveness);
                    command.Add(":CD_STATUS_10", L0Constant.TVWL022TConst.CD_STATUS.Done);
                    command.Add(":CD_STATUS_90", L0Constant.TVWL022TConst.CD_STATUS.Complete);
                    command.Add(":CD_STATUS_91", L0Constant.TVWL022TConst.CD_STATUS.DoneComplete);
                    command.Add(":KB_TUTI_10", L0Constant.TVWL022TConst.KB_TUTI.OnlyThisTime);
                    command.Add(":KB_TUTI_20", L0Constant.TVWL022TConst.KB_TUTI.PeriodDesignation);

                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL022T Update Error", ex);
            }

            return ret;
        }

        /// <summary>
        /// 申し送りリストテーブルに来店通知IDを更新する
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <returns>処理結果コード</returns>
        public int UpdateTVWL022TCdRtuke(decimal NotifyVisitID)
        {
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    var sql = @"
                                UPDATE TVWL022T 
                                SET
                                    CD_RTUKE = :CD_RTT
                                    , DT_KOSIN = SYSDATE
                                    , CD_KSNSYA = :CD_KSNSYA
                                    , CD_KSNKINO = :CD_KSNKINO 
                                WHERE
                                    CD_HANBAITEN = :CD_HANBAITEN                                    AND CD_RTT = :CD_RTT                                ";

                    
                    command.CommandText = sql;

                    // パラメータ構築
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_RTT", NotifyVisitID);
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_KSNKINO", this.ProgramId);

                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL022T Update Error", ex);
            }

            return ret;
        }

        /// <summary>
        /// 申し送りリストテーブルのステータスを更新する（退店処理用）
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <param name="cancel">キャンセル有無</param>
        /// <returns>処理結果コード</returns>
        public int UpdateTVWL022TStatusCDLeave(decimal NotifyVisitID, bool cancel)
        {
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine(" UPDATE TVWL022T ");
                    sql.AppendLine("    SET CD_STATUS = CASE WHEN CD_STATUS = :CD_STATUS_1_1 THEN :CD_STATUS_1_2 ");
                    sql.AppendLine("                         WHEN CD_STATUS = :CD_STATUS_2_1 THEN :CD_STATUS_2_2 ");
                    sql.AppendLine("                         ELSE CD_STATUS ");
                    sql.AppendLine("                    END ");
                    sql.AppendLine("      , DT_KOSIN = SYSDATE ");
                    sql.AppendLine("      , CD_KSNSYA = :CD_KSNSYA ");
                    sql.AppendLine("      , CD_KSNKINO = :CD_KSNKINO ");
                    sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN "); 
                    sql.AppendLine("  AND CD_RTUKE = :CD_RTT "); 

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_RTT", NotifyVisitID);
                    if (cancel)
                    {
                        // 非用済み
                        command.Add(":CD_STATUS_1_1", L0Constant.TVWL022TConst.CD_STATUS.Complete);
                        command.Add(":CD_STATUS_1_2", L0Constant.TVWL022TConst.CD_STATUS.Effectiveness);
                        // 用済み
                        command.Add(":CD_STATUS_2_1", L0Constant.TVWL022TConst.CD_STATUS.DoneComplete);
                        command.Add(":CD_STATUS_2_2", L0Constant.TVWL022TConst.CD_STATUS.Done);
                    }
                    else
                    {
                        // 非用済み
                        command.Add(":CD_STATUS_1_1", L0Constant.TVWL022TConst.CD_STATUS.Effectiveness);
                        command.Add(":CD_STATUS_1_2", L0Constant.TVWL022TConst.CD_STATUS.Complete);
                        // 用済み
                        command.Add(":CD_STATUS_2_1", L0Constant.TVWL022TConst.CD_STATUS.Done);
                        command.Add(":CD_STATUS_2_2", L0Constant.TVWL022TConst.CD_STATUS.DoneComplete);
                    }
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_KSNKINO", this.ProgramId);

                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL022T Update Error", ex);
            }

            return ret;

        }

        /// <summary>
        /// 外出戻り日時を更新する
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <param name="DtGmodori">外出戻り日時</param>
        /// <returns>処理結果コード</returns>
        public int UpdateGaisyutuModoriDt(decimal NotifyVisitID, DateTime? DtGmodori)
        {
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine("UPDATE TVWL225T");
                    sql.AppendLine("SET");
                    sql.AppendLine("    DT_GMODORI = :DT_GMODORI");
                    sql.AppendLine("  , DT_KOSIN = SYSDATE");
                    sql.AppendLine("  , CD_KSNSYA = :CD_KSNSYA");
                    sql.AppendLine("  , CD_KSNKINO = :CD_KSNKINO");
                    sql.AppendLine("WHERE");
                    sql.AppendLine("  CD_HANBAITEN = :CD_HANBAITEN");
                    sql.AppendLine("  AND CD_RTT = :CD_RTT");

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_RTT", NotifyVisitID);
                    if (DtGmodori == null)
                    {
                        command.Add(":DT_GMODORI", DBNull.Value);
                    }
                    else
                    {
                        command.Add(":DT_GMODORI", DtGmodori);
                    }
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_KSNKINO", this.ProgramId);

                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL225T Update Error", ex);
            }

            return ret;
        }
        
        /// <summary>
        /// 受付完了時に更新対象となるご用命情報を取得する。
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <returns>受付完了時に更新対象となるご用命情報を</returns>
        public DataTable GetUpdateTargetGoyomeiIdReceptionCompletion(decimal NotifyVisitID)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" SELECT * ");
                sql.AppendLine("   FROM ( ");
                sql.AppendLine(" SELECT T21Y.CD_VCL, T21Y.CD_CSTMR, T21Y.CD_GYMELIST ");
                sql.AppendLine("   FROM TVWL225T T25 ");
                sql.AppendLine("   LEFT JOIN ");
                sql.AppendLine("        TVWL101T T01 --予約リスト ");
                sql.AppendLine("     ON T25.CD_HANBAITEN = T01.CD_HANBAITEN ");
                sql.AppendLine("    AND T25.CD_YOYAKU = T01.CD_YOYAKU ");
                sql.AppendLine("    AND T25.CD_KAISYA = T01.CD_KAISYA ");
                sql.AppendLine("    AND T25.CD_TENPO = T01.CD_TENPO    ");
                sql.AppendLine("   LEFT JOIN ");
                sql.AppendLine("      ( SELECT ");
                sql.AppendLine("               T.CD_HANBAITEN, T.CD_KAISYA, T.CD_TENPO, T.CD_VCL, T.CD_CSTMR, T.DT_YOYAKU, T.TM_YOTEI, T.CD_GYMELIST ");
                sql.AppendLine("          FROM TVWL021T T  ");
                sql.AppendLine("         WHERE T.CD_HANBAITEN  = :CD_HANBAITEN ");
                sql.AppendLine("           AND T.CD_YOYAKU IS NOT NULL ");
                sql.AppendLine("           AND T.CD_STATUS = '00'  ");
                sql.AppendLine("           AND T.KB_DELRESERVE = :KB_DELRESERVE ");
                sql.AppendLine("      ) T21Y ");
                sql.AppendLine("     ON  T21Y.CD_HANBAITEN  = T01.CD_HANBAITEN ");
                sql.AppendLine("     AND T21Y.CD_KAISYA  = T01.CD_KAISYA ");
                sql.AppendLine("     AND T21Y.CD_TENPO   = T01.CD_TENPO ");
                sql.AppendLine("     AND T21Y.CD_VCL     = T01.CD_VCL ");
                sql.AppendLine("     AND T21Y.CD_CSTMR   = T01.CD_CSTMR ");
                sql.AppendLine("     AND T21Y.DT_YOYAKU  = T01.DT_YOYAKU ");
                sql.AppendLine("     AND T21Y.TM_YOTEI   = T01.TM_YOTEI ");
                sql.AppendLine("  WHERE T25.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("     AND T25.CD_RTT = :CD_RTT ");
                sql.AppendLine("   ");
                sql.AppendLine(" UNION ALL ");
                sql.AppendLine("  ");
                sql.AppendLine(" SELECT T21R.CD_VCL, T21R.CD_CSTMR, T21R.CD_GYMELIST ");
                sql.AppendLine("   FROM TVWL225T T25 ");
                sql.AppendLine("     --来店?受付完了前のご用命の集計 ");
                sql.AppendLine("   LEFT JOIN ");
                sql.AppendLine("     (SELECT T.CD_HANBAITEN , T.CD_KAISYA , T.CD_TENPO , T.CD_VCL,  T.CD_CSTMR, TRUNC(T.DT_SAKUSEI) DD_SAKUSEI, T.CD_GYMELIST ");
                sql.AppendLine("        FROM TVWL021T T  ");
                sql.AppendLine("       WHERE T.CD_HANBAITEN  = :CD_HANBAITEN  ");
                sql.AppendLine("         AND T.CD_STATUS  = '00'  ");
                sql.AppendLine("         AND T.DT_SAKUSEI >= TRUNC(SYSDATE-90) ");
                sql.AppendLine("         AND (T.CD_YOYAKU  IS NULL  OR T.CD_YOYAKU = 0) ");
                sql.AppendLine("         AND T.CD_RTUKE   IS NULL  -- 受付完了していないもの ");
                sql.AppendLine("     ) T21R ");
                sql.AppendLine("    ON  T21R.CD_HANBAITEN  = T25.CD_HANBAITEN ");
                sql.AppendLine("    AND T21R.CD_KAISYA  = T25.CD_KAISYA ");
                sql.AppendLine("    AND T21R.CD_TENPO   = T25.CD_TENPO ");
                sql.AppendLine("    AND T21R.CD_CSTMR   = T25.CD_CSTMR ");
                sql.AppendLine("    AND T21R.CD_VCL     = T25.CD_VCL  ");
                sql.AppendLine("    AND T25.DT_KENTI BETWEEN T21R.DD_SAKUSEI AND T21R.DD_SAKUSEI + 1 ");
                sql.AppendLine("  WHERE T25.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND T25.CD_RTT = :CD_RTT ");
                sql.AppendLine(" ) ");

                command.CommandText = sql.ToString();
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_RTT", NotifyVisitID);
                command.Add(":KB_DELRESERVE", L0Constant.TVWL021TConst.KB_DELRESERVE.Alive);

                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// 来店通知IDから予約IDを取得する
        /// </summary>
        /// <param name="CdRtt">来店通知ID</param>
        /// <returns>来店通知情報</returns>
        public DataTable GetYoyakuCd(decimal CdRtt)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                var sql = @"                            SELECT
                                NVL(CD_YOYAKU, 0) AS CD_YOYAKU 
                            FROM
                                TVWL225T 
                            WHERE
                                CD_HANBAITEN = :CD_HANBAITEN                                AND CD_RTT = :CD_RTT                            ";

                command.CommandText = sql;
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_RTT", CdRtt);

                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// 顧客情報を取得
        /// </summary>
        /// <param name="CdCstmr">顧客ID</param>
        public DataTable GetCustomerInfo(decimal CdCstmr)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("SELECT * ");
            sb.AppendLine("FROM");
            sb.AppendLine("  TVWL010T");
            sb.AppendLine("WHERE");
            sb.AppendLine("  CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("  AND CD_CSTMR = :CD_CSTMR");

            command.CommandText = sb.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_CSTMR", CdCstmr);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }

        /// <summary>
        /// 車両情報を取得
        /// </summary>
        /// <param name="CdVcl">車両ID</param>
        /// <param name="CdCstmr">顧客ID</param>
        public DataTable GetCarInfo(decimal CdVcl, decimal CdCstmr)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("SELECT * ");
            sb.AppendLine("FROM");
            sb.AppendLine("  TVWL011T");
            sb.AppendLine("WHERE");
            sb.AppendLine("      CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("  AND CD_VCL = :CD_VCL");
            sb.AppendLine("  AND CD_CSTMR = :CD_CSTMR");

            command.CommandText = sb.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_VCL", CdVcl);
            command.Add(":CD_CSTMR", CdCstmr);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }

        /// <summary>
        /// 来店状況として「来店中」または「再来店」の判断をするための情報を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd"></param>
        /// <param name="CdVcl"></param>
        /// <param name="CdCstmr"></param>
        /// <returns></returns>
        public DataTable GetRaitenStatusInfo(string kaisyaCd, string tenpoCd, decimal CdVcl, decimal CdCstmr)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("SELECT");
            sb.AppendLine("  SUM(");
            sb.AppendLine("  CASE WHEN T1.CD_UKEST = '30' ");   //来店中のカウント
            sb.AppendLine("  THEN 1");
            sb.AppendLine("  ELSE 0 END");
            sb.AppendLine("  ) AS FG_RAITEN");
            sb.AppendLine("  , MAX(CASE WHEN T1.CD_UKEST IN ('40','60') THEN T1.DT_KENTI ELSE NULL END) AS DT_ZRITEN"); //直近の削除または退店データの検知時刻
            sb.AppendLine("FROM");
            sb.AppendLine("  TVWL225V T1");
            sb.AppendLine("WHERE");
            sb.AppendLine("  T1.CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("  AND T1.CD_KAISYA = :CD_KAISYA");
            sb.AppendLine("  AND T1.CD_TENPO = :CD_TENPO");
            sb.AppendLine("  AND T1.CD_VCL = :CD_VCL");
            sb.AppendLine("  AND T1.CD_CSTMR = :CD_CSTMR");
            sb.AppendLine("  AND T1.CD_UKEST IN('30','40','60')");
            sb.AppendLine("  AND T1.DT_KENTI BETWEEN :DT_KENTI1 AND :DT_KENTI2");
            sb.AppendLine("    GROUP BY ");
            sb.AppendLine("    T1.CD_KAISYA");
            sb.AppendLine("    ,T1.CD_TENPO");

            command.CommandText = sb.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tenpoCd);
            command.Add(":CD_VCL", CdVcl);
            command.Add(":CD_CSTMR", CdCstmr);
            command.Add(":DT_KENTI1", DateTime.Today);
            command.Add(":DT_KENTI2", DateTime.Today.AddDays(1).AddSeconds(-1));

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }

        #endregion
    }
}

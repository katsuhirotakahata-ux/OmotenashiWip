using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;
using System;

namespace Lexus.Omotenashi.L0DbAccess
{
    /// <summary>
    /// ご用命入力補助マスタリポジトリ
    /// </summary>
    public class GoyomeiMasterRepository : BaseRepository, IGoyomeiMasterRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public GoyomeiMasterRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

        /// <summary>
        /// ご用命入力補助マスタを取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>ご用命入力補助マスタリスト</returns>
        public List<GoyomeiMasterDTO> GetGoyomeiMasterList(string cdKaisya, string cdTenpo)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("SELECT CD_GOYOMEI");
            sql.Append("     , MJ_TEXT");
            sql.Append("     , MJ_VALUE");
            sql.Append("  FROM TVWL220M ");
            sql.Append(" WHERE CD_HANBAITEN = :CD_HANBAITEN ");
            sql.Append("   AND CD_KAISYA = :CD_KAISYA ");
            sql.Append("   AND CD_TENPO = :CD_TENPO ");
            sql.Append("   AND MJ_SIYOU = :MJ_SIYOU ");
            sql.Append(" ORDER BY CD_SORT ");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_TENPO", cdTenpo);
            command.Add(":MJ_SIYOU", L0Constant.TVWL220MConst.MJ_SIYOU.Use);

            var dt = new DataTable();
            this.Fill(dt, command);

            var list = new List<GoyomeiMasterDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }

        /// <summary>
        /// ご用命入力補助マスタを取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdGoyomei">ご用命コード</param>
        /// <returns>ご用命入力補助マスタ情報</returns>
        public GoyomeiMasterDTO GetGoyomeiMaster(string cdKaisya, string cdTenpo, string cdGoyomei)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT * ");
                sql.AppendLine("   FROM TVWL220M T1 ");
                sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("    AND T1.CD_GOYOMEI = :CD_GOYOMEI ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);
                command.Add(":CD_GOYOMEI", cdGoyomei.PadRight(3));

                // 実行
                this.Fill(dt, command);
            }

            if (dt.Rows.Count == 0)
            {
                return null;
            }

            var dto = new GoyomeiMasterDTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);
            return dto;
        }


        /// <summary>
        /// ご用命集約_予約時を削除
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <returns></returns>
        public int DeleteTVWL042T(string cdKaisya, string cdTenpo, decimal cdCstmr, decimal cdVcl)
        {
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();

                    sql.AppendLine(" DELETE FROM TVWL042T");
                    sql.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN");
                    sql.AppendLine("  AND CD_KAISYA = :CD_KAISYA");
                    sql.AppendLine("  AND CD_TENPO = :CD_TENPO");
                    sql.AppendLine("  AND CD_VCL = :CD_VCL");
                    sql.AppendLine("  AND CD_CSTMR = :CD_CSTMR");

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_KAISYA", cdKaisya);
                    command.Add(":CD_TENPO", cdTenpo.PadRight(3, ' '));
                    command.Add(":CD_VCL", cdVcl);
                    command.Add(":CD_CSTMR", cdCstmr);

                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL042T Delete Error", ex);
            }
            return ret;
        }

        
        /// <summary>
        /// ご用命集約_受付完了前を削除
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <returns></returns>
        public int DeleteTVWL043T(string cdKaisya, string cdTenpo, decimal cdCstmr, decimal cdVcl)
        {
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();

                    sql.AppendLine(" DELETE FROM TVWL043T");
                    sql.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN");
                    sql.AppendLine("  AND CD_KAISYA = :CD_KAISYA");
                    sql.AppendLine("  AND CD_TENPO = :CD_TENPO");
                    sql.AppendLine("  AND CD_VCL = :CD_VCL");
                    sql.AppendLine("  AND CD_CSTMR = :CD_CSTMR");

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_KAISYA", cdKaisya);
                    command.Add(":CD_TENPO", cdTenpo.PadRight(3, ' '));
                    command.Add(":CD_VCL", cdVcl);
                    command.Add(":CD_CSTMR", cdCstmr);

                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL043T Delete Error", ex);
            }
            return ret;
        }

        /// <summary>
        /// ご用命集約_受付完了後を削除
        /// </summary>
        /// <param name="cdRtuke">来店受付ID</param>
        /// <returns></returns>
        public int DeleteTVWL044T(decimal cdRtuke)
        {
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();

                    sql.AppendLine(" DELETE FROM TVWL044T");
                    sql.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN");
                    sql.AppendLine("   AND CD_RTUKE = :CD_RTUKE");

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_RTUKE", cdRtuke);

                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL044T Delete Error", ex);
            }
            return ret;
        }

        /// <summary>
        /// ご用命情報を、顧客IDかつ車両IDの単位で取得します
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <returns></returns>
        public DataTable GetGoyomeiInfo(string cdKaisya, string cdTenpo, decimal cdCstmr, decimal cdVcl)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine("SELECT t.CD_KAISYA , t.CD_TENPO , t.CD_CSTMR , t.CD_VCL");
                sql.AppendLine("  FROM TVWL021T t ");
                sql.AppendLine(" WHERE t.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("   AND t.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("   AND t.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("   AND t.CD_CSTMR = :CD_CSTMR ");
                sql.AppendLine("   AND t.CD_VCL = :CD_VCL ");
                sql.AppendLine("   GROUP BY t.CD_KAISYA , t.CD_TENPO , t.CD_CSTMR , t.CD_VCL ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo.PadRight(3, ' '));
                command.Add(":CD_CSTMR", cdCstmr);
                command.Add(":CD_VCL", cdVcl);

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// ご用命情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns></returns>
        public DataTable GetGoyomeiInfo(string cdKaisya, string cdTenpo)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine("	SELECT CD_RTUKE	");
                sql.AppendLine("	  ,CD_KAISYA	");
                sql.AppendLine("	  ,CD_TENPO	");
                sql.AppendLine("	  ,CD_CSTMR	");
                sql.AppendLine("	  ,CD_VCL	");
                sql.AppendLine("	FROM TVWL021T	");
                sql.AppendLine("	WHERE CD_HANBAITEN = :CD_HANBAITEN	");
                sql.AppendLine("	 AND CD_KAISYA = :CD_KAISYA	");
                sql.AppendLine("	 AND CD_TENPO = :CD_TENPO	");
                sql.AppendLine("	GROUP BY CD_RTUKE, CD_KAISYA, CD_TENPO, CD_CSTMR, CD_VCL	");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo.PadRight(3, ' '));

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// ご用命集約情報を作成(予約時)
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <returns></returns>
        public int InsertTVWL042T(string cdKaisya, string cdTenpo, decimal cdCstmr, decimal cdVcl)
        {
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();

                    sql.AppendLine("  INSERT INTO TVWL042T      ");
                    sql.AppendLine("    (CD_HANBAITEN,CD_KAISYA, CD_TENPO, CD_VCL, CD_CSTMR, DT_YOYAKU, TM_YOTEI, MJ_SNTAGYME,      ");
                    sql.AppendLine("    DT_SAKUSEI, DT_KOSIN, CD_SKSISYA, CD_KSNSYA, CD_SKSIKINO, CD_KSNKINO)      ");
                    sql.AppendLine("  SELECT T.CD_HANBAITEN      ");
                    sql.AppendLine("    ,T.CD_KAISYA      ");
                    sql.AppendLine("    ,T.CD_TENPO      ");
                    sql.AppendLine("    ,T.CD_VCL      ");
                    sql.AppendLine("    ,T.CD_CSTMR      ");
                    sql.AppendLine("    ,T.DT_YOYAKU      ");
                    sql.AppendLine("    ,T.TM_YOTEI      ");
                    sql.AppendLine("    ,LISTAGG(REPLACE(T.MJ_VALUE, ',', '&#44;'), ',') WITHIN      ");
                    sql.AppendLine("  GROUP (ORDER BY NVL(T.KB_GOYOMEI, '9'), CASE WHEN NVL(T.CD_GOYOMEI, '0  ') =      ");
                    sql.AppendLine("      '0  ' THEN '999' ELSE T.CD_GOYOMEI END , T.CD_GYMELIST) MJ_SNTAGYME ,      ");
                    sql.AppendLine("    SYSDATE AS DT_SAKUSEI   ");
                    sql.AppendLine("  , SYSDATE AS DT_KOSIN   ");
                    sql.AppendLine("  , :CD_SKSISYA AS CD_SKSISYA   ");
                    sql.AppendLine("  , :CD_KSNSYA AS CD_KSNSYA   ");
                    sql.AppendLine("  , :CD_SKSIKINO AS CD_SKSIKINO   ");
                    sql.AppendLine("  , :CD_KSNKINO AS CD_KSNKINO      ");
                    sql.AppendLine("  FROM TVWL021T T      ");
                    sql.AppendLine("  WHERE T.CD_HANBAITEN = :CD_HANBAITEN      ");
                    sql.AppendLine("  AND T.CD_YOYAKU IS NOT NULL      ");
                    sql.AppendLine("  AND T.CD_RTUKE IS NULL -- 受付完了していないもの      ");
                    sql.AppendLine("  AND T.CD_STATUS = '00'      ");
                    sql.AppendLine("  AND T.CD_YOYAKU > 0      ");
                    sql.AppendLine("  AND T.KB_DELRESERVE = :KB_DELRESERVE      ");
                    // おもてなし-1219 不具合修正 2019/12/04 sh.ka START
                    sql.AppendLine("  AND T.DT_YOYAKU IS NOT NULL      ");
                    sql.AppendLine("  AND T.TM_YOTEI IS NOT NULL      ");
                    // おもてなし-1219 不具合修正 2019/12/04 sh.ka END
                    sql.AppendLine("  AND T.CD_KAISYA = :CD_KAISYA      ");
                    sql.AppendLine("  AND T.CD_TENPO = :CD_TENPO      ");
                    sql.AppendLine("  AND T.CD_CSTMR = :CD_CSTMR      ");
                    sql.AppendLine("  AND T.CD_VCL = :CD_VCL      ");
                    sql.AppendLine("  GROUP BY T.CD_HANBAITEN      ");
                    sql.AppendLine("    ,T.CD_KAISYA , T.CD_TENPO , T.CD_VCL, T.CD_CSTMR , T.DT_YOYAKU , T.TM_YOTEI      ");

                    command.CommandText = sql.ToString();
                    // パラメータ構築
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_KAISYA", cdKaisya);
                    command.Add(":CD_TENPO", cdTenpo.PadRight(3, ' '));
                    command.Add(":CD_CSTMR", cdCstmr);
                    command.Add(":CD_VCL", cdVcl);
                    command.Add(":KB_DELRESERVE", L0Constant.TVWL021TConst.KB_DELRESERVE.Alive);

                    if (this.UserId != "unknown")
                    {
                        command.Add(":CD_SKSISYA", this.UserId);
                        command.Add(":CD_KSNSYA", this.UserId);
                    }
                    else 
                    {
                        command.Add(":CD_SKSISYA", DBNull.Value);
                        command.Add(":CD_KSNSYA", DBNull.Value);
                    }

                    command.Add(":CD_SKSIKINO", "OC9L00245");
                    command.Add(":CD_KSNKINO", "OC9L00245");

                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL042T Insert Error", ex);
            }
            return ret;
        }

        /// <summary>
        /// ご用命集約情報を作成(受付完了前)
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <returns></returns>
        public int InsertTVWL043T(string cdKaisya, string cdTenpo, decimal cdCstmr, decimal cdVcl)
        {
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();

                    sql.AppendLine(" INSERT INTO TVWL043T   ");
                    sql.AppendLine("   (CD_HANBAITEN,CD_KAISYA, CD_TENPO, CD_VCL, CD_CSTMR, DD_SAKUSEI, MJ_SNTAGYME, DT_SAKUSEI,   ");
                    sql.AppendLine("   DT_KOSIN, CD_SKSISYA, CD_KSNSYA, CD_SKSIKINO, CD_KSNKINO)   ");
                    sql.AppendLine(" SELECT T.CD_HANBAITEN   ");
                    sql.AppendLine("   ,T.CD_KAISYA   ");
                    sql.AppendLine("   ,T.CD_TENPO   ");
                    sql.AppendLine("   ,T.CD_VCL   ");
                    sql.AppendLine("   ,T.CD_CSTMR   ");
                    sql.AppendLine("   ,TRUNC(T.DT_SAKUSEI) DD_SAKUSEI   ");
                    sql.AppendLine("   ,LISTAGG(REPLACE(T.MJ_VALUE, ',', '&#44;'), ',') WITHIN   ");
                    sql.AppendLine(" GROUP (ORDER BY NVL(T.KB_GOYOMEI, '9'), CASE WHEN NVL(T.CD_GOYOMEI, '0  ') =   ");
                    sql.AppendLine("     '0  ' THEN '999' ELSE T.CD_GOYOMEI END , T.CD_GYMELIST) MJ_SNTAGYME, SYSDATE   ");
                    sql.AppendLine("   AS DT_SAKUSEI , SYSDATE AS DT_KOSIN  ");
                    sql.AppendLine(" , :CD_SKSISYA AS CD_SKSISYA  ");
                    sql.AppendLine(" , :CD_KSNSYA AS CD_KSNSYA  ");
                    sql.AppendLine(" , :CD_SKSIKINO AS CD_SKSIKINO  ");
                    sql.AppendLine(" , :CD_KSNKINO AS CD_KSNKINO   ");
                    sql.AppendLine(" FROM TVWL021T T   ");
                    sql.AppendLine(" WHERE T.CD_HANBAITEN = :CD_HANBAITEN   ");
                    sql.AppendLine(" AND T.CD_STATUS = '00'   ");
                    sql.AppendLine(" AND T.DT_SAKUSEI >= TRUNC(SYSDATE - 90)   ");
                    sql.AppendLine(" AND T.CD_YOYAKU IS NULL   ");
                    sql.AppendLine(" AND T.CD_RTUKE IS NULL -- 受付完了していないもの   ");
                    sql.AppendLine(" AND T.CD_KAISYA = :CD_KAISYA   ");
                    sql.AppendLine(" AND T.CD_TENPO = :CD_TENPO   ");
                    sql.AppendLine(" AND T.CD_CSTMR = :CD_CSTMR   ");
                    sql.AppendLine(" AND T.CD_VCL = :CD_VCL   ");
                    sql.AppendLine(" GROUP BY T.CD_HANBAITEN   ");
                    sql.AppendLine("   ,T.CD_KAISYA , T.CD_TENPO , T.CD_CSTMR , T.CD_VCL , TRUNC(T.DT_SAKUSEI)   ");

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_KAISYA", cdKaisya);
                    command.Add(":CD_TENPO", cdTenpo.PadRight(3, ' '));
                    command.Add(":CD_CSTMR", cdCstmr);
                    command.Add(":CD_VCL", cdVcl);

                    if (this.UserId != "unknown")
                    {
                        command.Add(":CD_SKSISYA", this.UserId);
                        command.Add(":CD_KSNSYA", this.UserId);
                    }
                    else
                    {
                        command.Add(":CD_SKSISYA", DBNull.Value);
                        command.Add(":CD_KSNSYA", DBNull.Value);
                    }

                    command.Add(":CD_SKSIKINO", "OC9L00245");
                    command.Add(":CD_KSNKINO", "OC9L00245");

                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL043T Insert Error", ex);
            }
            return ret;
        }

        /// <summary>
        /// ご用命集約情報を作成(受付完了後)
        /// </summary>
        /// <param name="cdRtuke">来店受付ID</param>
        /// <returns></returns>
        public int InsertTVWL044T(decimal cdRtuke)
        {
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();

                    sql.AppendLine("  INSERT INTO TVWL044T  ");
                    sql.AppendLine("    (CD_HANBAITEN,CD_RTUKE, MJ_SNTAGYME, DT_SAKUSEI, DT_KOSIN, CD_SKSISYA, CD_KSNSYA,  ");
                    sql.AppendLine("    CD_SKSIKINO, CD_KSNKINO)  ");
                    sql.AppendLine("  SELECT T.CD_HANBAITEN   ");
                    sql.AppendLine("  , T.CD_RTUKE  ");
                    sql.AppendLine("    ,LISTAGG(REPLACE(T.MJ_VALUE, ',', '&#44;'), ',') WITHIN  ");
                    sql.AppendLine("  GROUP (order by NVL(T.KB_GOYOMEI, '9'), CASE WHEN NVL(T.CD_GOYOMEI, '0  ') =  ");
                    sql.AppendLine("      '0  ' THEN '999' ELSE T.CD_GOYOMEI END , T.CD_GYMELIST) MJ_SNTAGYME  ");
                    sql.AppendLine("  , SYSDATE AS DT_SAKUSEI   ");
                    sql.AppendLine("  , SYSDATE AS DT_KOSIN   ");
                    sql.AppendLine("  , :CD_SKSISYA AS CD_SKSISYA   ");
                    sql.AppendLine("  , :CD_KSNSYA AS CD_KSNSYA   ");
                    sql.AppendLine("  , :CD_SKSIKINO AS CD_SKSIKINO   ");
                    sql.AppendLine("  , :CD_KSNKINO AS CD_KSNKINO   ");
                    sql.AppendLine("  FROM TVWL021T T  ");
                    sql.AppendLine("  WHERE T.CD_HANBAITEN = :CD_HANBAITEN  ");
                    sql.AppendLine("  AND T.DT_SAKUSEI >= TRUNC(SYSDATE - 90)  ");
                    sql.AppendLine("  AND T.CD_RTUKE IS NOT NULL  ");
                    sql.AppendLine("  AND T.CD_RTUKE = :CD_RTUKE  ");
                    sql.AppendLine("  GROUP BY T.CD_HANBAITEN  ");
                    sql.AppendLine("    ,T.CD_RTUKE  ");

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_RTUKE", cdRtuke);

                    if (this.UserId != "unknown")
                    {
                        command.Add(":CD_SKSISYA", this.UserId);
                        command.Add(":CD_KSNSYA", this.UserId);
                    }
                    else
                    {
                        command.Add(":CD_SKSISYA", DBNull.Value);
                        command.Add(":CD_KSNSYA", DBNull.Value);
                    }

                    command.Add(":CD_SKSIKINO", "OC9L00245");
                    command.Add(":CD_KSNKINO", "OC9L00245");

                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL044T Insert Error", ex);
            }
            return ret;
        }

        /// <summary>
        /// 来店予定リストDBから車両ID、顧客IDの取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdCstmr">予約ID</param>
        /// <returns></returns>
        public DataTable GetGokyakuInfo(string cdKaisya, string cdTenpo, decimal cdYoyaku)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine("SELECT *");
                sql.AppendLine("  FROM TVWL101T t ");
                sql.AppendLine(" WHERE t.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("   AND t.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("   AND t.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("   AND t.CD_YOYAKU = :CD_YOYAKU ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo.PadRight(3, ' '));
                command.Add(":CD_YOYAKU", cdYoyaku);

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// 来店通知DBから車両ID、顧客IDの取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdCstmr">予約ID</param>
        /// <returns></returns>
        public DataTable GetGokyakuInfo(decimal cdRtt)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine("SELECT *");
                sql.AppendLine("  FROM TVWL225T t ");
                sql.AppendLine(" WHERE t.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("   AND t.CD_RTT = :CD_RTT ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_RTT", cdRtt);

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }
    }

}

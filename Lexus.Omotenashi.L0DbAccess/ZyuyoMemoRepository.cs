using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;

namespace Lexus.Omotenashi.L0DbAccess
{
    public class ZyuyoMemoRepository : BaseRepository, IZyuyoMemoRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public ZyuyoMemoRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        /// <summary>
        /// 顧客車両情報を取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdCstmr">おもてなし顧客ID</param>
        /// <returns>顧客車両情報</returns>
        public CustomerCarDTO GetCustomerInfo(string cdKaisya, decimal cdCstmr)
        {
            Log.Trace(string.Format("★3：GetCustomerInfo SQL Begin ****************"));
            var list = new List<CustomerCarDTO>();
            using (DbCommand command = this.Connection.CreateCommand())
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT T0.CD_DCSTMR");
                sql.AppendLine("     , T1.CD_NORIKUSI");
                sql.AppendLine("     , T1.CD_NOGYOTAI");
                sql.AppendLine("     , T1.NO_NOSEIRI");
                sql.AppendLine("     , T1.KB_NOSYASYU");
                sql.AppendLine("  FROM TVWL010T T0");
                sql.AppendLine("  LEFT JOIN TVWL011T T1");
                sql.AppendLine("  ON  T0.CD_HANBAITEN = T1.CD_HANBAITEN");
                sql.AppendLine("  AND T0.CD_CSTMR = T1.CD_CSTMR");
                sql.AppendLine(" WHERE T0.CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("   AND T0.CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("   AND T0.CD_CSTMR = :CD_CSTMR");
                command.CommandText = sql.ToString();
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_CSTMR", cdCstmr);
                var dt = new DataTable();
                this.Fill(dt, command);
                if (dt.Rows.Count > 0)
                {
                    CommonUtil.SetDTOListValueFromDataTable(list, dt);
                }
            }
            if (list.Count == 0 || list == null)
            {
                Log.Trace(string.Format("★3：GetCustomerInfo SQL fail ****************"));
                return null;
            }
            Log.Trace(string.Format("★3：GetCustomerInfo SQL success ****************"));
            return list[0];
        }

        /// <summary>
        /// 顧客車両情報を取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdCstmr">おもてなし顧客ID</param>
        /// <returns>顧客車両情報</returns>
        public List<CustomerCarDTO> GetCustomerInfo(string cdKaisya, List<decimal?> cdCstmr)
        {
            var list = new List<CustomerCarDTO>();
            using (DbCommand command = this.Connection.CreateCommand())
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT T0.CD_DCSTMR");
                sql.AppendLine("     , T0.CD_CSTMR");
                sql.AppendLine("     , T1.CD_NORIKUSI");
                sql.AppendLine("     , T1.CD_NOGYOTAI");
                sql.AppendLine("     , T1.NO_NOSEIRI");
                sql.AppendLine("     , T1.KB_NOSYASYU");
                sql.AppendLine("  FROM TVWL010T T0");
                sql.AppendLine("  LEFT JOIN TVWL011T T1");
                sql.AppendLine("  ON  T0.CD_HANBAITEN = T1.CD_HANBAITEN");
                sql.AppendLine("  AND T0.CD_CSTMR = T1.CD_CSTMR");
                sql.AppendLine(" WHERE T0.CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("   AND T0.CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("   AND T0.CD_CSTMR  IN (");
                for (int i = 0; i < cdCstmr.Count; i++)
                {
                    sql.Append(cdCstmr[i].ToString());
                    if (i < cdCstmr.Count - 1)
                    {
                        sql.Append(", ");
                    }
                }
                sql.AppendLine("   ) ");
                command.CommandText = sql.ToString();
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                var dt = new DataTable();
                this.Fill(dt, command);
                if (dt.Rows.Count > 0)
                {
                    CommonUtil.SetDTOListValueFromDataTable(list, dt);
                }
            }
            if (list.Count == 0 || list == null)
            {
                return null;
            }
            return list;
        }

        /// <summary>
        /// 重要メモ情報取得SQLを生成
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdDcstmr">基幹顧客ID</param>
        /// <returns>重要メモ情報取得SQL</returns>
        public string GetZyuyoMemoList(string cdKaisya, string cdDcstmr)
        {
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT CD_ZYUYOMEM");
            sql.AppendLine("     , MJ_ZYUYOMEM");
            sql.AppendLine("     , DD_JYMTKYMD");
            sql.AppendLine("  FROM TBTEC00G");
            sql.AppendLine(" WHERE CD_KAISYA = :CD_KAISYA");
            sql.AppendLine("   AND CD_OKYAKU = :CD_OKYAKU");
            sql.AppendLine("   ORDER BY DT_KOSIN DESC");

            // SQLパラメータ置換
            sql.Replace(":CD_KAISYA", $"'{cdKaisya}'");
            sql.Replace(":CD_OKYAKU", $"'{cdDcstmr}'");

            return sql.ToString();
        }

        /// <summary>
        /// 重要メモ情報取得SQLを生成
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdNorikusi">登録ＮＯ陸支コード</param>
        /// <param name="cdNogyotai">登録ＮＯ業態コード</param>
        /// <param name="kbNosyasyu">登録ＮＯ車種区分</param>
        /// <param name="noNoseiri">登録ＮＯ整理番号</param>
        /// <returns>重要メモ情報取得SQL</returns>
        public string GetZyuyoMemoListByNo(string cdKaisya, string cdNorikusi, string cdNogyotai, string kbNosyasyu, string noNoseiri)
        {
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT CD_ZYUYOMEM");
            sql.AppendLine("     , MJ_ZYUYOMEM");
            sql.AppendLine("     , DD_JYMTKYMD");
            sql.AppendLine("  FROM TBTLC41G");
            sql.AppendLine(" WHERE CD_KAISYA = :CD_KAISYA");
            sql.AppendLine("   AND CD_NORIKUSI = :CD_NORIKUSI");
            sql.AppendLine("   AND KB_NOSYASYU = :KB_NOSYASYU");
            sql.AppendLine("   AND CD_NOGYOTAI = :CD_NOGYOTAI");
            sql.AppendLine("   AND NO_NOSEIRI = :NO_NOSEIRI");
            sql.AppendLine("   ORDER BY DT_KOSIN DESC");

            // SQLパラメータ置換
            sql.Replace(":CD_KAISYA", $"'{cdKaisya}'");
            sql.Replace(":CD_NORIKUSI", $"'{cdNorikusi}'");
            sql.Replace(":KB_NOSYASYU", $"'{kbNosyasyu}'");
            sql.Replace(":CD_NOGYOTAI", $"'{cdNogyotai}'");
            sql.Replace(":NO_NOSEIRI", $"'{noNoseiri}'");

            return sql.ToString();
        }


        /// <summary>
        /// 重要メモ情報を腹持ちテーブル(TBTEC00G)からローカルDB直接取得する。          <br />
        /// ふりわけくんAPIを経由しないため、事前に腹持ち更新済みであることを前提とする。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdDcstmr">基幹顧客ID</param>
        /// <returns>重要メモ情報</returns>
        public List<ZyuyoMemoDTO> GetZyuyoMemoListLocal(string cdKaisya, string cdDcstmr)
        {
            var list = new List<ZyuyoMemoDTO>();
            var dt = new DataTable();
            using (DbCommand command = this.Connection.CreateCommand())
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT CD_ZYUYOMEM");
                sql.AppendLine("     , MJ_ZYUYOMEM");
                sql.AppendLine("     , DD_JYMTKYMD");
                sql.AppendLine("  FROM TBTEC00G");
                sql.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("   AND CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("   AND CD_OKYAKU = :CD_OKYAKU");
                sql.AppendLine("   ORDER BY DT_KOSIN DESC");
                command.CommandText = sql.ToString();
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_OKYAKU", cdDcstmr);

                this.Fill(dt, command);
            }
            if (dt.Rows.Count > 0)
            {
                CommonUtil.SetDTOListValueFromDataTable(list, dt);
            }
            return list;
        }

        /// <summary>
        /// 重要メモ情報を登録ＮＯのみ客重要メモテーブル(TBTLC41G)からローカルDB直接取得する。          <br />
        /// ふりわけくんAPIを経由しないため、事前に腹持ち更新済みであることを前提とする。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdNorikusi">登録ＮＯ陸支コード</param>
        /// <param name="cdNogyotai">登録ＮＯ業態コード</param>
        /// <param name="kbNosyasyu">登録ＮＯ車種区分</param>
        /// <param name="noNoseiri">登録ＮＯ整理番号</param>
        /// <returns>重要メモ情報</returns>
        public List<ZyuyoMemoDTO> GetZyuyoMemoListByNoLocal(string cdKaisya, string cdNorikusi, string cdNogyotai, string kbNosyasyu, string noNoseiri)
        {
            var list = new List<ZyuyoMemoDTO>();
            var dt = new DataTable();
            using (DbCommand command = this.Connection.CreateCommand())
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT CD_ZYUYOMEM");
                sql.AppendLine("     , MJ_ZYUYOMEM");
                sql.AppendLine("     , DD_JYMTKYMD");
                sql.AppendLine("  FROM TBTLC41G");
                sql.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("   AND CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("   AND CD_NORIKUSI = :CD_NORIKUSI");
                sql.AppendLine("   AND KB_NOSYASYU = :KB_NOSYASYU");
                sql.AppendLine("   AND CD_NOGYOTAI = :CD_NOGYOTAI");
                sql.AppendLine("   AND NO_NOSEIRI = :NO_NOSEIRI");
                sql.AppendLine("   ORDER BY DT_KOSIN DESC");
                command.CommandText = sql.ToString();
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_NORIKUSI", cdNorikusi);
                command.Add(":KB_NOSYASYU", kbNosyasyu);
                command.Add(":CD_NOGYOTAI", cdNogyotai);
                command.Add(":NO_NOSEIRI", noNoseiri);

                this.Fill(dt, command);
            }
            if (dt.Rows.Count > 0)
            {
                CommonUtil.SetDTOListValueFromDataTable(list, dt);
            }
            return list;
        }

        /// <summary>
        /// 最新の重要メモ情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdDcstmr">基幹顧客ID</param>
        /// <returns>顧客車両情報</returns>
        public List<ZyuyoMemoDTO> GetZyuyoMemoNew(string cdKaisya, List<string> cdDcstmr)
        {
            var list = new List<ZyuyoMemoDTO>();
            var dt = new DataTable();
            using (DbCommand command = this.Connection.CreateCommand())
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT CD_ZYUYOMEM");
                sql.AppendLine("     , MJ_ZYUYOMEM");
                sql.AppendLine("     , DD_JYMTKYMD");
                sql.AppendLine("     , CD_OKYAKU");
                sql.AppendLine("  FROM ( ");
                sql.AppendLine("SELECT CD_ZYUYOMEM");
                sql.AppendLine("     , MJ_ZYUYOMEM");
                sql.AppendLine("     , DD_JYMTKYMD");
                sql.AppendLine("     , CD_OKYAKU");
                sql.AppendLine("     , ROW_NUMBER() OVER (PARTITION BY CD_OKYAKU ORDER BY DT_KOSIN DESC) AS rn");
                sql.AppendLine("  FROM TBTEC00G");
                sql.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("   AND CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("   AND CD_OKYAKU  IN ( ");
                for (int i = 0; i < cdDcstmr.Count; i++)
                {
                    sql.AppendLine("'" + cdDcstmr[i] + "'");
                    if (i < cdDcstmr.Count - 1)
                    {
                        sql.Append(", ");
                    }
                }
                sql.AppendLine(" )  )  t");
                sql.AppendLine(" WHERE rn = 1");
                command.CommandText = sql.ToString();
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                this.Fill(dt, command);
            }
            if (dt.Rows.Count > 0)
            {
                CommonUtil.SetDTOListValueFromDataTable(list, dt);
            }
            return list;
        }


        /// <summary>
        /// 最新の重要メモ情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="customerCars">顧客車両情報</param>
        /// <returns>最新の重要メモ情報</returns>
        public List<ZyuyoMemoDTO> GetZyuyoMemoNewByNo(string cdKaisya, List<CustomerCarDTO> customerCars)
        {
            var dt = new DataTable();
            var list = new List<ZyuyoMemoDTO>();
            using (DbCommand command = this.Connection.CreateCommand())
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT CD_ZYUYOMEM");
                sql.AppendLine("     , MJ_ZYUYOMEM");
                sql.AppendLine("     , DD_JYMTKYMD");
                sql.AppendLine("     , CD_NORIKUSI");
                sql.AppendLine("     , KB_NOSYASYU");
                sql.AppendLine("     , CD_NOGYOTAI");
                sql.AppendLine("     , NO_NOSEIRI");
                sql.AppendLine("  FROM ( ");
                sql.AppendLine("SELECT CD_ZYUYOMEM");
                sql.AppendLine("     , MJ_ZYUYOMEM");
                sql.AppendLine("     , DD_JYMTKYMD");
                sql.AppendLine("     , CD_NORIKUSI");
                sql.AppendLine("     , KB_NOSYASYU");
                sql.AppendLine("     , CD_NOGYOTAI");
                sql.AppendLine("     , NO_NOSEIRI");
                sql.AppendLine("     , ROW_NUMBER() OVER (PARTITION BY CD_NORIKUSI, KB_NOSYASYU, CD_NOGYOTAI, NO_NOSEIRI ORDER BY DT_KOSIN DESC) AS rn");
                sql.AppendLine("  FROM TBTLC41G");
                sql.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("   AND CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("AND  (CD_NORIKUSI, KB_NOSYASYU, CD_NOGYOTAI, NO_NOSEIRI) IN ( ");
                for (int i = 0; i < customerCars.Count; i++)
                {
                    var car = customerCars[i];
                    sql.Append($"('{car.CdNoRikusi}', '{car.KbNoSyasyu}', '{car.CdNoGyotai.Trim()}', '{car.NoNoSeiri}')");
                    if (i < customerCars.Count - 1)
                    {
                        sql.Append(", ");
                    }
                }
                sql.AppendLine("  )  ) t ");
                sql.AppendLine("  WHERE rn = 1 ");
                command.CommandText = sql.ToString();
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);

                this.Fill(dt, command);
            }
            if (dt.Rows.Count > 0)
            {
                CommonUtil.SetDTOListValueFromDataTable(list, dt);
            }
            return list;
        }
        /// <summary>
        /// ltc判断
        /// </summary>
        /// <param name="cdDcstmr">顧客ID</param>
        /// <returns>一致したデータの数</returns>
        public int CheckLTC(string cdKaisya, string cdDcstmr, string[] ltcValues)
        {
            int count = -1;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT COUNT(*)");
                sql.AppendLine("  FROM  (");
                sql.AppendLine("SELECT MJ_ZYUYOMEM ");
                sql.AppendLine("  FROM TBTEC00G");
                sql.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("   AND CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("   AND CD_OKYAKU = :CD_OKYAKU   ");
                sql.AppendLine("   ORDER BY DT_KOSIN DESC");
                sql.AppendLine("   FETCH FIRST 1 ROWS ONLY");
                sql.AppendLine("   )");
                sql.AppendLine("   WHERE  ");
                for (int i = 0; i < ltcValues.Length; i++)
                {
                    if (i == 0)
                    {
                        sql.AppendLine("( INSTR(TO_SINGLE_BYTE(UPPER(MJ_ZYUYOMEM)),'" + ltcValues[i] + "') >0 ");
                    }
                    else
                    {
                        sql.AppendLine("OR INSTR(TO_SINGLE_BYTE(UPPER(MJ_ZYUYOMEM)),'" + ltcValues[i] + "') >0 ");
                    }
                    if (i == ltcValues.Length - 1)
                    {
                        sql.AppendLine(")");
                    }
                }

                command.CommandText = sql.ToString();
                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_OKYAKU", cdDcstmr);

                // 実行
                count = Convert.ToInt32(this.ExecuteScalar(command));
            }
            return count;
        }

        /// <summary>
        /// ltc判断
        /// </summary>
        /// <param name="cdNorikusi">登録ＮＯ陸支コード</param>
        /// <param name="cdNogyotai">登録ＮＯ業態コード</param>
        /// <param name="kbNosyasyu">登録ＮＯ車種区分</param>
        /// <param name="noNoseiri">登録ＮＯ整理番号</param>
        /// <returns>一致したデータの数</returns>
        public int CheckLTC(string cdKaisya, string cdNorikusi, string cdNogyotai, string kbNosyasyu, string noNoseiri, string[] ltcValues)
        {
            int count = -1;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT COUNT(*)");
                sql.AppendLine("  FROM  (");
                sql.AppendLine("SELECT MJ_ZYUYOMEM  ");
                sql.AppendLine("  FROM TBTLC41G");
                sql.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("   AND CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("   AND CD_NORIKUSI = :CD_NORIKUSI");
                sql.AppendLine("   AND KB_NOSYASYU = :KB_NOSYASYU");
                sql.AppendLine("   AND CD_NOGYOTAI = :CD_NOGYOTAI");
                sql.AppendLine("   AND NO_NOSEIRI = :NO_NOSEIRI  ");
                sql.AppendLine("   ORDER BY DT_KOSIN DESC");
                sql.AppendLine("   FETCH FIRST 1 ROWS ONLY");
                sql.AppendLine("   )");
                sql.AppendLine("   WHERE  ");
                for (int i = 0; i < ltcValues.Length; i++)
                {
                    if (i == 0)
                    {
                        sql.AppendLine("( INSTR(TO_SINGLE_BYTE(UPPER(MJ_ZYUYOMEM)),'" + ltcValues[i] + "') >0 ");
                    }
                    else
                    {
                        sql.AppendLine("OR INSTR(TO_SINGLE_BYTE(UPPER(MJ_ZYUYOMEM)),'" + ltcValues[i] + "') >0 ");
                    }
                    if (i == ltcValues.Length - 1)
                    {
                        sql.AppendLine(")");
                    }
                }

                command.CommandText = sql.ToString();
                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_NORIKUSI", cdNorikusi);
                command.Add(":KB_NOSYASYU", kbNosyasyu);
                command.Add(":CD_NOGYOTAI", cdNogyotai);
                command.Add(":NO_NOSEIRI", noNoseiri);

                // 実行
                count = Convert.ToInt32(this.ExecuteScalar(command));
            }
            return count;
        }

        /// <summary>
        /// 文字列含むかどうかを判断
        /// </summary>
        /// <param name="cdNorikusi">登録ＮＯ陸支コード</param>
        /// <param name="cdNogyotai">登録ＮＯ業態コード</param>
        /// <param name="kbNosyasyu">登録ＮＯ車種区分</param>
        /// <param name="noNoseiri">登録ＮＯ整理番号</param>
        /// <returns>一致したデータの数</returns>
        public int SearchZyuyo(string cdKaisya, string cdNorikusi, string cdNogyotai, string kbNosyasyu, string noNoseiri, string searchText)
        {
            int count = -1;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT COUNT(*)");
                sql.AppendLine("  FROM  (");
                sql.AppendLine("SELECT MJ_ZYUYOMEM  ");
                sql.AppendLine("  FROM TBTLC41G");
                sql.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("   AND CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("   AND CD_NORIKUSI = :CD_NORIKUSI");
                sql.AppendLine("   AND KB_NOSYASYU = :KB_NOSYASYU");
                sql.AppendLine("   AND CD_NOGYOTAI = :CD_NOGYOTAI");
                sql.AppendLine("   AND NO_NOSEIRI = :NO_NOSEIRI  ");
                sql.AppendLine("   ORDER BY DT_KOSIN DESC");
                sql.AppendLine("   FETCH FIRST 1 ROWS ONLY");
                sql.AppendLine("   )");
                sql.AppendLine("WHERE   INSTR(TO_SINGLE_BYTE(UPPER(MJ_ZYUYOMEM)),(TO_SINGLE_BYTE(UPPER('" + searchText + "')))) >0 ");
                command.CommandText = sql.ToString();
                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_NORIKUSI", cdNorikusi);
                command.Add(":KB_NOSYASYU", kbNosyasyu);
                command.Add(":CD_NOGYOTAI", cdNogyotai);
                command.Add(":NO_NOSEIRI", noNoseiri);

                // 実行
                count = Convert.ToInt32(this.ExecuteScalar(command));
            }
            return count;
        }

        /// <summary>
        /// 文字列含むかどうかを判断
        /// </summary>
        /// <param name="cdDcstmr">顧客ID</param>
        /// <returns>一致したデータの数</returns>
        public int SearchZyuyo(string cdKaisya, string cdDcstmr, string searchText)
        {
            int count = -1;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT COUNT(*)");
                sql.AppendLine("  FROM  (");
                sql.AppendLine("SELECT MJ_ZYUYOMEM ");
                sql.AppendLine("  FROM TBTEC00G");
                sql.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("   AND CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("   AND CD_OKYAKU = :CD_OKYAKU");
                sql.AppendLine("   ORDER BY DT_KOSIN DESC");
                sql.AppendLine("   FETCH FIRST 1 ROWS ONLY");
                sql.AppendLine("   )");
                sql.AppendLine("WHERE   INSTR(TO_SINGLE_BYTE(UPPER(MJ_ZYUYOMEM)),(TO_SINGLE_BYTE(UPPER('" + searchText + "')))) >0 ");
                command.CommandText = sql.ToString();
                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_OKYAKU", cdDcstmr);

                // 実行
                count = Convert.ToInt32(this.ExecuteScalar(command));
            }
            return count;
        }


        /// <summary>
        /// 最新の重要メモ情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdDcstmr">基幹顧客ID</param>
        /// <returns>顧客車両情報</returns>
        public ZyuyoMemoDTO GetZyuyoMemoNew(string cdKaisya, string cdDcstmr)
        {
            var dt = new DataTable();
            var zyuyoMemoDTO = new ZyuyoMemoDTO();
            using (DbCommand command = this.Connection.CreateCommand())
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT CD_ZYUYOMEM");
                sql.AppendLine("     , MJ_ZYUYOMEM");
                sql.AppendLine("     , DD_JYMTKYMD");
                sql.AppendLine("  FROM TBTEC00G");
                sql.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("   AND CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("   AND CD_OKYAKU = :CD_OKYAKU");
                sql.AppendLine("   ORDER BY DT_KOSIN DESC");
                sql.AppendLine("   FETCH FIRST 1 ROWS ONLY");
                command.CommandText = sql.ToString();
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_OKYAKU", cdDcstmr);

                this.Fill(dt, command);
            }
            CommonUtil.SetDTOValueFromDataTable(zyuyoMemoDTO, dt);
            return zyuyoMemoDTO;
        }

        /// <summary>
        /// 最新の重要メモ情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdNorikusi">登録ＮＯ陸支コード</param>
        /// <param name="cdNogyotai">登録ＮＯ業態コード</param>
        /// <param name="kbNosyasyu">登録ＮＯ車種区分</param>
        /// <param name="noNoseiri">登録ＮＯ整理番号</param>
        /// <returns>顧客車両情報</returns>
        public ZyuyoMemoDTO GetZyuyoMemoNewByNo(string cdKaisya, string cdNorikusi, string cdNogyotai, string kbNosyasyu, string noNoseiri)
        {
            var dt = new DataTable();
            var zyuyoMemoDTO = new ZyuyoMemoDTO();
            using (DbCommand command = this.Connection.CreateCommand())
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT CD_ZYUYOMEM");
                sql.AppendLine("     , MJ_ZYUYOMEM");
                sql.AppendLine("     , DD_JYMTKYMD");
                sql.AppendLine("  FROM TBTLC41G");
                sql.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("   AND CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("   AND CD_NORIKUSI = :CD_NORIKUSI");
                sql.AppendLine("   AND KB_NOSYASYU = :KB_NOSYASYU");
                sql.AppendLine("   AND CD_NOGYOTAI = :CD_NOGYOTAI");
                sql.AppendLine("   AND NO_NOSEIRI = :NO_NOSEIRI");
                sql.AppendLine("   ORDER BY DT_KOSIN DESC");
                sql.AppendLine("   FETCH FIRST 1 ROWS ONLY");
                command.CommandText = sql.ToString();
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_NORIKUSI", cdNorikusi);
                command.Add(":KB_NOSYASYU", kbNosyasyu);
                command.Add(":CD_NOGYOTAI", cdNogyotai);
                command.Add(":NO_NOSEIRI", noNoseiri);

                this.Fill(dt, command);
            }
            CommonUtil.SetDTOValueFromDataTable(zyuyoMemoDTO, dt);
            return zyuyoMemoDTO;
        }

        /// <summary>
		/// ai21レプリカDB更新日時取得用SQLを生成する。          <br />
        /// データ取得先：ai21レプリカDB_「C##GGADMIN.TBLAGMON」
		/// </summary>
        /// <returns>ai21レプリカDB更新日時取得用SQL</returns>
        public string CreateSqlForGetMjDtTarget()
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("SELECT MJ_DTTARGET ");
            sql.Append("  FROM C##GGADMIN.TBLAGMON ");
            sql.Append(" WHERE CD_ID = ");
            sql.Append("               ( ");
            sql.Append("                 SELECT MAX(CD_ID) ");
            sql.Append("                 FROM C##GGADMIN.TBLAGMON ");
            sql.Append("               ) ");

            return sql.ToString();
        }

        /// <summary>
        /// テーブルデータ抽出SQLを生成する。        <br />
        /// データ取得先：ai21レプリカDBの各テーブル
        /// </summary>
        /// <param name="tableId">テーブルID</param>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdDcstmr">基幹顧客ID</param>
        /// <param name="CdNoRikusi">登録ＮＯ陸支コード</param>
        /// <param name="KbNoSyasyu">登録ＮＯ車種区分</param>
        /// <param name="CdNoGyotai">登録ＮＯ業態コード</param>
        /// <param name="NoNoSeiri">登録ＮＯ整理番号</param>
        /// <param name="mjDtTarget">ai21レプリカDB更新日時</param>
        /// <returns>テーブルデータ抽出SQL</returns>
        public string CreateSqlForGetTableData(string tableId, string cdKaisya, string cdDcstmr, string CdNoRikusi, string KbNoSyasyu, string CdNoGyotai, string NoNoSeiri, string mjDtTarget)
        {
            StringBuilder sql = new StringBuilder();
            switch (tableId)
            {
                case "TBTLC41G": // 登録ＮＯのみ客重要メモDB
                    sql.Append("SELECT ");
                    sql.Append("    :CD_HANBAITEN AS CD_HANBAITEN ");
                    sql.Append("  , CD_KAISYA ");
                    sql.Append("  , CD_NORIKUSI ");
                    sql.Append("  , KB_NOSYASYU ");
                    sql.Append("  , CD_NOGYOTAI ");
                    sql.Append("  , NO_NOSEIRI ");
                    sql.Append("  , CD_ZYUYOMEM ");
                    sql.Append("  , MJ_ZYUYOMEM ");
                    sql.Append("  , DD_JYMTKYMD ");
                    sql.Append("  , TM_SAKUSEI ");
                    sql.Append("  , CD_WRITESTF ");
                    sql.Append("  , DT_SAKUSEI ");
                    sql.Append("  , DT_KOSIN ");
                    sql.Append("  , CD_SKSISYA ");
                    sql.Append("  , CD_KSNSYA ");
                    sql.Append("  , CD_SKSIAPP ");
                    sql.Append("  , CD_KSNAPP ");
                    sql.Append("  , SYSDATE AS TM_JIKKOU ");
                    sql.Append("  , :TM_TORIKOMI AS TM_TORIKOMI ");
                    sql.Append("  FROM TBTLC41G ");
                    sql.Append(" WHERE ");
                    sql.Append("       CD_KAISYA = :CD_KAISYA ");
                    sql.Append($"     AND CD_NORIKUSI = '{CdNoRikusi}' ");
                    sql.Append($"     AND KB_NOSYASYU = '{KbNoSyasyu}' ");
                    sql.Append($"     AND CD_NOGYOTAI = '{CdNoGyotai}' ");
                    sql.Append($"     AND NO_NOSEIRI = '{NoNoSeiri}' ");
                    sql.Append(" ORDER BY CD_HANBAITEN ");
                    sql.Append("        , CD_KAISYA ");
                    sql.Append("        , CD_NORIKUSI ");
                    sql.Append("        , KB_NOSYASYU ");
                    sql.Append("        , CD_NOGYOTAI ");
                    sql.Append("        , NO_NOSEIRI ");
                    sql.Append("        , CD_ZYUYOMEM ");
                    break;
                case "TBTEC00G": // 重要メモDB
                    sql.Append("SELECT ");
                    sql.Append("    :CD_HANBAITEN AS CD_HANBAITEN ");
                    sql.Append("  , CD_KAISYA ");
                    sql.Append("  , CD_OKYAKU ");
                    sql.Append("  , CD_ZYUYOMEM ");
                    sql.Append("  , MJ_ZYUYOMEM ");
                    sql.Append("  , DD_JYMTKYMD ");
                    sql.Append("  , TM_SAKUSEI ");
                    sql.Append("  , CD_WRITESTF ");
                    sql.Append("  , CD_KYUOKYAK ");
                    sql.Append("  , MJ_NAYOMASY ");
                    sql.Append("  , DT_SAKUSEI ");
                    sql.Append("  , DT_KOSIN ");
                    sql.Append("  , CD_SKSISYA ");
                    sql.Append("  , CD_KSNSYA ");
                    sql.Append("  , CD_SKSIAPP ");
                    sql.Append("  , CD_KSNAPP ");
                    sql.Append("  , SYSDATE AS TM_JIKKOU ");
                    sql.Append("  , :TM_TORIKOMI AS TM_TORIKOMI ");
                    sql.Append("  FROM TBTEC00G ");
                    sql.Append(" WHERE");
                    sql.Append("   CD_KAISYA = :CD_KAISYA ");
                    sql.Append($" AND CD_OKYAKU = '{cdDcstmr}' ");
                    sql.Append(" ORDER BY CD_HANBAITEN ");
                    sql.Append("        , CD_KAISYA ");
                    sql.Append("        , CD_OKYAKU ");
                    sql.Append("        , CD_ZYUYOMEM ");
                    break;
                default:
                    // 対象テーブルID以外の場合は空のSQLを返却
                    sql.Clear();
                    return sql.ToString();
            }
            // SQLパラメータ置換
            sql.Replace(":CD_HANBAITEN", $"'{this.HanbaitenCd}'");
            sql.Replace(":CD_KAISYA", $"'{cdKaisya}'");
            sql.Replace(":TM_TORIKOMI", $"TO_DATE('{mjDtTarget}', 'YYYY/MM/DD HH24:MI:SS')");

            return sql.ToString();
        }

        /// <summary>
        /// 腹持ちテーブルの更新
        /// </summary>
        /// <param name="mergeSql">SQLテキスト</param>
        public void MergeWorkTable(string mergeSql)
        {
            using (DbCommand command = this.Connection.CreateCommand())
            {
                command.CommandText = mergeSql;
                // 実行
                this.ExecuteNonQuery(command);
            }
        }
    }
}

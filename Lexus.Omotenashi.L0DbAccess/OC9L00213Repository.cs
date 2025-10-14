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
    public class OC9L00213Repository : BaseRepository, IOC9L00213Repository
    {
        #region コンストラクタ
        public OC9L00213Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion


        #region メソッド
        /// <summary>
        /// 来店者情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns></returns>
        public List<OC9L00213DTO> GetOC9L00213(string kaisyaCd, string tenpoCd, decimal rttCd)
        {

            List<OC9L00213DTO> list = new List<OC9L00213DTO>();
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" SELECT T227.CD_RTT ");
                sql.AppendLine("       ,T227.CD_KAOTUTI ");
                sql.AppendLine("       ,T227.CD_CSTMR ");
                sql.AppendLine("       ,T227.KN_OKYAKUSE ");
                sql.AppendLine("       ,T227.KN_OKYAKUME ");
                sql.AppendLine("       ,T227.KJ_OKYAKUM ");
                sql.AppendLine("       ,T227.KB_ZOKUGARA ");
                sql.AppendLine("       ,T226.MJ_SKAOIMG ");
                sql.AppendLine("       ,T226.MJ_LKAOIMG ");
                sql.AppendLine("       ,T225.CD_UKEST ");
                sql.AppendLine("  FROM  TVWL226T T226 ");
                sql.AppendLine("       ,TVWL227T T227 ");
                sql.AppendLine("       ,TVWL225T T225 ");
                sql.AppendLine(" WHERE  T226.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("   AND  T226.CD_HANBAITEN = T227.CD_HANBAITEN ");
                sql.AppendLine("   AND  T226.CD_HANBAITEN = T225.CD_HANBAITEN ");
                sql.AppendLine("   AND  T226.CD_KAOTUTI = T227.CD_KAOTUTI ");
                sql.AppendLine("   AND  T227.CD_RTT = :CD_RTT ");
                sql.AppendLine("   AND  T227.CD_RTT = T225.CD_RTT ");
                sql.AppendLine("   AND  T226.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("   AND  T226.CD_TENPO = :CD_TENPO ");
                sql.AppendLine(" ORDER BY T227.KB_ZOKUGARA ");
                sql.AppendLine("         ,T227.DT_SAKUSEI ");

                command.CommandText = sql.ToString();
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_RTT", rttCd);
 
                this.Fill(dt, command);

                CommonUtil.SetDTOListValueFromDataTable(list, dt);
            }

            return list;
        }

        /// <summary>
        /// 関係者情報を取得
        /// </summary>
        /// <param name="vclCd"></param>
        /// <param name="cstmrCd"></param>
        /// <returns></returns>
        public List<OC9L00213DTO> GetOC9L00213_Kanren(decimal vclCd, decimal cstmrCd)
        {

            List<OC9L00213DTO> list = new List<OC9L00213DTO>();
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                StringBuilder sb = new StringBuilder();

                sb.AppendLine("SELECT");
                sb.AppendLine("  T3.* ,T6.DT_KENTI,T6.KB_ZOKUGARA");
                sb.AppendLine("FROM");
                sb.AppendLine("  TVWL011T T1");
                sb.AppendLine("  INNER JOIN TVWL013T T2");
                sb.AppendLine("    ON T1.CD_VCL = T2.CD_VCL");
                sb.AppendLine("    AND T1.CD_CSTMR = T2.CD_CSTMR");
                sb.AppendLine("  INNER JOIN TVWL010T T3");
                sb.AppendLine("    ON T2.CD_KANRENCSTMR = T3.CD_CSTMR");
                sb.AppendLine("  INNER JOIN (");
                sb.AppendLine("    SELECT");
                sb.AppendLine("      T5.CD_CSTMR");
                sb.AppendLine("      , Max(T4.DT_KENTI) AS DT_KENTI");
                sb.AppendLine("      , T5.KB_ZOKUGARA");
                sb.AppendLine("    FROM");
                sb.AppendLine("      TAKADEV.TVWL225T T4");
                sb.AppendLine("      INNER JOIN TAKADEV.TVWL227T T5");
                sb.AppendLine("        ON T5.CD_RTT = T4.CD_RTT");
                sb.AppendLine("    group BY");
                sb.AppendLine("      T5.CD_CSTMR");
                sb.AppendLine("      , T5.KB_ZOKUGARA");
                sb.AppendLine("  ) T6");
                sb.AppendLine("    ON T2.CD_KANRENCSTMR = T6.CD_CSTMR");
                sb.AppendLine("WHERE");
                sb.AppendLine("  T1.CD_VCL = :CD_VCL");
                sb.AppendLine("  AND T1.CD_CSTMR = :CD_CSTMR");
                sb.AppendLine("ORDER BY");
                sb.AppendLine("  T6.KB_ZOKUGARA");

                command.CommandText = sb.ToString();
                command.Add(":CD_VCL", vclCd);
                command.Add(":CD_CSTMR", cstmrCd);

                this.Fill(dt, command);

                CommonUtil.SetDTOListValueFromDataTable(list, dt);
            }

            return list;
        }

        /// <summary>
        /// 未紐づけ顔情報リストを取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="JogaiKaoTutiId">取得除外顔通知IDリスト</param>
        /// <returns>未紐づけ顔情報リスト</returns>
        public List<OC9L00213DTO> GetNotPeggingFaceInfoList(string kaisyaCd, string tenpoCd, string[] JogaiKaoTutiId, string[] cameraCdList)
        {
            List<OC9L00213DTO> list = new List<OC9L00213DTO>();
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT T5.* ");
                sql.AppendLine("   FROM ( ");
                sql.AppendLine(" SELECT T1.CD_HANBAITEN ");
                sql.AppendLine("      , T1.CD_KAOTUTI ");
                sql.AppendLine("      , T1.MJ_SKAOIMG ");
                sql.AppendLine("      , T1.MJ_LKAOIMG ");
                sql.AppendLine("      , T1.DT_KAOTUTI ");
                sql.AppendLine("      , T1.CD_GROUP ");
                sql.AppendLine("      , T1.CD_KCAMERA ");
                sql.AppendLine("   FROM TVWL226T T1 ");
                sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("    AND T1.KB_ZYOUTAI = :KB_ZYOUTAI_0 ");
                sql.AppendLine("    AND TO_CHAR(T1.DT_KAOTUTI,'yyyymmdd') = TO_CHAR(SYSDATE,'yyyymmdd') ");
                sql.AppendLine("    AND T1.KB_SAKUJYO = :KB_SAKUJYO ");
                sql.AppendLine(" UNION ALL ");
                sql.AppendLine(" SELECT T1.CD_HANBAITEN ");
                sql.AppendLine("      , T1.CD_KAOTUTI ");
                sql.AppendLine("      , T1.MJ_SKAOIMG ");
                sql.AppendLine("      , T1.MJ_LKAOIMG ");
                sql.AppendLine("      , T1.DT_KAOTUTI ");
                sql.AppendLine("      , T1.CD_GROUP ");
                sql.AppendLine("      , T1.CD_KCAMERA ");
                sql.AppendLine("   FROM TVWL226T T1 ");
                sql.AppendLine("   LEFT JOIN TVWL010T T2 ");
                sql.AppendLine("     ON T1.CD_HANBAITEN = T2.CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_KAOTOROKU = T2.CD_KAOTOROKU ");
                sql.AppendLine("   LEFT JOIN TVWL013T T3 ");
                sql.AppendLine("     ON T2.CD_HANBAITEN = T3.CD_HANBAITEN ");
                sql.AppendLine("    AND T2.CD_CSTMR = T3.CD_CSTMR ");
                sql.AppendLine("   LEFT JOIN TVWL010T T4 ");
                sql.AppendLine("     ON T3.CD_HANBAITEN = T4.CD_HANBAITEN ");
                sql.AppendLine("    AND T3.CD_KANRENCSTMR = T4.CD_CSTMR ");
                sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("    AND T1.KB_ZYOUTAI = :KB_ZYOUTAI_4 ");
                sql.AppendLine("    AND TO_CHAR(T1.DT_KAOTUTI,'yyyymmdd') = TO_CHAR(SYSDATE,'yyyymmdd') ");
                sql.AppendLine("    AND T1.KB_SAKUJYO = :KB_SAKUJYO ");
                sql.AppendLine(" ) T5 ");
                sql.AppendLine("  WHERE NOT EXISTS (  ");
                sql.AppendLine("        SELECT *  ");
                sql.AppendLine("          FROM TVWL225T T1 ");
                sql.AppendLine("         INNER JOIN TVWL227T T2 ");
                sql.AppendLine("            ON T2.CD_HANBAITEN = T1.CD_HANBAITEN ");
                sql.AppendLine("           AND T2.CD_RTT = T1.CD_RTT ");
                sql.AppendLine("         INNER JOIN TVWL226T T3 ");
                sql.AppendLine("           ON T3.CD_HANBAITEN = T2.CD_HANBAITEN ");
                sql.AppendLine("          AND T3.CD_KAOTUTI = T2.CD_KAOTUTI ");
                sql.AppendLine("        WHERE T5.CD_HANBAITEN = T3.CD_HANBAITEN");
                sql.AppendLine("          AND T1.DT_KENTI BETWEEN :DT_KENTI_ST AND :DT_KENTI_ED ");
                sql.AppendLine("          AND T1.CD_UKEST IN(:CD_UKEST_00, :CD_UKEST_10, :CD_UKEST_20, :CD_UKEST_30) ");
                sql.AppendLine("          AND T5.CD_GROUP = T3.CD_GROUP ");
                sql.AppendLine("  ) ");

                if (JogaiKaoTutiId != null && JogaiKaoTutiId.Count() >= 0)
                {
                    sql.Append("   AND T5.CD_KAOTUTI NOT IN (");
                    sql.Append(string.Join(",", JogaiKaoTutiId));
                    sql.AppendLine(")");
                    sql.AppendLine("  AND T5.CD_GROUP NOT IN (  ");
                    sql.AppendLine("        SELECT T7.CD_GROUP  ");
                    sql.AppendLine("          FROM TVWL226T T7 ");
                    sql.AppendLine("         WHERE T7.CD_KAOTUTI IN ( ");
                    sql.Append(string.Join(",", JogaiKaoTutiId));
                    sql.AppendLine("  ) ");
                    sql.AppendLine(")");
                }
                if (cameraCdList != null && cameraCdList.Count() >= 0)
                {
                    sql.Append("   AND T5.CD_KCAMERA NOT IN (");
                    sql.Append(string.Join(",", cameraCdList));
                    sql.AppendLine(")");
                }

                sql.AppendLine("  ORDER BY T5.DT_KAOTUTI DESC ");
                sql.AppendLine("         , T5.CD_KAOTUTI ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd.PadRight(3, ' '));
                command.Add(":KB_ZYOUTAI_0", L2Constant.TVWL226TConst.KB_ZYOUTAI.New);
                command.Add(":KB_ZYOUTAI_4", L2Constant.TVWL226TConst.KB_ZYOUTAI.Registered);
                command.Add(":KB_SAKUJYO", L2Constant.TVWL226TConst.KB_SAKUJYO.UnDelete);

                command.Add(":DT_KENTI_ST", DateTime.Today);
                command.Add(":DT_KENTI_ED", DateTime.Today.AddDays(1).AddSeconds(-1));
                command.Add(":CD_UKEST_00", L2Constant.TVWL225TConst.CD_UKEST.Untreated);
                command.Add(":CD_UKEST_10", L2Constant.TVWL225TConst.CD_UKEST.Welcome);
                command.Add(":CD_UKEST_20", L2Constant.TVWL225TConst.CD_UKEST.WatchReceptioComplete);
                command.Add(":CD_UKEST_30", L2Constant.TVWL225TConst.CD_UKEST.ReceptionComplete);

                // 実行
                this.Fill(dt, command);

                CommonUtil.SetDTOListValueFromDataTable(list, dt);
            }

            return list;
        }

        /// <summary>
        /// 来店客リスト作成
        /// </summary>
        /// <param name="FaceNotifyId">顔通知ID</param>
        /// <param name="RelationVal">続柄コード</param>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <returns></returns>
        public int InsertFaceDragRelationChip(string FaceNotifyId, string RelationVal, decimal RaitenTutiId)
        {
            int ret = 0;
            using (DbCommand command = this.Connection.CreateCommand())
            {
                // 来店_客リスト 作成
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" INSERT INTO TVWL227T ");
                sql.AppendLine(" (CD_HANBAITEN,CD_RTT,CD_KAOTUTI,CD_CSTMR,KB_ZOKUGARA ");
                sql.AppendLine(" ,DT_SAKUSEI,DT_KOSIN,CD_SKSISYA,CD_KSNSYA,CD_SKSIKINO,CD_KSNKINO) ");
                sql.AppendLine(" VALUES ");
                sql.AppendLine(" (:CD_HANBAITEN,:CD_RTT,:CD_KAOTUTI,'0',:KB_ZOKUGARA ");
                sql.AppendLine(" ,SYSDATE,SYSDATE,:CD_SKSISYA,:CD_KSNSYA,:CD_SKSIKINO,:CD_KSNKINO) ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_RTT", RaitenTutiId);
                command.Add(":CD_KAOTUTI", FaceNotifyId);
                command.Add(":KB_ZOKUGARA", RelationVal);
                command.Add(":CD_SKSISYA", this.UserId);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_SKSIKINO", this.ProgramId);
                command.Add(":CD_KSNKINO", this.ProgramId);

                ret = this.ExecuteNonQuery(command);
            }

            return ret;
        }

        /// <summary>
        /// 来店客リスト削除
        /// </summary>
        /// <param name="FaceNotifyId">顔通知ID</param>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <returns></returns>
        public int DelFaceChip(string FaceNotifyId,  decimal RaitenTutiId)
        {
            int ret = 0;
            using (DbCommand command = this.Connection.CreateCommand())
            {
                // 来店_客リスト 作成
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" DELETE FROM TVWL227T T227");
                sql.AppendLine("  WHERE T227.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND T227.CD_RTT = :CD_RTT ");
                sql.AppendLine("    AND T227.CD_KAOTUTI = :CD_KAOTUTI ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_RTT", RaitenTutiId);
                command.Add(":CD_KAOTUTI", FaceNotifyId);

                ret = this.ExecuteNonQuery(command);
            }

            return ret;
        }

        /// <summary>
        /// 使用者の情報を取得
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns></returns>
        public TVWL010TDTO GetSiyosyaInfo(decimal rttCd)
        {
            TVWL010TDTO dto = new TVWL010TDTO();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT T3.* ");
                sql.AppendLine("   FROM TVWL225T T1 ");
                sql.AppendLine("  INNER JOIN TVWL013T T2 ");
                sql.AppendLine("     ON T2.CD_HANBAITEN = T1.CD_HANBAITEN ");
                sql.AppendLine("    AND T2.CD_VCL = T1.CD_VCL ");
                sql.AppendLine("    AND T2.CD_CSTMR = T1.CD_CSTMR ");
                sql.AppendLine("    AND T2.KB_ZOKUGARA = :KB_ZOKUGARA ");
                sql.AppendLine("  INNER JOIN TVWL010T T3 ");
                sql.AppendLine("     ON T3.CD_HANBAITEN = T2.CD_HANBAITEN ");
                sql.AppendLine("    AND T3.CD_CSTMR = T2.CD_KANRENCSTMR ");
                sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("  	AND T1.CD_RTT = :CD_RTT");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_RTT", rttCd);
                command.Add(":KB_ZOKUGARA", L2Constant.TVWL227TConst.KB_ZOKUGARA.Principal);

                DataTable dt = new DataTable();
                this.Fill(dt, command);

                CommonUtil.SetDTOValueFromDataTable(dto, dt);
            }

            return dto;
        }

        /// <summary>
        /// 来店客リストを取得
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns></returns>
        public DataTable GetRaitenKyakuList(decimal rttCd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT * ");
                sql.AppendLine("   FROM TVWL227T ");
                sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN "); 
                sql.AppendLine("  AND CD_RTT = :CD_RTT "); 

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_RTT", rttCd);

                this.Fill(dt, command);
            }
            return dt;
        }
        #endregion
    }
}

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
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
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
                sql.AppendLine("  FROM  TVWL226T T226 ");
                sql.AppendLine("       ,TVWL227T T227 ");
                sql.AppendLine(" WHERE  T226.CD_KAOTUTI = T227.CD_KAOTUTI ");
                sql.AppendLine("   AND  T227.CD_RTT = :CD_RTT ");
                sql.AppendLine("   AND  T226.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("   AND  T226.CD_TENPO = :CD_TENPO ");
                sql.AppendLine(" ORDER BY T227.KB_ZOKUGARA ");
                sql.AppendLine("         ,T227.CD_KAOTUTI DESC ");

                command.CommandText = sql.ToString();
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_RTT", rttCd);
 
                this.Fill(dt, command);

                CommonUtil.SetDTOListValueFromDataTable(list, dt);
            }

            return list;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public int UpdateOC9L00213(List<OC9L00213DTO> list)
        {
           int ret = 0;
           try
            {
                this.Connection.Open();
                using (DbTransaction tx = this.Connection.BeginTransaction())
                {
                    try
                    {
                        using (DbCommand command = this.Connection.CreateCommand())
                        {
                            StringBuilder sql = new StringBuilder();
                            foreach (OC9L00213DTO dto in list)
                            {
                                command.Transaction = tx;

                                // 来店_客リスト 作成/更新
                                // SQL構築
                                sql = new StringBuilder();
                                sql.AppendLine(" UPDATE TVWL227T T227 ");
                                sql.AppendLine("    SET KN_OKYAKUSE = :KN_OKYAKUSE ");
                                sql.AppendLine("      , KN_OKYAKUME = :KN_OKYAKUME ");
                                sql.AppendLine("      , KJ_OKYAKUM = :KJ_OKYAKUM ");
                                sql.AppendLine("      , KB_ZOKUGARA = :KB_ZOKUGARA ");
                                sql.AppendLine("      , DT_KOSIN = SYSDATE ");
                                sql.AppendLine("      , CD_KSNSYA = :CD_KSNSYA ");
                                sql.AppendLine("      , CD_KSNKINO = :CD_KSNKINO ");
                                sql.AppendLine("  WHERE CD_RTT = :CD_RTT ");
                                sql.AppendLine("    AND CD_KAOTUTI = :CD_KAOTUTI ");

                                command.CommandText = sql.ToString();

                                // パラメータ構築
                                command.Parameters.Clear();

                                command.Add(":CD_RTT", dto.rttCd);
                                command.Add(":CD_KAOTUTI", dto.kaotutiCd);
                                command.Add(":KN_OKYAKUSE", dto.okyakuseKn);
                                command.Add(":KN_OKYAKUME", dto.okyakumeKn);
                                command.Add(":KJ_OKYAKUM", dto.okyakumKj);
                                command.Add(":KB_ZOKUGARA", dto.zokugaraKb);
                                command.Add(":CD_KSNSYA", this.UserId);
                                command.Add(":CD_KSNKINO", this.ProgramId);

                                ret = this.ExecuteNonQuery(command);

                            }

                            if (list.Count > 0)
                            {

                                //おもてなし_顧客基本を作成／更新する
                                sql = new StringBuilder();
                                sql.AppendLine(" MERGE INTO TVWL010T T010 ");
                                sql.AppendLine(" USING (SELECT T227.CD_CSTMR ");
                                sql.AppendLine("             , T227.KN_OKYAKUSE ");
                                sql.AppendLine("             , T227.KN_OKYAKUME ");
                                sql.AppendLine("             , T227.KJ_OKYAKUM ");
                                sql.AppendLine("             , T226.CD_KAISYA ");
                                sql.AppendLine("             , T226.MJ_SKAOIMG ");
                                sql.AppendLine("             , T226.MJ_LKAOIMG ");
                                sql.AppendLine("          FROM TVWL227T T227 ");
                                sql.AppendLine("             , TVWL226T T226 ");
                                sql.AppendLine("         WHERE T227.CD_RTT = :CD_RTT ");
                                sql.AppendLine("           AND T227.CD_KAOTUTI = T226.CD_KAOTUTI ");
                                sql.AppendLine("       ) T1  ");
                                sql.AppendLine("    ON (T1.CD_CSTMR = T010.CD_CSTMR) ");
                                sql.AppendLine("  WHEN MATCHED THEN UPDATE ");
                                sql.AppendLine("   SET T010.KN_OKYAKUSE = T1.KN_OKYAKUSE ");
                                sql.AppendLine("     , T010.KN_OKYAKUME = T1.KN_OKYAKUME ");
                                sql.AppendLine("     , T010.KJ_OKYAKUM = T1.KJ_OKYAKUM ");
                                sql.AppendLine("     , T010.CD_KAOTOROKU = 0 ");
                                sql.AppendLine("     , T010.MJ_SKAOIMG = T1.MJ_SKAOIMG ");
                                sql.AppendLine("     , T010.MJ_LKAOIMG = T1.MJ_LKAOIMG ");
                                sql.AppendLine("     , T010.DT_KOSIN = SYSDATE ");
                                sql.AppendLine("     , T010.CD_KSNSYA = :CD_KSNSYA ");
                                sql.AppendLine("     , T010.CD_KSNKINO = :CD_KSNKINO ");
                                sql.AppendLine("  WHEN NOT MATCHED THEN INSERT ");
                                sql.AppendLine("  (CD_CSTMR,CD_KAISYA,KN_OKYAKUSE,KN_OKYAKUME,KJ_OKYAKUM, ");
                                sql.AppendLine("   CD_KAOTOROKU,MJ_SKAOIMG,MJ_LKAOIMG,DT_SAKUSEI,DT_KOSIN,CD_SKSISYA,CD_KSNSYA,CD_SKSIKINO,CD_KSNKINO) ");
                                sql.AppendLine("  VALUES ");
                                sql.AppendLine("  (SEQ_CD_CSTMR.NEXTVAL,T1.CD_KAISYA,T1.KN_OKYAKUSE,T1.KN_OKYAKUME,T1.KJ_OKYAKUM, ");
                                sql.AppendLine("   0,T1.MJ_SKAOIMG,T1.MJ_LKAOIMG,SYSDATE,SYSDATE,:CD_KSNSYA,:CD_KSNSYA,:CD_KSNKINO,:CD_KSNKINO) ");

                                command.CommandText = sql.ToString();
                                command.Parameters.Clear();

                                // パラメータ構築
                                command.Add(":CD_RTT", list[0].rttCd);
                                command.Add(":CD_KSNSYA", this.UserId);
                                command.Add(":CD_KSNKINO", this.ProgramId);

                                ret = this.ExecuteNonQuery(command);

                                //顧客関連性を作成／更新する
                                sql = new StringBuilder();
                                sql.AppendLine(" MERGE INTO TVWL013T T013 ");
                                sql.AppendLine(" USING (SELECT T227.KB_ZOKUGARA ");
                                sql.AppendLine("             , T227.CD_CSTMR ");
                                sql.AppendLine("             , T225.CD_VCL ");
                                sql.AppendLine("             , T225.CD_CSTMR AS CD_KANRENCSTMR ");
                                sql.AppendLine("          FROM TVWL227T T227 ");
                                sql.AppendLine("             , TVWL225T T225 ");
                                sql.AppendLine("         WHERE T227.CD_RTT = :CD_RTT ");
                                sql.AppendLine("           AND T225.CD_RTT = T227.CD_RTT ");
                                sql.AppendLine("       ) T1  ");
                                sql.AppendLine("    ON (T013.CD_VCL = T1.CD_VCL ");
                                sql.AppendLine("   AND  T013.CD_KANRENCSTMR = T1.CD_KANRENCSTMR ");
                                sql.AppendLine("   AND  T013.CD_CSTMR = T1.CD_CSTMR) ");
                                sql.AppendLine("  WHEN MATCHED THEN UPDATE ");
                                sql.AppendLine("   SET T013.KB_ZOKUGARA = T1.KB_ZOKUGARA ");
                                sql.AppendLine("     , T013.DT_KOSIN = SYSDATE ");
                                sql.AppendLine("     , T013.CD_KSNSYA = :CD_KSNSYA ");
                                sql.AppendLine("     , T013.CD_KSNKINO = :CD_KSNKINO ");
                                sql.AppendLine("  WHEN NOT MATCHED THEN INSERT ");
                                sql.AppendLine("  (CD_VCL,CD_CSTMR,CD_KANRENCSTMR,KB_ZOKUGARA, ");
                                sql.AppendLine("   DT_SAKUSEI,DT_KOSIN,CD_SKSISYA,CD_KSNSYA,CD_SKSIKINO,CD_KSNKINO) ");
                                sql.AppendLine("  VALUES ");
                                sql.AppendLine("  (T1.CD_VCL,T1.CD_CSTMR,T1.CD_KANRENCSTMR,T1.KB_ZOKUGARA, ");
                                sql.AppendLine("   SYSDATE,SYSDATE,:CD_KSNSYA,:CD_KSNSYA,:CD_KSNKINO,:CD_KSNKINO) ");

                                command.CommandText = sql.ToString();
                                command.Parameters.Clear();

                                // パラメータ構築
                                command.Add(":CD_RTT", list[0].rttCd);
                                command.Add(":CD_KSNSYA", this.UserId);
                                command.Add(":CD_KSNKINO", this.ProgramId);

                                ret = this.ExecuteNonQuery(command);
                            }
                        }
                        // コミット
                        tx.Commit();
                    }
                    catch (Exception)
                    {
                        // 例外発生時はRollback
                        tx.Rollback();
                        throw;
                    }
                }
            }
            finally
            {
                this.Connection.Close();
            }

            return ret;
        }


        /// <summary>
        /// 未紐づけ顔情報リストを取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>未紐づけ顔情報リスト</returns>
        public List<OC9L00213DTO> GetNotPeggingFaceInfoList(string kaisyaCd, string tenpoCd)
        {
            List<OC9L00213DTO> list = new List<OC9L00213DTO>();
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT T5.* ");
                sql.AppendLine("   FROM ( ");
                sql.AppendLine(" SELECT T1.CD_KAOTUTI ");
                sql.AppendLine("      , T1.MJ_SKAOIMG ");
                sql.AppendLine("      , T1.MJ_LKAOIMG ");
                sql.AppendLine("      , T1.DT_KAOTUTI ");
                sql.AppendLine("   FROM TVWL226T T1 ");
                sql.AppendLine("  WHERE T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("    AND T1.KB_ZYOUTAI = :KB_ZYOUTAI_0 ");
                sql.AppendLine("    AND TO_CHAR(T1.DT_KAOTUTI,'yyyymmdd') = TO_CHAR(SYSDATE,'yyyymmdd') ");
                sql.AppendLine(" UNION ALL ");
                sql.AppendLine(" SELECT T1.CD_KAOTUTI ");
                sql.AppendLine("      , T1.MJ_SKAOIMG ");
                sql.AppendLine("      , T1.MJ_LKAOIMG ");
                sql.AppendLine("      , T1.DT_KAOTUTI ");
                sql.AppendLine("   FROM TVWL226T T1 ");
                sql.AppendLine("   LEFT JOIN TVWL010T T2 ");
                sql.AppendLine("     ON T1.CD_KAOTOROKU = T2.CD_KAOTOROKU ");
                sql.AppendLine("   LEFT JOIN TVWL013T T3 ");
                sql.AppendLine("     ON T2.CD_CSTMR = T3.CD_CSTMR ");
                sql.AppendLine("   LEFT JOIN TVWL010T T4 ");
                sql.AppendLine("     ON T3.CD_KANRENCSTMR = T4.CD_CSTMR ");
                sql.AppendLine("  WHERE T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("    AND T1.KB_ZYOUTAI = :KB_ZYOUTAI_4 ");
                sql.AppendLine("    AND TO_CHAR(T1.DT_KAOTUTI,'yyyymmdd') = TO_CHAR(SYSDATE,'yyyymmdd') ");
                sql.AppendLine(" ) T5 ");
                sql.AppendLine("  WHERE NOT EXISTS (  ");
                sql.AppendLine("        SELECT *  ");
                sql.AppendLine("          FROM TVWL227T T6 ");
                sql.AppendLine("         WHERE T5.CD_KAOTUTI = T6.CD_KAOTUTI ");
                sql.AppendLine("  ) ");
                sql.AppendLine("  ORDER BY T5.DT_KAOTUTI DESC ");
                sql.AppendLine("         , T5.CD_KAOTUTI ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd.PadRight(3, ' '));
                command.Add(":KB_ZYOUTAI_0", "0");
                command.Add(":KB_ZYOUTAI_4", "4");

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
                sql.AppendLine(" (CD_RTT,CD_KAOTUTI,CD_CSTMR,KB_ZOKUGARA ");
                sql.AppendLine(" ,DT_SAKUSEI,DT_KOSIN,CD_SKSISYA,CD_KSNSYA,CD_SKSIKINO,CD_KSNKINO) ");
                sql.AppendLine(" VALUES ");
                sql.AppendLine(" (:CD_RTT,:CD_KAOTUTI,'0',:KB_ZOKUGARA ");
                sql.AppendLine(" ,SYSDATE,SYSDATE,:CD_SKSISYA,:CD_KSNSYA,:CD_SKSIKINO,:CD_KSNKINO) ");

                command.CommandText = sql.ToString();

                // パラメータ構築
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
                sql.AppendLine("  WHERE T227.CD_RTT = :CD_RTT ");
                sql.AppendLine("    AND T227.CD_KAOTUTI = :CD_KAOTUTI ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_RTT", RaitenTutiId);
                command.Add(":CD_KAOTUTI", FaceNotifyId);

                ret = this.ExecuteNonQuery(command);
            }

            return ret;
        }

        #endregion
    }
}

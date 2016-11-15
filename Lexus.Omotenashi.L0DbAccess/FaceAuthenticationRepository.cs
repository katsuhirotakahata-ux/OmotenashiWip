using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;
using Lexus.Omotenashi.Common.Constant;

namespace Lexus.Omotenashi.L0DbAccess
{
    /// <summary>
    /// 顔認証関連共通処理クラス
    /// </summary>
    class FaceAuthenticationRepository : BaseRepository, IFaceAuthenticationRepository
    {
        #region コンストラクタ
        public FaceAuthenticationRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 公開関数

        /// <summary>
        /// 顔画像の来店チップへの紐づけ処理
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="kaoTutiId">顔通知ID</param>
        /// <returns>処理結果</returns>
        public int LinkFacePicToVisitChip(string kaisyaCd, string tenpoCd, decimal raitenTutiId, decimal kaoTutiId)
        {
            decimal kokyakuId = 0;
            string zokugara = string.Empty;

            // 来店_客リストをの存在チェック
            if (ExistVisitFaceInfo(raitenTutiId))
            {
                // 来店客リストが1件以上ある場合
                // 顧客IDを新規採番
                kokyakuId = GetCdCstmrFromSeq();

                // 続柄その他として作成
                zokugara = L2Constant.TVWL227TConst.KB_ZOKUGARA.Other;

                // おもてなし_顧客基本を新規作成
                InsertTVWL010TFromKaoTutiRireki(kaisyaCd, kokyakuId, kaoTutiId);

                // 顧客関連性を新規作成
                InsertTVWL225TFromRaitenTuti(kokyakuId, raitenTutiId, zokugara);
            }
            else
            {
                // 来店客リストが0件の場合
                // 顧客IDを来店通知テーブルから取得する
                kokyakuId = GetCdCstmrFromRaitenTuti(raitenTutiId);

                // 続柄使用者として作成
                zokugara = L2Constant.TVWL227TConst.KB_ZOKUGARA.Principal;

                // おもてなし_顧客基本を更新
                UpdateTVWL010T(kokyakuId, kaoTutiId);
            }

            // 顔通知履歴を更新
            UpdateTVWL226T(kaoTutiId);

            // おもてなし顧客から来店客リストを作成する
            InsertTVWL227T(kokyakuId, raitenTutiId, kaoTutiId, zokugara);

            return 0;
        }

        /// <summary>
        /// 来店チップに紐づく顔画像情報の更新処理
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="kaoTutiId">顔通知ID</param>
        /// <param name="okyakuSeiKana">お客様カナ姓</param>
        /// <param name="okyakuMeiKana">お客様カナ名</param>
        /// <param name="okyakuMeiKanji">お客さま名漢字</param>
        /// <param name="zokugaraKbn">続柄区分</param>
        /// <returns>処理結果</returns>
        public int UpdateFacePicFromVisitChip(string kaisyaCd, string tenpoCd, decimal raitenTutiId, decimal kaoTutiId
            , string okyakuSeiKana, string okyakuMeiKana, string okyakuMeiKanji, string zokugaraKbn)
        {
            return 0;
        }

        /// <summary>
        /// 来店チップに紐づく顔画像の紐づけ解除処理
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="kaoTutiId">顔通知ID</param>
        /// <returns>処理結果</returns>
        public int UnLinkFacePicFromVisitChip(string kaisyaCd, string tenpoCd, decimal raitenTutiId, decimal kaoTutiId)
        {
            return 0;
        }

        /// <summary>
        /// 顔通知履歴のステータスチェック処理
        /// <param name="kaoTutiId">顔通知ID</param>
        /// <param name="status">チェック対象のステータス</param>
        /// <returns>
        /// 引数[kaoTutiId]に該当する顔通知履歴のステータスが
        /// 引数[status]と一致する場合Ture
        /// 上記以外の場合 False
        /// </returns>
        public bool KaoTutiRirekiStatusCheck(decimal kaoTutiId, string status)
        {
            bool ret = false;

            using (DbCommand command = this.Connection.CreateCommand())
            {

                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" SELECT * ");
                sql.AppendLine("   FROM TVWL226T ");
                sql.AppendLine("  WHERE CD_KAOTUTI = :CD_KAOTUTI ");
                sql.AppendLine("    AND KB_ZYOUTAI = :KB_ZYOUTAI ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAOTUTI", kaoTutiId);
                command.Add(":KB_ZYOUTAI", status);

                // 実行
                DataTable dt = new DataTable();
                this.Fill(dt, command);

                if (dt.Rows.Count > 0)
                {
                    ret = true;
                }
            }

            return ret;
        }

        /// <summary>
        /// 顔通知情報の紐づけチェック
        /// <param name="KaoTutiId">顔通知ID</param>
        /// <returns>
        /// 引数[KaoTutiId]に該当する顔通知履歴が
        /// 既に来店通知情報と紐づいている場合Ture
        /// 上記以外の場合 False
        /// </returns>
        public bool KaoInfoAssignCheck(decimal KaoTutiId)
        {
            bool ret = false;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" SELECT * ");
                sql.AppendLine("   FROM TVWL227T ");
                sql.AppendLine("  WHERE CD_KAOTUTI = :CD_KAOTUTI ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAOTUTI", KaoTutiId);

                // 実行
                DataTable dt = new DataTable();
                this.Fill(dt, command);

                if (dt.Rows.Count > 0)
                {
                    ret = true;
                }
            }

            return ret;
        }
        #endregion

        #region 非公開関数

        /// <summary>
        /// 来店_客リストの存在有無を判定
        /// </summary>
        /// <param name="raitenTutiId"></param>
        /// <returns></returns>
        private bool ExistVisitFaceInfo(decimal raitenTutiId)
        {
            bool ret = false;
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" SELECT CD_RTT ");
                sql.AppendLine("   FROM TVWL227T ");
                sql.AppendLine("  WHERE CD_RTT = :CD_RTT ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_RTT", raitenTutiId);

                // 実行
                this.Fill(dt, command);

                if (dt.Rows.Count > 0)
                {
                    ret = true;
                }
            }

            return ret;
        }        
        
        /// <summary>
        /// 顧客IDを取得
        /// </summary>
        /// <returns>顧客ID</returns>
        private decimal GetCdCstmrFromSeq()
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT SEQ_CD_CSTMR.NEXTVAL AS CD_CSTMR ");
            sql.AppendLine("  FROM DUAL ");

            command.CommandText = sql.ToString();

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            decimal cdCstmr = 0;

            if (dt.Rows.Count > 0)
            {
                try
                {
                    cdCstmr = (decimal)dt.Rows[0]["CD_CSTMR"];
                }
                catch (Exception)
                {
                    cdCstmr = 0;
                }
            }

            return cdCstmr;
        }

        /// <summary>
        /// 顧客IDを取得
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <returns>顧客ID</returns>
        private decimal GetCdCstmrFromRaitenTuti(decimal raitenTutiId)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT CD_CSTMR ");
            sql.AppendLine("  FROM TVWL225T ");
            sql.AppendLine(" WHERE CD_RTT = :CD_RTT ");

            command.CommandText = sql.ToString();

            // パラメータ構築;
            command.Add(":CD_RTT", raitenTutiId);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            decimal cdCstmr = 0;

            if (dt.Rows.Count > 0)
            {
                try
                {
                    cdCstmr = (decimal)dt.Rows[0]["CD_CSTMR"];
                }
                catch (Exception)
                {
                    cdCstmr = 0;
                }
            }

            return cdCstmr;
        }

        /// <summary>
        /// おもてなし顧客を作成する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="kokyakuId">顧客ID</param>
        /// <param name="kaoTutiId">顔通知ID</param>
        /// <returns></returns>
        private int InsertTVWL010TFromKaoTutiRireki(string kaisyaCd, decimal kokyakuId, decimal kaoTutiId)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" INSERT  "); 
                sql.AppendLine("   INTO TVWL010T ( "); 
                sql.AppendLine("        CD_CSTMR "); 
                sql.AppendLine("      , CD_KAISYA "); 
                sql.AppendLine("      , CD_KAOTOROKU "); 
                sql.AppendLine("      , MJ_SKAOIMG "); 
                sql.AppendLine("      , MJ_LKAOIMG "); 
                sql.AppendLine("      , DT_SAKUSEI "); 
                sql.AppendLine("      , DT_KOSIN "); 
                sql.AppendLine("      , CD_SKSISYA "); 
                sql.AppendLine("      , CD_KSNSYA "); 
                sql.AppendLine("      , CD_SKSIKINO "); 
                sql.AppendLine("      , CD_KSNKINO "); 
                sql.AppendLine(" ) "); 
                sql.AppendLine(" SELECT :CD_CSTMR "); 
                sql.AppendLine("      , :CD_KAISYA "); 
                sql.AppendLine("      , 0 "); 
                sql.AppendLine("      , T1.MJ_SKAOIMG "); 
                sql.AppendLine("      , T1.MJ_LKAOIMG "); 
                sql.AppendLine("      , SYSDATE "); 
                sql.AppendLine("      , SYSDATE "); 
                sql.AppendLine("      , :CD_SKSISYA "); 
                sql.AppendLine("      , :CD_KSNSYA "); 
                sql.AppendLine("      , :CD_SKSIKINO "); 
                sql.AppendLine("      , :CD_KSNKINO "); 
                sql.AppendLine("   FROM TVWL226T T1 "); 
                sql.AppendLine("  WHERE T1.CD_KAOTUTI = :CD_KAOTUTI "); 

                command.CommandText = sql.ToString();

                // パラメータ構築;
                command.Add(":CD_CSTMR", kokyakuId);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_KAOTUTI", kaoTutiId);
                command.Add(":CD_SKSISYA", this.UserId);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_SKSIKINO", this.ProgramId);
                command.Add(":CD_KSNKINO", this.ProgramId);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// おもてなし顧客を更新する
        /// </summary>
        /// <param name="kokyakuId">顧客ID</param>
        /// <param name="kaoTutiId">顔通知ID</param>
        /// <returns></returns>
        private int UpdateTVWL010T(decimal kokyakuId, decimal kaoTutiId)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" UPDATE TVWL010T T1 ");
                sql.AppendLine("    SET ( ");
                sql.AppendLine("         T1.MJ_SKAOIMG ");
                sql.AppendLine("       , T1.MJ_LKAOIMG  ");
                sql.AppendLine("       , T1.DT_KOSIN ");
                sql.AppendLine("       , T1.CD_KSNSYA ");
                sql.AppendLine("       , T1.CD_KSNKINO ");
                sql.AppendLine("    ) = ( ");
                sql.AppendLine("         SELECT T2.MJ_SKAOIMG ");
                sql.AppendLine("              , T2.MJ_LKAOIMG ");
                sql.AppendLine("              , SYSDATE ");
                sql.AppendLine("              , :CD_KSNSYA ");
                sql.AppendLine("              , :CD_KSNKINO ");
                sql.AppendLine("           FROM TVWL226T T2 ");
                sql.AppendLine("          WHERE T2.CD_KAOTUTI = :CD_KAOTUTI ");
                sql.AppendLine("    ) ");
                sql.AppendLine(" WHERE CD_CSTMR = :CD_CSTMR "); 

                command.CommandText = sql.ToString();

                // パラメータ構築;
                command.Add(":CD_CSTMR", kokyakuId);
                command.Add(":CD_KAOTUTI", kaoTutiId);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// 顧客関連性を作成する
        /// </summary>
        /// <param name="kokyakuId">顧客ID</param>
        /// <param name="kaoTutiId">来店通知ID</param>
        /// <param name="zokugaraKbn">続柄区分</param>
        /// <returns></returns>
        private int InsertTVWL225TFromRaitenTuti(decimal kokyakuId, decimal raitenTutiId, string zokugaraKbn)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" INSERT  ");
                sql.AppendLine("   INTO TVWL013T ( ");
                sql.AppendLine("        CD_VCL ");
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
                sql.AppendLine(" SELECT T1.CD_VCL ");
                sql.AppendLine("      , T1.CD_CSTMR ");
                sql.AppendLine("      , :CD_KANRENCSTMR ");
                sql.AppendLine("      , :KB_ZOKUGARA ");
                sql.AppendLine("      , SYSDATE ");
                sql.AppendLine("      , SYSDATE ");
                sql.AppendLine("      , :CD_SKSISYA ");
                sql.AppendLine("      , :CD_KSNSYA ");
                sql.AppendLine("      , :CD_SKSIKINO ");
                sql.AppendLine("      , :CD_KSNKINO ");
                sql.AppendLine("   FROM TVWL225T T1 ");
                sql.AppendLine("  WHERE T1.CD_RTT = :CD_RTT "); 

                command.CommandText = sql.ToString();

                // パラメータ構築;
                command.Add(":CD_KANRENCSTMR", kokyakuId);
                command.Add(":KB_ZOKUGARA", zokugaraKbn);
                command.Add(":CD_RTT", raitenTutiId);
                command.Add(":CD_SKSISYA", this.UserId);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_SKSIKINO", this.ProgramId);
                command.Add(":CD_KSNKINO", this.ProgramId);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// 顧客関連性を作成する
        /// </summary>
        /// <param name="kokyakuId">顧客ID</param>
        /// <param name="kaoTutiId">来店通知ID</param>
        /// <param name="kaoTutiId">顔通知ID</param>
        /// <param name="zokugaraKbn">続柄区分</param>
        /// <returns></returns>
        private int InsertTVWL227T(decimal kokyakuId, decimal raitenTutiId, decimal kaoTutiId, string zokugaraKbn)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" INSERT  ");
                sql.AppendLine("   INTO TVWL227T ( ");
                sql.AppendLine("        CD_RTT ");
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
                sql.AppendLine(" SELECT :CD_RTT ");
                sql.AppendLine("      , :CD_KAOTUTI ");
                sql.AppendLine("      , T1.CD_CSTMR ");
                sql.AppendLine("      , T1.KN_OKYAKUSE ");
                sql.AppendLine("      , T1.KN_OKYAKUME ");
                sql.AppendLine("      , T1.KJ_OKYAKUM ");
                sql.AppendLine("      , :KB_ZOKUGARA ");
                sql.AppendLine("      , SYSDATE ");
                sql.AppendLine("      , SYSDATE ");
                sql.AppendLine("      , :CD_SKSISYA ");
                sql.AppendLine("      , :CD_KSNSYA ");
                sql.AppendLine("      , :CD_SKSIKINO ");
                sql.AppendLine("      , :CD_KSNKINO ");
                sql.AppendLine("   FROM TVWL010T T1 ");
                sql.AppendLine("  WHERE T1.CD_CSTMR = :CD_CSTMR "); 

                command.CommandText = sql.ToString();

                // パラメータ構築;
                command.Add(":CD_RTT", raitenTutiId);
                command.Add(":CD_KAOTUTI", kaoTutiId);
                command.Add(":KB_ZOKUGARA", zokugaraKbn);
                command.Add(":CD_CSTMR", kokyakuId);
                command.Add(":CD_SKSISYA", this.UserId);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_SKSIKINO", this.ProgramId);
                command.Add(":CD_KSNKINO", this.ProgramId);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// 顔通知履歴を更新
        /// </summary>
        /// <param name="KaoTutiId">顔通知ID</param>
        /// <returns></returns>
        private int UpdateTVWL226T(decimal KaoTutiId)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" UPDATE TVWL226T ");
                sql.AppendLine("    SET KB_ZYOUTAI = '1' ");
                sql.AppendLine("      , DT_KOSIN = SYSDATE ");
                sql.AppendLine("      , CD_KSNSYA = :CD_KSNSYA ");
                sql.AppendLine("      , CD_KSNKINO = :CD_KSNKINO ");
                sql.AppendLine("  WHERE CD_KAOTUTI = :CD_KAOTUTI ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);
                command.Add(":CD_KAOTUTI", KaoTutiId);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }
        #endregion
    }
}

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

        #region 非公開定数
        /// <summary>
        /// 更新タイプ
        /// </summary>
        private enum UpdateType
        {
            /// <summary>
            /// その他続柄から本人へ変更
            /// </summary>
            UpdateOtherToPrincipal,
            /// <summary>
            /// 本人からその他続柄へ変更
            /// </summary>
            UpdatePrincipalToOther,
            /// <summary>
            /// その他続柄からその他続柄へ変更
            /// </summary>
            UpdateOtherToOther,
            /// <summary>
            /// 続柄変更なし
            /// </summary>
            UpdateNotChange
        }

        #endregion

        #region 公開関数

        /// <summary>
        /// 顔画像の来店チップへの紐づけ処理
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="kaoTutiId">顔通知ID</param>
        /// <param name="okyakuSeiKana">お客様カナ姓</param>
        /// <param name="okyakuMeiKana">お客様カナ名</param>
        /// <param name="okyakuMeiKanji">お客さま名漢字</param>
        /// <param name="zokugaraKbn">続柄区分</param>
        /// <returns>来店チップへ紐づけた顧客ID</returns>
        public decimal LinkFacePicToVisitChip(string kaisyaCd, string tenpoCd, decimal raitenTutiId, decimal kaoTutiId
            , string okyakuSeiKana, string okyakuMeiKana, string okyakuMeiKanji, string zokugaraKbn)
        {
            // 顔通知IDから顔通知履歴を取得
            TVWL226TDTO kaoTutiHisInfo = GetTVWL226T(kaoTutiId);

            // 来店_客リストの存在有無
            if (ExistVisitFaceInfo(raitenTutiId))
            {
                // 来店_客リストに既に存在する場合
                // 紐づけ対象の顔情報が過去に登録された情報か判断
                if (kaoTutiHisInfo.CdKaotoroku == 0)
                {
                    // 未登録の場合
                    // 顧客IDを新規採番し、続柄「その他」として来店客リストを作成
                    InsertTVWL227T(raitenTutiId, kaoTutiId, okyakuSeiKana, okyakuMeiKana, okyakuMeiKanji, L2Constant.TVWL227TConst.KB_ZOKUGARA.Other, 0);
                }
                else
                {
                    // 登録済みの場合
                    // 登録されている顧客情報を元に、続柄「その他」として来店客リストを作成する
                    int result = InsertTVWL227TFromOmotenashiCustomer(raitenTutiId, kaoTutiId, string.Empty, string.Empty, string.Empty, L2Constant.TVWL227TConst.KB_ZOKUGARA.Other);

                    if (result == 0)
                    {
                        // 作成されていない場合
                        // 顧客IDを新規採番し、続柄「その他」として来店客リストを作成
                        InsertTVWL227T(raitenTutiId, kaoTutiId, okyakuSeiKana, okyakuMeiKana, okyakuMeiKanji, L2Constant.TVWL227TConst.KB_ZOKUGARA.Other, 0);
                    }
                }
            }
            else
            {
                // 来店_客リストに既に存在しない場合
                // 来店通知IDから顧客情報(ご本人)を取得
                TVWL010TDTO pCstInfo = GetPrincipalCustomerInfo(raitenTutiId);

                // ご本人が既に顔認証登録済みか判断
                if (pCstInfo.CdKaotoroku != null && pCstInfo.CdKaotoroku != 0)
                {
                    // 顔認証登録済みの場合
                    // 紐づけ対象の顔情報が過去に登録された情報か判断
                    if (kaoTutiHisInfo.CdKaotoroku == 0)
                    {
                        // 未登録の場合
                        // 顧客IDを新規採番し、続柄「その他」として来店客リストを作成
                        InsertTVWL227T(raitenTutiId, kaoTutiId, okyakuSeiKana, okyakuMeiKana, okyakuMeiKanji, L2Constant.TVWL227TConst.KB_ZOKUGARA.Other, 0);
                    }
                    else
                    {
                        // 登録済みの場合
                        // 登録されている顧客情報を元に、続柄「その他」として来店客リストを作成する
                        int result = InsertTVWL227TFromOmotenashiCustomer(raitenTutiId, kaoTutiId, string.Empty, string.Empty, string.Empty, L2Constant.TVWL227TConst.KB_ZOKUGARA.Other);

                        if (result == 0)
                        {
                            // 作成されていない場合
                            // 顧客IDを新規採番し、続柄「その他」として来店客リストを作成
                            InsertTVWL227T(raitenTutiId, kaoTutiId, okyakuSeiKana, okyakuMeiKana, okyakuMeiKanji, L2Constant.TVWL227TConst.KB_ZOKUGARA.Other, 0);
                        }
                    }
                }
                else
                {
                    // 顔認証未登録の場合
                    // ご本人の顧客情報を元に、続柄「ご本人」として来店客リストを作成する
                    InsertTVWL227TFromPrincipal(raitenTutiId, kaoTutiId, L2Constant.TVWL227TConst.KB_ZOKUGARA.Principal);
                }
            }

            // 来店客リストよりおもてなし顧客基本を作成/更新
            InsertOrUpdateOmotenashiCustomer(kaisyaCd, raitenTutiId, kaoTutiId);

            // 来店客リストより顧客関連性を作成/更新
            InsertOrUpdateCustomerRelationship(raitenTutiId, kaoTutiId);

            // 顔通知履歴を更新
            UpdateTVWL226T(kaoTutiId, L2Constant.TVWL226TConst.KB_ZYOUTAI.LinkBefore);

            // 顔通知履歴の更新(同一グループIDの顔画像を非表示する)
            DeleteFacePicSameGroupId(kaoTutiId, kaoTutiHisInfo.CdGroup);

            // 来店チップに紐づけた顧客IDを取得する
            decimal ret = GetCdCstmrFromTVWL227T(raitenTutiId, kaoTutiId);

            return ret;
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
        /// <returns>更新した顧客ID</returns>
        public decimal UpdateFacePicFromVisitChip(string kaisyaCd, string tenpoCd, decimal raitenTutiId, decimal kaoTutiId
            , string okyakuSeiKana, string okyakuMeiKana, string okyakuMeiKanji, string zokugaraKbn)
        {
            // 変更前の来店客リストを取得
            TVWL227TDTO befVisCstListInfo = GetTVWL227T(raitenTutiId, kaoTutiId, string.Empty);

            // 顔通知IDから顔通知履歴を取得
            TVWL226TDTO kaoTutiHisInfo = GetTVWL226T(kaoTutiId);

            // 更新タイプを判断
            UpdateType type = JudgeUpdateType(befVisCstListInfo, zokugaraKbn);

            // 更新タイプにより処理を振り分け
            if (type.Equals(UpdateType.UpdateOtherToPrincipal))
            {
                // その他続柄から本人へ変更
                // 来店通知IDから顧客情報(ご本人)を取得
                TVWL010TDTO pCstInfo = GetPrincipalCustomerInfo(raitenTutiId);

                // ご本人に顔情報が登録されいるか判断
                if (pCstInfo.CdKaotoroku == null || pCstInfo.CdKaotoroku == 0)
                {
                    // 登録されていない場合
                    // 顧客関連性を削除
                    DeleteTVWL013T(raitenTutiId, kaoTutiId);

                    // 続柄変更前の来店_客リストを削除
                    DeleteTVWL227T(raitenTutiId, kaoTutiId);

                    // ご本人の顧客情報を元に、続柄「ご本人」として来店客リストを作成する
                    InsertTVWL227TFromPrincipal(raitenTutiId, kaoTutiId, L2Constant.TVWL227TConst.KB_ZOKUGARA.Principal);
                }
                else
                {
                    // 来店客リストを取得(ご本人)
                    TVWL227TDTO pVisCstListInfo = GetTVWL227T(raitenTutiId, 0, L2Constant.TVWL227TConst.KB_ZOKUGARA.Principal);

                    if (pVisCstListInfo != null)
                    {
                        // ご本人が来店されている場合
                        // 顧客関連性を削除
                        DeleteTVWL013T(raitenTutiId, kaoTutiId);

                        // 続柄変更前の来店_客リストを削除
                        DeleteTVWL227T(raitenTutiId, kaoTutiId);

                        // ご本人の顧客情報を元に、続柄「ご本人」として来店客リストを作成する
                        InsertTVWL227TFromPrincipal(raitenTutiId, kaoTutiId, L2Constant.TVWL227TConst.KB_ZOKUGARA.Principal);
                    }
                    else
                    {
                        // ご本人が来店されていない場合
                        // 旧ご本人の顧客情報を退避する
                        decimal replacementCdCstm = GetReplacementCdCstmr(raitenTutiId, pCstInfo.CdKaotoroku, pCstInfo.CdCstmr);

                        if (replacementCdCstm == 0)
                        {
                            // 取得できない場合、顧客ID新規採番
                            replacementCdCstm = GetCdCstmrFromSeq();

                            // 旧ご本人の顧客情報を引き継ぎ、採番された顧客IDでおもてなし顧客を作成する
                            InsertTVWL010TFromOldPrincipal(replacementCdCstm, decimal.Parse(pCstInfo.CdCstmr.ToString()));
                        }

                        // 顧客関連性を削除
                        DeleteTVWL013T(raitenTutiId, kaoTutiId);

                        // 顧客関連性を作成する
                        // 旧ご本人の顧客情報をその他で作成
                        InsertTVWL013T(raitenTutiId, replacementCdCstm, L2Constant.TVWL227TConst.KB_ZOKUGARA.Other);

                        // 続柄変更前の来店_客リストを削除 
                        DeleteTVWL227T(raitenTutiId, kaoTutiId);

                        // ご本人の顧客情報を元に、続柄「ご本人」として来店客リストを作成する
                        InsertTVWL227TFromPrincipal(raitenTutiId, kaoTutiId, L2Constant.TVWL227TConst.KB_ZOKUGARA.Principal);
                    }
                }

                // おもてなし顧客基本を作成/更新
                InsertOrUpdateOmotenashiCustomer(kaisyaCd, raitenTutiId, kaoTutiId);

                // 顧客関連性を作成/更新
                InsertOrUpdateCustomerRelationship(raitenTutiId, kaoTutiId);
            }
            else if (type.Equals(UpdateType.UpdatePrincipalToOther))
            {
                // 本人からその他続柄へ変更
                // 来店通知IDから顧客情報(ご本人)を取得
                TVWL010TDTO pCstInfo = GetPrincipalCustomerInfo(raitenTutiId);

                // 来店客リストを取得(ご本人)
                TVWL227TDTO pVisCstListInfo = GetTVWL227T(raitenTutiId, 0, L2Constant.TVWL227TConst.KB_ZOKUGARA.Principal);
                      
                // ご本人に顔が登録されいるか判断
                decimal replacementCdCstm;
                if (pCstInfo.CdKaotoroku == null || pCstInfo.CdKaotoroku == 0)
                {
                    // 登録されているいない場合
                    replacementCdCstm = GetCdCstmrFromSeq();
                }
                else
                {
                    // 登録されている場合
                    // 旧ご本人の顧客情報を退避する
                    replacementCdCstm = GetReplacementCdCstmr(raitenTutiId, pCstInfo.CdKaotoroku, pCstInfo.CdCstmr);

                    if (replacementCdCstm == 0)
                    {
                        // 取得できない場合、顧客ID新規採番
                        replacementCdCstm = GetCdCstmrFromSeq();

                        // 旧ご本人の顧客情報を引き継ぎ採番された顧客IDでおもてなし顧客を作成する
                        InsertTVWL010TFromOldPrincipal(replacementCdCstm, decimal.Parse(pCstInfo.CdCstmr.ToString()));
                    }
                }

                // 続柄変更前の来店_客リストを削除 
                DeleteTVWL227T(raitenTutiId, kaoTutiId);

                // 来店客リストを作成
                InsertTVWL227T(raitenTutiId, kaoTutiId, okyakuSeiKana, okyakuMeiKana, okyakuMeiKanji, zokugaraKbn, replacementCdCstm);

                // おもてなし顧客基本を作成/更新
                InsertOrUpdateOmotenashiCustomer(kaisyaCd, raitenTutiId, kaoTutiId);

                // 顧客関連性を作成/更新
                InsertOrUpdateCustomerRelationship(raitenTutiId, kaoTutiId);
            }
            else
            {
                // 続柄変更無し 又は その他続柄からその他続柄へ変更 の場合
                // 変更前の来店_客リストが存在しない場合
                if (befVisCstListInfo == null)
                {
                    if (kaoTutiHisInfo.CdKaotoroku == 0)
                    {
                        // 未登録の場合
                        // 顧客IDを新規採番し、指定された続柄で来店客リストを作成
                        InsertTVWL227T(raitenTutiId, kaoTutiId, okyakuSeiKana, okyakuMeiKana, okyakuMeiKanji, zokugaraKbn, 0);
                    }
                    else
                    {
                        // 登録済みの場合
                        // 登録されている顧客情報を元に、指定された続柄で来店客リストを作成する
                        int result = InsertTVWL227TFromOmotenashiCustomer(raitenTutiId, kaoTutiId, okyakuSeiKana, okyakuMeiKana, okyakuMeiKanji, zokugaraKbn);

                        if (result == 0)
                        {
                            // 作成されていない場合
                            // 顧客IDを新規採番し、続柄「その他」として来店客リストを作成
                            InsertTVWL227T(raitenTutiId, kaoTutiId, okyakuSeiKana, okyakuMeiKana, okyakuMeiKanji, zokugaraKbn, 0);
                        }
                    }
                }
                else
                {
                    // 引数の情報で来店客リストを更新
                    UpdateTVWL227T(raitenTutiId, kaoTutiId, okyakuSeiKana, okyakuMeiKana, okyakuMeiKanji, zokugaraKbn);
                }

                // おもてなし顧客基本を作成/更新
                InsertOrUpdateOmotenashiCustomer(kaisyaCd, raitenTutiId, kaoTutiId);

                // 顧客関連性を作成/更新
                InsertOrUpdateCustomerRelationship(raitenTutiId, kaoTutiId);
            }

            if (befVisCstListInfo == null)
            {
                // 顔通知履歴を更新
                UpdateTVWL226T(kaoTutiId, L2Constant.TVWL226TConst.KB_ZYOUTAI.LinkBefore);

                // 顔通知履歴の更新(同一グループIDの顔画像を非表示する)
                DeleteFacePicSameGroupId(kaoTutiId, kaoTutiHisInfo.CdGroup);
            }

            // 更新した顧客ID
            decimal ret = GetCdCstmrFromTVWL227T(raitenTutiId, kaoTutiId);

            return ret;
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
            if (!IsPrincipal(raitenTutiId, kaoTutiId))
            {
                // 続柄がご本人でない場合
                // 顧客関連性を削除
                DeleteTVWL013T(raitenTutiId, kaoTutiId);
            }

            // 来店_客リストを削除
            DeleteTVWL227T(raitenTutiId, kaoTutiId);

            // 顔通知履歴を取得
            TVWL226TDTO dto = GetTVWL226T(kaoTutiId);

            string kbZyotai = string.Empty;
            if (dto.CdKaotoroku == 0)  
            {
                kbZyotai = L2Constant.TVWL226TConst.KB_ZYOUTAI.New;
            }
            else
            {
                // 顔登録IDが存在する場合は、紐づくおもてなし顧客の有無を判断
                DataTable omtenashiCstDt = GetOmotenashiKokyaku(dto.CdKaotoroku);
                if (omtenashiCstDt == null || omtenashiCstDt.Rows.Count == 0)
                {
                    kbZyotai = L2Constant.TVWL226TConst.KB_ZYOUTAI.New;
                }
                else
                {
                    kbZyotai = L2Constant.TVWL226TConst.KB_ZYOUTAI.Registered;
                }

            }

            // 顔通知履歴を更新
            UpdateTVWL226T(kaoTutiId, kbZyotai);

            return 0;
        }

        /// <summary>
        /// 顔通知履歴のステータスチェック処理
        /// </summary>
        /// <param name="kaoTutiId">顔通知ID</param>
        /// <param name="statusCdList">チェック対象のステータス</param>
        /// <returns>
        /// 引数[kaoTutiId]に該当する顔通知履歴のステータスが
        /// 引数[status]と一致する場合Ture
        /// 上記以外の場合 False
        /// </returns>
        public bool KaoTutiRirekiStatusCheck(decimal kaoTutiId, string[] statusCdList)
        {
            bool ret = false;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" SELECT * ");
                sql.AppendLine("   FROM TVWL226T ");
                sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND CD_KAOTUTI = :CD_KAOTUTI ");
                sql.Append("   AND KB_ZYOUTAI IN (");
                for (int i = 0; i < statusCdList.Length; i++)
                {
                    if (i == 0)
                    {
                        sql.Append("'" + statusCdList[i] + "'");
                    }
                    else
                    {
                        sql.Append(", '" + statusCdList[i] + "'");
                    }
                }
                sql.AppendLine(")");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAOTUTI", kaoTutiId);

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
        /// </summary>
        /// <param name="KaoTutiId">顔通知ID</param>
        /// <param name="isDragRtt">来店通知チップドラッグフラグ</param>
        /// <returns>
        /// 引数[KaoTutiId]に該当する顔通知履歴が
        /// 既に来店通知情報と紐づいている場合Ture
        /// 上記以外の場合 False
        /// </returns>
        public bool KaoInfoAssignCheck(decimal KaoTutiId, bool isDragRtt)
        {
            bool ret = false;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" SELECT T1.* ");
                sql.AppendLine("   FROM TVWL227T T1 ");
                sql.AppendLine("  INNER JOIN TVWL225T T2 ");
                sql.AppendLine("     ON T1.CD_HANBAITEN = T2.CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_RTT = T2.CD_RTT ");
                sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_KAOTUTI = :CD_KAOTUTI ");
                sql.AppendLine("    AND T2.DT_KENTI BETWEEN :DT_KENTI_ST AND :DT_KENTI_ED "); 

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAOTUTI", KaoTutiId);
                command.Add(":DT_KENTI_ST", DateTime.Today);
                command.Add(":DT_KENTI_ED", DateTime.Today.AddDays(1).AddSeconds(-1));

                // 実行
                DataTable dt = new DataTable();
                this.Fill(dt, command);

                // 来店チップドラッグ時は必ず1つの来店チップに紐づいているので行数をフラグで判定
                if (dt.Rows.Count > (isDragRtt ? 1 : 0))
                {
                    ret = true;
                }
            }

            return ret;
        }

        /// <summary>
        /// 来店客リストの存在チェック
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="KaoTutiId">顔通知ID</param>
        public bool ExistRaitenKyakuList(decimal raitenTutiId, decimal KaoTutiId)
        {
            bool ret = false;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" SELECT * ");
                sql.AppendLine("   FROM TVWL227T ");
                sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND CD_RTT = :CD_RTT ");
                sql.AppendLine("    AND CD_KAOTUTI = :CD_KAOTUTI ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_RTT", raitenTutiId);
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

        /// <summary>
        /// 来店客リストを取得
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <returns></returns>
        public DataTable GetRaitenKyakuList(decimal raitenTutiId)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT * ");
                sql.AppendLine("   FROM TVWL227T ");
                sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND CD_RTT = :CD_RTT ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_RTT", raitenTutiId);

                this.Fill(dt, command);
            }
            return dt;
        }

        /// <summary>
        /// 顔画像の削除処理
        /// </summary>
        /// <param name="cdKaoTuti">顔通知ID</param>
        /// <returns></returns>
        public void FacePicDelete(decimal cdKaoTuti)
        {
            // 顔通知IDから顔通知履歴を取得
            var kaoTutiHisInfo = GetTVWL226T(cdKaoTuti);

            // 顔通知履歴を更新(削除)
            UpdateTVWL226T(cdKaoTuti, L2Constant.TVWL226TConst.KB_ZYOUTAI.Delete);

            // 顔通知履歴の更新(同一グループIDの顔画像を非表示する)
            DeleteFacePicSameGroupId(cdKaoTuti, kaoTutiHisInfo.CdGroup);
        }

        /// <summary>
        /// 顔画像の非通知処理
        /// </summary>
        /// <param name="cdKaoTuti">顔通知ID</param>
        /// <returns></returns>
        public void FacePicNonNotification(decimal cdKaoTuti)
        {
            // 顔通知IDから顔通知履歴を取得
            var kaoTutiHisInfo = GetTVWL226T(cdKaoTuti);

            // 顔通知履歴を更新(非通知)
            UpdateTVWL226T(cdKaoTuti, L2Constant.TVWL226TConst.KB_ZYOUTAI.NonNotify);

            // 顔非通知履歴を作成
            CreateTVWL229T(cdKaoTuti);

            // 顔通知履歴の更新(同一グループIDの顔画像を非表示する)
            DeleteFacePicSameGroupId(cdKaoTuti, kaoTutiHisInfo.CdGroup);
        }

        /// <summary>
        /// 未紐付け顔画像情報取得リスト
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="stData">取得開始日時</param>
        /// <param name="edDate">取得終了日時</param>
        /// <param name="excludedCameraList">除外カメラコードリスト</param>
        /// <returns></returns>
        public DataTable GetUnLinkedFaceInfoList(string kaisyaCd, string tenpoCd, DateTime stData, DateTime edDate,
            string[] excludedCameraList, int rows)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" WITH LAST_TAITEN_PER_GROUP AS ( ");
                sql.AppendLine("   SELECT ");
                sql.AppendLine("       T5.CD_GROUP ");
                sql.AppendLine("     , MAX(T3.DT_TAITEN) AS LAST_TAITEN ");
                sql.AppendLine("   FROM TVWL225T T3 ");
                sql.AppendLine("   JOIN TVWL227T T4 ");
                sql.AppendLine("     ON T4.CD_RTT     = T3.CD_RTT ");
                sql.AppendLine("   JOIN TVWL226T T5 ");
                sql.AppendLine("     ON T5.CD_KAOTUTI = T4.CD_KAOTUTI ");
                sql.AppendLine("   WHERE T3.CD_HANBAITEN  = :CD_HANBAITEN ");
                sql.AppendLine("     AND T3.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("     AND T3.CD_TENPO  = :CD_TENPO ");
                sql.AppendLine("   GROUP BY T5.CD_GROUP ");
                sql.AppendLine(" ), ");
                sql.AppendLine(" KAOTUTI AS ( ");
                sql.AppendLine("     SELECT T1.CD_HANBAITEN ");
                sql.AppendLine("          , T1.CD_KAOTUTI ");
                sql.AppendLine("          , T1.CD_KAOTOROKU ");
                sql.AppendLine("          , T1.MJ_SSKAOIMG ");
                sql.AppendLine("          , T1.MJ_SKAOIMG ");
                sql.AppendLine("          , T1.MJ_LKAOIMG ");
                sql.AppendLine("          , T1.KB_ZYOUTAI ");
                sql.AppendLine("          , T1.DT_KAOTUTI ");
                sql.AppendLine("          , T1.CD_GROUP ");
                sql.AppendLine("          , T1.CD_KCAMERA ");
                sql.AppendLine("          , CASE WHEN T2.NO_COUNT > 1 THEN '1' ");
                sql.AppendLine("                 ELSE '0' ");
                sql.AppendLine("            END AS FG_GROUPING ");
                sql.AppendLine("       FROM TVWL226T T1 ");
                sql.AppendLine("      INNER JOIN ( ");
                sql.AppendLine("             SELECT CD_HANBAITEN ");
                sql.AppendLine("                  , T.CD_KAOTUTI ");
                sql.AppendLine("                  , RANK() OVER(PARTITION BY T.CD_GROUP ORDER BY CASE WHEN T.FG_YUUSEN = '1' THEN 1 ELSE 0 END DESC, T.DT_KAOTUTI DESC, T.CD_KAOTUTI DESC) AS SORT_ODR ");
                sql.AppendLine("                  , COUNT(*) OVER(PARTITION BY T.CD_GROUP) AS NO_COUNT ");
                sql.AppendLine("               FROM TVWL226T T ");
                sql.AppendLine("               LEFT JOIN LAST_TAITEN_PER_GROUP LG ");
                sql.AppendLine("                ON LG.CD_GROUP = T.CD_GROUP ");
                sql.AppendLine("              WHERE T.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("                AND T.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("                AND T.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("                AND T.KB_ZYOUTAI IN (:KB_ZYOUTAI_0, :KB_ZYOUTAI_4) ");
                sql.AppendLine("                AND T.KB_SAKUJYO = :KB_SAKUJYO ");
                sql.AppendLine("                AND T.DT_KAOTUTI >= :DT_KAOTUTI_ST ");
                sql.AppendLine("                AND (LG.LAST_TAITEN IS NULL OR T.DT_KAOTUTI > LG.LAST_TAITEN) ");
                sql.AppendLine("          ) T2 ");
                sql.AppendLine("         ON T1.CD_HANBAITEN = T2.CD_HANBAITEN ");
                sql.AppendLine("        AND T1.CD_KAOTUTI = T2.CD_KAOTUTI ");
                sql.AppendLine("      WHERE T2.SORT_ODR = 1  ");
                sql.AppendLine(" ) ");
                sql.AppendLine(" SELECT T1.CD_KAOTUTI ");
                sql.AppendLine("      , T1.CD_KAOTOROKU ");
                sql.AppendLine("      , T1.MJ_SSKAOIMG ");
                sql.AppendLine("      , T1.MJ_SKAOIMG ");
                sql.AppendLine("      , T1.MJ_LKAOIMG ");
                sql.AppendLine("      , T1.KB_ZYOUTAI ");
                sql.AppendLine("      , T1.DT_KAOTUTI ");
                sql.AppendLine("      , T1.CD_GROUP ");
                sql.AppendLine("      , T1.FG_GROUPING ");
                sql.AppendLine("   FROM KAOTUTI T1 ");
                sql.AppendLine("  WHERE NOT EXISTS ( ");
                sql.AppendLine("     SELECT 1 ");
                sql.AppendLine("       FROM TVWL225T T3 ");
                sql.AppendLine("      INNER JOIN TVWL227T T4 ");
                sql.AppendLine("         ON T4.CD_HANBAITEN = T3.CD_HANBAITEN ");
                sql.AppendLine("        AND T4.CD_RTT = T3.CD_RTT ");
                sql.AppendLine("      INNER JOIN TVWL226T T5 ");
                sql.AppendLine("         ON T5.CD_HANBAITEN = T4.CD_HANBAITEN ");
                sql.AppendLine("        AND T5.CD_KAOTUTI = T4.CD_KAOTUTI ");
                sql.AppendLine("      WHERE T3.CD_HANBAITEN = T1.CD_HANBAITEN ");
                sql.AppendLine("        AND T3.DT_KENTI BETWEEN :DT_KENTI_ST AND :DT_KENTI_ED ");
                sql.AppendLine("        AND T3.CD_UKEST IN(:CD_UKEST_00, :CD_UKEST_10, :CD_UKEST_20, :CD_UKEST_30) ");
                sql.AppendLine("        AND T1.CD_GROUP = T5.CD_GROUP ");
                sql.AppendLine("        OR T1.DT_KAOTUTI BETWEEN T3.DT_UKETSIKE AND T3.DT_TAITEN ");
                sql.AppendLine("  ) ");
                sql.AppendLine(CreateConditionsFaceCamera(excludedCameraList, "T1"));
                sql.AppendLine("  ORDER BY T1.DT_KAOTUTI DESC ");
                sql.AppendLine("         , T1.CD_KAOTUTI DESC ");
                sql.AppendLine("  FETCH FIRST "+rows+" ROWS ONLY ");
                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd.PadRight(3, ' '));
                command.Add(":KB_ZYOUTAI_0", L2Constant.TVWL226TConst.KB_ZYOUTAI.New);
                command.Add(":KB_ZYOUTAI_4", L2Constant.TVWL226TConst.KB_ZYOUTAI.Registered);
                command.Add(":DT_KAOTUTI_ST", stData);
                command.Add(":KB_SAKUJYO", L2Constant.TVWL226TConst.KB_SAKUJYO.UnDelete);

                command.Add(":DT_KENTI_ST", DateTime.Today);
                command.Add(":DT_KENTI_ED", DateTime.Today.AddDays(1).AddSeconds(-1));
                command.Add(":CD_UKEST_00", L2Constant.TVWL225TConst.CD_UKEST.Untreated);
                command.Add(":CD_UKEST_10", L2Constant.TVWL225TConst.CD_UKEST.Welcome);
                command.Add(":CD_UKEST_20", L2Constant.TVWL225TConst.CD_UKEST.WatchReceptioComplete);
                command.Add(":CD_UKEST_30", L2Constant.TVWL225TConst.CD_UKEST.ReceptionComplete);
                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// 来店通知に紐づく来店_客リストを削除する
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>処理結果</returns>
        public int AllDeleteVisitCustomerList(decimal cdRtt)
        {
            int ret;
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

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_RTT", cdRtt);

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
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="cdKaoTuti">顔通知ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="kbZokugara">続柄区分</param>
        /// <returns></returns>
        public int CreateVisitCustomer(decimal cdRtt, decimal cdKaoTuti, decimal cdCstmr, string kbZokugara)
        {
            int ret;
            try
            {
                // 顧客IDが未指定の場合は新規採番
                decimal cstId = cdCstmr == 0 ? GetCdCstmrFromSeq() : cdCstmr;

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
                    command.Add(":CD_RTT", cdRtt);
                    command.Add(":CD_KAOTUTI", cdKaoTuti);
                    command.Add(":CD_CSTMR", cstId);
                    command.Add(":KB_ZOKUGARA", kbZokugara);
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
        /// 来店通知に紐づく顔画像情報を取得する
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>来店通知に紐づく顔画像情報</returns>
        public DataTable GetLinkedFaceInfoList(decimal cdRtt)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT T1.CD_RTT ");
                sql.AppendLine("      , T1.CD_KAOTUTI ");
                sql.AppendLine("      , T1.CD_CSTMR ");
                sql.AppendLine("      , T1.KB_ZOKUGARA ");
                sql.AppendLine("      , T1.MJ_SSKAOIMG ");
                sql.AppendLine("      , T1.MJ_SKAOIMG ");
                sql.AppendLine("      , T1.MJ_LKAOIMG ");
                sql.AppendLine("      , T1.CD_GROUP ");
                sql.AppendLine("      , T3.KB_THUYO ");
                //sql.AppendLine("      , T1.FG_ICON ");
                sql.AppendLine("   FROM TVWL241V T1 ");
                sql.AppendLine("   LEFT JOIN TVWL301T T3 ");
                sql.AppendLine("     ON T1.CD_HANBAITEN = T3.CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_CSTMR = T3.CD_CSTMR ");
                sql.AppendLine("    AND T1.CD_KAISYA = T3.CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_TENPO = T3.CD_TENPO ");
                sql.AppendLine("    AND T3.DD_RAITEN = TO_CHAR(SYSDATE, 'yyyy-mm-dd') ");
                sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_RTT = :CD_RTT ");
                sql.AppendLine("  ORDER BY ");
                sql.AppendLine("        T1.KB_ZOKUGARA ");
                sql.AppendLine("      , T1.CD_CSTMR "); 

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_RTT", cdRtt);

                this.Fill(dt, command);
            }
            return dt;
        }

        /// <summary>
        /// 顔通知履歴を更新する。
        /// </summary>
        /// <param name="cdKaoTuti">顔通知ID</param>
        /// <param name="kbZyoutai">状態区分</param>
        /// <returns></returns>
        public int UpdateFaceNotificationHistory(decimal cdKaoTuti, string kbZyoutai)
        {
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();

                    sql.AppendLine(" UPDATE TVWL226T ");
                    sql.AppendLine("    SET KB_ZYOUTAI = :KB_ZYOUTAI ");
                    sql.AppendLine("      , DT_KOSIN = SYSDATE ");
                    sql.AppendLine("      , CD_KSNSYA = :CD_KSNSYA ");
                    sql.AppendLine("      , CD_KSNKINO = :CD_KSNKINO ");
                    sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                    sql.AppendLine("    AND CD_KAOTUTI = :CD_KAOTUTI ");

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":KB_ZYOUTAI", kbZyoutai);
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_KSNKINO", this.ProgramId);
                    command.Add(":CD_KAOTUTI", cdKaoTuti);

                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL226T Update Error", ex);
            }
            return ret;
        }

        /// <summary>
        /// 同一グループIDの顔画像を削除(非表示)する
        /// </summary>
        /// <param name="cdKaotuti">顔通知ID</param>
        /// <param name="cdGroup">グループID</param>
        /// <returns></returns>
        public int DeleteFacePicSameGroupId(decimal cdKaotuti, decimal cdGroup)
        {
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();

                    sql.AppendLine(" UPDATE TVWL226T T1 ");
                    sql.AppendLine("    SET T1.KB_ZYOUTAI = :KB_ZYOUTAI_5 ");
                    sql.AppendLine("      , T1.DT_KOSIN = SYSDATE ");
                    sql.AppendLine("      , T1.CD_KSNSYA = :CD_KSNSYA ");
                    sql.AppendLine("      , T1.CD_KSNKINO = :CD_KSNKINO ");
                    sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                    sql.AppendLine("    AND T1.CD_GROUP = :CD_GROUP ");
                    sql.AppendLine("    AND TO_CHAR(T1.DT_KAOTUTI,'yyyymmdd') = TO_CHAR(SYSDATE,'yyyymmdd')  ");
                    sql.AppendLine("    AND T1.CD_KAOTUTI <> :CD_KAOTUTI ");
                    sql.AppendLine("    AND T1.KB_ZYOUTAI IN(:KB_ZYOUTAI_0, :KB_ZYOUTAI_4) ");

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":KB_ZYOUTAI_5", L2Constant.TVWL226TConst.KB_ZYOUTAI.SameGroupProcessed);
                    command.Add(":KB_ZYOUTAI_0", L2Constant.TVWL226TConst.KB_ZYOUTAI.New);
                    command.Add(":KB_ZYOUTAI_4", L2Constant.TVWL226TConst.KB_ZYOUTAI.Registered);
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_KSNKINO", this.ProgramId);
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_GROUP", cdGroup);
                    command.Add(":CD_KAOTUTI", cdKaotuti);

                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                // おもてなし-1204 sh.ka 2019/08/28 START
                //throw new ApplicationException("TVWL226T Update Error", ex);
                throw new ApplicationException("TVWL226T Update Error " + string.Format("<cdKaotuti:{0},cdGroup:{1}>", cdKaotuti, cdGroup), ex);
                // おもてなし-1204 sh.ka 2019/08/28 END
            }
            return ret;
        }

        /// <summary>
        /// 顔通知履歴情報を取得
        /// </summary>
        /// <param name="cdKaotuti">顔通知ID</param>
        /// <returns></returns>
        public TVWL226TDTO GetFaceNotificationHistory(decimal cdKaotuti)
        {
            TVWL226TDTO dto = new TVWL226TDTO();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" SELECT * ");
                sql.AppendLine("   FROM TVWL226T T1 ");
                sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_KAOTUTI = :CD_KAOTUTI ");

                command.CommandText = sql.ToString();
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAOTUTI", cdKaotuti);

                DataTable dt = new DataTable();
                dto.CdKaotuti = cdKaotuti;
                this.Fill(dt, command);
                dto = SetTVWL226T(dt, dto);
            }

            return dto;
        }

        /// <summary>
        /// アバター用の固定アイコンを取得します
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        public DataTable GetAvatarIconList(string kaisyaCd, string tenpoCd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT * ");
                sql.AppendLine("   FROM TVWL233M T1 ");
                sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("    AND T1.FG_AVAICON = :FG_AVAICON ");
                sql.AppendLine("    AND T1.FG_SIYOU = :FG_SIYOU ");
                sql.AppendLine("  ORDER BY T1.NO_DISPODR "); 

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd.PadRight(3, ' '));
                command.Add(":FG_AVAICON", L2Constant.TVWL233MConst.FG_AVAICON.Use);
                command.Add(":FG_SIYOU", L2Constant.TVWL233MConst.FG_SIYOU.Use);

                this.Fill(dt, command);
            }
            return dt;
        }

        /// <summary>
        /// 顔通知情報の紐づけチェック
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cdKaotuti">顔通知ID</param>
        /// <returns>
        /// 引数[KaoTutiId]に該当する顔アイコンマスタに
        /// 存在する場合 Ture
        /// 上記以外の場合 False
        /// </returns>
        public bool IsAvatarIcon(string kaisyaCd, string tenpoCd, decimal cdKaotuti)
        {
            bool ret = false;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT * ");
                sql.AppendLine("   FROM TVWL233M T1 ");
                sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("    AND T1.CD_KAOTUTI = :CD_KAOTUTI "); 

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd.PadRight(3, ' '));
                command.Add(":CD_KAOTUTI", cdKaotuti);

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
        /// 顔グループを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cdGroup">グループID</param>
        /// <returns>顔情報</returns>
        public DataTable GetFaceInfoListByGroupId(string kaisyaCd, string tenpoCd, string cdGroup)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" WITH LAST_TAITEN AS (  ");
                sql.AppendLine("     SELECT ");
                sql.AppendLine("         MAX(DT_TAITEN) AS DT_TAITEN  ");
                sql.AppendLine("     FROM ");
                sql.AppendLine("         TVWL225T  ");
                sql.AppendLine("     WHERE ");
                sql.AppendLine("         CD_CSTMR IN (  ");
                sql.AppendLine("             SELECT ");
                sql.AppendLine("                 CD_CSTMR  ");
                sql.AppendLine("             FROM ");
                sql.AppendLine("                 TVWL227T  ");
                sql.AppendLine("             WHERE ");
                sql.AppendLine("                 CD_KAOTUTI IN (  ");
                sql.AppendLine("                     SELECT ");
                sql.AppendLine("                         CD_KAOTUTI  ");
                sql.AppendLine("                     FROM ");
                sql.AppendLine("                         TVWL226T  ");
                sql.AppendLine("                     WHERE ");
                sql.AppendLine("                         CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("                         AND CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("                         AND CD_TENPO = :CD_TENPO  ");
                sql.AppendLine("                         AND DT_KAOTUTI BETWEEN :DT_KAOTUTI_ST AND :DT_KAOTUTI_ED ");
                sql.AppendLine("                         AND KB_SAKUJYO = :KB_SAKUJYO  ");
                sql.AppendLine("                         AND CD_GROUP = :CD_GROUP ");
                sql.AppendLine("                 ) ");
                sql.AppendLine("         ) ");
                sql.AppendLine(" )  ");
                sql.AppendLine(" SELECT *  ");
                sql.AppendLine("   FROM ( ");
                sql.AppendLine("     SELECT T1.CD_KAOTUTI ");
                sql.AppendLine("          , T1.MJ_SKAOIMG ");
                sql.AppendLine("          , T1.MJ_LKAOIMG ");
                sql.AppendLine("          , T1.DT_KAOTUTI ");
                sql.AppendLine("          , T1.CD_GROUP ");
                sql.AppendLine("          , T1.CD_KCAMERA ");
                sql.AppendLine("       FROM TVWL226T T1 ");
                sql.AppendLine("            CROSS JOIN LAST_TAITEN LT ");
                sql.AppendLine("      WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("        AND T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("        AND T1.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("        AND DT_KAOTUTI BETWEEN :DT_KAOTUTI_ST AND :DT_KAOTUTI_ED ");
                sql.AppendLine("        AND T1.KB_SAKUJYO = :KB_SAKUJYO ");
                sql.AppendLine("        AND T1.CD_GROUP = :CD_GROUP ");
                sql.AppendLine("        AND (  ");
                sql.AppendLine("            LT.DT_TAITEN IS NULL  ");
                sql.AppendLine("            OR T1.DT_KAOTUTI > LT.DT_TAITEN ");
                sql.AppendLine("        )  ");
                sql.AppendLine("      ORDER BY T1.DT_KAOTUTI DESC ");
                sql.AppendLine("             , T1.CD_KAOTUTI ");
                sql.AppendLine("  ) WHERE ROWNUM <= 5 ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd.PadRight(3, ' '));
                command.Add(":DT_KAOTUTI_ST", DateTime.Today);
                command.Add(":DT_KAOTUTI_ED", DateTime.Today.AddDays(1).AddSeconds(-1));
                command.Add(":KB_SAKUJYO", L2Constant.TVWL226TConst.KB_SAKUJYO.UnDelete);
                command.Add(":CD_GROUP", cdGroup);

                this.Fill(dt, command);
            }
            return dt;
        }

        /// <summary>
        /// 対象のグループの顔画像優先表示設定を解除する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cdGroup">グループID</param>
        /// <returns></returns>
        public int ClearPrioritySetting(string kaisyaCd, string tenpoCd, decimal cdGroup)
        {
            var ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    var sql = new StringBuilder();
                    sql.AppendLine(" UPDATE TVWL226T T1 ");
                    sql.AppendLine("    SET T1.FG_YUUSEN = :FG_YUUSEN_0 ");
                    sql.AppendLine("      , T1.DT_KOSIN = SYSDATE ");
                    sql.AppendLine("      , T1.CD_KSNSYA = :CD_KSNSYA ");
                    sql.AppendLine("      , T1.CD_KSNKINO = :CD_KSNKINO ");
                    sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                    sql.AppendLine("    AND T1.CD_KAISYA = :CD_KAISYA ");
                    sql.AppendLine("    AND T1.CD_TENPO = :CD_TENPO ");
                    sql.AppendLine("    AND T1.DT_KAOTUTI BETWEEN :DT_KAOTUTI_ST AND :DT_KAOTUTI_ED ");
                    sql.AppendLine("    AND T1.CD_GROUP = :CD_GROUP ");
                    sql.AppendLine("    AND T1.FG_YUUSEN = :FG_YUUSEN_1 ");

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":FG_YUUSEN_0", L2Constant.TVWL226TConst.FG_YUUSEN.NotPrioritize);
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_KSNKINO", this.ProgramId);
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_KAISYA", kaisyaCd);
                    command.Add(":CD_TENPO", tenpoCd);
                    command.Add(":DT_KAOTUTI_ST", DateTime.Today);
                    command.Add(":DT_KAOTUTI_ED", DateTime.Today.AddDays(1).AddSeconds(-1));
                    command.Add(":CD_GROUP", cdGroup);
                    command.Add(":FG_YUUSEN_1", L2Constant.TVWL226TConst.FG_YUUSEN.Prioritize);

                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL226T Update Error", ex);
            }
            return ret;
        }

        /// <summary>
        /// 顔画像優先表示設定を更新
        /// </summary>
        /// <param name="cdKaotuti">顔通知ID</param>
        /// <param name="fgYuusen">優先表示フラグ</param>
        /// <returns></returns>
        public int SetPrioritySetting(decimal cdKaotuti, string fgYuusen)
        {
            var ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    var sql = new StringBuilder();
                    sql.AppendLine(" UPDATE TVWL226T T1 ");
                    sql.AppendLine("    SET T1.FG_YUUSEN = :FG_YUUSEN ");
                    sql.AppendLine("      , T1.DT_KOSIN = SYSDATE ");
                    sql.AppendLine("      , T1.CD_KSNSYA = :CD_KSNSYA ");
                    sql.AppendLine("      , T1.CD_KSNKINO = :CD_KSNKINO ");
                    sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                    sql.AppendLine("    AND T1.CD_KAOTUTI = :CD_KAOTUTI ");

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":FG_YUUSEN", fgYuusen);
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_KSNKINO", this.ProgramId);
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_KAOTUTI", cdKaotuti);

                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL226T Update Error", ex);
            }
            return ret;
        }

        /// <summary>
        /// おもてなし顧客基本の顔関連情報更新
        /// </summary>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdKaotoroku">顔登録ID</param>
        /// <param name="mjSkaoimg">顔画像パス(S)</param>
        /// <param name="mjLkaoimg">顔画像パス(L)</param>
        /// <param name="mjSskaoimg">顔画像パス(SS)</param>
        /// <returns></returns>
        public int UpdateOmotenashiCustomerFaceInfo(decimal cdCstmr, decimal cdKaotoroku, string mjSkaoimg, string mjLkaoimg, string mjSskaoimg)
        {
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    //SQL構築
                    StringBuilder sql = new StringBuilder();

                    sql.AppendLine(" UPDATE TVWL010T ");
                    sql.AppendLine("    SET CD_KAOTOROKU = :CD_KAOTOROKU ");
                    sql.AppendLine("      , MJ_SKAOIMG = :MJ_SKAOIMG ");
                    sql.AppendLine("      , MJ_LKAOIMG = :MJ_LKAOIMG ");
                    sql.AppendLine("      , DT_KOSIN = SYSDATE ");
                    sql.AppendLine("      , CD_KSNSYA = :CD_KSNSYA ");
                    sql.AppendLine("      , CD_KSNKINO = :CD_KSNKINO ");
                    sql.AppendLine("      , MJ_SSKAOIMG = :MJ_SSKAOIMG");
                    sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                    sql.AppendLine("    AND CD_CSTMR = :CD_CSTMR ");

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":CD_KAOTOROKU", cdKaotoroku);
                    command.Add(":MJ_SKAOIMG", mjSkaoimg);
                    command.Add(":MJ_LKAOIMG", mjLkaoimg);
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_KSNKINO", this.ProgramId);
                    command.Add(":MJ_SSKAOIMG", mjSskaoimg);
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
        /// 顧客関連顔情報
        /// </summary>
        /// <param name="kaoTourokuId">顔登録ID</param>
        /// <returns>顧客顔情報</returns>
        public DataTable GetKokyakuKanrenKaoInfo(decimal kaoTourokuId)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sb = new StringBuilder();

                sb.AppendLine(" SELECT ");
                sb.AppendLine("    CD_KAOTUTI ");
                sb.AppendLine("    , CD_CSTMR ");
                sb.AppendLine("    , CD_KAOTOROKU ");
                sb.AppendLine("    , KB_ZOKUGARA ");
                sb.AppendLine("    , DT_SAKUSEI ");
                sb.AppendLine("    , DT_KOSIN ");
                sb.AppendLine("    , CD_SKSISYA ");
                sb.AppendLine("    , CD_KSNSYA ");
                sb.AppendLine("    , CD_SKSIKINO ");
                sb.AppendLine("    , CD_KSNKINO ");
                sb.AppendLine(" FROM ");
                sb.AppendLine("    TVWL246T ");
                sb.AppendLine("  WHERE ");
                sb.AppendLine("        CD_HANBAITEN = :CD_HANBAITEN ");
                sb.AppendLine("    AND CD_KAOTOROKU = :CD_KAOTOROKU ");

                command.CommandText = sb.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAOTOROKU", kaoTourokuId);

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// 顧客関連顔情報マージ
        /// </summary>
        /// <param name="IdkaoTuti">顔通知ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="IdkaoTouroku">顔登録ID</param>
        /// <param name="kbZokugara">続柄区分</param>
        /// <returns>顧客顔情報</returns>
        public int MergeKokyakuKanrenKaoInfo(decimal IdkaoTuti, decimal cdCstmr, decimal IdkaoTouroku, string kbZokugara)
        {
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    //SQL構築
                    StringBuilder sb = new StringBuilder();

                    sb.AppendLine("MERGE INTO TVWL246T");
                    sb.AppendLine("USING DUAL");
                    sb.AppendLine("ON (TVWL246T.CD_HANBAITEN = :CD_HANBAITEN");
                    sb.AppendLine("AND TVWL246T.CD_KAOTUTI = :CD_KAOTUTI)");
                    sb.AppendLine("WHEN MATCHED THEN");
                    sb.AppendLine("  UPDATE");
                    sb.AppendLine("  SET");
                    sb.AppendLine("    KB_ZOKUGARA = :KB_ZOKUGARA");
                    sb.AppendLine("    , DT_KOSIN = SYSDATE");
                    sb.AppendLine("    , CD_KSNSYA = :CD_KSNSYA");
                    sb.AppendLine("    , CD_KSNKINO = :CD_KSNKINO");
                    sb.AppendLine("WHEN NOT MATCHED THEN");
                    sb.AppendLine("  INSERT");
                    sb.AppendLine("(");
                    sb.AppendLine("    CD_HANBAITEN");
                    sb.AppendLine("    , CD_KAOTUTI");
                    sb.AppendLine("    , CD_CSTMR");
                    sb.AppendLine("    , CD_KAOTOROKU");
                    sb.AppendLine("    , KB_ZOKUGARA");
                    sb.AppendLine("    , DT_SAKUSEI");
                    sb.AppendLine("    , DT_KOSIN");
                    sb.AppendLine("    , CD_SKSISYA");
                    sb.AppendLine("    , CD_KSNSYA");
                    sb.AppendLine("    , CD_SKSIKINO");
                    sb.AppendLine("    , CD_KSNKINO");
                    sb.AppendLine(")");
                    sb.AppendLine("  VALUES (");
                    sb.AppendLine("    :CD_HANBAITEN");
                    sb.AppendLine("    , :CD_KAOTUTI");
                    sb.AppendLine("    , :CD_CSTMR");
                    sb.AppendLine("    , :CD_KAOTOROKU");
                    sb.AppendLine("    , :KB_ZOKUGARA");
                    sb.AppendLine("    , SYSDATE");
                    sb.AppendLine("    , SYSDATE");
                    sb.AppendLine("    , :CD_SKSISYA");
                    sb.AppendLine("    , :CD_KSNSYA");
                    sb.AppendLine("    , :CD_SKSIKINO");
                    sb.AppendLine("    , :CD_KSNKINO");
                    sb.AppendLine(")");

                    command.CommandText = sb.ToString();

                    // パラメータ構築
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_KAOTUTI", IdkaoTuti);
                    command.Add(":CD_CSTMR", cdCstmr);
                    command.Add(":CD_KAOTOROKU", IdkaoTouroku);
                    command.Add(":KB_ZOKUGARA", kbZokugara);
                    command.Add(":CD_SKSISYA", this.UserId);
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_SKSIKINO", this.ProgramId);
                    command.Add(":CD_KSNKINO", this.ProgramId);
                    
                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL246T Merge Error", ex);
            }
            return ret;            
        }

        /// <summary>
        /// 顧客関連顔情報削除
        /// </summary>
        /// <param name="cdCstmr">顔通知ID</param>
        /// <param name="cdKaotoroku">顔通知ID</param>
        /// <returns></returns>
        public int DeleteKokyakuKanrenKaoInfo(decimal cdCstmr, decimal cdKaotoroku)
        {
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    //SQL構築
                    StringBuilder sql = new StringBuilder();

                    sql.AppendLine(" DELETE ");
                    sql.AppendLine(" FROM ");
                    sql.AppendLine("    TVWL246T ");
                    sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                    sql.AppendLine("    AND CD_CSTMR = :CD_CSTMR ");
                    sql.AppendLine("    AND CD_KAOTOROKU = :CD_KAOTOROKU");

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_CSTMR", cdCstmr);
                    command.Add(":CD_KAOTOROKU", cdKaotoroku);

                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL246T Delete Error", ex);
            }
            return ret;
        }
        #endregion

        #region 非公開関数

        /// <summary>
        /// 顧客IDをシーケンスより採番し取得
        /// </summary>
        /// <returns>顧客ID</returns>
        private decimal GetCdCstmrFromSeq()
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT TVWL010S.NEXTVAL AS CD_CSTMR ");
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
                    cdCstmr = Convert.ToDecimal(dt.Rows[0]["CD_CSTMR"]);
                }
                catch (Exception)
                {
                    cdCstmr = 0;
                }
            }

            return cdCstmr;
        }

        /// <summary>
        /// 来店_客リストの存在有無を判定
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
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
                sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND CD_RTT = :CD_RTT ");
                //sql.AppendLine("    AND KB_ZOKUGARA = :KB_ZOKUGARA ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_RTT", raitenTutiId);
                //command.Add(":KB_ZOKUGARA", L2Constant.TVWL227TConst.KB_ZOKUGARA.Principal);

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
        /// 顔通知履歴情報を取得
        /// </summary>
        /// <param name="KaoTutiId"></param>
        /// <returns></returns>
        private TVWL226TDTO GetTVWL226T(decimal KaoTutiId)
        {
            TVWL226TDTO dto = new TVWL226TDTO();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" SELECT * ");
                sql.AppendLine("   FROM TVWL226T T1 ");
                sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_KAOTUTI = :CD_KAOTUTI ");

                command.CommandText = sql.ToString();
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAOTUTI", KaoTutiId);

                DataTable dt = new DataTable();
                this.Fill(dt, command);
                dto.CdKaotuti = KaoTutiId;
                dto = SetTVWL226T(dt, dto);
            }

            return dto;
        }

        /// <summary>
        /// 更新タイプの判断
        /// </summary>
        /// <param name="visCstListInfo">来店_客リストDTO</param>
        /// <param name="zokugaraKbn">変更後の続柄</param>
        /// <returns>更新タイプ</returns>
        private UpdateType JudgeUpdateType(TVWL227TDTO visCstListInfo, string zokugaraKbn)
        {
            // 続柄更新タイプの判断
            UpdateType type;

            // 来店客リストの存在有無
            if (visCstListInfo == null)
            {
                // 来店客リストが存在しない場合
                if (L2Constant.TVWL227TConst.KB_ZOKUGARA.Principal.Equals(zokugaraKbn))
                {
                    // 指定された続柄が「ご本人」の場合
                    // その他続柄から本人へ変更
                    type = UpdateType.UpdateOtherToPrincipal;
                }
                else
                {
                    // 指定された続柄が「ご本人」以外の場合
                    // その他続柄からその他続柄へ変更
                    type = UpdateType.UpdateOtherToOther;
                }
            }
            else
            {
                // 来店客リストが存在する
                // 変更前の続柄
                string befZokugara = visCstListInfo.KbZokugara;
                if (befZokugara == zokugaraKbn)
                {
                    // 続柄変更無しの場合
                    // 続柄変更無し
                    type = UpdateType.UpdateNotChange;
                }
                else if (!L2Constant.TVWL227TConst.KB_ZOKUGARA.Principal.Equals(befZokugara) &&
                    L2Constant.TVWL227TConst.KB_ZOKUGARA.Principal.Equals(zokugaraKbn))
                {
                    // その他続柄から本人へ変更
                    type = UpdateType.UpdateOtherToPrincipal;
                }
                else if (L2Constant.TVWL227TConst.KB_ZOKUGARA.Principal.Equals(befZokugara) && 
                    !L2Constant.TVWL227TConst.KB_ZOKUGARA.Principal.Equals(zokugaraKbn))
                {
                    // 本人からその他続柄へ変更
                    type = UpdateType.UpdatePrincipalToOther;
                }
                else
                {
                    // その他続柄からその他続柄へ変更
                    type = UpdateType.UpdateOtherToOther;
                }

            }
            return type;
        }

        /// <summary>
        /// おもてなし_顧客基本を作成/更新する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="kaoTutiId">顔通知ID</param>
        /// <returns>処理結果</returns>
        private int InsertOrUpdateOmotenashiCustomer(string kaisyaCd, decimal raitenTutiId, decimal kaoTutiId)
        {
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine(" MERGE INTO TVWL010T CS ");
                    sql.AppendLine(" USING ( ");
                    sql.AppendLine("      SELECT T2.CD_HANBAITEN ");
                    sql.AppendLine("           , T2.CD_CSTMR ");
                    sql.AppendLine("           , NVL(T2.KN_OKYAKUSE, T4.KN_OKYAKUSE) AS KN_OKYAKUSE ");
                    sql.AppendLine("           , NVL(T2.KN_OKYAKUME, T4.KN_OKYAKUME) AS KN_OKYAKUME ");
                    sql.AppendLine("           , NVL(T2.KJ_OKYAKUM, T4.KJ_OKYAKUM) AS KJ_OKYAKUM ");
                    sql.AppendLine("           , T3.MJ_SKAOIMG ");
                    sql.AppendLine("           , T3.MJ_LKAOIMG ");
                    sql.AppendLine("           , T3.MJ_SSKAOIMG ");
                    sql.AppendLine("           , T4.CD_KAOTOROKU ");
                    sql.AppendLine("        FROM TVWL227T T2 ");
                    sql.AppendLine("       INNER JOIN TVWL226T T3 ");
                    sql.AppendLine("          ON T3.CD_HANBAITEN = T2.CD_HANBAITEN ");
                    sql.AppendLine("         AND T3.CD_KAOTUTI = T2.CD_KAOTUTI ");
                    sql.AppendLine("        LEFT JOIN TVWL010T T4 ");
                    sql.AppendLine("          ON T4.CD_HANBAITEN = T2.CD_HANBAITEN ");
                    sql.AppendLine("         AND T4.CD_CSTMR = T2.CD_CSTMR ");
                    sql.AppendLine("       WHERE T2.CD_HANBAITEN = :CD_HANBAITEN ");
                    sql.AppendLine("         AND T2.CD_RTT = :CD_RTT ");
                    sql.AppendLine("         AND T2.CD_KAOTUTI = :CD_KAOTUTI ");
                    sql.AppendLine(" ) UI ");
                    sql.AppendLine(" ON (  ");
                    sql.AppendLine("        CS.CD_HANBAITEN = UI.CD_HANBAITEN ");
                    sql.AppendLine("    AND CS.CD_CSTMR = UI.CD_CSTMR ");
                    sql.AppendLine("    ) ");
                    sql.AppendLine(" WHEN MATCHED THEN ");
                    sql.AppendLine(" UPDATE  ");
                    sql.AppendLine("    SET KN_OKYAKUSE = UI.KN_OKYAKUSE ");
                    sql.AppendLine("      , KN_OKYAKUME = UI.KN_OKYAKUME ");
                    sql.AppendLine("      , KJ_OKYAKUM = UI.KJ_OKYAKUM ");
                    sql.AppendLine("      , MJ_SKAOIMG = UI.MJ_SKAOIMG ");
                    sql.AppendLine("      , MJ_LKAOIMG = UI.MJ_LKAOIMG ");
                    sql.AppendLine("      , MJ_SSKAOIMG = UI.MJ_SSKAOIMG ");
                    sql.AppendLine("      , CD_KAOTOROKU = UI.CD_KAOTOROKU ");
                    sql.AppendLine("      , DT_KOSIN = SYSDATE ");
                    sql.AppendLine("      , CD_KSNSYA = :CD_KSNSYA ");
                    sql.AppendLine("      , CD_KSNKINO = :CD_KSNKINO ");
                    sql.AppendLine(" WHEN NOT MATCHED THEN ");
                    sql.AppendLine(" INSERT ( ");
                    sql.AppendLine("        CD_HANBAITEN ");
                    sql.AppendLine("      , CD_CSTMR ");
                    sql.AppendLine("      , CD_KAISYA ");
                    sql.AppendLine("      , KN_OKYAKUSE ");
                    sql.AppendLine("      , KN_OKYAKUME ");
                    sql.AppendLine("      , KJ_OKYAKUM ");
                    sql.AppendLine("      , MJ_SKAOIMG ");
                    sql.AppendLine("      , MJ_LKAOIMG ");
                    sql.AppendLine("      , DT_SAKUSEI ");
                    sql.AppendLine("      , DT_KOSIN ");
                    sql.AppendLine("      , CD_SKSISYA ");
                    sql.AppendLine("      , CD_KSNSYA ");
                    sql.AppendLine("      , CD_SKSIKINO ");
                    sql.AppendLine("      , CD_KSNKINO ");
                    sql.AppendLine("      , MJ_SSKAOIMG ");
                    sql.AppendLine("      , CD_KAOTOROKU ");
                    sql.AppendLine(" ) VALUES ( ");
                    sql.AppendLine("        UI.CD_HANBAITEN ");
                    sql.AppendLine("      , UI.CD_CSTMR ");
                    sql.AppendLine("      , :CD_KAISYA ");
                    sql.AppendLine("      , UI.KN_OKYAKUSE ");
                    sql.AppendLine("      , UI.KN_OKYAKUME ");
                    sql.AppendLine("      , UI.KJ_OKYAKUM ");
                    sql.AppendLine("      , UI.MJ_SKAOIMG ");
                    sql.AppendLine("      , UI.MJ_LKAOIMG ");
                    sql.AppendLine("      , SYSDATE ");
                    sql.AppendLine("      , SYSDATE ");
                    sql.AppendLine("      , :CD_SKSISYA ");
                    sql.AppendLine("      , :CD_KSNSYA ");
                    sql.AppendLine("      , :CD_SKSIKINO ");
                    sql.AppendLine("      , :CD_KSNKINO ");
                    sql.AppendLine("      , UI.MJ_SSKAOIMG ");
                    sql.AppendLine("      , UI.CD_KAOTOROKU ");
                    sql.AppendLine(" ) ");

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_RTT", raitenTutiId);
                    command.Add(":CD_KAOTUTI", kaoTutiId);
                    command.Add(":CD_KAISYA", kaisyaCd);
                    command.Add(":CD_SKSISYA", this.UserId);
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_SKSIKINO", this.ProgramId);
                    command.Add(":CD_KSNKINO", this.ProgramId);

                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL010T Insert/Update Error", ex);
            }
            return ret;
        }

        /// <summary>
        /// 顧客関連性を作成/更新する
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="kaoTutiId">顔通知ID</param>
        /// <returns>処理結果</returns>
        private int InsertOrUpdateCustomerRelationship(decimal raitenTutiId, decimal kaoTutiId)
        {
            int ret = 0;

            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine(" MERGE INTO TVWL013T M1 ");
                    sql.AppendLine(" USING ( ");
                    sql.AppendLine("       SELECT T1.CD_HANBAITEN ");
                    sql.AppendLine("            , T1.CD_VCL ");
                    sql.AppendLine("            , T1.CD_CSTMR  ");
                    sql.AppendLine("            , T2.CD_CSTMR AS CD_KANRENCSTMR ");
                    sql.AppendLine("            , T2.KB_ZOKUGARA ");
                    sql.AppendLine("         FROM TVWL225T T1 ");
                    sql.AppendLine("        INNER JOIN TVWL227T T2 ");
                    sql.AppendLine("           ON T1.CD_HANBAITEN = T2.CD_HANBAITEN ");
                    sql.AppendLine("          AND T1.CD_RTT = T2.CD_RTT ");
                    sql.AppendLine("        WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                    sql.AppendLine("          AND T1.CD_RTT = :CD_RTT ");
                    sql.AppendLine("          AND T2.CD_KAOTUTI = :CD_KAOTUTI ");
                    sql.AppendLine("       ) T3 ");
                    sql.AppendLine("    ON (  ");
                    sql.AppendLine("           M1.CD_HANBAITEN = T3.CD_HANBAITEN ");
                    sql.AppendLine("       AND M1.CD_VCL = T3.CD_VCL ");
                    sql.AppendLine("       AND M1.CD_CSTMR = T3.CD_CSTMR ");
                    sql.AppendLine("       AND M1.CD_KANRENCSTMR = T3.CD_KANRENCSTMR ");
                    sql.AppendLine("       ) ");
                    sql.AppendLine(" WHEN MATCHED THEN ");
                    sql.AppendLine(" UPDATE  ");
                    sql.AppendLine("    SET KB_ZOKUGARA = T3.KB_ZOKUGARA ");
                    sql.AppendLine("      , DT_KOSIN = SYSDATE ");
                    sql.AppendLine("      , CD_KSNSYA = :CD_KSNSYA ");
                    sql.AppendLine("      , CD_KSNKINO = :CD_KSNKINO ");
                    sql.AppendLine(" WHEN NOT MATCHED THEN ");
                    sql.AppendLine(" INSERT ( ");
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
                    sql.AppendLine(" ) VALUES ( ");
                    sql.AppendLine("        T3.CD_HANBAITEN ");
                    sql.AppendLine("      , T3.CD_VCL ");
                    sql.AppendLine("      , T3.CD_CSTMR ");
                    sql.AppendLine("      , T3.CD_KANRENCSTMR ");
                    sql.AppendLine("      , T3.KB_ZOKUGARA ");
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
                    command.Add(":CD_RTT", raitenTutiId);
                    command.Add(":CD_KAOTUTI", kaoTutiId);
                    command.Add(":CD_SKSISYA", this.UserId);
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_SKSIKINO", this.ProgramId);
                    command.Add(":CD_KSNKINO", this.ProgramId);

                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL013T Insert/Update Error", ex);
            }
            return ret;
        }

        /// <summary>
        /// おもてなし顧客基本より来店客リストを作成する
        /// </summary>
        /// <param name="kaoTutiId">来店通知ID</param>
        /// <param name="kaoTutiId">顔通知ID</param>
        /// <param name="zokugaraKbn">続柄区分</param>
        /// <returns></returns>
        private int InsertTVWL227TFromPrincipal(decimal raitenTutiId, decimal kaoTutiId, string zokugaraKbn)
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
                    sql.AppendLine(" SELECT T1.CD_HANBAITEN ");
                    sql.AppendLine("      , :CD_RTT ");
                    sql.AppendLine("      , :CD_KAOTUTI ");
                    sql.AppendLine("      , T3.CD_CSTMR ");
                    sql.AppendLine("      , T3.KN_OKYAKUSE ");
                    sql.AppendLine("      , T3.KN_OKYAKUME ");
                    sql.AppendLine("      , T3.KJ_OKYAKUM ");
                    sql.AppendLine("      , :KB_ZOKUGARA ");
                    sql.AppendLine("      , SYSDATE ");
                    sql.AppendLine("      , SYSDATE ");
                    sql.AppendLine("      , :CD_SKSISYA ");
                    sql.AppendLine("      , :CD_KSNSYA ");
                    sql.AppendLine("      , :CD_SKSIKINO ");
                    sql.AppendLine("      , :CD_KSNKINO ");
                    sql.AppendLine("   FROM TVWL225T T1 ");
                    sql.AppendLine("  INNER JOIN TVWL013T T2 ");
                    sql.AppendLine("     ON T2.CD_HANBAITEN = T1.CD_HANBAITEN ");
                    sql.AppendLine("    AND T2.CD_VCL = T1.CD_VCL ");
                    sql.AppendLine("    AND T2.CD_CSTMR = T1.CD_CSTMR ");
                    sql.AppendLine("    AND T2.KB_ZOKUGARA = :KB_ZOKUGARA ");
                    sql.AppendLine("  INNER JOIN TVWL010T T3 ");
                    sql.AppendLine("     ON T3.CD_HANBAITEN = T2.CD_HANBAITEN ");
                    sql.AppendLine("    AND T3.CD_CSTMR = T2.CD_KANRENCSTMR ");
                    sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                    sql.AppendLine("    AND T1.CD_RTT = :CD_RTT ");

                    command.CommandText = sql.ToString();

                    // パラメータ構築;
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_RTT", raitenTutiId);
                    command.Add(":CD_KAOTUTI", kaoTutiId);
                    command.Add(":KB_ZOKUGARA", zokugaraKbn);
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
        /// おもてなし顧客基本より来店客リストを作成する
        /// </summary>
        /// <param name="kaoTutiId">来店通知ID</param>
        /// <param name="kaoTutiId">顔通知ID</param>
        /// <param name="okyakuSeiKana">お客様カナ姓</param>
        /// <param name="okyakuMeiKana">お客様カナ名</param>
        /// <param name="okyakuMeiKanji">お客さま名漢字</param>
        /// <param name="zokugaraKbn">続柄区分</param>
        /// <returns></returns>
        private int InsertTVWL227TFromOmotenashiCustomer(decimal raitenTutiId, decimal kaoTutiId, string okyakuSeiKana, string okyakuMeiKana, string okyakuMeiKanj, string zokugaraKbn)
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
                    sql.AppendLine(" SELECT T1.CD_HANBAITEN ");
                    sql.AppendLine("      , :CD_RTT ");
                    sql.AppendLine("      , :CD_KAOTUTI ");
                    sql.AppendLine("      , T2.CD_CSTMR ");

                    // お客様カナ姓の指定有無
                    if (string.IsNullOrWhiteSpace(okyakuSeiKana))
                    {
                        sql.AppendLine("      , T2.KN_OKYAKUSE ");

                    }
                    else
                    {
                        sql.AppendLine("      , :KN_OKYAKUSE ");
                        command.Add(":KN_OKYAKUSE", okyakuSeiKana);
                    }

                    // お客様カナ名の指定有無
                    if (string.IsNullOrWhiteSpace(okyakuMeiKana))
                    {
                        sql.AppendLine("      , T2.KN_OKYAKUME ");
                    }
                    else
                    {
                        sql.AppendLine("      , :KN_OKYAKUME ");
                        command.Add(":KN_OKYAKUME", okyakuMeiKana);
                    }

                    // お客さま名漢字の指定有無
                    if (string.IsNullOrWhiteSpace(okyakuMeiKanj))
                    {
                        sql.AppendLine("      , T2.KJ_OKYAKUM ");
                    }
                    else
                    {
                        sql.AppendLine("      , :KJ_OKYAKUM ");
                        command.Add(":KJ_OKYAKUM", okyakuMeiKanj);
                    }

                    sql.AppendLine("      , :KB_ZOKUGARA ");
                    sql.AppendLine("      , SYSDATE ");
                    sql.AppendLine("      , SYSDATE ");
                    sql.AppendLine("      , :CD_SKSISYA ");
                    sql.AppendLine("      , :CD_KSNSYA ");
                    sql.AppendLine("      , :CD_SKSIKINO ");
                    sql.AppendLine("      , :CD_KSNKINO ");
                    sql.AppendLine("   FROM TVWL226T T1 ");
                    sql.AppendLine("  INNER JOIN TVWL010T T2 ");
                    sql.AppendLine("     ON T2.CD_HANBAITEN = T1.CD_HANBAITEN ");
                    sql.AppendLine("    AND T2.CD_KAOTOROKU = T1.CD_KAOTOROKU ");
                    sql.AppendLine("    AND T2.CD_KAOTOROKU <> 0 ");
                    sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                    sql.AppendLine("    AND T1.CD_KAOTUTI = :CD_KAOTUTI ");

                    command.CommandText = sql.ToString();

                    // パラメータ構築;
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_RTT", raitenTutiId);
                    command.Add(":CD_KAOTUTI", kaoTutiId);
                    command.Add(":KB_ZOKUGARA", zokugaraKbn);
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
        /// 来店客リストを作成する
        /// </summary>
        /// <param name="kaoTutiId">来店通知ID</param>
        /// <param name="kaoTutiId">顔通知ID</param>
        /// <param name="okyakuSeiKana">お客様カナ姓</param>
        /// <param name="okyakuMeiKana">お客様カナ名</param>
        /// <param name="okyakuMeiKanji">お客さま名漢字</param>
        /// <param name="zokugaraKbn">続柄区分</param>
        /// <returns></returns>
        private int InsertTVWL227T(decimal raitenTutiId, decimal kaoTutiId, string okyakuSeiKana, string okyakuMeiKana, string okyakuMeiKanji, string zokugaraKbn, decimal kokyakuId)
        {
            int ret = 0;
            try
            {
                // 顧客IDを新規採番
                decimal cstId = GetCdCstmrFromSeq();
                if (kokyakuId == 0)
                {
                    cstId = GetCdCstmrFromSeq();
                }
                else
                {
                    cstId = kokyakuId;
                }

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
                    command.Add(":CD_RTT", raitenTutiId);
                    command.Add(":CD_KAOTUTI", kaoTutiId);
                    command.Add(":CD_CSTMR", cstId);
                    command.Add(":KN_OKYAKUSE", okyakuSeiKana ?? string.Empty);
                    command.Add(":KN_OKYAKUME", okyakuMeiKana ?? string.Empty);
                    command.Add(":KJ_OKYAKUM", okyakuMeiKanji ?? string.Empty);
                    command.Add(":KB_ZOKUGARA", zokugaraKbn);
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
        /// 来店客リストを更新する
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="kaoTutiId">顔通知ID</param>
        /// <param name="okyakuSeiKana">お客様カナ姓</param>
        /// <param name="okyakuMeiKana">お客様カナ名</param>
        /// <param name="okyakuMeiKanji">お客さま名漢字</param>
        /// <param name="zokugaraKbn">続柄区分</param>
        /// <returns></returns>
        private int UpdateTVWL227T(decimal raitenTutiId, decimal kaoTutiId, string okyakuSeiKana, string okyakuMeiKana, string okyakuMeiKanji, string zokugaraKbn)
        {
            int ret = 0;

            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine(" UPDATE TVWL227T T1 ");
                    sql.AppendLine("    SET T1.KN_OKYAKUSE = :KN_OKYAKUSE ");
                    sql.AppendLine("      , T1.KN_OKYAKUME = :KN_OKYAKUME ");
                    sql.AppendLine("      , T1.KJ_OKYAKUM = :KJ_OKYAKUM ");
                    sql.AppendLine("      , T1.KB_ZOKUGARA = :KB_ZOKUGARA ");
                    sql.AppendLine("      , T1.DT_KOSIN = SYSDATE ");
                    sql.AppendLine("      , T1.CD_KSNSYA = :CD_KSNSYA ");
                    sql.AppendLine("      , T1.CD_KSNKINO = :CD_KSNKINO ");
                    sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                    sql.AppendLine("    AND T1.CD_RTT = :CD_RTT ");
                    sql.AppendLine("    AND T1.CD_KAOTUTI = :CD_KAOTUTI ");

                    command.CommandText = sql.ToString();

                    // パラメータ構築;
                    command.Add(":KN_OKYAKUSE", okyakuSeiKana ?? string.Empty);
                    command.Add(":KN_OKYAKUME", okyakuMeiKana ?? string.Empty);
                    command.Add(":KJ_OKYAKUM", okyakuMeiKanji ?? string.Empty);
                    command.Add(":KB_ZOKUGARA", zokugaraKbn);
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_KSNKINO", this.ProgramId);
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_RTT", raitenTutiId);
                    command.Add(":CD_KAOTUTI", kaoTutiId);

                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL227T Update Error", ex);
            }

            return ret;
        }

        /// <summary>
        /// 顔通知履歴を更新
        /// </summary>
        /// <param name="KaoTutiId">顔通知ID</param>
        /// <returns></returns>
        private int UpdateTVWL226T(decimal KaoTutiId, string zyotaiKbn)
        {
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();

                    sql.AppendLine(" UPDATE TVWL226T ");
                    sql.AppendLine("    SET KB_ZYOUTAI = :KB_ZYOUTAI ");
                    sql.AppendLine("      , DT_KOSIN = SYSDATE ");
                    sql.AppendLine("      , CD_KSNSYA = :CD_KSNSYA ");
                    sql.AppendLine("      , CD_KSNKINO = :CD_KSNKINO ");
                    sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                    sql.AppendLine("    AND CD_KAOTUTI = :CD_KAOTUTI ");
                    if (zyotaiKbn == L2Constant.TVWL226TConst.KB_ZYOUTAI.LinkBefore)
                    {
                        sql.AppendLine("    AND KB_ZYOUTAI <> :KB_ZYOUTAI2 ");
                        command.Add(":KB_ZYOUTAI2", L2Constant.TVWL226TConst.KB_ZYOUTAI.Registered);
                    }

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":KB_ZYOUTAI", zyotaiKbn);
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_KSNKINO", this.ProgramId);
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_KAOTUTI", KaoTutiId);

                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL226T Update Error", ex);
            }
            return ret;
        }

        /// <summary>
        /// 顧客関連性を削除
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="kaoTutiId">顔通知ID</param>
        /// <returns></returns>
        private int DeleteTVWL013T(decimal raitenTutiId, decimal kaoTutiId)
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
                    sql.AppendLine("  WHERE ( ");
                    sql.AppendLine("        T1.CD_HANBAITEN ");
                    sql.AppendLine("      , T1.CD_VCL ");
                    sql.AppendLine("      , T1.CD_CSTMR ");
                    sql.AppendLine("      , T1.CD_KANRENCSTMR ");
                    sql.AppendLine("  ) = ( ");
                    sql.AppendLine("     SELECT T2.CD_HANBAITEN ");
                    sql.AppendLine("          , T3.CD_VCL ");
                    sql.AppendLine("          , T3.CD_CSTMR ");
                    sql.AppendLine("          , T2.CD_CSTMR ");
                    sql.AppendLine("       FROM TVWL227T T2 ");
                    sql.AppendLine("      INNER JOIN TVWL225T T3 ");
                    sql.AppendLine("         ON T3.CD_HANBAITEN = T2.CD_HANBAITEN ");
                    sql.AppendLine("        AND T3.CD_RTT = T2.CD_RTT ");
                    sql.AppendLine("      WHERE T2.CD_HANBAITEN = :CD_HANBAITEN ");
                    sql.AppendLine("        AND T2.CD_RTT = :CD_RTT ");
                    sql.AppendLine("        AND T2.CD_KAOTUTI = :CD_KAOTUTI ");
                    sql.AppendLine("  )  ");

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
                throw new ApplicationException("TVWL013T Delete Error", ex);
            }
            return ret;
        }

        /// <summary>
        /// おもてなし顧客基本を削除
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="kaoTutiId">顔通知ID</param>
        /// <returns></returns>
        private int DeleteTVWL010T(decimal raitenTutiId, decimal kaoTutiId)
        {
            int ret = 0;

            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine(" DELETE  ");
                    sql.AppendLine("   FROM TVWL010T T1 ");
                    sql.AppendLine("  WHERE ( ");
                    sql.AppendLine("        T1.CD_HANBAITEN ");
                    sql.AppendLine("      , T1.CD_CSTMR ");
                    sql.AppendLine("  ) = ( ");
                    sql.AppendLine("     SELECT T2.CD_HANBAITEN ");
                    sql.AppendLine("          , T2.CD_CSTMR ");
                    sql.AppendLine("       FROM TVWL227T T2 ");
                    sql.AppendLine("      WHERE T2.CD_HANBAITEN = :CD_HANBAITEN ");
                    sql.AppendLine("        AND T2.CD_RTT = :CD_RTT ");
                    sql.AppendLine("        AND T2.CD_KAOTUTI = :CD_KAOTUTI ");
                    sql.AppendLine("  ) ");
                    sql.AppendLine("    AND T1.CD_KAOTOROKU <> 0 ");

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
                throw new ApplicationException("TVWL010T Delete Error", ex);
            }
            return ret;
        }

        /// <summary>
        /// 来店_客リストを削除
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="kaoTutiId">顔通知ID</param>
        /// <returns></returns>
        private int DeleteTVWL227T(decimal raitenTutiId, decimal kaoTutiId)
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
        /// ご本人のデータかを判定
        /// </summary>
        /// <param name="raitenTutiId"></param>
        /// <returns></returns>
        private bool IsPrincipal(decimal raitenTutiId, decimal kaoTutiId)
        {
            bool ret = false;
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" SELECT CD_RTT ");
                sql.AppendLine("   FROM TVWL227T ");
                sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND CD_RTT = :CD_RTT ");
                sql.AppendLine("    AND CD_KAOTUTI = :CD_KAOTUTI ");
                sql.AppendLine("    AND KB_ZOKUGARA = :KB_ZOKUGARA "); 

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_RTT", raitenTutiId);
                command.Add(":CD_KAOTUTI", kaoTutiId);
                command.Add(":KB_ZOKUGARA", L2Constant.TVWL227TConst.KB_ZOKUGARA.Principal);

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
        /// 作成した来店_客リストの顧客IDを取得
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="kaoTutiId">顔通知ID</param>
        /// <returns>顧客ID</returns>
        private decimal GetCdCstmrFromTVWL227T(decimal raitenTutiId, decimal kaoTutiId)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(" SELECT CD_CSTMR ");
            sql.AppendLine("   FROM TVWL227T ");
            sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
            sql.AppendLine("    AND CD_RTT = :CD_RTT ");
            sql.AppendLine("    AND CD_KAOTUTI = :CD_KAOTUTI ");  

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_RTT", raitenTutiId);
            command.Add(":CD_KAOTUTI", kaoTutiId);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            decimal cdCstmr = 0;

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

            return cdCstmr;
        }

        /// <summary>
        /// 来店通知IDよりご本人の顧客情報を取得
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <returns>おもてなし顧客基本DTO</returns>
        private TVWL010TDTO GetPrincipalCustomerInfo(decimal raitenTutiId)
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
                sql.AppendLine("    AND T1.CD_RTT = :CD_RTT");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_RTT", raitenTutiId);
                command.Add(":KB_ZOKUGARA", L2Constant.TVWL227TConst.KB_ZOKUGARA.Principal);

                DataTable dt = new DataTable();
                this.Fill(dt, command);

                CommonUtil.SetDTOValueFromDataTable(dto, dt);
            }

            return dto;
        }

        /// <summary>
        /// 来店_客リストの顧客IDを取得
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="kaoTutiId">顔通知ID</param>
        /// <param name="zokugaraKbn">続柄区分</param>
        /// <returns>来店_客リストDTO</returns>
        private TVWL227TDTO GetTVWL227T(decimal raitenTutiId, decimal kaoTutiId, string zokugaraKbn)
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

                if (kaoTutiId != 0)
                {
                    sql.AppendLine("    AND CD_KAOTUTI = :CD_KAOTUTI ");
                    command.Add(":CD_KAOTUTI", kaoTutiId);
                }

                if (!string.IsNullOrWhiteSpace(zokugaraKbn))
                {
                    sql.AppendLine("    AND KB_ZOKUGARA = :KB_ZOKUGARA ");
                    command.Add(":KB_ZOKUGARA", zokugaraKbn);
                }

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_RTT", raitenTutiId);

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
        /// 付け替え先の顧客ID取得を取得
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="kaoTourokuId">顔登録ID</param>
        /// <param name="principalCustId">ご本人の顧客ID</param>
        /// <returns>顧客ID</returns>
        private decimal GetReplacementCdCstmr(decimal raitenTutiId, decimal? kaoTourokuId, decimal? principalCustId)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(" SELECT CD_CSTMR ");
            sql.AppendLine("   FROM ( ");
            sql.AppendLine("      SELECT T1.CD_CSTMR ");
            sql.AppendLine("           , CASE WHEN T4.CD_RTT IS NOT NULL THEN 0 ");
            sql.AppendLine("                  ELSE 1 ");
            sql.AppendLine("             END AS SORT1 ");
            sql.AppendLine("           , CASE WHEN T2.CD_VCL IS NOT NULL THEN 0 ");
            sql.AppendLine("                  ELSE 1 ");
            sql.AppendLine("             END AS SORT2 ");
            sql.AppendLine("           , T2.DT_KOSIN AS SORT3 ");
            sql.AppendLine("           , T1.DT_KOSIN AS SORT4 ");
            sql.AppendLine("        FROM TVWL010T T1 ");
            sql.AppendLine("        LEFT JOIN TVWL013T T2 ");
            sql.AppendLine("          ON T2.CD_HANBAITEN = T1.CD_HANBAITEN ");
            sql.AppendLine("         AND T2.CD_KANRENCSTMR = T1.CD_CSTMR ");
            sql.AppendLine("        LEFT JOIN (SELECT * FROM TVWL225T T3 ");
            sql.AppendLine("                    WHERE T3.CD_HANBAITEN = :CD_HANBAITEN ");
            sql.AppendLine("                      AND T3.CD_RTT = :CD_RTT ");
            sql.AppendLine("                  ) T4 ");
            sql.AppendLine("          ON T4.CD_HANBAITEN = T2.CD_HANBAITEN ");
            sql.AppendLine("         AND T4.CD_VCL = T2.CD_VCL ");
            sql.AppendLine("         AND T4.CD_CSTMR = T2.CD_CSTMR ");
            sql.AppendLine("       WHERE 0=0 ");
            sql.AppendLine("         AND T1.CD_HANBAITEN = :CD_HANBAITEN ");
            sql.AppendLine("         AND T1.CD_KAOTOROKU = :CD_KAOTOROKU ");
            sql.AppendLine("         AND T1.CD_CSTMR <> :CD_CSTMR ");
            sql.AppendLine(" ) T6 ");
            sql.AppendLine("  ORDER BY  ");
            sql.AppendLine("        SORT1 ");
            sql.AppendLine("      , SORT2 ");
            sql.AppendLine("      , SORT3 ");
            sql.AppendLine("      , SORT4 "); 

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_RTT", raitenTutiId);
            command.Add(":CD_KAOTOROKU", kaoTourokuId);
            command.Add(":CD_CSTMR", principalCustId);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            decimal cdCstmr = 0;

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

            return cdCstmr;
        }

        /// <summary>
        /// おもてなし顧客基本より来店客リストを作成する
        /// </summary>
        /// <param name="newCustId">顧客ID(新)</param>
        /// <param name="oldCustId">顧客ID(旧)</param>
        /// <returns></returns>
        private int InsertTVWL010TFromOldPrincipal(decimal newCustId, decimal oldCustId)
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
                    sql.AppendLine(" ) ");
                    sql.AppendLine(" SELECT CD_HANBAITEN ");
                    sql.AppendLine("      , :CD_CSTMR_NEW ");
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
                    sql.AppendLine("      , SYSDATE ");
                    sql.AppendLine("      , SYSDATE ");
                    sql.AppendLine("      , :CD_SKSISYA ");
                    sql.AppendLine("      , :CD_KSNSYA ");
                    sql.AppendLine("      , :CD_SKSIKINO ");
                    sql.AppendLine("      , :CD_KSNKINO ");
                    sql.AppendLine("      , MJ_SSKAOIMG ");
                    sql.AppendLine("   FROM TVWL010T ");
                    sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                    sql.AppendLine("    AND CD_CSTMR = :CD_CSTMR_OLD ");

                    command.CommandText = sql.ToString();

                    // パラメータ構築;
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_CSTMR_NEW", newCustId);
                    command.Add(":CD_CSTMR_OLD", oldCustId);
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
        /// 来店通知から顧客関連性を作成
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="kaoTutiId">顔通知ID</param>
        /// <returns></returns>
        private int InsertTVWL013T(decimal raitenTutiId, decimal custId, string zokugaraKbn)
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
                    sql.AppendLine(" SELECT CD_HANBAITEN ");
                    sql.AppendLine("      , CD_VCL ");
                    sql.AppendLine("      , CD_CSTMR ");
                    sql.AppendLine("      , :CD_KANRENCSTMR ");
                    sql.AppendLine("      , :KB_ZOKUGARA ");
                    sql.AppendLine("      , SYSDATE ");
                    sql.AppendLine("      , SYSDATE ");
                    sql.AppendLine("      , :CD_SKSISYA ");
                    sql.AppendLine("      , :CD_KSNSYA ");
                    sql.AppendLine("      , :CD_SKSIKINO ");
                    sql.AppendLine("      , :CD_KSNKINO ");
                    sql.AppendLine("   FROM TVWL225T ");
                    sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                    sql.AppendLine("    AND CD_RTT = :CD_RTT ");

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_RTT", raitenTutiId);
                    command.Add(":CD_KANRENCSTMR", custId);
                    command.Add(":KB_ZOKUGARA", zokugaraKbn);
                    command.Add(":CD_SKSISYA", this.UserId);
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_SKSIKINO", this.ProgramId);
                    command.Add(":CD_KSNKINO", this.ProgramId);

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
        /// おもてなし顧客を取得
        /// </summary>
        /// <param name="CdKaotouroku">顔登録ID</param>
        /// <returns>おもてなし顧客情報</returns>
        private DataTable GetOmotenashiKokyaku(decimal CdKaotouroku)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sb = new StringBuilder();

                sb.AppendLine(" SELECT * ");
                sb.AppendLine("   FROM TVWL010T ");
                sb.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                sb.AppendLine("    AND CD_KAOTOROKU = :CD_KAOTOROKU ");

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAOTOROKU", CdKaotouroku);

                command.CommandText = sb.ToString();

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }
 
        /// <summary>
        /// 顔認証非通知設定の作成
        /// </summary>
        /// <param name="kaoTutiId">顔通知ID</param>
        /// <returns></returns>
        private int CreateTVWL229T(decimal kaoTutiId)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" INSERT  ");
                sql.AppendLine("   INTO TVWL229T ( ");
                sql.AppendLine("        CD_HANBAITEN ");
                sql.AppendLine("      , CD_KAOHTT ");
                sql.AppendLine("      , CD_KAISYA ");
                sql.AppendLine("      , CD_TENPO ");
                sql.AppendLine("      , CD_KAOTUTI ");
                sql.AppendLine("      , CD_KAOTOROKU ");
                sql.AppendLine("      , DT_SAKUSEI ");
                sql.AppendLine("      , DT_KOSIN ");
                sql.AppendLine("      , CD_SKSISYA ");
                sql.AppendLine("      , CD_KSNSYA ");
                sql.AppendLine("      , CD_SKSIKINO ");
                sql.AppendLine("      , CD_KSNKINO ");
                sql.AppendLine(" ) ");
                sql.AppendLine(" SELECT T1.CD_HANBAITEN ");
                sql.AppendLine("      , TVWL229S.NEXTVAL ");
                sql.AppendLine("      , T1.CD_KAISYA ");
                sql.AppendLine("      , T1.CD_TENPO ");
                sql.AppendLine("      , T1.CD_KAOTUTI ");
                sql.AppendLine("      , T1.CD_KAOTOROKU ");
                sql.AppendLine("      , SYSDATE ");
                sql.AppendLine("      , SYSDATE ");
                sql.AppendLine("      , :CD_SKSISYA ");
                sql.AppendLine("      , :CD_KSNSYA ");
                sql.AppendLine("      , :CD_SKSIKINO ");
                sql.AppendLine("      , :CD_KSNKINO ");
                sql.AppendLine("   FROM TVWL226T T1 ");
                sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_KAOTUTI = :CD_KAOTUTI ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_SKSISYA", this.UserId);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_SKSIKINO", this.ProgramId);
                command.Add(":CD_KSNKINO", this.ProgramId);
                command.Add(":CD_KAOTUTI", kaoTutiId);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }
 
        /// <summary>
        /// 顔カメラの取得条件を生成します。
        /// </summary>
        /// <param name="cameraCdList">取得除外顔カメラコード</param>
        /// <param name="tablePreFix">来店通知テーブルのSQL上のテーブル名</param>
        /// <returns>顔カメラの取得条件</returns>
        private string CreateConditionsFaceCamera(string[] cameraCdList, string tablePreFix)
        {
            StringBuilder con = new StringBuilder();

            // 取得除外カメラコード
            if (cameraCdList != null && cameraCdList.Count() != 0)
            {
                con.Append("   AND " + tablePreFix + ".CD_KCAMERA NOT IN (");
                for (int i = 0; i < cameraCdList.Length; i++)
                {
                    if (string.IsNullOrEmpty(cameraCdList[i]))
                    {
                        continue;
                    }

                    if (i == 0)
                    {
                        con.Append("'" + cameraCdList[i] + "'");
                    }
                    else
                    {
                        con.Append(", '" + cameraCdList[i] + "'");
                    }
                }
                con.AppendLine(")");
            }

            return con.ToString();
        }
        private TVWL226TDTO SetTVWL226T(DataTable dt, TVWL226TDTO dto)
        {
            if (dt.Rows.Count > 0)
            {
                try
                {
                    string CdKaisya = Convert.ToString(dt.Rows[0]["CD_KAISYA"]);
                    string CdTenpo = Convert.ToString(dt.Rows[0]["CD_TENPO"]);
                    DateTime DtKaotuti = Convert.ToDateTime(dt.Rows[0]["DT_KAOTUTI"]);
                    decimal CdKaotoroku = Convert.ToDecimal(dt.Rows[0]["CD_KAOTOROKU"]);
                    string MjSkaoimg = Convert.ToString(dt.Rows[0]["MJ_SKAOIMG"]);
                    string MjLkaoimg = Convert.ToString(dt.Rows[0]["MJ_LKAOIMG"]);
                    string KbZyoutai = Convert.ToString(dt.Rows[0]["KB_ZYOUTAI"]);
                    string MjSskaoimg = Convert.ToString(dt.Rows[0]["MJ_SSKAOIMG"]);
                    decimal CdGroup = Convert.ToDecimal(dt.Rows[0]["CD_GROUP"]);
                    dto.CdKaisya = CdKaisya;
                    dto.CdTenpo = CdTenpo;
                    dto.DtKaotuti = DtKaotuti;
                    dto.CdKaotoroku = CdKaotoroku;
                    dto.MjSkaoimg = MjSkaoimg;
                    dto.MjLkaoimg = MjLkaoimg;
                    dto.KbZyoutai = KbZyoutai;
                    dto.MjSskaoimg = MjSskaoimg;
                    dto.CdGroup = CdGroup;
                }
                catch (Exception)
                {
                    return dto;
                }
            }
            return dto;
        }

        #endregion
    }
}

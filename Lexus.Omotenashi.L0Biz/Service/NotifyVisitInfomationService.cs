using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Diagnostics;
using System.Reflection;
using System.Threading.Tasks;
using System.Globalization;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Service
{
    /// <summary>
    /// 来店通知情報操作API
    /// </summary>
    public class NotifyVisitInfomationService : BaseService<L0ServiceContext, L0DbAccessContext>, INotifyVisitInfomationService
    {
        #region コンストラクタ

        public NotifyVisitInfomationService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        #endregion

        #region 公開定数

        /// <summary>
        /// 終了コード
        /// </summary>
        public static class ResultCode
        {
            ///<summary>
            /// 正常終了
            ///</summary>
            public static readonly string Success = "0";
        }

        #endregion

        #region 公開関数

        /// <summary>
        /// 来店通知IDから来店通知テーブルの情報を取得する
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <returns>来店通知情報</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する</exception>
        public NotifyVisitModel Select(decimal NotifyVisitID)
        {
            // 来店通知ID
            if (NotifyVisitID == 0)
            {
                throw new ArgumentException("Invalid value of argument [NotifyVisitID]");
            }

            return GetRaitenTuti(NotifyVisitID);
        }

        /// <summary>
        /// 来店通知テーブルの応対SC社員コードを更新する
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <param name="OutaiSc">応対SC社員コード</param>
        /// <returns>処理結果コード</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する</exception>
        /// <exception cref="ApplicationException">DB更新エラーの場合に送出する</exception>
        public string UpdateOutaiSC(decimal NotifyVisitID, string OutaiSc)
        {
            // 来店通知ID
            if (NotifyVisitID == 0)
            {
                throw new ArgumentException("Invalid value of argument [NotifyVisitID]");
            }

            // キー情報の来店通知IDに紐づく来店通知情報を取得
            NotifyVisitModel model = GetRaitenTuti(NotifyVisitID);

            // 来店通知の応答SCコードを更新
            this.DbContext.NotifyVisitInfomation.UpdateOutaiSC(new TVWL225TDTO()
            {
                CdRtt = NotifyVisitID,
                CdOutaisc = OutaiSc
            });

            return ResultCode.Success;
        }

        /// <summary>
        /// 来店通知テーブルの顧客情報に関連する部分を更新する
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <param name="Kokyaku">おもてなし_顧客基本Model(名義人用)</param>
        /// <param name="Siyosha">おもてなし_顧客基本Model(使用者用)</param>
        /// <returns>処理結果コード</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する</exception>
        /// <exception cref="ApplicationException">DB更新エラーの場合に送出する</exception>
        public string UpdateCstmr(decimal NotifyVisitID, OmotenashiKokyakuModel Kokyaku, OmotenashiKokyakuModel Siyosha)
        {
            // 来店通知ID
            if (NotifyVisitID == 0)
            {
                throw new ArgumentException("Invalid value of argument [NotifyVisitID]");
            }

            // おもてなし_顧客基本Model(名義人用)
            if (Kokyaku == null)
            {
                throw new ArgumentException("Invalid value of argument [Kokyaku]");
            }

            // キー情報の来店通知IDに紐づく来店通知情報を取得
            NotifyVisitModel model = GetRaitenTuti(NotifyVisitID);

            // スタッフマスタ情報を取得
            DataTable dtStaff = this.DbContext.NotifyVisitInfomation.GetStaffMaster(model.CdKaisya, model.CdTenpo, Kokyaku.CdStaff);

            // 更新用DTO作成(名義人情報で初期化)
            TVWL225TDTO dto = new TVWL225TDTO()
            {
                CdRtt = model.CdRtt,
                CdCstmr = Kokyaku.CdCstmr,
                KnOkyakuse = Kokyaku.KnOkyakuse,
                KnOkyakume = Kokyaku.KnOkyakume,
                KjOkyakum = Kokyaku.KjOkyakum,
                KjKyyobit1 = Kokyaku.KjKyyobit1,
                KjKyayobi1 = Kokyaku.KjKyayobi1,
                KjKyyobit2 = Kokyaku.KjKyyobit2,
                KjKyayobi2 = Kokyaku.KjKyayobi2
            };

            // スタッフ情報が取得できた場合
            if (dtStaff.Rows.Count > 0)
            {
                dto.KjTanscmei = dtStaff.Rows[0]["KJ_TANSCMEI"].ToString();
                dto.KjTanscpmei = dtStaff.Rows[0]["KJ_TANSCPMEI"].ToString();
            }

            // お客様名同一フラグ
            if (Siyosha == null || Kokyaku.CdCstmr == Siyosha.CdCstmr)
            {
                dto.KbOnaji = "1";
            }
            else
            {
                dto.KbOnaji = "0";
            }

            // 使用者情報を保持
            bool isSiyosya = false;
            if (Siyosha != null)
            {
                dto.KnSiyosei = Siyosha.KnOkyakuse;
                dto.KnSiyomei = Siyosha.KnOkyakume;
                dto.KjSiyom = Siyosha.KjOkyakum;
                isSiyosya = true;
            }

            // 新規フラグ
            if (string.IsNullOrWhiteSpace(Kokyaku.KnOkyakume) && string.IsNullOrWhiteSpace(Kokyaku.KnOkyakuse))
            {
                dto.FgNew = "1";
            }
            else
            {
                dto.FgNew = "0";
            }

            // 特別関係有無フラグ
            if (string.IsNullOrWhiteSpace(Kokyaku.KjKyayobi1) && string.IsNullOrWhiteSpace(Kokyaku.KjKyayobi2))
            {
                dto.FgTokubetu = "0";
            }
            else
            {
                dto.FgTokubetu = "1";
            }

            // 来店通知の顧客情報を更新
            this.DbContext.NotifyVisitInfomation.UpdateCustomerInfo(dto, isSiyosya);

            // 来店客リストのご本人情報を更新
            // 来店客リスト(ご本人情報)を取得
            TVWL227TDTO principalData = this.DbContext.NotifyVisitInfomation.GetPrincipalVisitCustomerList(dto.CdRtt);
            if (principalData != null)
            {
                // 来店客リスト(ご本人情報)を削除
                this.DbContext.NotifyVisitInfomation.DeleteTVWL227T(principalData.CdRtt, principalData.CdKaotuti);

                // 顔情報を引き継いで来店客情報を再作成
                if (isSiyosya)
                {
                    // 使用者が存在する場合は使用者の顧客IDにて作成
                    this.DbContext.NotifyVisitInfomation.InsertTVWL227T(principalData, dto, Siyosha.CdCstmr, isSiyosya);
                }
                else
                {
                    // 使用者が存在しない場合は名義人の顧客IDにて作成
                    this.DbContext.NotifyVisitInfomation.InsertTVWL227T(principalData, dto, Kokyaku.CdCstmr, isSiyosya);
                }
            }

            return ResultCode.Success;
        }

        /// <summary>
        /// 来店通知テーブルの車両情報に関連する部分を更新する
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <param name="Syaryo">おもてなし_車両基本Model</param>
        /// <returns>処理結果コード</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する</exception>
        /// <exception cref="ApplicationException">DB更新エラーの場合に送出する</exception>
        public string UpdateVcl(decimal NotifyVisitID, OmotenashiSyaryoModel Syaryo)
        {
            // 来店通知ID
            if (NotifyVisitID == 0)
            {
                throw new ArgumentException("Invalid value of argument [NotifyVisitID]");
            }

            // おもてなし_車両基本Model(名義人用)
            if (Syaryo == null)
            {
                throw new ArgumentException("Invalid value of argument [Syaryo]");
            }

            // キー情報の来店通知IDに紐づく来店通知情報を取得
            NotifyVisitModel model = GetRaitenTuti(NotifyVisitID);

            // 購入店舗名称を取得
            DataTable dtTenpo = this.DbContext.NotifyVisitInfomation.GetTenpoInfo(Syaryo.CdHankaisy, Syaryo.CdHantenpo);

            // 更新用DTO作成(名義人情報で初期化)
            TVWL225TDTO dto = new TVWL225TDTO()
            {
                CdRtt = model.CdRtt,
                CdVcl = Syaryo.CdVcl,
                MjSyasyu = Syaryo.MjSyamei,
                MjColor = Syaryo.MjColor,
                DtShodo = Syaryo.DdSyotoro
            };

            // 店舗情報が取得できた場合
            if (dtTenpo.Rows.Count > 0)
            {
                dto.MjKonyutenpo = dtTenpo.Rows[0]["KJ_TENTANMS"].ToString();
            }

            // 来店通知の車両情報を更新
            this.DbContext.NotifyVisitInfomation.UpdateVclInfo(dto);

            return ResultCode.Success;
        }

        /// <summary>
        /// 来店通知テーブルの来店目的情報に関連する部分を更新する
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <param name="UMokuteki">受付時来店目的名称</param>
        /// <param name="CdUMokuteki">来店目的コード</param>
        /// <param name="MjMem">メモ</param>
        /// <returns>処理結果コード</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する</exception>
        /// <exception cref="ApplicationException">DB更新エラーの場合に送出する</exception>
        public string UpdateMokuteki(decimal NotifyVisitID, string UMokuteki, string CdUMokuteki, string MjMem = "")
        {
            // 来店通知ID
            if (NotifyVisitID == 0)
            {
                throw new ArgumentException("Invalid value of argument [NotifyVisitID]");
            }
            // 受付時来店目的名称
            if (string.IsNullOrEmpty(UMokuteki))
            {
                throw new ArgumentException("Invalid value of argument [UMokuteki]");
            }
            // 来店目的コード
            if (string.IsNullOrEmpty(CdUMokuteki))
            {
                throw new ArgumentException("Invalid value of argument [CdUMokuteki]");
            }

            // 来店通知の目的情報を更新
            this.DbContext.NotifyVisitInfomation.UpdateMokutekiInfo(NotifyVisitID, CdUMokuteki, UMokuteki, MjMem);

            return ResultCode.Success;
        }

        /// <summary>
        /// 来店通知テーブルの来店目的情報に関連する部分を更新する
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <param name="Yotei">来店予定取得APIの結果クラスのリスト</param>
        /// <returns>処理結果コード</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する</exception>
        /// <exception cref="ApplicationException">DB更新エラーの場合に送出する</exception>
        public string UpdateYotei(decimal NotifyVisitID, List<ReservationModel> Yotei)
        {
            // 来店通知ID
            if (NotifyVisitID == 0)
            {
                throw new ArgumentException("Invalid value of argument [NotifyVisitID]");
            }
            // 来店予定取得APIの結果クラスのリスト
            if (Yotei == null || Yotei.Count == 0)
            {
                throw new ArgumentException("Invalid value of argument [Yotei]");
            }

            //引数.Yotei　を　来店目的コード、予約日時の昇順でソートする
            var sortYotei = Yotei.OrderBy(t => int.Parse(t.CdMokuteki)).ThenBy(t => t.DtYoyaku).ThenBy(t => t.TmYotei);

            string yoyakuCd = string.Empty;
            string yoyakuFg = string.Empty;
            string rtmokutekiMj = string.Empty;
            string mokutekiCd = string.Empty;
            string mokutekiMj = string.Empty;
            string todoId = string.Empty;
            string ddSgyoed = string.Empty;
            string tmSgyoed = string.Empty;
            bool isFirst = true;
            foreach (var item in sortYotei)
            {
                if (isFirst)
                {
                    yoyakuCd = item.CdYoyaku;
                    mokutekiCd = item.CdMokuteki;
                    mokutekiMj = item.MjMokup;
                    todoId = item.CdTodoid;
                    ddSgyoed = item.DdSgyoed;
                    tmSgyoed = item.TmSgyoed;
                    isFirst = false;
                }
                rtmokutekiMj = rtmokutekiMj + "/" + item.MjMokup;
            }
            rtmokutekiMj = rtmokutekiMj.Substring(1);
            yoyakuFg = Yotei.Count > 1 ? "1" : "0";

            // テーブル更新
            this.DbContext.NotifyVisitInfomation.UpdateYoteiInfo(NotifyVisitID, yoyakuCd, yoyakuFg, rtmokutekiMj, mokutekiCd, mokutekiMj, todoId, ddSgyoed, tmSgyoed);

            return ResultCode.Success;
        }

        /// <summary>
        /// 来店通知テーブルの留意事項有無フラグを更新する
        /// </summary>
        /// <param name="CdKaisya">会社コード</param>
        /// <param name="CdTenpo">店舗コード</param>
        /// <param name="CdCstmr">顧客ID</param>
        /// <param name="FgRyuui">留意事項有無フラグ※留意事項有りの場合は1、以外は0</param>
        /// <returns>処理結果コード</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する</exception>
        /// <exception cref="ApplicationException">DB更新エラーの場合に送出する</exception>
        public string UpdateRyuui(string CdKaisya, string CdTenpo, decimal CdCstmr, string FgRyuui)
        {
            // 顧客ID
            if (CdCstmr == 0)
            {
                throw new ArgumentException("Invalid value of argument [CdCstmr]");
            }
            // 留意事項有無フラグ
            if (string.IsNullOrEmpty(FgRyuui))
            {
                throw new ArgumentException("Invalid value of argument [FgRyuui]");
            }

            // 対象の来店通知を検索する、取得した来店通知を更新する
            this.DbContext.NotifyVisitInfomation.UpdateRyuuiInfo(CdKaisya, CdTenpo, CdCstmr, FgRyuui);

            return ResultCode.Success;
        }

        /// <summary>
        /// 来店通知テーブルの「受付時戻り予定日」「受付時戻り予定時間」「作業終了年月日」「作業終了時間」を更新する
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <param name="DdUmodori">受付時戻り予定日(YYYYMMDD形式)</param>
        /// <param name="TmUmodori">受付時戻り予定時間(HHMM形式)</param>
        /// <param name="DdSgyoed">作業終了年月日(YYYYMMDD形式)</param>
        /// <param name="TmSgyoed">作業終了時間(HHMM形式)</param>
        /// <returns>処理結果コード</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する</exception>
        /// <exception cref="ApplicationException">DB更新エラーの場合に送出する</exception>
        public string UpdateWorkEndDateTime(decimal NotifyVisitID, string DdUmodori, string TmUmodori, string DdSgyoed, string TmSgyoed)
        {
            // 来店通知ID
            if (NotifyVisitID == 0)
            {
                throw new ArgumentException("Invalid value of argument [NotifyVisitID]");
            }
            //// 作業終了年月日
            //if (string.IsNullOrEmpty(DdSgyoed))
            //{
            //    throw new ArgumentException("Invalid value of argument [DdSgyoed]");
            //}
            //// 作業終了時間
            //if (string.IsNullOrEmpty(TmSgyoed))
            //{
            //    throw new ArgumentException("Invalid value of argument [TmSgyoed]");
            //}
            //if (DdUmodori == null && TmUmodori == null && DdSgyoed == null && TmSgyoed == null)
            //{
            //    return ResultCode.Success;
            //}

            // 対象の来店通知を検索する、取得した来店通知を更新する
            this.DbContext.NotifyVisitInfomation.UpdateWorkEndDateTimeInfo(NotifyVisitID, DdUmodori, TmUmodori, DdSgyoed, TmSgyoed);

            return ResultCode.Success;
        }

        /// <summary>
        /// 待ち/外出（戻り時間）変更用
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <param name="KbMatiGaisyutu">待ち外出区分（１：待ち、２：外出）</param>
        /// <param name="DdUmodori">受付時戻り予定日(YYYYMMDD形式)</param>
        /// <param name="TmUmodori">受付時戻り予定時間(HHMM形式)</param>
        /// <param name="FgKyukeiGaisyutu">休憩外出フラグ（0：休憩外出でない、1：休憩外出である）</param>
        /// <returns>処理結果コード</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する</exception>
        /// <exception cref="ApplicationException">DB更新エラーの場合に送出する</exception>
        public string UpdateMatiGaisyutu(decimal NotifyVisitID, string KbMatiGaisyutu, string DdUmodori, string TmUmodori, string FgKyukeiGaisyutu = "0")
        {
            // 来店通知ID
            if (NotifyVisitID == 0)
            {
                throw new ArgumentException("Invalid value of argument [NotifyVisitID]");
            }
            // 待ち外出区分
            if (string.IsNullOrWhiteSpace(KbMatiGaisyutu) || (!KbMatiGaisyutu.Equals("1") && !KbMatiGaisyutu.Equals("2")))
            {
                throw new ArgumentException("Invalid value of argument [KbMatiGaisyutu]");
            }
            if (KbMatiGaisyutu.Equals(L2Constant.TVWL225TConst.KB_UMATIGAISYUTU.Wait) && FgKyukeiGaisyutu.Equals(L2Constant.TVWL225TConst.FG_KYUKEIGAISYUTU.Rest))
            {
                //待ちの時は戻り時間をＮＵＬＬにする
                DdUmodori = null;
                TmUmodori = null;
            }

            // 対象の来店通知を検索する、取得した来店通知を更新する
            this.DbContext.NotifyVisitInfomation.UpdateMatiGaisyutu(NotifyVisitID, KbMatiGaisyutu, DdUmodori, TmUmodori, FgKyukeiGaisyutu);

            return ResultCode.Success;
        }

        /// <summary>
        /// 来店通知テーブルの洗車予約情報をキャンセルする
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <returns>処理結果コード</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する</exception>
        /// <exception cref="ApplicationException">DB更新エラーの場合に送出する</exception>
        public string CancelWashReservation(decimal NotifyVisitID)
        {
            // 来店通知ID
            if (NotifyVisitID == 0)
            {
                throw new ArgumentException("Invalid value of argument [NotifyVisitID]");
            }

            // 洗車予約情報をキャンセルする
            this.DbContext.NotifyVisitInfomation.UpdateWashReservationCancel(NotifyVisitID);

            return ResultCode.Success;
        }

        /// <summary>
        /// 退店処理
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <param name="LeaveTime">退店日時</param>
        /// <param name="CancelFlag">キャンセルフラグ(0:退店、1:退店キャンセル)</param>
        /// <returns>処理結果コード</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する</exception>
        /// <exception cref="ApplicationException">DB更新エラーの場合に送出する</exception>
        public string Leave(decimal NotifyVisitID, DateTime? LeaveTime, string CancelFlag)
        {
            var watch = Stopwatch.StartNew();
            Log.Info(string.Format("{0} Begin. ", MethodBase.GetCurrentMethod().Name));
            // 来店通知ID
            if (NotifyVisitID == 0)
            {
                throw new ArgumentException("Invalid value of argument [NotifyVisitID]");
            }
            // 来店通知ID
            if (string.IsNullOrEmpty(CancelFlag))
            {
                throw new ArgumentException("Invalid value of argument [CancelFlag]");
            }
            else
            {
                // 退店日時
                if (CancelFlag == "0" && LeaveTime == null)
                {
                    throw new ArgumentException("Invalid value of argument [LeaveTime]");
                }
            }

            // 退店処理
            if (CancelFlag == "0")
            {
                // 退店日時を更新する
                this.DbContext.NotifyVisitInfomation.UpdateTaitenDt(NotifyVisitID, LeaveTime);
                // 来店通知の取得
                var model = GetRaitenTutiOrg(NotifyVisitID);
                // 洗車枠の確認
                if (model.NoWash != null && model.NoWash.Value != 0)
                {
                    var washList = this.ServiceContext.VehicleWash.GetWashPlanInfo(model.CdKaisya, model.CdTenpo, model.CdVcl, null, NotifyVisitID);
                    // 洗車枠がなければ、来店通知の洗車枠情報をクリア
                    // ※すでに洗車が完了している場合など、洗車枠が残っている場合は、クリアしない
                    if (washList.Count == 0)
                    {
                        CancelWashReservation(NotifyVisitID);
                    }
                }
                // ご用命リストテーブルにステータスを更新する
                this.DbContext.NotifyVisitInfomation.UpdateTVWL021TStatusCDLeave(NotifyVisitID, false);
                // 申し送りリストテーブルにステータスを更新する
                this.DbContext.NotifyVisitInfomation.UpdateTVWL022TStatusCDLeave(NotifyVisitID, false);
            }
            else if (CancelFlag == "1")
            {
                // 退店日時を更新する
                this.DbContext.NotifyVisitInfomation.UpdateTaitenDt(NotifyVisitID, null);
                // ご用命リストテーブルにステータスを更新する
                this.DbContext.NotifyVisitInfomation.UpdateTVWL021TStatusCDLeave(NotifyVisitID, true);
                // 申し送りリストテーブルにステータスを更新する
                this.DbContext.NotifyVisitInfomation.UpdateTVWL022TStatusCDLeave(NotifyVisitID, true);
            }
            this.ServiceContext.GoyomeiService.UpdateGoyomeiAggregation(NotifyVisitID);

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
            return ResultCode.Success;
        }

        /// <summary>
        /// ご用命、メモに来店通知ID紐付け処理
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <returns>処理結果コード</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する</exception>
        /// <exception cref="ApplicationException">DB更新エラーの場合に送出する</exception>
        public string UpdateGoyomeiMemo(decimal NotifyVisitID)
        {
            // 来店通知ID
            if (NotifyVisitID == 0)
            {
                throw new ArgumentException("Invalid value of argument [NotifyVisitID]");
            }

            // ご用命リストテーブルに来店通知IDを更新する
            DataTable dt = this.DbContext.NotifyVisitInfomation.GetUpdateTargetGoyomeiIdReceptionCompletion(NotifyVisitID);

            if (dt != null && dt.Rows.Count != 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    string id = row["CD_GYMELIST"].ToString();

                    if (!string.IsNullOrWhiteSpace(id))
                    {
                        this.DbContext.NotifyVisitInfomation.UpdateTVWL021TStatusCD(NotifyVisitID, L0Constant.TVWL021TConst.CD_STATUS.Effectiveness, id);
                    }
                }
                this.ServiceContext.GoyomeiService.UpdateGoyomeiAggregation(NotifyVisitID);
            }

            // 申し送りリストテーブルに来店通知IDを更新する
            this.DbContext.NotifyVisitInfomation.UpdateTVWL022TCdRtuke(NotifyVisitID);

            return ResultCode.Success;
        }

        /// <summary>
        /// 来店通知テーブルの外出戻り日時を更新する処理
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <param name="DtGmodori">外出戻り日時</param>
        /// <returns>処理結果コード</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する</exception>
        /// <exception cref="ApplicationException">DB更新エラーの場合に送出する</exception>
        public string UpdateGaisyutuModoriDataTime(decimal NotifyVisitID, DateTime? DtGmodori)
        {
            var watch = Stopwatch.StartNew();
            Log.Info(string.Format("{0} Begin. ", MethodBase.GetCurrentMethod().Name));

            // 来店通知ID
            if (NotifyVisitID == 0)
            {
                throw new ArgumentException("Invalid value of argument [NotifyVisitID]");
            }

            // 来店通知を更新する
            int result = this.DbContext.NotifyVisitInfomation.UpdateGaisyutuModoriDt(NotifyVisitID, DtGmodori);

            // 更新されていない場合
            if (result == 0)
            {
                throw new ApplicationException("Invalid value of TVWL225T Data.");
            }

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
            return ResultCode.Success;
        }

        /// <summary>
        /// 来店通知IDから予約IDを取得する
        /// </summary>
        /// <param name="CdRtt">来店通知ID</param>
        /// <returns></returns>
        public decimal GetYoyakuCd(decimal CdRtt)
        {
            decimal CdYoyaku = 0;

            // ご用命リストテーブルに来店通知IDを更新する
            DataTable dt = this.DbContext.NotifyVisitInfomation.GetYoyakuCd(CdRtt);

            if (dt != null && dt.Rows.Count != 0)
            {
                CdYoyaku = Convert.ToDecimal(dt.Rows[0]["CD_YOYAKU"]);
            }

            return CdYoyaku;
        }

        /// <summary>
        /// 来店通知IDから代表予約IDを取得する
        /// </summary>
        /// <param name="CdRtt">来店通知ID</param>
        /// <returns></returns>
        public decimal GetRepresentYoyakuCdFromRttCd(decimal CdRtt)
        {
            decimal repYoyakuCd = 0;

            // 予約IDを取得する
            var yoyakuCd = GetYoyakuCd(CdRtt);

            if (yoyakuCd > 0)
            {
                // 代表予約IDを取得する
                repYoyakuCd = this.ServiceContext.ReservationService.GetRepresentYoyakuIdFromCdYoyaku(yoyakuCd);
            }
            
            return repYoyakuCd;
        }

        /// <summary>
        /// 顧客情報を取得
        /// </summary>
        /// <param name="CdCstmr">顧客ID</param>
        public TVWL010TDTO GetCustomerInfo(decimal CdCstmr)
        {
            TVWL010TDTO CustomerInfoDto = new TVWL010TDTO();
            DataTable dt = this.DbContext.NotifyVisitInfomation.GetCustomerInfo(CdCstmr);

            if (dt != null && dt.Rows.Count != 0)
            {
                CommonUtil.SetDTOValueFromDataTable(CustomerInfoDto, dt);
                return CustomerInfoDto;
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// 車両情報を取得
        /// </summary>
        /// <param name="CdVcl">車両ID</param>
        /// <param name="CdCstmr">顧客ID</param>
        public TVWL011TDTO GetCarInfo(decimal CdVcl, decimal CdCstmr)
        {
            TVWL011TDTO CarInfoDto = new TVWL011TDTO();
            DataTable dt = this.DbContext.NotifyVisitInfomation.GetCarInfo(CdVcl, CdCstmr);

            if (dt != null && dt.Rows.Count != 0)
            {
                CommonUtil.SetDTOValueFromDataTable(CarInfoDto, dt);
                return CarInfoDto;
            }
            else
            {
                return null;
            }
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
            return this.DbContext.NotifyVisitInfomation.GetRaitenStatusInfo(kaisyaCd, tenpoCd, CdVcl, CdCstmr);
        }

        #endregion

        #region 非公開メソッド

        /// <summary>
        /// 来店通知情報を取得する(TVWL225V)
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <returns>来店通知情報</returns>
        private NotifyVisitModel GetRaitenTuti(decimal NotifyVisitID)
        {
            DataTable dt = this.DbContext.NotifyVisitInfomation.GetNotifyVisitInfo(NotifyVisitID);

            // 該当データがない場合は例外創出
            if (dt.Rows.Count == 0)
            {
                throw new ApplicationException("TVWL225T does not exist");
            }

            NotifyVisitModel model = new NotifyVisitModel();
            CommonUtil.SetDTOValueFromDataTable(model, dt);

            return model;
        }


        /// <summary>
        /// 来店通知情報を取得する(TVWL225T)
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <returns>来店通知情報</returns>
        private NotifyVisitModel GetRaitenTutiOrg(decimal NotifyVisitID)
        {
            DataTable dt = this.DbContext.NotifyVisitInfomation.GetNotifyVisitInfoOrg(NotifyVisitID);

            // 該当データがない場合は例外創出
            if (dt.Rows.Count == 0)
            {
                throw new ApplicationException("TVWL225T does not exist");
            }

            NotifyVisitModel model = new NotifyVisitModel();
            CommonUtil.SetDTOValueFromDataTable(model, dt);

            return model;
        }


        #endregion

    }
}

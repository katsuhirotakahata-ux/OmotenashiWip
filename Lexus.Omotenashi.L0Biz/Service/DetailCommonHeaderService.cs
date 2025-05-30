using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Data;
using System.Linq;
using System.Text;

namespace Lexus.Omotenashi.L0Biz.Service
{
    /// <summary>
    /// 詳細画面共通ヘッダ情報サービス
    /// </summary>
    public class DetailCommonHeaderService : BaseService<L0ServiceContext, L0DbAccessContext>, IDetailCommonHeaderService
    {

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext">サービスコンテキスト</param>
        public DetailCommonHeaderService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        #region 公開定数
        /// <summary>
        /// 来店受付
        /// </summary>
        public const string RAITEN_UKETUKE = "0";

        /// <summary>
        /// 来店中
        /// </summary>
        public const string RAITEN_CHU = "1";

        /// <summary>
        /// その他（データがないなど）
        /// </summary>
        public const string RAITEN_ETC = "9";

        #endregion

        #region 非公開定数
        /// <summary>
        /// 名前変更可能ID
        /// </summary>
        public const string CHANGEABLE_ID = "IC9L20101";

        #endregion

        /// <summary>
        /// 詳細画面共通ヘッダに出力する、予約情報あるいは来店情報を読み込みます
        /// </summary>
        /// <param name="yoyakuCd">予約ID</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="nameChangeFlgScreen">名前編集フラグ（画面単位の名前編集可否）</param>
        /// <returns>詳細画面共通ヘッダ情報</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する。</exception>
        public OC9L00229Model LoadDetailCommonHeaderInfo(decimal? yoyakuCd, decimal? rttCd, decimal? vclCd, decimal? cstmrCd, string tenpoCd, string nameChangeFlgScreen)
        {

            OC9L00229Model headerInfo = new OC9L00229Model();
            DetailCommonHeaderDTO dto = null;

            // 引数チェック
            if (!CheckId(yoyakuCd) && !CheckId(rttCd) && (!CheckId(cstmrCd) && !CheckId(vclCd)))
            {
                // おもてなし-1190 sh.ka 2019/07/19 START
                //throw new ArgumentException("引数エラー");
                throw new ArgumentException("引数エラー" + string.Format("<yoyakuCd:{0},rttCd:{1},cstmrCd:{2},vclCd:{3},cstmrCd:{4},tenpoCd:{5}>"
                    , yoyakuCd == null ? "null" : yoyakuCd.ToString(), rttCd == null ? "null" : rttCd.ToString(), cstmrCd == null ? "null" : cstmrCd.ToString()
                    , vclCd == null ? "null" : vclCd.ToString(), cstmrCd == null ? "null" : cstmrCd.ToString(), tenpoCd == null ? "null" : tenpoCd.ToString()));
                // おもてなし-1190 sh.ka 2019/07/19 END
            }

            if (CheckId(rttCd))
            {
                // 来店通知
                // 来店通知情報取得
               decimal cstmr = cstmrCd == null ? 0 : cstmrCd.Value;
                dto = this.DbContext.DetailCommonHeader.GetRaitenInfo(rttCd.Value, cstmr);
                if (!string.IsNullOrWhiteSpace(dto.MjVclpicnm))
                {
                    headerInfo.MjVclpicnm = Path.Combine(ConfigurationManager.AppSettings["CarPicturePath"], dto.MjVclpicnm);
                }
                else
                {
                    headerInfo.MjVclpicnm = string.Empty;
                }
            }
            else if (CheckId(yoyakuCd))
            {
                // 予約
                // 来店予定リストDB情報取得
                dto = this.DbContext.DetailCommonHeader.GetRaitenYoteiInfo(yoyakuCd.Value);
            }
            else
            {
                // 新規
                // おもてなし_顧客基本情報、おもてなし_車両基本情報取得
                dto = this.DbContext.DetailCommonHeader.GetOmotenashiInfo(vclCd.Value, cstmrCd.Value, tenpoCd);

                // 共通関数を使用して、eケア有無フラグの設定を行う
                List<CustomerDetailsECareModel> eCareList = this.ServiceContext.ECareService.GetECareList(dto.CdKaisya, dto.CdTenpo, dto.CdVcl, dto.CdCstmr);
                if (eCareList == null || !eCareList.Any())
                {
                    dto.FgEkea = L2Constant.TVWL225TConst.FG_EKEA.Off;
                }
                else
                {
                    dto.FgEkea = L2Constant.TVWL225TConst.FG_EKEA.On;
                }

                // 誕生日フラグを取得する（とりあえず本日）
                dto.FgTanjyobi = this.DbContext.NotifyVisitRepository.GetFgTanjyobi(dto.CdKaisya, dto.CdDcstmr);
            }

            // 留意事項とリコール・キャンペーンの取得
            List<CautionDTO> ryuuiList = new List<CautionDTO>();
            bool recall = false;

            // データが取得できなかった場合、取得を行わない
            if (dto.CdVcl != 0 || dto.CdCstmr != 0)
            {
                ryuuiList = this.DbContext.CustomerDetails.GetCautionList(dto.CdKaisya, dto.CdTenpo, dto.CdVcl, dto.CdCstmr);

                //リコール・キャンペーン取得API
                recall = this.ServiceContext.OmotenashiSyaryoService.HasRecallSC(dto.CdVcl, dto.CdCstmr);
            }

            // 誕生日リストの取得
            List<string> birthdayList = new List<string>();
            if (!string.IsNullOrEmpty(dto.CdDcstmr) && dto.CdDcstmr != "0")
            {
                var birth = this.DbContext.CustomerDetails.GetCustomerBirthday(dto.CdKaisya, dto.CdDcstmr);
                if (birth != null)
                {
                    birthdayList.Add(birth.DdSeinen);
                }

                // 基幹顧客IDがある場合のみ、家族と本人の誕生日を取得する
                // おもてなし-664　本人の誕生日のみを取得するので、家族の誕生日の取得処理を削除する
                //List<FamilyBirthdayDTO> birthdayDtoList = this.DbContext.CustomerDetails.GetCustomerFamilyBirthday(dto.CdKaisya, dto.CdDcstmr, birth==null);
                
                //foreach (FamilyBirthdayDTO birthdayDto in birthdayDtoList)
                //{
                //    if (!string.IsNullOrEmpty(birthdayDto.DdSeinen) && birthdayDto.DdSeinen != "00000000")
                //    {
                //        birthdayList.Add(birthdayDto.DdSeinen);
                //    }
                //}
            }
            //Ltcフラグの取得
            string ltcFlg = "";
            if (dto.CdCstmr != 0)
            {
                ltcFlg = this.DbContext.CustomerDetails.GetLtcFlag(dto.CdCstmr, dto.CdKaisya);
            }
            headerInfo.KbLtc = ltcFlg;
                
            SetModel(headerInfo, dto, ryuuiList, recall, birthdayList, nameChangeFlgScreen);

            return headerInfo;
        }

        /// <summary>
        /// 検索結果をモデルにセットする
        /// </summary>
        /// <param name="model">詳細画面共通ヘッダモデル</param>
        /// <param name="dto">検索結果</param>
        /// <param name="ryuuiList">留意事項リスト</param>
        /// <param name="hasRecallSC">リコールキャンペーンフラグ</param>
        /// <param name="birthdayList">誕生日リスト</param>
        /// <param name="nameChangeFlgScreen">名前編集フラグ（画面単位の名前編集可否）</param>
        private void SetModel(OC9L00229Model model, DetailCommonHeaderDTO dto, List<CautionDTO> ryuuiList, bool hasRecallSC, List<string> birthdayList, string nameChangeFlgScreen)
        {

            StringBuilder sb = new StringBuilder();
            sb.Append(dto.KnOkyakuseMeigi).Append(" ").Append(dto.KnOkyakumeMeigi);
            model.KnOkyakuMeigi = sb.ToString().Trim();

            sb.Clear();
            sb.Append(dto.KnOkyakuseSiyo).Append(" ").Append(dto.KnOkyakumeSiyo);
            model.KnOkyakuSiyo = sb.ToString();

            model.KjOkyakuMeigi = dto.KjOkyakumMeigi;
            model.KjOkyakuSiyo = dto.KjOkyakumSiyo;

            sb = new StringBuilder();
            if (!string.IsNullOrWhiteSpace(dto.KjKyayobi1) && !string.IsNullOrWhiteSpace(dto.KjKyayobi2))
            {
                sb.Append(dto.KjKyayobi1).Append("/").Append(dto.KjKyayobi2);
            }
            else
            {
                sb.Append(!string.IsNullOrEmpty(dto.KjKyayobi2) ? dto.KjKyayobi2 : dto.KjKyayobi1);
            }
            model.KjKyayobi = sb.ToString();

            model.KjZokusei = dto.MjKyakuzokusei;
            model.KjStaff = dto.SyainseiYaku;
            model.KjTantoTenpo = dto.KjTentanms;
            model.KjRikusim = dto.KjRikusim;
            model.KbNosyashu = dto.KbNosyasyu;
            model.CdNogyotaid = dto.KbNosgyotaid;
            model.NoNoseiri = dto.NoNoseiri;
            model.MjSyasyu = dto.MjSyasyu;

            if (!string.IsNullOrEmpty(dto.MjColor))
            {
                sb = new StringBuilder();
                sb.Append("(").Append(dto.MjColor).Append(")");
                model.MjColor = sb.ToString();
            }

            model.FgEkea = dto.FgEkea;
            model.Zenkairaitenbi = dto.DtUketsike;
            model.Zenkairaitenmokuteki = dto.MjUmokuteki;
            if (hasRecallSC)
            {
                model.Campaign = "あり"; // キャンペーン
            }
            else
            {
                model.Campaign = "&nbsp;"; // キャンペーン
            }
            model.FgTanjyobi = dto.FgTanjyobi; // 誕生日
            if (!string.IsNullOrEmpty(dto.MjSntagyme) && !dto.MjSntagyme.Equals("0"))
            {
                    model.FgGoyomei = "1";
            }
            if (!string.IsNullOrEmpty(dto.MjDaisyame) && !dto.MjDaisyame.Equals("0"))
            {
                model.FgDaisya = "1";
            }

            if (ryuuiList.Count > 0)
            {
                model.FgRyuui = "1";
            }

            if (!string.IsNullOrEmpty(dto.CdTodoid) && dto.CdTodoid != "0")
            {
                model.FgMoushiokuri = "1";
            }

            model.CdCstmr = dto.CdCstmr;
            model.CdVcl = dto.CdVcl;
            model.CdRtt = dto.CdRtt;

            // 誕生日リスト
            model.BirthdayList = JsonConvert.SerializeObject(birthdayList);
            if (birthdayList != null && birthdayList.Count != 0 && birthdayList[0].Length == 8) 
            {
                // 誕生日
                model.Birthday = birthdayList[0].Substring(4, 2) + "/" + birthdayList[0].Substring(6, 2);
            }

            // 名前変更フラグ
            if (nameChangeFlgScreen == "1" && string.IsNullOrWhiteSpace(dto.CdDcstmr))
            {
                // 来店以降で基幹顧客IDがなければ変更可能
                model.NameChangeFlg = "1";
            }
            else
            {
                model.NameChangeFlg = "0";
            }

            // 名前なし時表示名称
            if (dto.CdYoyaku != 0)
            {
                model.KjOkyakuDefault = "予約お客様";
            }
            else
            {
                model.KjOkyakuDefault = "新規お客様";
            }
        }

        /// <summary>
        /// IDチェック(null か 0 ならfalse)
        /// </summary>
        /// <param name="id">ID</param>
        /// <returns>True/False</returns>
        private bool CheckId(decimal? id)
        {
            if (id == null || id == 0)
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// 以下のDBの客さま名漢字とカナを更新します
        /// おもてなし_顧客基本、来店通知、来店予約
        /// </summary>
        /// <param name="cstmrCd">顧客ID</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="kjOkyakum">お客さま名漢字</param>
        /// <param name="knOkyakuse">お客さま名カナ姓</param>
        /// <param name="knOkyakume">お客さま名カナ名</param>
        /// <returns>処理結果</returns>
        public string UpdateKjOkyakum(decimal cstmrCd, decimal rttCd, string kjOkyakum, string knOkyakuse, string knOkyakume)
        {
            // おもてなし_顧客基本
            this.DbContext.DetailCommonHeader.UpdateKjOkyakum(cstmrCd, kjOkyakum, knOkyakuse, knOkyakume);

            // 来店通知更新
            if (rttCd != 0)
            {
                string newFlg = L2Constant.TVWL225TConst.FG_NEW.Existing;
                if (string.IsNullOrEmpty(kjOkyakum) && string.IsNullOrEmpty(knOkyakuse) && string.IsNullOrEmpty(knOkyakume))
                {
                    // 入力内容が空であれば、新規フラグを新規で更新
                    newFlg = L2Constant.TVWL225TConst.FG_NEW.New;
                }
                this.DbContext.DetailCommonHeader.UpdateKjSiyom(rttCd, kjOkyakum, knOkyakuse, knOkyakume, newFlg);
            }

            // 来店予定リスト更新
            this.DbContext.DetailCommonHeader.UpdateKjSiyomToReservation(cstmrCd, kjOkyakum, knOkyakuse, knOkyakume);

            return "OK";
        }

        /// <summary>
        /// 来店状態を取得する
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>来店状態("0":来店受付 "1":来店中 "9":その他)</returns>
        public string GetRaitenStatus(decimal cdRtt)
        {
            var raitenData = new NotifyVisitModel();
            var dtRaitenTuti = this.DbContext.ReceptionRepository.GetRaitenTutiData(cdRtt);
            if (dtRaitenTuti.Rows.Count == 0)
            {
                return RAITEN_ETC;
            }

            CommonUtil.SetDTOValueFromDataTable(raitenData, dtRaitenTuti);

            if (L2Constant.TVWL225TConst.CD_UKEST.ReceptionComplete.Equals(raitenData.CdUkest))
            {
                return RAITEN_CHU;
            }
            else if (L2Constant.TVWL225TConst.CD_UKEST.Untreated.Equals(raitenData.CdUkest)
                || L2Constant.TVWL225TConst.CD_UKEST.Welcome.Equals(raitenData.CdUkest)
                || L2Constant.TVWL225TConst.CD_UKEST.WatchReceptioComplete.Equals(raitenData.CdUkest))
            {
                return RAITEN_UKETUKE;
            }

            return RAITEN_ETC;
        }
    }
}
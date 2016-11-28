using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L1Biz.Service.Interface;
using Lexus.Omotenashi.L1DbAccess;
using Lexus.Omotenashi.L1DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.Common.Util;
using System.Globalization;

namespace Lexus.Omotenashi.L1Biz.Service
{
    public class GetReservationBatchService : BaseService<L1ServiceContext, L1DbAccessContext>, IGetReservationBatchService
    {
        // 納車区分定数定義
        const string strMati = "0";
        const string strNobiki = "1";
        const string strNousya = "2";
        const string strHikitori = "3";
        const string strAzukari = "4";

        // 入庫、引渡定数定義
        const string strNyuko = "1";
        const string strHikiwatasi = "2";

        // 来店目的コード編集用定数（10:サービス、20:洗車、99:その他）
        const string strCarwash = "洗車";
        const string strRaitenService = "10";
        const string strRaitenCarwash = "20";
        const string strRaitenOther = "99";

        // 店舗コードの項目長定義
        const int tenpoItemLength = 3;

        // SMB予約IDの項目長定義
        const int raitenIdItemLength = 10;

        // 顧客分類編集用定義
        const string strKubunSinsya = "1";
        const string strKubunCPO = "2";
        const string strSinsya = "新";
        const string strCPO = "ＣＰＯ";

        // 通知用来店目的編集用定義
        const int svkategrLength = 2;

        // 予約新規作成用予約ID定義
        const string strNewRaitenId = "9";
        const int newraitenIdItemLength = 9;

        // ステータス編集用定義
        const string strStatusRaitenyotei = "01"; 

        public GetReservationBatchService(L1ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        /// <summary>
        /// 他システムＤＢを抽出し、項目編集後「来店予定リストＤＢ」にマージします
        /// </summary>
        public void GetReservationBatch(string strKaisya, string strTenpo, string strCurrentDate = null)
        {
            // 最新更新日を取得
            var GetLastest = this.DbContext.LastestUpdate.GetLastestUpdate(strKaisya,strTenpo);
            string strLastestDatefrom = GetLastest.DtLastUpdatefrom;
            string strLastestDateto = GetLastest.DtLastUpdateto;

            // 処理当日を取得
            if (string.IsNullOrEmpty(strCurrentDate))
            {
                strCurrentDate = DateTime.Now.ToString("yyyyMMdd");
            }
#if DEBUG
                strCurrentDate = "20160901";
                strLastestDatefrom = "2016/08/01 16:05:00";
#endif
            // SMB、ai21、i-CROP-jを抽出（入庫出庫日が処理当日以降かつ、SMBの更新日が最新更新日自以降（最新更新日至まで）で検索）
            var Getlist = this.DbContext.GetReservationBatch.GetReservationBatch(strKaisya, strTenpo, strCurrentDate, strLastestDatefrom, strLastestDateto);

            // 抽出件数をログ出力
            Log.Info(string.Format("GetReservationBatch. count:{0} ", Getlist.Count));

            // 抽出したリストを１件ずつ検索し、項目を編集する
            foreach (GetReservationBatchDTO dto in Getlist)
            {
                ReservationDTO update = new ReservationDTO();

                // 会社、店舗、お客様コード
                update.CdKaisya = dto.CdKaisya;
                update.CdTenpo = dto.CDTENPO.PadRight(tenpoItemLength);

                update.CdOkyaku = string.Empty;
                if (!string.IsNullOrEmpty(dto.CDOKYAKU))
                {
                    update.CdOkyaku = dto.CDOKYAKU;
                }
                // 電話番号
                update.NoTel = dto.NOTEL ?? string.Empty;

                // SMB予約ID
                update.CdSmbyoyaku = dto.CDRAITENID.PadLeft(raitenIdItemLength, '0');

                // 顧客ID、車両ID、ToDoID
                update.CdCstmr = "";
                update.CdVcl = "";
                update.CdTodoid = "";

                // 来店予定日、予定時間、引渡予定日、引渡時間の編集
                update.DtYoyaku = string.Empty;
                update.TmYotei = string.Empty;
                switch (dto.KBNOUSYA)
                {
                    // 待ち
                    case strMati:
                        update.DtYoyaku = dto.DDYOTEI;
                        update.TmYotei = dto.TMYOTEI;
                        update.DdHkyotei = dto.DTSYUKOYT.ToString("yyyyMMdd");
                        update.TmHkyotei = dto.DTSYUKOYT.ToString("HHmm");
                        break;
                    // 納引
                    case strNobiki:
                        update.DtYoyaku = dto.HDATE;
                        update.TmYotei = dto.HTIME;
                        update.DdHkyotei = dto.NDATE;
                        update.TmHkyotei = dto.NTIME;
                        break;
                    // 納車
                    case strNousya:
                        update.DtYoyaku = dto.DDYOTEI;
                        update.TmYotei = dto.TMYOTEI;
                        update.DdHkyotei = dto.NDATE;
                        update.TmHkyotei = dto.NTIME;
                        break;
                    // 引取
                    case strHikitori:
                        update.DtYoyaku = dto.HDATE;
                        update.TmYotei = dto.HTIME;
                        update.DdHkyotei = dto.DTSYUKOYT.ToString("yyyyMMdd");
                        update.TmHkyotei = dto.DTSYUKOYT.ToString("HHmm");
                        break;
                    // 預り
                    case strAzukari:
                        update.DtYoyaku = dto.DDYOTEI;
                        update.TmYotei = dto.TMYOTEI;
                        update.DdHkyotei = dto.DTSYUKOYT.ToString("yyyyMMdd");
                        update.TmHkyotei = dto.DTSYUKOYT.ToString("HHmm");
                        break;
                    default:
                        update.DtYoyaku = dto.DDYOTEI;
                        update.TmYotei = dto.TMYOTEI;
                        update.DdHkyotei = dto.DTSYUKOYT.ToString("yyyyMMdd");
                        update.TmHkyotei = dto.DTSYUKOYT.ToString("HHmm");
                        break;
                }
                // お客様名カナ（ユーティリティを使用）
                update.KnOkyakuse = dto.KNOKYAKUSE ?? string.Empty;
                update.KnOkyakume = dto.KNOKYAKUME ?? string.Empty;
                if (!string.IsNullOrEmpty(dto.KNOKYAKUSE))
                {
                    update.KnOkyakuse = ChangeUtility.ChangecompanyName(dto.KNOKYAKUSE);
                }
                if (!string.IsNullOrEmpty(dto.KNOKYAKUME))
                {
                    update.KnOkyakume = ChangeUtility.ChangecompanyName(dto.KNOKYAKUME);
                }

                // お客様名漢字（ユーティリティを使用）
                update.KjOkyakum1 = dto.KJOKYAKUM1 ?? string.Empty;
                update.KjOkyakum2 = dto.KJOKYAKUM2 ?? string.Empty;
                if (!string.IsNullOrEmpty(dto.KJOKYAKUM1))
                {
                    update.KjOkyakum1 = ChangeUtility.ChangecompanyName(dto.KJOKYAKUM1);
                }
                if (!string.IsNullOrEmpty(dto.KJOKYAKUM2))
                {
                    update.KjOkyakum2 = ChangeUtility.ChangecompanyName(dto.KJOKYAKUM2);
                }

                // 車両登録NO
                update.CdNorikusi = dto.CDNORIKUSI ?? string.Empty;
                update.KjRikusim = dto.KJRIKUSIM ?? string.Empty;
                update.KbNosyasyu = dto.KBNOSYASYU ?? string.Empty;
                update.CdNogyotai = dto.CDNOGYOTAI ?? string.Empty;
                update.NoNoseiri = dto.NONOSEIRI ?? string.Empty;

                // 車名
                update.MjSyamei = dto.MJSYAMEI ?? string.Empty;

                // 代車登録NO
                update.CdDnorikusi = dto.CDDNORIKUSI ?? string.Empty;
                update.KjDrikusim = dto.KJDRIKUSIM ?? string.Empty;
                update.KbDnosyasyu = dto.KBDNOSYASYU ?? string.Empty;
                update.CdDnogyotai = dto.CDDNOGYOTAI ?? string.Empty;
                update.NoDnoseiri = dto.NODNOSEIRI ?? string.Empty;
                
                // 代車名
                update.MjDaisyame = dto.MJDAISYAME ?? string.Empty;

                // 車両色 （ユーティリティを使用）
                update.KjColor = string.Empty;
                update.CdColor = dto.CDCOLOR ?? string.Empty;
                if (!string.IsNullOrEmpty(update.CdColor))
                {
                    update.KjColor = ChangeUtility.ChangeColorName(update.CdColor);
                }

                // 顧客分類（新中区分）
                update.KjBunrui = string.Empty;
                if (!string.IsNullOrEmpty(dto.KBSINCYU))
                {
                    if (dto.KBSINCYU == strKubunSinsya)
                    {
                        update.KjBunrui = strSinsya;
                    }
                    else if (dto.KBSINCYU == strKubunCPO)
                    {
                        update.KjBunrui = strCPO;
                    }
                }

                // 購入店舗
                update.KjHantenpo = dto.KJTENTANMS ?? string.Empty;

                // 担当ＳＣ
                int surnameLength = 0;
                update.CdTntsc = string.Empty;
                update.KjTanto = string.Empty;
                if (!string.IsNullOrEmpty(dto.KJSYAINMEI))
                {
                    update.CdTntsc = dto.CDSYAIN;
                    surnameLength = dto.KJSYAINMEI.IndexOf("　");
                    if (surnameLength > 0)
                    {
                        update.KjTanto = dto.KJSYAINMEI.Substring(0, surnameLength - 1);
                    }
                    else
                    {
                        update.KjTanto = dto.KJSYAINMEI;
                    }
                }

                // 担当サービス
                // エンジニア単位
                update.StallKjSyainmei = string.Empty;
                if (!string.IsNullOrEmpty(dto.STALLKJSYAINMEI))
                {
                    surnameLength = dto.STALLKJSYAINMEI.IndexOf("　");
                    if (surnameLength > 0)
                    {
                        update.StallKjSyainmei = dto.STALLKJSYAINMEI.Substring(0, surnameLength - 1);
                    }
                    else
                    {
                        update.StallKjSyainmei = dto.STALLKJSYAINMEI;
                    }
                }
                    // ストール単位
                else if (!string.IsNullOrEmpty(dto.STALLSYAINM))
                {
                    surnameLength = dto.STALLSYAINM.IndexOf("　");
                    if (surnameLength > 0)
                    {
                        update.StallKjSyainmei = dto.STALLSYAINM.Substring(0, surnameLength - 1);
                    }
                    else
                    {
                        update.StallKjSyainmei = dto.STALLSYAINM;
                    }
                }

                // 車検満了日
                if (!string.IsNullOrEmpty(dto.DDSYKNMANR))
                {
                    update.DdSyknmanr = DateTime.Parse(dto.DDSYKNMANR);
                }

                // 初度登録日
                if (!string.IsNullOrEmpty(dto.DDSYODOTOR))
                {
                    update.DdSyodotor = DateTime.Parse(dto.DDSYODOTOR);
                }

                // 走行キロ
                update.NuSokoukm = dto.NUSOUKOUKM ?? string.Empty;

                // 重要メモ
                update.MjZyuyomem = dto.MJZYUYOMEM ?? string.Empty;

                // SMBメモ
                update.MjSmbmem = dto.MJYOYKMEMO ?? string.Empty;

                // 活動コード
                update.CdNyushukko = string.Empty;
                if (!string.IsNullOrEmpty(dto.KBNOUSYA))
                {
                    // 「入庫：1」＋「納車区分：0～5」を設定（活動名称マスタに準拠）
                    update.CdNyushukko = strNyuko + dto.KBNOUSYA;
                }
                // 使用者
                update.MjSiyosya = dto.MJSIYOSYA ?? string.Empty;

                // ステータス (来店予定「01」を設定　insert時は格納するが、update時は格納しない）
                update.CdStatus = strStatusRaitenyotei;

                //本人と家族の生年月日から誕生日フラグを設定する
                if (IsBirthdayRecent(dto))
                {
                    update.KbExtbirth = "1";
                }
                else
                {
                    update.KbExtbirth = "0";
                }

                //eケアフラグ
                if (IsApplyEcare(dto, strCurrentDate))
                {
                    update.KbExtecare = "1";
                }
                else
                {
                    update.KbExtecare = "0";
                }

                update.KbExtvip = "0";

                Boolean blUpd = true;
                // 来店目的 サービスカテゴリ名称を来店目的に格納
                update.CdMokuteki = strRaitenOther;
                if (!string.IsNullOrEmpty(dto.CDSVKATEGR))
                {
                    if (!string.IsNullOrEmpty(dto.MJKATEGRME))
                    {
                        if (dto.MJKATEGRME.IndexOf(strCarwash) >= 0)
                        {
                            update.CdMokuteki = strRaitenCarwash;
                        }
                        else
                        {
                            update.CdMokuteki = strRaitenService;
                        }
                    }
                    // 通知用来店目的名称の編集
                    string strSvkategrCd = dto.CDSVKATEGR.PadRight(svkategrLength);
                    update.MjMokua = string.Empty;
                    update.MjMokup = string.Empty;
                    var GetRaitenmokuteki = this.DbContext.GetRaitenMokutekiConversion.GetRaitenMokutekiConversion(dto.CdKaisya, dto.CDTENPO, strSvkategrCd);
                    if (GetRaitenmokuteki != null)
                    {
                        update.MjMokua = GetRaitenmokuteki.MjMokua;
                        update.MjMokup = GetRaitenmokuteki.MjMokup;
                    }
                }
                else
                {
                    blUpd = false;
                }

                if (blUpd)
                {
                    // おもてなし「来店予定リストＤＢ」更新呼び出し
                    this.DbContext.Updreservation.UpdReservation(update);

                    // 更新したSMB予約の更新日時を採取
                    GetLastest.DtLastUpdatefrom = dto.DTKOSIN;

                    // 納車区分が「納引、納車、引取、預り」の場合は、
                    // 引渡または納車用の予約を新たに作成
                    // 予約IDは新規に振り直し作成
                    // 活動コードは「引渡：2」＋「納車区分：1～4」を設定（活動名称マスタに準拠）
                    if (!string.IsNullOrEmpty(dto.KBNOUSYA))
                    {
                        switch (dto.KBNOUSYA)
                        {
                            // 納引 
                            case strNobiki:
                                // 納車日時を設定
                                update.DtYoyaku = dto.NDATE;
                                update.TmYotei = dto.NTIME;
                                update.DdHkyotei = dto.NDATE;
                                update.TmHkyotei = dto.NTIME;
                                update.CdNyushukko = strHikiwatasi + dto.KBNOUSYA;
                                update.CdSmbyoyaku = strNewRaitenId + dto.CDRAITENID.PadLeft(newraitenIdItemLength, '0');
                                this.DbContext.Updreservation.UpdReservation(update);
                                break;
                            // 納車
                            case strNousya:
                                // 納車日時を設定、活動は「納車」を設定
                                update.DtYoyaku = dto.NDATE;
                                update.TmYotei = dto.NTIME;
                                update.DdHkyotei = dto.NDATE;
                                update.TmHkyotei = dto.NTIME;
                                update.CdNyushukko = strHikiwatasi + dto.KBNOUSYA;
                                update.CdSmbyoyaku = strNewRaitenId + dto.CDRAITENID.PadLeft(newraitenIdItemLength, '0');
                                this.DbContext.Updreservation.UpdReservation(update);
                                break;
                            // 引取
                            case strHikitori:
                                // 出庫日時を設定、活動は「引渡」を設定
                                update.DtYoyaku = dto.DDYOTEI;
                                update.TmYotei = dto.TMYOTEI;
                                update.DdHkyotei = dto.DDYOTEI;
                                update.TmHkyotei = dto.TMYOTEI;
                                update.CdNyushukko = strHikiwatasi + dto.KBNOUSYA;
                                update.CdSmbyoyaku = strNewRaitenId + dto.CDRAITENID.PadLeft(newraitenIdItemLength, '0');
                                this.DbContext.Updreservation.UpdReservation(update);
                                break;
                            // 預り
                            case strAzukari:
                                // 出庫日時を設定、活動は「引渡」を設定
                                update.DtYoyaku = dto.WDATE;
                                update.TmYotei = dto.WTIME;
                                update.DdHkyotei = dto.WDATE;
                                update.TmHkyotei = dto.WTIME;
                                update.CdNyushukko = strHikiwatasi + dto.KBNOUSYA;
                                update.CdSmbyoyaku = strNewRaitenId + dto.CDRAITENID.PadLeft(newraitenIdItemLength, '0');
                                this.DbContext.Updreservation.UpdReservation(update);
                                break;
                            default:
                                break;
                        }
                    }
                }
            }
            // 最新更新日マスタを更新
            this.DbContext.UpdLastestUpdate.UpdLastestUpdate(GetLastest);
        }

        /// <summary>
        /// 使用者または家族の誕生日が来店予定日の直近であるかどうか
        /// </summary>
        /// <param name="dto">GetReservationBatchDTO</param>
        /// <returns></returns>
        private bool IsBirthdayRecent(GetReservationBatchDTO dto)
        {
            //本人の誕生日を判定
            if (dto.DDSEINEN != null && InRegion(dto.DDSEINEN, dto.DDYOTEI))
            {
                return true;
            }

            //家族の誕生日を判定
            if (dto.FMLBTHS == null)
            {
                return false;
            }
            foreach (var bday in dto.FMLBTHS)
            {
                if (InRegion(bday, dto.DDYOTEI))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// 直近の前後7日間かどうか判定する
        /// </summary>
        /// <param name="dts">日付を表す8桁文字列</param>
        /// <param name="yoteibi">来店予定年月日</param>
        /// <returns></returns>
        private bool InRegion(string dts, string yoteibi)
        {
            int beforeDays = -7;
            int afterDays = 7;

            //現在日時を日付型に変換
            string formattedToday = string.Format("{0}/{1}/{2}", yoteibi.Substring(0, 4), yoteibi.Substring(4, 2), yoteibi.Substring(6, 2));
            DateTime dtToday;
            if (!DateTime.TryParse(formattedToday, out dtToday))
            {
                return false;
            }

            //対象の生年月日を現在年で生成
            string formatted = string.Format("{0}/{1}/{2}", dtToday.Year.ToString(), dts.Substring(4, 2), dts.Substring(6, 2));
            DateTime dtBirthday;
            if (!DateTime.TryParse(formatted, out dtBirthday))
            {
                return false;
            }

            DateTime begind = dtToday.AddDays(beforeDays);
            DateTime endd = dtToday.AddDays(afterDays);

            if (dtBirthday >= begind && dtBirthday <= endd)
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// eケアに該当するかどうか
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        private bool IsApplyEcare(GetReservationBatchDTO dto, string strToday)
        {
            DateTime today = DateTime.Parse(string.Format("{0}/{1}/{2}", strToday.Substring(0, 4), strToday.Substring(4, 2), strToday.Substring(6, 2)));

            //ワーニング日時が設定されていなかったらfalse
            DateTime warningbi;
            if (string.IsNullOrWhiteSpace(dto.DTWNGHASEI))
            {
                return false;
            }
            else
            {
                DateTime tempDt;
                if (DateTime.TryParseExact(dto.DTWNGHASEI, "yyyy/M/d H:m:s", 
                    DateTimeFormatInfo.InvariantInfo, System.Globalization.DateTimeStyles.None, out tempDt))
                {
                    warningbi = tempDt;
                }
                else
                {
                    //ワーニング日時を日付変換できなかったらfalse
                    return false;
                }
            }

            //最新入庫日と6ヶ月前の日時で新しい方を取得
            DateTime saisinbi;
            if (string.IsNullOrWhiteSpace(dto.DDSAISINNK))
            {
                //最新入庫日が無かったら6ヶ月前
                saisinbi = DateTime.Today.AddMonths(-6);
            }
            else
            {
                DateTime tempDt;
                if (DateTime.TryParse(dto.DDSAISINNK, out tempDt))
                {
                    if (tempDt >= today.AddMonths(-6))
                    {
                        //最新入庫日が6ヶ月前より新しかったら、最新日は入庫日
                        saisinbi = tempDt;
                    }
                    else 
                    {
                        saisinbi = today.AddMonths(-6);
                    }
                }
                else
                {
                    saisinbi = today.AddMonths(-6);
                }
            }

            //最新日よりワーニング日付が新しかったらtrue
            if (saisinbi < warningbi)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
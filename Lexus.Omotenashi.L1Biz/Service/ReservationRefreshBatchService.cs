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
using Lexus.Omotenashi.L0Biz.Service;
using Microsoft.VisualBasic;

namespace Lexus.Omotenashi.L1Biz.Service
{
    public class ReservationRefreshBatchService : BaseService<L1ServiceContext, L1DbAccessContext>, IReservationRefreshBatchService
    {
        #region 定数定義
        // プログラムID定数
        const string strProgramId = "BC9L10104";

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

        // データ取得先区分定義
        const string strKbSyutokuKikan = "1";

        #endregion

        public ReservationRefreshBatchService(L1ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        /// <summary>
        /// 来店予定DBの洗い替え
        /// </summary>
        /// <param name="strKaisya">会社コード</param>
        /// <param name="strTenpo">店舗コード</param>
        /// <param name="strCurrentDate">処理日</param>
        public void ReservationRefresh(string strKaisya, string strTenpo, string strCurrentDate = null)
        {
            // 設定ファイルに処理日指定が無い場合、処理当日を設定
            if (string.IsNullOrEmpty(strCurrentDate))
            {
                strCurrentDate = DateTime.Now.ToString("yyyyMMdd");
            }

            // 取得対象更新日、コンソール出力
            Console.WriteLine("TargetRange:{0} ~ ", strCurrentDate);
            // 取得対象更新日、ログ出力
            Log.Info(string.Format("TargetRange:{0} ~ ", strCurrentDate));

            // 来店予定DBを抽出（処理日以降）
            var yoyakuList = this.DbContext.ReservationRefreshBatch.ReservationRefresh(strKaisya, strTenpo, strCurrentDate);

            // 抽出件数をコンソール出力
            Console.WriteLine("ReservationRefresh. count:{0} ", yoyakuList.Count);
            // 抽出件数をログ出力
            Log.Info(string.Format("ReservationRefresh. count:{0} ", yoyakuList.Count));

            // 設定値マスタから顧客予備区分情報を取得
            var yobiList = GetYobiKubunList(strKaisya, strTenpo);

            // コード区分DBからコード区分情報を取得
            var codeKubunList = GetCodeKubunList(strKaisya, yobiList);

            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:Writing data started...", DateTime.Now);

            // 項目編集してDBに書き込む
            foreach (GetReservationBatchDTO dto in yoyakuList)
            {
                EditDetails(strCurrentDate, dto, yobiList, codeKubunList);
            }

            Console.WriteLine("GetReservationBatch. count:{0} ", yoyakuList.Count);
            Log.Info(string.Format("GetReservationBatch. count:{0} ", yoyakuList.Count));
        }

        /// <summary>
        /// 項目の編集・移送
        /// </summary>
        /// <param name="strCurrentDate">処理日時</param>
        /// <param name="dto">GetReservationBatchDTO</param>
        /// <param name="yobiList">顧客予備区分リスト</param>
        /// <param name="codeKubunList">コード区分リスト</param>
        private void EditDetails(string strCurrentDate, GetReservationBatchDTO dto, List<YobiKubun> yobiList, List<CodeKubunDTO> codeKubunList)
        {
            ReservationDTO update = new ReservationDTO();

            //// 会社、店舗
            update.CdKaisya = dto.CdKaisya;
            update.CdTenpo = dto.CDTENPO.PadRight(tenpoItemLength);

            //// お客様コード
            update.CdOkyaku = dto.CDOKYAKU ?? string.Empty;

            //// SMB予約ID
            //update.CdSmbyoyaku = dto.CDRAITENID.PadLeft(raitenIdItemLength, '0');

            update.CdYoyaku = dto.NOYOYAKUID;

            // 本人と家族の生年月日から誕生日フラグを設定する
            if (IsBirthdayRecent(dto))
            {
                update.KbExtbirth = "1";
            }
            else
            {
                update.KbExtbirth = "0";
            }

            // eケアフラグ
            if (IsApplyEcare(dto, strCurrentDate))
            {
                update.KbExtecare = "1";
            }
            else
            {
                update.KbExtecare = "0";
            }

            // 顧客予備区分10件のDictionaryを取得する
            var dicYobi = dto.GetDicKbkyayobiVal();

            // 顧客予備区分から○特フラグを設定する
            update.KbExtvip = "0";
            foreach (var item in yobiList)
            {
                var key = item.Column;
                if (!string.IsNullOrEmpty(key) &&
                    dicYobi.ContainsKey(key) &&
                    !string.IsNullOrEmpty(dicYobi[key]))
                {
                    update.KbExtvip = "1";
                    break;
                }
            }

            // おもてなし「来店予定リストＤＢ」更新呼び出し
            this.DbContext.Updreservation.UpdateReservationFlags(update);

        }

        /// <summary>
        /// 使用者または家族の誕生日が来店予定日の直近であるかどうか
        /// </summary>
        /// <param name="dto">GetReservationBatchDTO</param>
        /// <returns></returns>
        private bool IsBirthdayRecent(GetReservationBatchDTO dto)
        {
            //来店予定日が未設定の場合は判定不可のためfalse
            if (string.IsNullOrEmpty(dto.DDYOTEI) || dto.DDYOTEI.Length < 8)
            {
                return false;
            }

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
            //誕生日が未設定の場合は判定不可のためfalse
            if (string.IsNullOrEmpty(dts) || dts.Length < 8)
            {
                return false;
            }

            int beforeDays = -7;
            int afterDays = 7;

            //現在日時をDatetime変換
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

            //年またぎ調整
            if (dtToday.Month == 1 && dtBirthday.Month == 12)
            {
                dtBirthday = dtBirthday.AddYears(-1);
            }
            else if (dtToday.Month == 12 && dtBirthday.Month == 1)
            {
                dtBirthday = dtBirthday.AddYears(1);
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

        /// <summary>
        /// 登録ＮＯ業態コードを表示用に変換する。
        /// </summary>
        /// <param name="gyoutaiCd"></param>
        /// <returns></returns>
        private string ConvertGyotaiCd(string gyoutaiCd)
        {
            return Strings.StrConv(gyoutaiCd, VbStrConv.Wide | VbStrConv.Hiragana, 0x411);
        }

        /// <summary>
        /// フレームＮＯを先頭2文字空白+前方0埋め7桁に変換する。
        /// </summary>
        /// <param name="frameNo"></param>
        /// <returns></returns>
        private string ConvertFrameNo(string frameNo)
        {
            if (frameNo == null)
            {
                return string.Empty;
            }
            return "  " + frameNo.Trim().PadLeft(7, '0');
        }

        /// <summary>
        /// OmotenashiSyaryoServiceでおもてなし_車両基本を作成してもらい、設定された車両IDをdto.CDVCLへ格納する
        /// </summary>
        /// <param name="dto"></param>
        private void CreateSyaryo(GetReservationBatchDTO dto)
        {
            if (!dto.CDCSTMR.HasValue)
            {
                return;
            }

            L0ServiceContext l0Context = new L0ServiceContext(strProgramId);
            OmotenashiSyaryoModel syaryoModel = new OmotenashiSyaryoModel()
            {
                CdVcl = 0,
                CdCstmr = dto.CDCSTMR.Value,
                CdKaisya = dto.CdKaisya ?? string.Empty,
                CdNorikusi = dto.CDNORIKUSI ?? string.Empty,
                KjRikusim = dto.KJRIKUSIM ?? string.Empty,
                KbNosyasyu = dto.KBNOSYASYU ?? string.Empty,
                CdNogyotai = dto.CDNOGYOTAI ?? string.Empty,
                CdNogyotaid = ConvertGyotaiCd(dto.CDNOGYOTAI ?? string.Empty),
                NoNoseiri = dto.NONOSEIRI ?? string.Empty,
                MjSyamei = dto.MJSYAMEI ?? string.Empty,
                MjColor = dto.CDCOLOR != null ? ChangeUtility.ChangeColorName(dto.CDCOLOR) : string.Empty,
                DdSyotoro = dto.DDSYODOTOR != null ? (DateTime?)DateTime.Parse(dto.DDSYODOTOR): null,
                CdHankaisy = dto.CDHANKAISY ?? string.Empty,
                CdHantenpo = dto.CDHANTENPO ?? string.Empty,
                MjFramekat = dto.MJFRAMEKAT ?? string.Empty,
                NoFrame = ConvertFrameNo(dto.NOFRAME),
                KbSyutoku = strKbSyutokuKikan,
            };
            l0Context.OmotenashiSyaryoService.CreateUpdate(syaryoModel);
            dto.CDVCL = syaryoModel.CdVcl;
        }

        /// <summary>
        /// 顧客予備区分設定情報
        /// </summary>
        private class YobiKubun
        {
            /// <summary>
            /// カラム名
            /// </summary>
            public string Column { get; set; }

            /// <summary>
            /// 区分ID
            /// </summary>
            public string KubunId { get; set; }
        }

        /// <summary>
        /// 設定値マスタから顧客予備区分2件取得
        /// </summary>
        /// <param name="strKaisya">会社コード</param>
        /// <param name="strTenpo">店舗コード</param>
        /// <returns>顧客予備区分設定情報リスト</returns>
        private List<YobiKubun> GetYobiKubunList(string strKaisya, string strTenpo)
        {
            var l0Context = new L0ServiceContext(strProgramId);
            var settingManager = new L0Biz.Service.GetSettingMasterService(l0Context);
            var list = new List<YobiKubun>();

            var column1 = settingManager.GetSettingMaster(strKaisya, strTenpo, "L00", "0001");
            var kbnId1 = settingManager.GetSettingMaster(strKaisya, strTenpo, "L00", "0002");
            if (column1 != null && kbnId1 != null)
            {
                list.Add(new YobiKubun()
                {
                    Column = column1.SettingValue,
                    KubunId = kbnId1.SettingValue
                });
            }

            var column2 = settingManager.GetSettingMaster(strKaisya, strTenpo, "L00", "0003");
            var kbnId2 = settingManager.GetSettingMaster(strKaisya, strTenpo, "L00", "0004");
            if (column2 != null && kbnId2 != null)
            {
                list.Add(new YobiKubun()
                {
                    Column = column2.SettingValue,
                    KubunId = kbnId2.SettingValue
                });
            }

            return list;
        }

        /// <summary>
        /// コード区分DB（TBV0231M)から取得
        /// </summary>
        /// <param name="strKaisya">会社コード</param>
        private List<CodeKubunDTO> GetCodeKubunList(string strKaisya, List<YobiKubun> yobiList)
        {
            string idList = string.Join(",", yobiList
                .Where(a => !string.IsNullOrEmpty(a.KubunId))
                .Select(a => string.Format("'{0}'", a.KubunId)));

            if (string.IsNullOrEmpty(idList))
            {
                return new List<CodeKubunDTO>();
            }

            return this.DbContext.GetReservationBatch.GetCodeKubunListDB(strKaisya, idList);
        }
    }
}
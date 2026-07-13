using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L1DbAccess.DTO;
using Lexus.Omotenashi.L1DbAccess.Interface;
using Lexus.Omotenashi.L1DbAccess.SfApi;
using Microsoft.VisualBasic;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.ServiceModel;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml;
using Newtonsoft.Json;

namespace Lexus.Omotenashi.L1DbAccess
{
    /// <summary>
    /// おもてなし予約情報の元となる情報を各他システムから取得する
    /// </summary>
    class GetReservationBatchRepository : BaseRepository, IGetReservationBatchRepository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public GetReservationBatchRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 定数
        /// <summary>
        /// 一回の検索で取得する件数
        /// </summary>
        const int pickCount = 1000;

        /// <summary>
        /// ソースシステムコード：SMB
        /// </summary>
        const int SMB_CODE = 1;

        /// <summary>
        /// ソースシステムコード：現行ICJ
        /// </summary>
        const int ICJ_CODE = 2;

        /// <summary>
        /// ソースシステムコード：次期ICJ
        /// </summary>
        const int NEXT_ICJ_CODE = 6;

        /// <summary>
        /// 基幹顧客区分:ai21
        /// </summary>
        public const string DCSTMR_AI21 = "1";

        /// <summary>
        /// 基幹顧客区分:i-CROP-J
        /// </summary>
        public const string DCSTMR_ICJ = "2";

        /// <summary>
        /// 活動名称の最大バイト数
        /// </summary>
        public const int MJ_KATUDOU_BYTE_LEN = 20;

        /// <summary>
        /// UTCと現地時間の差
        /// </summary>
        public const double UtcTimeDiffFromSys = 9;

        /// <summary>
        /// 共通設定：会社コード、店舗コード：*
        /// </summary>
        public const string COMMON_CD_KAISYA_TENPO = "*";

        /// <summary>
        /// ふりわけくんAPI正常終了：200
        /// </summary>
        const int FURIWAKE_RESPONSE_SUCCESS = 200;

        #endregion

        /// <summary>
        /// SMBから予約情報を抽出する。
        /// </summary>
        /// <param name="CD_Kaisya">会社コード</param>
        /// <param name="CD_Tenpo">店舗コード</param>
        /// <param name="DD_CurrentDate">処理当日</param>
        /// <param name="lstUpdateLatest">最新更新日リスト</param>
        /// <returns>SMBから取得した予約データのリスト</returns>
        public List<GetReservationBatchDTO> GetSMBReservationBatch(List<string> CD_Kaisya_Tenpo, string DD_CurrentDate, List<LastestUpdateDTO> lstUpdateLatest)
        {
            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:Retrieving data...", DateTime.Now);
            var listSmb = new List<GetReservationBatchDTO>();

            //SMBストール予約DBから取得
            LastestUpdateDTO smbLastUpdate = lstUpdateLatest.Where(a => a.CdSrcsys == SMB_CODE && a.CdKaisya == COMMON_CD_KAISYA_TENPO.PadRight(2) && a.CdTenpo == COMMON_CD_KAISYA_TENPO.PadRight(3)).First();
            listSmb = GetReservationBatchFromSmb(CD_Kaisya_Tenpo, DD_CurrentDate, smbLastUpdate.DtLastUpdatefrom, smbLastUpdate.DtLastUpdateto);
            //ai,icjから顧客車両情報を取得
            GetCustomerAndCarInfo(listSmb);

            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:Retrieving completed.", DateTime.Now);

            return listSmb;
        }

        /// <summary>
        /// 現行i-CROP-Jから予約情報を抽出する。
        /// </summary>
        /// <param name="CD_Kaisya">会社コード</param>
        /// <param name="CD_Tenpo">店舗コード</param>
        /// <param name="DD_CurrentDate">処理当日</param>
        /// <param name="lstUpdateLatest">最新更新日リスト</param>
        /// <returns>現行i-CROP-Jから取得した予約データのリスト</returns>
        public List<GetReservationBatchDTO> GetGenkouICJReservationBatch(List<string> CD_Kaisya_Tenpo, string DD_CurrentDate, List<LastestUpdateDTO> lstUpdateLatest)
        {
            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:Retrieving data...", DateTime.Now);
            var listGenkouIcropj = new List<GetReservationBatchDTO>();
            //ICJ来店予定DBから取得
            LastestUpdateDTO icjLastUpdate = lstUpdateLatest.Where(a => a.CdSrcsys == ICJ_CODE && a.CdKaisya == COMMON_CD_KAISYA_TENPO.PadRight(2) && a.CdTenpo == COMMON_CD_KAISYA_TENPO.PadRight(3)).First();
            List<GetReservationBatchDTO> getReservationBatchFromICj = GetReservationBatchFromICj(CD_Kaisya_Tenpo, DD_CurrentDate, icjLastUpdate.DtLastUpdatefrom, icjLastUpdate.DtLastUpdateto);

            // 来店予定リスト取得
            List<GetVisitCustomerDTO> getVisitCustomer = GetVisitCustomer(CD_Kaisya_Tenpo);

            listGenkouIcropj = getReservationBatchFromICj.
                                SelectMany(ai21SelectValue => getVisitCustomer
                                .Where(tvwl101t => 
                                    tvwl101t.CdKaisya == ai21SelectValue.CdKaisya &&
                                    tvwl101t.CdTenpo == ai21SelectValue.CDTENPO &&
                                    tvwl101t.CdOkyaku == ai21SelectValue.CDOKYAKU &&
                                    tvwl101t.DtYoyaku == ai21SelectValue.DDYOTEI &&
                                    tvwl101t.TmYotei == ai21SelectValue.TMYOTEI &&
                                    (
                                        tvwl101t.CdNorikusi == ai21SelectValue.CDNORIKUSI ||
                                        (tvwl101t.CdNorikusi == null && string.IsNullOrWhiteSpace(ai21SelectValue.CDNORIKUSI))
                                    ) &&
                                    (
                                        tvwl101t.KbNosyasyu == ai21SelectValue.KBNOSYASYU ||
                                        (tvwl101t.KbNosyasyu == null && string.IsNullOrWhiteSpace(ai21SelectValue.KBNOSYASYU))
                                    ) &&
                                    (
                                        tvwl101t.CdNogyotai == ai21SelectValue.CDNOGYOTAI ||
                                        (tvwl101t.CdNogyotai == null && string.IsNullOrWhiteSpace(ai21SelectValue.CDNOGYOTAI))
                                    ) &&
                                    (
                                        tvwl101t.NoNoseiri == ai21SelectValue.NONOSEIRI ||
                                        (tvwl101t.NoNoseiri == null && string.IsNullOrWhiteSpace(ai21SelectValue.NONOSEIRI))
                                    ) &&
                                    tvwl101t.KbTorokMot == L1Constant.TVWL101TConst.KB_TOROKMOT.NextICJ
                                )
                                .DefaultIfEmpty(),
                                (ai21SelectValue, tvwl101t) => new { AI21SELECTVALUE = ai21SelectValue, TVWL101T = tvwl101t}
                                )
                                .Select(x => x.AI21SELECTVALUE)
                                .ToList();

            //システム由来を２(ICJ)に設定
            listGenkouIcropj.ForEach(a =>
            {
                a.CDSRCSYS = ICJ_CODE;
                a.KB_DCSTMR = DCSTMR_ICJ;
            });

            //来店情報に各種項目を埋める
            foreach (var r in listGenkouIcropj)
            {
                r.KBNOUSYA = "0";
                r.MJNOUSYA = "待ち";
            }

            //ai,icjから顧客車両情報を取得
            GetCustomerAndCarInfo(listGenkouIcropj);

            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:Retrieving completed.", DateTime.Now);

            return listGenkouIcropj;
        }

        /// <summary>
        /// 次期i-CROP-J予約情報の項目変換、顧客車両情報抽出
        /// </summary>
        /// <param name="CD_Kaisya">会社コード</param>
        /// <param name="CD_Tenpo">店舗コード</param>
        /// <param name="DD_CurrentDate">処理当日</param>
        /// <param name="lstUpdateLatest">最新更新日リスト</param>
        /// <param name="serverUrl">サーバURL</param>
        /// <param name="sessionId">セッションId</param>
        /// <returns>次期i-CROP-J予約データのリスト</returns>
        public List<GetReservationBatchDTO> GetJikiICJReservationBatch(List<string> CD_Kaisya_Tenpo, string DD_CurrentDate, List<LastestUpdateDTO> lstUpdateLatest, string serverUrl, string sessionId)
        {
            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:Retrieving data...", DateTime.Now);
            var listJikiIcropj = new List<GetReservationBatchDTO>();
            
           // LastestUpdateDTO nextIcjLastUpdate = lstUpdateLatest.Where(a => a.CdSrcsys == 6).First();
            //予約最新更新日自
            DateTime now = DateTime.Now;         
            //予約最新更新日至
            string dtLastUpdateto = getDate();//nextIcjLastUpdate.DtLastUpdateto;
            if (!string.IsNullOrEmpty(dtLastUpdateto))
            {
                DateTime formatTime = DateTime.Parse(dtLastUpdateto);
            }
            //処理当日
            if (!string.IsNullOrEmpty(DD_CurrentDate))
            {
                DateTime formatTime = DateTime.Now;
                DateTime.TryParseExact(DD_CurrentDate, "yyyyMMdd", null, System.Globalization.DateTimeStyles.None, out formatTime);
                DD_CurrentDate = formatTime.ToString("yyyy-MM-dd");
            }
            string soqlCondition = " AND(  ";
            if (CD_Kaisya_Tenpo!=null&& CD_Kaisya_Tenpo.Count>0)
            {
                for (int i = 0; i < CD_Kaisya_Tenpo.Count; i++)
                {
                    string sqol = CD_Kaisya_Tenpo[i].Replace("(", "").Replace(")", "").Replace("'", "").Trim();
                    string[] kaisha_tenpo = sqol.Split(',');
                    string kaishaCode = kaisha_tenpo[0].Trim();
                    string tenpoCode = kaisha_tenpo[1].Trim();
                    soqlCondition += $"(tcrm__KatsudoTenpo__r.tcrm__KaishaCode__c = '{kaishaCode}' AND tcrm__KatsudoTenpo__r.tcrm__TenpoCode__c = '{tenpoCode}')";
                    if (i < CD_Kaisya_Tenpo.Count - 1)
                    {
                        soqlCondition += " OR ";
                    }
                }
            }
            soqlCondition += " )";
            //納期CS以外来店情報抽出SQL
            string soql1 = @"SELECT 
                            Id
                            ,tcrm__ShujitsuFlg__c
                            ,tcrm__KatsudoKaishiBi__c
                            ,tcrm__KatsudoKaishiJikan__c
                            ,tcrm__KatsudoShuryoBi__c
                            ,tcrm__KatsudoShuryoJikan__c
                            ,tcrm__NyukoKubunMei__r.tcrm__KubunCode__c
                            ,tcrm__Okyakusama__r.tcrm__OkyakusamaCode__c
                            ,tcrm__Sharyo__r.tcrm__TorokuNoRikushiMeisho__r.tcrm__RikushiCode__c
                            ,tcrm__Sharyo__r.tcrm__TorokuNoShashuKubun__c
                            ,tcrm__Sharyo__r.tcrm__TorokuNoGyotaiCode__c
                            ,tcrm__Okyakusama__r.tcrm__OkyakusamaKanasei__c
                            ,tcrm__Okyakusama__r.tcrm__OkyakusamaKanamei__c
                            ,tcrm__Okyakusama__r.tcrm__OkyakusamaMeiKanji1__c
                            ,tcrm__Okyakusama__r.tcrm__OkyakusamaMeiKanji2__c
                            ,tcrm__Sharyo__r.tcrm__TorokuNoSeiriBango__c
                            ,tcrm__KatsudoStaff__r.tcrm__StaffCode__c
                            ,tcrm__KatsudoTenpo__r.tcrm__KaishaCode__c
                            ,tcrm__KatsudoTenpo__r.tcrm__TenpoCode__c
                            ,tcrm__YoyakuID__c
                            ,LastModifiedDate
                            ,tcrm__Sharyo__r.tcrm__TorokuNoRikushiMeisho__r.Name
                            ,tcrm__KatsudoTenpo__r.Name
                            ,tcrm__KatsudoTenpo__r.tcrm__TenpoTanshukuMeisho__c
                            ,toLabel(tcrm__KatsudoNoShurui_ChuBunrui__c)
                            ,tcrm__Mokuteki__c
                             FROM tcrm__T_T_TJKatsudoSesshokuMeisai__c
                             WHERE tcrm__Kenmei_Formula__c LIKE '%来店%'
                               AND (NOT tcrm__Kenmei_Formula__c LIKE '%来店（%')
                               AND tcrm__CancelKatsudo__c = False
                               AND tcrm__HyojiTaishoFlg__c = True
                               AND tcrm__KatsudoNoShurui_DaiBunrui__c IN ('01','02','03','04','05')
                               AND tcrm__YoyakuID__c = null
                               AND tcrm__KatsudoKaishiBi__c >= " + DD_CurrentDate + @"
                               AND tcrm__KatsudoKaishiBi__c <= " + dtLastUpdateto;
            soql1= soql1  + soqlCondition;

            //納期CS来店情報抽出SQL
            string soql2 = @"SELECT 
                            Id
                            ,tcrm__ShujitsuFlg__c
                            ,tcrm__KatsudoKaishiBi__c
                            ,tcrm__KatsudoKaishiJikan__c
                            ,tcrm__KatsudoShuryoBi__c
                            ,tcrm__KatsudoShuryoJikan__c
                            ,tcrm__NyukoKubunMei__r.tcrm__KubunCode__c
                            ,tcrm__Okyakusama__r.tcrm__OkyakusamaCode__c
                            ,tcrm__NokiCs__r.tcrm__TorokuNoRikushiMeisho__r.tcrm__RikushiCode__c
                            ,tcrm__NokiCs__r.tcrm__TorokuNoShashuKubun__c
                            ,tcrm__NokiCs__r.tcrm__TorokuNoGyotaiCode__c
                            ,tcrm__Okyakusama__r.tcrm__OkyakusamaKanasei__c
                            ,tcrm__Okyakusama__r.tcrm__OkyakusamaKanamei__c
                            ,tcrm__NokiCs__r.tcrm__OkyakusamaMeiKana__c
                            ,tcrm__Okyakusama__r.tcrm__OkyakusamaMeiKanji1__c
                            ,tcrm__Okyakusama__r.tcrm__OkyakusamaMeiKanji2__c
                            ,tcrm__NokiCs__r.tcrm__OkyakusamaMeiKanji__c
                            ,tcrm__NokiCs__r.tcrm__TorokuNoSeiriBango__c
                            ,tcrm__KatsudoStaff__r.tcrm__StaffCode__c
                            ,tcrm__KatsudoTenpo__r.tcrm__KaishaCode__c
                            ,tcrm__KatsudoTenpo__r.tcrm__TenpoCode__c
                            ,tcrm__YoyakuID__c
                            ,LastModifiedDate
                            ,tcrm__NokiCs__r.tcrm__TorokuNoRikushiMeisho__r.Name
                            ,tcrm__KatsudoTenpo__r.Name
                            ,tcrm__KatsudoTenpo__r.tcrm__TenpoTanshukuMeisho__c
                            ,toLabel(tcrm__KatsudoNoShurui_ChuBunrui__c)
                            ,tcrm__Mokuteki__c
                              FROM tcrm__T_T_TJKatsudoSesshokuMeisai__c
                             WHERE tcrm__Kenmei_Formula__c LIKE '%来店%' 
                               AND (NOT tcrm__Kenmei_Formula__c LIKE '%来店（%')
                               AND tcrm__CancelKatsudo__c = False
                               AND tcrm__HyojiTaishoFlg__c = True
                               AND tcrm__KatsudoNoShurui_DaiBunrui__c IN ('06','07')
                               AND tcrm__YoyakuID__c = null
                               AND tcrm__NokiCs__c <> null
                               AND tcrm__KatsudoKaishiBi__c >= " + DD_CurrentDate + @"
                               AND tcrm__KatsudoKaishiBi__c <= " + dtLastUpdateto;
           
            soql2 = soql2 +soqlCondition;

            // 納期CS引取車抽出SQL
            string soql3 = @"SELECT 
                             tcrm__TorokuNo__r.name
                             ,tcrm__TorokuNo__r.tcrm__TorokuNoRikushiMeisho__r.Name
                              FROM tcrm__T_T_TJSateiJoho__c
                             WHERE tcrm__Okyakusama__r.tcrm__OkyakusamaCode__c = ':OkyakusamaCode'
                               AND (tcrm__SateiGaku__c != null
                                    OR tcrm__ShitadoriTenyuryokuSharyoMei__c != null
                                    OR tcrm__ShitadoriSharyoNenshiki__c != null)
                             ORDER BY tcrm__DataSakuseiNichiji__c DESC Limit 1";

            List<GetJikiICJReservationBatchDTO> dtoList = new List<GetJikiICJReservationBatchDTO>();

            // SOAPクライアントを作成する
            SoapClient sc = new SoapClient("Soap", new EndpointAddress(new Uri(serverUrl)));

            SessionHeader sh = new SessionHeader();
            sh.sessionId = sessionId;

            QueryResult result = new QueryResult();

            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:Retrieving data...", DateTime.Now);
            // SOAPクライアント.queryを呼び出す、納期CS以外来店の予約抽出
            sc.query(sh, null, null, null, null, soql1, out result);
            // 実施結果を判断
            if (result.done)
            {
                // 実行成功の場合
                if (result.size > 0)
                {
                    foreach (var item in result.records)
                    {
                        // 取得した次期i-CROP-J予約情報を次期i-CROP-J来店予定情報DTOへ設定する
                        GetJikiICJReservationBatchDTO dto = SetJikiICJDto(item.Any);
                            dtoList.Add(dto);
                        }
                }
            }
            else
            {
                // 実行失敗の場合
                throw new ArgumentException("SOAPクライアント.queryを呼び出しに失敗しました");
            }
            // SOAPクライアント.queryを呼び出す、納期CS来店の予約抽出
            result = new QueryResult();
            sc.query(sh, null, null, null, null, soql2, out result);
            // 実施結果を判断
            if (result.done)
            {
                // 実行成功の場合
                if (result.size > 0)
                {
                    // 納期CS引取車抽出用の結果セットを用意
                    QueryResult resultTradeInVehicle = null;

                    foreach (var item in result.records)
                    {
                        // 取得した次期i-CROP-J予約情報を次期i-CROP-J来店予定情報DTOへ設定する
                        GetJikiICJReservationBatchDTO dto = SetJikiICJDto(item.Any);

                        // 納期CS引取車の取得(お客様コードを取得できた場合のみ)
                        if (!string.IsNullOrEmpty(dto.OkyakusamaCode))
                        {
                            resultTradeInVehicle = new QueryResult();
                            sc.query(sh, null, null, null, null
                                , soql3.Replace(":OkyakusamaCode", dto.OkyakusamaCode), out resultTradeInVehicle);

                            // 納期CS引取車の適用
                            ReplaceTradeInVehicle(dto.KaishaCode, resultTradeInVehicle, ref dto);
                        }

                        dtoList.Add(dto);
                    }
                }
            }
            else
            {
                // 実行失敗の場合
                throw new ArgumentException("SOAPクライアント.queryを呼び出しに失敗しました");
            }
            //項目変換
            FillReservationList(listJikiIcropj, dtoList);

            //ふりわけくんAPI経由で腹持ちテーブルを更新する（今回の予約に紐づく顧客・車両に限定）
            UpdateHaramochiFromFuriwake(listJikiIcropj);

            //ai,icjから顧客車両情報を取得
            GetCustomerAndCarInfo(listJikiIcropj);
            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:Retrieving completed.", DateTime.Now);

            return listJikiIcropj;
        }

        /// <summary>
        /// 次期i-CROP-J来店予定情報に格納されている車両情報を納期CS引取車の情報に置き換える
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="resultTradeInVehicle">納期CS引取車の取得結果</param>
        /// <param name="dto">次期i-CROP-J来店予定情報</param>
        private void ReplaceTradeInVehicle(string cdKaisya, QueryResult resultTradeInVehicle, ref GetJikiICJReservationBatchDTO dto)
        {
            try
            {
                // 納期CS引取車の取得結果のチェック
                // 取得結果がNGである場合はログを出力して置換処理を中断
                if (!resultTradeInVehicle.done)
                {
                    Log.Warn("納期CS引取車の取得に失敗しました (お客様コード=" + dto.OkyakusamaCode + ")");
                    return;
                }
                // 取得件数が0件である場合も引取車なしとして中断
                else if (resultTradeInVehicle.size == 0)
                {
                    return;
                }

                // 納期CS引取車の抽出項目の取得
                XmlElement[] xml = resultTradeInVehicle.records[0].Any;
                IEnumerable<XmlElement> xmlItem = xml.Where(x => x.LocalName == "tcrm__TorokuNo__r");
                XmlNodeList nodeList = xmlItem.First().ChildNodes;
                XmlNodeList nodeList2 = nodeList.Cast<XmlNode>().Where(x => x.LocalName == "tcrm__TorokuNoRikushiMeisho__r").First().ChildNodes;

                // 納期CS引取車.登録No
                string torokuNo = nodeList.Cast<XmlNode>().Where(x => x.LocalName == "Name").First().InnerText;
                // 納期CS引取車.陸支名称
                string rikushiName = nodeList2.Cast<XmlNode>().Where(x => x.LocalName == "Name").First().InnerText;

                // 登録ＮＯ車種区分、登録ＮＯ業態コード、登録ＮＯ整理番号の取得処理
                string torokuNoShashuKubun = null;  // 登録ＮＯ車種区分
                string torokuNoGyotaiCode = null;   // 登録ＮＯ業態コード
                string torokuNoSeiriBango = null;   // 登録ＮＯ整理番号

                // 納期CS引取車.登録Noを1文字ずつ抽出して登録ＮＯ車種区分、登録ＮＯ業態コード、登録ＮＯ整理番号を組み立てる
                for (int index = torokuNo.Length - 1; index >= 0; index--)
                {
                    string oneChar = torokuNo.Substring(index, 1);

                    // 登録ＮＯ業態コードが未設定かつ、対象が半角数字、全角数字である場合
                    if (torokuNoGyotaiCode == null && Regex.IsMatch(oneChar, @"[0-9０-９]"))
                    {
                        // 半角数字に統一して登録ＮＯ整理番号に設定
                        torokuNoSeiriBango = ConvertOneChar(oneChar) + torokuNoSeiriBango;
                    }
                    // 登録ＮＯ整理番号が設定済かつ、登録ＮＯ業態コードが未設定かつ、
                    // 対象がかな、全角カナ、半角ｶﾅ、全角ローマ字、半角ﾛｰﾏ字である場合
                    else if (torokuNoSeiriBango != null && torokuNoGyotaiCode == null
                        && Regex.IsMatch(oneChar, @"[あ-んア-ンｱ-ﾝａ-ｚＡ-Ｚa-zA-Z]"))
                    {
                        // 半角文字に統一して登録ＮＯ業態コードに設定
                        torokuNoGyotaiCode = ConvertOneChar(oneChar);
                    }
                    // 登録ＮＯ業態コードが設定済かつ、
                    // 対象文字が半角数字、全角数字、全角ローマ字、半角ﾛｰﾏ字である場合
                    else if (torokuNoGyotaiCode != null
                        && Regex.IsMatch(oneChar, @"[0-9０-９ａ-ｚＡ-Ｚa-zA-Z]"))
                    {
                        // 半角文字に統一して登録ＮＯ車種区分に設定
                        torokuNoShashuKubun = ConvertOneChar(oneChar) + torokuNoShashuKubun;
                    }
                }

                // 抽出値のチェック
                // 該当する場合は中断
                if (
                    // 登録ＮＯ車種区分のチェック
                    (string.IsNullOrEmpty(torokuNoShashuKubun)
                        || !(torokuNoShashuKubun.Length >= 1 && torokuNoShashuKubun.Length <= 3))
                    // 登録ＮＯ業態コードのチェック
                    || (string.IsNullOrEmpty(torokuNoGyotaiCode)
                        || torokuNoGyotaiCode.Length != 1)
                    // 登録ＮＯ整理番号のチェック
                    || (string.IsNullOrEmpty(torokuNoSeiriBango)
                        || !(torokuNoSeiriBango.Length >= 1 && torokuNoSeiriBango.Length <= 4))
                    // 陸支名称のチェック
                    || string.IsNullOrEmpty(rikushiName))
                {
                    Log.Warn("引取車の登録Noの抽出に失敗しました (お客様コード=" + dto.OkyakusamaCode
                                + ", 登録No=" + torokuNo
                                + ", 陸支名称=" + rikushiName + ")");
                    return;
                }

                // 陸支コードの取得
                // 納期CS引取車.陸支名称から空白を除去
                string rikushiNameRemovedSpace = rikushiName.Trim();
                string cdRikusi = GetCdRikusi(cdKaisya, rikushiNameRemovedSpace);

                // 陸支コードを取得できなかった場合は中断
                if (cdRikusi == null)
                {
                    Log.Warn("陸支コードの取得に失敗しました (会社コード=" + cdKaisya
                                + ", 陸支名称=" + rikushiName
                                + ", お客様コード=" + dto.OkyakusamaCode + ")");
                    return;
                }

                // 車両情報の置換
                dto.TorokuNoShashuKubun2 = torokuNoShashuKubun;
                dto.TorokuNoGyotaiCode2 = torokuNoGyotaiCode;
                dto.TorokuNoSeiriBango2 = torokuNoSeiriBango;
                dto.RikushiName2 = rikushiNameRemovedSpace;
                dto.RikushiCode2 = cdRikusi;
            }
            catch (Exception ex)
            {
                Log.Warn("納期CS引取車の取得で問題が発生しました。エラー内容は次のログをご確認ください (お客様コード=" + dto.OkyakusamaCode + ")");
                Log.Warn(ex.Message);
                return;
            }
        }

        /// <summary>
        /// 陸支名称から陸支コードを取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="kjRikusim">陸支名称</param>
        /// <returns>陸支コード ※取得できない場合はnull</returns>
        private string GetCdRikusi(string cdKaisya, string kjRikusim)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine("SELECT CD_RIKUSI");
            sql.AppendLine("  FROM TBV0213M");
            sql.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN");
            sql.AppendLine("   AND CD_KAISYA = :CD_KAISYA");
            sql.AppendLine("   AND RTRIM(KJ_RIKUSIM,'　') = :KJ_RIKUSIM");

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":KJ_RIKUSIM", kjRikusim);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            //データが0件の場合、nullを返却
            if (dt.Rows.Count == 0)
            {
                return null;
            }
            else
            {
                return dt.Rows[0]["CD_RIKUSI"].ToString();
            }
        }

        /// <summary>
        /// 1文字を以下のルールに従って変換する
        /// ・数字     ⇒ 全て半角数字
        /// ・カナ     ⇒ 全て半角ｶﾅ
        /// ・ローマ字 ⇒ 全て半角ﾛｰﾏ字(大文字)
        /// ※ただし、変換不要な文字は変換しない
        /// </summary>
        /// <param name="oneChar">1文字</param>
        /// <returns>変換後の文字</returns>
        private string ConvertOneChar(string oneChar)
        {
            // 全角数字 ⇒ 半角数字
            // 全角カナ ⇒ 半角ｶﾅ
            // 全角ローマ字(大文字) ⇒ 半角ﾛｰﾏ字(大文字)
            if (Regex.IsMatch(oneChar, @"[０-９ア-ンＡ-Ｚ]"))
            {
                return Strings.StrConv(oneChar, VbStrConv.Narrow, 0x411);
            }
            // かな ⇒ 半角ｶﾅ
            else if (Regex.IsMatch(oneChar, @"[あ-ん]"))
            {
                return Strings.StrConv(oneChar, VbStrConv.Narrow | VbStrConv.Katakana, 0x411);
            }
            // 全角ローマ字(小文字) ⇒ 半角ﾛｰﾏ字(大文字)
            else if (Regex.IsMatch(oneChar, @"[ａ-ｚ]"))
            {
                return Strings.StrConv(oneChar, VbStrConv.Narrow | VbStrConv.Uppercase, 0x411);
            }
            // 半角ﾛｰﾏ字(小文字) ⇒ 半角ﾛｰﾏ字(大文字)
            else if (Regex.IsMatch(oneChar, @"[a-z]"))
            {
                return Strings.StrConv(oneChar, VbStrConv.Uppercase, 0x411);
            }

            return oneChar;
        }

        /// <summary>
        /// 取得した次期i-CROP-J予約情報を次期i-CROP-J来店予定情報DTOへ設定する
        /// </summary>
        /// <param name="xml">取得した次期i-CROP-J予約情報XML</param>
        /// <returns></returns>
        private GetJikiICJReservationBatchDTO SetJikiICJDto(System.Xml.XmlElement[] xml)
        {

            GetJikiICJReservationBatchDTO dto = new GetJikiICJReservationBatchDTO();

            IEnumerable<PropertyInfo> properties = dto.GetType().GetProperties(BindingFlags.GetProperty | BindingFlags.Instance
                                                   | BindingFlags.Public).Where(o => o.GetCustomAttributes(typeof(ColumnAttribute), true).Length > 0);

            foreach (PropertyInfo p in properties)
            {
                // DTO項目のColumnAttributeを取得する
                CustomAttributeData columnAttribute = p.CustomAttributes.First(o => o.AttributeType.Name == "ColumnAttribute");

                // DTO項目がColumnAttributeを設定された場合
                if (columnAttribute != null)
                {
                    // 列名
                    string columnNm = columnAttribute.ConstructorArguments[0].Value.ToString();
                    IEnumerable<XmlElement> xmlItem;
                    if (columnNm.IndexOf('.') < 0)
                    {
                        xmlItem = xml.Where(a => a.LocalName == columnNm);
                        if (xmlItem.Count() > 0)
                        {
                            SetValue(dto, p, xmlItem.First().InnerText);
                        }
                    }
                    else
                    {
                        // 他のオブジェクトの列を設定
                        string[] columnList = columnNm.Split('.');
                        xmlItem = xml.Where(a => a.LocalName == columnList[0]);
                        if (xmlItem != null && xmlItem.Count() > 0)
                        {
                            XmlNodeList nodeList = xmlItem.First().ChildNodes;
                            foreach (XmlNode node in nodeList)
                            {
                                if (node.LocalName == columnList[1])
                                {
                                    if (columnList.Length == 2)
                                    {
                                        SetValue(dto, p, node.InnerText);
                                    }
                                    else
                                    {
                                        foreach (XmlNode node2 in node.ChildNodes)
                                        {
                                            if (node2.LocalName == columnList[2])
                                            {
                                                SetValue(dto, p, node2.InnerText);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }

                }
            }

            dto.CdSrcsys = NEXT_ICJ_CODE;
            dto.KbNousya = "0";
            dto.MjNousya = "待ち";

            return dto;
        }

        /// <summary>
        /// DTOのプロパティのタイプに合わせて値を設定する
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="p"></param>
        /// <param name="val"></param>
        private void SetValue(GetJikiICJReservationBatchDTO dto, PropertyInfo p, string val)
        {
            switch (p.PropertyType.FullName)
            {
                case "System.String":
                    p.SetValue(dto, val.Trim().Trim('　'));
                    break;
                case "System.Boolean":
                    p.SetValue(dto, Convert.ToBoolean(val));
                    break;
                default:
                    p.SetValue(dto, val);
                    break;
            }
        }

        /// <summary>
        /// 取得した次期i-CROP-J予約情報の項目を変換する、変換した予約情報DTOへ移送する
        /// </summary>
        /// <param name="reservationList">予約情報DTOリスト</param>
        /// <param name="jikiReservationList">次期i-CROP-Jから取得した予約データリストDTO</param>
        private void FillReservationList(List<GetReservationBatchDTO> reservationList, List<GetJikiICJReservationBatchDTO> jikiReservationList)
        {
            foreach (var item in jikiReservationList)
            {
                GetReservationBatchDTO dto = new GetReservationBatchDTO();

                //活動開始時間
                dto.TMYOTEI = "0000";
                if (!string.IsNullOrEmpty(item.KatsudoKaishiJikan))
                {
                    try
                    {
                        DateTime formatTime = DateTime.Parse(item.KatsudoKaishiJikan, null, System.Globalization.DateTimeStyles.RoundtripKind);
                        formatTime = formatTime.AddHours(UtcTimeDiffFromSys);
                        dto.TMYOTEI = formatTime.ToString("HHmm");
                    }
                    catch (Exception ex)
                    {
                        // 変換エラー時は"0000"
                        dto.TMYOTEI = "0000";
                    }
                }
                //活動開始日
                dto.DDYOTEI = item.KatsudoKaishiBi.Replace("-", "");
                //お客様コード
                dto.CDOKYAKU = item.OkyakusamaCode;
                //陸支コード
                if (!string.IsNullOrEmpty(item.RikushiCode1))
                {
                    dto.CDNORIKUSI = item.RikushiCode1.PadRight(5);
                }
                else if (!string.IsNullOrEmpty(item.RikushiCode2))
                {
                    dto.CDNORIKUSI = item.RikushiCode2.PadRight(5);
                }
                else
                {
                    dto.CDNORIKUSI = string.Empty;
                }
                //登録ＮＯ車種区分
                if (!string.IsNullOrEmpty(item.TorokuNoShashuKubun1))
                {
                    dto.KBNOSYASYU = item.TorokuNoShashuKubun1;
                }
                else if (!string.IsNullOrEmpty(item.TorokuNoShashuKubun2))
                {
                    dto.KBNOSYASYU = item.TorokuNoShashuKubun2;
                }
                else
                {
                    dto.KBNOSYASYU = string.Empty;
                }
                //登録ＮＯ業態コード
                if (!string.IsNullOrEmpty(item.TorokuNoGyotaiCode1))
                {
                    dto.CDNOGYOTAI = item.TorokuNoGyotaiCode1;
                }
                else if (!string.IsNullOrEmpty(item.TorokuNoGyotaiCode2))
                {
                    dto.CDNOGYOTAI = item.TorokuNoGyotaiCode2;
                }
                else
                {
                    dto.CDNOGYOTAI = string.Empty;
                }
                //登録ＮＯ整理番号
                if (!string.IsNullOrEmpty(item.TorokuNoSeiriBango1))
                {
                    dto.NONOSEIRI = item.TorokuNoSeiriBango1;
                }
                else if (!string.IsNullOrEmpty(item.TorokuNoSeiriBango2))
                {
                    dto.NONOSEIRI = item.TorokuNoSeiriBango2;
                }
                else
                {
                    dto.NONOSEIRI = string.Empty;
                }
                //陸支名称
                if (!string.IsNullOrEmpty(item.RikushiName1))
                {
                    dto.KJRIKUSIM = item.RikushiName1;
                }
                else if (!string.IsNullOrEmpty(item.RikushiName2))
                {
                    dto.KJRIKUSIM = item.RikushiName2;
                }
                else
                {
                    dto.KJRIKUSIM = string.Empty;
                }
                //お客様名カナ姓
                dto.KNOKYAKUSE = item.OkyakusamaKanasei;
                //お客様名カナ名
                dto.KNOKYAKUME = item.OkyakusamaKanamei;
                //お客様名漢字１
                dto.KJOKYAKUM1 = item.OkyakusamaMeiKanji1;
                //お客様名漢字２
                dto.KJOKYAKUM2 = item.OkyakusamaMeiKanji2;

                //お客様コードがnullの場合、お客様名カナとお客様名漢字を設定
                if(string.IsNullOrEmpty(item.OkyakusamaCode))
                {
                    //お客様名カナ
                    dto.MJICHKKKN = item.OkyakusamaMeiKana;
                    //お客様名漢字
                    dto.MJICHKKKJ = item.OkyakusamaMeiKanji;
                }

                //社員コード
                dto.CDSTAFF = item.StaffCode;
                //会社コード
                dto.CdKaisya = item.KaishaCode;
                //店舗コード
                dto.CDTENPO = item.TenpoCode.PadRight(3);
                //予約来店ID
                dto.CDRAITENID = GetCdSmbyoyaku(dto.CdKaisya, dto.CDTENPO, item.Id);
                //最終更新日
                if (!string.IsNullOrEmpty(item.LastModifiedDate))
                {
                    DateTime formatTime = DateTime.Parse(item.LastModifiedDate, null, System.Globalization.DateTimeStyles.RoundtripKind);
                    formatTime = formatTime.AddHours(UtcTimeDiffFromSys);
                    dto.DTKOSIN = formatTime.ToString("yyyy/MM/dd HH:mm:ss");
                }
                //店舗短縮名
                dto.KJTENTANMS = item.TenpoTanshukuMeisho;
                //目的名称
                string mokutekiStr = string.Empty;
                if (!string.IsNullOrEmpty(item.Mokuteki))
                {
                    //目的
                    mokutekiStr = item.Mokuteki;
                }
                else if (!string.IsNullOrEmpty(item.KatsudoNoShurui))
                {
                    //活動種類
                    mokutekiStr = item.KatsudoNoShurui;
                }
                if (!string.IsNullOrEmpty(mokutekiStr))
                {
                    Encoding e = Encoding.GetEncoding("Shift_JIS");
                    //最大バイト数を判断
                    if (e.GetByteCount(mokutekiStr) > MJ_KATUDOU_BYTE_LEN)
                    {
                        dto.KJKMNM = new String(mokutekiStr.TakeWhile((c, i) => e.GetByteCount(mokutekiStr.Substring(0, i + 1)) <= MJ_KATUDOU_BYTE_LEN).ToArray());
                    }
                    else {
                        dto.KJKMNM = mokutekiStr;
                    }
                }
                //納車区分
                dto.KBNOUSYA = item.KbNousya;
                //納車名称
                dto.MJNOUSYA = item.MjNousya;
                //ソースシステム
                dto.CDSRCSYS = item.CdSrcsys;

                reservationList.Add(dto);
            }
        }

        #region SMB取得メソッド
        /// <summary>
        /// SMBの予約情報を抽出し、ストール予約テーブルの更新日時の昇順でリストを返します。
        /// 抽出条件：対象の会社コード、店舗コードと一致するものかつ
        /// 　　　　　ストール予約テーブルの更新日時が最新更新日マスタの最新更新日自から最新更新日至のものかつ
        /// 　　　　　ストール予約テーブルの入庫、出庫予定日が処理当日以降のもの
        /// 整列条件：SMB更新日時の昇順（一番新しい更新日時を最新更新日マスタに登録するため）
        /// </summary>
        /// <param name="CD_Kaisya_Tenpo">会社コードと店舗コードの組み合わせ</param>
        /// <param name="DD_CurrentDate">処理当日</param>
        /// <param name="DD_LastupdateFrom">最新更新日自</param>
        /// <param name="DD_LastupdateTo">最新更新日至</param>
        /// <returns>検索したSMBデータのリスト</returns>
        private List<GetReservationBatchDTO> GetReservationBatchFromSmb(List<string> CD_Kaisya_Tenpo, string DD_CurrentDate, string DD_LastupdateFrom, string DD_LastupdateTo)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("SELECT");
            sb.AppendLine(" S.DT_NYUUKOYT");                                                //ストール予約DB.入庫予定日時
            sb.AppendLine(",CASE WHEN S.KB_NOUSYA='0' THEN S5.DT_SIYOED ELSE S.DT_SYUKOYT END DT_SYUKOYT"); //ストール予約DB.出庫予定日時
            sb.AppendLine(",TO_CHAR(CASE WHEN S.KB_NOUSYA='3' THEN S.DT_SYUKOYT WHEN S.KB_NOUSYA='0' THEN S5.DT_SIYOST ELSE S.DT_NYUUKOYT END,'YYYYMMDD') DD_YOTEI");  //ストール予約DB.来店予定日
            sb.AppendLine(",TO_CHAR(CASE WHEN S.KB_NOUSYA='3' THEN S.DT_SYUKOYT WHEN S.KB_NOUSYA='0' THEN S5.DT_SIYOST ELSE S.DT_NYUUKOYT END,'HH24MI') TM_YOTEI");    //ストール予約DB.来店予定時間
            sb.AppendLine(",TO_CHAR(CASE WHEN S.KB_NOUSYA='0' THEN S5.DT_SIYOST ELSE S4.DT_SIYOST END ,'YYYYMMDD') DD_SIYOST"); //ストール予約明細ＤＢ.使用開始日
            sb.AppendLine(",TO_CHAR(CASE WHEN S.KB_NOUSYA='0' THEN S5.DT_SIYOST ELSE S4.DT_SIYOST END ,'HH24MI')   TM_SIYOST"); //ストール予約明細ＤＢ.使用開始日時間
            sb.AppendLine(",SR.CD_JISEKIST ");                                              //ストール予約明細ＤＢ.実績ステータス
            sb.AppendLine(",R.CD_KATUMOKU");                                                //来店予定DB.活動目的コード
            sb.AppendLine(",S.KB_NOUSYA");                                                  //ストール予約DB.納車区分
            sb.AppendLine(",CM.MJ_KUBUNNAI MJ_NOUSYA");                                     //コード区分DB.納車名称
            sb.AppendLine(",SR.NO_SAGYJUN");                                                //ストール予約明細ＤＢ.作業順
            sb.AppendLine(",SR.KB_KOUTEI");                                                 //ストール予約明細ＤＢ.工程区分
            sb.AppendLine(",R.KB_SNYUUKO");                                                 //来店予定DB.サービス入庫区分
            sb.AppendLine(",SR.KB_NYUUKO");                                                 //ストール予約明細ＤＢ.
            sb.AppendLine(",SR.NO_SYOHIN");                                                 //ストール予約明細ＤＢ.
            sb.AppendLine(",TSM.KJ_SYOHINM");                                               //店舗整備マスタＤＢ.商品名称
            sb.AppendLine(",SR.CD_TEITENSB");                                               //ストール予約明細ＤＢ.定点整備コード
            sb.AppendLine(",TSB.KJ_SEIBIMEI");                                              //定点整備名称ＤＢ.整備名称
            sb.AppendLine(",D.DT_YOYAKSTA");                                                //代車予約DB.
            sb.AppendLine(",DM.MJ_DAISYAME");                                               //代車マスタ.代車名
            sb.AppendLine(",S.MJ_ICHKKKJ");                                                 //ストール予約DB.一見顧客名漢字
            sb.AppendLine(",S.MJ_ICHKKKN");                                                 //ストール予約DB.一見顧客名カナ
            sb.AppendLine(",S.CD_NORIKUSI");                                                //ストール予約DB.登録NO陸支コード
            sb.AppendLine(",RKD.KJ_RIKUSIM");                                               //陸支コードDB.登録NO陸支名称
            sb.AppendLine(",S.KB_NOSYASYU");                                                //ストール予約DB.登録NO車種コード
            sb.AppendLine(",S.CD_NOGYOTAI");                                                //ストール予約DB.登録NO業態コード
            sb.AppendLine(",S.NO_NOSEIRI");                                                 //ストール予約DB.登録NO整理番号

            sb.AppendLine(",DM.CD_NORIKUSI AS CD_DNORIKUSI");                               //代車マスタDB.登録ＮＯ陸支コード
            sb.AppendLine(",RKD2.KJ_RIKUSIM AS KJ_DRIKUSIM");                               //陸支コードDB.登録NO陸支名称
            sb.AppendLine(",DM.KB_NOSYASYU AS KB_DNOSYASYU");                               //代車マスタDB.登録ＮＯ車種区分
            sb.AppendLine(",DM.CD_NOGYOTAI AS CD_DNOGYOTAI");                               //代車マスタDB.登録ＮＯ業態コード
            sb.AppendLine(",DM.NO_NOSEIRI AS NO_DNOSEIRI");                                 //代車マスタDB.登録ＮＯ整理番号

            sb.AppendLine(",SYND2.KJ_SYAINMEI STALL_KJ_SYAINMEI");                          //社員DB.ストール社員名(エンジニア単位）
            sb.AppendLine(",SD.MJ_SNTAGYME");                                               //ストール予約詳細DB.その他ご用命
            // 取得値が未使用であるため、外部結合は不要												
            //sb.AppendLine(",NYKR.NU_SOUKOUKM");                                             //入庫暦DB.走行キロ
            sb.AppendLine(",TM.KJ_TENPOMEI");                                               //共通店舗DB.店舗名
            sb.AppendLine(",S.CD_KAISYA");                                                  //ストール予約DB.会社コード
            sb.AppendLine(",S.CD_TENPO");                                                   //ストール予約DB.店舗コード
            sb.AppendLine(",S.NO_YOYAKUID");                                                //ストール予約DB.予約ID
            sb.AppendLine(",S.CD_OKYAKU");                                                  //ストール予約DB.お客様コード
            sb.AppendLine(",SR.CD_YOYKMSAI");                                               //ストール予約明細ＤＢ.予約明細コード
            sb.AppendLine(",EP.CD_SYAIN STALL_SYAIN");                                      //エンジニア計画ＤＢ.ストール社員コード
            sb.AppendLine(",SYNS.KJ_SYAINMEI STALL_SYAINM");                                //社員DB.ストール社員名
            sb.AppendLine(",SR.MJ_GYME");                                                   //ストール予約明細ＤＢ.ご用命
            sb.AppendLine(",NVL(S.NO_YOYAKUID,R.CD_RAITENID) CD_RAITENID");                 //ストール予約DB.予約ID または 来店予定DB.来店ID
            sb.AppendLine(",TO_CHAR(S2.DT_SIYOST,'YYYYMMDD') H_DATE");                      //ストール予約明細ＤＢ.引取予定日(開始)
            sb.AppendLine(",TO_CHAR(S2.DT_SIYOST,'HH24MI') H_TIME");                        //ストール予約明細ＤＢ.引取予定時間(開始)
            sb.AppendLine(",TO_CHAR(S2.DT_SIYOED,'YYYYMMDD') HE_DATE");                     //ストール予約明細ＤＢ.引取予定日(終了)
            sb.AppendLine(",TO_CHAR(S2.DT_SIYOED,'HH24MI') HE_TIME");                       //ストール予約明細ＤＢ.引取予定時間(終了)
            sb.AppendLine(",S2.CD_JISEKIST H_CD_JISEKIST");                                 //ストール予約明細ＤＢ.引取実績ステータス
            sb.AppendLine(",TO_CHAR(S3.DT_SIYOST,'YYYYMMDD') N_DATE");                      //ストール予約明細ＤＢ.納車予定日(開始)
            sb.AppendLine(",TO_CHAR(S3.DT_SIYOST,'HH24MI') N_TIME");                        //ストール予約明細ＤＢ.納車予定時間(開始)
            sb.AppendLine(",TO_CHAR(S3.DT_SIYOED,'YYYYMMDD') NE_DATE");                     //ストール予約明細ＤＢ.納車予定日(終了)
            sb.AppendLine(",TO_CHAR(S3.DT_SIYOED,'HH24MI') NE_TIME");                       //ストール予約明細ＤＢ.納車予定時間(終了)
            sb.AppendLine(",S3.CD_JISEKIST N_CD_JISEKIST");                                 //ストール予約明細ＤＢ.納車実績ステータス
            sb.AppendLine(",TO_CHAR(S.DT_SYUKOYT,'YYYYMMDD') W_DATE");                      //ストール予約DB.出庫予定日
            sb.AppendLine(",TO_CHAR(S.DT_SYUKOYT,'HH24MI') W_TIME");                        //ストール予約DB.出庫予定時間
            sb.AppendLine(",CASE WHEN TRIM(TM.CD_LEXHAN) is not null and TM.KB_DUOTENPO='6'");
            sb.AppendLine("     THEN TSA.CD_SVKATEGR");
            sb.AppendLine("     ELSE CASE SR.CD_TEITENSB");
            sb.AppendLine("          WHEN :CD_TEITENSB_NOT_SET THEN TSA1.CD_SVKATEGR");
            sb.AppendLine("          ELSE TSA2.CD_SVKATEGR");
            sb.AppendLine("          END");
            sb.AppendLine(" END CD_SVKATEGR");                                              //サービスカテゴリマスタＤＢ.カテゴリコード
            sb.AppendLine(",CASE WHEN TRIM(TM.CD_LEXHAN) is not null and TM.KB_DUOTENPO='6'");
            sb.AppendLine("     THEN TSA.MJ_KATEGRME");
            sb.AppendLine("     ELSE CASE SR.CD_TEITENSB");
            sb.AppendLine("          WHEN :CD_TEITENSB_NOT_SET THEN TSA1.MJ_KATEGRME");
            sb.AppendLine("          ELSE TSA2.MJ_KATEGRME");
            sb.AppendLine("          END");
            sb.AppendLine(" END MJ_KATEGRME");                                              //サービスカテゴリマスタＤＢ.カテゴリ名称
            sb.AppendLine(" ,GREATEST( ");
            sb.AppendLine("       NVL(S.DT_KOSIN,  TO_DATE('1900/01/01 00:00:00','YYYY/MM/DD HH24:MI:SS')) ");
            sb.AppendLine("     , NVL(SR.DT_KOSIN, TO_DATE('1900/01/01 00:00:00','YYYY/MM/DD HH24:MI:SS')) ");
            sb.AppendLine("     , NVL(S2.DT_KOSIN, TO_DATE('1900/01/01 00:00:00','YYYY/MM/DD HH24:MI:SS')) ");
            sb.AppendLine("     , NVL(S3.DT_KOSIN, TO_DATE('1900/01/01 00:00:00','YYYY/MM/DD HH24:MI:SS')) ");
            sb.AppendLine(" ) DT_KOSIN ");                                                   //ストール予約DB.更新年月日
            sb.AppendLine(",S.MJ_YOYKMEMO");                                                //ストール予約DB.予約時メモ
            sb.AppendLine(",CASE WHEN S.KB_NOUSYA='0' THEN S5.DT_SIYOED ELSE S4.DT_SIYOED END DT_SIYOED");     //ストール予約明細DB.使用終了日時
            sb.AppendLine(",SR.NO_STALL");                                                  //ストール予約明細DB.ストール番号
            sb.AppendLine(",SR.KB_DUO");                                                    //ストール予約明細DB.DUO区分
            sb.AppendLine(",S.KB_SENSHA");                                                  //ストール予約DB.洗車区分
            sb.AppendLine(" FROM TBSA001G S ");
            sb.AppendLine(" LEFT JOIN TBSA003G SD ON SD.CD_KAISYA=S.CD_KAISYA AND SD.CD_TENPO=S.CD_TENPO AND SD.NO_YOYAKUID=S.NO_YOYAKUID AND SD.MJ_SAKUJYO='0'");
            sb.AppendLine(" LEFT JOIN (SELECT * FROM TBSA005G WHERE KB_KOUTEI='2' AND MJ_SAKUJYO='0') S2 ON S2.CD_KAISYA=S.CD_KAISYA AND S2.CD_TENPO=S.CD_TENPO AND S2.NO_YOYAKUID=S.NO_YOYAKUID");
            sb.AppendLine(" LEFT JOIN (SELECT * FROM TBSA005G WHERE KB_KOUTEI='3' AND MJ_SAKUJYO='0') S3 ON S3.CD_KAISYA=S.CD_KAISYA AND S3.CD_TENPO=S.CD_TENPO AND S3.NO_YOYAKUID=S.NO_YOYAKUID");
            sb.AppendLine(" LEFT JOIN ");
            sb.AppendLine("     ( ");
            sb.AppendLine("         SELECT ");
            sb.AppendLine("             G005.CD_KAISYA ");
            sb.AppendLine("         ,    G005.CD_TENPO ");
            sb.AppendLine("         ,    G005.NO_YOYAKUID ");
            sb.AppendLine("         ,    MIN(G005.DT_SIYOST) DT_SIYOST ");
            sb.AppendLine("         ,    MAX(G005.DT_SIYOED) DT_SIYOED ");
            sb.AppendLine("         FROM ");
            sb.AppendLine("             TBSA005G G005 ");
            sb.AppendLine("         WHERE ");
            sb.AppendLine("             G005.MJ_SAKUJYO = '0' ");
            sb.AppendLine("         AND ");
            sb.AppendLine("             G005.KB_KOUTEI <> '2' ");
            sb.AppendLine("         AND ");
            sb.AppendLine("             G005.KB_KOUTEI <> '3' ");
            sb.AppendLine("         GROUP BY ");
            sb.AppendLine("             G005.CD_KAISYA ");
            sb.AppendLine("         ,    G005.CD_TENPO ");
            sb.AppendLine("         ,    G005.NO_YOYAKUID ");
            sb.AppendLine("     ) S4 ");
            sb.AppendLine(" ON ");
            sb.AppendLine("     S4.CD_KAISYA = S.CD_KAISYA ");
            sb.AppendLine(" AND ");
            sb.AppendLine("     S4.CD_TENPO = S.CD_TENPO ");
            sb.AppendLine(" AND ");
            sb.AppendLine("     S4.NO_YOYAKUID = S.NO_YOYAKUID ");
            sb.AppendLine(" LEFT JOIN ");
            sb.AppendLine("     ( ");
            sb.AppendLine("         SELECT ");
            sb.AppendLine("             G005.CD_KAISYA ");
            sb.AppendLine("         ,    G005.CD_TENPO ");
            sb.AppendLine("         ,    G005.NO_YOYAKUID ");
            sb.AppendLine("         ,    MIN(G005.NO_SAGYJUN) NO_SAGYJUN ");
            sb.AppendLine("         ,    MIN(G005.DT_SIYOST) DT_SIYOST ");
            sb.AppendLine("         ,    MAX(G005.DT_SIYOED) DT_SIYOED ");
            sb.AppendLine("         FROM ");
            sb.AppendLine("             TBSA001G G001 left join TBSA005G G005 ");
            sb.AppendLine("         ON ");
            sb.AppendLine("             G001.CD_KAISYA = G005.CD_KAISYA  ");
            sb.AppendLine("         AND ");
            sb.AppendLine("             G001.CD_TENPO = G005.CD_TENPO  ");
            sb.AppendLine("         AND ");
            sb.AppendLine("             G001.NO_YOYAKUID = G005.NO_YOYAKUID  ");
            sb.AppendLine("         WHERE ");
            sb.AppendLine("             G001.KB_NOUSYA = '0'  ");
            sb.AppendLine("         AND ");
            sb.AppendLine("             G001.MJ_SAKUJYO = '0'  ");
            sb.AppendLine("         AND ");
            sb.AppendLine("             G005.MJ_SAKUJYO = '0'  ");
            sb.AppendLine("         GROUP BY ");
            sb.AppendLine("             G005.CD_KAISYA ");
            sb.AppendLine("         ,    G005.CD_TENPO ");
            sb.AppendLine("         ,    G005.NO_YOYAKUID ");
            sb.AppendLine("         ,    TO_CHAR(G005.DT_SIYOST,'YYYYMMDD') ");
            sb.AppendLine("     ) S5 ");
            sb.AppendLine(" ON ");
            sb.AppendLine("     S5.CD_KAISYA = S.CD_KAISYA ");
            sb.AppendLine(" AND ");
            sb.AppendLine("     S5.CD_TENPO = S.CD_TENPO ");
            sb.AppendLine(" AND ");
            sb.AppendLine("     S5.NO_YOYAKUID = S.NO_YOYAKUID ");
            sb.AppendLine(" LEFT JOIN TBSA005G SR ON SR.CD_KAISYA=S.CD_KAISYA AND SR.CD_TENPO=S.CD_TENPO ");
            sb.AppendLine("  AND SR.NO_YOYAKUID=S.NO_YOYAKUID AND SR.MJ_SAKUJYO='0' ");
            sb.AppendLine("  AND SR.NO_SAGYJUN=NVL(S5.NO_SAGYJUN,'1')");
            sb.AppendLine(" LEFT JOIN TBTLC14G R ON R.CD_KAISYA=S.CD_KAISYA AND R.CD_TENPO=S.CD_TENPO AND R.NO_YOYAKUID=S.NO_YOYAKUID AND R.KB_SNYUUKO <> '9'");
            sb.AppendLine(" LEFT JOIN TBTLC14G R2 ON R2.CD_KAISYA=S.CD_KAISYA AND R2.CD_TENPO=S.CD_TENPO AND R2.NO_YOYAKUID=S.NO_YOYAKUID AND R2.KB_SNYUUKO <> '9' AND R2.CD_KATUMOKU='14'");
            sb.AppendLine(" LEFT JOIN TBV0231M CM ON CM.CD_KAISYA=S.CD_KAISYA AND CM.MJ_KUBUNID='0030' AND CM.MJ_BLOCKID='09' AND CM.CD_KUBUN=S.KB_NOUSYA");
            sb.AppendLine(" LEFT JOIN TBSA015M TSM ON TSM.CD_KAISYA=SR.CD_KAISYA AND TSM.CD_TENPO=SR.CD_TENPO AND TSM.NO_SYOHIN=SR.NO_SYOHIN");
            sb.AppendLine(" LEFT JOIN TBSA006M TSA ON TSA.CD_KAISYA=TSM.CD_KAISYA AND TSA.CD_SVKATEGR=TSM.CD_SVKATEGR");
            sb.AppendLine(" LEFT JOIN TBSA015M TSM1 ON TSM1.CD_KAISYA=SR.CD_KAISYA AND TSM1.CD_TENPO=SR.CD_TENPO AND TSM1.NO_SYOHIN=SR.NO_SYOHIN AND SR.CD_TEITENSB=:CD_TEITENSB_NOT_SET");
            sb.AppendLine(" LEFT JOIN TBSA006M TSA1 ON TSA1.CD_KAISYA=TSM.CD_KAISYA AND TSA1.CD_SVKATEGR=TSM.CD_SVKATEGR");
            sb.AppendLine(" LEFT JOIN TBSA014M KSM ON KSM.CD_KAISYA=SR.CD_KAISYA AND KSM.CD_TEITENSB=SR.CD_TEITENSB AND KSM.KB_DUO=SR.KB_DUO AND SR.CD_TEITENSB<>:CD_TEITENSB_NOT_SET");
            sb.AppendLine(" LEFT JOIN TBSA006M TSA2 ON TSA2.CD_KAISYA=KSM.CD_KAISYA AND TSA2.CD_SVKATEGR=KSM.CD_SVKATEGR");
            sb.AppendLine(" LEFT JOIN TBFY222M TSB ON TSB.CD_KAISYA=SR.CD_KAISYA AND TSB.CD_TEITENSB=SR.CD_TEITENSB AND TSB.KB_DUO='6'");
            sb.AppendLine(" LEFT JOIN TBTPK00G D ON D.CD_KAISYA=SD.CD_KAISYA AND D.CD_SYUTENPO=SD.CD_TENPO AND D.NO_DAIYOYAK=SD.CD_DASYYOYK ");
            sb.AppendLine(" LEFT JOIN TBTPK01M DM ON DM.CD_KAISYA=D.CD_KAISYA AND DM.CD_SYUTENPO=D.CD_SYUTENPO AND DM.NO_DAISYA=D.NO_DAISYA");
            sb.AppendLine(" LEFT JOIN TBV0201M TM ON TM.CD_KAISYA=S.CD_KAISYA AND TM.CD_TENPO=S.CD_TENPO");
            // 取得値が未使用であるため、外部結合は不要												
            //sb.AppendLine(" LEFT JOIN TBAZ032M NYKR ON NYKR.CD_KAISYA=S.CD_KAISYA AND NYKR.CD_OKYAKU=S.CD_OKYAKU AND NYKR.CD_NORIKUSI=S.CD_NORIKUSI AND NYKR.KB_NOSYASYU=S.KB_NOSYASYU AND NYKR.CD_NOGYOTAI=S.CD_NOGYOTAI AND NYKR.NO_NOSEIRI=S.NO_NOSEIRI");
            sb.AppendLine(" LEFT JOIN (SELECT CD_KAISYA,CD_TENPO,NO_YOYAKUID,CD_YOYKMSAI,MIN(CD_SYAIN) CD_SYAIN, MAX(DT_KOSIN) DT_KOSIN FROM TBSA012G GROUP BY CD_KAISYA,CD_TENPO,NO_YOYAKUID,CD_YOYKMSAI) EP ON EP.CD_KAISYA=SR.CD_KAISYA AND EP.CD_TENPO=SR.CD_TENPO AND EP.NO_YOYAKUID=SR.NO_YOYAKUID AND EP.CD_YOYKMSAI=SR.CD_YOYKMSAI");
            sb.AppendLine(" LEFT JOIN TBV0214M SYND2 ON SYND2.CD_KAISYA=EP.CD_KAISYA AND SYND2.CD_SYAIN=EP.CD_SYAIN");
            sb.AppendLine(" LEFT JOIN TBSA011G SSW ON SSW.CD_KAISYA=SR.CD_KAISYA and SSW.CD_TENPO=SR.CD_TENPO AND SSW.NO_STALL=SR.NO_STALL AND TO_CHAR(SSW.DT_SAGYO, 'YYYY/MM/DD') = TO_CHAR(SR.DT_SIYOST ,'YYYY/MM/DD')");
            sb.AppendLine(" LEFT JOIN TBV0214M SYNS ON SYNS.CD_KAISYA=SSW.CD_KAISYA AND SYNS.CD_SYAIN=SSW.CD_SYAIN");
            sb.AppendLine(" LEFT JOIN TBV0213M RKD ON RKD.CD_KAISYA=S.CD_KAISYA AND RKD.CD_RIKUSI=S.CD_NORIKUSI");
            sb.AppendLine(" LEFT JOIN TBV0213M RKD2 ON RKD2.CD_KAISYA=DM.CD_KAISYA AND RKD2.CD_RIKUSI=DM.CD_NORIKUSI");
            sb.AppendLine(" WHERE (S.CD_KAISYA, S.CD_TENPO) IN (" + string.Join(",", CD_Kaisya_Tenpo) + ")");
            sb.AppendLine(" AND GREATEST( ");
            sb.AppendLine("       NVL(S.DT_KOSIN,  TO_DATE('1900/01/01 00:00:00','YYYY/MM/DD HH24:MI:SS')) ");
            sb.AppendLine("     , NVL(SR.DT_KOSIN, TO_DATE('1900/01/01 00:00:00','YYYY/MM/DD HH24:MI:SS')) ");
            sb.AppendLine("     , NVL(S2.DT_KOSIN, TO_DATE('1900/01/01 00:00:00','YYYY/MM/DD HH24:MI:SS')) ");
            sb.AppendLine("     , NVL(S3.DT_KOSIN, TO_DATE('1900/01/01 00:00:00','YYYY/MM/DD HH24:MI:SS')) ");
            sb.AppendLine("     ) BETWEEN TO_DATE(:DD_LastupdateFrom,'YYYY/MM/DD HH24:MI:SS') AND TO_DATE(:DD_LastupdateTo,'YYYY/MM/DD HH24:MI:SS') ");
            sb.AppendLine(" AND (S.DT_NYUUKOYT >= TO_DATE(:DD_CurrentDate || '00:00:00','YYYY/MM/DD HH24:MI:SS') ");
            sb.AppendLine("   OR S.DT_SYUKOYT >= TO_DATE(:DD_CurrentDate || '00:00:00','YYYY/MM/DD HH24:MI:SS') ) ");
            // 取得値が未使用であるため、外部結合は不要												
            //sb.AppendLine(" AND ((NYKR.DT_KOSIN=(SELECT MAX(DT_KOSIN) FROM TBAZ032M XXX WHERE XXX.CD_KAISYA=S.CD_KAISYA AND XXX.CD_OKYAKU=S.CD_OKYAKU AND XXX.CD_NORIKUSI=S.CD_NORIKUSI AND XXX.KB_NOSYASYU=S.KB_NOSYASYU AND XXX.CD_NOGYOTAI=S.CD_NOGYOTAI AND XXX.NO_NOSEIRI=S.NO_NOSEIRI)) or NYKR.DT_KOSIN IS NULL)");
            sb.AppendLine(" AND S.MJ_SAKUJYO='0' AND S.KB_NOUSYA <> '9' AND S.KB_CANCEL='0' AND (S.KB_NOUSYA <> '4' or (S.KB_NOUSYA='4' AND (R.CD_KATUMOKU='13' or R.CD_KATUMOKU IS NULL)))");
            sb.AppendLine(" AND SR.CD_YOYKMSAI IS NOT NULL");
            sb.AppendLine(" ORDER BY S.DT_KOSIN");
            // SQLコマンドの置換
            sb.Replace(":DD_LastupdateFrom", $"'{DD_LastupdateFrom}'");
            sb.Replace(":DD_LastupdateTo", $"'{DD_LastupdateTo}'");
            sb.Replace(":DD_CurrentDate", $"'{DD_CurrentDate}'");
            sb.Replace(":CD_TEITENSB_NOT_SET", $"'{L1Constant.TVWL103MConst.CD_TEITENSB.NotSet}'");
            string sbText = sb.ToString();

            DataTable dt = new DataTable();
            dt = GetFuriwakeData(sbText).GetAwaiter().GetResult();
            var list = new List<GetReservationBatchDTO>();
            CommonUtil.SetDTOListValueFromDataTable<GetReservationBatchDTO>(list, dt);

            foreach (var itm in list)
            {
                //システム由来を１(SMB)に設定する
                itm.CDSRCSYS = SMB_CODE;
                itm.KB_DCSTMR = DCSTMR_AI21;
            }

            return list;
        }

        /// <summary>
        /// 家族DBから家族の誕生日を取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdOkyaku">お客様コード</param>
        /// <returns>家族の誕生日</returns>
        public List<string> GetCustomerFamilyBirthday(string cdKaisya, string cdOkyaku)
        {
            if (string.IsNullOrEmpty(cdOkyaku))
            {
                return null;
            }
            string sql =
                "SELECT t1.DD_SEINEN DD_SEINEN "
              + "FROM TBAZ016M t1 "
              + "WHERE t1.CD_HANBAITEN = :CD_HANBAITEN "
              + "  AND t1.CD_KAISYA = :CD_KAISYA "
              + "  AND t1.CD_OKYAKU = :CD_OKYAKU ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_OKYAKU", cdOkyaku);

            var dt = new DataTable();
            this.Fill(dt, command);
            var lstFamilyBirthday = new List<string>();
            foreach (DataRow field in dt.Rows)
            {
                string birthday = field[0].ToString();
                if (birthday != "00000000")
                {
                    lstFamilyBirthday.Add(birthday);
                }
            }
            return lstFamilyBirthday;

        }

        /// <summary>
        /// 家族DB(ICJ)から家族の誕生日を取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdOkyaku">お客様コード</param>
        /// <returns>家族の誕生日</returns>
        public List<string> GetCustomerFamilyBirthdayIcj(string cdKaisya, string cdOkyaku)
        {
            if (string.IsNullOrEmpty(cdOkyaku))
            {
                return null;
            }
            string sql =
                "SELECT t1.DD_SEINEN DD_SEINEN "
              + "FROM TBTEC10G t1 "
              + "WHERE t1.CD_HANBAITEN = :CD_HANBAITEN "
              + "  AND t1.CD_KAISYA = :CD_KAISYA "
              + "  AND t1.CD_OKYAKU = :CD_OKYAKU ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_OKYAKU", cdOkyaku);

            var dt = new DataTable();
            this.Fill(dt, command);
            var lstFamilyBirthday = new List<string>();
            foreach (DataRow field in dt.Rows)
            {
                string birthday = field[0].ToString();
                if (birthday != "00000000")
                {
                    lstFamilyBirthday.Add(birthday);
                }
            }
            return lstFamilyBirthday;
        }


        /// <summary>
        /// コード区分DBから指定された区分IDの情報を取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="idList">区分IDリスト</param>
        /// <returns>コード区分リスト</returns>
        public List<CodeKubunDTO> GetCodeKubunListDB(string cdKaisya, string idList)
        {
            string sql =
                  "SELECT MJ_KUBUNID, CD_KUBUN, MJ_KUBUNMEI, MJ_KUBUNNAI FROM TBV0231M "
                + " WHERE CD_HANBAITEN = :CD_HANBAITEN "
                + " AND CD_KAISYA = :CD_KAISYA "
                + " AND MJ_BLOCKID = '02' "
                + " AND MJ_KUBUNID IN(" + idList + ") "
                + " ORDER BY MJ_KUBUNID,CD_KUBUN";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya);

            var dt = new DataTable();
            this.Fill(dt, command);
            var list = new List<CodeKubunDTO>();
            CommonUtil.SetDTOListValueFromDataTable<CodeKubunDTO>(list, dt);
            return list;
        }

        #endregion

        #region ICJ取得メソッド
        /// <summary>
        /// ICJ来店予定DBの非連動データを抽出し、リストを返します。
        /// 抽出条件：対象の会社コード、店舗コードと一致するものかつ
        /// 　　　　　予約ID が０でサービス区分コードが空白のものかつ
        /// 　　　　　来店予定DBの更新日時が最新更新日マスタの最新更新日自から最新更新日至のものかつ
        /// 　　　　　来店予定DBの入庫、出庫予定日が処理当日以降のもの
        /// </summary>
        /// <param name="CD_Kaisya_Tenpo">会社コード, 店舗コード</param>
        /// <param name="DD_CurrentDate">処理当日</param>
        /// <param name="DD_LastupdateFrom">最新更新日自</param>
        /// <param name="DD_LastupdateTo">最新更新日至</param>
        /// <returns>検索したICJデータのリスト</returns>
        private List<GetReservationBatchDTO> GetReservationBatchFromICj(List<string> CD_Kaisya_Tenpo, string DD_CurrentDate, string DD_LastupdateFrom, string DD_LastupdateTo)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" SELECT");
            sb.AppendLine(" S.DD_YOTEI");
            sb.AppendLine(",S.TM_YOTEI");
            sb.AppendLine(",S.CD_KATUMOKU");                                                //来店予定DB.活動目的コード
            sb.AppendLine(",S32.KJ_KMNM");                                                  //活動目的DB.活動目的名
            sb.AppendLine(",S32.KJ_STDKMNM");                                               //活動目的DB.標準活動目的名

            //sb.AppendLine(",S26.KJ_KIKKAKE");                                               //活動種別DB.活動種別名
            sb.AppendLine(",S.KB_SNYUUKO");                                                 //来店予定DB.サービス入庫区分
            sb.AppendLine(",S.CD_OKYAKU");                                                  //来店予定DB.お客様コード
            sb.AppendLine(",S.CD_NORIKUSI");                                                //来店予定DB.登録NO陸支コード
            sb.AppendLine(",S.KB_NOSYASYU");                                                //来店予定DB.登録NO車種コード
            sb.AppendLine(",S.CD_NOGYOTAI");                                                //来店予定DB.登録NO業態コード

            //!来店予定お客様名を移送しておく。顧客マスタで見つかったらこれらの値は上書きされる。
            sb.AppendLine(",S.KN_RAIOKANS KN_OKYAKUSE");                                    //来店予定DB.来店お客様名カナ姓
            sb.AppendLine(",S.KN_RAIOKANM KN_OKYAKUME");                                    //来店予定DB.来店お客様名カナ名
            sb.AppendLine(",S.KJ_RAIOKAN1 KJ_OKYAKUM1");                                    //来店予定DB.来店お客様名漢字１
            sb.AppendLine(",S.KJ_RAIOKAN2 KJ_OKYAKUM2");                                    //来店予定DB.来店お客様名漢字２

            sb.AppendLine(",S.NO_NOSEIRI");                                                 //来店予定DB.登録NO整理番号
            sb.AppendLine(",S.CD_OTASTF CD_SYAIN");                                         //来店予定DB.応対予定社員コード
            sb.AppendLine(",S.KB_NYUSYUKO");                                                //来店予定DB.入出庫区分
            sb.AppendLine(",S.CD_ACTITEM");                                                 //来店予定DB.活動項目ID
            sb.AppendLine(",S.NO_ACTITMDT");                                                //来店予定DB.活動項目明細NO
            sb.AppendLine(",S.CD_KAISYA");                                                  //来店予定DB.会社コード
            sb.AppendLine(",S.CD_TENPO");                                                   //来店予定DB.店舗コード
            sb.AppendLine(",S.CD_RAITENID");                                                //来店予定DB.来店予定ID
            sb.AppendLine(",S.NO_YOYAKUID");                                                //来店予定DB.予約ＩＤ
            sb.AppendLine(",S.DT_KOSIN");                                                   //来店予定DB.更新日時
            sb.AppendLine(",RKD.KJ_RIKUSIM");                                               //陸支コードDB.登録NO陸支名称
            sb.AppendLine(",TM.KJ_TENPOMEI");                                               //共通店舗DB.店舗名

            sb.AppendLine(",TMHN.KJ_TENTANMS");                                             //共通店舗DB.販売店舗名称

            sb.AppendLine(" FROM TBTLC14G S");
            sb.AppendLine(" LEFT JOIN TBTLC32M S32 ON S32.CD_KAISYA=S.CD_KAISYA AND S32.CD_BDHANTEN=S.CD_BDHANTEN AND S32.CD_KATUMOKU = S.CD_KATUMOKU AND DD_SAKUZYO = '        ' ");

            //sb.AppendLine(" LEFT JOIN TBTQC26M@ai21j S26 ON S26.CD_KAISYA=S.CD_KAISYA AND S26.CD_BDHANTEN=S.CD_BDHANTEN AND S26.CD_KIKKAKE = S.CD_KIKKAKE");
            sb.AppendLine(" LEFT JOIN TBV0213M RKD ON RKD.CD_KAISYA=S.CD_KAISYA AND RKD.CD_RIKUSI=S.CD_NORIKUSI");
            sb.AppendLine(" LEFT JOIN TBV0201M TM ON TM.CD_KAISYA=S.CD_KAISYA AND TM.CD_TENPO=S.CD_TENPO");
            sb.AppendLine(" LEFT JOIN TBV0201M TMHN ON TMHN.CD_KAISYA=S.CD_KAISYA AND TMHN.CD_TENPO=S.CD_BDHANTEN");

            sb.AppendLine(" WHERE (S.CD_KAISYA, S.CD_TENPO) IN (" + string.Join(",", CD_Kaisya_Tenpo) + ")");
            sb.AppendLine(" AND S.DT_KOSIN BETWEEN TO_DATE("+ "'" + DD_LastupdateFrom + "'" + ",'YYYY/MM/DD HH24:MI:SS') AND TO_DATE(" + "'" + DD_LastupdateTo + "'" + ",'YYYY/MM/DD HH24:MI:SS') ");
            sb.AppendLine(" AND S.DD_YOTEI >= " + "'" + DD_CurrentDate + "'");
            sb.AppendLine(" AND S.NO_YOYAKUID = 0 ");
            sb.AppendLine(" AND S.KB_SNYUUKO = ' '");

            DataTable dt = new DataTable();
            try
            {
                dt = GetFuriwakeData(sb.ToString()).GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                Log.Error(string.Format("message:{0}", ex.Message));
                Console.WriteLine("{2:yyyy/MM/dd HH:mm:ss}:Retrieve Error:{0}. message:{1}", System.Reflection.MethodBase.GetCurrentMethod().Name, ex.Message, DateTime.Now);
                throw;
            }
            var list = new List<GetReservationBatchDTO>();
            CommonUtil.SetDTOListValueFromDataTable<GetReservationBatchDTO>(list, dt);

            return list;
        }

        /// <summary>
        /// 来店予定リストを取得
        /// </summary>
        /// <param name="CD_Kaisya_Tenpo">会社コード, 店舗コード</param>
        /// <returns>来店予定リスト</returns>
        private List<GetVisitCustomerDTO> GetVisitCustomer(List<string> CD_Kaisya_Tenpo)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" SELECT ");
            sb.AppendLine("     CD_KAISYA ");
            sb.AppendLine("     , CD_TENPO ");
            sb.AppendLine("     , CD_OKYAKU ");
            sb.AppendLine("     , DT_YOYAKU ");
            sb.AppendLine("     , TM_YOTEI ");
            sb.AppendLine("     , CD_NORIKUSI ");
            sb.AppendLine("     , KB_NOSYASYU ");
            sb.AppendLine("     , CD_NOGYOTAI ");
            sb.AppendLine("     , NO_NOSEIRI ");
            sb.AppendLine(" FROM ");
            sb.AppendLine("     TVWL101T ");
            sb.AppendLine(" WHERE ");
            sb.AppendLine("     CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine("     AND (CD_KAISYA, CD_TENPO) IN (" + string.Join(",", CD_Kaisya_Tenpo) + ")");
            sb.AppendLine("     AND CD_YOYAKU IS NULL");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();

            command.Add(":CD_HANBAITEN", this.HanbaitenCd);

            DataTable dt = new DataTable();
            try
            {
                this.Fill(dt, command);
            }
            catch (Exception ex)
            {
                Log.Error(string.Format("message:{0}", ex.Message));
                Console.WriteLine("{2:yyyy/MM/dd HH:mm:ss}:Retrieve Error:{0}. message:{1}", System.Reflection.MethodBase.GetCurrentMethod().Name, ex.Message, DateTime.Now);
                throw;
            }
            var list = new List<GetVisitCustomerDTO>();
            CommonUtil.SetDTOListValueFromDataTable<GetVisitCustomerDTO>(list, dt);

            return list;
        }
        #endregion

        /// <summary>
        /// 顧客情報・車両情報を取得する 
        /// ai21, icjの順で顧客情報を検索し、見つかったシステムの車両情報を取得する
        /// </summary>        
        /// <param name="reservations">来店予定DTO</param>
        private void GetCustomerAndCarInfo(IEnumerable<GetReservationBatchDTO> reservations)
        {
            foreach (var rsv in reservations.Where(a => !string.IsNullOrEmpty(a.CDOKYAKU)))
            {
                BatchCustomerDTO customer = null;
                BatchCarInfoDTO carinfo = null;
                customer = GetCustomerFromAi21(rsv.CdKaisya, rsv.CDOKYAKU, rsv.CDTENPO);
                if (customer == null)
                {
                    customer = GetCustomerFromIcj(rsv.CdKaisya, rsv.CDOKYAKU);
                    if (customer == null)
                    {
                        // TODO NOAから顧客情報を取得する
                    }
                    else
                    {

                        // ICJ車両取得
                        carinfo = GetCarInfoFromIcj(rsv);
                    }
                }
                else
                {
                    // ai車両取得
                    carinfo = GetCarInfoFromAi21(rsv);
                }

                // 来店予定情報に顧客情報を埋め込み
                FillCustomerData(rsv, customer);

                // 来店予定情報に車両情報を埋め込み
                FillCarInfoData(rsv, carinfo);
            }
        }

        /// <summary>
        /// ai21から顧客情報を取得する
        /// </summary>
        /// <param name="CD_Kaisya">会社コード</param>
        /// <param name="CD_Okyaku">お客様コード</param>
        /// <param name="CD_TENPO">店舗コード</param>
        /// <returns>顧客情報DTO</returns>
        private BatchCustomerDTO GetCustomerFromAi21(string CD_Kaisya, string CD_Okyaku, string CD_TENPO)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" SELECT");
            sb.AppendLine(" C1.CD_KAISYA");                 //顧客基本DB.会社コード
            sb.AppendLine(",C1.CD_OKYAKU");                 //顧客基本DB.お客コード
            sb.AppendLine(",C1.KN_OKYAKUSE");               //顧客基本DB.お客様カナ姓
            sb.AppendLine(",C1.KN_OKYAKUME");               //顧客基本DB.お客様カナ名
            sb.AppendLine(",C1.KJ_OKYAKUM1");               //顧客基本DB.お客さま名漢字1
            sb.AppendLine(",C1.KJ_OKYAKUM2");               //顧客基本DB.お客さま名漢字2
            sb.AppendLine(",C1.NO_TEL");                    //顧客基本DB.電話番号
            sb.AppendLine(",C1.KB_KYAMASYO");               //顧客基本DB.顧客抹消区分
            sb.AppendLine(",C1.DT_KOSIN");                  //顧客基本DB.更新日時

            sb.AppendLine(",C2.KB_SEIBETU");                //顧客付加DB.性別区分
            sb.AppendLine(",C2.NO_KEITAI");                 //顧客付加DB.携帯電話番号
            sb.AppendLine(",C2.DD_SEINEN");                 //顧客付加DB.生年月日

            //TANTOBUN='5'を取込
            sb.AppendLine(",C4.CD_STAFFTEN");               //顧客担当DB.スタッフ店舗コード
            sb.AppendLine(",C4.CD_STAFF");                  //顧客担当DB.スタッフコード
            sb.AppendLine(",SYND.KJ_SYAINMEI");             //顧客担当社員名

            sb.AppendLine(",C3.KB_KYAYOBI1 ");              //顧客メモDB.顧客予備区分１ 
            sb.AppendLine(",C3.KB_KYAYOBI2 ");              //顧客メモDB.顧客予備区分２ 
            sb.AppendLine(",C3.KB_KYAYOBI3 ");              //顧客メモDB.顧客予備区分３ 
            sb.AppendLine(",C3.KB_KYAYOBI4 ");              //顧客メモDB.顧客予備区分４ 
            sb.AppendLine(",C3.KB_KYAYOBI5 ");              //顧客メモDB.顧客予備区分５ 
            sb.AppendLine(",C3.KB_KYAYOBI6 ");              //顧客メモDB.顧客予備区分６ 
            sb.AppendLine(",C3.KB_KYAYOBI7 ");              //顧客メモDB.顧客予備区分７ 
            sb.AppendLine(",C3.KB_KYAYOBI8 ");              //顧客メモDB.顧客予備区分８ 
            sb.AppendLine(",C3.KB_KYAYOBI9 ");              //顧客メモDB.顧客予備区分９ 
            sb.AppendLine(",C3.KB_KYAYOB10 ");              //顧客メモDB.顧客予備区分１０ 

            sb.AppendLine(" FROM TBAZ000M C1");
            sb.AppendLine(" LEFT JOIN TBAZ001M C2");
            sb.AppendLine("    ON C2.CD_HANBAITEN = C1.CD_HANBAITEN");
            sb.AppendLine("   AND C2.CD_KAISYA=C1.CD_KAISYA AND C2.CD_OKYAKU=C1.CD_OKYAKU");
            sb.AppendLine(" LEFT JOIN TBAZ015M C3");
            sb.AppendLine("    ON C3.CD_HANBAITEN = C1.CD_HANBAITEN");
            sb.AppendLine("   AND C3.CD_KAISYA=C1.CD_KAISYA AND C3.CD_OKYAKU=C1.CD_OKYAKU");

            // おもてなし-1242 2019/11/18 sh.ka START
            //sb.AppendLine(" LEFT JOIN TBAZ006M@ai21j C4 ON C4.CD_KAISYA = C1.CD_KAISYA AND C4.CD_OKYAKU = C1.CD_OKYAKU AND C4.KB_TANTOBUN='5'");
            sb.AppendLine("   LEFT JOIN  ");
            sb.AppendLine("     (   ");
            sb.AppendLine("       SELECT T.CD_HANBAITEN ");
            sb.AppendLine("            , T.CD_KAISYA    ");
            sb.AppendLine("            , T.CD_OKYAKU    ");
            sb.AppendLine("            , T.CD_STAFFTEN   ");
            sb.AppendLine("            , T.CD_STAFF   ");
            sb.AppendLine("         FROM    ");
            sb.AppendLine("         (   ");
            sb.AppendLine("          SELECT UT.CD_HANBAITEN    ");
            sb.AppendLine("               , UT.CD_KAISYA    ");
            sb.AppendLine("               , UT.CD_OKYAKU    ");
            sb.AppendLine("               , UT.CD_STAFFTEN , UT.CD_STAFF    ");
            sb.AppendLine("               , ROW_NUMBER() OVER (   ");
            sb.AppendLine("                   PARTITION BY UT.CD_HANBAITEN  ");
            sb.AppendLine("                               , UT.CD_KAISYA    ");
            sb.AppendLine("                               , UT.CD_OKYAKU    ");
            sb.AppendLine("                       ORDER BY CASE WHEN UT.CD_STAFFTEN = :CD_Tenpo  THEN 0    ");
            sb.AppendLine("                                       ELSE 1  ");
            sb.AppendLine("                                  END  ");
            sb.AppendLine("                               ,CASE WHEN UT.KB_TANTOBUN = '3' THEN 2 --ＤＵＯ担当");
            sb.AppendLine("                                     WHEN UT.KB_TANTOBUN = '5' THEN 3 --レクサス担当");
            sb.AppendLine("                                     WHEN UT.KB_TANTOBUN = '1' THEN 4 --主担当");
            sb.AppendLine("                                     WHEN UT.KB_TANTOBUN = '4' THEN 5 --Ｕ－Ｃａｒ担当");
            sb.AppendLine("                                     WHEN UT.KB_TANTOBUN = '2' THEN 6 --サブ担当");
            sb.AppendLine("                                       ELSE 7  ");
            sb.AppendLine("                                  END  ");
            sb.AppendLine("                 ) PICK   ");
            sb.AppendLine("            FROM TBAZ006M UT   ");
            sb.AppendLine("           WHERE UT.CD_HANBAITEN = :CD_Hanbaiten  ");
            sb.AppendLine("             AND UT.CD_KAISYA = :CD_Kaisya  ");
            sb.AppendLine("         ) T   ");
            sb.AppendLine("        WHERE T.PICK = 1   ");
            sb.AppendLine("     )  C4 /* 顧客担当DB */ ");
            sb.AppendLine("     ON  C1.CD_HANBAITEN = C4.CD_HANBAITEN ");
            sb.AppendLine("     AND  C1.CD_KAISYA = C4.CD_KAISYA ");
            sb.AppendLine("     AND  C1.CD_OKYAKU = C4.CD_OKYAKU ");
            // おもてなし-1242 2019/11/18 sh.ka END

            sb.AppendLine(" LEFT JOIN TBV0214M SYND");
            sb.AppendLine("    ON SYND.CD_HANBAITEN = C4.CD_HANBAITEN");
            sb.AppendLine("   AND SYND.CD_KAISYA=C4.CD_KAISYA AND SYND.CD_SYAIN=C4.CD_STAFF");

            sb.AppendLine(" WHERE ");
            sb.AppendLine("   C1.CD_HANBAITEN = :CD_Hanbaiten");
            sb.AppendLine(" AND C1.CD_KAISYA = :CD_Kaisya");
            sb.AppendLine(" AND C1.CD_OKYAKU = :CD_Okyaku");
            sb.AppendLine(" AND C1.KB_KYAMASYO != '1'");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_Hanbaiten", this.HanbaitenCd);
            command.Add(":CD_Kaisya", CD_Kaisya);
            command.Add(":CD_Okyaku", CD_Okyaku);

            // おもてなし-1242 2019/11/18 sh.ka START
            command.Add(":CD_Tenpo", CD_TENPO);
            // おもてなし-1242 2019/11/18 sh.ka END

            DataTable dt = new DataTable();
            try
            {
                this.Fill(dt, command);
            }
            catch (Exception ex)
            {
                Log.Error(string.Format("message:{0}", ex.Message));
                Console.WriteLine("{2:yyyy/MM/dd HH:mm:ss}:Retrieve Error:{0}. message:{1}", System.Reflection.MethodBase.GetCurrentMethod().Name, ex.Message, DateTime.Now);
                throw;
            }
            if (dt.Rows.Count == 0)
            {
                return null;
            }
            var dtoCust = new BatchCustomerDTO();
            CommonUtil.SetDTOValueFromDataTable(dtoCust, dt);

            //家族誕生日の追加
            dtoCust.FMLBTHS = GetCustomerFamilyBirthday(CD_Kaisya, CD_Okyaku);

            //担当SCの設定
            if (string.IsNullOrEmpty(dtoCust.CD_STAFF))
            {
                var lstTanto = GetSmbKokyakuTanto(CD_Kaisya, CD_TENPO, CD_Okyaku);
                if (lstTanto != null)
                {
                    dtoCust.CD_STAFF = lstTanto.CD_STAFF;
                    dtoCust.CD_STAFFTEN = lstTanto.CD_STAFFTEN;
                    dtoCust.KJ_SYAINMEI = lstTanto.KJ_SYAINMEI;
                }
            }

            //システム由来を1(ai21)に設定
            dtoCust.CD_SRCSYS = 1;
            dtoCust.KB_DCSTMR = DCSTMR_AI21;

            return dtoCust;
        }

        /// <summary>
        /// 顧客担当DBから担当SC情報を取得する
        /// </summary>
        /// <param name="CD_KAISYA">会社コード</param>
        /// <param name="CD_TENPO">店舗コード</param>
        /// <param name="CD_Okyaku">お客様コード</param>
        /// <returns>顧客担当DTO</returns>
        private BatchTBAZ006MDTO GetSmbKokyakuTanto(string CD_KAISYA, string CD_TENPO, string CD_Okyaku)
        {
            string sql =
                " SELECT t1.CD_KAISYA, t1.CD_OKYAKU, t1.KB_TANTOBUN, t1.CD_STAFFTEN, t1.CD_STAFF, SYND.KJ_SYAINMEI"
              + " FROM TBAZ006M t1 "
              + " LEFT JOIN TBV0214M SYND"
              + "    ON SYND.CD_HANBAITEN = t1.CD_HANBAITEN"
              + "   AND SYND.CD_KAISYA=t1.CD_KAISYA AND SYND.CD_SYAIN=t1.CD_STAFF"
              + " WHERE t1.CD_HANBAITEN = :CD_HANBAITEN "
              + "  AND t1.CD_KAISYA = :CD_KAISYA "
              + "  AND t1.CD_OKYAKU = :CD_OKYAKU ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", CD_KAISYA);
            command.Add(":CD_OKYAKU", CD_Okyaku);

            var dt = new DataTable();
            this.Fill(dt, command);
            var list = new List<BatchTBAZ006MDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);

            //担当区分=5は採用
            var lstTgt = list.Where(a => a.KB_TANTOBUN == "5");
            if (lstTgt.Any())
            {
                return lstTgt.First();
            }

            //自店舗、担当区分順リスト
            var lstPrim = list.Where(a => a.CD_STAFFTEN == CD_TENPO).OrderBy(b => b.KB_TANTOBUN);
            if (lstPrim.Any())
            {
                return lstPrim.First();
            }
            //他店舗、担当区分順リスト
            var lstSecd = list.Where(a => a.CD_STAFFTEN != CD_TENPO).OrderBy(b => b.KB_TANTOBUN).OrderBy(b => b.CD_STAFFTEN);
            if (lstSecd.Any())
            {
                return lstSecd.First();
            }

            return null;
        }

        /// <summary>
        /// i-CROP-jから顧客情報を取得する
        /// </summary>
        /// <param name="CD_Kaisya">会社コード</param>
        /// <param name="CD_Okyaku">お客様コード</param>
        /// <returns>顧客情報DTO</returns>
        private BatchCustomerDTO GetCustomerFromIcj(string CD_Kaisya, string CD_Okyaku)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" SELECT");
            sb.AppendLine(" C1.CD_KAISYA");                 //顧客管理DB.会社コード
            sb.AppendLine(",C1.CD_OKYAKU");                 //顧客管理DB.お客コード
            sb.AppendLine(",C1.KN_OKYAKUSE");               //顧客管理DB.お客様カナ姓
            sb.AppendLine(",C1.KN_OKYAKUME");               //顧客管理DB.お客様カナ名
            // 漢字姓名が共に全角ブランクの場合、短縮名を設定
            sb.AppendLine(",CASE WHEN TRIM(BOTH '　' FROM TRIM(C1.KJ_OKYAKUM1)) IS NULL");  //顧客管理DB.お客さま名漢字1
            sb.AppendLine("      AND  TRIM(BOTH '　' FROM TRIM(C1.KJ_OKYAKUM2)) IS NULL");
            sb.AppendLine("THEN C1.MJ_TANSYUKU");
            sb.AppendLine("ELSE C1.KJ_OKYAKUM1");
            sb.AppendLine("END");
            sb.AppendLine("AS KJ_OKYAKUM1");               
            sb.AppendLine(",C1.KJ_OKYAKUM2");               //顧客管理DB.お客さま名漢字2
            sb.AppendLine(",C1.NO_TEL");                    //顧客管理DB.電話番号
            sb.AppendLine(",C1.KB_KYAMASYO");               //顧客管理DB.顧客抹消区分
            sb.AppendLine(",C1.DT_KOSIN");                  //顧客管理DB.更新日時

            sb.AppendLine(",C2.KB_SEIBETU");                //Ｊ顧客付加ＤＢ.性別区分
            sb.AppendLine(",C2.NO_KEITAI");                 //Ｊ顧客付加ＤＢ.携帯電話番号
            sb.AppendLine(",C2.DD_SEINEN");                 //Ｊ顧客付加ＤＢ.生年月日

            sb.AppendLine(",C2.CD_JTTENPO CD_STAFFTEN");    //Ｊ顧客付加ＤＢ.スタッフ店舗コード
            sb.AppendLine(",C2.CD_JTSTAFF CD_STAFF");       //Ｊ顧客付加ＤＢ.スタッフコード
            sb.AppendLine(",SYND.KJ_SYAINMEI");             //顧客担当社員名

            sb.AppendLine(",C3.KB_KYAYOBI1 ");              //Ｊ顧客メモDB.顧客予備区分１ 
            sb.AppendLine(",C3.KB_KYAYOBI2 ");              //Ｊ顧客メモDB.顧客予備区分２ 
            sb.AppendLine(",C3.KB_KYAYOBI3 ");              //Ｊ顧客メモDB.顧客予備区分３ 
            sb.AppendLine(",C3.KB_KYAYOBI4 ");              //Ｊ顧客メモDB.顧客予備区分４ 
            sb.AppendLine(",C3.KB_KYAYOBI5 ");              //Ｊ顧客メモDB.顧客予備区分５ 
            sb.AppendLine(",C3.KB_KYAYOBI6 ");              //Ｊ顧客メモDB.顧客予備区分６ 
            sb.AppendLine(",C3.KB_KYAYOBI7 ");              //Ｊ顧客メモDB.顧客予備区分７ 
            sb.AppendLine(",C3.KB_KYAYOBI8 ");              //Ｊ顧客メモDB.顧客予備区分８ 
            sb.AppendLine(",C3.KB_KYAYOBI9 ");              //Ｊ顧客メモDB.顧客予備区分９ 
            sb.AppendLine(",C3.KB_KYAYOB10 ");              //Ｊ顧客メモDB.顧客予備区分１０ 

            sb.AppendLine(" FROM TBTEC04G C1");
            sb.AppendLine(" LEFT JOIN TBTEC08G C2");
            sb.AppendLine("    ON C2.CD_HANBAITEN = C1.CD_HANBAITEN");
            sb.AppendLine("   AND C2.CD_KAISYA=C1.CD_KAISYA AND C2.CD_OKYAKU=C1.CD_OKYAKU");
            sb.AppendLine(" LEFT JOIN TBTEC13G C3");
            sb.AppendLine("    ON C3.CD_HANBAITEN = C1.CD_HANBAITEN");
            sb.AppendLine("   AND C3.CD_KAISYA=C1.CD_KAISYA AND C3.CD_OKYAKU=C1.CD_OKYAKU");
            sb.AppendLine(" LEFT JOIN TBV0214M SYND");
            sb.AppendLine("    ON SYND.CD_HANBAITEN = C2.CD_HANBAITEN");
            sb.AppendLine("   AND SYND.CD_KAISYA=C2.CD_KAISYA AND SYND.CD_SYAIN=C2.CD_JTSTAFF");

            sb.AppendLine(" WHERE ");
            sb.AppendLine("   C1.CD_HANBAITEN = :CD_Hanbaiten");
            sb.AppendLine(" AND C1.CD_KAISYA = :CD_Kaisya");
            sb.AppendLine(" AND C1.CD_OKYAKU = :CD_Okyaku");
            sb.AppendLine(" AND C1.KB_KYAMASYO != '1'");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_Hanbaiten", this.HanbaitenCd);
            command.Add(":CD_Kaisya", CD_Kaisya);
            command.Add(":CD_Okyaku", CD_Okyaku);

            DataTable dt = new DataTable();
            try
            {
                this.Fill(dt, command);
            }
            catch (Exception ex)
            {
                Log.Error(string.Format("message:{0}", ex.Message));
                Console.WriteLine("{2:yyyy/MM/dd HH:mm:ss}:Retrieve Error:{0}. message:{1}", System.Reflection.MethodBase.GetCurrentMethod().Name, ex.Message, DateTime.Now);
                throw;
            }
            if (dt.Rows.Count == 0)
            {
                return null;
            }
            var dto = new BatchCustomerDTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);

            //家族誕生日の追加
            dto.FMLBTHS = GetCustomerFamilyBirthdayIcj(CD_Kaisya, CD_Okyaku);

            //システム由来を2(icj)に設定
            dto.CD_SRCSYS = 2;
            dto.KB_DCSTMR = DCSTMR_ICJ;

            return dto;
        }

        /// <summary>
        /// 取得した顧客情報を予約情報DTOへ移送する
        /// </summary>
        /// <param name="reservation">予約情報DTO</param>
        /// <param name="customer">顧客情報DTO</param>
        private void FillCustomerData(GetReservationBatchDTO reservation, BatchCustomerDTO customer)
        {
            if (customer != null)
            {
                reservation.KNOKYAKUSE = customer.KN_OKYAKUSE;                     //顧客基本DB.お客様名カナ（姓）
                reservation.KNOKYAKUME = customer.KN_OKYAKUME;                     //顧客基本DB.お客様名カナ（名）
                reservation.KJOKYAKUM1 = customer.KJ_OKYAKUM1;                     //顧客基本DB.お客様名（姓）
                reservation.KJOKYAKUM2 = customer.KJ_OKYAKUM2;                     //顧客基本DB.お客様名（名）
                reservation.NOTEL = customer.NO_TEL;                               //顧客基本DB.電話番号
                reservation.DDSEINEN = customer.DD_SEINEN;                         //顧客付加DB.生年月日
                reservation.KBSEIBETU = customer.KB_SEIBETU;                       //顧客付加DB.性別
                reservation.NOKEITAI = customer.NO_KEITAI;                         //顧客付加DB.携帯電話番号
                reservation.FMLBTHS = customer.FMLBTHS;                            //家族DB.生年月日
                reservation.KBKYAYOBI1 = customer.KB_KYAYOBI1;                     //顧客メモDB.顧客予備区分１
                reservation.KBKYAYOBI2 = customer.KB_KYAYOBI2;                     //顧客メモDB.顧客予備区分２
                reservation.KBKYAYOBI3 = customer.KB_KYAYOBI3;                     //顧客メモDB.顧客予備区分３
                reservation.KBKYAYOBI4 = customer.KB_KYAYOBI4;                     //顧客メモDB.顧客予備区分４
                reservation.KBKYAYOBI5 = customer.KB_KYAYOBI5;                     //顧客メモDB.顧客予備区分５
                reservation.KBKYAYOBI6 = customer.KB_KYAYOBI6;                     //顧客メモDB.顧客予備区分６
                reservation.KBKYAYOBI7 = customer.KB_KYAYOBI7;                     //顧客メモDB.顧客予備区分７
                reservation.KBKYAYOBI8 = customer.KB_KYAYOBI8;                     //顧客メモDB.顧客予備区分８
                reservation.KBKYAYOBI9 = customer.KB_KYAYOBI9;                     //顧客メモDB.顧客予備区分９
                reservation.KBKYAYOB10 = customer.KB_KYAYOB10;                     //顧客メモDB.顧客予備区分１0
                reservation.CDSTAFFTEN = customer.CD_STAFFTEN;                     //スタッフ店舗コード
                reservation.CDSTAFF = customer.CD_STAFF;                           //スタッフコード
                reservation.KJSYAINMEI = customer.KJ_SYAINMEI;                     //スタッフ名
                
                reservation.KB_DCSTMR = customer.KB_DCSTMR;                        //基幹顧客区分
            }
        }

        /// <summary>
        /// ai21から車両情報を取得する
        /// </summary>
        /// <param name="dto">予約情報DTO</param>
        /// <returns>車両情報DTO</returns>
        private BatchCarInfoDTO GetCarInfoFromAi21(GetReservationBatchDTO dto)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" SELECT");
            sb.AppendLine(" S1.CD_KAISYA");                                         //車両基本DB.会社コード
            sb.AppendLine(",S1.CD_OKYAKU");                                         //車両基本DB.お客さまコード
            sb.AppendLine(",S1.CD_NORIKUSI");                                       //車両基本DB.登録ＮＯ陸支コード
            sb.AppendLine(",S1.KB_NOSYASYU");                                       //車両基本DB.登録ＮＯ車種区分
            sb.AppendLine(",S1.CD_NOGYOTAI");                                       //車両基本DB.登録ＮＯ業態コード
            sb.AppendLine(",S1.NO_NOSEIRI");                                        //車両基本DB.登録ＮＯ整理番号
            sb.AppendLine(",RKD.KJ_RIKUSIM");                                       //陸支コードDB.登録NO陸支名称
            sb.AppendLine(",S1.MJ_SYAMEI");                                         //車両基本DB.車名
            sb.AppendLine(",S1.CD_COLOR");                                          //車両基本DB.カラーコード
            sb.AppendLine(",S1.KB_SINCYU");                                         //車両基本DB.顧客分類（新中区分）
            sb.AppendLine(",TO_CHAR(S1.DD_SYODOTOR,'YYYY/MM/DD') DD_SYODOTOR");     //車両基本DB.初度登録年月日
            sb.AppendLine(",TO_CHAR(S1.DD_SYKNMANR,'YYYY/MM/DD') DD_SYKNMANR");     //車両基本DB.車検満了日
            sb.AppendLine(",TO_CHAR(S2.DD_NOUSYA,'YYYY/MM/DD') DD_NOUSYA");         //車両付加DB.納車日
            sb.AppendLine(",S2.CD_HANKAISY");                                       //車両付加DB.販売会社
            sb.AppendLine(",S2.CD_HANTENPO");                                       //車両付加DB.販売店舗コード
            sb.AppendLine(",S2.MJ_SIYOSYA");                                        //車両付加DB.使用者
            sb.AppendLine(",S2.KB_SYRYSKBT");                                       //車両付加DB.車両識別区分
            sb.AppendLine(",S1.MJ_FRAMEKAT");                                       //車両基本DB.フレーム型式
            sb.AppendLine(",S1.NO_FRAME");                                          //車両基本DB.フレームＮＯ
            sb.AppendLine(",S1.DT_KOSIN");                                          //車両基本DB.更新日時
            sb.AppendLine(",TMHN.KJ_TENTANMS");                                     //共通店舗DB.販売店舗名称
            sb.AppendLine(",SRMM.KB_SYAYOBI1 ");              //車両メモDB.車両予備区分１ 
            sb.AppendLine(",SRMM.KB_SYAYOBI2 ");              //車両メモDB.車両予備区分２ 
            sb.AppendLine(",SRMM.KB_SYAYOBI3 ");              //車両メモDB.車両予備区分３ 
            sb.AppendLine(",SRMM.KB_SYAYOBI4 ");              //車両メモDB.車両予備区分４ 
            sb.AppendLine(",SRMM.KB_SYAYOBI5 ");              //車両メモDB.車両予備区分５ 
            sb.AppendLine(",SRMM.KB_SYAYOBI6 ");              //車両メモDB.車両予備区分６ 
            sb.AppendLine(",SRMM.KB_SYAYOBI7 ");              //車両メモDB.車両予備区分７ 
            sb.AppendLine(",SRMM.KB_SYAYOBI8 ");              //車両メモDB.車両予備区分８ 
            sb.AppendLine(",SRMM.KB_SYAYOBI9 ");              //車両メモDB.車両予備区分９ 
            sb.AppendLine(",SRMM.KB_SYAYOB10 ");              //車両メモDB.車両予備区分１０ 

            sb.AppendLine(" FROM TBAZ017M S1");
            sb.AppendLine(" LEFT JOIN TBV0213M RKD");
            sb.AppendLine("    ON RKD.CD_HANBAITEN = S1.CD_HANBAITEN");
            sb.AppendLine("   AND RKD.CD_KAISYA=S1.CD_KAISYA AND RKD.CD_RIKUSI=S1.CD_NORIKUSI");
            sb.AppendLine(" LEFT JOIN TBAZ018M S2");
            sb.AppendLine("    ON S2.CD_HANBAITEN = S1.CD_HANBAITEN");
            sb.AppendLine("   AND S2.CD_KAISYA=S1.CD_KAISYA AND S2.CD_NORIKUSI=S1.CD_NORIKUSI AND S2.KB_NOSYASYU=S1.KB_NOSYASYU AND S2.CD_NOGYOTAI=S1.CD_NOGYOTAI AND S2.NO_NOSEIRI=S1.NO_NOSEIRI");
            sb.AppendLine(" LEFT JOIN TBV0201M TMHN");
            sb.AppendLine("    ON TMHN.CD_HANBAITEN = S2.CD_HANBAITEN");
            sb.AppendLine("   AND TMHN.CD_KAISYA=S2.CD_KAISYA AND TMHN.CD_TENPO=S2.CD_HANTENPO");
            sb.AppendLine(" LEFT JOIN TBAZ020M SRMM ON SRMM.CD_HANBAITEN = S1.CD_HANBAITEN");
            sb.AppendLine("                            AND SRMM.CD_KAISYA = S1.CD_KAISYA");
            sb.AppendLine("                            AND S1.CD_OKYAKU = SRMM.CD_OKYAKU");
            sb.AppendLine("                            AND S1.CD_NORIKUSI = SRMM.CD_NORIKUSI");
            sb.AppendLine("                            AND S1.KB_NOSYASYU = SRMM.KB_NOSYASYU");
            sb.AppendLine("                            AND S1.CD_NOGYOTAI = SRMM.CD_NOGYOTAI");
            sb.AppendLine("                            AND S1.NO_NOSEIRI = SRMM.NO_NOSEIRI");

            sb.AppendLine(" WHERE ");
            sb.AppendLine("   S1.CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine(" AND S1.CD_KAISYA = :CD_KAISYA");
            sb.AppendLine(" AND S1.CD_OKYAKU = :CD_OKYAKU");
            sb.AppendLine(" AND S1.CD_NORIKUSI = :CD_NORIKUSI");
            sb.AppendLine(" AND S1.KB_NOSYASYU = :KB_NOSYASYU");
            sb.AppendLine(" AND S1.CD_NOGYOTAI = :CD_NOGYOTAI");
            sb.AppendLine(" AND S1.NO_NOSEIRI = :NO_NOSEIRI");
            sb.AppendLine(" AND S1.KB_SYAMASSY != '1'");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", dto.CdKaisya);
            command.Add(":CD_OKYAKU", dto.CDOKYAKU);
            command.Add(":CD_NORIKUSI", dto.CDNORIKUSI);
            command.Add(":KB_NOSYASYU", dto.KBNOSYASYU);
            command.Add(":CD_NOGYOTAI", dto.CDNOGYOTAI);
            command.Add(":NO_NOSEIRI", dto.NONOSEIRI);

            DataTable dt = new DataTable();
            try
            {
                this.Fill(dt, command);
            }
            catch (Exception ex)
            {
                Log.Error(string.Format("message:{0}", ex.Message));
                Console.WriteLine("{2:yyyy/MM/dd HH:mm:ss}:Retrieve Error:{0}. message:{1}", System.Reflection.MethodBase.GetCurrentMethod().Name, ex.Message, DateTime.Now);
                throw;
            }
            if (dt.Rows.Count == 0)
            {
                return null;
            }
            var val = new BatchCarInfoDTO();
            CommonUtil.SetDTOValueFromDataTable(val, dt);

            //システム由来を1(ai21)に設定
            val.CD_SRCSYS = 1;
            val.KB_DCSTMR = DCSTMR_AI21;
            return val;
        }

        /// <summary>
        /// i-CROP-jから車両情報を取得する
        /// </summary>
        /// <param name="dto">予約情報DTO</param>
        /// <returns>車両情報DTO</returns>
        private BatchCarInfoDTO GetCarInfoFromIcj(GetReservationBatchDTO dto)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(" SELECT");
            sb.Append(" S1.CD_KAISYA");                                         //車両管理DB.会社コード
            sb.Append(",S1.CD_OKYAKU");                                         //車両管理DB.お客さまコード
            sb.Append(",S1.CD_NORIKUSI");                                       //車両管理DB.登録ＮＯ陸支コード
            sb.Append(",S1.KB_NOSYASYU");                                       //車両管理DB.登録ＮＯ車種区分
            sb.Append(",S1.CD_NOGYOTAI");                                       //車両管理DB.登録ＮＯ業態コード
            sb.Append(",S1.NO_NOSEIRI");                                        //車両管理DB.登録ＮＯ整理番号
            sb.Append(",RKD.KJ_RIKUSIM");                                       //陸支コードDB.登録NO陸支名称
            //--車名空白の場合はTBV0232Mより取得
            sb.Append(",CASE WHEN TRIM(BOTH '　' FROM TRIM(S1.MJ_SYAMEI)) IS NULL ");  //車両管理DB.車名
            sb.Append("     THEN SRSC.MJ_SYAMEI");
            sb.Append("     ELSE S1.MJ_SYAMEI END");
            sb.Append(" as MJ_SYAMEI");
            sb.Append(",S1.CD_COLOR");                                          //車両管理DB.カラーコード
            sb.Append(",S1.KB_SINCYU");                                         //車両管理DB.顧客分類（新中区分）
            sb.Append(",S1.DD_SYOTORO DD_SYODOTOR");                            //車両管理DB.初度登録年月日
            sb.Append(",S1.DD_SYAKENMN DD_SYKNMANR");                           //車両管理DB.車検満了日
            //sb.AppendLine(",S2.CD_HANKAISY");                                       //車両付加DB.販売会社
            //sb.AppendLine(",S2.CD_HANTENPO");                                       //車両付加DB.販売店舗コード
            //sb.AppendLine(",S2.MJ_SIYOSYA");                                        //車両付加DB.使用者
            sb.Append(",S1.MJ_FRAMEKAT");                                       //車両管理DB.フレーム型式
            sb.Append(",S1.NO_FRAME");                                          //車両管理DB.フレームＮＯ
            sb.Append(",S1.DT_KOSIN");                                          //車両管理DB.更新日時
            sb.Append(",SRMM.KB_SYAYOBI1 ");              //Ｊ車両メモDB.車両予備区分１
            sb.Append(",SRMM.KB_SYAYOBI2 ");              //Ｊ車両メモDB.車両予備区分２ 
            sb.Append(",SRMM.KB_SYAYOBI3 ");              //Ｊ車両メモDB.車両予備区分３ 
            sb.Append(",SRMM.KB_SYAYOBI4 ");              //Ｊ車両メモDB.車両予備区分４ 
            sb.Append(",SRMM.KB_SYAYOBI5 ");              //Ｊ車両メモDB.車両予備区分５ 
            sb.Append(",SRMM.KB_SYAYOBI6 ");              //Ｊ車両メモDB.車両予備区分６ 
            sb.Append(",SRMM.KB_SYAYOBI7 ");              //Ｊ車両メモDB.車両予備区分７ 
            sb.Append(",SRMM.KB_SYAYOBI8 ");              //Ｊ車両メモDB.車両予備区分８ 
            sb.Append(",SRMM.KB_SYAYOBI9 ");              //Ｊ車両メモDB.車両予備区分９ 
            sb.Append(",SRMM.KB_SYAYOB10 ");              //Ｊ車両メモDB.車両予備区分１０ 

            sb.Append(" FROM TBTEC05G S1");
            sb.Append(" LEFT JOIN TBV0213M RKD ON RKD.CD_KAISYA=S1.CD_KAISYA AND RKD.CD_RIKUSI=S1.CD_NORIKUSI");
            sb.Append(" LEFT JOIN TBTEC12G SRMM ON SRMM.CD_KAISYA=S1.CD_KAISYA");
            sb.Append("                               AND S1.CD_OKYAKU = SRMM.CD_OKYAKU");
            sb.Append("                               AND S1.CD_NORIKUSI = SRMM.CD_NORIKUSI");
            sb.Append("                               AND S1.KB_NOSYASYU = SRMM.KB_NOSYASYU");
            sb.Append("                               AND S1.CD_NOGYOTAI = SRMM.CD_NOGYOTAI");
            sb.Append("                               AND S1.NO_NOSEIRI = SRMM.NO_NOSEIRI");
            sb.Append(" LEFT JOIN TBV0232M SRSC ON S1.CD_KAISYA = SRSC.CD_KAISYA");
            sb.Append("                               AND S1.CD_21SYAMEI = SRSC.CD_SYAMEI");
            sb.Append(" WHERE ");
            sb.Append("   S1.CD_KAISYA = :CD_KAISYA");
            sb.Append(" AND S1.CD_OKYAKU = :CD_OKYAKU");
            sb.Append(" AND S1.CD_NORIKUSI = :CD_NORIKUSI");
            sb.Append(" AND S1.KB_NOSYASYU = :KB_NOSYASYU");
            sb.Append(" AND S1.CD_NOGYOTAI = :CD_NOGYOTAI");
            sb.Append(" AND S1.NO_NOSEIRI = :NO_NOSEIRI");
            sb.Append(" AND S1.KB_SYAMASSY != '1'");

            // SQLコマンドの置換
            string sbText = sb.ToString();
            sbText = sbText.Replace(":CD_KAISYA", "'" + (dto.CdKaisya != null ? dto.CdKaisya.Trim() : "") + "'");
            sbText = sbText.Replace(":CD_OKYAKU", "'" + (dto.CDOKYAKU != null ? dto.CDOKYAKU.Trim() : "") + "'");
            sbText = sbText.Replace(":CD_NORIKUSI", "'" + (dto.CDNORIKUSI != null ? dto.CDNORIKUSI.Trim().PadRight(5) : "") + "'");
            string noGyotaiCd = dto.CDNOGYOTAI != null ? dto.CDNOGYOTAI.Trim() : "";
            string keyNoGyotaiCd = Microsoft.VisualBasic.Strings.StrConv(noGyotaiCd,
            Microsoft.VisualBasic.VbStrConv.Katakana |
            Microsoft.VisualBasic.VbStrConv.Narrow,
            0x411);
            sbText = sbText.Replace(":CD_NOGYOTAI", "'" + keyNoGyotaiCd + "'");
            string keyNoSyasyuKb = (dto.KBNOSYASYU ?? string.Empty).Trim().PadRight(3);
            sbText = sbText.Replace(":KB_NOSYASYU", "'" + keyNoSyasyuKb + "'");
            string keyNoSeiriNo = (dto.NONOSEIRI ?? string.Empty).Trim().PadLeft(4, '0');
            sbText = sbText.Replace(":NO_NOSEIRI", "'" + keyNoSeiriNo + "'");
            DataTable dt = new DataTable();

            try
            {
                // 処理の実行
                dt = GetFuriwakeData(sbText).GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {

                Log.Error(string.Format("message:{0}", ex.Message));
                Console.WriteLine("{2:yyyy/MM/dd HH:mm:ss}:Retrieve Error:{0}. message:{1}", System.Reflection.MethodBase.GetCurrentMethod().Name, ex.Message, DateTime.Now);
                throw;
            }

            if (dt.Rows.Count == 0)
            {
                return null;
            }

            var val = new BatchCarInfoDTO();
            CommonUtil.SetDTOValueFromDataTable(val, dt);

            //システム由来を2(icj)に設定
            val.CD_SRCSYS = 2;
            val.KB_DCSTMR = DCSTMR_ICJ;

            if (!string.IsNullOrEmpty(val.DD_SYODOTOR) && val.DD_SYODOTOR.Length == 8)
            {
                val.DD_SYODOTOR = string.Format("{0}/{1}/{2}", val.DD_SYODOTOR.Substring(0, 4), val.DD_SYODOTOR.Substring(4, 2), val.DD_SYODOTOR.Substring(6, 2));
            }
            if (!string.IsNullOrEmpty(val.DD_SYKNMANR) && val.DD_SYKNMANR.Length == 8)
            {
                val.DD_SYKNMANR = string.Format("{0}/{1}/{2}", val.DD_SYKNMANR.Substring(0, 4), val.DD_SYKNMANR.Substring(4, 2), val.DD_SYKNMANR.Substring(6, 2));
            }
            return val;
        }

        /// <summary>
        /// 取得した車両情報を予約情報DTOへ移送する
        /// </summary>
        /// <param name="reservation">予約情報DTO</param>
        /// <param name="carinfo"></param>
        private void FillCarInfoData(GetReservationBatchDTO reservation, BatchCarInfoDTO carinfo)
        {
            if (carinfo != null)
            {
                reservation.CDNORIKUSI = carinfo.CD_NORIKUSI;               //車両基本DB.登録ＮＯ陸支コード
                reservation.KBNOSYASYU = carinfo.KB_NOSYASYU;               //車両基本DB.登録ＮＯ車種区分
                reservation.CDNOGYOTAI = carinfo.CD_NOGYOTAI;               //車両基本DB.登録ＮＯ業態コード
                reservation.NONOSEIRI = carinfo.NO_NOSEIRI;                 //車両基本DB.登録ＮＯ整理番号
                reservation.KJRIKUSIM = carinfo.KJ_RIKUSIM;                 //陸支コードDB.登録NO陸支名称
                reservation.MJSYAMEI = carinfo.MJ_SYAMEI;                   //車両基本DB.車名
                reservation.CDCOLOR = carinfo.CD_COLOR;                     //車両基本DB.カラーコード
                reservation.KBSINCYU = carinfo.KB_SINCYU;                   //車両基本DB.顧客分類（新中区分）
                reservation.DDSYODOTOR = carinfo.DD_SYODOTOR;               //車両基本DB.初度登録年月日
                reservation.DDSYKNMANR = carinfo.DD_SYKNMANR;               //車両基本DB.車検満了日
                reservation.CDHANKAISY = carinfo.CD_HANKAISY;               //車両付加DB.販売会社
                reservation.CDHANTENPO = carinfo.CD_HANTENPO;               //車両付加DB.販売店舗コード
                reservation.MJSIYOSYA = carinfo.MJ_SIYOSYA;                 //車両付加DB.使用者
                reservation.KBSYRYSKBT = carinfo.KB_SYRYSKBT;               //車両付加DB.車両識別区分
                reservation.MJFRAMEKAT = carinfo.MJ_FRAMEKAT;               //車両基本DB.フレーム型式
                reservation.NOFRAME = carinfo.NO_FRAME;                     //車両基本DB.フレームＮＯ
                reservation.KJTENTANMS = carinfo.KJ_TENTANMS;               //共通店舗DB.販売店舗名称
                reservation.DDNOUSYA = carinfo.DD_NOUSYA;                    //車両付加DB.納車日
                reservation.KBSYAYOBI1 = carinfo.KB_SYAYOBI1;                     //顧客メモDB.顧客予備区分１
                reservation.KBSYAYOBI2 = carinfo.KB_SYAYOBI2;                     //顧客メモDB.顧客予備区分２
                reservation.KBSYAYOBI3 = carinfo.KB_SYAYOBI3;                     //顧客メモDB.顧客予備区分３
                reservation.KBSYAYOBI4 = carinfo.KB_SYAYOBI4;                     //顧客メモDB.顧客予備区分４
                reservation.KBSYAYOBI5 = carinfo.KB_SYAYOBI5;                     //顧客メモDB.顧客予備区分５
                reservation.KBSYAYOBI6 = carinfo.KB_SYAYOBI6;                     //顧客メモDB.顧客予備区分６
                reservation.KBSYAYOBI7 = carinfo.KB_SYAYOBI7;                     //顧客メモDB.顧客予備区分７
                reservation.KBSYAYOBI8 = carinfo.KB_SYAYOBI8;                     //顧客メモDB.顧客予備区分８
                reservation.KBSYAYOBI9 = carinfo.KB_SYAYOBI9;                     //顧客メモDB.顧客予備区分９
                reservation.KBSYAYOB10 = carinfo.KB_SYAYOB10;                     //顧客メモDB.顧客予備区分１0

                reservation.KB_DCSTMR = carinfo.KB_DCSTMR;                        //基幹顧客区分

            }
        }

        #region NOA取得メソッド
        /// <summary>
        /// NOA予約情報を抽出し、NOA予約テーブルをリストで返します。
        /// 抽出条件：対象の会社コード、店舗コードと一致するものかつ
        /// 　　　　　活動予定テーブルの更新日時が最新更新日マスタの最新更新日自から最新更新日至のものかつ
        /// 　　　　　活動予定テーブルの活動予定日が処理当日以降のもの
        /// </summary>
        /// <param name="CD_Kaisya">会社コード</param>
        /// <param name="CD_Tenpo">店舗コード</param>
        /// <param name="DD_CurrentDate">処理当日</param>
        /// <param name="DD_LastupdateFrom">最新更新日自</param>
        /// <param name="DD_LastupdateTo">最新更新日至</param>
        /// <returns>検索したNOAデータのリスト</returns>
        private List<GetReservationBatchDTO> getReservationBatchFromNoa(string CD_Kaisya, string CD_Tenpo, string DD_CurrentDate, string DD_LastupdateFrom, string DD_LastupdateTo)
        {
            //システム由来を3(NOA)に設定
            //list.ForEach(a => a.CDSRCSYS = 3);

            return new List<GetReservationBatchDTO>();
        }
        #endregion


        /// <summary>
        /// 顧客担当DBの変更検出
        /// </summary>
        /// <param name="CD_Kaisya">会社コード</param>
        /// <param name="CD_Tenpo">店舗コード</param>
        /// <param name="DD_CurrentDate">処理当日</param>
        /// <param name="DD_LastupdateFrom">最新更新日自</param>
        /// <param name="DD_LastupdateTo">最新更新日至</param>
        /// <returns></returns>
        public List<ReservationCheckTantoDTO> GetReservationModifiedTBAZ006M(string CD_Kaisya, string CD_Tenpo, string DD_CurrentDate, string DD_LastupdateFrom, string DD_LastupdateTo)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("SELECT");
            sb.AppendLine(" S.CD_YOYAKU");
            sb.AppendLine(",S.CD_KAISYA");
            sb.AppendLine(",S.CD_TENPO");
            sb.AppendLine(",S.DT_YOYAKU");
            sb.AppendLine(",S.CD_SMBYOYAKU");
            sb.AppendLine(",S.CD_OKYAKU");

            sb.AppendLine(",S.CD_CSTMR");
            sb.AppendLine(",S.DT_KOSIN");

            sb.AppendLine(",KTD.DT_KOSIN DT_KOSIN_SMB");                                        //

            sb.AppendLine(" FROM  ");
            sb.AppendLine(" (  ");
            sb.AppendLine("  SELECT ");
            sb.AppendLine("    S.CD_HANBAITEN, ");
            sb.AppendLine("    S.CD_YOYAKU, ");
            sb.AppendLine("    S.CD_KAISYA, ");
            sb.AppendLine("    S.CD_TENPO, ");
            sb.AppendLine("    S.DT_YOYAKU, ");
            sb.AppendLine("    S.CD_SMBYOYAKU, ");
            sb.AppendLine("    S.CD_OKYAKU, ");
            sb.AppendLine("    S.CD_CSTMR, ");
            sb.AppendLine("    S.DT_KOSIN ");
            sb.AppendLine("  FROM TVWL101T S ");
            sb.AppendLine("  WHERE S.CD_HANBAITEN = :CD_Hanbaiten ");
            sb.AppendLine("    AND S.CD_KAISYA = :CD_Kaisya ");
            sb.AppendLine("    AND S.CD_TENPO = :CD_Tenpo ");
            sb.AppendLine("    AND (S.KB_DELETE = '0' OR S.KB_DELETE IS NULL) ");
            sb.AppendLine("    AND S.DT_YOYAKU >= :DD_CurrentDate ");
            sb.AppendLine(") S ");
            sb.AppendLine("INNER JOIN  TBAZ006M KTD ");
            sb.AppendLine("    ON KTD.CD_HANBAITEN = S.CD_HANBAITEN ");
            sb.AppendLine("    AND KTD.CD_KAISYA = S.CD_KAISYA ");
            sb.AppendLine("    AND KTD.CD_OKYAKU = S.CD_OKYAKU ");
            sb.AppendLine("    AND KTD.DT_KOSIN BETWEEN ");
            sb.AppendLine("            TO_DATE(:DD_LastupdateFrom, 'YYYY/MM/DD HH24:MI:SS') ");
            sb.AppendLine("            AND TO_DATE(:DD_LastupdateTo, 'YYYY/MM/DD HH24:MI:SS') ");
            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_Hanbaiten", this.HanbaitenCd);
            command.Add(":CD_Kaisya", CD_Kaisya);
            command.Add(":CD_Tenpo", CD_Tenpo);
            command.Add(":DD_CurrentDate", DD_CurrentDate);
            command.Add(":DD_LastupdateFrom", DD_LastupdateFrom);
            command.Add(":DD_LastupdateTo", DD_LastupdateTo);

            DataTable dt = new DataTable();
            this.Fill(dt, command);
            var list = new List<ReservationCheckTantoDTO>();
            CommonUtil.SetDTOListValueFromDataTable<ReservationCheckTantoDTO>(list, dt);

            foreach (var dtoCust in list)
            {
                //担当SCの設定
                var lstTanto = GetSmbKokyakuTanto(CD_Kaisya, CD_Tenpo, dtoCust.CdOkyaku);
                if (lstTanto != null)
                {
                    dtoCust.CD_STAFF_NEW = lstTanto.CD_STAFF;
                    dtoCust.CD_STAFFTEN_NEW = lstTanto.CD_STAFFTEN;
                    dtoCust.KJ_SYAINMEI_NEW = lstTanto.KJ_SYAINMEI;
                }
            }

            return list;
        }

        /// <summary>
        /// エンジニア計画DBの変更検出
        /// </summary>
        /// <param name="CD_Kaisya">会社コード</param>
        /// <param name="CD_Tenpo">店舗コード</param>
        /// <param name="DD_CurrentDate">処理当日</param>
        /// <param name="DD_LastupdateFrom">最新更新日自</param>
        /// <param name="DD_LastupdateTo">最新更新日至</param>
        /// <returns></returns>
        public List<ReservationCheckMekaDTO> GetReservationModifiedTBSA012G(string CD_Kaisya, string CD_Tenpo, string DD_CurrentDate, string DD_LastupdateFrom, string DD_LastupdateTo)
        {
            // 取得API呼び出し
            StringBuilder sbAi = new StringBuilder();
            sbAi.Append(" SELECT ");
            sbAi.Append(" SR.CD_KAISYA ");
            sbAi.Append(" , SR.CD_TENPO ");
            sbAi.Append(" , SR.NO_YOYAKUID ");
            sbAi.Append(" , SR.CD_YOYKMSAI ");
            sbAi.Append(" , EP.CD_SYAIN STALL_SYAIN_NEW ");
            sbAi.Append(" , SYND2.KJ_SYAINMEI STALL_SYAINM_NEW ");
            sbAi.Append(" , EP.DT_KOSIN DT_KOSIN_SMB ");
            sbAi.Append(" FROM ");
            sbAi.Append(" TBSA005G SR ");
            sbAi.Append(" LEFT JOIN( ");
            sbAi.Append(" SELECT ");
            sbAi.Append(" CD_KAISYA ");
            sbAi.Append(" , CD_TENPO ");
            sbAi.Append(" , NO_YOYAKUID ");
            sbAi.Append(" , CD_YOYKMSAI ");
            sbAi.Append(" , MIN(CD_SYAIN) CD_SYAIN ");
            sbAi.Append(" , MAX(DT_KOSIN) DT_KOSIN ");
            sbAi.Append(" FROM ");
            sbAi.Append(" TBSA012G ");
            sbAi.Append(" GROUP BY ");
            sbAi.Append(" CD_KAISYA ");
            sbAi.Append(" , CD_TENPO ");
            sbAi.Append(" , NO_YOYAKUID ");
            sbAi.Append(" , CD_YOYKMSAI ");
            sbAi.Append(" ) EP ");
            sbAi.Append(" ON EP.CD_KAISYA = SR.CD_KAISYA ");
            sbAi.Append(" AND EP.CD_TENPO = SR.CD_TENPO ");
            sbAi.Append(" AND EP.NO_YOYAKUID = SR.NO_YOYAKUID ");
            sbAi.Append(" AND EP.CD_YOYKMSAI = SR.CD_YOYKMSAI ");
            sbAi.Append(" LEFT JOIN TBV0214M SYND2 ");
            sbAi.Append(" ON SYND2.CD_KAISYA = EP.CD_KAISYA ");
            sbAi.Append(" AND SYND2.CD_SYAIN = EP.CD_SYAIN ");
            sbAi.Append(" WHERE ");
            sbAi.Append(" SR.MJ_SAKUJYO = '0' ");
            sbAi.Append(" AND EP.DT_KOSIN BETWEEN TO_DATE(:DD_LastupdateFrom, 'YYYY/MM/DD HH24:MI:SS') AND TO_DATE(:DD_LastupdateTo, 'YYYY/MM/DD HH24:MI:SS') ");
            // SQLコマンドの置換
            string sbText = sbAi.ToString();
            sbText = sbText.Replace(":DD_LastupdateTo", "'" + DD_LastupdateTo + "'");
            sbText = sbText.Replace(":DD_LastupdateFrom", "'" + DD_LastupdateFrom + "'");
            DataTable dtAi = new DataTable();
            // API処理の実行
            dtAi = GetFuriwakeData(sbText).GetAwaiter().GetResult();

            // おもてなしテーブル参照
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" SELECT ");
            sb.AppendLine(" S.CD_YOYAKU ");
            sb.AppendLine(" , S.CD_KAISYA ");
            sb.AppendLine(" , S.CD_TENPO ");
            sb.AppendLine(" , S.DT_YOYAKU ");
            sb.AppendLine(" , S.CD_SMBYOYAKU ");
            sb.AppendLine(" , S.DT_KOSIN ");
            sb.AppendLine(" , S.CD_YOYKMSAI ");
            sb.AppendLine(" FROM ");
            sb.AppendLine(" TVWL101T S ");
            sb.AppendLine(" WHERE ");
            sb.AppendLine(" S.CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine(" AND S.CD_KAISYA = :CD_Kaisya ");
            sb.AppendLine(" AND S.CD_TENPO = :CD_Tenpo ");
            sb.AppendLine(" AND(S.KB_DELETE = '0' OR S.KB_DELETE IS NULL) ");
            sb.AppendLine(" AND S.DT_YOYAKU >= :DD_CurrentDate ");
            // コマンドの設定
            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_Kaisya", CD_Kaisya);
            command.Add(":CD_Tenpo", CD_Tenpo);
            command.Add(":DD_CurrentDate", DD_CurrentDate);
            // SQLの実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);
            // LINQで結合
            var result = dt.AsEnumerable()
                .Join(
                    dtAi.AsEnumerable(),
                    a => new 
                    {
                        CD_KAISYA = a.Field<string>("CD_KAISYA")  
                        ,CD_TENPO = a.Field<string>("CD_TENPO") 
                        ,NO_YOYAKUID = a["CD_SMBYOYAKU"] == DBNull.Value ? "" : a.Field<string>("CD_SMBYOYAKU").Substring(1)
                        ,CD_YOYKMSAI = (long)(a.Field<int?>("CD_YOYKMSAI") ?? 0)
                    },
                    b => new 
                    {
                        CD_KAISYA = b.Table.Columns.Contains("CD_KAISYA") ? b.Field<string>("CD_KAISYA") : ""
                        ,CD_TENPO = b.Table.Columns.Contains("CD_TENPO") ? b.Field<string>("CD_TENPO") : ""
                        ,NO_YOYAKUID = b.Table.Columns.Contains("NO_YOYAKUID") ? b["NO_YOYAKUID"] == DBNull.Value ? "" : b.Field<long>("NO_YOYAKUID").ToString() : ""
                        ,CD_YOYKMSAI = b.Table.Columns.Contains("CD_YOYKMSAI") ? b.Field<long?>("CD_YOYKMSAI") ?? 0 : 0
                    },
                    (a, b) => new
                    {
                        CD_YOYAKU = a.Field<long>("CD_YOYAKU")
                        , CD_KAISYA = a.Field<string>("CD_KAISYA")
                        , CD_TENPO = a.Field<string>("CD_TENPO")
                        , DT_YOYAKU = a.Field<string>("DT_YOYAKU")
                        , CD_SMBYOYAKU = a.Field<string>("CD_SMBYOYAKU")
                        , DT_KOSIN = a.Field<DateTime>("DT_KOSIN")
                        , STALL_SYAIN_NEW = b.Field<string>("STALL_SYAIN_NEW")
                        , STALL_SYAINM_NEW = b.Field<string>("STALL_SYAINM_NEW")
                        , DT_KOSIN_SMB = b.Field<DateTime>("DT_KOSIN_SMB")
                    }
                );
            // 結果をデータテーブルに保存
            DataTable resultDt = new DataTable();
            resultDt = ToDataTable(result);
            // モデルに組み込み
            var list = new List<ReservationCheckMekaDTO>();
            CommonUtil.SetDTOListValueFromDataTable<ReservationCheckMekaDTO>(list, resultDt);

            list.ForEach(a => a.NO_PRIO = 1);
            return list;
        }

        /// <summary>
        /// スタッフストール割当ＤＢの変更検出
        /// </summary>
        /// <param name="CD_Kaisya">会社コード</param>
        /// <param name="CD_Tenpo">店舗コード</param>
        /// <param name="DD_CurrentDate">処理当日</param>
        /// <param name="DD_LastupdateFrom">最新更新日自</param>
        /// <param name="DD_LastupdateTo">最新更新日至</param>
        /// <returns></returns>
        public List<ReservationCheckMekaDTO> GetReservationModifiedTBSA011G(string CD_Kaisya, string CD_Tenpo, string DD_CurrentDate, string DD_LastupdateFrom, string DD_LastupdateTo)
        {
            StringBuilder sbAi = new StringBuilder();
            sbAi.Append(" SELECT ");
            sbAi.Append(" SSW.CD_SYAIN ");
            sbAi.Append(" ,SSW.DT_KOSIN ");
            sbAi.Append(" ,SR.CD_KAISYA ");
            sbAi.Append(" ,SR.CD_TENPO ");
            sbAi.Append(" ,SR.NO_YOYAKUID ");
            sbAi.Append(" ,SR.CD_YOYKMSAI ");
            sbAi.Append(" FROM ");
            sbAi.Append(" TBSA005G SR ");
            sbAi.Append(" LEFT JOIN TBSA011G SSW ");
            sbAi.Append(" ON SSW.CD_KAISYA = SR.CD_KAISYA ");
            sbAi.Append(" AND SSW.CD_TENPO = SR.CD_TENPO ");
            sbAi.Append(" AND SSW.NO_STALL = SR.NO_STALL ");
            sbAi.Append(" AND TO_CHAR(SSW.DT_SAGYO, 'YYYYMMDD') = TO_CHAR(SR.DT_SIYOST, 'YYYYMMDD') ");
            sbAi.Append(" WHERE ");
            sbAi.Append(" SR.MJ_SAKUJYO = '0' ");
            sbAi.Append(" AND SSW.DT_KOSIN BETWEEN TO_DATE(:DD_LastupdateFrom, 'YYYY/MM/DD HH24:MI:SS') AND TO_DATE(:DD_LastupdateTo, 'YYYY/MM/DD HH24:MI:SS') ");
            // SQLコマンドの置換
            string sbText = sbAi.ToString();
            sbText = sbText.Replace(":DD_LastupdateTo", "'" + DD_LastupdateTo + "'");
            sbText = sbText.Replace(":DD_LastupdateFrom", "'" + DD_LastupdateFrom + "'");
            // API処理の実行
            DataTable dtAi = new DataTable();
            dtAi = GetFuriwakeData(sbText).GetAwaiter().GetResult();

            // おもてなしテーブル参照
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" SELECT ");
            sb.AppendLine(" S.CD_YOYAKU ");
            sb.AppendLine(" , S.CD_KAISYA ");
            sb.AppendLine(" , S.CD_TENPO ");
            sb.AppendLine(" , S.DT_YOYAKU ");
            sb.AppendLine(" , S.CD_SMBYOYAKU ");
            sb.AppendLine(" , S.DT_KOSIN ");
            sb.AppendLine(" , S.CD_YOYKMSAI ");
            sb.AppendLine(" FROM ");
            sb.AppendLine(" TVWL101T S ");
            sb.AppendLine(" WHERE ");
            sb.AppendLine(" S.CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine(" AND S.CD_KAISYA = :CD_Kaisya ");
            sb.AppendLine(" AND S.CD_TENPO = :CD_Tenpo ");
            sb.AppendLine(" AND (S.KB_DELETE = '0' OR S.KB_DELETE IS NULL) ");
            sb.AppendLine(" AND S.DT_YOYAKU >= :DD_CurrentDate ");
            // コマンドの設定
            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_Kaisya", CD_Kaisya);
            command.Add(":CD_Tenpo", CD_Tenpo);
            command.Add(":DD_CurrentDate", DD_CurrentDate);
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            // LINQで結合（１回目）
            var smallResult = dt.AsEnumerable()
                .Join(
                    dtAi.AsEnumerable(),
                    a => new
                    {
                        CD_KAISYA = a.Field<string>("CD_KAISYA"),
                        CD_TENPO = a.Field<string>("CD_TENPO"),
                        NO_YOYAKUID = a["CD_SMBYOYAKU"] == DBNull.Value ? "" : a.Field<string>("CD_SMBYOYAKU").Substring(1),
                        CD_YOYKMSAI = (long)(a.Field<int?>("CD_YOYKMSAI") ?? 0)
                    },
                    b => new
                    {
                        CD_KAISYA = b.Table.Columns.Contains("CD_KAISYA") ? b.Field<string>("CD_KAISYA") : "",
                        CD_TENPO = b.Table.Columns.Contains("CD_TENPO") ? b.Field<string>("CD_TENPO") : "",
                        NO_YOYAKUID = b.Table.Columns.Contains("NO_YOYAKUID") ? b["NO_YOYAKUID"] == DBNull.Value ? "" : b.Field<long>("NO_YOYAKUID").ToString() : "",
                        CD_YOYKMSAI = b.Table.Columns.Contains("CD_YOYKMSAI") ? b.Field<long?>("CD_YOYKMSAI") ?? 0 : 0
                    },
                    (a, b) => new { a, b }
                )
                .GroupBy(x => new
                {
                    CD_YOYAKU = x.a.Field<long>("CD_YOYAKU"),
                    CD_KAISYA = x.a.Field<string>("CD_KAISYA"),
                    CD_TENPO = x.a.Field<string>("CD_TENPO"),
                    DT_YOYAKU = x.a.Field<string>("DT_YOYAKU"),
                    CD_SMBYOYAKU = x.a.Field<string>("CD_SMBYOYAKU"),
                    DT_KOSIN = x.a.Field<DateTime>("DT_KOSIN")
                })
                .Select(g => { 
                    var maxDtKosin = g.Max(x => x.b.Field<DateTime>("DT_KOSIN"));
                    return new
                    {
                        g.Key.CD_YOYAKU,
                        g.Key.CD_KAISYA,
                        g.Key.CD_TENPO,
                        g.Key.DT_YOYAKU,
                        g.Key.CD_SMBYOYAKU,
                        g.Key.DT_KOSIN,
                        DT_KOSIN_SMB = maxDtKosin,
                        STALL_SYAIN_NEW = g
                            .Where(x => x.b.Field<DateTime>("DT_KOSIN") == maxDtKosin)
                            .Select(x => x.b.Field<string>("CD_SYAIN"))
                            .Min()
                    };
                });

            DataTable smallDt = new DataTable();
            this.Fill(dt, command);
            // おもてなしテーブル参照２
            StringBuilder sbb = new StringBuilder();
            sbb.AppendLine(" SELECT ");
            sbb.AppendLine(" SYNS.CD_KAISYA ");
            sbb.AppendLine(" ,SYNS.CD_SYAIN ");
            sbb.AppendLine(" ,SYNS.KJ_SYAINMEI STALL_SYAINM_NEW ");
            sbb.AppendLine(" FROM ");
            sbb.AppendLine(" TBV0214M SYNS ");
            sbb.AppendLine(" WHERE ");
            sbb.AppendLine(" SYNS.CD_HANBAITEN = :CD_HANBAITEN ");
            // コマンドの設定
            DbCommand tbvCommand = this.Connection.CreateCommand();
            tbvCommand.Add(":CD_HANBAITEN", this.HanbaitenCd);
            tbvCommand.CommandText = sbb.ToString();
            DataTable dtt = new DataTable();
            this.Fill(dtt, tbvCommand);
            // LINQで結合（２回目）
            var result = smallResult.GroupJoin(
                dtt.AsEnumerable(),
                a => new
                {
                    CD_KAISYA = a.CD_KAISYA
                    , STALL_SYAIN_NEW = a.STALL_SYAIN_NEW
                },
                b => new
                {
                    CD_KAISYA = b.Field<string>("CD_KAISYA")
                    ,STALL_SYAIN_NEW = b.Field<string>("CD_SYAIN")
                },
                (a, gj) => new { a, gj }
            ).SelectMany(
                x => x.gj.DefaultIfEmpty(),
                (x, b) => new
                {
                    x.a.CD_YOYAKU
                    , x.a.CD_KAISYA
                    , x.a.CD_TENPO
                    , x.a.DT_YOYAKU
                    , x.a.CD_SMBYOYAKU
                    , x.a.DT_KOSIN
                    , x.a.STALL_SYAIN_NEW
                    , x.a.DT_KOSIN_SMB
                    , STALL_SYAINM_NEW = b.Field<string>("STALL_SYAINM_NEW")
                }
            );

            DataTable resultDt = new DataTable();
            resultDt = ToDataTable(result);
            var list = new List<ReservationCheckMekaDTO>();
            CommonUtil.SetDTOListValueFromDataTable<ReservationCheckMekaDTO>(list, resultDt);

            list.ForEach(a => a.NO_PRIO = 2);
            return list;
        }

        /// <summary>
        /// ストール予約DBの削除フラグより来店予定DBから削除対象を検出
        /// </summary>
        /// <param name="CD_Kaisya_Tenpo">会社コードと店舗コードの組み合わせ</param>
        /// <param name="DD_CurrentDate">処理当日</param>
        /// <param name="DD_LastupdateFrom">最新更新日自</param>
        /// <param name="DD_LastupdateTo">最新更新日至</param>
        /// <returns></returns>
        public List<ReservationDeleteCheckDTO> GetReservationDeletedTBSA001G(List<string> CD_Kaisya_Tenpo, string DD_CurrentDate, string DD_LastupdateFrom, string DD_LastupdateTo)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("SELECT");
            sb.AppendLine(" S.NO_YOYAKUID");
            sb.AppendLine(",S.CD_KAISYA");
            sb.AppendLine(",S.CD_TENPO");
            sb.AppendLine(",S.DT_KOSIN");

            sb.AppendLine(" FROM TBSA001G S ");
            sb.AppendLine(" WHERE S.CD_HANBAITEN = :CD_Hanbaiten ");
            sb.AppendLine(" AND (S.CD_KAISYA, S.CD_TENPO) IN (" + string.Join(",", CD_Kaisya_Tenpo) + ")");
            sb.AppendLine(" AND S.DT_KOSIN BETWEEN TO_DATE(:DD_LastupdateFrom,'YYYY/MM/DD HH24:MI:SS') AND TO_DATE(:DD_LastupdateTo,'YYYY/MM/DD HH24:MI:SS') ");
            sb.AppendLine(" AND S.MJ_SAKUJYO='1' ");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_Hanbaiten", this.HanbaitenCd);
            command.Add(":DD_LastupdateFrom", DD_LastupdateFrom);
            command.Add(":DD_LastupdateTo", DD_LastupdateTo);

            DataTable dt = new DataTable();
            this.Fill(dt, command);
            var list = new List<ReservationDeleteCheckDTO>();
            CommonUtil.SetDTOListValueFromDataTable<ReservationDeleteCheckDTO>(list, dt);

            return list;
        }

        /// <summary>
        /// バッチで作成した予約IDを取得する
        /// </summary>
        /// <param name="CD_Kaisya">会社コード</param>
        /// <param name="CD_Tenpo">店舗コード</param>
        /// <param name="CD_Smbyoyaku">SMB予約ID</param>
        /// <returns>予約ID</returns>
        public List<string> GetYoyakuId(string CD_Kaisya, string CD_Tenpo, string CD_Smbyoyaku)
        {
            List<string> yoyakuIdList = new List<string>();
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("SELECT CD_YOYAKU");
            sb.AppendLine("  FROM TVWL101T");
            sb.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("   AND CD_KAISYA = :CD_KAISYA");
            sb.AppendLine("   AND CD_TENPO = :CD_TENPO");
            sb.AppendLine("   AND CD_SMBYOYAKU = :CD_SMBYOYAKU");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", CD_Kaisya);
            command.Add(":CD_TENPO", CD_Tenpo);
            command.Add(":CD_SMBYOYAKU", CD_Smbyoyaku);

            var dt = new DataTable();
            this.Fill(dt, command);

            dt.Select().ToList().ForEach(row => yoyakuIdList.Add(row[0].ToString()));

            return yoyakuIdList;
        }

        /// <summary>
        /// バッチで作成した予約を取得する
        /// </summary>
        /// <param name="CD_Kaisya">会社コード</param>
        /// <param name="CD_Tenpo">店舗コード</param>
        /// <param name="CD_Smbyoyaku">SMB予約ID</param>
        /// <param name="DT_Yoyaku">予約年月日</param>
        /// <returns>予約情報</returns>
        public ReservationDTO GetYoyaku(string CD_Kaisya, string CD_Tenpo, string CD_Smbyoyaku, string DT_Yoyaku)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("SELECT *");
            sb.AppendLine("  FROM TVWL101T");
            sb.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("   AND CD_KAISYA = :CD_KAISYA");
            sb.AppendLine("   AND CD_TENPO = :CD_TENPO");
            sb.AppendLine("   AND CD_SMBYOYAKU = :CD_SMBYOYAKU");
            sb.AppendLine("   AND DT_YOYAKU = :DT_YOYAKU");
            sb.AppendLine("   AND KB_DELETE = :KB_DELETE");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", CD_Kaisya);
            command.Add(":CD_TENPO", CD_Tenpo);
            command.Add(":CD_SMBYOYAKU", CD_Smbyoyaku);
            command.Add(":DT_YOYAKU", DT_Yoyaku);
            command.Add(":KB_DELETE", L1Constant.TVWL101TConst.KB_DELETE.UnDelete);

            var dt = new DataTable();
            this.Fill(dt, command);
            if (dt.Rows.Count != 1)
            {
                return null;
            }

            ReservationDTO dto = new ReservationDTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);

            return dto;
        }

        /// <summary>
        /// サービス飛び込みの来店通知IDを取得します
        /// </summary>
        /// <param name="CD_Kaisya">会社コード</param>
        /// <param name="CD_Tenpo">店舗コード</param>
        /// <param name="CD_Cstmr">顧客ID</param>
        /// <param name="CD_Vcl">車両ID</param>
        /// <returns>来店通知ID</returns>
        public string GetWalkInServiceId(string CD_Kaisya, string CD_Tenpo, string CD_Cstmr, string CD_Vcl)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("SELECT CD_RTT");
            sb.AppendLine("  FROM TVWL225V");
            sb.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("   AND CD_KAISYA = :CD_KAISYA");
            sb.AppendLine("   AND CD_TENPO = :CD_TENPO");
            sb.AppendLine("   AND (DT_UKETSIKE >= :DT_TODAY");
            sb.AppendLine("   AND  DT_UKETSIKE < :DT_NEXTDAY)");
            sb.AppendLine("   AND CD_CSTMR = :CD_CSTMR");
            sb.AppendLine("   AND CD_VCL = :CD_VCL");
            sb.AppendLine("   AND CD_UMOKUTEKI_ALL LIKE '%' || :CD_UMOKUTEKI || '%'");
            sb.AppendLine("   AND DT_TAITEN IS NULL");

            DateTime toDay = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day);
            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", CD_Kaisya);
            command.Add(":CD_TENPO", CD_Tenpo);
            command.Add(":DT_TODAY", toDay);
            command.Add(":DT_NEXTDAY", toDay.AddDays(1));
            command.Add(":CD_CSTMR", CD_Cstmr);
            command.Add(":CD_VCL", CD_Vcl);
            command.Add(":CD_UMOKUTEKI", L2Constant.TVWL221MConst.CD_MOKUTEKI.WalkInService);

            var dt = new DataTable();
            this.Fill(dt, command);
            if (dt.Rows.Count != 1)
            {
                return null;
            }

            return dt.Rows[0].Field<object>(0).ToString();
        }

        /// <summary>
        /// 日付と時刻の文字列からDateTimeへ変換する
        /// </summary>
        /// <param name="dd"></param>
        /// <param name="tm"></param>
        /// <returns></returns>
        private DateTime ToDateTime(string dd, string tm)
        {
            DateTime result = DateTime.MinValue;
            if (string.IsNullOrEmpty(dd) || dd.Length != 8)
            {
                return DateTime.MinValue;
            }

            if (string.IsNullOrEmpty(tm))
            {
                string strdd = string.Format("{0}/{1}/{2}", dd.Substring(0, 4), dd.Substring(4, 2), dd.Substring(6, 2));
                result = DateTime.Parse(strdd);
            }
            else if (tm.Length == 4)
            {
                var strdd = string.Format("{0}/{1}/{2} {3}:{4}:00", dd.Substring(0, 4), dd.Substring(4, 2), dd.Substring(6, 2), tm.Substring(0, 2), tm.Substring(2, 2));
                result = DateTime.Parse(strdd);
            }
            return result;
        }

        /// <summary>
        /// ナンバーからおもてなし_顧客基本とおもてなし_車両基本を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">登録NO陸支名称</param>
        /// <param name="noSyasyuKb">登録NO車種区分</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <returns>車両情報</returns>
        public DataTable GetCarAndCostomerInfoForOmotenashi(string kaisyaCd, string tenpoCd, string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine("SELECT");
            sql.AppendLine("  T1.*");
            sql.AppendLine("  , T2.*");
            sql.AppendLine("FROM");
            sql.AppendLine("  TVWL011T T1");
            sql.AppendLine("  INNER JOIN TVWL010T T2");
            sql.AppendLine("    ON T1.CD_HANBAITEN = T2.CD_HANBAITEN");
            sql.AppendLine("   AND T1.CD_CSTMR = T2.CD_CSTMR");
            sql.AppendLine("WHERE");
            sql.AppendLine("  T1.CD_HANBAITEN = :CD_HANBAITEN");
            sql.AppendLine("  AND T1.CD_KAISYA = :CD_KAISYA");
            sql.AppendLine("  AND T2.CD_KAISYA = :CD_KAISYA");
            sql.AppendLine("  AND T1.KJ_RIKUSIM= :KJ_RIKUSIM");
            sql.AppendLine("  AND T1.KB_NOSYASYU= :KB_NOSYASYU");
            sql.AppendLine("  AND T1.CD_NOGYOTAID= :CD_NOGYOTAID");
            sql.AppendLine("  AND T1.NO_NOSEIRI= :NO_NOSEIRI");
            sql.AppendLine("  AND T2.KB_ITIGEN = '1'"); // 一見客データのみ対象
            sql.AppendLine("ORDER BY T1.DT_SAKUSEI DESC");

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", kaisyaCd);
            //command.Add(":CD_TENPO", tenpoCd);
            string keyRikusimKj = (rikusimKj ?? string.Empty).Trim();
            keyRikusimKj = ChangeValue(keyRikusimKj, 8);
            command.Add(":KJ_RIKUSIM", keyRikusimKj);
            string keyNoSyasyuKb = (noSyasyuKb ?? string.Empty).Trim().PadRight(3);
            command.Add(":KB_NOSYASYU", keyNoSyasyuKb);
            string cdNogyotaid = (noGyotaiCd ?? string.Empty).Trim();
            cdNogyotaid = ChangeValue(cdNogyotaid, 3);
            command.Add(":CD_NOGYOTAID", cdNogyotaid);
            string keyNoSeiriNo = (noSeiriNo ?? string.Empty).Trim().PadLeft(4, '0');
            command.Add(":NO_NOSEIRI", keyNoSeiriNo);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }

        /// <summary>
        /// SMBの単位(ストール表示区分)を取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>SMBの単位(0:ストール単位 1:エンジニア単位)</returns>
        public string GetSmbUnit(string cdKaisya, string cdTenpo)
        {
            string result = string.Empty;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine("SELECT ");
                sql.AppendLine("	M016.NO_STALLHYJ ");
                sql.AppendLine("FROM ");
                sql.AppendLine("	TBSA016M M016 ");
                sql.AppendLine("WHERE ");
                sql.AppendLine("	M016.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("	AND M016.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("	AND M016.CD_TENPO = :CD_TENPO ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo.PadRight(3, ' '));

                // 実行
                DataTable dt = new DataTable();
                this.Fill(dt, command);

                if (dt.Rows.Count > 0)
                {
                    result = dt.Rows[0]["NO_STALLHYJ"].ToString();
                }
            }

            return result;
        }

        /// <summary>
        /// 顧客関連性情報の取得(本人以外)
        /// </summary>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <returns>顧客関連性情報</returns>
        public DataTable IsHasTVWL013T(decimal cdVcl, decimal cdCstmr)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine(" SELECT * ");
            sql.AppendLine("   FROM TVWL013T T1 ");
            sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
            sql.AppendLine("    AND T1.CD_VCL = :CD_VCL ");
            sql.AppendLine("    AND T1.CD_CSTMR = :CD_CSTMR ");
            sql.AppendLine("    AND T1.KB_ZOKUGARA <> :KB_ZOKUGARA ");

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_VCL", cdVcl);
            command.Add(":CD_CSTMR", cdCstmr);
            command.Add(":KB_ZOKUGARA", L2Constant.TVWL227TConst.KB_ZOKUGARA.Principal);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }

        /// <summary>
        /// 顧客関連性の新規・更新処理
        /// </summary>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdKanrenCstmr">関連顧客ID</param>
        /// <returns>処理結果件数</returns>
        public int MergeTVWL013T(decimal cdVcl, decimal cdCstmr, decimal cdKanrenCstmr)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" MERGE INTO TVWL013T T1 ");
                sql.AppendLine(" USING ( ");
                sql.AppendLine("       SELECT :CD_HANBAITEN AS CD_HANBAITEN ");
                sql.AppendLine("            , :CD_VCL AS CD_VCL ");
                sql.AppendLine("            , :CD_CSTMR AS CD_CSTMR ");
                sql.AppendLine("            , :KB_ZOKUGARA AS KB_ZOKUGARA ");
                sql.AppendLine("         FROM DUAL  ");
                sql.AppendLine("       ) T2 ");
                sql.AppendLine("    ON ( ");
                sql.AppendLine("             T1.CD_HANBAITEN = T2.CD_HANBAITEN ");
                sql.AppendLine("         AND T1.CD_VCL = T2.CD_VCL ");
                sql.AppendLine("         AND T1.CD_CSTMR = T2.CD_CSTMR ");
                sql.AppendLine("         AND T1.KB_ZOKUGARA = T2.KB_ZOKUGARA ");
                sql.AppendLine("       ) ");
                sql.AppendLine("  WHEN MATCHED THEN ");
                sql.AppendLine("       UPDATE  ");
                sql.AppendLine("         SET T1.DT_KOSIN = SYSDATE ");
                sql.AppendLine("           , T1.CD_KSNSYA = :CD_KSNSYA ");
                sql.AppendLine("           , T1.CD_KSNKINO = :CD_KSNKINO ");
                sql.AppendLine("  WHEN NOT MATCHED THEN ");
                sql.AppendLine("       INSERT ( ");
                sql.AppendLine("            CD_HANBAITEN ");
                sql.AppendLine("          , CD_VCL ");
                sql.AppendLine("          , CD_CSTMR ");
                sql.AppendLine("          , CD_KANRENCSTMR ");
                sql.AppendLine("          , KB_ZOKUGARA ");
                sql.AppendLine("          , DT_SAKUSEI ");
                sql.AppendLine("          , DT_KOSIN ");
                sql.AppendLine("          , CD_SKSISYA ");
                sql.AppendLine("          , CD_KSNSYA ");
                sql.AppendLine("          , CD_SKSIKINO ");
                sql.AppendLine("          , CD_KSNKINO ");
                sql.AppendLine("       ) ");
                sql.AppendLine("       VALUES( ");
                sql.AppendLine("            :CD_HANBAITEN ");
                sql.AppendLine("          , :CD_VCL ");
                sql.AppendLine("          , :CD_CSTMR ");
                sql.AppendLine("          , :CD_KANRENCSTMR ");
                sql.AppendLine("          , :KB_ZOKUGARA ");
                sql.AppendLine("          , SYSDATE ");
                sql.AppendLine("          , SYSDATE ");
                sql.AppendLine("          , :CD_SKSISYA ");
                sql.AppendLine("          , :CD_KSNSYA ");
                sql.AppendLine("          , :CD_SKSIKINO ");
                sql.AppendLine("          , :CD_KSNKINO ");
                sql.AppendLine("       ) ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_VCL", cdVcl);
                command.Add(":CD_CSTMR", cdCstmr);
                command.Add(":CD_KANRENCSTMR", cdKanrenCstmr);
                command.Add(":KB_ZOKUGARA", L0Constant.TVWL013TConst.KB_ZOKUGARA.Principal);
                command.Add(":CD_SKSISYA", this.UserId);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_SKSIKINO", this.ProgramId);
                command.Add(":CD_KSNKINO", this.ProgramId);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// SMB予約IDを取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdCstmObjId">カスタムオブジェクトID</param>
        /// <returns>SMB予約ID</returns>
        public string GetCdSmbyoyaku(string cdKaisya, string cdTenpo, string cdCstmObjId)
        {
            string cdSmbyoyaku = string.Empty;
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine(" SELECT T1.CD_SMBYOYAKU ");
            sql.AppendLine("   FROM TVWL115T T1 ");
            sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
            sql.AppendLine("    AND T1.CD_KAISYA = :CD_KAISYA ");
            sql.AppendLine("    AND T1.CD_TENPO = :CD_TENPO ");
            sql.AppendLine("    AND T1.CD_CSTMOBJID = :CD_CSTMOBJID ");

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya.PadRight(2));
            command.Add(":CD_TENPO", cdTenpo.PadRight(3));
            command.Add(":CD_CSTMOBJID", cdCstmObjId);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);
            if (dt.Rows.Count > 0)
            {
                // 既に登録済
                cdSmbyoyaku = dt.Rows[0]["CD_SMBYOYAKU"].ToString();
            }
            else
            {
                // 新規登録
                sql = new StringBuilder();
                sql.AppendLine(" INSERT INTO TVWL115T ");
                sql.AppendLine("   ( ");
                sql.AppendLine("     CD_HANBAITEN, ");
                sql.AppendLine("     CD_KAISYA, ");
                sql.AppendLine("     CD_TENPO, ");
                sql.AppendLine("     CD_SMBYOYAKU, ");
                sql.AppendLine("     CD_CSTMOBJID, ");
                sql.AppendLine("     DT_SAKUSEI, ");
                sql.AppendLine("     DT_KOSIN, ");
                sql.AppendLine("     CD_SKSISYA, ");
                sql.AppendLine("     CD_KSNSYA, ");
                sql.AppendLine("     CD_SKSIKINO, ");
                sql.AppendLine("     CD_KSNKINO ");
                sql.AppendLine("   ) ");
                sql.AppendLine(" VALUES ");
                sql.AppendLine("   ( ");
                sql.AppendLine("     :CD_HANBAITEN, ");
                sql.AppendLine("     :CD_KAISYA, ");
                sql.AppendLine("     :CD_TENPO, ");
                sql.AppendLine("     LPAD(TVWL115S.NEXTVAL, 10, 0), ");
                sql.AppendLine("     :CD_CSTMOBJID, ");
                sql.AppendLine("     SYSDATE, ");
                sql.AppendLine("     SYSDATE, ");
                sql.AppendLine("     :CD_SKSISYA, ");
                sql.AppendLine("     :CD_KSNSYA, ");
                sql.AppendLine("     :CD_SKSIKINO, ");
                sql.AppendLine("     :CD_KSNKINO ");
                sql.AppendLine("   ) ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);
                command.Add(":CD_CSTMOBJID", cdCstmObjId);
                command.Add(":CD_SKSISYA", this.UserId);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_SKSIKINO", this.ProgramId);
                command.Add(":CD_KSNKINO", this.ProgramId);

                int result = this.ExecuteNonQuery(command);
                if (result > 0)
                {
                    // SMB予約ID取得のために再起呼び出し
                    return GetCdSmbyoyaku(cdKaisya, cdTenpo, cdCstmObjId);
                }

            }
            return cdSmbyoyaku;
        }

        /// <summary>
        /// 除外ストールマスタから取込対象外ストールNo取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>取込対象外ストールNoリスト</returns>
        public List<int> GetOutStallNoList(string cdKaisya, string cdTenpo)
        {
            List<int> list = new List<int>();
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine(" SELECT T1.NO_STALL ");
            sql.AppendLine("   FROM TVWL116M T1 ");
            sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
            sql.AppendLine("    AND T1.CD_KAISYA = :CD_KAISYA ");
            sql.AppendLine("    AND T1.CD_TENPO = :CD_TENPO ");

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya.PadRight(2));
            command.Add(":CD_TENPO", cdTenpo.PadRight(3));

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            foreach (DataRow item in dt.Rows)
            {
                list.Add(int.Parse(item["NO_STALL"].ToString()));
            }

            return list;
        }
        private string getDate()
        {
            DateTime currentDate = DateTime.Now;
            DateTime nextMonthDate = currentDate.AddMonths(1);
            DateTime resultDate = new DateTime(nextMonthDate.Year, nextMonthDate.Month, nextMonthDate.Day, 0, 0, 0);
            string resultDateString = resultDate.ToString("yyyy-MM-dd");
            return resultDateString;
        }        /// <summary>
        /// SYSDATE取得
        /// </summary>
        public DateTime GetSysDate()
        {
            DateTime result = DateTime.MaxValue;

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("SELECT");
            sb.AppendLine("    SYSDATE");
            sb.AppendLine("FROM");
            sb.AppendLine("    DUAL");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();

            DataTable dt = new DataTable();
            this.Fill(dt, command);

            if (dt.Rows.Count > 0)
            {
                result = DateTime.Parse(dt.Rows[0]["SYSDATE"].ToString());
            }

            return result;
        }
        /// <summary>
        /// 削除された予約IDを取得
        /// </summary>
        /// <param name="cdKaisyaTenpo">バッチ実行対象会社、店舗</param>
        /// <param name="dtKosin">バッチ実行開始時間(DBシステム日時)</param>
        /// <returns></returns>
        public List<ReservationDeleteCheckDTO> GetDeletedYoyakuId(List<string> cdKaisyaTenpo, DateTime dtKosin)
        {            
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine("SELECT CD_KAISYA, CD_TENPO, CD_YOYAKU NO_YOYAKUID");
            sql.AppendLine("  FROM TVWL101T");
            sql.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN");
            sql.AppendLine("   AND (CD_KAISYA, CD_TENPO) IN (" + string.Join(",", cdKaisyaTenpo) + ")");
            sql.AppendLine("   AND DT_KOSIN >= :DT_KOSIN");
            sql.AppendLine("   AND KB_DELETE = :KB_DELETE");

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":DT_KOSIN", dtKosin);
            command.Add(":KB_DELETE", L1Constant.TVWL101TConst.KB_DELETE.Delete);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);
            List<ReservationDeleteCheckDTO> list = new List<ReservationDeleteCheckDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);

            return list;
           }
        private string ChangeValue(string parameter, int length)
        {
            while (System.Text.Encoding.GetEncoding("Shift_JIS").GetByteCount(parameter) < length)
            {
                parameter += " ";
            }
            if (System.Text.Encoding.GetEncoding("Shift_JIS").GetByteCount(parameter) > length)
            {
                while (System.Text.Encoding.GetEncoding("Shift_JIS").GetByteCount(parameter) > length)
                {
                    parameter = parameter.Substring(0, parameter.Length - 1);
                }
            }
            return parameter;
        }

        /// <summary>
        /// IEnumerableをデータテーブルに変換
        /// </summary>
        /// <param name="data">IEnumerable</param>
        /// <returns>データテーブル</returns>
        private DataTable ToDataTable(IEnumerable data)
        {
            DataTable table = new DataTable();

            if (data == null)
                return table;

            bool columnsCreated = false;

            foreach (var item in data)
            {
                if (!columnsCreated)
                {
                    // 最初の要素から列を作成
                    PropertyInfo[] properties = item.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
                    foreach (var prop in properties)
                    {
                        Type columnType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
                        table.Columns.Add(prop.Name, columnType);
                    }
                    columnsCreated = true;
                }

                // 行を追加
                var values = new object[table.Columns.Count];
                for (int i = 0; i < table.Columns.Count; i++)
                {
                    values[i] = item.GetType().GetProperty(table.Columns[i].ColumnName).GetValue(item) ?? DBNull.Value;
                }
                table.Rows.Add(values);
            }

            return table;
        }

        /// <summary>
        /// ふりわけくんAPIの実行
        /// </summary>
        /// <param name="sqlText">SQLテキスト</param>
        /// <returns>データテーブル</returns>
        private async Task<DataTable> GetFuriwakeData(string sqlText)
        {
            // サービス処理を呼び出し
            IC9L09914Service furiwakeService = new IC9L09914Service(new AppSettingsProvider(), new HttpClient());
            // リクエスト内容を作成
            IC9L09914RequestModel furiwakeRequest = new IC9L09914RequestModel
            {
                Sql = sqlText,
                CdHanbaiten = this.HanbaitenCd
            };
            // レスポンス用の値を作成
            IC9L09914ResponseModel furiwakeResponse = await furiwakeService.ExecuteAsync(furiwakeRequest);
            // 失敗時はエラーを出力
            if (!(furiwakeResponse.StatusCode == FURIWAKE_RESPONSE_SUCCESS))
            {
                throw new Exception("ふりわけくんデータ取得API失敗");
            }
            // 配列の準備
            DataTable list = JsonConvert.DeserializeObject<DataTable>(furiwakeResponse.Data);
            // テーブルを返却
            return list;
        }

        #region 腹持ち更新（ふりわけくんAPI経由）※次期i-CROP-J予約に紐づく情報に限定（BC9L10109向け）
        //
        // BC9L10104(SmbReservationImportService)と同じ考え方で、ふりわけくんAPIを経由して
        // ai側DBから該当データを取得し、おもてなし腹持ちテーブルへMERGEする。
        // SMB向け実装と異なり、次期i-CROP-J予約は当バッチが今回SFDCから取得した予約リストに
        // 紐づく顧客・車両の範囲に限定して取得する（日付範囲による全件洗い替えは行わない）。
        // 影響範囲を局所化するため、本処理はDB層（本クラス）に自己完結で実装し、
        // BC9L10104側のSmbReservationImportServiceには一切手を加えない。

        /// <summary>腹持ちテーブル別 PRIMARY KEY 列名リスト（CD_HANBAITENを含む）</summary>
        private static readonly Dictionary<string, string[]> HaramochiTablePKs =
            new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
        {
            { "TBAZ000M", new[] { "CD_HANBAITEN", "CD_KAISYA", "CD_OKYAKU" } },
            { "TBAZ001M", new[] { "CD_HANBAITEN", "CD_KAISYA", "CD_OKYAKU" } },
            { "TBAZ006M", new[] { "CD_HANBAITEN", "CD_KAISYA", "CD_OKYAKU", "KB_TANTOBUN" } },
            { "TBAZ015M", new[] { "CD_HANBAITEN", "CD_KAISYA", "CD_OKYAKU" } },
            { "TBAZ016M", new[] { "CD_HANBAITEN", "CD_KAISYA", "CD_OKYAKU", "NO_TABLE" } },
            { "TBAZ017M", new[] { "CD_HANBAITEN", "CD_KAISYA", "CD_OKYAKU", "CD_NORIKUSI", "KB_NOSYASYU", "CD_NOGYOTAI", "NO_NOSEIRI" } },
            { "TBAZ018M", new[] { "CD_HANBAITEN", "CD_KAISYA", "CD_OKYAKU", "CD_NORIKUSI", "KB_NOSYASYU", "CD_NOGYOTAI", "NO_NOSEIRI" } },
            { "TBAZ020M", new[] { "CD_HANBAITEN", "CD_KAISYA", "CD_OKYAKU", "CD_NORIKUSI", "KB_NOSYASYU", "CD_NOGYOTAI", "NO_NOSEIRI" } },
            { "TBAZ086M", new[] { "CD_HANBAITEN", "CD_KAISYA", "CD_OKYAKU", "CD_NORIKUSI", "KB_NOSYASYU", "CD_NOGYOTAI", "NO_NOSEIRI", "NO_CYUMON" } },
            { "TBFJ001G", new[] { "CD_HANBAITEN", "CD_KAISYA", "NO_SEIRI", "MJ_FRAMEKAT", "NO_FRAME" } },
            { "TBFJ002G", new[] { "CD_HANBAITEN", "CD_KAISYA", "NO_SEIRI" } },
            { "TBFY205M", new[] { "CD_HANBAITEN", "CD_KAISYA", "NO_SEIRI", "KB_SIHARAI", "MJ_FRAMEKAT" } },
            { "TBTEC00G", new[] { "CD_HANBAITEN", "CD_KAISYA", "CD_OKYAKU", "CD_ZYUYOMEM" } },
            { "TBTEC04G", new[] { "CD_HANBAITEN", "CD_KAISYA", "CD_OKYAKU" } },
            { "TBTEC05G", new[] { "CD_HANBAITEN", "CD_KAISYA", "CD_OKYAKU", "CD_NORIKUSI", "KB_NOSYASYU", "CD_NOGYOTAI", "NO_NOSEIRI" } },
            { "TBTEC08G", new[] { "CD_HANBAITEN", "CD_KAISYA", "CD_OKYAKU" } },
            { "TBTEC10G", new[] { "CD_HANBAITEN", "CD_KAISYA", "CD_OKYAKU", "NO_TABLE" } },
            { "TBTEC12G", new[] { "CD_HANBAITEN", "CD_KAISYA", "CD_OKYAKU", "CD_NORIKUSI", "KB_NOSYASYU", "CD_NOGYOTAI", "NO_NOSEIRI" } },
            { "TBTEC13G", new[] { "CD_HANBAITEN", "CD_KAISYA", "CD_OKYAKU" } },
            { "TBTLC41G", new[] { "CD_HANBAITEN", "CD_KAISYA", "CD_NORIKUSI", "KB_NOSYASYU", "CD_NOGYOTAI", "NO_NOSEIRI", "CD_ZYUYOMEM" } },
        };

        /// <summary>腹持ちテーブル別 DATE/TIMESTAMP型列名セット（TM_JIKKOU/TM_TORIKOMIは含まない）</summary>
        private static readonly Dictionary<string, HashSet<string>> HaramochiTableDateCols =
            new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase)
        {
            { "TBAZ000M", new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DD_MASENCYO", "DT_JOHOSAKU", "DT_KOSIN" } },
            { "TBAZ001M", new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DD_KYASAISI", "DT_KOSIN" } },
            { "TBAZ006M", new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DT_KOSIN" } },
            { "TBAZ015M", new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DT_KOSIN" } },
            { "TBAZ016M", new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DT_KOSIN" } },
            { "TBAZ017M", new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DD_SYODOTOR", "DD_SYKNMANR", "DD_MASENCYO", "DT_JOHOSAKU", "DT_KOSIN" } },
            { "TBAZ018M", new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DD_CYUTOROK", "DD_SYASAISI", "DT_KOSIN", "DD_SAISINNK", "DD_NOUSYA" } },
            { "TBAZ020M", new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DT_KOSIN" } },
            { "TBAZ086M", new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DT_KOSIN" } },
            { "TBFJ001G", new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DD_JISIDATE", "DD_SYSKOSIN" } },
            { "TBFJ002G", new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DD_RECALLST", "DD_RECALLDT", "DD_WARNINGS", "DD_SYSKOSIN" } },
            { "TBFY205M", new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DD_TEKKIKST", "DD_TEKKIKED", "DD_TEKKIKS2", "DD_TEKKIKE2", "DD_TEKKIKS3", "DD_TEKKIKE3", "DD_WARNINGS", "DD_PRINTSTR", "DD_SAISINUP" } },
            { "TBTEC00G", new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DT_SAKUSEI", "DT_KOSIN" } },
            { "TBTEC04G", new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DT_SAKUSEI", "DT_KOSIN" } },
            { "TBTEC05G", new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DD_CHUKOTRK", "DT_SAKUSEI", "DT_KOSIN" } },
            { "TBTEC08G", new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DT_SAKUSEI", "DT_KOSIN" } },
            { "TBTEC10G", new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DT_SAKUSEI", "DT_KOSIN" } },
            { "TBTEC12G", new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DT_SAKUSEI", "DT_KOSIN" } },
            { "TBTEC13G", new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DT_SAKUSEI", "DT_KOSIN" } },
            { "TBTLC41G", new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DT_SAKUSEI", "DT_KOSIN" } },
        };

        /// <summary>
        /// 次期i-CROP-J予約に紐づく情報に限定して、ふりわけくんAPI経由で腹持ちテーブルを更新する。
        /// GetJikiICJReservationBatch内、GetCustomerAndCarInfoの直前で呼び出される。
        /// </summary>
        /// <param name="reservations">今回SFDCから取得した次期i-CROP-J予約リスト</param>
        private void UpdateHaramochiFromFuriwake(List<GetReservationBatchDTO> reservations)
        {
            if (reservations == null || !reservations.Any())
            {
                return;
            }

            // 顧客キー一覧（会社コード, お客様コード）
            var customerKeys = reservations
                .Where(d => !string.IsNullOrEmpty(d.CdKaisya) && !string.IsNullOrEmpty(d.CDOKYAKU))
                .Select(d => new { d.CdKaisya, d.CDOKYAKU })
                .Distinct()
                .ToList();

            // 車両キー一覧（会社コード, お客様コード, 車両登録番号, 乗車種区分, 乗業態コード, 乗整理番号）
            var vehicleKeysWithOkyaku = reservations
                .Where(d => !string.IsNullOrEmpty(d.CdKaisya) && !string.IsNullOrEmpty(d.CDOKYAKU) && !string.IsNullOrEmpty(d.CDNORIKUSI))
                .Select(d => new { d.CdKaisya, d.CDOKYAKU, d.CDNORIKUSI, d.KBNOSYASYU, d.CDNOGYOTAI, d.NONOSEIRI })
                .Distinct()
                .ToList();

            // 車両キー一覧（会社コード, 車両登録番号, 乗車種区分, 乗業態コード, 乗整理番号）※TBTLC41G用（お客様コード列を持たない）
            var vehicleKeysNoOkyaku = reservations
                .Where(d => !string.IsNullOrEmpty(d.CdKaisya) && !string.IsNullOrEmpty(d.CDNORIKUSI))
                .Select(d => new { d.CdKaisya, d.CDNORIKUSI, d.KBNOSYASYU, d.CDNOGYOTAI, d.NONOSEIRI })
                .Distinct()
                .ToList();

            if (!customerKeys.Any())
            {
                // 顧客コードが取得できた予約が1件も無い場合は腹持ち更新の対象が無い
                return;
            }

            // 空リストの場合は絶対にマッチしないダミー条件を使い、IN句の構文エラーを避ける
            string customerSearchCondition = customerKeys.Any()
                ? string.Join(",", customerKeys.Select(k => string.Format("('{0}','{1}')", k.CdKaisya, k.CDOKYAKU)))
                : "('__NONE__','__NONE__')";

            string vehicleSearchConditionWithOkyaku = vehicleKeysWithOkyaku.Any()
                ? string.Join(",", vehicleKeysWithOkyaku.Select(k => string.Format("('{0}','{1}','{2}','{3}','{4}','{5}')",
                    k.CdKaisya, k.CDOKYAKU, k.CDNORIKUSI, k.KBNOSYASYU, k.CDNOGYOTAI, k.NONOSEIRI)))
                : "('__NONE__','__NONE__','__NONE__','__NONE__','__NONE__','__NONE__')";

            string vehicleSearchConditionNoOkyaku = vehicleKeysNoOkyaku.Any()
                ? string.Join(",", vehicleKeysNoOkyaku.Select(k => string.Format("('{0}','{1}','{2}','{3}','{4}')",
                    k.CdKaisya, k.CDNORIKUSI, k.KBNOSYASYU, k.CDNOGYOTAI, k.NONOSEIRI)))
                : "('__NONE__','__NONE__','__NONE__','__NONE__','__NONE__')";

            // SQL①：顧客＋車両のメイン（1予約につき1行ベース）
            ExecuteHaramochiSql1(customerSearchCondition, vehicleSearchConditionWithOkyaku);

            // SQL②：TBAZ006M（担当者）
            ExecuteHaramochiSql2(customerSearchCondition);

            // SQL③：TBAZ016M（家族情報）
            ExecuteHaramochiSql3(customerSearchCondition);

            // SQL④：TBTEC10G（家族情報）
            ExecuteHaramochiSql4(customerSearchCondition);

            // SQL⑤：TBTEC00G（顧客重要メモ）
            ExecuteHaramochiSql5(customerSearchCondition);

            // SQL⑥：TBTLC41G（車両重要メモ）
            ExecuteHaramochiSql6(vehicleSearchConditionNoOkyaku);

            // SQL⑦：TBAZ086M（ＣＰＯ情報ＤＢ）
            ExecuteHaramochiSql7(vehicleSearchConditionWithOkyaku);

            // SQL⑧：TBFY205M（定期点検）
            ExecuteHaramochiSql8(vehicleSearchConditionWithOkyaku);
        }

        // =====================================================================
        //  SQL①：顧客＋車両のメイン
        // =====================================================================

        private void ExecuteHaramochiSql1(string customerSearchCondition, string vehicleSearchCondition)
        {
            string sql = BuildHaramochiSql1(customerSearchCondition, vehicleSearchCondition);
            DataTable dt = GetFuriwakeData(sql).GetAwaiter().GetResult();
            string hanbaitenCd = this.HanbaitenCd;

            foreach (DataRow row in dt.Rows)
            {
                var dict = HaramochiRowToDict(row);
                MergeHaramochiExtracted(dict, "TBAZ000M", "TBAZ000M", hanbaitenCd);
                MergeHaramochiExtracted(dict, "TBAZ001M", "TBAZ001M", hanbaitenCd);
                MergeHaramochiExtracted(dict, "TBAZ015M", "TBAZ015M", hanbaitenCd);
                MergeHaramochiExtracted(dict, "TBAZ017M", "TBAZ017M", hanbaitenCd);
                MergeHaramochiExtracted(dict, "TBAZ018M", "TBAZ018M", hanbaitenCd);
                MergeHaramochiExtracted(dict, "TBAZ020M", "TBAZ020M", hanbaitenCd);
                MergeHaramochiExtracted(dict, "TBTEC04G", "TBTEC04G", hanbaitenCd);
                MergeHaramochiExtracted(dict, "TBTEC08G", "TBTEC08G", hanbaitenCd);
                MergeHaramochiExtracted(dict, "TBTEC13G", "TBTEC13G", hanbaitenCd);
                MergeHaramochiExtracted(dict, "TBTEC05G", "TBTEC05G", hanbaitenCd);
                MergeHaramochiExtracted(dict, "TBTEC12G", "TBTEC12G", hanbaitenCd);
                // TBFJ001G/TBFJ002G はAZ17経由・TC05経由の2ルートから同一テーブルへMERGEする
                MergeHaramochiExtracted(dict, "TBFJ001G", "FJ1_AZ", hanbaitenCd);
                MergeHaramochiExtracted(dict, "TBFJ002G", "FJ2_AZ", hanbaitenCd);
                MergeHaramochiExtracted(dict, "TBFJ001G", "FJ1_TC", hanbaitenCd);
                MergeHaramochiExtracted(dict, "TBFJ002G", "FJ2_TC", hanbaitenCd);
            }
        }

        /// <summary>
        /// SQL①クエリを構築する。
        /// WITH句（CUST）でTBAZ000M（ai客）とTBTEC04G（J客）の顧客キーをUNION（重複排除）で統合し、
        /// CUSTを起点に全テーブルをLEFT JOINする。片方にしか存在しない顧客はもう一方の系列が全列NULLとなり、
        /// MERGE時にPK NULLスキップ（MergeHaramochiTable）で更新対象外となる。
        /// TBAZ086M・TBFY205M は1車両に対して複数行存在するため、行複製を避けるためSQL⑦・SQL⑧で別途取得する。
        /// AZ17/TC05への結合は、CUSTとの顧客キー相関＋今回の予約に紐づく車両キーのIN句に限定する。
        /// MJ_FRAMEKAT/NO_FRAME は TBAZ017M/TBTEC05G(CHAR11/CHAR9)とTBFJ001G(CHAR6/CHAR7)で桁数が異なるためSUBSTRで調整する。
        /// </summary>
        private string BuildHaramochiSql1(string customerSearchCondition, string vehicleSearchCondition)
        {
            string template = @"WITH CUST AS (
    -- ai客（TBAZ000M）とJ客（TBTEC04G）の顧客キーを統合（UNIONにより重複排除）
    SELECT CD_KAISYA, CD_OKYAKU
    FROM TBAZ000M
    WHERE (CD_KAISYA, CD_OKYAKU) IN (<customerSearchCondition>)
    UNION
    SELECT CD_KAISYA, CD_OKYAKU
    FROM TBTEC04G
    WHERE (CD_KAISYA, CD_OKYAKU) IN (<customerSearchCondition>)
)
SELECT
    -- ■ TBAZ000M（AZ0）全列
      AZ0.CD_KAISYA AS TBAZ000M_CD_KAISYA
    , AZ0.CD_OKYAKU AS TBAZ000M_CD_OKYAKU
    , AZ0.CD_SETAI AS TBAZ000M_CD_SETAI
    , AZ0.KN_ASYUKUME AS TBAZ000M_KN_ASYUKUME
    , AZ0.NO_KEYTEL2 AS TBAZ000M_NO_KEYTEL2
    , AZ0.NO_KEYTEL1 AS TBAZ000M_NO_KEYTEL1
    , AZ0.KN_OKYAKUSE AS TBAZ000M_KN_OKYAKUSE
    , AZ0.KN_OKYAKUME AS TBAZ000M_KN_OKYAKUME
    , AZ0.KJ_OKYAKUM1 AS TBAZ000M_KJ_OKYAKUM1
    , AZ0.KJ_OKYAKUM2 AS TBAZ000M_KJ_OKYAKUM2
    , AZ0.MJ_TANSYUKU AS TBAZ000M_MJ_TANSYUKU
    , AZ0.CD_JTODOFUK AS TBAZ000M_CD_JTODOFUK
    , AZ0.CD_JSIKUGUN AS TBAZ000M_CD_JSIKUGUN
    , AZ0.CD_JTYOUSNA AS TBAZ000M_CD_JTYOUSNA
    , AZ0.CD_JKOAZA AS TBAZ000M_CD_JKOAZA
    , AZ0.CD_JEDABAN AS TBAZ000M_CD_JEDABAN
    , AZ0.NO_POST AS TBAZ000M_NO_POST
    , AZ0.KJ_JUSYOKJ1 AS TBAZ000M_KJ_JUSYOKJ1
    , AZ0.KJ_JUSYOKJ2 AS TBAZ000M_KJ_JUSYOKJ2
    , AZ0.KJ_JUSYOKJ3 AS TBAZ000M_KJ_JUSYOKJ3
    , AZ0.NO_TEL AS TBAZ000M_NO_TEL
    , AZ0.CD_NAYOSESA AS TBAZ000M_CD_NAYOSESA
    , AZ0.DD_MASENCYO AS TBAZ000M_DD_MASENCYO
    , AZ0.KB_KYAMASYO AS TBAZ000M_KB_KYAMASYO
    , AZ0.KB_KYAMRIYU AS TBAZ000M_KB_KYAMRIYU
    , AZ0.KB_KYASOBET AS TBAZ000M_KB_KYASOBET
    , AZ0.MJ_KYAKMEMF AS TBAZ000M_MJ_KYAKMEMF
    , AZ0.MJ_KYAKMEM2 AS TBAZ000M_MJ_KYAKMEM2
    , AZ0.KB_KYAMLIST AS TBAZ000M_KB_KYAMLIST
    , AZ0.DT_JOHOSAKU AS TBAZ000M_DT_JOHOSAKU
    , AZ0.CD_JOHOSAKU AS TBAZ000M_CD_JOHOSAKU
    , AZ0.CD_KOSINKAI AS TBAZ000M_CD_KOSINKAI
    , AZ0.CD_KOSINSYA AS TBAZ000M_CD_KOSINSYA
    , AZ0.DT_KOSIN AS TBAZ000M_DT_KOSIN

    -- ■ TBAZ001M（AZ1）全列
    , AZ1.CD_KAISYA AS TBAZ001M_CD_KAISYA
    , AZ1.CD_OKYAKU AS TBAZ001M_CD_OKYAKU
    , AZ1.KB_SEIBETU AS TBAZ001M_KB_SEIBETU
    , AZ1.NO_HOYUDAIS AS TBAZ001M_NO_HOYUDAIS
    , AZ1.CD_GYOUSYU AS TBAZ001M_CD_GYOUSYU
    , AZ1.CD_OGUTIGRP AS TBAZ001M_CD_OGUTIGRP
    , AZ1.CD_OGUTIKAI AS TBAZ001M_CD_OGUTIKAI
    , AZ1.CD_OGUTITEN AS TBAZ001M_CD_OGUTITEN
    , AZ1.NO_KEITAI AS TBAZ001M_NO_KEITAI
    , AZ1.NO_FAX AS TBAZ001M_NO_FAX
    , AZ1.MJ_EMAIL AS TBAZ001M_MJ_EMAIL
    , AZ1.DD_SEINEN AS TBAZ001M_DD_SEINEN
    , AZ1.DD_TANJYTUK AS TBAZ001M_DD_TANJYTUK
    , AZ1.CD_SYOKUGYO AS TBAZ001M_CD_SYOKUGYO
    , AZ1.KI_YOSINWAK AS TBAZ001M_KI_YOSINWAK
    , AZ1.KB_KOTEIKYA AS TBAZ001M_KB_KOTEIKYA
    , AZ1.DD_KYASAISI AS TBAZ001M_DD_KYASAISI
    , AZ1.NO_TEL2 AS TBAZ001M_NO_TEL2
    , AZ1.DT_KOSIN AS TBAZ001M_DT_KOSIN
    , AZ1.NO_GAZOO AS TBAZ001M_NO_GAZOO
    , AZ1.CD_KYASAISI AS TBAZ001M_CD_KYASAISI
    , AZ1.MJ_TAHEMAIL AS TBAZ001M_MJ_TAHEMAIL
    , AZ1.KB_RKYAKU AS TBAZ001M_KB_RKYAKU
    , AZ1.CD_RTEN AS TBAZ001M_CD_RTEN
    , AZ1.CD_RTENKYAK AS TBAZ001M_CD_RTENKYAK
    , AZ1.KB_KYJISHAN AS TBAZ001M_KB_KYJISHAN

    -- ■ TBAZ015M（AZ15）全列
    , AZ15.CD_KAISYA AS TBAZ015M_CD_KAISYA
    , AZ15.CD_OKYAKU AS TBAZ015M_CD_OKYAKU
    , AZ15.CD_SIRIAIKY AS TBAZ015M_CD_SIRIAIKY
    , AZ15.CD_KYAKANKE AS TBAZ015M_CD_KYAKANKE
    , AZ15.CD_SIRIAISY AS TBAZ015M_CD_SIRIAISY
    , AZ15.CD_SYAINKAN AS TBAZ015M_CD_SYAINKAN
    , AZ15.MJ_KYAMEMO1 AS TBAZ015M_MJ_KYAMEMO1
    , AZ15.MJ_KYAMEMO2 AS TBAZ015M_MJ_KYAMEMO2
    , AZ15.CD_SYUMI1 AS TBAZ015M_CD_SYUMI1
    , AZ15.CD_SYUMI2 AS TBAZ015M_CD_SYUMI2
    , AZ15.KB_KYAYOBI1 AS TBAZ015M_KB_KYAYOBI1
    , AZ15.KB_KYAYOBI2 AS TBAZ015M_KB_KYAYOBI2
    , AZ15.KB_KYAYOBI3 AS TBAZ015M_KB_KYAYOBI3
    , AZ15.KB_KYAYOBI4 AS TBAZ015M_KB_KYAYOBI4
    , AZ15.KB_KYAYOBI5 AS TBAZ015M_KB_KYAYOBI5
    , AZ15.KB_KYAYOBI6 AS TBAZ015M_KB_KYAYOBI6
    , AZ15.KB_KYAYOBI7 AS TBAZ015M_KB_KYAYOBI7
    , AZ15.KB_KYAYOBI8 AS TBAZ015M_KB_KYAYOBI8
    , AZ15.KB_KYAYOBI9 AS TBAZ015M_KB_KYAYOBI9
    , AZ15.KB_KYAYOB10 AS TBAZ015M_KB_KYAYOB10
    , AZ15.DD_JAFMANRY AS TBAZ015M_DD_JAFMANRY
    , AZ15.DD_MENKYOKO AS TBAZ015M_DD_MENKYOKO
    , AZ15.DD_KEKKON AS TBAZ015M_DD_KEKKON
    , AZ15.DD_KYAYOBI1 AS TBAZ015M_DD_KYAYOBI1
    , AZ15.DD_KYAYOBI2 AS TBAZ015M_DD_KYAYOBI2
    , AZ15.DD_KYAYOBI3 AS TBAZ015M_DD_KYAYOBI3
    , AZ15.DD_KYAYOBI4 AS TBAZ015M_DD_KYAYOBI4
    , AZ15.DD_KYAYOBI5 AS TBAZ015M_DD_KYAYOBI5
    , AZ15.KB_FREEST1 AS TBAZ015M_KB_FREEST1
    , AZ15.KB_FREEST2 AS TBAZ015M_KB_FREEST2
    , AZ15.KB_FREEST3 AS TBAZ015M_KB_FREEST3
    , AZ15.KB_FREEST4 AS TBAZ015M_KB_FREEST4
    , AZ15.KB_FREEST5 AS TBAZ015M_KB_FREEST5
    , AZ15.SU_SYKAISAK AS TBAZ015M_SU_SYKAISAK
    , AZ15.DT_KOSIN AS TBAZ015M_DT_KOSIN

    -- ■ TBAZ017M（AZ17）全列
    , AZ17.CD_KAISYA AS TBAZ017M_CD_KAISYA
    , AZ17.CD_OKYAKU AS TBAZ017M_CD_OKYAKU
    , AZ17.CD_NORIKUSI AS TBAZ017M_CD_NORIKUSI
    , AZ17.KB_NOSYASYU AS TBAZ017M_KB_NOSYASYU
    , AZ17.CD_NOGYOTAI AS TBAZ017M_CD_NOGYOTAI
    , AZ17.NO_NOSEIRI AS TBAZ017M_NO_NOSEIRI
    , AZ17.KB_KEI AS TBAZ017M_KB_KEI
    , AZ17.KB_SYASYU AS TBAZ017M_KB_SYASYU
    , AZ17.CD_MAKER AS TBAZ017M_CD_MAKER
    , AZ17.MJ_HAIGASU AS TBAZ017M_MJ_HAIGASU
    , AZ17.MJ_KATASIKI AS TBAZ017M_MJ_KATASIKI
    , AZ17.MJ_DUOSEIKI AS TBAZ017M_MJ_DUOSEIKI
    , AZ17.MJ_ENGINKAT AS TBAZ017M_MJ_ENGINKAT
    , AZ17.NO_KATARUIB AS TBAZ017M_NO_KATARUIB
    , AZ17.CD_21SYAMEI AS TBAZ017M_CD_21SYAMEI
    , AZ17.MJ_SYAMEI AS TBAZ017M_MJ_SYAMEI
    , AZ17.CD_COLOR AS TBAZ017M_CD_COLOR
    , AZ17.CD_TRIM AS TBAZ017M_CD_TRIM
    , AZ17.KB_SINCYU AS TBAZ017M_KB_SINCYU
    , AZ17.KB_GYOCYOK AS TBAZ017M_KB_GYOCYOK
    , AZ17.KB_JYOUTORA AS TBAZ017M_KB_JYOUTORA
    , AZ17.KB_YOTO AS TBAZ017M_KB_YOTO
    , AZ17.KB_OEM AS TBAZ017M_KB_OEM
    , AZ17.KB_JURYO AS TBAZ017M_KB_JURYO
    , AZ17.DD_SEISANTU AS TBAZ017M_DD_SEISANTU
    , AZ17.DD_SYODOTOR AS TBAZ017M_DD_SYODOTOR
    , AZ17.DD_SYKNMANR AS TBAZ017M_DD_SYKNMANR
    , AZ17.DD_SYKNTUKI AS TBAZ017M_DD_SYKNTUKI
    , AZ17.NO_SYKNKIKA AS TBAZ017M_NO_SYKNKIKA
    , AZ17.MJ_FRAMEKAT AS TBAZ017M_MJ_FRAMEKAT
    , AZ17.NO_FRAME AS TBAZ017M_NO_FRAME
    , AZ17.NO_DUOSYADA AS TBAZ017M_NO_DUOSYADA
    , AZ17.KB_TOKUSO AS TBAZ017M_KB_TOKUSO
    , AZ17.KB_TEITEN AS TBAZ017M_KB_TEITEN
    , AZ17.KB_NENRYO AS TBAZ017M_KB_NENRYO
    , AZ17.KB_MISSION AS TBAZ017M_KB_MISSION
    , AZ17.NO_SYAKEY AS TBAZ017M_NO_SYAKEY
    , AZ17.KB_MNTKEIYA AS TBAZ017M_KB_MNTKEIYA
    , AZ17.NO_EDABAN AS TBAZ017M_NO_EDABAN
    , AZ17.NU_SOTEZERT AS TBAZ017M_NU_SOTEZERT
    , AZ17.DD_MNTKIJUN AS TBAZ017M_DD_MNTKIJUN
    , AZ17.KB_LEASEKT AS TBAZ017M_KB_LEASEKT
    , AZ17.KB_MNTLSKEI AS TBAZ017M_KB_MNTLSKEI
    , AZ17.KB_JISYASAK AS TBAZ017M_KB_JISYASAK
    , AZ17.KB_JISYAMOT AS TBAZ017M_KB_JISYAMOT
    , AZ17.NO_HOSYOKM AS TBAZ017M_NO_HOSYOKM
    , AZ17.CD_KANRIKAI AS TBAZ017M_CD_KANRIKAI
    , AZ17.DD_MASENCYO AS TBAZ017M_DD_MASENCYO
    , AZ17.KB_SYAMASSY AS TBAZ017M_KB_SYAMASSY
    , AZ17.KB_SYAMASYO AS TBAZ017M_KB_SYAMASYO
    , AZ17.KB_SYAMLIST AS TBAZ017M_KB_SYAMLIST
    , AZ17.CD_KYUOKYAK AS TBAZ017M_CD_KYUOKYAK
    , AZ17.DT_JOHOSAKU AS TBAZ017M_DT_JOHOSAKU
    , AZ17.CD_JOHOSAKU AS TBAZ017M_CD_JOHOSAKU
    , AZ17.CD_KOSINSYA AS TBAZ017M_CD_KOSINSYA
    , AZ17.DT_KOSIN AS TBAZ017M_DT_KOSIN
    , AZ17.CD_SYASYU AS TBAZ017M_CD_SYASYU
    , AZ17.CD_SIYO1 AS TBAZ017M_CD_SIYO1
    , AZ17.CD_SIYO2 AS TBAZ017M_CD_SIYO2
    , AZ17.CD_SIYO3 AS TBAZ017M_CD_SIYO3
    , AZ17.CD_SIYO4 AS TBAZ017M_CD_SIYO4
    , AZ17.CD_SIYO5 AS TBAZ017M_CD_SIYO5
    , AZ17.CD_SIYO6 AS TBAZ017M_CD_SIYO6
    , AZ17.CD_SIYO7 AS TBAZ017M_CD_SIYO7
    , AZ17.CD_SIYO8 AS TBAZ017M_CD_SIYO8
    , AZ17.CD_SIYO9 AS TBAZ017M_CD_SIYO9
    , AZ17.CD_SIYO10 AS TBAZ017M_CD_SIYO10
    , AZ17.NO_SYOSYKNK AS TBAZ017M_NO_SYOSYKNK

    -- ■ TBAZ018M（AZ18）全列
    , AZ18.CD_KAISYA AS TBAZ018M_CD_KAISYA
    , AZ18.CD_OKYAKU AS TBAZ018M_CD_OKYAKU
    , AZ18.CD_NORIKUSI AS TBAZ018M_CD_NORIKUSI
    , AZ18.KB_NOSYASYU AS TBAZ018M_KB_NOSYASYU
    , AZ18.CD_NOGYOTAI AS TBAZ018M_CD_NOGYOTAI
    , AZ18.NO_NOSEIRI AS TBAZ018M_NO_NOSEIRI
    , AZ18.KJ_MEIGIME1 AS TBAZ018M_KJ_MEIGIME1
    , AZ18.KJ_MEIGIME2 AS TBAZ018M_KJ_MEIGIME2
    , AZ18.CD_MEIGIJU1 AS TBAZ018M_CD_MEIGIJU1
    , AZ18.CD_MEIGIJU2 AS TBAZ018M_CD_MEIGIJU2
    , AZ18.CD_MEIGIJU3 AS TBAZ018M_CD_MEIGIJU3
    , AZ18.CD_MEIGIJU4 AS TBAZ018M_CD_MEIGIJU4
    , AZ18.NO_MEIGIPOS AS TBAZ018M_NO_MEIGIPOS
    , AZ18.KJ_MEIGIJU1 AS TBAZ018M_KJ_MEIGIJU1
    , AZ18.KJ_MEIGIJU2 AS TBAZ018M_KJ_MEIGIJU2
    , AZ18.KJ_MEIGIJU3 AS TBAZ018M_KJ_MEIGIJU3
    , AZ18.CD_SYOYUSYA AS TBAZ018M_CD_SYOYUSYA
    , AZ18.CD_KAINUSI AS TBAZ018M_CD_KAINUSI
    , AZ18.MJ_SIYOSYA AS TBAZ018M_MJ_SIYOSYA
    , AZ18.NO_CYUMON AS TBAZ018M_NO_CYUMON
    , AZ18.CD_HANKAISY AS TBAZ018M_CD_HANKAISY
    , AZ18.CD_HANTENPO AS TBAZ018M_CD_HANTENPO
    , AZ18.CD_HANSTAFF AS TBAZ018M_CD_HANSTAFF
    , AZ18.KB_CYUHOSYO AS TBAZ018M_KB_CYUHOSYO
    , AZ18.NO_CYUHOSYO AS TBAZ018M_NO_CYUHOSYO
    , AZ18.DD_CYUHOSYO AS TBAZ018M_DD_CYUHOSYO
    , AZ18.DD_CYUTOROK AS TBAZ018M_DD_CYUTOROK
    , AZ18.KB_TATENIRA AS TBAZ018M_KB_TATENIRA
    , AZ18.KB_SYADM AS TBAZ018M_KB_SYADM
    , AZ18.KB_SYALIST AS TBAZ018M_KB_SYALIST
    , AZ18.KB_SYATEL AS TBAZ018M_KB_SYATEL
    , AZ18.KB_SYAEMAIL AS TBAZ018M_KB_SYAEMAIL
    , AZ18.MJ_SYASRIYU AS TBAZ018M_MJ_SYASRIYU
    , AZ18.KB_KAPKANSA AS TBAZ018M_KB_KAPKANSA
    , AZ18.DD_KANSAIYO AS TBAZ018M_DD_KANSAIYO
    , AZ18.KB_SJOKYO AS TBAZ018M_KB_SJOKYO
    , AZ18.DD_KANSAI AS TBAZ018M_DD_KANSAI
    , AZ18.DD_SYASAISI AS TBAZ018M_DD_SYASAISI
    , AZ18.DT_KOSIN AS TBAZ018M_DT_KOSIN
    , AZ18.KJ_KAINUSI AS TBAZ018M_KJ_KAINUSI
    , AZ18.CD_MEIGIJU5 AS TBAZ018M_CD_MEIGIJU5
    , AZ18.DD_SAISINNK AS TBAZ018M_DD_SAISINNK
    , AZ18.NU_SAISINKM AS TBAZ018M_NU_SAISINKM
    , AZ18.CD_HOKGAISY AS TBAZ018M_CD_HOKGAISY
    , AZ18.NO_SYOUKEN AS TBAZ018M_NO_SYOUKEN
    , AZ18.NO_EDABAN AS TBAZ018M_NO_EDABAN
    , AZ18.DD_HOKMANKI AS TBAZ018M_DD_HOKMANKI
    , AZ18.KB_HUHO AS TBAZ018M_KB_HUHO
    , AZ18.NO_CYUHONO AS TBAZ018M_NO_CYUHONO
    , AZ18.DD_NOUSYA AS TBAZ018M_DD_NOUSYA
    , AZ18.CD_SYASAISI AS TBAZ018M_CD_SYASAISI
    , AZ18.KB_SYAKOTEI AS TBAZ018M_KB_SYAKOTEI
    , AZ18.NU_TIREZMFL AS TBAZ018M_NU_TIREZMFL
    , AZ18.NU_TIREZMFR AS TBAZ018M_NU_TIREZMFR
    , AZ18.NU_TIREZMRL AS TBAZ018M_NU_TIREZMRL
    , AZ18.NU_TIREZMRR AS TBAZ018M_NU_TIREZMRR
    , AZ18.NU_TIREZMSP AS TBAZ018M_NU_TIREZMSP
    , AZ18.NU_BRAKZAFL AS TBAZ018M_NU_BRAKZAFL
    , AZ18.NU_BRAKZAFR AS TBAZ018M_NU_BRAKZAFR
    , AZ18.NU_BRAKZARL AS TBAZ018M_NU_BRAKZARL
    , AZ18.NU_BRAKZARR AS TBAZ018M_NU_BRAKZARR
    , AZ18.CD_IKANMHAN AS TBAZ018M_CD_IKANMHAN
    , AZ18.CD_IKANSHAN AS TBAZ018M_CD_IKANSHAN
    , AZ18.CD_IKANSTEN AS TBAZ018M_CD_IKANSTEN
    , AZ18.DD_IKAN AS TBAZ018M_DD_IKAN
    , AZ18.CD_IKANSYRY AS TBAZ018M_CD_IKANSYRY
    , AZ18.KB_IKANMUTE AS TBAZ018M_KB_IKANMUTE
    , AZ18.KB_SYRYSKBT AS TBAZ018M_KB_SYRYSKBT
    , AZ18.DD_TIRENYU AS TBAZ018M_DD_TIRENYU
    , AZ18.NU_WINTIRFL AS TBAZ018M_NU_WINTIRFL
    , AZ18.NU_WINTIRFR AS TBAZ018M_NU_WINTIRFR
    , AZ18.NU_WINTIRRL AS TBAZ018M_NU_WINTIRRL
    , AZ18.NU_WINTIRRR AS TBAZ018M_NU_WINTIRRR
    , AZ18.DD_WINTIRNY AS TBAZ018M_DD_WINTIRNY
    , AZ18.DD_BRAKZANY AS TBAZ018M_DD_BRAKZANY
    , AZ18.KB_8NO AS TBAZ018M_KB_8NO
    , AZ18.KB_TBFUTAUM AS TBAZ018M_KB_TBFUTAUM
    , AZ18.DD_TVHVHOSY AS TBAZ018M_DD_TVHVHOSY
    , AZ18.CD_UMISYRID AS TBAZ018M_CD_UMISYRID
    , AZ18.CD_RTEN AS TBAZ018M_CD_RTEN
    , AZ18.KB_RTENSYAR AS TBAZ018M_KB_RTENSYAR
    , AZ18.CD_RSYRTOID AS TBAZ018M_CD_RSYRTOID
    , AZ18.MJ_FMSEND AS TBAZ018M_MJ_FMSEND
    , AZ18.CD_OLDFMS AS TBAZ018M_CD_OLDFMS
    , AZ18.KB_SINITKYK AS TBAZ018M_KB_SINITKYK
    , AZ18.KB_KINTO AS TBAZ018M_KB_KINTO

    -- ■ TBAZ020M（AZ20）全列
    , AZ20.CD_KAISYA AS TBAZ020M_CD_KAISYA
    , AZ20.CD_OKYAKU AS TBAZ020M_CD_OKYAKU
    , AZ20.CD_NORIKUSI AS TBAZ020M_CD_NORIKUSI
    , AZ20.KB_NOSYASYU AS TBAZ020M_KB_NOSYASYU
    , AZ20.CD_NOGYOTAI AS TBAZ020M_CD_NOGYOTAI
    , AZ20.NO_NOSEIRI AS TBAZ020M_NO_NOSEIRI
    , AZ20.MJ_SYAMEMO1 AS TBAZ020M_MJ_SYAMEMO1
    , AZ20.MJ_SYAMEMO2 AS TBAZ020M_MJ_SYAMEMO2
    , AZ20.KB_SYAYOBI1 AS TBAZ020M_KB_SYAYOBI1
    , AZ20.KB_SYAYOBI2 AS TBAZ020M_KB_SYAYOBI2
    , AZ20.KB_SYAYOBI3 AS TBAZ020M_KB_SYAYOBI3
    , AZ20.KB_SYAYOBI4 AS TBAZ020M_KB_SYAYOBI4
    , AZ20.KB_SYAYOBI5 AS TBAZ020M_KB_SYAYOBI5
    , AZ20.KB_SYAYOBI6 AS TBAZ020M_KB_SYAYOBI6
    , AZ20.KB_SYAYOBI7 AS TBAZ020M_KB_SYAYOBI7
    , AZ20.KB_SYAYOBI8 AS TBAZ020M_KB_SYAYOBI8
    , AZ20.KB_SYAYOBI9 AS TBAZ020M_KB_SYAYOBI9
    , AZ20.KB_SYAYOB10 AS TBAZ020M_KB_SYAYOB10
    , AZ20.DT_KOSIN AS TBAZ020M_DT_KOSIN
    , AZ20.KB_FREEST1 AS TBAZ020M_KB_FREEST1
    , AZ20.KB_FREEST2 AS TBAZ020M_KB_FREEST2
    , AZ20.KB_FREEST3 AS TBAZ020M_KB_FREEST3
    , AZ20.KB_FREEST4 AS TBAZ020M_KB_FREEST4
    , AZ20.KB_FREEST5 AS TBAZ020M_KB_FREEST5
    , AZ20.KB_FREEST6 AS TBAZ020M_KB_FREEST6
    , AZ20.KB_FREEST7 AS TBAZ020M_KB_FREEST7
    , AZ20.KB_FREEST8 AS TBAZ020M_KB_FREEST8
    , AZ20.KB_FREEST9 AS TBAZ020M_KB_FREEST9
    , AZ20.KB_FREEST10 AS TBAZ020M_KB_FREEST10

    -- ■ TBTEC04G（TC04）全列
    , TC04.CD_KAISYA AS TBTEC04G_CD_KAISYA
    , TC04.CD_OKYAKU AS TBTEC04G_CD_OKYAKU
    , TC04.KB_JITASYA AS TBTEC04G_KB_JITASYA
    , TC04.KN_ASYUKUME AS TBTEC04G_KN_ASYUKUME
    , TC04.NO_KEYTEL2 AS TBTEC04G_NO_KEYTEL2
    , TC04.NO_KEYTEL1 AS TBTEC04G_NO_KEYTEL1
    , TC04.NO_KEYTEL4 AS TBTEC04G_NO_KEYTEL4
    , TC04.KN_OKYAKUSE AS TBTEC04G_KN_OKYAKUSE
    , TC04.KN_OKYAKUME AS TBTEC04G_KN_OKYAKUME
    , TC04.KJ_OKYAKUM1 AS TBTEC04G_KJ_OKYAKUM1
    , TC04.KJ_OKYAKUM2 AS TBTEC04G_KJ_OKYAKUM2
    , TC04.MJ_TANSYUKU AS TBTEC04G_MJ_TANSYUKU
    , TC04.CD_JTODOFUK AS TBTEC04G_CD_JTODOFUK
    , TC04.CD_JSIKUGUN AS TBTEC04G_CD_JSIKUGUN
    , TC04.CD_JTYOUSNA AS TBTEC04G_CD_JTYOUSNA
    , TC04.CD_JKOAZA AS TBTEC04G_CD_JKOAZA
    , TC04.CD_JEDABAN AS TBTEC04G_CD_JEDABAN
    , TC04.NO_POST AS TBTEC04G_NO_POST
    , TC04.KJ_JUSYOKJ1 AS TBTEC04G_KJ_JUSYOKJ1
    , TC04.KJ_JUSYOKJ2 AS TBTEC04G_KJ_JUSYOKJ2
    , TC04.KJ_JUSYOKJ3 AS TBTEC04G_KJ_JUSYOKJ3
    , TC04.NO_TEL AS TBTEC04G_NO_TEL
    , TC04.CD_NAYOSESA AS TBTEC04G_CD_NAYOSESA
    , TC04.KB_KOTEIKYA AS TBTEC04G_KB_KOTEIKYA
    , TC04.KB_KYASOBET AS TBTEC04G_KB_KYASOBET
    , TC04.MJ_EMAIL1 AS TBTEC04G_MJ_EMAIL1
    , TC04.MJ_EMAIL2 AS TBTEC04G_MJ_EMAIL2
    , TC04.MJ_GAZOOML AS TBTEC04G_MJ_GAZOOML
    , TC04.NO_GAZOO AS TBTEC04G_NO_GAZOO
    , TC04.KB_KYAJYOSY AS TBTEC04G_KB_KYAJYOSY
    , TC04.KB_KYAMASSY AS TBTEC04G_KB_KYAMASSY
    , TC04.KB_KYAMASYO AS TBTEC04G_KB_KYAMASYO
    , TC04.MJ_NAYOMASY AS TBTEC04G_MJ_NAYOMASY
    , TC04.DT_SAKUSEI AS TBTEC04G_DT_SAKUSEI
    , TC04.DT_KOSIN AS TBTEC04G_DT_KOSIN
    , TC04.CD_SKSISYA AS TBTEC04G_CD_SKSISYA
    , TC04.CD_KSNSYA AS TBTEC04G_CD_KSNSYA
    , TC04.CD_SKSIAPP AS TBTEC04G_CD_SKSIAPP
    , TC04.CD_KSNAPP AS TBTEC04G_CD_KSNAPP

    -- ■ TBTEC08G（TC08）全列
    , TC08.CD_KAISYA AS TBTEC08G_CD_KAISYA
    , TC08.CD_OKYAKU AS TBTEC08G_CD_OKYAKU
    , TC08.KB_SEIBETU AS TBTEC08G_KB_SEIBETU
    , TC08.CD_GYOUSYU AS TBTEC08G_CD_GYOUSYU
    , TC08.CD_OGUTIGRP AS TBTEC08G_CD_OGUTIGRP
    , TC08.CD_OGUTIKAI AS TBTEC08G_CD_OGUTIKAI
    , TC08.CD_OGUTITEN AS TBTEC08G_CD_OGUTITEN
    , TC08.NO_KEITAI AS TBTEC08G_NO_KEITAI
    , TC08.NO_FAX AS TBTEC08G_NO_FAX
    , TC08.DD_SEINEN AS TBTEC08G_DD_SEINEN
    , TC08.DD_TANJYTUK AS TBTEC08G_DD_TANJYTUK
    , TC08.CD_SYOKUGYO AS TBTEC08G_CD_SYOKUGYO
    , TC08.NO_TEL2 AS TBTEC08G_NO_TEL2
    , TC08.CD_JTTENPO AS TBTEC08G_CD_JTTENPO
    , TC08.CD_JTSTAFF AS TBTEC08G_CD_JTSTAFF
    , TC08.KJ_KINMUMEI AS TBTEC08G_KJ_KINMUMEI
    , TC08.CD_KINOKYAK AS TBTEC08G_CD_KINOKYAK
    , TC08.NO_KINMUTEL AS TBTEC08G_NO_KINMUTEL
    , TC08.KJ_KINJUSY1 AS TBTEC08G_KJ_KINJUSY1
    , TC08.KJ_KINJUSY2 AS TBTEC08G_KJ_KINJUSY2
    , TC08.KJ_KINJUSY3 AS TBTEC08G_KJ_KINJUSY3
    , TC08.KN_KINMUMEI AS TBTEC08G_KN_KINMUMEI
    , TC08.NO_KINMUFAX AS TBTEC08G_NO_KINMUFAX
    , TC08.CD_KINGYOSY AS TBTEC08G_CD_KINGYOSY
    , TC08.CD_KINJUSY1 AS TBTEC08G_CD_KINJUSY1
    , TC08.CD_KINJUSY2 AS TBTEC08G_CD_KINJUSY2
    , TC08.CD_KINJUSY3 AS TBTEC08G_CD_KINJUSY3
    , TC08.CD_KINJUSY4 AS TBTEC08G_CD_KINJUSY4
    , TC08.CD_KINJUSY5 AS TBTEC08G_CD_KINJUSY5
    , TC08.NO_KINMUPOS AS TBTEC08G_NO_KINMUPOS
    , TC08.CD_KINTERIT AS TBTEC08G_CD_KINTERIT
    , TC08.CD_KYUOKYAK AS TBTEC08G_CD_KYUOKYAK
    , TC08.MJ_NAYOMASY AS TBTEC08G_MJ_NAYOMASY
    , TC08.KB_KYAHASEI AS TBTEC08G_KB_KYAHASEI
    , TC08.DT_SAKUSEI AS TBTEC08G_DT_SAKUSEI
    , TC08.DT_KOSIN AS TBTEC08G_DT_KOSIN
    , TC08.CD_SKSISYA AS TBTEC08G_CD_SKSISYA
    , TC08.CD_KSNSYA AS TBTEC08G_CD_KSNSYA
    , TC08.CD_SKSIAPP AS TBTEC08G_CD_SKSIAPP
    , TC08.CD_KSNAPP AS TBTEC08G_CD_KSNAPP

    -- ■ TBTEC13G（TC13）全列
    , TC13.CD_KAISYA AS TBTEC13G_CD_KAISYA
    , TC13.CD_OKYAKU AS TBTEC13G_CD_OKYAKU
    , TC13.CD_SIRIAIKY AS TBTEC13G_CD_SIRIAIKY
    , TC13.CD_KYAKANKE AS TBTEC13G_CD_KYAKANKE
    , TC13.CD_SIRIAISY AS TBTEC13G_CD_SIRIAISY
    , TC13.CD_SYAINKAN AS TBTEC13G_CD_SYAINKAN
    , TC13.MJ_KYAMEMO1 AS TBTEC13G_MJ_KYAMEMO1
    , TC13.MJ_KYAMEMO2 AS TBTEC13G_MJ_KYAMEMO2
    , TC13.CD_SYUMI1 AS TBTEC13G_CD_SYUMI1
    , TC13.CD_SYUMI2 AS TBTEC13G_CD_SYUMI2
    , TC13.KB_KYAYOBI1 AS TBTEC13G_KB_KYAYOBI1
    , TC13.KB_KYAYOBI2 AS TBTEC13G_KB_KYAYOBI2
    , TC13.KB_KYAYOBI3 AS TBTEC13G_KB_KYAYOBI3
    , TC13.KB_KYAYOBI4 AS TBTEC13G_KB_KYAYOBI4
    , TC13.KB_KYAYOBI5 AS TBTEC13G_KB_KYAYOBI5
    , TC13.KB_KYAYOBI6 AS TBTEC13G_KB_KYAYOBI6
    , TC13.KB_KYAYOBI7 AS TBTEC13G_KB_KYAYOBI7
    , TC13.KB_KYAYOBI8 AS TBTEC13G_KB_KYAYOBI8
    , TC13.KB_KYAYOBI9 AS TBTEC13G_KB_KYAYOBI9
    , TC13.KB_KYAYOB10 AS TBTEC13G_KB_KYAYOB10
    , TC13.DD_JAFMANRY AS TBTEC13G_DD_JAFMANRY
    , TC13.DD_MENKYOKO AS TBTEC13G_DD_MENKYOKO
    , TC13.DD_KEKKON AS TBTEC13G_DD_KEKKON
    , TC13.DD_KYAYOBI1 AS TBTEC13G_DD_KYAYOBI1
    , TC13.DD_KYAYOBI2 AS TBTEC13G_DD_KYAYOBI2
    , TC13.DD_KYAYOBI3 AS TBTEC13G_DD_KYAYOBI3
    , TC13.DD_KYAYOBI4 AS TBTEC13G_DD_KYAYOBI4
    , TC13.DD_KYAYOBI5 AS TBTEC13G_DD_KYAYOBI5
    , TC13.KB_KFREEST1 AS TBTEC13G_KB_KFREEST1
    , TC13.KB_KFREEST2 AS TBTEC13G_KB_KFREEST2
    , TC13.KB_KFREEST3 AS TBTEC13G_KB_KFREEST3
    , TC13.KB_KFREEST4 AS TBTEC13G_KB_KFREEST4
    , TC13.KB_KFREEST5 AS TBTEC13G_KB_KFREEST5
    , TC13.SU_SYKAISAK AS TBTEC13G_SU_SYKAISAK
    , TC13.MJ_KYAKMEMF AS TBTEC13G_MJ_KYAKMEMF
    , TC13.MJ_KYAKMEM2 AS TBTEC13G_MJ_KYAKMEM2
    , TC13.KB_TOKKI AS TBTEC13G_KB_TOKKI
    , TC13.CD_TOKKIRIY AS TBTEC13G_CD_TOKKIRIY
    , TC13.CD_KYUOKYAK AS TBTEC13G_CD_KYUOKYAK
    , TC13.MJ_NAYOMASY AS TBTEC13G_MJ_NAYOMASY
    , TC13.DT_SAKUSEI AS TBTEC13G_DT_SAKUSEI
    , TC13.DT_KOSIN AS TBTEC13G_DT_KOSIN
    , TC13.CD_SKSISYA AS TBTEC13G_CD_SKSISYA
    , TC13.CD_KSNSYA AS TBTEC13G_CD_KSNSYA
    , TC13.CD_SKSIAPP AS TBTEC13G_CD_SKSIAPP
    , TC13.CD_KSNAPP AS TBTEC13G_CD_KSNAPP

    -- ■ TBTEC05G（TC05）全列
    , TC05.CD_KAISYA AS TBTEC05G_CD_KAISYA
    , TC05.CD_OKYAKU AS TBTEC05G_CD_OKYAKU
    , TC05.CD_NORIKUSI AS TBTEC05G_CD_NORIKUSI
    , TC05.KB_NOSYASYU AS TBTEC05G_KB_NOSYASYU
    , TC05.CD_NOGYOTAI AS TBTEC05G_CD_NOGYOTAI
    , TC05.NO_NOSEIRI AS TBTEC05G_NO_NOSEIRI
    , TC05.KB_JITASYA AS TBTEC05G_KB_JITASYA
    , TC05.MJ_KATASIKI AS TBTEC05G_MJ_KATASIKI
    , TC05.MJ_ENGINKAT AS TBTEC05G_MJ_ENGINKAT
    , TC05.NO_SYADAI AS TBTEC05G_NO_SYADAI
    , TC05.MJ_FRAMEKAT AS TBTEC05G_MJ_FRAMEKAT
    , TC05.NO_FRAME AS TBTEC05G_NO_FRAME
    , TC05.MJ_DUOSEIKI AS TBTEC05G_MJ_DUOSEIKI
    , TC05.NO_DUOSYADA AS TBTEC05G_NO_DUOSYADA
    , TC05.DD_SEISANTU AS TBTEC05G_DD_SEISANTU
    , TC05.CD_COLOR AS TBTEC05G_CD_COLOR
    , TC05.CD_TRIM AS TBTEC05G_CD_TRIM
    , TC05.KB_MISSION AS TBTEC05G_KB_MISSION
    , TC05.KB_OEM AS TBTEC05G_KB_OEM
    , TC05.KB_KYAJYOSY AS TBTEC05G_KB_KYAJYOSY
    , TC05.CD_KYUOKYAK AS TBTEC05G_CD_KYUOKYAK
    , TC05.KB_SINCYU AS TBTEC05G_KB_SINCYU
    , TC05.CD_MAKER AS TBTEC05G_CD_MAKER
    , TC05.CD_21SYAMEI AS TBTEC05G_CD_21SYAMEI
    , TC05.MJ_SYAMEI AS TBTEC05G_MJ_SYAMEI
    , TC05.KB_GYOCYOK AS TBTEC05G_KB_GYOCYOK
    , TC05.DD_SYOTORO AS TBTEC05G_DD_SYOTORO
    , TC05.DD_SYAKENMN AS TBTEC05G_DD_SYAKENMN
    , TC05.DD_CHUKOTRK AS TBTEC05G_DD_CHUKOTRK
    , TC05.NU_CHUKOKM AS TBTEC05G_NU_CHUKOKM
    , TC05.DD_SAISINNK AS TBTEC05G_DD_SAISINNK
    , TC05.NU_SINYKOKM AS TBTEC05G_NU_SINYKOKM
    , TC05.KB_SAISINNK AS TBTEC05G_KB_SAISINNK
    , TC05.CD_SAISINNT AS TBTEC05G_CD_SAISINNT
    , TC05.CD_HOKGAISY AS TBTEC05G_CD_HOKGAISY
    , TC05.NO_SYOUKEN AS TBTEC05G_NO_SYOUKEN
    , TC05.NO_EDABAN AS TBTEC05G_NO_EDABAN
    , TC05.DD_HOKMANKI AS TBTEC05G_DD_HOKMANKI
    , TC05.KB_SYAKOTEI AS TBTEC05G_KB_SYAKOTEI
    , TC05.KB_SYASOBET AS TBTEC05G_KB_SYASOBET
    , TC05.KB_CARDHAKO AS TBTEC05G_KB_CARDHAKO
    , TC05.KB_SYAMASSY AS TBTEC05G_KB_SYAMASSY
    , TC05.KB_SYAMASYO AS TBTEC05G_KB_SYAMASYO
    , TC05.MJ_NAYOMASY AS TBTEC05G_MJ_NAYOMASY
    , TC05.KB_NYUKOKAT AS TBTEC05G_KB_NYUKOKAT
    , TC05.CD_KONYKTAI AS TBTEC05G_CD_KONYKTAI
    , TC05.CD_SIYOBASH AS TBTEC05G_CD_SIYOBASH
    , TC05.CD_CALLFUKA AS TBTEC05G_CD_CALLFUKA
    , TC05.DD_CALLFUKT AS TBTEC05G_DD_CALLFUKT
    , TC05.DD_SYAZYOSK AS TBTEC05G_DD_SYAZYOSK
    , TC05.DT_SAKUSEI AS TBTEC05G_DT_SAKUSEI
    , TC05.DT_KOSIN AS TBTEC05G_DT_KOSIN
    , TC05.CD_SKSISYA AS TBTEC05G_CD_SKSISYA
    , TC05.CD_KSNSYA AS TBTEC05G_CD_KSNSYA
    , TC05.CD_SKSIAPP AS TBTEC05G_CD_SKSIAPP
    , TC05.CD_KSNAPP AS TBTEC05G_CD_KSNAPP

    -- ■ TBTEC12G（TC12）全列
    , TC12.CD_KAISYA AS TBTEC12G_CD_KAISYA
    , TC12.CD_OKYAKU AS TBTEC12G_CD_OKYAKU
    , TC12.CD_NORIKUSI AS TBTEC12G_CD_NORIKUSI
    , TC12.KB_NOSYASYU AS TBTEC12G_KB_NOSYASYU
    , TC12.CD_NOGYOTAI AS TBTEC12G_CD_NOGYOTAI
    , TC12.NO_NOSEIRI AS TBTEC12G_NO_NOSEIRI
    , TC12.MJ_SYAMEMO1 AS TBTEC12G_MJ_SYAMEMO1
    , TC12.MJ_SYAMEMO2 AS TBTEC12G_MJ_SYAMEMO2
    , TC12.KB_SYAYOBI1 AS TBTEC12G_KB_SYAYOBI1
    , TC12.KB_SYAYOBI2 AS TBTEC12G_KB_SYAYOBI2
    , TC12.KB_SYAYOBI3 AS TBTEC12G_KB_SYAYOBI3
    , TC12.KB_SYAYOBI4 AS TBTEC12G_KB_SYAYOBI4
    , TC12.KB_SYAYOBI5 AS TBTEC12G_KB_SYAYOBI5
    , TC12.KB_SYAYOBI6 AS TBTEC12G_KB_SYAYOBI6
    , TC12.KB_SYAYOBI7 AS TBTEC12G_KB_SYAYOBI7
    , TC12.KB_SYAYOBI8 AS TBTEC12G_KB_SYAYOBI8
    , TC12.KB_SYAYOBI9 AS TBTEC12G_KB_SYAYOBI9
    , TC12.KB_SYAYOB10 AS TBTEC12G_KB_SYAYOB10
    , TC12.KB_SFREEST1 AS TBTEC12G_KB_SFREEST1
    , TC12.KB_SFREEST2 AS TBTEC12G_KB_SFREEST2
    , TC12.KB_SFREEST3 AS TBTEC12G_KB_SFREEST3
    , TC12.KB_SFREEST4 AS TBTEC12G_KB_SFREEST4
    , TC12.KB_SFREEST5 AS TBTEC12G_KB_SFREEST5
    , TC12.KB_SFREEST6 AS TBTEC12G_KB_SFREEST6
    , TC12.KB_SFREEST7 AS TBTEC12G_KB_SFREEST7
    , TC12.KB_SFREEST8 AS TBTEC12G_KB_SFREEST8
    , TC12.KB_SFREEST9 AS TBTEC12G_KB_SFREEST9
    , TC12.KB_SFREES10 AS TBTEC12G_KB_SFREES10
    , TC12.CD_KYUOKYAK AS TBTEC12G_CD_KYUOKYAK
    , TC12.MJ_NAYOMASY AS TBTEC12G_MJ_NAYOMASY
    , TC12.DT_SAKUSEI AS TBTEC12G_DT_SAKUSEI
    , TC12.DT_KOSIN AS TBTEC12G_DT_KOSIN
    , TC12.CD_SKSISYA AS TBTEC12G_CD_SKSISYA
    , TC12.CD_KSNSYA AS TBTEC12G_CD_KSNSYA
    , TC12.CD_SKSIAPP AS TBTEC12G_CD_SKSIAPP
    , TC12.CD_KSNAPP AS TBTEC12G_CD_KSNAPP

    -- ■ TBFJ001G（AZ17経由）全列
    , FJ1_AZ.CD_KAISYA AS FJ1_AZ_CD_KAISYA
    , FJ1_AZ.NO_SEIRI AS FJ1_AZ_NO_SEIRI
    , FJ1_AZ.MJ_FRAMEKAT AS FJ1_AZ_MJ_FRAMEKAT
    , FJ1_AZ.NO_FRAME AS FJ1_AZ_NO_FRAME
    , FJ1_AZ.NO_KANRI AS FJ1_AZ_NO_KANRI
    , FJ1_AZ.CD_FLWTENP AS FJ1_AZ_CD_FLWTENP
    , FJ1_AZ.CD_EIGYUSTA AS FJ1_AZ_CD_EIGYUSTA
    , FJ1_AZ.CD_VICSEIST AS FJ1_AZ_CD_VICSEIST
    , FJ1_AZ.KB_HOJYOUMU AS FJ1_AZ_KB_HOJYOUMU
    , FJ1_AZ.DD_TOURSINS AS FJ1_AZ_DD_TOURSINS
    , FJ1_AZ.KB_SINCYU AS FJ1_AZ_KB_SINCYU
    , FJ1_AZ.CD_YOUTO AS FJ1_AZ_CD_YOUTO
    , FJ1_AZ.KJ_ATUHANME AS FJ1_AZ_KJ_ATUHANME
    , FJ1_AZ.KB_KOSIN AS FJ1_AZ_KB_KOSIN
    , FJ1_AZ.KB_MASSYO AS FJ1_AZ_KB_MASSYO
    , FJ1_AZ.KB_JISSI AS FJ1_AZ_KB_JISSI
    , FJ1_AZ.CD_JISIHANT AS FJ1_AZ_CD_JISIHANT
    , FJ1_AZ.CD_JISITENP AS FJ1_AZ_CD_JISITENP
    , FJ1_AZ.DD_JISIDATE AS FJ1_AZ_DD_JISIDATE
    , FJ1_AZ.NO_RENRAKU AS FJ1_AZ_NO_RENRAKU
    , FJ1_AZ.MJ_JISIHANT AS FJ1_AZ_MJ_JISIHANT
    , FJ1_AZ.KB_DMHENKYA AS FJ1_AZ_KB_DMHENKYA
    , FJ1_AZ.CD_SVTENPO AS FJ1_AZ_CD_SVTENPO
    , FJ1_AZ.CD_STAFFTEN AS FJ1_AZ_CD_STAFFTEN
    , FJ1_AZ.CD_VICSSARV AS FJ1_AZ_CD_VICSSARV
    , FJ1_AZ.CD_VICSSTAF AS FJ1_AZ_CD_VICSSTAF
    , FJ1_AZ.MJ_FUKENKET AS FJ1_AZ_MJ_FUKENKET
    , FJ1_AZ.MJ_SIKUGKET AS FJ1_AZ_MJ_SIKUGKET
    , FJ1_AZ.MJ_TYUSONKT AS FJ1_AZ_MJ_TYUSONKT
    , FJ1_AZ.MJ_TYUSAZKT AS FJ1_AZ_MJ_TYUSAZKT
    , FJ1_AZ.MJ_KOAZAKET AS FJ1_AZ_MJ_KOAZAKET
    , FJ1_AZ.MJ_TEIMBNKT AS FJ1_AZ_MJ_TEIMBNKT
    , FJ1_AZ.NO_VICSJYU AS FJ1_AZ_NO_VICSJYU
    , FJ1_AZ.NO_VICSTOU AS FJ1_AZ_NO_VICSTOU
    , FJ1_AZ.CD_VICSJYU AS FJ1_AZ_CD_VICSJYU
    , FJ1_AZ.KJ_VICSNA1 AS FJ1_AZ_KJ_VICSNA1
    , FJ1_AZ.KJ_VICSNA2 AS FJ1_AZ_KJ_VICSNA2
    , FJ1_AZ.KJ_VICSJYU1 AS FJ1_AZ_KJ_VICSJYU1
    , FJ1_AZ.KJ_VICSJYU2 AS FJ1_AZ_KJ_VICSJYU2
    , FJ1_AZ.CD_SYADBJYS AS FJ1_AZ_CD_SYADBJYS
    , FJ1_AZ.NO_SYADBPST AS FJ1_AZ_NO_SYADBPST
    , FJ1_AZ.NO_SYADBTEL AS FJ1_AZ_NO_SYADBTEL
    , FJ1_AZ.KJ_SYADBJY1 AS FJ1_AZ_KJ_SYADBJY1
    , FJ1_AZ.KJ_SYADBJY2 AS FJ1_AZ_KJ_SYADBJY2
    , FJ1_AZ.KJ_SYADBJY3 AS FJ1_AZ_KJ_SYADBJY3
    , FJ1_AZ.KJ_SYADBOK1 AS FJ1_AZ_KJ_SYADBOK1
    , FJ1_AZ.KJ_SYADBOK2 AS FJ1_AZ_KJ_SYADBOK2
    , FJ1_AZ.DD_SYAKOSIN AS FJ1_AZ_DD_SYAKOSIN
    , FJ1_AZ.KB_HONKJYOT AS FJ1_AZ_KB_HONKJYOT
    , FJ1_AZ.CD_SIHONJYU AS FJ1_AZ_CD_SIHONJYU
    , FJ1_AZ.NO_SIHONPST AS FJ1_AZ_NO_SIHONPST
    , FJ1_AZ.NU_SIHONHUK AS FJ1_AZ_NU_SIHONHUK
    , FJ1_AZ.NU_SIHONSKG AS FJ1_AZ_NU_SIHONSKG
    , FJ1_AZ.NU_SIHONTYS AS FJ1_AZ_NU_SIHONTYS
    , FJ1_AZ.NU_SIHONAZA AS FJ1_AZ_NU_SIHONAZA
    , FJ1_AZ.NU_SIHONKOA AS FJ1_AZ_NU_SIHONKOA
    , FJ1_AZ.NU_SIHONTYM AS FJ1_AZ_NU_SIHONTYM
    , FJ1_AZ.KJ_SIHONJY1 AS FJ1_AZ_KJ_SIHONJY1
    , FJ1_AZ.KJ_SIHONJY2 AS FJ1_AZ_KJ_SIHONJY2
    , FJ1_AZ.KJ_TANSTAFF AS FJ1_AZ_KJ_TANSTAFF
    , FJ1_AZ.KB_SAISIN AS FJ1_AZ_KB_SAISIN
    , FJ1_AZ.MJ_TORONOHF AS FJ1_AZ_MJ_TORONOHF
    , FJ1_AZ.MJ_MASSYKBF AS FJ1_AZ_MJ_MASSYKBF
    , FJ1_AZ.MJ_SYADBJYF AS FJ1_AZ_MJ_SYADBJYF
    , FJ1_AZ.MJ_SYADBOKF AS FJ1_AZ_MJ_SYADBOKF
    , FJ1_AZ.MJ_SYADBTEF AS FJ1_AZ_MJ_SYADBTEF
    , FJ1_AZ.MJ_RISMJSYF AS FJ1_AZ_MJ_RISMJSYF
    , FJ1_AZ.MJ_RISMSIMF AS FJ1_AZ_MJ_RISMSIMF
    , FJ1_AZ.MJ_HONKJYF AS FJ1_AZ_MJ_HONKJYF
    , FJ1_AZ.MJ_OKAYKOFL AS FJ1_AZ_MJ_OKAYKOFL
    , FJ1_AZ.MJ_TTPJIPRF AS FJ1_AZ_MJ_TTPJIPRF
    , FJ1_AZ.KB_DMPRINT AS FJ1_AZ_KB_DMPRINT
    , FJ1_AZ.KB_DMSOUFU AS FJ1_AZ_KB_DMSOUFU
    , FJ1_AZ.CD_DMSOUTEN AS FJ1_AZ_CD_DMSOUTEN
    , FJ1_AZ.KB_LPRYOUHI AS FJ1_AZ_KB_LPRYOUHI
    , FJ1_AZ.SU_TOTALANK AS FJ1_AZ_SU_TOTALANK
    , FJ1_AZ.NO_SSEIRI1 AS FJ1_AZ_NO_SSEIRI1
    , FJ1_AZ.KB_SJISSI1 AS FJ1_AZ_KB_SJISSI1
    , FJ1_AZ.NO_SSEIRI2 AS FJ1_AZ_NO_SSEIRI2
    , FJ1_AZ.KB_SJISSI2 AS FJ1_AZ_KB_SJISSI2
    , FJ1_AZ.NO_SSEIRI3 AS FJ1_AZ_NO_SSEIRI3
    , FJ1_AZ.KB_SJISSI3 AS FJ1_AZ_KB_SJISSI3
    , FJ1_AZ.NO_SSEIRI4 AS FJ1_AZ_NO_SSEIRI4
    , FJ1_AZ.KB_SJISSI4 AS FJ1_AZ_KB_SJISSI4
    , FJ1_AZ.NO_SSEIRI5 AS FJ1_AZ_NO_SSEIRI5
    , FJ1_AZ.KB_SJISSI5 AS FJ1_AZ_KB_SJISSI5
    , FJ1_AZ.NO_SSEIRI6 AS FJ1_AZ_NO_SSEIRI6
    , FJ1_AZ.KB_SJISSI6 AS FJ1_AZ_KB_SJISSI6
    , FJ1_AZ.NO_SSEIRI7 AS FJ1_AZ_NO_SSEIRI7
    , FJ1_AZ.KB_SJISSI7 AS FJ1_AZ_KB_SJISSI7
    , FJ1_AZ.NO_SSEIRI8 AS FJ1_AZ_NO_SSEIRI8
    , FJ1_AZ.KB_SJISSI8 AS FJ1_AZ_KB_SJISSI8
    , FJ1_AZ.NO_SSEIRI9 AS FJ1_AZ_NO_SSEIRI9
    , FJ1_AZ.KB_SJISSI9 AS FJ1_AZ_KB_SJISSI9
    , FJ1_AZ.NO_SSEIRI10 AS FJ1_AZ_NO_SSEIRI10
    , FJ1_AZ.KB_SJISSI10 AS FJ1_AZ_KB_SJISSI10
    , FJ1_AZ.DD_SYSKOSIN AS FJ1_AZ_DD_SYSKOSIN

    -- ■ TBFJ002G（AZ17経由）全列
    , FJ2_AZ.CD_KAISYA AS FJ2_AZ_CD_KAISYA
    , FJ2_AZ.NO_SEIRI AS FJ2_AZ_NO_SEIRI
    , FJ2_AZ.NO_TOGOSEI AS FJ2_AZ_NO_TOGOSEI
    , FJ2_AZ.KJ_RECALLME AS FJ2_AZ_KJ_RECALLME
    , FJ2_AZ.DD_RECALLST AS FJ2_AZ_DD_RECALLST
    , FJ2_AZ.KB_SASIDASI AS FJ2_AZ_KB_SASIDASI
    , FJ2_AZ.KB_FLWTENP AS FJ2_AZ_KB_FLWTENP
    , FJ2_AZ.NO_HONBUPST AS FJ2_AZ_NO_HONBUPST
    , FJ2_AZ.KJ_HONBUJYU AS FJ2_AZ_KJ_HONBUJYU
    , FJ2_AZ.KJ_KAISYA AS FJ2_AZ_KJ_KAISYA
    , FJ2_AZ.NO_HONBUTEL AS FJ2_AZ_NO_HONBUTEL
    , FJ2_AZ.NO_KARISEI AS FJ2_AZ_NO_KARISEI
    , FJ2_AZ.DD_RECALLDT AS FJ2_AZ_DD_RECALLDT
    , FJ2_AZ.KB_SISAUMU AS FJ2_AZ_KB_SISAUMU
    , FJ2_AZ.MJ_YUSENJYU AS FJ2_AZ_MJ_YUSENJYU
    , FJ2_AZ.KB_KOUKAI AS FJ2_AZ_KB_KOUKAI
    , FJ2_AZ.KB_MSGSYUTU AS FJ2_AZ_KB_MSGSYUTU
    , FJ2_AZ.KB_LISTOUT AS FJ2_AZ_KB_LISTOUT
    , FJ2_AZ.KB_REKUSASU AS FJ2_AZ_KB_REKUSASU
    , FJ2_AZ.DD_WARNINGS AS FJ2_AZ_DD_WARNINGS
    , FJ2_AZ.DD_MLSOYUKO AS FJ2_AZ_DD_MLSOYUKO
    , FJ2_AZ.DD_SYSKOSIN AS FJ2_AZ_DD_SYSKOSIN

    -- ■ TBFJ001G（TC05経由）全列
    , FJ1_TC.CD_KAISYA AS FJ1_TC_CD_KAISYA
    , FJ1_TC.NO_SEIRI AS FJ1_TC_NO_SEIRI
    , FJ1_TC.MJ_FRAMEKAT AS FJ1_TC_MJ_FRAMEKAT
    , FJ1_TC.NO_FRAME AS FJ1_TC_NO_FRAME
    , FJ1_TC.NO_KANRI AS FJ1_TC_NO_KANRI
    , FJ1_TC.CD_FLWTENP AS FJ1_TC_CD_FLWTENP
    , FJ1_TC.CD_EIGYUSTA AS FJ1_TC_CD_EIGYUSTA
    , FJ1_TC.CD_VICSEIST AS FJ1_TC_CD_VICSEIST
    , FJ1_TC.KB_HOJYOUMU AS FJ1_TC_KB_HOJYOUMU
    , FJ1_TC.DD_TOURSINS AS FJ1_TC_DD_TOURSINS
    , FJ1_TC.KB_SINCYU AS FJ1_TC_KB_SINCYU
    , FJ1_TC.CD_YOUTO AS FJ1_TC_CD_YOUTO
    , FJ1_TC.KJ_ATUHANME AS FJ1_TC_KJ_ATUHANME
    , FJ1_TC.KB_KOSIN AS FJ1_TC_KB_KOSIN
    , FJ1_TC.KB_MASSYO AS FJ1_TC_KB_MASSYO
    , FJ1_TC.KB_JISSI AS FJ1_TC_KB_JISSI
    , FJ1_TC.CD_JISIHANT AS FJ1_TC_CD_JISIHANT
    , FJ1_TC.CD_JISITENP AS FJ1_TC_CD_JISITENP
    , FJ1_TC.DD_JISIDATE AS FJ1_TC_DD_JISIDATE
    , FJ1_TC.NO_RENRAKU AS FJ1_TC_NO_RENRAKU
    , FJ1_TC.MJ_JISIHANT AS FJ1_TC_MJ_JISIHANT
    , FJ1_TC.KB_DMHENKYA AS FJ1_TC_KB_DMHENKYA
    , FJ1_TC.CD_SVTENPO AS FJ1_TC_CD_SVTENPO
    , FJ1_TC.CD_STAFFTEN AS FJ1_TC_CD_STAFFTEN
    , FJ1_TC.CD_VICSSARV AS FJ1_TC_CD_VICSSARV
    , FJ1_TC.CD_VICSSTAF AS FJ1_TC_CD_VICSSTAF
    , FJ1_TC.MJ_FUKENKET AS FJ1_TC_MJ_FUKENKET
    , FJ1_TC.MJ_SIKUGKET AS FJ1_TC_MJ_SIKUGKET
    , FJ1_TC.MJ_TYUSONKT AS FJ1_TC_MJ_TYUSONKT
    , FJ1_TC.MJ_TYUSAZKT AS FJ1_TC_MJ_TYUSAZKT
    , FJ1_TC.MJ_KOAZAKET AS FJ1_TC_MJ_KOAZAKET
    , FJ1_TC.MJ_TEIMBNKT AS FJ1_TC_MJ_TEIMBNKT
    , FJ1_TC.NO_VICSJYU AS FJ1_TC_NO_VICSJYU
    , FJ1_TC.NO_VICSTOU AS FJ1_TC_NO_VICSTOU
    , FJ1_TC.CD_VICSJYU AS FJ1_TC_CD_VICSJYU
    , FJ1_TC.KJ_VICSNA1 AS FJ1_TC_KJ_VICSNA1
    , FJ1_TC.KJ_VICSNA2 AS FJ1_TC_KJ_VICSNA2
    , FJ1_TC.KJ_VICSJYU1 AS FJ1_TC_KJ_VICSJYU1
    , FJ1_TC.KJ_VICSJYU2 AS FJ1_TC_KJ_VICSJYU2
    , FJ1_TC.CD_SYADBJYS AS FJ1_TC_CD_SYADBJYS
    , FJ1_TC.NO_SYADBPST AS FJ1_TC_NO_SYADBPST
    , FJ1_TC.NO_SYADBTEL AS FJ1_TC_NO_SYADBTEL
    , FJ1_TC.KJ_SYADBJY1 AS FJ1_TC_KJ_SYADBJY1
    , FJ1_TC.KJ_SYADBJY2 AS FJ1_TC_KJ_SYADBJY2
    , FJ1_TC.KJ_SYADBJY3 AS FJ1_TC_KJ_SYADBJY3
    , FJ1_TC.KJ_SYADBOK1 AS FJ1_TC_KJ_SYADBOK1
    , FJ1_TC.KJ_SYADBOK2 AS FJ1_TC_KJ_SYADBOK2
    , FJ1_TC.DD_SYAKOSIN AS FJ1_TC_DD_SYAKOSIN
    , FJ1_TC.KB_HONKJYOT AS FJ1_TC_KB_HONKJYOT
    , FJ1_TC.CD_SIHONJYU AS FJ1_TC_CD_SIHONJYU
    , FJ1_TC.NO_SIHONPST AS FJ1_TC_NO_SIHONPST
    , FJ1_TC.NU_SIHONHUK AS FJ1_TC_NU_SIHONHUK
    , FJ1_TC.NU_SIHONSKG AS FJ1_TC_NU_SIHONSKG
    , FJ1_TC.NU_SIHONTYS AS FJ1_TC_NU_SIHONTYS
    , FJ1_TC.NU_SIHONAZA AS FJ1_TC_NU_SIHONAZA
    , FJ1_TC.NU_SIHONKOA AS FJ1_TC_NU_SIHONKOA
    , FJ1_TC.NU_SIHONTYM AS FJ1_TC_NU_SIHONTYM
    , FJ1_TC.KJ_SIHONJY1 AS FJ1_TC_KJ_SIHONJY1
    , FJ1_TC.KJ_SIHONJY2 AS FJ1_TC_KJ_SIHONJY2
    , FJ1_TC.KJ_TANSTAFF AS FJ1_TC_KJ_TANSTAFF
    , FJ1_TC.KB_SAISIN AS FJ1_TC_KB_SAISIN
    , FJ1_TC.MJ_TORONOHF AS FJ1_TC_MJ_TORONOHF
    , FJ1_TC.MJ_MASSYKBF AS FJ1_TC_MJ_MASSYKBF
    , FJ1_TC.MJ_SYADBJYF AS FJ1_TC_MJ_SYADBJYF
    , FJ1_TC.MJ_SYADBOKF AS FJ1_TC_MJ_SYADBOKF
    , FJ1_TC.MJ_SYADBTEF AS FJ1_TC_MJ_SYADBTEF
    , FJ1_TC.MJ_RISMJSYF AS FJ1_TC_MJ_RISMJSYF
    , FJ1_TC.MJ_RISMSIMF AS FJ1_TC_MJ_RISMSIMF
    , FJ1_TC.MJ_HONKJYF AS FJ1_TC_MJ_HONKJYF
    , FJ1_TC.MJ_OKAYKOFL AS FJ1_TC_MJ_OKAYKOFL
    , FJ1_TC.MJ_TTPJIPRF AS FJ1_TC_MJ_TTPJIPRF
    , FJ1_TC.KB_DMPRINT AS FJ1_TC_KB_DMPRINT
    , FJ1_TC.KB_DMSOUFU AS FJ1_TC_KB_DMSOUFU
    , FJ1_TC.CD_DMSOUTEN AS FJ1_TC_CD_DMSOUTEN
    , FJ1_TC.KB_LPRYOUHI AS FJ1_TC_KB_LPRYOUHI
    , FJ1_TC.SU_TOTALANK AS FJ1_TC_SU_TOTALANK
    , FJ1_TC.NO_SSEIRI1 AS FJ1_TC_NO_SSEIRI1
    , FJ1_TC.KB_SJISSI1 AS FJ1_TC_KB_SJISSI1
    , FJ1_TC.NO_SSEIRI2 AS FJ1_TC_NO_SSEIRI2
    , FJ1_TC.KB_SJISSI2 AS FJ1_TC_KB_SJISSI2
    , FJ1_TC.NO_SSEIRI3 AS FJ1_TC_NO_SSEIRI3
    , FJ1_TC.KB_SJISSI3 AS FJ1_TC_KB_SJISSI3
    , FJ1_TC.NO_SSEIRI4 AS FJ1_TC_NO_SSEIRI4
    , FJ1_TC.KB_SJISSI4 AS FJ1_TC_KB_SJISSI4
    , FJ1_TC.NO_SSEIRI5 AS FJ1_TC_NO_SSEIRI5
    , FJ1_TC.KB_SJISSI5 AS FJ1_TC_KB_SJISSI5
    , FJ1_TC.NO_SSEIRI6 AS FJ1_TC_NO_SSEIRI6
    , FJ1_TC.KB_SJISSI6 AS FJ1_TC_KB_SJISSI6
    , FJ1_TC.NO_SSEIRI7 AS FJ1_TC_NO_SSEIRI7
    , FJ1_TC.KB_SJISSI7 AS FJ1_TC_KB_SJISSI7
    , FJ1_TC.NO_SSEIRI8 AS FJ1_TC_NO_SSEIRI8
    , FJ1_TC.KB_SJISSI8 AS FJ1_TC_KB_SJISSI8
    , FJ1_TC.NO_SSEIRI9 AS FJ1_TC_NO_SSEIRI9
    , FJ1_TC.KB_SJISSI9 AS FJ1_TC_KB_SJISSI9
    , FJ1_TC.NO_SSEIRI10 AS FJ1_TC_NO_SSEIRI10
    , FJ1_TC.KB_SJISSI10 AS FJ1_TC_KB_SJISSI10
    , FJ1_TC.DD_SYSKOSIN AS FJ1_TC_DD_SYSKOSIN

    -- ■ TBFJ002G（TC05経由）全列
    , FJ2_TC.CD_KAISYA AS FJ2_TC_CD_KAISYA
    , FJ2_TC.NO_SEIRI AS FJ2_TC_NO_SEIRI
    , FJ2_TC.NO_TOGOSEI AS FJ2_TC_NO_TOGOSEI
    , FJ2_TC.KJ_RECALLME AS FJ2_TC_KJ_RECALLME
    , FJ2_TC.DD_RECALLST AS FJ2_TC_DD_RECALLST
    , FJ2_TC.KB_SASIDASI AS FJ2_TC_KB_SASIDASI
    , FJ2_TC.KB_FLWTENP AS FJ2_TC_KB_FLWTENP
    , FJ2_TC.NO_HONBUPST AS FJ2_TC_NO_HONBUPST
    , FJ2_TC.KJ_HONBUJYU AS FJ2_TC_KJ_HONBUJYU
    , FJ2_TC.KJ_KAISYA AS FJ2_TC_KJ_KAISYA
    , FJ2_TC.NO_HONBUTEL AS FJ2_TC_NO_HONBUTEL
    , FJ2_TC.NO_KARISEI AS FJ2_TC_NO_KARISEI
    , FJ2_TC.DD_RECALLDT AS FJ2_TC_DD_RECALLDT
    , FJ2_TC.KB_SISAUMU AS FJ2_TC_KB_SISAUMU
    , FJ2_TC.MJ_YUSENJYU AS FJ2_TC_MJ_YUSENJYU
    , FJ2_TC.KB_KOUKAI AS FJ2_TC_KB_KOUKAI
    , FJ2_TC.KB_MSGSYUTU AS FJ2_TC_KB_MSGSYUTU
    , FJ2_TC.KB_LISTOUT AS FJ2_TC_KB_LISTOUT
    , FJ2_TC.KB_REKUSASU AS FJ2_TC_KB_REKUSASU
    , FJ2_TC.DD_WARNINGS AS FJ2_TC_DD_WARNINGS
    , FJ2_TC.DD_MLSOYUKO AS FJ2_TC_DD_MLSOYUKO
    , FJ2_TC.DD_SYSKOSIN AS FJ2_TC_DD_SYSKOSIN

FROM CUST

    -- ━━ TBAZ000M：顧客基本（ai客）━━
    LEFT JOIN TBAZ000M AZ0
        ON  AZ0.CD_KAISYA = CUST.CD_KAISYA
        AND AZ0.CD_OKYAKU = CUST.CD_OKYAKU

    -- ━━ TBAZ001M：顧客属性 ━━
    LEFT JOIN TBAZ001M AZ1
        ON  AZ1.CD_KAISYA = CUST.CD_KAISYA
        AND AZ1.CD_OKYAKU = CUST.CD_OKYAKU

    -- ━━ TBAZ015M：顧客補足 ━━
    LEFT JOIN TBAZ015M AZ15
        ON  AZ15.CD_KAISYA = CUST.CD_KAISYA
        AND AZ15.CD_OKYAKU = CUST.CD_OKYAKU

    -- ━━ TBAZ017M：車両基本（当該顧客かつ予約に紐づく車両キーに限定）━━
    LEFT JOIN TBAZ017M AZ17
        ON  AZ17.CD_KAISYA = CUST.CD_KAISYA
        AND AZ17.CD_OKYAKU = CUST.CD_OKYAKU
        AND (AZ17.CD_KAISYA, AZ17.CD_OKYAKU, AZ17.CD_NORIKUSI, AZ17.KB_NOSYASYU, AZ17.CD_NOGYOTAI, AZ17.NO_NOSEIRI)
            IN (<vehicleSearchCondition>)

    -- ━━ TBAZ018M：車両名義 ━━
    LEFT JOIN TBAZ018M AZ18
        ON  AZ18.CD_KAISYA   = AZ17.CD_KAISYA
        AND AZ18.CD_OKYAKU   = AZ17.CD_OKYAKU
        AND AZ18.CD_NORIKUSI = AZ17.CD_NORIKUSI
        AND AZ18.KB_NOSYASYU = AZ17.KB_NOSYASYU
        AND AZ18.CD_NOGYOTAI = AZ17.CD_NOGYOTAI
        AND AZ18.NO_NOSEIRI  = AZ17.NO_NOSEIRI

    -- ━━ TBAZ020M：車両メモ ━━
    LEFT JOIN TBAZ020M AZ20
        ON  AZ20.CD_KAISYA   = AZ17.CD_KAISYA
        AND AZ20.CD_OKYAKU   = AZ17.CD_OKYAKU
        AND AZ20.CD_NORIKUSI = AZ17.CD_NORIKUSI
        AND AZ20.KB_NOSYASYU = AZ17.KB_NOSYASYU
        AND AZ20.CD_NOGYOTAI = AZ17.CD_NOGYOTAI
        AND AZ20.NO_NOSEIRI  = AZ17.NO_NOSEIRI

    -- ━━ TBTEC04G：TECシステム顧客基本（J客）━━
    LEFT JOIN TBTEC04G TC04
        ON  TC04.CD_KAISYA = CUST.CD_KAISYA
        AND TC04.CD_OKYAKU = CUST.CD_OKYAKU

    -- ━━ TBTEC08G：TECシステム顧客属性 ━━
    LEFT JOIN TBTEC08G TC08
        ON  TC08.CD_KAISYA = CUST.CD_KAISYA
        AND TC08.CD_OKYAKU = CUST.CD_OKYAKU

    -- ━━ TBTEC13G：TECシステム顧客補足 ━━
    LEFT JOIN TBTEC13G TC13
        ON  TC13.CD_KAISYA = CUST.CD_KAISYA
        AND TC13.CD_OKYAKU = CUST.CD_OKYAKU

    -- ━━ TBTEC05G：TECシステム車両基本（当該顧客かつ予約に紐づく車両キーに限定）━━
    LEFT JOIN TBTEC05G TC05
        ON  TC05.CD_KAISYA = CUST.CD_KAISYA
        AND TC05.CD_OKYAKU = CUST.CD_OKYAKU
        AND (TC05.CD_KAISYA, TC05.CD_OKYAKU, TC05.CD_NORIKUSI, TC05.KB_NOSYASYU, TC05.CD_NOGYOTAI, TC05.NO_NOSEIRI)
            IN (<vehicleSearchCondition>)

    -- ━━ TBTEC12G：TECシステム車両メモ ━━
    LEFT JOIN TBTEC12G TC12
        ON  TC12.CD_KAISYA   = TC05.CD_KAISYA
        AND TC12.CD_OKYAKU   = TC05.CD_OKYAKU
        AND TC12.CD_NORIKUSI = TC05.CD_NORIKUSI
        AND TC12.KB_NOSYASYU = TC05.KB_NOSYASYU
        AND TC12.CD_NOGYOTAI = TC05.CD_NOGYOTAI
        AND TC12.NO_NOSEIRI  = TC05.NO_NOSEIRI

    -- ━━ TBFJ001G：リコール案件（AZ17経由）※桁数差をSUBSTRで調整 ━━
    LEFT JOIN TBFJ001G FJ1_AZ
        ON  FJ1_AZ.CD_KAISYA   = AZ17.CD_KAISYA
        AND FJ1_AZ.MJ_FRAMEKAT = SUBSTR(AZ17.MJ_FRAMEKAT, 1, 6)
        AND FJ1_AZ.NO_FRAME    = SUBSTR(AZ17.NO_FRAME, 3)

    -- ━━ TBFJ002G：リコール詳細（AZ17経由）━━
    LEFT JOIN TBFJ002G FJ2_AZ
        ON  FJ2_AZ.CD_KAISYA = FJ1_AZ.CD_KAISYA
        AND FJ2_AZ.NO_SEIRI  = FJ1_AZ.NO_SEIRI

    -- ━━ TBFJ001G：リコール案件（TC05経由）※桁数差をSUBSTRで調整 ━━
    LEFT JOIN TBFJ001G FJ1_TC
        ON  FJ1_TC.CD_KAISYA   = TC05.CD_KAISYA
        AND FJ1_TC.MJ_FRAMEKAT = SUBSTR(TC05.MJ_FRAMEKAT, 1, 6)
        AND FJ1_TC.NO_FRAME    = SUBSTR(TC05.NO_FRAME, 3)

    -- ━━ TBFJ002G：リコール詳細（TC05経由）━━
    LEFT JOIN TBFJ002G FJ2_TC
        ON  FJ2_TC.CD_KAISYA = FJ1_TC.CD_KAISYA
        AND FJ2_TC.NO_SEIRI  = FJ1_TC.NO_SEIRI

ORDER BY
    COALESCE(AZ0.DT_KOSIN, TC04.DT_KOSIN)";

            return template
                .Replace("<customerSearchCondition>", customerSearchCondition)
                .Replace("<vehicleSearchCondition>", vehicleSearchCondition);
        }

        // =====================================================================
        //  SQL②：TBAZ006M（担当者）
        // =====================================================================

        private void ExecuteHaramochiSql2(string customerSearchCondition)
        {
            string sql = BuildHaramochiSql2(customerSearchCondition);
            DataTable dt = GetFuriwakeData(sql).GetAwaiter().GetResult();
            string hanbaitenCd = this.HanbaitenCd;

            foreach (DataRow row in dt.Rows)
            {
                var dict = HaramochiRowToDict(row);
                MergeHaramochiExtracted(dict, "TBAZ006M", "TBAZ006M", hanbaitenCd);
            }
        }

        private string BuildHaramochiSql2(string customerSearchCondition)
        {
            string template = @"SELECT
      AZ6.CD_KAISYA AS TBAZ006M_CD_KAISYA
    , AZ6.CD_OKYAKU AS TBAZ006M_CD_OKYAKU
    , AZ6.KB_TANTOBUN AS TBAZ006M_KB_TANTOBUN
    , AZ6.CD_STAFFTEN AS TBAZ006M_CD_STAFFTEN
    , AZ6.CD_STAFF AS TBAZ006M_CD_STAFF
    , AZ6.CD_SVTENPO AS TBAZ006M_CD_SVTENPO
    , AZ6.DT_KOSIN AS TBAZ006M_DT_KOSIN
FROM TBAZ006M AZ6
WHERE
    (AZ6.CD_KAISYA, AZ6.CD_OKYAKU) IN (<customerSearchCondition>)
ORDER BY
    AZ6.DT_KOSIN";

            return template.Replace("<customerSearchCondition>", customerSearchCondition);
        }

        // =====================================================================
        //  SQL③：TBAZ016M（家族情報）
        // =====================================================================

        private void ExecuteHaramochiSql3(string customerSearchCondition)
        {
            string sql = BuildHaramochiSql3(customerSearchCondition);
            DataTable dt = GetFuriwakeData(sql).GetAwaiter().GetResult();
            string hanbaitenCd = this.HanbaitenCd;

            foreach (DataRow row in dt.Rows)
            {
                var dict = HaramochiRowToDict(row);
                MergeHaramochiExtracted(dict, "TBAZ016M", "TBAZ016M", hanbaitenCd);
            }
        }

        private string BuildHaramochiSql3(string customerSearchCondition)
        {
            string template = @"SELECT
      AZ16.CD_KAISYA AS TBAZ016M_CD_KAISYA
    , AZ16.CD_OKYAKU AS TBAZ016M_CD_OKYAKU
    , AZ16.NO_TABLE AS TBAZ016M_NO_TABLE
    , AZ16.KJ_SEIMEI AS TBAZ016M_KJ_SEIMEI
    , AZ16.DD_SEINEN AS TBAZ016M_DD_SEINEN
    , AZ16.CD_ZOKUGARA AS TBAZ016M_CD_ZOKUGARA
    , AZ16.KB_MENKYOUM AS TBAZ016M_KB_MENKYOUM
    , AZ16.KB_SYOKUUMU AS TBAZ016M_KB_SYOKUUMU
    , AZ16.DT_KOSIN AS TBAZ016M_DT_KOSIN
FROM TBAZ016M AZ16
WHERE
    (AZ16.CD_KAISYA, AZ16.CD_OKYAKU) IN (<customerSearchCondition>)
ORDER BY
    AZ16.DT_KOSIN";

            return template.Replace("<customerSearchCondition>", customerSearchCondition);
        }

        // =====================================================================
        //  SQL④：TBTEC10G（家族情報）
        // =====================================================================

        private void ExecuteHaramochiSql4(string customerSearchCondition)
        {
            string sql = BuildHaramochiSql4(customerSearchCondition);
            DataTable dt = GetFuriwakeData(sql).GetAwaiter().GetResult();
            string hanbaitenCd = this.HanbaitenCd;

            foreach (DataRow row in dt.Rows)
            {
                var dict = HaramochiRowToDict(row);
                MergeHaramochiExtracted(dict, "TBTEC10G", "TBTEC10G", hanbaitenCd);
            }
        }

        private string BuildHaramochiSql4(string customerSearchCondition)
        {
            string template = @"SELECT
      TC10.CD_KAISYA AS TBTEC10G_CD_KAISYA
    , TC10.CD_OKYAKU AS TBTEC10G_CD_OKYAKU
    , TC10.NO_TABLE AS TBTEC10G_NO_TABLE
    , TC10.KJ_SEIMEI AS TBTEC10G_KJ_SEIMEI
    , TC10.DD_SEINEN AS TBTEC10G_DD_SEINEN
    , TC10.CD_ZOKUGARA AS TBTEC10G_CD_ZOKUGARA
    , TC10.KB_MENKYOUM AS TBTEC10G_KB_MENKYOUM
    , TC10.KB_SYOKUUMU AS TBTEC10G_KB_SYOKUUMU
    , TC10.CD_KYUOKYAK AS TBTEC10G_CD_KYUOKYAK
    , TC10.MJ_NAYOMASY AS TBTEC10G_MJ_NAYOMASY
    , TC10.DT_SAKUSEI AS TBTEC10G_DT_SAKUSEI
    , TC10.DT_KOSIN AS TBTEC10G_DT_KOSIN
    , TC10.CD_SKSISYA AS TBTEC10G_CD_SKSISYA
    , TC10.CD_KSNSYA AS TBTEC10G_CD_KSNSYA
    , TC10.CD_SKSIAPP AS TBTEC10G_CD_SKSIAPP
    , TC10.CD_KSNAPP AS TBTEC10G_CD_KSNAPP
FROM TBTEC10G TC10
WHERE
    (TC10.CD_KAISYA, TC10.CD_OKYAKU) IN (<customerSearchCondition>)
ORDER BY
    TC10.DT_KOSIN";

            return template.Replace("<customerSearchCondition>", customerSearchCondition);
        }

        // =====================================================================
        //  SQL⑤：TBTEC00G（顧客重要メモ）
        // =====================================================================

        private void ExecuteHaramochiSql5(string customerSearchCondition)
        {
            string sql = BuildHaramochiSql5(customerSearchCondition);
            DataTable dt = GetFuriwakeData(sql).GetAwaiter().GetResult();
            string hanbaitenCd = this.HanbaitenCd;

            foreach (DataRow row in dt.Rows)
            {
                var dict = HaramochiRowToDict(row);
                MergeHaramochiExtracted(dict, "TBTEC00G", "TBTEC00G", hanbaitenCd);
            }
        }

        private string BuildHaramochiSql5(string customerSearchCondition)
        {
            string template = @"SELECT
      TC00.CD_KAISYA AS TBTEC00G_CD_KAISYA
    , TC00.CD_OKYAKU AS TBTEC00G_CD_OKYAKU
    , TC00.CD_ZYUYOMEM AS TBTEC00G_CD_ZYUYOMEM
    , TC00.MJ_ZYUYOMEM AS TBTEC00G_MJ_ZYUYOMEM
    , TC00.DD_JYMTKYMD AS TBTEC00G_DD_JYMTKYMD
    , TC00.TM_SAKUSEI AS TBTEC00G_TM_SAKUSEI
    , TC00.CD_WRITESTF AS TBTEC00G_CD_WRITESTF
    , TC00.CD_KYUOKYAK AS TBTEC00G_CD_KYUOKYAK
    , TC00.MJ_NAYOMASY AS TBTEC00G_MJ_NAYOMASY
    , TC00.DT_SAKUSEI AS TBTEC00G_DT_SAKUSEI
    , TC00.DT_KOSIN AS TBTEC00G_DT_KOSIN
    , TC00.CD_SKSISYA AS TBTEC00G_CD_SKSISYA
    , TC00.CD_KSNSYA AS TBTEC00G_CD_KSNSYA
    , TC00.CD_SKSIAPP AS TBTEC00G_CD_SKSIAPP
    , TC00.CD_KSNAPP AS TBTEC00G_CD_KSNAPP
FROM TBTEC00G TC00
WHERE
    (TC00.CD_KAISYA, TC00.CD_OKYAKU) IN (<customerSearchCondition>)
ORDER BY
    TC00.DT_KOSIN";

            return template.Replace("<customerSearchCondition>", customerSearchCondition);
        }

        // =====================================================================
        //  SQL⑥：TBTLC41G（車両重要メモ）※CD_OKYAKU列が無いため車両キーのみで絞込む
        // =====================================================================

        private void ExecuteHaramochiSql6(string vehicleSearchConditionNoOkyaku)
        {
            string sql = BuildHaramochiSql6(vehicleSearchConditionNoOkyaku);
            DataTable dt = GetFuriwakeData(sql).GetAwaiter().GetResult();
            string hanbaitenCd = this.HanbaitenCd;

            foreach (DataRow row in dt.Rows)
            {
                var dict = HaramochiRowToDict(row);
                MergeHaramochiExtracted(dict, "TBTLC41G", "TBTLC41G", hanbaitenCd);
            }
        }

        private string BuildHaramochiSql6(string vehicleSearchConditionNoOkyaku)
        {
            string template = @"SELECT
      TLC.CD_KAISYA AS TBTLC41G_CD_KAISYA
    , TLC.CD_NORIKUSI AS TBTLC41G_CD_NORIKUSI
    , TLC.KB_NOSYASYU AS TBTLC41G_KB_NOSYASYU
    , TLC.CD_NOGYOTAI AS TBTLC41G_CD_NOGYOTAI
    , TLC.NO_NOSEIRI AS TBTLC41G_NO_NOSEIRI
    , TLC.CD_ZYUYOMEM AS TBTLC41G_CD_ZYUYOMEM
    , TLC.MJ_ZYUYOMEM AS TBTLC41G_MJ_ZYUYOMEM
    , TLC.DD_JYMTKYMD AS TBTLC41G_DD_JYMTKYMD
    , TLC.TM_SAKUSEI AS TBTLC41G_TM_SAKUSEI
    , TLC.CD_WRITESTF AS TBTLC41G_CD_WRITESTF
    , TLC.DT_SAKUSEI AS TBTLC41G_DT_SAKUSEI
    , TLC.DT_KOSIN AS TBTLC41G_DT_KOSIN
    , TLC.CD_SKSISYA AS TBTLC41G_CD_SKSISYA
    , TLC.CD_KSNSYA AS TBTLC41G_CD_KSNSYA
    , TLC.CD_SKSIAPP AS TBTLC41G_CD_SKSIAPP
    , TLC.CD_KSNAPP AS TBTLC41G_CD_KSNAPP
FROM TBTLC41G TLC
WHERE
    (TLC.CD_KAISYA, TLC.CD_NORIKUSI, TLC.KB_NOSYASYU, TLC.CD_NOGYOTAI, TLC.NO_NOSEIRI)
    IN (<vehicleSearchConditionNoOkyaku>)
ORDER BY
    TLC.DT_KOSIN";

            return template.Replace("<vehicleSearchConditionNoOkyaku>", vehicleSearchConditionNoOkyaku);
        }

        // =====================================================================
        //  SQL⑦：TBAZ086M（ＣＰＯ情報ＤＢ）
        // =====================================================================

        private void ExecuteHaramochiSql7(string vehicleSearchConditionWithOkyaku)
        {
            string sql = BuildHaramochiSql7(vehicleSearchConditionWithOkyaku);
            DataTable dt = GetFuriwakeData(sql).GetAwaiter().GetResult();
            string hanbaitenCd = this.HanbaitenCd;

            foreach (DataRow row in dt.Rows)
            {
                var dict = HaramochiRowToDict(row);
                MergeHaramochiExtracted(dict, "TBAZ086M", "TBAZ086M", hanbaitenCd);
            }
        }

        private string BuildHaramochiSql7(string vehicleSearchConditionWithOkyaku)
        {
            string template = @"SELECT
      AZ86.CD_KAISYA AS TBAZ086M_CD_KAISYA
    , AZ86.CD_OKYAKU AS TBAZ086M_CD_OKYAKU
    , AZ86.CD_NORIKUSI AS TBAZ086M_CD_NORIKUSI
    , AZ86.KB_NOSYASYU AS TBAZ086M_KB_NOSYASYU
    , AZ86.CD_NOGYOTAI AS TBAZ086M_CD_NOGYOTAI
    , AZ86.NO_NOSEIRI AS TBAZ086M_NO_NOSEIRI
    , AZ86.NO_CYUMON AS TBAZ086M_NO_CYUMON
    , AZ86.DD_CPOKISAN AS TBAZ086M_DD_CPOKISAN
    , AZ86.CD_URITENPO AS TBAZ086M_CD_URITENPO
    , AZ86.CD_21SYAMEI AS TBAZ086M_CD_21SYAMEI
    , AZ86.MJ_FRAMEKAT AS TBAZ086M_MJ_FRAMEKAT
    , AZ86.NO_FRAME AS TBAZ086M_NO_FRAME
    , AZ86.DT_KOSIN AS TBAZ086M_DT_KOSIN
    , AZ86.DD_CPOMPCYU AS TBAZ086M_DD_CPOMPCYU
FROM TBAZ086M AZ86
WHERE
    (AZ86.CD_KAISYA, AZ86.CD_OKYAKU, AZ86.CD_NORIKUSI, AZ86.KB_NOSYASYU, AZ86.CD_NOGYOTAI, AZ86.NO_NOSEIRI)
    IN (<vehicleSearchConditionWithOkyaku>)
ORDER BY
    AZ86.DT_KOSIN";

            return template.Replace("<vehicleSearchConditionWithOkyaku>", vehicleSearchConditionWithOkyaku);
        }

        // =====================================================================
        //  SQL⑧：TBFY205M（定期点検）
        //  TBAZ017M/TBTEC05G → TBFJ001G(SUBSTRで桁数調整) → TBFY205M の経路で取得し、
        //  AZ17経由・TC05経由をUNIONしてDISTINCTで重複を排除する（1車両で複数行想定）。
        // =====================================================================

        private void ExecuteHaramochiSql8(string vehicleSearchConditionWithOkyaku)
        {
            string sql = BuildHaramochiSql8(vehicleSearchConditionWithOkyaku);
            DataTable dt = GetFuriwakeData(sql).GetAwaiter().GetResult();
            string hanbaitenCd = this.HanbaitenCd;

            foreach (DataRow row in dt.Rows)
            {
                var dict = HaramochiRowToDict(row);
                MergeHaramochiExtracted(dict, "TBFY205M", "TBFY205M", hanbaitenCd);
            }
        }

        private string BuildHaramochiSql8(string vehicleSearchConditionWithOkyaku)
        {
            string template = @"SELECT DISTINCT
      FY2.CD_KAISYA AS TBFY205M_CD_KAISYA
    , FY2.NO_SEIRI AS TBFY205M_NO_SEIRI
    , FY2.KB_SIHARAI AS TBFY205M_KB_SIHARAI
    , FY2.MJ_FRAMEKAT AS TBFY205M_MJ_FRAMEKAT
    , FY2.KJ_RECALLME AS TBFY205M_KJ_RECALLME
    , FY2.DD_TEKKIKST AS TBFY205M_DD_TEKKIKST
    , FY2.DD_TEKKIKED AS TBFY205M_DD_TEKKIKED
    , FY2.NU_HOSJIKIN AS TBFY205M_NU_HOSJIKIN
    , FY2.SU_TUKIKR1 AS TBFY205M_SU_TUKIKR1
    , FY2.SU_TUKIMD1 AS TBFY205M_SU_TUKIMD1
    , FY2.NU_SOKOKKR1 AS TBFY205M_NU_SOKOKKR1
    , FY2.NU_SOKOKMD1 AS TBFY205M_NU_SOKOKMD1
    , FY2.DD_TEKKIKS2 AS TBFY205M_DD_TEKKIKS2
    , FY2.DD_TEKKIKE2 AS TBFY205M_DD_TEKKIKE2
    , FY2.NU_HOSJIKIG AS TBFY205M_NU_HOSJIKIG
    , FY2.SU_TUKIKR2 AS TBFY205M_SU_TUKIKR2
    , FY2.SU_TUKIMD2 AS TBFY205M_SU_TUKIMD2
    , FY2.NU_SOKOKKR2 AS TBFY205M_NU_SOKOKKR2
    , FY2.NU_SOKOKMD2 AS TBFY205M_NU_SOKOKMD2
    , FY2.DD_TEKKIKS3 AS TBFY205M_DD_TEKKIKS3
    , FY2.DD_TEKKIKE3 AS TBFY205M_DD_TEKKIKE3
    , FY2.KI_GIJYUTU3 AS TBFY205M_KI_GIJYUTU3
    , FY2.SU_TUKIKR3 AS TBFY205M_SU_TUKIKR3
    , FY2.SU_TUKIMD3 AS TBFY205M_SU_TUKIMD3
    , FY2.NU_SOKOKKR3 AS TBFY205M_NU_SOKOKKR3
    , FY2.NU_SOKOKMD3 AS TBFY205M_NU_SOKOKMD3
    , FY2.KB_KOUKAI AS TBFY205M_KB_KOUKAI
    , FY2.KJ_GENSYO AS TBFY205M_KJ_GENSYO
    , FY2.TM_MINSAGYO AS TBFY205M_TM_MINSAGYO
    , FY2.TM_MAXSAGYO AS TBFY205M_TM_MAXSAGYO
    , FY2.NO_KARISEI AS TBFY205M_NO_KARISEI
    , FY2.KJ_SAGYNAI1 AS TBFY205M_KJ_SAGYNAI1
    , FY2.KJ_SAGYNAI2 AS TBFY205M_KJ_SAGYNAI2
    , FY2.KJ_SAGYNAI3 AS TBFY205M_KJ_SAGYNAI3
    , FY2.DD_WARNINGS AS TBFY205M_DD_WARNINGS
    , FY2.DD_PRINTSTR AS TBFY205M_DD_PRINTSTR
    , FY2.DD_SAISINUP AS TBFY205M_DD_SAISINUP
FROM TBAZ017M AZ17
    JOIN TBFJ001G FJ1
        ON  FJ1.CD_KAISYA   = AZ17.CD_KAISYA
        AND FJ1.MJ_FRAMEKAT = SUBSTR(AZ17.MJ_FRAMEKAT, 1, 6)
        AND FJ1.NO_FRAME    = SUBSTR(AZ17.NO_FRAME, 3)
    JOIN TBFY205M FY2
        ON  FY2.CD_KAISYA   = FJ1.CD_KAISYA
        AND FY2.NO_SEIRI    = FJ1.NO_SEIRI
        AND FY2.MJ_FRAMEKAT = FJ1.MJ_FRAMEKAT
WHERE
    (AZ17.CD_KAISYA, AZ17.CD_OKYAKU, AZ17.CD_NORIKUSI, AZ17.KB_NOSYASYU, AZ17.CD_NOGYOTAI, AZ17.NO_NOSEIRI)
    IN (<vehicleSearchConditionWithOkyaku>)

UNION

SELECT DISTINCT
      FY2.CD_KAISYA AS TBFY205M_CD_KAISYA
    , FY2.NO_SEIRI AS TBFY205M_NO_SEIRI
    , FY2.KB_SIHARAI AS TBFY205M_KB_SIHARAI
    , FY2.MJ_FRAMEKAT AS TBFY205M_MJ_FRAMEKAT
    , FY2.KJ_RECALLME AS TBFY205M_KJ_RECALLME
    , FY2.DD_TEKKIKST AS TBFY205M_DD_TEKKIKST
    , FY2.DD_TEKKIKED AS TBFY205M_DD_TEKKIKED
    , FY2.NU_HOSJIKIN AS TBFY205M_NU_HOSJIKIN
    , FY2.SU_TUKIKR1 AS TBFY205M_SU_TUKIKR1
    , FY2.SU_TUKIMD1 AS TBFY205M_SU_TUKIMD1
    , FY2.NU_SOKOKKR1 AS TBFY205M_NU_SOKOKKR1
    , FY2.NU_SOKOKMD1 AS TBFY205M_NU_SOKOKMD1
    , FY2.DD_TEKKIKS2 AS TBFY205M_DD_TEKKIKS2
    , FY2.DD_TEKKIKE2 AS TBFY205M_DD_TEKKIKE2
    , FY2.NU_HOSJIKIG AS TBFY205M_NU_HOSJIKIG
    , FY2.SU_TUKIKR2 AS TBFY205M_SU_TUKIKR2
    , FY2.SU_TUKIMD2 AS TBFY205M_SU_TUKIMD2
    , FY2.NU_SOKOKKR2 AS TBFY205M_NU_SOKOKKR2
    , FY2.NU_SOKOKMD2 AS TBFY205M_NU_SOKOKMD2
    , FY2.DD_TEKKIKS3 AS TBFY205M_DD_TEKKIKS3
    , FY2.DD_TEKKIKE3 AS TBFY205M_DD_TEKKIKE3
    , FY2.KI_GIJYUTU3 AS TBFY205M_KI_GIJYUTU3
    , FY2.SU_TUKIKR3 AS TBFY205M_SU_TUKIKR3
    , FY2.SU_TUKIMD3 AS TBFY205M_SU_TUKIMD3
    , FY2.NU_SOKOKKR3 AS TBFY205M_NU_SOKOKKR3
    , FY2.NU_SOKOKMD3 AS TBFY205M_NU_SOKOKMD3
    , FY2.KB_KOUKAI AS TBFY205M_KB_KOUKAI
    , FY2.KJ_GENSYO AS TBFY205M_KJ_GENSYO
    , FY2.TM_MINSAGYO AS TBFY205M_TM_MINSAGYO
    , FY2.TM_MAXSAGYO AS TBFY205M_TM_MAXSAGYO
    , FY2.NO_KARISEI AS TBFY205M_NO_KARISEI
    , FY2.KJ_SAGYNAI1 AS TBFY205M_KJ_SAGYNAI1
    , FY2.KJ_SAGYNAI2 AS TBFY205M_KJ_SAGYNAI2
    , FY2.KJ_SAGYNAI3 AS TBFY205M_KJ_SAGYNAI3
    , FY2.DD_WARNINGS AS TBFY205M_DD_WARNINGS
    , FY2.DD_PRINTSTR AS TBFY205M_DD_PRINTSTR
    , FY2.DD_SAISINUP AS TBFY205M_DD_SAISINUP
FROM TBTEC05G TC05
    JOIN TBFJ001G FJ1
        ON  FJ1.CD_KAISYA   = TC05.CD_KAISYA
        AND FJ1.MJ_FRAMEKAT = SUBSTR(TC05.MJ_FRAMEKAT, 1, 6)
        AND FJ1.NO_FRAME    = SUBSTR(TC05.NO_FRAME, 3)
    JOIN TBFY205M FY2
        ON  FY2.CD_KAISYA   = FJ1.CD_KAISYA
        AND FY2.NO_SEIRI    = FJ1.NO_SEIRI
        AND FY2.MJ_FRAMEKAT = FJ1.MJ_FRAMEKAT
WHERE
    (TC05.CD_KAISYA, TC05.CD_OKYAKU, TC05.CD_NORIKUSI, TC05.KB_NOSYASYU, TC05.CD_NOGYOTAI, TC05.NO_NOSEIRI)
    IN (<vehicleSearchConditionWithOkyaku>)
ORDER BY
    TBFY205M_DD_SAISINUP";

            return template.Replace("<vehicleSearchConditionWithOkyaku>", vehicleSearchConditionWithOkyaku);
        }

        // =====================================================================
        //  共通ヘルパー（DataRow→Dictionary変換、MERGE生成・実行）
        // =====================================================================

        /// <summary>
        /// ふりわけくんAPIの取得結果(DataRow)を「エイリアス付き列名(大文字)→値」のディクショナリに変換する。
        /// </summary>
        private Dictionary<string, string> HaramochiRowToDict(DataRow row)
        {
            var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (DataColumn col in row.Table.Columns)
            {
                object val = row[col];
                dict[col.ColumnName.ToUpperInvariant()] = (val == null || val == DBNull.Value) ? null : val.ToString();
            }
            return dict;
        }

        /// <summary>
        /// 1行分の全カラムデータから、指定プレフィックスに対応する列を抽出する。
        /// 例: prefix="TBAZ000M" のとき "TBAZ000M_CD_KAISYA" → キー "CD_KAISYA" で返す。
        /// </summary>
        private Dictionary<string, string> HaramochiExtractColumnsForPrefix(Dictionary<string, string> allColumns, string prefix)
        {
            var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (allColumns == null || string.IsNullOrWhiteSpace(prefix))
            {
                return result;
            }

            string searchPrefix = prefix.ToUpperInvariant() + "_";
            foreach (var kv in allColumns)
            {
                if (kv.Key.StartsWith(searchPrefix, StringComparison.Ordinal))
                {
                    string colName = kv.Key.Substring(searchPrefix.Length);
                    result[colName] = kv.Value;
                }
            }
            return result;
        }

        /// <summary>
        /// 行データから指定プレフィックスの列を抽出し、CD_HANBAITEN等を付与したうえでMERGEする。
        /// </summary>
        /// <param name="row">1行分の全カラムデータ</param>
        /// <param name="tableName">MERGE対象の腹持ちテーブル名</param>
        /// <param name="prefix">SQLエイリアスのプレフィックス（テーブル名と異なる場合がある：例 FJ1_AZ）</param>
        /// <param name="hanbaitenCd">販売店コード</param>
        private void MergeHaramochiExtracted(Dictionary<string, string> row, string tableName, string prefix, string hanbaitenCd)
        {
            var cols = HaramochiExtractColumnsForPrefix(row, prefix);
            if (cols.Count == 0)
            {
                return;
            }

            cols["CD_HANBAITEN"] = hanbaitenCd;
            if (HaramochiTableDateCols.ContainsKey(tableName))
            {
                // TM_JIKKOU/TM_TORIKOMIは常にSYSDATEを設定する（BuildHaramochiLiteralで解決）
                cols["TM_JIKKOU"] = null;
                cols["TM_TORIKOMI"] = null;
            }
            MergeHaramochiTable(tableName, cols);
        }

        /// <summary>
        /// 腹持ちテーブルへのMERGE処理。PKが1つでもNULLの場合は更新対象外としてスキップする。
        /// </summary>
        private void MergeHaramochiTable(string tableName, Dictionary<string, string> colValues)
        {
            if (colValues == null || colValues.Count == 0)
            {
                return;
            }

            if (!HaramochiTablePKs.ContainsKey(tableName))
            {
                Log.Error(string.Format("MergeHaramochiTable: テーブルメタデータ未定義 [{0}]", tableName));
                return;
            }

            foreach (string pk in HaramochiTablePKs[tableName])
            {
                string pkVal;
                if (!colValues.TryGetValue(pk, out pkVal) || pkVal == null)
                {
                    // 対応するJOIN元データが存在しない（LEFT JOIN不一致）行はスキップする
                    return;
                }
            }

            string sql = BuildHaramochiMergeSql(tableName, colValues);
            ExecuteHaramochiMergeSql(sql);
        }

        /// <summary>
        /// 指定テーブルへの MERGE SQL 文を動的生成する。
        /// </summary>
        private string BuildHaramochiMergeSql(string tableName, Dictionary<string, string> colValues)
        {
            string[] pks = HaramochiTablePKs[tableName];
            HashSet<string> dateCols = HaramochiTableDateCols.ContainsKey(tableName)
                ? HaramochiTableDateCols[tableName]
                : new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            var pkSet = new HashSet<string>(pks, StringComparer.OrdinalIgnoreCase);
            var columns = colValues.Keys.ToList();

            var usingSb = new StringBuilder();
            usingSb.AppendLine("    SELECT");
            for (int i = 0; i < columns.Count; i++)
            {
                string col = columns[i];
                string literal = BuildHaramochiLiteral(col, colValues, dateCols);
                usingSb.Append("        ");
                usingSb.Append(literal);
                usingSb.Append(" AS ");
                usingSb.Append(col);
                usingSb.AppendLine(i < columns.Count - 1 ? "," : "");
            }
            usingSb.AppendLine("    FROM DUAL");

            var onSb = new StringBuilder();
            for (int i = 0; i < pks.Length; i++)
            {
                if (i > 0) onSb.AppendLine("    AND");
                onSb.AppendFormat("        T.{0} = S.{0}", pks[i]);
                onSb.AppendLine();
            }

            var setSb = new StringBuilder();
            bool firstSet = true;
            foreach (string col in columns)
            {
                if (pkSet.Contains(col)) continue;
                if (!firstSet) setSb.AppendLine(",");
                setSb.AppendFormat("        T.{0} = S.{0}", col);
                firstSet = false;
            }

            string insertCols = string.Join(", ", columns);
            string insertVals = string.Join(", ", columns.Select(c => "S." + c));

            var sb = new StringBuilder();
            sb.AppendFormat("MERGE INTO {0} T", tableName);
            sb.AppendLine();
            sb.AppendLine("USING (");
            sb.Append(usingSb);
            sb.AppendLine(") S");
            sb.AppendLine("ON (");
            sb.Append(onSb);
            sb.AppendLine(")");
            sb.AppendLine("WHEN MATCHED THEN");
            sb.AppendLine("    UPDATE SET");
            sb.AppendLine(setSb.ToString());
            sb.AppendLine("WHEN NOT MATCHED THEN");
            sb.AppendLine("    INSERT (");
            sb.AppendLine("        " + insertCols);
            sb.AppendLine("    )");
            sb.AppendLine("    VALUES (");
            sb.AppendLine("        " + insertVals);
            sb.Append("    )");

            return sb.ToString();
        }

        /// <summary>
        /// カラム値をOracleリテラル文字列に変換する。
        /// </summary>
        private string BuildHaramochiLiteral(string colName, Dictionary<string, string> values, HashSet<string> dateColumns)
        {
            string raw;
            values.TryGetValue(colName, out raw);

            if (colName.Equals("TM_JIKKOU", StringComparison.OrdinalIgnoreCase) ||
                colName.Equals("TM_TORIKOMI", StringComparison.OrdinalIgnoreCase))
            {
                return "SYSDATE";
            }

            if (dateColumns.Contains(colName))
            {
                if (string.IsNullOrWhiteSpace(raw))
                {
                    return "NULL";
                }
                string norm = HaramochiNormalizeDate(raw).Replace("'", "''");
                return "TO_DATE('" + norm + "', 'YYYY/MM/DD HH24:MI:SS')";
            }
            else
            {
                if (raw == null)
                {
                    return "NULL";
                }
                return "'" + raw.Replace("'", "''") + "'";
            }
        }

        /// <summary>
        /// 日付文字列を 'YYYY/MM/DD HH:mm:ss' 形式に正規化する。
        /// </summary>
        private string HaramochiNormalizeDate(string raw)
        {
            string s = Regex.Replace((raw ?? string.Empty).Trim(), @"\s+", " ");
            DateTime dt;
            if (DateTime.TryParse(s, out dt))
            {
                return dt.ToString("yyyy/MM/dd HH:mm:ss");
            }
            return s;
        }

        /// <summary>
        /// 生成したMERGE SQLをおもてなしDBに対して実行する。
        /// </summary>
        private void ExecuteHaramochiMergeSql(string sql)
        {
            try
            {
                DbCommand command = this.Connection.CreateCommand();
                command.CommandText = sql;
                this.ExecuteNonQuery(command);
            }
            catch (Exception ex)
            {
                Log.Error(string.Format("ExecuteHaramochiMergeSql エラー: {0}", ex.Message));
                throw;
            }
        }

        #endregion
    }
}

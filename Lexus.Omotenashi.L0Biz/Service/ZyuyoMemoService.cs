using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.Remoting.Contexts;
using System.ServiceModel;
using System.Threading.Tasks;
using System.Web;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0Biz.SfApi;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Newtonsoft.Json;
using Lexus.Omotenashi.Common.DbUtil;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class ZyuyoMemoService : BaseService<L0ServiceContext, L0DbAccessContext>, IZyuyoMemoService
    {
        public ZyuyoMemoService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        #region 列挙体
        /// <summary>
        /// 出力ログ切替フラグ
        /// </summary>
        private enum LogFlgs
        {
            Id,
            No
        }
        #endregion

        #region 非公開定数
        /// <summary>	
        /// DB更新対象テーブル名	
        /// </summary>	
        private const string UPDATE_DB = "TBTEC00G,TBTLC41G";
        #endregion

        /// <summary>
        /// 顧客車両情報を取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdCstmr">おもてなし顧客ID</param>
        /// <returns>顧客車両情報</returns>
        private CustomerCarModel GetCustomerInfo(string cdKaisya, decimal cdCstmr)
        {
            CustomerCarDTO customer=  this.DbContext.ZyuyoMemoRepository.GetCustomerInfo(cdKaisya, cdCstmr);
            if (customer == null)
            {
                return null;
            }
            return new CustomerCarModel(customer);
        }

        /// <summary>
        /// 重要メモ情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdCstmr">おもてなし顧客ID</param>
        /// <returns>顧客車両情報</returns>
        public List<ZyuyoMemoModel> GetZyuyoMemoList(string cdKaisya, decimal cdCstmr)
        {
            var watch = Stopwatch.StartNew();
            List<ZyuyoMemoModel> ZyuyoMemoList = new List<ZyuyoMemoModel>();
            CustomerCarModel customerCar=GetCustomerInfo(cdKaisya, cdCstmr);
            if (customerCar == null)
            {
                return ZyuyoMemoList;
            }
            if (!string.IsNullOrEmpty(customerCar.CdDcstmr)){
                ZyuyoMemoList = GetZyuyoMemoListById(cdKaisya, customerCar.CdDcstmr);
                // ふりわけくんバッチ実行
                RunFuriwakePeriodicBatch();
            }
            else
            {
                if (customerCar.CdNoRikusi != null && customerCar.CdNoGyotai != null && customerCar.KbNoSyasyu != null && customerCar.NoNoSeiri!=null)
                {
                    ZyuyoMemoList = GetZyuyoMemoListByNo(cdKaisya, customerCar.CdNoRikusi, customerCar.CdNoGyotai.Trim(), customerCar.KbNoSyasyu, customerCar.NoNoSeiri);
                    // ふりわけくんバッチ実行
                    RunFuriwakePeriodicBatch();
                }
            }
            return ZyuyoMemoList;
        }

        /// <summary>
        /// LTCを取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdCstmr">おもてなし顧客ID</param>
        /// <returns>ltc</returns>
        public int CheckLTC(string cdKaisya, decimal cdCstmr, string[] ltcValues)
        {
            var watch = Stopwatch.StartNew();
            int i = -1;
            CustomerCarModel customerCar = GetCustomerInfo(cdKaisya, cdCstmr);
            if (customerCar == null)
            {
                return i;
            }
            if (!string.IsNullOrEmpty(customerCar.CdDcstmr))
            {
                i = CheckLTCById(cdKaisya, customerCar.CdDcstmr, ltcValues);
            }
            else
            {
                if (customerCar.CdNoRikusi != null && customerCar.CdNoGyotai != null && customerCar.KbNoSyasyu != null && customerCar.NoNoSeiri != null)
                {
                    i = CheckLTCByNo(cdKaisya, customerCar.CdNoRikusi, customerCar.CdNoGyotai.Trim(), customerCar.KbNoSyasyu, customerCar.NoNoSeiri,ltcValues);
                }
            }
            Log.Trace(string.Format("CheckLTC End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return i;
        }

        /// <summary>
        /// 基幹顧客IDで重要メモ情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdDcstmr">基幹顧客ID</param>
        /// <returns>顧客車両情報</returns>
        private List<ZyuyoMemoModel> GetZyuyoMemoListById(string cdKaisya, string cdDcstmr)
        {
            List<ZyuyoMemoDTO> dtoList = (List<ZyuyoMemoDTO>)Task.Run(() => GetFuriwakeData(this.DbContext.ZyuyoMemoRepository.GetZyuyoMemoList(cdKaisya, cdDcstmr), LogFlgs.Id)).Result;
            List<ZyuyoMemoModel> ZyuyoMemoList = new List<ZyuyoMemoModel>();
            if (dtoList != null && dtoList.Count > 0)
            {
                foreach (ZyuyoMemoDTO dto in dtoList)
                {
                    ZyuyoMemoList.Add(new ZyuyoMemoModel(dto));
                }
            }
            return ZyuyoMemoList;
        }

        /// <summary>
        /// 登録コードで重要メモ情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdDcstmr">基幹顧客ID</param>
        /// <returns>顧客車両情報</returns>
        private List<ZyuyoMemoModel> GetZyuyoMemoListByNo(string cdKaisya, string cdNorikusi, string cdNogyotai, string kbNosyasyu, string noNoseiri)
        {
            List<ZyuyoMemoDTO> dtoList = (List<ZyuyoMemoDTO>)Task.Run(() => GetFuriwakeData(this.DbContext.ZyuyoMemoRepository.GetZyuyoMemoListByNo(cdKaisya, cdNorikusi,cdNogyotai,kbNosyasyu,noNoseiri), LogFlgs.No)).Result;
            List<ZyuyoMemoModel> ZyuyoMemoList = new List<ZyuyoMemoModel>();
            if (dtoList != null && dtoList.Count > 0)
            {
                foreach (ZyuyoMemoDTO dto in dtoList)
                {
                    ZyuyoMemoList.Add(new ZyuyoMemoModel(dto));
                }
            }
            return ZyuyoMemoList;
        }

        /// <summary>
        /// 基幹顧客IDでLTCを取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdDcstmr">基幹顧客ID</param>
        /// <returns>顧客車両情報</returns>
        public int CheckLTCById(string cdKaisya, string cdDcstmr, string[] ltcValues)
        {
            int i = this.DbContext.ZyuyoMemoRepository.CheckLTC(cdKaisya, cdDcstmr, ltcValues);
            return i;
        }

        /// <summary>
        /// 登録コードでLTCを取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdDcstmr">基幹顧客ID</param>
        /// <returns>顧客車両情報</returns>
        public int CheckLTCByNo(string cdKaisya, string cdNorikusi, string cdNogyotai, string kbNosyasyu, string noNoseiri, string[] ltcValues)
        {
            int i = this.DbContext.ZyuyoMemoRepository.CheckLTC(cdKaisya, cdNorikusi, cdNogyotai, kbNosyasyu, noNoseiri,ltcValues);
            return i;
        }
        /// <summary>
        /// 最新の重要メモには文字列が含まれるかを判断
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdCstmr">おもてなし顧客ID</param>
        /// <returns>ltc</returns>
        public int SearchZyuyo(string cdKaisya, decimal cdCstmr, string searchText)
        {
            var watch = Stopwatch.StartNew();
            int i = -1;
            CustomerCarModel customerCar = GetCustomerInfo(cdKaisya, cdCstmr);
            if (customerCar == null)
            {
                return i;
            }
            if (!string.IsNullOrEmpty(customerCar.CdDcstmr))
            {
                i = this.DbContext.ZyuyoMemoRepository.SearchZyuyo(cdKaisya, customerCar.CdDcstmr, searchText);
            }
            else
            {
                if (customerCar.CdNoRikusi != null && customerCar.CdNoGyotai != null && customerCar.KbNoSyasyu != null && customerCar.NoNoSeiri != null)
                {
                    i = this.DbContext.ZyuyoMemoRepository.SearchZyuyo(cdKaisya, customerCar.CdNoRikusi, customerCar.CdNoGyotai.Trim(), customerCar.KbNoSyasyu, customerCar.NoNoSeiri, searchText);
                }
            }
            Log.Trace(string.Format("GetZyuyoMemoNew End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return i;
        }

        /// <summary>
        /// 最新の重要メモ情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdCstmr">おもてなし顧客ID</param>
        /// <returns>memo</returns>
        public List<ZyuyoMemoModel> GetZyuyoMemoNew(string cdKaisya, List<TVWL010TDTO> cstmrList)
        {

            var watch = Stopwatch.StartNew();
            ZyuyoMemoModel model = new ZyuyoMemoModel();
            var ZyuyoMemoIdList = new List<TVWL010TDTO>();
            var ZyuyoMemoNoList = new List<TVWL010TDTO>();
            foreach (var cstmr in cstmrList)
            {
                if (string.IsNullOrEmpty(cstmr.CdDcstmr))
                {
                    ZyuyoMemoNoList.Add(cstmr);  //基幹顧客コードなし
                }
                else
                {
                    ZyuyoMemoIdList.Add(cstmr);  //基幹顧客コードあり
                }
            }
            List<ZyuyoMemoModel> zyuyoMemoByIdList = new List<ZyuyoMemoModel>();
            if (ZyuyoMemoIdList.Count > 0)
            {
                zyuyoMemoByIdList = GetZyuyoMemoNewsById(cdKaisya, ZyuyoMemoIdList);
            }
            List<ZyuyoMemoModel> zyuyoMemoByNoList = new List<ZyuyoMemoModel>();
            if (ZyuyoMemoNoList.Count > 0)
            {
                zyuyoMemoByNoList=GetZyuyoMemoNewsByNo(cdKaisya,ZyuyoMemoNoList);
            }
            List<ZyuyoMemoModel> zyuyoMemoList = new List<ZyuyoMemoModel>();
            if (zyuyoMemoByIdList != null && zyuyoMemoByIdList.Any())
            {
                zyuyoMemoList.AddRange(zyuyoMemoByIdList);
            }

            if (zyuyoMemoByNoList != null && zyuyoMemoByNoList.Any())
            {
                zyuyoMemoList.AddRange(zyuyoMemoByNoList);
            }
            Log.Trace(string.Format("GetZyuyoMemoNew End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return zyuyoMemoList;
        }

        /// <summary>
        /// 顧客IDで最新の重要メモ情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="ZyuyoMemoIdList">基幹顧客コード</param>
        /// <returns>memo</returns>
        private List<ZyuyoMemoModel> GetZyuyoMemoNewsById(string cdKaisya, List<TVWL010TDTO> ZyuyoMemoIdList)
        {
            List<ZyuyoMemoDTO> zyuyoMemoByIdList = new List<ZyuyoMemoDTO>();
            zyuyoMemoByIdList = this.DbContext.ZyuyoMemoRepository.GetZyuyoMemoNew(cdKaisya, ZyuyoMemoIdList.Select(dto => dto.CdDcstmr).ToList());
            List<ZyuyoMemoModel> zyuyoMemoList = new List<ZyuyoMemoModel>();
            if (zyuyoMemoByIdList.Count > 0)
            {
                Dictionary<string, TVWL010TDTO> ZyuyoMemoIdDictionary = ZyuyoMemoIdList.ToDictionary(dto => dto.CdDcstmr);
                foreach (var dto in zyuyoMemoByIdList)
                {
                    if (ZyuyoMemoIdDictionary.TryGetValue(dto.CdDcstmr, out var tVWL010TDTO))
                    {
                        ZyuyoMemoModel zyuyoMemoModel = new ZyuyoMemoModel();
                        zyuyoMemoModel.CdCstmr = (decimal)tVWL010TDTO.CdCstmr;
                        zyuyoMemoModel.MjZyuyoMem = dto.MjZyuyoMem;
                        zyuyoMemoList.Add(zyuyoMemoModel);
                    }

                }


            }
            return zyuyoMemoList;
        }

        /// <summary>
        /// 登録ナンバーで最新の重要メモ情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="ZyuyoMemoNoList">登録ナンバー</param>
        /// <returns>memo</returns>
        private List<ZyuyoMemoModel> GetZyuyoMemoNewsByNo(string cdKaisya, List<TVWL010TDTO> ZyuyoMemoNoList)
        {
            List<CustomerCarDTO> customerCars = new List<CustomerCarDTO>();
            List<ZyuyoMemoDTO> zyuyoMemoByNoList = new List<ZyuyoMemoDTO>();
            List<ZyuyoMemoModel> zyuyoMemoList = new List<ZyuyoMemoModel>();
            customerCars = this.DbContext.ZyuyoMemoRepository.GetCustomerInfo(cdKaisya, ZyuyoMemoNoList.Select(dto => dto.CdCstmr).ToList());
            customerCars = customerCars.Where(car => !string.IsNullOrEmpty(car.CdNoRikusi)
                          && !string.IsNullOrEmpty(car.CdNoGyotai)
                          && !string.IsNullOrEmpty(car.KbNoSyasyu)
                          && !string.IsNullOrEmpty(car.NoNoSeiri))
                          .ToList();
            if (customerCars.Count > 0)
            {
                zyuyoMemoByNoList = this.DbContext.ZyuyoMemoRepository.GetZyuyoMemoNewByNo(cdKaisya, customerCars);
                if (zyuyoMemoByNoList.Count > 0)
                {
                    var carDictionary = customerCars.ToDictionary(dto => $"{dto.CdNoRikusi}|{dto.CdNoGyotai.Trim()}|{dto.KbNoSyasyu}|{dto.NoNoSeiri}", dto => dto);
                    foreach (var ZyuyoMemo in zyuyoMemoByNoList)
                    {
                        var key = $"{ZyuyoMemo.CdNoRikusi}|{ZyuyoMemo.CdNoGyotai.Trim()}|{ZyuyoMemo.KbNoSyasyu}|{ZyuyoMemo.NoNoSeiri}";
                        if (carDictionary.TryGetValue(key, out var customerCar))
                        {
                            ZyuyoMemoModel zyuyoMemoModel = new ZyuyoMemoModel();
                            zyuyoMemoModel.CdCstmr = (decimal)customerCar.CdCstmr;
                            zyuyoMemoModel.MjZyuyoMem = ZyuyoMemo.MjZyuyoMem;
                            zyuyoMemoList.Add(zyuyoMemoModel);

                        }
                    }
                }
            }
            return zyuyoMemoList;
        }
        /// <summary>
        /// 重要メモのレコードIDを取得し、重要メモ編集画面（次期J画面）のURLを返却する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdCstmr">おもてなし顧客ID</param>
        public string GetZyuyoMemoRecordJikiJUrl(string cdKaisya, decimal cdCstmr)
        {
            var watch = Stopwatch.StartNew();
            try
            {
                CustomerCarModel customerCar = GetCustomerInfo(cdKaisya, cdCstmr);
                if (customerCar == null)
                {
                    return "";
                }

                if (ConfigurationManager.AppSettings["IsMock"] == "1")
                {
                    // ----テスト用、SSL通信で信頼されない証明書を回避する-------------------------------------------------
                    ServicePointManager.ServerCertificateValidationCallback += (s, cert, chain, sslPolicyErrors) => true;
                    // ----------------------------------------------------------------------------------------------------
                }
                System.Net.ServicePointManager.SecurityProtocol =
                    System.Net.SecurityProtocolType.Tls12 | System.Net.ServicePointManager.SecurityProtocol;

                // サービスコンテキスト生成
                L0ServiceContext l0ServiceContext = new L0ServiceContext(this.ServiceContext.ProgramId, this.ServiceContext.HanbaitenCd);

                Dictionary<string, object> data = l0ServiceContext.GetRiyouHanbaitenMasterService.GetConfigValue("SFDCPASSWORD,CD_SFDCUSERID");

                string username = data["CD_SFDCUSERID"].ToString();
                string password = (data["SFDCPASSWORD"].ToString()).Trim();

                if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                {
                    Log.Info(string.Format("GetReservationBatchEnd. No SFDC UserID Password"));
                    return null;
                }

                SoapClient loginClient = new SoapClient();
                LoginResult lr;

                lr = loginClient.login(null, null, username, password);

                SoapClient queryClient = new SoapClient("Soap", new EndpointAddress(new Uri(lr.serverUrl)));
                QueryResult result = new QueryResult();

                SessionHeader sh = new SessionHeader();
                sh.sessionId = lr.sessionId;

                string recordId = "";

                string gaibuKey = cdKaisya + customerCar.CdDcstmr;

                string soql = @"SELECT
                                     id
                                 FROM 
                                     Contact
                                 WHERE
                                     tcrm__GaibuKey__c = '"+ gaibuKey + "'";

                queryClient.query(sh, null, null, null, null, soql, out result);

                // 実施結果を判断
                if (result.done)
                {
                    // 実行成功の場合
                    if (result.size > 0)
                    {
                        foreach (var item in result.records)
                        {
                            recordId = item.Id;
                        }
                    }
                }
                else
                {
                    // 実行失敗の場合
                    throw new ArgumentException("SOAPクライアント.queryを呼び出しに失敗しました");
                }

                string url = "";

                if (recordId != "")
                {
                    data = new Dictionary<string, object>();
                    data = l0ServiceContext.GetRiyouHanbaitenMasterService.GetConfigValue("MJ_JIKIJDOMAIN");
                    string JikiJDomain = data["MJ_JIKIJDOMAIN"].ToString();
                    if (String.IsNullOrEmpty(JikiJDomain)) {
                        Log.Info(string.Format("GetReservationBatchEnd. No JikiJDomain"));
                        return null;
                    } else
                    {
                        url = JikiJDomain + "/lightning/r/Contact/" + recordId + "/view";
                    }
                }

                return url;
            }
            catch
            {
                Log.Warn("次期Jへのアクセスに失敗しました", watch.Elapsed.ToString("s'.'ffff"));
                return "";
            }
        }

        /// <summary>
        /// 次期J連携区分を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        public string GetJikiJRenkeiKbn(string cdKaisya, string tenpoCd, decimal cdCstmr)
        {
            var l0Context = new L0ServiceContext(this.ProgramId, this.ServiceContext);
            var settingManager = new L0Biz.Service.GetSettingMasterService(l0Context);

            var settingMaster = settingManager.GetSettingMaster(cdKaisya, tenpoCd, L0Constant.TVWL003MConst.L0.CdGmBlock, L0Constant.TVWL003MConst.L0.JikiJRenkeiKbn.CdSetting);
            if (String.IsNullOrEmpty(settingMaster.SettingValue) || settingMaster.SettingValue == "0")
            {
                return "0";
            }
            else
            {
                CustomerCarModel customerCar = GetCustomerInfo(cdKaisya, cdCstmr);
                if (customerCar == null || customerCar.CdDcstmr == null)
                {
                    return "0";
                }
                return settingMaster.SettingValue;
            }
        }
        /// <summary>
        /// 基幹顧客IDで最新の重要メモ情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdDcstmr">基幹顧客ID</param>
        /// <returns>顧客車両情報</returns>
        private ZyuyoMemoModel GetZyuyoMemoNewById(string cdKaisya, string cdDcstmr)
        {
            ZyuyoMemoDTO dto = this.DbContext.ZyuyoMemoRepository.GetZyuyoMemoNew(cdKaisya, cdDcstmr);
            return new ZyuyoMemoModel(dto);
        }

        /// <summary>
        /// 登録コードで最新の重要メモ情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <returns>顧客車両情報</returns>
        private ZyuyoMemoModel GetZyuyoMemoNewByNo(string cdKaisya, string cdNorikusi, string cdNogyotai, string kbNosyasyu, string noNoseiri)
        {
            ZyuyoMemoDTO dto = this.DbContext.ZyuyoMemoRepository.GetZyuyoMemoNewByNo(cdKaisya, cdNorikusi, cdNogyotai, kbNosyasyu, noNoseiri);
            return new ZyuyoMemoModel(dto);
        }

        /// <summary>
        /// 最新の重要メモ情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdCstmr">おもてなし顧客ID</param>
        /// <returns>memo</returns>
        public string GetZyuyoMemoNew(string cdKaisya, decimal cdCstmr)
        {

            var watch = Stopwatch.StartNew();
            ZyuyoMemoModel model = new ZyuyoMemoModel();
            CustomerCarModel customerCar = GetCustomerInfo(cdKaisya, cdCstmr);
            if (customerCar == null)
            {
                return null;
            }
            if (!string.IsNullOrEmpty(customerCar.CdDcstmr))
            {
                model = GetZyuyoMemoNewById(cdKaisya, customerCar.CdDcstmr);
            }
            else
            {
                if (customerCar.CdNoRikusi != null && customerCar.CdNoGyotai != null && customerCar.KbNoSyasyu != null && customerCar.NoNoSeiri != null)
                {
                    model = GetZyuyoMemoNewByNo(cdKaisya, customerCar.CdNoRikusi, customerCar.CdNoGyotai.Trim(), customerCar.KbNoSyasyu, customerCar.NoNoSeiri);
                }
            }
            Log.Trace(string.Format("GetZyuyoMemoNew End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return model.MjZyuyoMem;
        }

        /// <summary>
        /// ふりわけくんAPIの実行
        /// </summary>
        /// <param name="sqlText">SQLテキスト</param>
        /// <param name="logFlg">出力ログ切替フラグ</param>
        /// <returns>重要メモ情報</returns>
        private async Task<List<ZyuyoMemoDTO>> GetFuriwakeData(string sqlText, LogFlgs logFlg)
        {
            // 出力ログ設定
            string sLogStr = string.Empty;
            string eLogStr = string.Empty;
            if (logFlg == LogFlgs.Id)
            {
                sLogStr = string.Format("★6：get GetZyuyoMemoList SQL Begin ****************");
                eLogStr = string.Format("★6：get GetZyuyoMemoList SQL Success ****************");
            }
            else if (logFlg == LogFlgs.No)
            {
                sLogStr = string.Format("★6：get GetZyuyoMemoListByNo SQL Begin ****************");
                eLogStr = string.Format("★6：get GetZyuyoMemoListByNo SQL Success ****************");
            }

            // 開始ログ出力
            Log.Trace(sLogStr);

            // サービス処理を呼び出し
            IC9L09914Service furiwakeService = new IC9L09914Service(new AppSettingsProvider(), new HttpClient());
            // リクエスト内容を作成
            IC9L09914RequestModel furiwakeRequest = new IC9L09914RequestModel
            {
                Sql = sqlText,
                CdHanbaiten = this.DbContext.HanbaitenCd
            };
            // レスポンス用の値を作成
            IC9L09914ResponseModel furiwakeResponse = await furiwakeService.ExecuteAsync(furiwakeRequest);
            // 失敗時はエラーを出力
            if (!(furiwakeResponse.StatusCode == (int)HttpStatusCode.OK))
            {
                throw new Exception("ふりわけくんデータ取得API失敗");
            }
            // 配列の準備
            var list = new List<ZyuyoMemoDTO>();
            DataTable dt = JsonConvert.DeserializeObject<DataTable>(furiwakeResponse.Data);
            // 重要メモ情報が存在する場合は返却
            if (dt.Rows.Count > 0 && dt.Columns.Count > 0)
            {
                CommonUtil.SetDTOListValueFromDataTable(list, dt);
            }

            // 終了ログ出力
            Log.Trace(eLogStr);

            return list;
        }

        /// <summary>
        /// ふりわけくんバッチ実行
        /// </summary>
        /// <remarks>
        /// 腹持ちDBの重要メモDB（TBTEC00G）、登録NOのみ客重要メモDB（TBTLC41G）を更新する
        /// </remarks>
        private void RunFuriwakePeriodicBatch()
        {
            // configから設定値を取得
            string furiwakeKunPath = ConfigurationManager.AppSettings["FuriwakeKunPath"];

            // ふりわけくんバッチを非同期実行
            _ = Task.Run(() =>
            {
                Log.Info(string.Format("ふりわけくんバッチ実行 Start filePath:{0}", furiwakeKunPath));
                Process proc = new Process();
                proc.StartInfo.FileName = furiwakeKunPath;
                proc.StartInfo.Arguments = "--dlr=" + this.DbContext.HanbaitenCd + " " + "--tbl=" + UPDATE_DB;
                proc.StartInfo.UseShellExecute = false;
                proc.StartInfo.CreateNoWindow = true;
                proc.Start();
                proc.WaitForExit();
                Log.Info(string.Format("ふりわけくんバッチ実行が終了しました。バッチ名：{0}、終了コード：{1}", furiwakeKunPath, proc.ExitCode.ToString()));
            });
        }
    }
}

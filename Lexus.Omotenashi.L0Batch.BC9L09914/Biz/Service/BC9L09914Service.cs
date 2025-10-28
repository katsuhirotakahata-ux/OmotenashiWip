using System;
using System.IO;
using System.Text;
using System.Reflection;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Lexus.Omotenashi.BC9L09914Common.MVCUtil;
using Lexus.Omotenashi.BC9L09914Common.Constant;
using Lexus.Omotenashi.BC9L09914Common.Util;
using Lexus.Omotenashi.BC9L09914Biz.Models;
using Lexus.Omotenashi.BC9L09914Biz.Interface;
using Lexus.Omotenashi.BC9L09914Biz.Service;
using Lexus.Omotenashi.BC9L09914DBAccess;
using Lexus.Omotenashi.BC9L09914DBAccess.DTO;
using static Lexus.Omotenashi.Common.Constant.L0Constant;
using Microsoft.WindowsAzure.Storage.Blob;


using System.Net.Http;
using System.Net;
using Microsoft.WindowsAzure.Storage;
using Microsoft.WindowsAzure.Storage.Auth;

namespace Lexus.Omotenashi.BC9L09914Biz
{
    #region サービスコンテキスト
    public partial class BC9L09914ServiceContext : BaseServiceContext
    {
        private IBC9L09914Service _BC9L09914Service = null;
        public IBC9L09914Service BC9L09914Service
        {
            get { return _BC9L09914Service ?? (_BC9L09914Service = new BC9L09914Service(this)); }
        }
    }
    #endregion
}

namespace Lexus.Omotenashi.BC9L09914Biz.Service
{
    public class BC9L09914Service : BaseService<BC9L09914ServiceContext, BC9L09914DbAccessContext>, IBC9L09914Service
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public BC9L09914Service(BC9L09914ServiceContext context)
            : base(context)
        {
        }
        #endregion
    
        /// <summary>
        /// 連携データを取得する
        /// </summary>
        /// <returns>連携データ</returns>
        public string GetCsvData()
        {
            List < BC9L09914_DTO > dataList= this.DbContext.BC9L09914Repository.SelectTVWL101T225T();
            // プロパティの設定
            IEnumerable<PropertyInfo> properties = ((new BC9L09914_DTO()).GetType()).GetProperties(
                BindingFlags.GetProperty | BindingFlags.Instance | BindingFlags.Public);
            foreach (var item in CsvItemList)
            {
                item.Property = properties.Where(p => p.Name == item.Column).FirstOrDefault();
            }

            // ヘッダの設定
            StringBuilder csv = new StringBuilder();
            csv.AppendLine(string.Join(",", CsvItemList.Select(item => item.Name)));
            // データの設定
            string searchTextKn = string.Empty;
            foreach (var dto in dataList)
            {
                csv.AppendLine(string.Join(",", CsvItemList.Select(item => GetCsvValue(item, dto))));
            }
            return csv.ToString();
        }
        /// <summary>
        /// CSVファイルをアプロードする
        /// </summary>
        /// <param name="blobName">ファイル名</param>
        /// <param name="filePath">ファイルパス</param>
        public void Upload(string blobName,string filePath)
        {
            System.Net.ServicePointManager.SecurityProtocol =
    System.Net.SecurityProtocolType.Tls12 | System.Net.ServicePointManager.SecurityProtocol;
            string sasToken = ConfigurationManager.AppSettings["SASToken"];
            string blobServiceUri= ConfigurationManager.AppSettings["SASUrl"];
            string proxyFlg = ConfigurationManager.AppSettings["ProxyFlg"];
            string containerName = "omotenashi"; // コンテナ名
            StorageCredentials credentials = new StorageCredentials(sasToken);
            CloudStorageAccount storageAccount = new CloudStorageAccount(credentials, new StorageUri(new Uri(blobServiceUri)), null, null, null);
            CloudBlobClient blobClient = storageAccount.CreateCloudBlobClient();
            if (!String.IsNullOrEmpty(proxyFlg)&&proxyFlg.Equals("1")){
                ServicePointManager.Expect100Continue = true;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                ServicePointManager.DefaultConnectionLimit = 100;
                string proxyUrl = "http://proxy03.tns.ne.jp:8080";
                Environment.SetEnvironmentVariable("HTTPS_PROXY", proxyUrl);
                Environment.SetEnvironmentVariable("HTTPS_PROXY_ENABLED", "true");
                var proxy = new WebProxy(proxyUrl)
                {
                    BypassProxyOnLocal = false
                };

                HttpClientHandler hander = new HttpClientHandler()
                {
                    Proxy = proxy,
                    UseProxy = true
                };
                
                blobClient.DefaultRequestOptions = new BlobRequestOptions
                {
                    RetryPolicy = new Microsoft.WindowsAzure.Storage.RetryPolicies.ExponentialRetry(TimeSpan.FromSeconds(3), 3)
                };
            }
            try
            {
                CloudBlobContainer container = blobClient.GetContainerReference(containerName);
                container.CreateIfNotExists();
                CloudBlockBlob blockBlob = container.GetBlockBlobReference(blobName);
                // ファイルをアップロード (上書き可能)
                using (var fs = File.OpenRead(filePath))
                {
                    blockBlob.UploadFromStream(fs);
                }
                Console.WriteLine("ファイルが正常にアップロードされました。");
            }
            catch (Exception ex)
            {
                Log.Error($"エラーが発生しました: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// 指定された項目の値を取得します。
        /// </summary>
        /// <param name="item"></param>
        /// <param name="dto"></param>
        /// <param name="yoyskuDt"></param>
        /// <returns></returns>
        private string GetCsvValue(CsvItem item, BC9L09914_DTO dto)
        {

            if (item.Property != null && item.Property.GetValue(dto) != null)
            {
                    if (item.Property.GetValue(dto).ToString().Equals("0001/01/01 0:00:00"))
                    {
                        return string.Empty;
                    }
                return item.Property.GetValue(dto).ToString();
                
            }
            return string.Empty;
        }

        /// <summary>
        /// CSV項目リスト
        /// </summary>
        List<CsvItem> CsvItemList = new List<CsvItem>()
        {
            new CsvItem(){Column = "CdYoyaku", Name="来店予約ID"},
            new CsvItem(){Column = "CdKaisya", Name="会社コード"},
            new CsvItem(){Column = "CdTenpo", Name="店舗コード"},
            new CsvItem(){Column = "CdOkyaku", Name="お客様コード"},
            new CsvItem(){Column = "DtYoyaku", Name="予約年月日"},
            new CsvItem(){Column = "CdSmbyoyaku", Name="SMB予約ID"},
            new CsvItem(){Column = "CdNorikusi", Name="登録ＮＯ陸支コード"},
            new CsvItem(){Column = "KjRikusim", Name="登録ＮＯ陸支名称"},
            new CsvItem(){Column = "KbNosyasyu", Name="登録ＮＯ車種区分"},
            new CsvItem(){Column = "CdNogyotai", Name="登録ＮＯ業態コード"},
            new CsvItem(){Column = "CdNogyotaid", Name="登録ＮＯ業態コード(表示)"},
            new CsvItem(){Column = "NoNoseiri", Name="登録ＮＯ整理番号"},
            new CsvItem(){Column = "CdMokuteki", Name="来店目的コード"},
            new CsvItem(){Column = "CdNyusyukko", Name="入出庫区分コード"},
            new CsvItem(){Column = "CdStatus", Name="ステータスコード"},
            new CsvItem(){Column = "DtSakusei101", Name="予約データ作成日時"},
            new CsvItem(){Column = "DtKosin101", Name="予約データ更新日時"},
            new CsvItem(){Column = "KbDelete", Name="削除フラグ"},
            new CsvItem(){Column = "DtSyukoyt", Name="出庫予定日時"},
            new CsvItem(){Column = "KbTorokmot", Name="登録元区分"},
            new CsvItem(){Column = "KbTemp", Name="仮フラグ"},
            new CsvItem(){Column = "CdRtt", Name="来店通知ID"},
            new CsvItem(){Column = "DtKenti", Name="検知日時"},
            new CsvItem(){Column = "DtUketsike", Name="受付日時"},
            new CsvItem(){Column = "DtSakusei225", Name="来店通知データ作成日時"},
            new CsvItem(){Column = "DtKosin225", Name="来店通知データ更新日時"},
            new CsvItem(){Column = "DtTaiten", Name="退店日時"}
        };

        /// <summary>
        /// CSV項目
        /// </summary>
        private class CsvItem
        {
            /// <summary>
            /// 列名
            /// </summary>
            public string Column { get; set; }

            /// <summary>
            /// 表示名
            /// </summary>
            public string Name { get; set; }

            /// <summary>
            /// プロパティ
            /// </summary>
            public PropertyInfo Property { get; set; }
        }


    }
}

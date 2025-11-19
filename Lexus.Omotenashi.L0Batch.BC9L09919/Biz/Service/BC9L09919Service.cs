using System;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;
using Lexus.Omotenashi.BC9L09919Common.MVCUtil;
using Lexus.Omotenashi.BC9L09919Common.Constant;
using Lexus.Omotenashi.BC9L09919Common.Util;
using Lexus.Omotenashi.BC9L09919Biz.Models;
using Lexus.Omotenashi.BC9L09919Biz.Interface;
using Lexus.Omotenashi.BC9L09919Biz.Service;
using Lexus.Omotenashi.BC9L09919DBAccess;
using Lexus.Omotenashi.BC9L09919Common.BatchException;
using System.Threading.Tasks;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using Azure.Core;
using Azure.Identity;
using Azure.Storage.Blobs;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;
using System.IO;
using static Lexus.Omotenashi.L0Batch.BC9L09919.Biz.Helper.BC9L09919SqlBuilder;
using Oracle.ManagedDataAccess.Client;

namespace Lexus.Omotenashi.BC9L09919Biz
{
	#region サービスコンテキスト
	public partial class BC9L09919ServiceContext : BaseServiceContext
	{
		private IBC9L09919Service _BC9L09919Service = null;
		public IBC9L09919Service BC9L09919Service
		{
			get { return _BC9L09919Service ?? (_BC9L09919Service = new BC9L09919Service(this)); }
		}
	}
	#endregion
}

namespace Lexus.Omotenashi.BC9L09919Biz.Service
{
	public class BC9L09919Service : BaseService<BC9L09919ServiceContext, BC9L09919DbAccessContext>, IBC9L09919Service
	{
		#region コンストラクタ
		/// <summary>
		/// コンストラクタ
		/// </summary>
		/// <param name="context"></param>
		public BC9L09919Service(BC9L09919ServiceContext context)
			: base(context)
		{
		}

		#endregion

		string IMPORT_FUNC_ID = "1";

		/// <summary>
		/// オプションの重複エラーチェック
		/// </summary>
		public void ValidateExeOptions(BC9L09919ImportOptions options)
		{
			if (options == null) throw new ArgumentNullException("options");

			// 販売店コードと販売店グループ重複チェック
			if (options.Dlr != null && options.Dlr.Length > 0 &&
				options.Dlrg != null && options.Dlrg.Length > 0)
			{
				throw new BC9L09919Exception(Constant.EXIT_CODE.DUP_DLR_ERR, "販売店パラメータ重複エラー");
			}

			// テーブルIDとテーブルIDグループ重複チェック
			if (options.Tbl != null && options.Tbl.Length > 0 &&
				options.Tblg != null && options.Tblg.Length > 0)
			{
				throw new BC9L09919Exception(Constant.EXIT_CODE.DUP_TBL_ERR, "テーブルIDパラメータ重複エラー");
			}
		}

		/// <summary>
		/// App.Config設定値確認
		/// </summary>
		public Dictionary<string, string> ConfigValueCheck()
		{
			var configKeyErrCode = new Dictionary<string, int>{
				{"AZURE_TENANT_ID", Constant.EXIT_CODE.NO_CONFIG_AZURE_TENANT_ID},
				{"AZURE_CLIENT_ID", Constant.EXIT_CODE.NO_CONFIG_AZURE_CLIENT_ID},
				{"AZURE_STORAGE_ACCOUNT", Constant.EXIT_CODE.NO_CONFIG_AZURE_STORAGE_ACCOUNT},
				{"AZURE_CERTIFICATE_PATH", Constant.EXIT_CODE.NO_CONFIG_AZURE_CERTIFICATE_PATH},
				{"REST_API_ID", Constant.EXIT_CODE.NO_CONFIG_REST_API_ID},
				{"REST_API_URL", Constant.EXIT_CODE.NO_CONFIG_REST_API_URL},
				{"DUP_FETCH_MINUTES", Constant.EXIT_CODE.NO_CONFIG_DUP_FETCH_MINUTES},
				{"TIMEOUT_MINTUTES", Constant.EXIT_CODE.NO_CONFIG_TIMEOUT_MINTUTES},
			};

			Dictionary<string, string> configKeyValue = new Dictionary<string, string>();

			foreach (var config in configKeyErrCode)
			{
				if (string.IsNullOrWhiteSpace(ConfigurationManager.AppSettings[config.Key]))
				{
					throw new BC9L09919Exception(config.Value, config.Key + ".Config設定値不正");
				}
				configKeyValue.Add(config.Key, ConfigurationManager.AppSettings[config.Key]);
			}
			return configKeyValue;
		}

		/// <summary>
		/// Azure証明書認証
		/// </summary>
		public ClientCertificateCredential GetAzureCert(Dictionary<string, string> config)
		{
			try
			{
				var certPath = config["AZURE_CERTIFICATE_PATH"];
				var certPassword = ConfigurationManager.AppSettings["AZURE_CERTIFICATE_PASSWORD"];
				var cert = new X509Certificate2(certPath, certPassword, X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.Exportable);

				return new ClientCertificateCredential(config["AZURE_TENANT_ID"], config["AZURE_CLIENT_ID"], cert);
			}
			catch (Exception ex)
			{
				Log.Info(ex.Message);
				throw new BC9L09919Exception(Constant.EXIT_CODE.AZURE_AUTH_ERR, "Azure認証エラー");
			}
		}

		/// <summary>
		/// Azureトークン取得
		/// </summary>
		public async Task<AccessToken> GetAzureToken(Dictionary<string, string> config, ClientCertificateCredential credential)
		{
			try
			{
				var scopes = new[] { config["REST_API_ID"] + "/.default" };
				return await credential.GetTokenAsync(new TokenRequestContext(scopes));
			}
			catch (Exception ex)
			{
				Log.Info(ex.Message);
				throw new BC9L09919Exception(Constant.EXIT_CODE.AZURE_AUTH_ERR, "Azure認証エラー");
			}
		}

		/// <summary>
		/// 取得対象販売店情報の取得
		/// </summary>
		public List<string> getTargetCdHanbaiten(BC9L09919ImportOptions options)
		{
			List<string> targetCdHanbaiten;

			if (options.Dlr != null && options.Dlr.Length > 0)
			{
				targetCdHanbaiten = options.Dlr.ToList();
			}
			else if (options.Dlrg != null && options.Dlrg.Length > 0)
			{
				string[] dlrGroupCode = options.Dlrg;
				targetCdHanbaiten = getDlrGroupFromConfig(dlrGroupCode);
			}
			else
			{
				targetCdHanbaiten = this.DbContext.BC9L09919Repository.SelectTargetDlrFromTVWL049M();
			}


			if (targetCdHanbaiten == null || targetCdHanbaiten.Count == 0)
			{
				throw new BC9L09919Exception(Constant.EXIT_CODE.NO_CONFIG_DIR_ERR, "取込対象販売店登録なし");
			}

			return targetCdHanbaiten;
		}

		/// <summary>
		/// 販売店グループ定義の取得
		/// </summary>
		private static List<string> getDlrGroupFromConfig(string[] dlrGroupCode)
		{
			const string KeyPrefix = "DLR_GROUP_";
			List<string> result = new List<string>();
			HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

			for (int i = 0; i < dlrGroupCode.Length; i++)
			{
				string code = dlrGroupCode[i];
				string trimmed = code == null ? string.Empty : code.Trim();
				if (trimmed.Length == 0) continue;

				string key = KeyPrefix + trimmed;
				string raw = ConfigurationManager.AppSettings[key];

				if (string.IsNullOrWhiteSpace(raw))
				{
					throw new BC9L09919Exception(Constant.EXIT_CODE.NO_CONFIG_DIRG_ERR, "販売店グループConfig定義なし");
				}


				string[] tokens = raw.Split(new char[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
				int before = result.Count;

				for (int j = 0; j < tokens.Length; j++)
				{
					string t = tokens[j].Trim();
					if (t.Length == 0) continue;
					if (seen.Add(t)) result.Add(t);
				}
			}

			if (result.Count == 0)
			{
				throw new BC9L09919Exception(Constant.EXIT_CODE.NO_CONFIG_DIRG_ERR, "販売店グループConfig定義なし");
			}

			return result;
		}

		/// <summary>
		/// 多重度の取得
		/// </summary>
		public int getMaxTask()
		{
			string configMaxTask = ConfigurationManager.AppSettings["MaxTask"];

			if (string.IsNullOrWhiteSpace(configMaxTask))
			{
				throw new BC9L09919Exception(Constant.EXIT_CODE.NO_CONFIG_MAX_TASK_ERR, "多重度未定義");
			}

			int maxTask;
			int.TryParse(configMaxTask, out maxTask);
			return maxTask;
		}

		/// <summary>
		/// 取得対象テーブル情報の取得
		/// </summary>
		public List<string> getTargetTbl(BC9L09919ImportOptions options)
		{
			List<string> targetTbl;

			if (options.Tbl != null && options.Tbl.Length > 0)
			{
				targetTbl = options.Tbl.ToList();
			}
			else if (options.Tblg != null && options.Tblg.Length > 0)
			{
				string[] tblGroupCode = options.Tblg;
				targetTbl = getTblGroupFromConfig(tblGroupCode);
			}
			else
			{
				string[] tblGroupCode = { "ALL" };
				targetTbl = getTblGroupFromConfig(tblGroupCode);
			}

			if (targetTbl == null || targetTbl.Count == 0)
			{
				throw new BC9L09919Exception(Constant.EXIT_CODE.NO_CONFIG_TBL_ERR, "取込対象テーブル定義なし");
			}

			return targetTbl;
		}

		/// <summary>
		/// テーブルグループ定義の取得
		/// </summary>
		private static List<string> getTblGroupFromConfig(string[] tblGroupCode)
		{
			const string KeyPrefix = "TBL_GROUP_";
			List<string> result = new List<string>();
			HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

			for (int i = 0; i < tblGroupCode.Length; i++)
			{
				string code = tblGroupCode[i];
				string trimmed = code == null ? string.Empty : code.Trim();
				if (trimmed.Length == 0) continue;

				string key = KeyPrefix + trimmed;
				string raw = ConfigurationManager.AppSettings[key];

				if (string.IsNullOrWhiteSpace(raw))
				{
					if (key == "TBL_GROUP_ALL")
					{
						throw new BC9L09919Exception(Constant.EXIT_CODE.NO_CONFIG_TBL_ERR, "取込対象テーブル定義なし");
					}
					throw new BC9L09919Exception(Constant.EXIT_CODE.NO_CONFIG_TBLG_ERR, "テーブルグループConfig定義なし");
				}

				string[] tokens = raw.Split(new char[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
				int before = result.Count;

				for (int j = 0; j < tokens.Length; j++)
				{
					string t = tokens[j] == null ? string.Empty : tokens[j].Trim();
					if (t.Length == 0) continue;
					if (seen.Add(t)) result.Add(t);
				}
			}

			if (result.Count == 0)
			{
				throw new BC9L09919Exception(Constant.EXIT_CODE.NO_CONFIG_TBLG_ERR, "テーブルグループConfig定義なし");
			}
			return result;
		}

		/// <summary>
		/// 取得対象時間の取得
		/// </summary>
		public DateTime getTargetTime(string dealerCode, string tableId, Dictionary<string, string> config)
		{
			try
			{
				string lastImport = DbContext.BC9L09919Repository.SelectTargetTimeFromTVWL048M(dealerCode, IMPORT_FUNC_ID, tableId);

				DateTime dtLastImport = DateTime.Parse(lastImport);

				DateTime result = dtLastImport.AddMinutes(-int.Parse(config["DUP_FETCH_MINUTES"]));

				return result;
			}
			catch
			{
				throw new BC9L09919Exception(Constant.EXIT_CODE.NO_CONFIG_LAST_IMPORT_ERR, dealerCode + "." + tableId + "前回連携日時登録なし");
			}
		}

		/// <summary>
		/// 差分ファイル取得
		/// </summary>
		public async Task<string[]> getPubSubFileList(HttpClient httpClient, AccessToken azureToken, string dealerCode, string targetTbl, DateTime _startTime, DateTime nowJst)
		{
			try
			{
				string startTime = _startTime.ToString("yyyy-MM-ddTHH:mm:ss");
				string endTime = nowJst.ToString("yyyy-MM-ddTHH:mm:ss");
				string restApiUrl = ConfigurationManager.AppSettings["REST_API_URL"];

				string requestUrl = $"{restApiUrl}/dealers/{dealerCode}/tables/AI21.{targetTbl}/files?start={startTime}&end={endTime}";

				Log.Info(requestUrl);

				const int maxAttempts = 3;

				for (int attempt = 1; attempt <= maxAttempts; attempt++)
				{
					using (var req = new HttpRequestMessage(HttpMethod.Get, requestUrl))
					{
						req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", azureToken.Token);
						req.Headers.Accept.ParseAdd("application/json");

						using (HttpResponseMessage response =
							await httpClient.SendAsync(req))
						{
							Log.Info("差分取得APIステータスコード：" + response.StatusCode);
							if (response.StatusCode == HttpStatusCode.NotFound)
							{
								return Array.Empty<string>();
							}

							if (response.StatusCode == HttpStatusCode.Forbidden)
							{
								throw new Exception();
							}

							if (response.StatusCode == HttpStatusCode.InternalServerError)
							{
								if (attempt < maxAttempts)
								{
									await Task.Delay(TimeSpan.FromSeconds(3));
									continue;
								}
								throw new Exception();
							}
							
							string json = await response.Content.ReadAsStringAsync();
							Log.Info("response:" + json);

							string[] fileList = JsonSerializer.Deserialize<string[]>(json) ?? Array.Empty<string>();
							return fileList;
						}
					}
				}
				return Array.Empty<string>();
			}
			catch (Exception ex)
			{
				var e = ex;
				while (e != null)
				{
					Log.Error($"{e.GetType().FullName}: {e.Message} (HResult=0x{e.HResult:X8})");
					if (e is HttpRequestException hre && hre.InnerException != null)
						Log.Error($"Inner: {hre.InnerException.GetType().FullName}: {hre.InnerException.Message} (0x{hre.InnerException.HResult:X8})");
					if (e is WebException we) Log.Error($"WebExceptionStatus={we.Status}");
					e = e.InnerException;
				}
				throw new BC9L09919Exception(Constant.EXIT_CODE.PUBSUB_API_ERR, "差分ファイル名取得エラー");
			}
		}

		/// <summary>
		/// 差分データ取得
		/// </summary>
		public async Task<List<JsonElement>> getDeltaData(ClientCertificateCredential azureCredential, string dealerCode, string[] fileList, string targetTbl)
		{
			try
			{
				Log.Info("getDeltaData開始");
				var results = new List<JsonElement>();
				foreach (string fileName in fileList)
				{
					string accoutUrl = $"https://{ConfigurationManager.AppSettings["AZURE_STORAGE_ACCOUNT"]}.blob.core.windows.net";
					var blobClient = new BlobClient(new Uri($"{accoutUrl}/{dealerCode}/{fileName}"), azureCredential);

					var downloadData = await blobClient.DownloadStreamingAsync();

					var reader = new StreamReader(downloadData.Value.Content);
					string line;
					while ((line = await reader.ReadLineAsync()) != null)
					{
						if (string.IsNullOrWhiteSpace(line)) continue;

						var elem = JsonSerializer.Deserialize<JsonElement>(line);
						results.Add(elem);
					}
				}
				Log.Info("getDeltaData終了：result=" + results);
				return results;
			}
			catch
			{
				throw new BC9L09919Exception(Constant.EXIT_CODE.PUBSUB_API_ERR, "差分ファイル取得エラー");
			}
		}

		/// <summary>
		/// 差分データ取込
		/// </summary>
		public void executeImportSql(List<SqlBuildResult> sqlBuildResults, DateTime startTime, DateTime endTime, string tableId)
		{
			Log.Info("差分データ取込開始：SQL＝"+ sqlBuildResults);
			foreach (var result in sqlBuildResults)
			{
				try
				{
					DbContext.BC9L09919Repository.executeImportSql(result.Sql, (DateTime)result.Timestamp, startTime, endTime);
				}
				catch (OracleException ex)
				{
					if (ex.Number == 1)
					{
						if (IsDuplicatePeriod((DateTime)result.Timestamp, startTime, endTime))
						{
							Log.Info($"{tableId}.差分取得期間内のPK重複");
							continue;
						}
					}
					else
					{
						throw new BC9L09919Exception(Constant.EXIT_CODE.IMPORT_DB_ERR, "差分データ取込エラー");
					}
				}
				catch (Exception)
				{
					throw new BC9L09919Exception(Constant.EXIT_CODE.IMPORT_DB_ERR, "差分データ取込エラー");
				}
				finally {
					Log.Info("差分データ取込終了");
				}
			}
		}

		private static bool IsDuplicatePeriod(DateTime rowTimestamp, DateTime importStart, DateTime importEnd)
		{
			return rowTimestamp >= importStart && rowTimestamp <= importEnd;
		}

		/// <summary>
		/// ai21定期取込管理マスタの更新、新規追加
		/// </summary>
		public void updateLastImport(string dealerCode, string tableId, DateTime nowJst)
		{
			Log.Info("ai21定期取込管理マスタの更新、新規追加開始");
			DbContext.BC9L09919Repository.updateTVWL048M(dealerCode, tableId, IMPORT_FUNC_ID, nowJst);
			Log.Info("ai21定期取込管理マスタの更新、新規追加終了");
		}
	}
}

using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net.Http;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using UnitTest.TestDouble.Http;
using UnitTest.Util;

namespace UnitTest.Service
{
	[TestClass]
	public class IC9L09914ServiceUnitTests
	{
		private static IC9L09914RequestModel MakeReq()
		{
			return new IC9L09914RequestModel { Sql = "SELECT 1", CdHanbaiten = "A001" };
		}

		private static IC9L09914Service CreateService(QueueHttpMessageHandler handler)
		{
			var http = new HttpClient(handler);
			var settings = new DummySettingsProvider();
			return new IC9L09914Service(settings, http);
		}

		[TestMethod]
		public async Task Status200()
		{
			var h = new QueueHttpMessageHandler();
			var json = @"[{""column1"":""This is column1 data ROW1"",""column2"":""This is column2 data ROW1""},{""column1"":""This is column1 data ROW2"",""column2"":""This is column2 data ROW2""}]";

			h.EnqueueJson(200, json);

			var svc = CreateService(h);
			var res = await svc.ExecuteAsync(MakeReq());

			Assert.AreEqual(200, res.StatusCode);
			Assert.AreEqual(@"[{""column1"":""This is column1 data ROW1"",""column2"":""This is column2 data ROW1""},{""column1"":""This is column1 data ROW2"",""column2"":""This is column2 data ROW2""}]", res.Data);
		}

		[TestMethod]
		public async Task Status299()
		{
			var h = new QueueHttpMessageHandler();
			var json = @"[{""column1"":""This is column1 data ROW1"",""column2"":""This is column2 data ROW1""},{""column1"":""This is column1 data ROW2"",""column2"":""This is column2 data ROW2""}]";

			h.EnqueueJson(299, json);

			var svc = CreateService(h);
			var res = await svc.ExecuteAsync(MakeReq());

			Assert.AreEqual(299, res.StatusCode);
			Assert.AreEqual(@"[{""column1"":""This is column1 data ROW1"",""column2"":""This is column2 data ROW1""},{""column1"":""This is column1 data ROW2"",""column2"":""This is column2 data ROW2""}]", res.Data);
		}

		[TestMethod]
		public async Task Status404()
		{
			var h = new QueueHttpMessageHandler();
			h.EnqueueJson(404, null);

			var svc = CreateService(h);
			var res = await svc.ExecuteAsync(MakeReq());

			Assert.AreEqual(404, res.StatusCode);
			Assert.IsNull(res.Data);
		}

		[TestMethod]
		public async Task RetryCode()
		{
			var h = new QueueHttpMessageHandler();
			h.EnqueueJson(429, @"{""msg"":""busy1""}");
			h.EnqueueJson(503, @"{""msg"":""busy2""}");
			h.EnqueueJson(504, @"{""msg"":""busy2""}");

			var svc = CreateService(h);
			var res = await svc.ExecuteAsync(MakeReq());

			Assert.AreEqual(500, res.StatusCode);
			Assert.IsNull(res.Data);
		}

		[TestMethod]
		public async Task RetryCodeto200()
		{
			var h = new QueueHttpMessageHandler();
			h.EnqueueJson(503, @"{""msg"":""busy""}");
			h.EnqueueJson(200, @"[{""column1"":""This is column1 data ROW1"",""column2"":""This is column2 data ROW1""},{""column1"":""This is column1 data ROW2"",""column2"":""This is column2 data ROW2""}]");

			var svc = CreateService(h);
			var res = await svc.ExecuteAsync(MakeReq());

			Assert.AreEqual(200, res.StatusCode);
			Assert.AreEqual(@"[{""column1"":""This is column1 data ROW1"",""column2"":""This is column2 data ROW1""},{""column1"":""This is column1 data ROW2"",""column2"":""This is column2 data ROW2""}]", res.Data);
		}

		[TestMethod]
		public async Task Status500_APIError()
		{
			var h = new QueueHttpMessageHandler();
			var svc = CreateService(h);

			var bad = new IC9L09914RequestModel { Sql = "", CdHanbaiten = "" };
			var res = await svc.ExecuteAsync(bad);

			Assert.AreEqual(500, res.StatusCode);
			Assert.IsNull(res.Data);
		}

		//[TestMethod]
		//public async Task Status500_ConfigError()
		//{
		//	var h = new QueueHttpMessageHandler();
		//	var svc = CreateService(h);
		//	var res = await svc.ExecuteAsync(MakeReq());

		//	Assert.AreEqual(500, res.StatusCode);
		//	Assert.IsNull(res.Data);
		//}

		[TestMethod]
		public async Task Status500()
		{
			var h = new QueueHttpMessageHandler();
			var json = @"{""errorMessage"":""error""}";

			h.EnqueueJson(500, json);

			var svc = CreateService(h);
			var res = await svc.ExecuteAsync(MakeReq());

			Assert.AreEqual(500, res.StatusCode);
			Assert.AreEqual(@"{""errorMessage"":""error""}", res.Data);

		}
	}
}

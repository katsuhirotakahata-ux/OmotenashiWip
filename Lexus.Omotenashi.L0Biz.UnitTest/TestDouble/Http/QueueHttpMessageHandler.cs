using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace UnitTest.TestDouble.Http
{
	internal sealed class QueueHttpMessageHandler : HttpMessageHandler
	{
		private readonly Queue<Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>>> _queue
			= new Queue<Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>>>();

		public void Enqueue(HttpResponseMessage response)
		{
			if (response == null) throw new ArgumentNullException("response");
			_queue.Enqueue((req, ct) => Task.FromResult(response));
		}

		public void EnqueueJson(int statusCode, string json)
		{
			var msg = new HttpResponseMessage((HttpStatusCode)statusCode);
			msg.Content = new StringContent(json ?? string.Empty, Encoding.UTF8);
			msg.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
			Enqueue(msg);
		}

		protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
		{
			if (_queue.Count == 0)
				throw new InvalidOperationException("QueueHttpMessageHandler: レスポンスがキューにありません。テスト前に Enqueue してください。");

			return _queue.Dequeue().Invoke(request, cancellationToken);
		}
	}
}

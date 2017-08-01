using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Remoting.Proxies;
using System.Runtime.Remoting.Messaging;
using System.Reflection;
using System.Configuration;
using Lexus.Omotenashi.Common.Util;
using System.Diagnostics;

namespace Lexus.Omotenashi.Common.MVCUtil
{
    public class DbProxy<TInterface> : RealProxy
    {
        /// <summary>
        /// 設定ファイルのキーの接頭辞
        /// </summary>
        private const string Prefix = "Lexus.Omotenashi.Common.";
        private static readonly string ProxyOnOff = ConfigurationManager.AppSettings[Prefix + "DbAccessProxy"];
        private TInterface target;

        public DbProxy(TInterface i_f)
            : base(typeof(TInterface))
        {
            this.target = i_f;
        }

        public override IMessage Invoke(IMessage msg)
        {
            IMethodMessage mm = msg as IMethodMessage;

            MethodInfo method = (MethodInfo)mm.MethodBase;
            object[] args = mm.Args;
            StringBuilder sb = new StringBuilder();
            sb.Append(target.GetType().FullName + ".");
            sb.Append(method.Name + ": Start(");
            for (int i = 0; i < args.Length; i++)
            {
                if (i > 0)
                {
                    sb.Append(",");
                }
                if (args[i] != null)
                {
                    sb.Append(args[i].ToString());
                }
                else
                {
                    sb.Append("<out>");
                }
            }
            sb.Append(")");
            Log.Info(sb.ToString());

            var watch = Stopwatch.StartNew();
            object ret;
            try
            {
                ret = method.Invoke(target, args);
            }
            catch (Exception ex)
            {
                Log.Error("Exception happend in " + target.GetType().FullName + "/" + ex.InnerException);
                throw ex.InnerException;
            }
            double elapsed = watch.ElapsedMilliseconds;
            sb = new StringBuilder();
            sb.Append(target.GetType().FullName + ".");
            sb.Append(method.Name + ": End (Elapsed.." + elapsed + ")");
            sb.Append(" " + ret);
            Log.Info(sb.ToString());

            return new ReturnMessage(
                ret, args, args.Length, mm.LogicalCallContext, (IMethodCallMessage)msg);
        }

        public static TTarget Create<TTarget>(TTarget inter)
        {
            if (!string.IsNullOrEmpty(ProxyOnOff) && ProxyOnOff == "ON")
            {
                BizProxy<TTarget> proxy = new BizProxy<TTarget>(inter);
                TTarget ret = (TTarget)proxy.GetTransparentProxy();
                return ret;
            }
            else
            {
                return inter;
            }
        }
    }
}

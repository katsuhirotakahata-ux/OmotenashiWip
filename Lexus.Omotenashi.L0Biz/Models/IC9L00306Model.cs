using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Models
{
	/// <summary>
	/// ウォッチ用設定値情報
	/// </summary>
	public class IC9L00306Model
	{


		/// <summary>
		/// 洗車機能使用有無
		/// </summary>
		public string UseWashFunc { get; set; }

        /// <summary>
        /// 作業完了前通知使用有無
        /// </summary>
        public string UseNotifyBeforeCompleteFunc { get; set; }
	}
}

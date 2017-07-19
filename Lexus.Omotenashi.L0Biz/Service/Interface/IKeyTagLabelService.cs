using Lexus.Omotenashi.L0Biz.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface IKeyTagLabelService
    {
        /// <summary>
        /// 鍵タグを印刷します。
        /// </summary>
        /// <remarks>
        /// 新規お客様の場合は印刷しません。
        /// </remarks>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="isAsync">非同期で処理するか否か。省略時は非同期で処理する</param>
        void Print(string kaisyaCd, string tenpoCd, decimal rttCd, bool isAsync = true);
    }
}

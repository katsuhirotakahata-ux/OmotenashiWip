using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.L2DbAccess.DTO;

namespace Lexus.Omotenashi.L2Biz.Service.Interface
{
    /// <summary>
    /// SC9L20117_詳細画面サービスのInterface
    /// </summary>
    public interface ISC9L20117Service
    {

        /// 洗車情報を取得
        /// </summary>
        /// <returns>洗車情報</returns>
        List<SC9L20117Detail> GetWashCarInfo();
    }
}

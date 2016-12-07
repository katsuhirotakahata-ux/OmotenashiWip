using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;

namespace Lexus.Omotenashi.L3DbAccess.Interface
{
    /// <summary>
    /// IC9L30328_顧客詳細情報取得IFのデータアクセスInterface
    /// </summary>
    public interface IIC9L30328Repository
    {
        /// <summary>
        /// 顧客情報を取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cdNotifyVisit">来店通知ID</param>
        /// <param name="customerId">顧客ID</param>
        /// <returns>顧客情報</returns>
        DataTable GetCustomerInfo(string kaisyaCd, string tenpoCd, string cdNotifyVisit, string customerId);

        /// <summary>
        /// 呈茶実績情報を取得する
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cdNotifyVisit">来店通知ID</param>
        /// <param name="customerId">顧客ID</param>
        /// <returns>呈茶実績情報</returns>
        DataTable GetDrinkInfo(string kaisyaCd, string tenpoCd, string cdNotifyVisit, string customerId);
    }
}

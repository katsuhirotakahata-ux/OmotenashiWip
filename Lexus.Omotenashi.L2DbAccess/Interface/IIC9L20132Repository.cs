using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;

namespace Lexus.Omotenashi.L2DbAccess.Interface
{
    /// <summary>
    /// IC9L20132_カメラ設置場所一覧取得IFのデータアクセスInterface
    /// </summary>
    public interface IIC9L20132Repository
    {
        /// <summary>
        /// ゲートカメラ情報を取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>ゲートカメラ情報</returns>
        DataTable GetGateCameraInfo(string kaisyaCd, string tenpoCd);
    }
}

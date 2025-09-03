using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    /// <summary>
    /// ふりわけくんデータ取得API
    /// </summary>
    public interface IIC9L09914Service
    {
        Task<IC9L09914ResponseModel> ExecuteAsync(IC9L09914RequestModel request);
    }
}

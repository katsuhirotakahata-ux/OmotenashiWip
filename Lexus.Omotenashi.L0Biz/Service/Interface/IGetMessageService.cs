using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public enum Msg
    {
        MSG00000001, // システムエラー
        MSG00000002, // DB接続エラー
        MSG00000003, // DB接続エラー
        MSG00000004, // DB接続エラー
        MSG00000005, // DB接続エラー
    }

    public interface IGetMessageService
    {
        string GetMessage(Msg message, string cdKaisya, string cdTenpo);
    }
}

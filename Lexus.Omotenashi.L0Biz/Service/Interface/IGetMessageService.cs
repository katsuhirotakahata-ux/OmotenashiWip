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

        // L2関連メッセージ
        MSG20115001,
        MSG20115002,
        MSG20115003,
        MSG20115004,
        MSG20115005,
        MSG20115006,
        MSG20115007,
        MSG20116001,
    }

    public interface IGetMessageService
    {
        string GetMessage(Msg message, string cdKaisya, string cdTenpo);
    }
}

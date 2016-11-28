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
        MSG20115001, //各操作時の排他エラーメッセージ
        MSG20115002, //顔写真チップの来店通知チップへのD&D処理失敗時のエラーメッセージ
        MSG20115003, //顔写真チップの削除処理失敗時のエラーメッセージ
        MSG20115004, //受付完了処理失敗時のエラーメッセージ
        MSG20115005, //来店通知情報の削除処理失敗時のエラーメッセージ
        MSG20115006, //来店通知情報の削除取消処理失敗時のエラーメッセージ
        MSG20115007, //来店通知情報の非通知取消処理失敗時のエラーメッセージ
        MSG20116001, //登録ボタン押下時の排他エラーメッセージ
        MSG20124001, //非通知車両情報の登録時の排他エラーメッセージ
        MSG20124002, //非通知車両情報の登録処理失敗時のエラーメッセージ

    }

    public interface IGetMessageService
    {
        string GetMessage(Msg message, string cdKaisya, string cdTenpo);
    }
}

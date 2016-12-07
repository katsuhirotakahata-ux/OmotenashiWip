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

        // L0関連メッセージ
        MSG00215001, // 詳細画面:来店者メモ情報登録に失敗した時のエラーメッセージ
        MSG00216001, // 呈茶指示取消に失敗した時のエラーメッセージ
        MSG00216002, // 呈茶実績登録に失敗した時のエラーメッセージ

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


        // L3関連メッセージ
        MSG30313001, // 飲み物マスタ登録失敗時のエラーメッセージ
        MSG30313002, // 新規飲み物の登録限界時のエラーメッセージ
        MSG30313003, // 重複した飲み物を登録しようとした時のエラーメッセージ
        MSG30321001, // スタッフ在店設定の登録に失敗した時のエラーメッセージ
        MSG30328001, // 満席フラグ更新失敗時のエラーメッセージ


    }

    public interface IGetMessageService
    {
        string GetMessage(Msg message, string cdKaisya, string cdTenpo);
    }
}

const MSG001 = "区分が未選択です。リストから対象となる区分を選択してください。";
const MSG002 = "文書名が空白です。文書名を入力してください。";
const MSG003 = "文書名に登録出来る桁数を超えています。入力内容の見直しを行ってください。";
const MSG004 = "用途が空白です。用途を入力してください。";
const MSG005 = "用途に登録出来る桁数を超えています。入力内容の見直しを行ってください。";
const MSG006 = "添付ファイルが設定されていません。添付ファイルを設定してください。";
//2020/7/13 Upd STA
const MSG007 = "区分が申請書類の場合、送付先区分を設定してください。";
//2020/7/13 Upd END
const MSG008 = "添付ファイルの上書きを行いますが、よろしいでしょうか。";

const chkKijyunPath_Report = "./Documents/Report/";
const chkKijyunPath_Manual = "./Documents/Manual/";


//**************************************************************** 
//* 機　能： ファイルアップロード画面の入力チェック 
//*          エラーがない時は確認画面遷移処理を呼び出す 
//****************************************************************/
function InputCheck() {
    var Msg = document.getElementById("ContentPlaceHolder1_lbl_UploadMes");
    Msg.textContent = "";

    //区分チェック
    if ($("#ContentPlaceHolder1_ddl_Kubun").val() == "0") {
        Msg.textContent = MSG001;
        return;
    }

    //文書名チェック
    if ($("#ContentPlaceHolder1_txt_Bunsyo").val() == "") {
        Msg.textContent = MSG002;
        return;
    }
    var strBunsyo = $("#ContentPlaceHolder1_txt_Bunsyo").val()
    var strBunsyo_rep = strBunsyo.replace(/\r?\n/g, '<br />')
    if (strBunsyo_rep.byteLen() > 200) {
        Msg.textContent = MSG003;
        return;
    }

    //用途チェック
    if ($("#ContentPlaceHolder1_txt_Yoto").val() == "") {
        Msg.textContent = MSG004;
        return;
    }
    var strYoto = $("#ContentPlaceHolder1_txt_Yoto").val()
    var strYoto_rep = strYoto.replace(/\r?\n/g, '<br />')
    if (strYoto_rep.byteLen() > 1000) {
        Msg.textContent = MSG005;
        return;
    }

    //添付ファイル確認
    if ($("#ContentPlaceHolder1_txt_TempFile").val() == "") {
        Msg.textContent = MSG006;
        return;
    }

    //相関項目チェック
    if ($("#ContentPlaceHolder1_ddl_Kubun").val() == "1") {
        if ($("#ContentPlaceHolder1_ddl_SofuKbn").val() == "0") {
            Msg.textContent = MSG007;
            return;
        }
    }

    if ($("#ContentPlaceHolder1_ddl_Kubun").val() == "1") {
        //区分が申請書類の場合
        if ($("#ContentPlaceHolder1_txt_TempFile").val().indexOf(chkKijyunPath_Report) == -1) {
            //添付ファイル名がサーバー上に存在するか確認
            PageMethods.ChkFileUpload(
                $("#ContentPlaceHolder1_txt_TempFile").val(),
                $("#ContentPlaceHolder1_ddl_Kubun").val(),
                onSuccess,
                onError
            );
        } else {
            $("#ContentPlaceHolder1_btnConf").click();
        }
    } else if ($("#ContentPlaceHolder1_ddl_Kubun").val() == "2") {
        //区分がマニュアルの場合
        if ($("#ContentPlaceHolder1_txt_TempFile").val().indexOf(chkKijyunPath_Manual) == -1) {
            //添付ファイル名がサーバー上に存在するか確認
            PageMethods.ChkFileUpload(
                $("#ContentPlaceHolder1_txt_TempFile").val(),
                $("#ContentPlaceHolder1_ddl_Kubun").val(),
                onSuccess,
                onError
            );
        } else {
            $("#ContentPlaceHolder1_btnConf").click();
        }
    }
}

function onSuccess(result, userContext, methodName) {
    if (result == "true") {
        var result = confirm(MSG008);
        if (result == false) {
            return;
        } else {

            $("#ContentPlaceHolder1_btnConf").click();
        }
    } else {

        $("#ContentPlaceHolder1_btnConf").click();
    }
}



function onError(result, currentContext, methodName) {
    alert('error:' + result.get_message());
}


//**************************************************************** 
//* 機　能： 対象文字列のバイト数を計算(SJIS用) 
//* 戻り値： バイト数 
//****************************************************************/ 
String.prototype.byteLen = function () {

    var str = this.toString();
    var len = str.length;
    var i, cd, blen = 0;

    for (i = 0; i < len; i++) {
        blen += 2;
        cd = str.charCodeAt(i);
        if (0x20 <= cd && cd <= 0x7e) {
            blen--;
        }
        if (0xff61 <= cd && cd <= 0xff9f) {
            blen--;
        }
    }

    return blen;
}
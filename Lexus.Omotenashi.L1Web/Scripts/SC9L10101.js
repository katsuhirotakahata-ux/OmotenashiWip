//
function dateSubmit() {
    var date = $('.day-picker-j').val();
    $("#filterForm").append('<input name="date" type="hidden" value="' + date + '" />');
    $("#filterForm").submit();
}
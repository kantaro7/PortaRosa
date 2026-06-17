function Notificaciones(data) {
    toastr.options.progressBar = true;
    toastr.options.positionClass = "toast-bottom-right";
    if (data.OperacionSatisfactoria) {
        toastr.success(data.Mensaje, { timeOut: 7000 })
    } else {
        toastr.error(data.Mensaje, '', { timeOut: 7000 })
    }  
}

function beginLoader() {
    $("#Btn-Guardar").enabled = true;
    $("#cont-loader").show();
}
function completeLoader() {
    $("#Btn-Guardar").enabled = false;
    $("#cont-loader").hide();
    $('#IngredienteAdicionalesScrool').perfectScrollbar();
    $('#IngredienteAdicionalesCarritoScrool').perfectScrollbar();
}
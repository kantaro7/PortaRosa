function Notificaciones(data) {
    toastr.options.progressBar = true;
    toastr.options.positionClass = "toast-bottom-right";
    toastr.options.preventDuplicates = true;
    if (data.OperacionSatisfactoria) {
        toastr.success(data.Mensaje, { timeOut: 7000 })
    } else {
        toastr.error(data.Mensaje, '', { timeOut: 7000 })
    }  
}

function beginLoader() {
    $("#Btn-Guardar").enabled = true;
    $("#cont-loader").show();
    if ($('#btnEntrar').length) {
        $("#btnEntrar").prop("disabled", true);  
    }
}
function completeLoader() {
    $("#Btn-Guardar").enabled = false;
    $("#cont-loader").hide();
    if ($('#btnEntrar').length) {
        $("#btnEntrar").prop("disabled", false);
    }  
}
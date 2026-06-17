////*************************************************** DOCUMENTACION ******************************************************************////
//// FUNCIONALIDAD DE VALIDACION (SOLO VALIDAR QUE SE CUMPLAN CONDICIONES DE FORMATO EN EL CAMPO)                                       ////
////                                                                                                                                    ////
//// En Lineas Generales Esta libreria Funciona bajo la integracion de las Clases CSS con Javascript a traves de los querySelector,      ////
//// para luego a traves de un AddEventlistener aplicado al evento keyup se pueda aplicar las distintas funciones para validacion       ////
//// de cada uno de los campos (ejemplo: el campo URL utlizara el queryselector(.URL) Calquier Control Bajo la Clase URL Presentara     ////
//// Estas Funcionalidades, se Realizo de Esta Manera Para Facilitar la Escritura de Codigo                                             ////
////                                                                                                                                    ////
//// Ejemplo:                                                                                                                           ////
//// URL = document.querySelector('.URL');                                                                                              ////
//// URL.addEventListener('keyup', function () { Validate(GeneralCondition.URL, URL) }, false);                                         ////
//// Validate Es una Funcion Generica en la cual se trabaja a traves de dos parametros el Primero GeneralCondition el cual es un        ////
//// arreglo de Variables con todas las Expresiones Regulares de Campos Comunes o las Mas Utlizadas                                     ////
////                                                                                                                                    ////
//// Ejemplo:                                                                                                                           ////
//// var GeneralCondition = { AnyMinus: Expr..,AnyMayus:ExpReg...,......Fech: ExprReg...,IP:ExprReg.., IPV6 : ExprReg,...etc};          ////
////                                                                                                                                    ////
////  FUNCIONALIDADES DE VALIDACION GENERICA                                                                                            ////
////                                                                                                                                    ////     
////  GeneralCondition.AnyMinus             //EXPRESION PARA VALIDAR LA EXISTENCIA DE ALGUNA MINUSCULA                                  ////
////  GeneralCondition.AnyMayus             //EXPRESION PARA VALIDAR LA EXISTENCIA DE ALGUNA MINUSCULA                                  ////
////  GeneralCondition.AnyNumber            //EXPRESION PARA VALIDAR LA EXISTENCIA DE ALGUNA MINUSCULA                                  ////
////  GeneralCondition.AnySpecialChar       //EXPRESION PARA VALIDAR LA EXISTENCIA DE ALGUNA MINUSCULA                                  ////
////  GeneralCondition.URL                  //EXPRESION VALIDANTE DE URL                                                                ////
////  GeneralCondition.Teleph               //EXPRESION VALIDANTE DE TELEFONO                                                           ////
////  GeneralCondition.Fech                 //EXPRESION VALIDANTE DE FECHAS                                                             ////
////  GeneralCondition.Ced                  //EXPRESION VALIDANTE DE CEDULA                                                             ////
////  GeneralCondition.IP                   //EXPRESION VALIDANTE DE DIRECCIONES IPV4                                                   ////
////  GeneralCondition.IPV6                 //EXPRESION VALIDANTE DE DIRECCIONES IPV6                                                   ////
////                                                                                                                                    ////
//// function WhiteListValidate(Caracts) { }  -- Para Esta funcion en particular debe suministrarse cuales seran los caracteres         ////
////                                             no permitdos o los caracteres que Invalidan El Campo                                   ////
////                                                                                                                                    ////
////                                                                                                                                    ////
//// FUNCIONALIDAD DE RESTRICCION DE CARACTERES (NO PERMITIR QUE EL USUARIO INTRODUZCA SOLO UN PAR DE CARACTERES)                       ////
//// Estas funciones ocurren solo en el Evento KeyPress, invocado en el Formulario HTML                                                 ////
////                                                                                                                                    ////
////                                                                                                                                    ////
////   Nota: el parametro e es el Evento (event)                                                                                        ////
////   function PermitirCaract(e,car) {}            Funcion en el cual se debe pasar por parametros los caracteres permitidos           ////
////   function RestringirCaract(e, car) {}          Funcion en el cual se debe pasar por parametros los caracteres no permitidos       ////
////                                                                                                                                    ////
////************************************************************************************************************************************////

//DECLARACION INICIAL DE OBJETOS Y VARIABLES
var _Maxlength = 5;

Password = document.querySelector('.Clave');

Telephone = document.querySelector('.Telephone');
URL = document.querySelector('.URL');
WhiteList = document.querySelector('.WhiteList');
Fecha = document.querySelector('.Fecha');
Cedula = document.querySelector('.Cedula');
Rif = document.querySelector('.Rif');
IP = document.querySelector('.IP');
IPV6 = document.querySelector('.IPV6');
Email = document.querySelector('.Email');
Entero = document.querySelector('.Entero');
Decimal = document.querySelector('.Decimal');


//ARREGLO DE VARIABLES PARA VALORES PERTIDOS (EXPRESIONES REGULARES SIMPLES)
var AllowedKeys =
    {
        Password: "a-zA-z0-9@*./-!#$%&()_+",
        Telephone: "0-9-",
        URL: "-a-zA-Z0-9@:%._/+~#=",
        Fecha: "0-9/",
        Cedula: "VE0-9",
        RIF: "VEJPG0-9",
        IP: "0-9.",
        IPV6: "0-9a-zA-Z:.",
        Email: "0-9A-Za-z@._",
        Entero: "0-9",
        Decimal: "0-9,"
    }

//ARREGLO DE VARIABLES (TEXTO DE AYUDA (LI,LABELS ETC.) QUE A TRAVES DE ESTILOS CSS INDICAN AL USUARIO SI LA CONDICION O FORMATO SE CUMPLIO)
var HelperText = {
    Lenght: document.querySelector('.helper-text .length'),
    AnyMinus: document.querySelector('.helper-text .lowercase'),
    AnyMayus: document.querySelector('.helper-text .uppercase'),
    AnyNumber: document.querySelector('.helper-text .Numerico'),
    AnySpecialChar: document.querySelector('.helper-text .special')
};

//ARREGLO DE FUNCIONES QUE A TRAVES DE EXPRESIONES REGULARES DEFINE CADA UNA DE LAS CONDICIONES A APLICAR PARA CADA CASO
var GeneralCondition =
    {
        AnyMinus: /^(?=.*[a-z]).+$/,
        AnyMayus: /^(?=.*[A-Z]).+$/,
        AnyNumber: /^(?=.*[0-9]).+$/,
        AnySpecialChar: /^(?=.*[_\W]).+$/,
        Teleph: /^\d{4}-\d{7}$/,
        Ced: /^([VEJPG]{1})([0-9]{7,9})$/,
        URL: /[-a-zA-Z0-9@:%._\+~#=]{2,256}\.[a-z]{2,6}\b([-a-zA-Z0-9@:%_\+.~#?&//=]*)/,
        IP: /\b(?:(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.){3}(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\b/,
        Fech: /^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((19|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((19|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((19|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$/,
        IPV6: /(([0-9a-fA-F]{1,4}:){7,7}[0-9a-fA-F]{1,4}|([0-9a-fA-F]{1,4}:){1,7}:|([0-9a-fA-F]{1,4}:){1,6}:[0-9a-fA-F]{1,4}|([0-9a-fA-F]{1,4}:){1,5}(:[0-9a-fA-F]{1,4}){1,2}|([0-9a-fA-F]{1,4}:){1,4}(:[0-9a-fA-F]{1,4}){1,3}|([0-9a-fA-F]{1,4}:){1,3}(:[0-9a-fA-F]{1,4}){1,4}|([0-9a-fA-F]{1,4}:){1,2}(:[0-9a-fA-F]{1,4}){1,5}|[0-9a-fA-F]{1,4}:((:[0-9a-fA-F]{1,4}){1,6})|:((:[0-9a-fA-F]{1,4}){1,7}|:)|fe80:(:[0-9a-fA-F]{0,4}){0,4}%[0-9a-zA-Z]{1,}|::(ffff(:0{1,4}){0,1}:){0,1}((25[0-5]|(2[0-4]|1{0,1}[0-9]){0,1}[0-9]).){3,3}(25[0-5]|(2[0-4]|1{0,1}[0-9]){0,1}[0-9])|([0-9a-fA-F]{1,4}:){1,4}:((25[0-5]|(2[0-4]|1{0,1}[0-9]){0,1}[0-9]).){3,3}(25[0-5]|(2[0-4]|1{0,1}[0-9]){0,1}[0-9]))/,
        Email: /^(([^<>()[\]\\.,;:\s@\"]+(\.[^<>()[\]\\.,;:\s@\"]+)*)|(\".+\"))@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\])|(([a-zA-Z\-0-9]+\.)+[a-zA-Z]{2,}))$/,
        Entero: /^\d+$/,
        Decimal: /^\d+(\,\d{1,10})?$/
    }

//ARREGLO DE FUNCIONES QUE A TRAVES DE CONDICIONES LOGICAS VALIDA LOS CAMPOS
var CustomCondition =
    {
        MaxLengthCond: function (MaxValue, ControlValueLenght) {
            return ControlValueLenght >= MaxValue
        },
        WhiteList: function (Caracts, Valor) {
            return !(new RegExp("[" + Caracts + "]").test(Valor));
        }
    }

//FUNCION VALIDANTE GENERICA - Se Debe Introducir Como Parametros La Condicion a Aplicar Usando La Variable GenericCondition y el Control Donde Se Aplicara La Condicion
function Validate(GenCondition, Control) {
    if (GenCondition.test(Control.value)) {
        addClass(Control, 'valid');
    } else {
        removeClass(Control, 'valid');
    }
}

//FUNCION VALIDANTE DE PASSWORD
function ValidatePassword(MaxValue) {
    AddClassControlHelp(GeneralCondition.AnyMinus.test(Password.value), HelperText.AnyMinus);
    AddClassControlHelp(GeneralCondition.AnyMayus.test(Password.value), HelperText.AnyMayus);
    AddClassControlHelp(GeneralCondition.AnyNumber.test(Password.value), HelperText.AnyNumber);
    AddClassControlHelp(GeneralCondition.AnySpecialChar.test(Password.value), HelperText.AnySpecialChar);
    AddClassControlHelp(CustomCondition.MaxLengthCond(MaxValue, Password.value.length), HelperText.Lenght);

    if (GeneralCondition.AnyMinus.test(Password.value) && GeneralCondition.AnyMayus.test(Password.value) && GeneralCondition.AnyNumber.test(Password.value) &&
        GeneralCondition.AnySpecialChar.test(Password.value) && CustomCondition.MaxLengthCond(MaxValue, Password.value.length)) {
        addClass(Password, 'valid');
    } else {
        removeClass(Password, 'valid');
    }
        
}
//FUNCION VALIDANTE DE WHITELIST
function ValidateWhiteList(Caracts, Control) {
    if (CustomCondition.WhiteList(Caracts, Control.value))
        addClass(Control, 'valid');
    else
        removeClass(Control, 'valid');

}

//FUNCION VALIDANTE DE RIF
function ValidateRif() {

    var bResultado = false;
    var iFactor = 0;
    var sRif = Rif.value.replace("-", "");
    var sPrimerCaracter = sRif.substring(0, 1).toUpperCase();

    switch (sPrimerCaracter) {
        case "V": iFactor = 1; break;
        case "E": iFactor = 2; break;
        case "J": iFactor = 3; break;
        case "P": iFactor = 4; break;
        case "G": iFactor = 5; break;
    }
    if (iFactor > 0) {
        var suma = (sRif.substr(8, 1) * 2)
                   + (sRif.substr(7, 1) * 3)
                   + (sRif.substr(6, 1) * 4)
                   + (sRif.substr(5, 1) * 5)
                   + (sRif.substr(4, 1) * 6)
                   + (sRif.substr(3, 1) * 7)
                   + (sRif.substr(2, 1) * 2)
                   + (sRif.substr(1, 1) * 3)
                   + (iFactor * 4);

        var dividendo = parseInt(suma / 11);
        var DividendoEntero = parseInt(dividendo);
        var resto = 11 - (suma - DividendoEntero * 11);

        if (resto >= 10 || resto < 1)
            resto = 0;
        
        if (sRif.substr(9, 1) === (resto.toString()) && sRif.length < 11 && sRif.length > 1) {
            addClass(Rif, 'valid'); //Valido
        }
        else {
            removeClass(Rif, 'valid');
        }

    }
}

//***************************************************************************************************************************************************************************//

//**********************************************************  FUNCIONES GENERICAS O DE AYUDA (CSS,BROWSER, UTLIDADES) *******************************************************//
//FUNCION QUE TOMA EL ELEMENTO HTML Y LE ADHIERE LA CLASE CSS SUMINISTRADA 
function addClass(el, className) {
    if (el.classList)
        el.classList.add(className);
    else
        el.className += ' ' + className;
}

//FUNCION QUE TOMA EL ELEMENTO HTML Y REMUEVE LA CLASE PROPORCIONADA
function removeClass(el, className) {
    if (el.classList)
        el.classList.remove(className);
    else
        el.className = el.className.replace(new RegExp('(^|\\b)' + className.split(' ').join('|') + '(\\b|$)', 'gi'), ' ');
}

//FUNCION PARA AGREGAR LA CLASE VALID A CONTROLES DE AYUDA O TEXTOS DE AYUDA EJEMPLO LABELS,LI, ETC.
function AddClassControlHelp(ValueCondition, Control) {
    if (ValueCondition) {
        addClass(Control, 'valid');
        addClass(Control, 'fa');
        addClass(Control, 'fa-check-circle');
    } else {
        removeClass(Control, 'valid');
        removeClass(Control, 'fa');
        removeClass(Control, 'fa-check-circle');
    }
}

//VARIABLE PARA DETERMINAR SI LA PAGINA WEB SE DESPLIEGA A TRAVES DE UN DISPOSITIVO MOVIL
var EsMovil = {
    Verificar: function () {
        return (/(android|bb\d+|meego).+mobile|avantgo|bada\/|blackberry|blazer|compal|elaine|fennec|hiptop|iemobile|ip(hone|od)|iris|kindle|lge |maemo|midp|mmp|netfront|opera m(ob|in)i|palm( os)?|phone|p(ixi|re)\/|plucker|pocket|psp|series(4|6)0|symbian|treo|up\.(browser|link)|vodafone|wap|windows (ce|phone)|xda|xiino|android|ipad|playbook|silk/i.test(navigator.userAgent || navigator.vendor || window.opera) || /1207|6310|6590|3gso|4thp|50[1-6]i|770s|802s|a wa|abac|ac(er|oo|s\-)|ai(ko|rn)|al(av|ca|co)|amoi|an(ex|ny|yw)|aptu|ar(ch|go)|as(te|us)|attw|au(di|\-m|r |s )|avan|be(ck|ll|nq)|bi(lb|rd)|bl(ac|az)|br(e|v)w|bumb|bw\-(n|u)|c55\/|capi|ccwa|cdm\-|cell|chtm|cldc|cmd\-|co(mp|nd)|craw|da(it|ll|ng)|dbte|dc\-s|devi|dica|dmob|do(c|p)o|ds(12|\-d)|el(49|ai)|em(l2|ul)|er(ic|k0)|esl8|ez([4-7]0|os|wa|ze)|fetc|fly(\-|_)|g1 u|g560|gene|gf\-5|g\-mo|go(\.w|od)|gr(ad|un)|haie|hcit|hd\-(m|p|t)|hei\-|hi(pt|ta)|hp( i|ip)|hs\-c|ht(c(\-| |_|a|g|p|s|t)|tp)|hu(aw|tc)|i\-(20|go|ma)|i230|iac( |\-|\/)|ibro|idea|ig01|ikom|im1k|inno|ipaq|iris|ja(t|v)a|jbro|jemu|jigs|kddi|keji|kgt( |\/)|klon|kpt |kwc\-|kyo(c|k)|le(no|xi)|lg( g|\/(k|l|u)|50|54|\-[a-w])|libw|lynx|m1\-w|m3ga|m50\/|ma(te|ui|xo)|mc(01|21|ca)|m\-cr|me(rc|ri)|mi(o8|oa|ts)|mmef|mo(01|02|bi|de|do|t(\-| |o|v)|zz)|mt(50|p1|v )|mwbp|mywa|n10[0-2]|n20[2-3]|n30(0|2)|n50(0|2|5)|n7(0(0|1)|10)|ne((c|m)\-|on|tf|wf|wg|wt)|nok(6|i)|nzph|o2im|op(ti|wv)|oran|owg1|p800|pan(a|d|t)|pdxg|pg(13|\-([1-8]|c))|phil|pire|pl(ay|uc)|pn\-2|po(ck|rt|se)|prox|psio|pt\-g|qa\-a|qc(07|12|21|32|60|\-[2-7]|i\-)|qtek|r380|r600|raks|rim9|ro(ve|zo)|s55\/|sa(ge|ma|mm|ms|ny|va)|sc(01|h\-|oo|p\-)|sdk\/|se(c(\-|0|1)|47|mc|nd|ri)|sgh\-|shar|sie(\-|m)|sk\-0|sl(45|id)|sm(al|ar|b3|it|t5)|so(ft|ny)|sp(01|h\-|v\-|v )|sy(01|mb)|t2(18|50)|t6(00|10|18)|ta(gt|lk)|tcl\-|tdg\-|tel(i|m)|tim\-|t\-mo|to(pl|sh)|ts(70|m\-|m3|m5)|tx\-9|up(\.b|g1|si)|utst|v400|v750|veri|vi(rg|te)|vk(40|5[0-3]|\-v)|vm40|voda|vulc|vx(52|53|60|61|70|80|81|83|85|98)|w3c(\-| )|webc|whit|wi(g |nc|nw)|wmlb|wonu|x700|yas\-|your|zeto|zte\-/i.test((navigator.userAgent || navigator.vendor || window.opera).substr(0, 4)))
    }
}


//***************************************************************************************************************************************************************************//


//**********************************************************  LISTENER O ESCUCHAS (ASOCIACION DE EVENTOS A CONTROLES) *********************************************************//

if (Password) {


    Password.addEventListener('keyup', function () { ValidatePassword(_Maxlength) }, false);
    if (EsMovil.Verificar()) {
        Password.addEventListener('keyup', function (e) { PermitirCaractMovil(e, AllowedKeys.Password, Password); }, false);
    }
    else {
        Password.addEventListener('keypress', function (e) { PermitirCaract(e, AllowedKeys.Password); }, false);
    }
}

if (Telephone) {
    Telephone.addEventListener('keyup', function () { Validate(GeneralCondition.Teleph, Telephone) }, false);
    if (EsMovil.Verificar()) {
        Telephone.addEventListener('keyup', function (e) { PermitirCaractMovil(e, AllowedKeys.Telephone, Telephone); }, false);
    }
    else {
        Telephone.addEventListener('keypress', function (e) { PermitirCaract(e, AllowedKeys.Telephone); }, false);
    }
}
if (URL) {
    URL.addEventListener('keyup', function () { Validate(GeneralCondition.URL, URL) }, false);
    if (EsMovil.Verificar()) {
        URL.addEventListener('keyup', function (e) { PermitirCaractMovil(e, AllowedKeys.URL, URL); }, false);
    }
    else {
        URL.addEventListener('keypress', function (e) { PermitirCaract(e, AllowedKeys.URL); }, false);
    }
}
if (Fecha) {
    Fecha.addEventListener('keyup', function () { Validate(GeneralCondition.Fech, Fecha) }, false);
    if (EsMovil.Verificar()) {
        Fecha.addEventListener('keyup', function (e) { PermitirCaractMovil(e, AllowedKeys.Fecha, Fecha); }, false);
    }
    else {
        Fecha.addEventListener('keypress', function (e) { PermitirCaract(e, AllowedKeys.Fecha); }, false);
    }
}
if (Cedula) {
    Cedula.addEventListener('keyup', function () { Validate(GeneralCondition.Ced, Cedula) }, false);
    if (EsMovil.Verificar()) {
        Cedula.addEventListener('keyup', function (e) { PermitirCaractMovil(e, AllowedKeys.Cedula, Cedula); }, false);
    }
    else {
        Cedula.addEventListener('keypress', function (e) { PermitirCaract(e, AllowedKeys.Cedula); }, false);
    }
}
if (IP) {
    IP.addEventListener('keyup', function () { Validate(GeneralCondition.IP, IP) }, false);
    if (EsMovil.Verificar()) {
        IP.addEventListener('keyup', function (e) { PermitirCaractMovil(e, AllowedKeys.IP, IP); }, false);
    }
    else {
        IP.addEventListener('keypress', function (e) { PermitirCaract(e, AllowedKeys.IP); }, false);
    }
}
if (IPV6) {
    IPV6.addEventListener('keyup', function () { Validate(GeneralCondition.IPV6, IPV6) }, false);
    if (EsMovil.Verificar()) {
        IPV6.addEventListener('keyup', function (e) { PermitirCaractMovil(e, AllowedKeys.IPV6, IPV6); }, false);
    }
    else {
        IPV6.addEventListener('keypress', function (e) { PermitirCaract(e, AllowedKeys.IPV6); }, false);
    }
}
if (Rif) {
    Rif.addEventListener('keyup', ValidateRif, false);

    if (EsMovil.Verificar()) {
        Rif.addEventListener('keyup', function (e) { PermitirCaractMovil(e, AllowedKeys.RIF, Rif); }, false);
    }
    else {
        Rif.addEventListener('keypress', function (e) { PermitirCaract(e, AllowedKeys.RIF); }, false);
    }
}
if (Email) {
    Email.addEventListener('keyup', function () { Validate(GeneralCondition.Email, Email) }, false);
    if (EsMovil.Verificar()) {
        Email.addEventListener('keyup', function (e) { PermitirCaractMovil(e, AllowedKeys.Email, Email); }, false);
    }
    else {
        Email.addEventListener('keypress', function (e) { PermitirCaract(e, AllowedKeys.Email); }, false);
    }
}
if (Entero) {
    Entero.addEventListener('keyup', function () { Validate(GeneralCondition.Entero, Entero) }, false);

    if (EsMovil.Verificar())
    {
        Entero.addEventListener('keyup', function (e) { PermitirCaractMovil(e, AllowedKeys.Entero, Entero); }, false);
    }
    else
    {
        Entero.addEventListener('keypress', function (e) { PermitirCaract(e, AllowedKeys.Entero); }, false);
    }    
}
if (Decimal) {
    Decimal.addEventListener('keyup', function () { Validate(GeneralCondition.Decimal, Decimal) }, false);

    if (EsMovil.Verificar()) {
        Decimal.addEventListener('keyup', function (e) { PermitirCaractMovil(e, AllowedKeys.Decimal, Decimal); }, false);
    }
    else {
        Decimal.addEventListener('keypress', function (e) { PermitirCaract(e, AllowedKeys.Decimal); }, false);
    }
}
if (WhiteList) {
    WhiteList.addEventListener('keyup', function () { ValidateWhiteList('ABC', WhiteList) });

    if (EsMovil.Verificar()) {
        WhiteList.addEventListener('keyup', function (e) { RestringirCaractMovil(e, "ABC", WhiteList); }, false);
    }
    else {
        WhiteList.addEventListener('keypress', function (e) { RestringirCaract(e, "ABC"); }, false);
    }
}

//PARA LA FUNCION WHITELIST SE PUEDE PASAR LOS CARACTERES QUE INVALIDAN EL STRING. SE BASA EN EL OPERADOR [] DE EXPRESIONES REGULARES EN EL CUAL LOS CARACTERES DENTRO DE LOS CORCHETES INVALIDAN LA OPERACION
//POR EJEMPLO:
//SI COLOCAMOS A-Z CUALQUIER LETRA MAYUSCULA INVALIDARA EL INPUT
//SI COLOCAMOS 0-9 CUALQUIER NUMERO INVALIDARA EL INPUT
//SI COLOCAMOS ABCadz,198*/ SOLO ESTOS CARACTERES INVALIDARAN EL INPUT


//***************************************************************************************************************************************************************************//


//***************************************    FUNCIONES PARA LA INHABILITACION DE TECLAS BAJO UN FORMATO DEFINIDO (WEB Y MOVIL)    *******************************************//

//****************************************** FUNCIONES PARA EMULAR MASCARAS O CARACTERES PERMITIDOS AL ESCRIBIR (MASKEDIT)  *************************************************//

//FUNCIONES PARA MOVIL
//FUNCION PARA DISPOSITIVOS MOVIL EN EL CUAL SE RESTRINGEN LOS VALORES, SE DEBE PASAR POR PARAMETRO LOS CARACTERES PERMITIDOS POR EJEMPLO: SOLO NUMEROS SE DEBA PASAR POR PARAMETROS 0-9

    function PermitirCaractMovil(e, car, Control) {
        var regex = new RegExp("[" + car + "]");
        if (!regex.test(Control.value.slice(-1)))
        {
            Control.value = Control.value.slice(0, -1)
        }
    }
    //FUNCION PARA DISPOSITIVOS MOVIL EN EL CUAL SE RESTRINGEN LOS VALORES,PERO SE DEBE PASAR POR PARAMETRO LOS CARACTERES A RESTRINGIR POR EJEMPLO: ACEPTA TODO EXCEPTO NUMERO PUES SE INTRODUCE 0-9
    function RestringirCaractMovil(e, car,Control) {
        var regex = new RegExp("[" + car + "]");
        if (regex.test(Control.value.slice(-1))) {
            Control.value = Control.value.slice(0, -1)
        } 
    }

    //FUNCIONES PARA WEB
    //FUNCION PARA WEB EN EL CUAL SE RESTRINGEN LOS VALORES, SE DEBE PASAR POR PARAMETRO LOS CARACTERES PERMITIDOS POR EJEMPLO: SOLO NUMEROS SE DEBA PASAR POR PARAMETROS 0-9
    function PermitirCaract(e, car) {
        var regex = new RegExp("[" + car + "]");

        if (e.keyCode === 8 || e.keyCode === 13 || e.keyCode === 116) {
            e.returnValue = true;   
        } else {
            if (!regex.test(String.fromCharCode(e.charCode))) {
                if (e.preventDefault)
                    e.preventDefault();
                else
                    e.returnValue = false;
            }
        }
        
        
    }
    //FUNCION PARA DISPOSITIVOS MOVIL EN EL CUAL SE RESTRINGEN LOS VALORES,PERO SE DEBE PASAR POR PARAMETRO LOS CARACTERES A RESTRINGIR POR EJEMPLO: ACEPTA TODO EXCEPTO NUMERO PUES SE INTRODUCE 0-9
    function RestringirCaract(e, car) {
        var regex = new RegExp("[" + car + "]");

        if (e.keyCode === 8 || e.keyCode === 13 || e.keyCode === 116)
        {
            e.returnValue = true;
        }
        else
        {
            if (regex.test(String.fromCharCode(e.charCode))) {
                if (e.preventDefault)
                    e.preventDefault();
                else
                    e.returnValue = false;
            }
        }
    }

//**************************************************************************************************************************************************************************//
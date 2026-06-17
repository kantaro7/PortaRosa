using System.Web;
using System.Web.Optimization;

namespace PortaRossa
{
    public class BundleConfig
    {
        // For more information on bundling, visit http://go.microsoft.com/fwlink/?LinkId=301862
        public static void RegisterBundles(BundleCollection bundles)
        {
            bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
                        "~/Scripts/jquery-{version}.js",
                        "~/Scripts/jquery-{version}.min.js"
                        ));

            bundles.Add(new ScriptBundle("~/bundles/jqueryval").Include(
                        "~/Scripts/jquery.validate*"));

            bundles.Add(new ScriptBundle("~/bundles/Ajax").Include(
                    "~/Scripts/jquery.unobtrusive-ajax.min.js"));

            bundles.Add(new ScriptBundle("~/bundles/Scripts").Include(
               "~/Content/js/jquery.js",
               "~/Content/js/jquery-1.8.3.min.js",
               "~/Content/content/js/plugins-2.3.js",
               "~/Content/js/bootstrap.min.js",
               "~/Content/js/jquery.dcjqaccordion.2.7.js",
               "~/Content/js/Validacion.js",
               "~/Content/DataTable/js/jquery.dataTables.min.js",
               "~/Content/DataTable/js/dataTables.responsive.min.js",
               "~/Content/DataTable/js/dataTables.bootstrap.min.js",
               "~/Content/DataTable/js/responsive.bootstrap.min.js",
               "~/Content/js/jquery.mask.js",
               "~/Content/DataTable/exportar-datatable/js/dataTables.buttons.min.js",
               "~/Content/DataTable/exportar-datatable/js/buttons.flash.min.js",
               "~/Content/DataTable/exportar-datatable/js/jszip.min.js",
               "~/Content/DataTable/exportar-datatable/js/pdfmake.min.js",
               "~/Content/DataTable/exportar-datatable/js/vfs_fonts.js",
               "~/Content/DataTable/exportar-datatable/js/buttons.html5.min.js",
               "~/Content/DataTable/exportar-datatable/js/buttons.print.min.js",
               "~/Content/DatePicker/moment/min/moment.min.js",
               "~/Content/DatePicker/moment/locale/es.js",
               "~/Content/DatePicker/js/bootstrap-datetimepicker.min.js",
               "~/Content/FileInput/js/fileinput.js",
               "~/Content/FileInput/js/locales/es.js",
               "~/Content/toastr/js/toastr.min.js",
               "~/Content/toastr/js/Notificaciones.js",
               "~/Scripts/ValidatorScriptCustom.js",
               "~/Content/perfectScroll/js/perfect-scrollbar.jquery.min.js",
               "~/Content/perfectScroll/js/perfect-scrollbar.min.js"
               ));



            // Use the development version of Modernizr to develop with and learn from. Then, when you're
            // ready for production, use the build tool at http://modernizr.com to pick only the tests you need.
            bundles.Add(new ScriptBundle("~/bundles/modernizr").Include(
                        "~/Scripts/modernizr-*"));

            bundles.Add(new ScriptBundle("~/bundles/bootstrap").Include(
                      "~/Scripts/bootstrap.js",
                      "~/Scripts/respond.js"));

            bundles.Add(new StyleBundle("~/Content/css").Include(
                       "~/Content/front-portaRossa.css",
                       "~/Content/font-awesome/css/font-awesome.css",
                       "~/Content/font-awesome-4.3.0/css/font-awesome.min.css",
                       "~/Content/main.css",
                        "~/Content/bootstrap.css",
                        "~/Content/DataTable/css/dataTables.bootstrap.min.css",
                        "~/Content/DataTable/css/responsive.bootstrap.min.css",
                        "~/Content/DataTable/css/font-awesome.min.css",
                        "~/Content/DataTable/css/iconos.css",
                        "~/Content/DataTable/exportar-datatable/css/buttons.dataTables.min.css",
                        "~/Content/DatePicker/css/bootstrap-datetimepicker.min.css",
                        "~/Content/FileInput/css/fileinput.css",
                        "~/Content/toastr/css/toastr.min.css",
                        "~/Content/perfectScroll/css/perfect-scrollbar.min.css"
                ));
            bundles.Add(new ScriptBundle("~/bundles/js-front-portaRossa").Include(
                       "~/Scripts/util.js",
                       "~/Scripts/unslider-min.js",
                        "~/Scripts/main.js"
                ));

        }
    }
}

using System.Web;
using System.Web.Optimization;

namespace PortaRosaApp
{
    public class BundleConfig
    {
        // For more information on bundling, visit http://go.microsoft.com/fwlink/?LinkId=301862
        public static void RegisterBundles(BundleCollection bundles)
        {
            bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
                        "~/Scripts/jquery-{version}.js"));

            bundles.Add(new ScriptBundle("~/bundles/jqueryval").Include(
                        "~/Scripts/jquery.validate*"));

            bundles.Add(new ScriptBundle("~/bundles/Ajax").Include(
                    "~/Scripts/jquery.unobtrusive-ajax.min.js"));

            // Use the development version of Modernizr to develop with and learn from. Then, when you're
            // ready for production, use the build tool at http://modernizr.com to pick only the tests you need.
            bundles.Add(new ScriptBundle("~/bundles/modernizr").Include(
                        "~/Scripts/modernizr-*"));

            bundles.Add(new ScriptBundle("~/bundles/bootstrap").Include(
                      "~/Scripts/bootstrap.js",
                      "~/Scripts/respond.js"));

            bundles.Add(new StyleBundle("~/Content/css").Include(
                      "~/Content/bootstrap.css",
                      "~/Content/site.css"));

            bundles.Add(new StyleBundle("~/BundleContent/Estilos").Include(
             "~/Content/css/bootstrap.css",
             "~/Content/font-awesome/css/font-awesome.css",
             "~/Content/css/custom.css",
             "~/Content/css/style.css",
              "~/Content/css/portaRosaEstilos.css",
             "~/Content/css/style-responsive.css",
             "~/Content/DataTable/css/dataTables.bootstrap.min.css",
             "~/Content/DataTable/css/responsive.bootstrap.min.css",
             "~/Content/DataTable/css/font-awesome.min.css",
             "~/Content/DataTable/css/iconos.css",
             "~/Content/DataTable/exportar-datatable/css/buttons.dataTables.min.css",
             "~/Content/DatePicker/css/bootstrap-datetimepicker.min.css",
             "~/Content/FileInput/css/fileinput.css",
              "~/Content/toastr/css/toastr.min.css"
             ));

            bundles.Add(new StyleBundle("~/BundleContent/Login").Include(
              "~/Content/css/bootstrap.css",
              "~/Content/font-awesome/css/font-awesome.css",
              "~/Content/css/custom.css",
              "~/Content/css/style.css",
               "~/Content/css/portaRosaEstilos.css",
              "~/Content/css/style-responsive.css",
               "~/Content/toastr/css/toastr.min.css"
          ));


            bundles.Add(new StyleBundle("~/BundleFonts/Fonts").Include("~/Content/font-awesome-4.3.0/css/font-awesome.min.css"));

            bundles.Add(new ScriptBundle("~/bundles/Scripts").Include(
                         "~/Content/js/jquery.js",
                         "~/Content/js/jquery-1.8.3.min.js",
                         "~/Content/content/js/plugins-2.3.js",
                         "~/Content/js/bootstrap.min.js",
                         "~/Content/js/jquery.dcjqaccordion.2.7.js",
                         "~/Content/js/jquery.scrollTo.min.js",                    
                         "~/Content/js/common-scripts.js",
                         "~/Content/js/jquery.nicescroll.js",
                         "~/Content/js/Validacion.js",
                         "~/Content/DataTable/js/jquery.dataTables.min.js",
                         "~/Content/DataTable/js/dataTables.responsive.min.js",
                         "~/Content/DataTable/js/dataTables.bootstrap.min.js",
                         "~/Content/DataTable/js/responsive.bootstrap.min.js",
                          "~/Content/DataTable/js/date-eu.js",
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
                         "~/Content/js/ValidatorScriptCustom.js"
                         ));


            bundles.Add(new ScriptBundle("~/bundles/ScriptsLogin").Include(
                         "~/Content/js/jquery.js",
                         "~/Content/js/jquery-1.8.3.min.js",
                         "~/Content/content/js/plugins-2.3.js",
                         "~/Content/js/bootstrap.min.js",
                         "~/Content/js/jquery.dcjqaccordion.2.7.js",            
                         "~/Content/js/jquery.scrollTo.min.js",
                         "~/Content/js/common-scripts.js",
                         "~/Content/js/Validacion.js",                     
                         "~/Content/js/jquery.mask.js",                     
                         "~/Content/toastr/js/toastr.min.js",
                         "~/Content/toastr/js/Notificaciones.js",
                         "~/Content/js/ValidatorScriptCustom.js"
                         ));
        }
    }
}

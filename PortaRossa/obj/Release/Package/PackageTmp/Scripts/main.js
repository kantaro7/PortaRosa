 (function($) {

	

	$(function() {

		    var	$window = $(window),
			    $body = $('body'),
          $btnMenu = $(".btn-menu"),
          $navMobile = $("#navMobile");


        //Mobile menu toggle
		    $btnMenu.click(function () {
          $navMobile.toggleClass("active");
          $("html, body").toggleClass("overflow-block");
        });
		
	});

})(jQuery);

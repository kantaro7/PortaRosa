(function() {
    $(document).ready(function(){
        calcularResolucion();
	});
    function calcularResolucion(){
        //manual media jquery para carousel!
        //by Humberto
        actWid = $("#Carrusel-Productos").width();
        if(actWid >=1700){
            var porcentajeAncho = ((85* actWid) / 100) / 2;
            var porcentaje = ((38* actWid) / 100);
            comenzarCarousel(porcentajeAncho, 50, 50, porcentaje, 0);
            $(".carousel").load();
            return;
        }
        var porcentaje = ((35 * actWid) / 100);
        if (actWid >= 1230 && actWid<1700) {
            var porcentajeAncho = ((80.0 * actWid) / 100) / 2;
            comenzarCarousel(porcentajeAncho, 50, 50, porcentaje, 0);
            $(".carousel").load();
            return;
        }
        if (actWid < 1230 && actWid >= 1025) {
            var porcentaje = (32.0* actWid) / 100;
            comenzarCarousel(420, 50, 100, porcentaje, 0);
            $(".carousel").load();
            return ;
        }
        if (actWid < 1025 && actWid >= 800) {
            var porcentaje = (30.0 * actWid) / 100;
            comenzarCarousel(350, 50, 100, porcentaje, 0);
            $(".carousel").load();
            return ;
        }    
        if (actWid < 800 && actWid >= 600) {
            var porcentaje = (20.0 * actWid) / 100;
            comenzarCarousel(250, 100, 100, porcentaje, 0);
            $(".carousel").load();
            return ;
        }
        /*
           si llegamos a esta resolucion o las siguientes debemos cambiar los valores tanto de alto y ancho de las img
        */
        if (actWid < 600 && actWid >= 450) {
            
            $(".carousel").css("height", "390px");
            $(".carousel .item-carousel").css("width", "250px");
            $(".carousel .item-carousel").css("height", "220px");
            $(".img-Carousel").css("height", "200px");
            $(".carousel-detalle").css("height", "200px");
            $(".titulo-pizza-carousel").css("font-size", "20px");
            
            var porcentaje = (23.0 * actWid) / 100;
            var porcentajeAncho = ((75.0 * actWid) / 100) / 2;
            comenzarCarousel(porcentajeAncho, 80, 80, porcentaje+15, 0);
            $(".carousel").load();
            return ;
        }
        $(".carousel").css("height", "450px");
        $(".carousel .item-carousel").css("width", "250px");
        $(".carousel .item-carousel").css("height", "200px");
        $(".img-Carousel").css("height", "200px");
        $(".carousel-detalle").css("height", "200px");
        $(".titulo-pizza-carousel").css("font-size", "15px");
        var porcentaje = (15.0 * actWid) / 100;
        comenzarCarousel(50, 120, 100, porcentaje, 0);
        $(".carousel").load();
    };
    
    function comenzarCarousel(oW,oH,oX,oY,ang){
        var options = {
			ovalWidth: oW,
			ovalHeight: oH,
			offsetX: oX,
			offsetY: oY,
			angle: ang,
			activeItem: 0,
			duration: 350,
			className: 'item-carousel'
		}
		var carousel = $('.carousel').CircularCarousel(options);

		/* Previous button */
		$(document).on('click', '.controls .previous', function(e) {
		    carousel.cycleActive('previous');
			e.preventDefault();
		});

		/* Next button */
		$(document).on('click', '.controls .next', function(e) {
			carousel.cycleActive('next');
			e.preventDefault();
		});

		/* Manaully click an item anywhere in the carousel */
		$(document).on('click', '.carousel .item-carousel', function(e) {
		    var index = $(this).index('.item-carousel');
            carousel.cycleActiveTo(index);
			e.preventDefault();
           
		});

		$(document).on("mouseover", ".item-carousel", function(){
		 $(this).find(".carousel-detalle").show();
		});
		$(document).on("mouseleave", ".item-carousel", function(){
		 $(this).find(".carousel-detalle").hide();
		});
        
		$(document.documentElement).keyup(function (e) {
		    if (e.keyCode == 39)
		    {
		        carousel.cycleActive('next');
		    //    $(".next").trigger("click");
		         e.preventDefault();
		    }

		    if (e.keyCode == 37)
		    {
		        carousel.cycleActive('previous');
		    //    $(".previous").trigger("click");
		         e.preventDefault();
		    }
         
		});  
        
    };
})();
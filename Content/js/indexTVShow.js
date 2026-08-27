

$(function () {
    function initMap() {
        /*inicia mapa departamentos*/
        var $map = $('#mapDpto'),
            state;
        $map.mapael({
            map: {
                name: "colombiaAlta",
                defaultArea: {
                    attrsHover: {
                        fill: '#C0C0C0',
                        animDuration: 100
                    },
                    attrs: {
                        fill: '#e0e0e0',
                    },
                    /*tooltip: {
                        content: function(e, id, mapElem){
                            return '<strong>' + id + '</strong>';
                        }
                    },*/
                    eventHandlers: {
                        click: function (e, id, mapElem) {
                            var idDpto = mapElem.originalAttrs.id;
                            ventaDpto(idDpto);
                        }
                    },
                },
                zoom: {
                    enabled: true,
                    step: 0.75
                }
            },
            // define ID, estilo y eventos por departamentos
            areas: {
                "CO-AMA": {
                    attrs: {
                        id: "91",
                    },
                    tooltip: {
                        content: "AMAZONAS"
                    },
                },
                "CO-ANT": {
                    attrs: {
                        id: "05",
                    },
                    tooltip: {
                        content: "ANTIOQUIA"
                    },
                },
                "CO-ARA": {
                    attrs: {
                        id: "81",
                    },
                    tooltip: {
                        content: "ARAUCA"
                    },
                },
                "CO-ATL": {
                    attrs: {
                        id: "08",
                    },
                    tooltip: {
                        content: "ATLANTICO"
                    },
                },
                "CO-BOL": {
                    attrs: {
                        id: "13",
                    },
                    tooltip: {
                        content: "BOLIVAR"
                    },
                },
                "CO-BOY": {
                    attrs: {
                        id: "15",
                    },
                    tooltip: {
                        content: "BOYACA"
                    },
                },
                "CO-CAU": {
                    attrs: {
                        id: "19",
                    },
                    tooltip: {
                        content: "CAUCA"
                    },
                },
                "CO-CES": {
                    attrs: {
                        id: "20",
                    },
                    tooltip: {
                        content: "CESAR"
                    },
                },
                "CO-CHO": {
                    attrs: {
                        id: "27",
                    },
                    tooltip: {
                        content: "CHOCO"
                    },
                },
                "CO-CAL": {
                    attrs: {
                        id: "17",
                    },
                    tooltip: {
                        content: "CALDAS"
                    },
                },
                "CO-COR": {
                    attrs: {
                        id: "23",
                    },
                    tooltip: {
                        content: "CORDOBA"
                    },
                },
                "CO-CAQ": {
                    attrs: {
                        id: "18",
                    },
                    tooltip: {
                        content: "CAQUETA"
                    },
                },
                "CO-CAS": {
                    attrs: {
                        id: "85",
                    },
                    tooltip: {
                        content: "CASANARE"
                    },
                },
                "CO-CUN": {
                    attrs: {
                        id: "25",
                    },
                    tooltip: {
                        content: "CUNDINAMARCA"
                    },
                },
                "CO-DC": {
                    attrs: {
                        id: "11",
                    },
                    tooltip: {
                        content: "BOGOTA D.C."
                    },
                },
                "CO-GUA": {
                    attrs: {
                        id: "94",
                    },
                    tooltip: {
                        content: "GUAINIA"
                    },
                },
                "CO-GUV": {
                    attrs: {
                        id: "95",
                    },
                    tooltip: {
                        content: "GUAVIARE"
                    },
                },
                "CO-HUI": {
                    attrs: {
                        id: "41",
                    },
                    tooltip: {
                        content: "HUILA"
                    },
                },
                "CO-LAG": {
                    attrs: {
                        id: "44",
                    },
                    tooltip: {
                        content: "LA GUAJIRA"
                    },
                },
                "CO-MAG": {
                    attrs: {
                        id: "47",
                    },
                    tooltip: {
                        content: "MAGDALENA"
                    },
                },
                "CO-MET": {
                    attrs: {
                        id: "50",
                    },
                    tooltip: {
                        content: "META"
                    },
                },
                "CO-NAR": {
                    attrs: {
                        id: "52",
                    },
                    tooltip: {
                        content: "NARIÑO"
                    },
                },
                "CO-NSA": {
                    attrs: {
                        id: "54",
                    },
                    tooltip: {
                        content: "N. SANTANDER"
                    },
                },
                "CO-PUT": {
                    attrs: {
                        id: "86",
                    },
                    tooltip: {
                        content: "PUTUMAYO"
                    },
                },
                "CO-QUI": {
                    attrs: {
                        id: "63",
                    },
                    tooltip: {
                        content: "QUINDIO"
                    },
                },
                "CO-RIS": {
                    attrs: {
                        id: "66",
                    },
                    tooltip: {
                        content: "RISARALDA"
                    },
                },
                "CO-SAN": {
                    attrs: {
                        id: "68",
                    },
                    tooltip: {
                        content: "SANTANDER"
                    },
                },
                "CO-SUC": {
                    attrs: {
                        id: "70",
                    },
                    tooltip: {
                        content: "SUCRE"
                    },
                },
                "CO-TOL": {
                    attrs: {
                        id: "73",
                    },
                    tooltip: {
                        content: "TOLIMA"
                    },
                },
                "CO-VAC": {
                    attrs: {
                        id: "76",
                    },
                    tooltip: {
                        content: "VALLE"
                    },
                },
                "CO-VID": {
                    attrs: {
                        id: "99",
                    },
                    tooltip: {
                        content: "VICHADA"
                    },
                },
                "CO-VAU": {
                    attrs: {
                        id: "97",
                    },
                    tooltip: {
                        content: "VAUPES"
                    },
                },
            },
        });
        /*fin mapa departamentos*/

        /*inicia mapa regiones*/
        var $mapRegiones = $('#mapRegiones');
        $mapRegiones.mapael({
            map: {
                name: "colombiaRegiones",
                defaultArea: {
                    attrsHover: {
                        fill: '#e0e0e0',
                        animDuration: 100
                    },
                    attrs: {
                        fill: '#C0C0C0',
                        stroke: "#fff",
                        "stroke-width": 4,
                    },
                    eventHandlers: {
                        click: function (e, id, mapElem) {
                            var idAsesor = mapElem.originalAttrs.id;
                            ventaAsesor(idAsesor);
                        }
                    }
                },
                //zoom: {
                //    enabled: true,
                //    step: 0.75
                //}
            },
            // define ID, estilo y eventos por regiones
            areas: {
                "zona_norte": {
                    attrs: {
                        fill: "#C0C0C0",
                        stroke: "#fff",
                        "stroke-width": 4,
                        id: "43897746"
                    },
                    attrsHover: {
                        fill: "#81ea3d"
                    },
                    //tooltip: {
                    //    content: "ISAURA"
                    //},
                },
                "zona_oriente": {
                    attrs: {
                        fill: "#C0C0C0",
                        stroke: "#fff",
                        "stroke-width": 4,
                        id: "40023763"
                    },
                    attrsHover: {
                        fill: "#893af9"
                    },
                    //tooltip: {
                    //    content: "FIDELIA"
                    //},
                },
                "zona_llanos": {
                    attrs: {
                        fill: "#C0C0C0",
                        stroke: "#fff",
                        "stroke-width": 4,
                        id: "79486706"
                    },
                    attrsHover: {
                        fill: "#ff6464"
                    },
                    //tooltip: {
                    //    content: "OSCAR"
                    //},
                },
                "zona_cafetera": {
                    attrs: {
                        fill: "#C0C0C0",
                        stroke: "#fff",
                        "stroke-width": 4,
                        id: "42142537"
                    },
                    attrsHover: {
                        fill: "#2ce1ff"
                    },
                    //tooltip: {
                    //    content: "CLAUDIA"
                    //},
                },
                "zona_pacifico": {
                    attrs: {
                        fill: "#C0C0C0",
                        stroke: "#fff",
                        "stroke-width": 4,
                        id: "29665004"
                    },
                    attrsHover: {
                        fill: "#fffa97"
                    },
                    //tooltip: {
                    //    content: "LINA"
                    //},
                },
                "zona_tolima": {
                    attrs: {
                        fill: "#C0C0C0",
                        stroke: "#fff",
                        "stroke-width": 4,
                        id: "1053804707"
                    },
                    attrsHover: {
                        fill: "#c98c28"
                    },
                    //tooltip: {
                    //    content: "JULIANA"
                    //},
                },
                "zona_sur": {
                    attrs: {
                        fill: "#C0C0C0",
                        stroke: "#fff",
                        "stroke-width": 4,
                        id: "36066999"
                    },
                    attrsHover: {
                        fill: "#ffda3e"
                    },
                    //tooltip: {
                    //    content: "PAOLA"
                    //},
                },
                "zona_cundi_occidente": {
                    attrs: {
                        fill: "#C0C0C0",
                        stroke: "#fff",
                        "stroke-width": 4,
                        id: "51747007"
                    },
                    attrsHover: {
                        fill: "#ef63f7"
                    },
                    //tooltip: {
                    //    content: "CELIA"
                    //},
                },
                "zona_cundi_oriente": {
                    attrs: {
                        fill: "#C0C0C0",
                        stroke: "#fff",
                        "stroke-width": 4,
                        id: "1018422565"
                    },
                    attrsHover: {
                        fill: "#43aaff"
                    },
                    //tooltip: {
                    //    content: "JENNY"
                    //},
                },
            },

        });
        /*fin mapa regiones*/
    }

    /*
    function initCalendar() {

        var monthNames = ["January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"];

        var dayNames = ["S", "M", "T", "W", "T", "F", "S"];

        var now = new Date(),
            month = now.getMonth() + 1,
            year = now.getFullYear();

        var events = [
            [
                    "2/" + month + "/" + year,
                'The flower bed',
                '#',
                Sing.colors['brand-primary'],
                'Contents here'
            ],
            [
                    "5/" + month + "/" + year,
                'Stop world water pollution',
                '#',
                Sing.colors['brand-warning'],
                'Have a kick off meeting with .inc company'
            ],
            [
                    "18/" + month + "/" + year,
                'Light Blue 2.2 release',
                '#',
                Sing.colors['brand-success'],
                'Some contents here'
            ],
            [
                    "29/" + month + "/" + year,
                'A link',
                'http://www.flatlogic.com',
                Sing.colors['brand-danger']
            ]
        ];
        var $calendar = $('#events-calendar');
        $calendar.calendar({
            months: monthNames,
            days: dayNames,
            events: events,
            popover_options: {
                placement: 'top',
                html: true
            }
        });
        $calendar.find('.icon-arrow-left').addClass('fa fa-arrow-left');
        $calendar.find('.icon-arrow-right').addClass('fa fa-arrow-right');
        function restyleCalendar() {
            $calendar.find('.event').each(function () {
                var $this = $(this),
                    $eventIndicator = $('<span></span>');
                $eventIndicator.css('background-color', $this.css('background-color')).appendTo($this.find('a'));
                $this.css('background-color', '');
            })
        }
        $calendar.find('.icon-arrow-left, .icon-arrow-right').parent().on('click', restyleCalendar);
        restyleCalendar();
    }

    function initAnimations() {
        $('#geo-locations-number, #percent-1, #percent-2, #percent-3').each(function () {
            $(this).animateNumber({
                number: $(this).text().replace(/ /gi, ''),
                numberStep: $.animateNumber.numberStepFactories.separator(' '),
                easing: 'easeInQuad'
            }, 1000);
        });

        $('.js-progress-animate').animateProgressBar();
    }
    
    */
    function pjaxPageLoad() {
        //$('.widget').widgster();
        initMap();
        //initCalendar();
        //initAnimations();
    }
    pjaxPageLoad();
    SingApp.onPageLoad(pjaxPageLoad);
    
});
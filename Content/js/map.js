/*const { map } = require("jquery");*/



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
                        fill: '#FF0000',
                        animDuration: 100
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
                        fill: '#FF0000',
                        animDuration: 100
                    },
                    eventHandlers: {
                        click: function (e, id, mapElem, co) {
                            var idAsesor = mapElem.originalAttrs.id;
                            var co = mapElem.originalAttrs.co;
                            ventaAsesor(idAsesor, co);
                            ventaZona(co, idAsesor);
                        },
                        onmouseover: function (e, id, mapElem, co) {
                            var id = mapElem.originalAttrs.id;
                            MostrarNombre(id);
                        }
                    }
                },
                zoom: {
                    enabled: true,
                    step: 0.75
                }
            },
            // define ID, estilo y eventos por regiones

            areas: {

                "Z16": {
                    attrs: {
                        fill: "#3e7c16",
                        stroke: "#3e7c16",

                        "stroke-width": 1,
                        id: "1207",
                        co: "Z16"
                    },
                    attrsHover: {
                        fill: "#81ea3d"
                    },
                    tooltip: {
                        "font-size": 36,
                        content: Z16
                    },
                },
                "Z15": {
                    attrs: {
                        fill: "#FF8000",
                        stroke: "#FF8000",

                        "stroke-width": 1,
                        id: "1151",
                        co: "Z15"
                    },
                    attrsHover: {
                        fill: "#FF9933"
                    },
                    tooltip: {
                        "font-size": 36,
                        content: Z15
                    },
                },
                "Z12": {
                    attrs: {
                        fill: "#6825b7",
                        stroke: "#6825b7",
                        "stroke-width": 1,
                        id: "1007", co: "Z12"
                    },
                    attrsHover: {
                        fill: "#893af9"
                    },
                    tooltip: {
                        content: Z12
                    },
                },
                "Z13": {
                    attrs: {
                        fill: "#d32d2d",
                        stroke: "#d32d2d",
                        "stroke-width": 1,
                        id: "1018",
                        co: "Z13"
                    },
                    attrsHover: {
                        fill: "#ff6464"
                    },
                    tooltip: {
                        content: Z13
                    },
                },

                "Z18": {
                    attrs: {
                        fill: "#0badd3",
                        stroke: "#0badd3",
                        "stroke-width": 1,
                        id: "1076", co: "Z18"
                    },
                    attrsHover: {
                        fill: "#2ce1ff"
                    },
                    tooltip: {
                        content: Z18
                    },
                },
                //"Z21": {
                //    attrs: {
                //        fill: "#0badd3",
                //        stroke: "#0badd3",
                //        "stroke-width": 1,
                //        id: "1010", co: "Z21"
                //    },
                //    attrsHover: {
                //        fill: "#2ce1ff"
                //    },
                //    tooltip: {
                //        content: Z21
                //    },
                //},
                "Z17": {
                    attrs: {
                        fill: "#fff800",
                        stroke: "#fff800",
                        "stroke-width": 1,
                        id: "1076", co: "Z17"
                    },
                    attrsHover: {
                        fill: "#fffa97"
                    },
                    tooltip: {
                        content: Z17
                    },
                },
                "Z14": {
                    attrs: {
                        fill: "#7a4e00",
                        stroke: "#7a4e00",
                        "stroke-width": 1,
                        id: "1008", co: "Z14"
                    },
                    attrsHover: {
                        fill: "#c98c28"
                    },
                    tooltip: {
                        content: Z14
                    },
                },
                "Z19": {
                    attrs: {
                        fill: "#d6b516",
                        stroke: "#d6b516",
                        "stroke-width": 1,
                        id: "1008", co: "Z19"
                    },
                    attrsHover: {
                        fill: "#ffda3e"
                    },
                    tooltip: {
                        content: Z19
                    },
                },
                "Z10": {
                    attrs: {
                        fill: "#ed00f4",
                        stroke: "#ed00f4",
                        "stroke-width": 1,
                        id: "1010", co: "Z10"
                    },
                    attrsHover: {
                        fill: "#ef63f7"
                    },
                    tooltip: {
                        content: Z10
                    },
                },
                "Z11": {
                    attrs: {
                        fill: "#196dbf",
                        stroke: "#196dbf",
                        "stroke-width": 1,
                        id: "1144", co: "Z11"
                    },
                    attrsHover: {
                        fill: "#43aaff"
                    },
                    tooltip: {
                        content: Z11
                    },
                },
            },

        });







        /*fin mapa regiones*/



        /*fin mapa regiones*/
    }


    function pjaxPageLoad() {
        //$('.widget').widgster();
        initMap();
        //initCalendar();
        //initAnimations();
    }
    pjaxPageLoad();
   /* SingApp.onPageLoad(pjaxPageLoad);*/

});
// ==========================
// AUDIO
// ==========================

const audio = new Audio("/audio/alarm.mp3");

audio.preload = "auto";
audio.volume = 1;


// ==========================
// VARIABLES
// ==========================

let alarmaActual = null;
let modalAlarma = null;




// ==========================
// INICIO
// ==========================

document.addEventListener("DOMContentLoaded", function(){


    const modalElemento =
        document.getElementById("modalAlarma");


    if(modalElemento)
    {

        modalAlarma =
        new bootstrap.Modal(
            modalElemento
        );


        document
        .getElementById("btnTomado")
        .addEventListener(
            "click",
            tomarMedicamento
        );


        document
        .getElementById("btnPosponer")
        .addEventListener(
            "click",
            posponerMedicamento
        );


        document
        .getElementById("btnCerrar")
        .addEventListener(
            "click",
            cerrarModal
        );

    }



    revisarAlarmas();


});





// ==========================
// REVISAR ALARMAS
// ==========================


setInterval(
    revisarAlarmas,
    10000
);





async function revisarAlarmas()
{

    try
    {

        const respuesta =
        await fetch(
            "/Alarmas/ObtenerAlarmas"
        );


        const alarmas =
        await respuesta.json();



        const ahora =
        new Date();



        alarmas.forEach(alarma=>{


            const fecha =
            new Date(
                alarma.proximaToma
            );



            const diferencia =
            fecha - ahora;



            if(
                diferencia <= 10000 &&
                diferencia >= -10000
            )
            {

                mostrarAlarma(alarma);

            }



        });



    }
    catch(error)
    {

        console.log(error);

    }


}







// ==========================
// MOSTRAR ALARMA
// ==========================


function mostrarAlarma(alarma)
{


    if(alarmaActual)
        return;



    alarmaActual = alarma;



    // SONIDO

    if(alarma.sonido)
    {

        audio.pause();

        audio.currentTime = 0;


        audio.play()
        .then(()=>{

            console.log(
                "ALARMA SONANDO"
            );

        })
        .catch(error=>{

            console.log(
                "ERROR AUDIO",
                error
            );

        });

    }





    document
    .getElementById(
        "nombreMedicamento"
    )
    .innerText =
    alarma.medicamento;



    if(modalAlarma)
    {
        modalAlarma.show();
    }



}







// ==========================
// TOMADO
// ==========================


async function tomarMedicamento()
{

    detenerAudio();



    await fetch(
        "/Alarmas/Tomado?id="
        + alarmaActual.id,
        {
            method:"POST"
        }
    );



    cerrarModal();



    location.reload();


}








// ==========================
// POSPONER
// ==========================


async function posponerMedicamento()
{


    detenerAudio();



    await fetch(
        "/Alarmas/Posponer?id="
        + alarmaActual.id,
        {
            method:"POST"
        }
    );



    cerrarModal();



    location.reload();


}







// ==========================
// CERRAR
// ==========================


function cerrarModal()
{

    detenerAudio();



    if(modalAlarma)
    {

        modalAlarma.hide();

    }



    alarmaActual = null;


}







// ==========================
// DETENER AUDIO
// ==========================


function detenerAudio()
{

    audio.pause();

    audio.currentTime = 0;


}
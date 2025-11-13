// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.



let btn = document.querySelector("#btnCancelar")
btn.addEventListener('click', RedireccionCancelar);

function RedireccionCancelar() {
    window.location.href = "/Gastos/Listado";
}


function TipoPago() {

    var tipo = document.getElementById("tipo").value;
    var mUnico = document.getElementById("MostrarUnico");
    var mRecurrente = document.getElementById("MostrarRecurrente");

    if (tipo === "1") {
        // show Único
        mUnico.classList.remove('d-none');
        mUnico.classList.add('d-flex');

        // hide Recurrente
        mRecurrente.classList.add('d-none');
        mRecurrente.classList.remove('d-flex');
    } else if (tipo === "2") {
        // show Recurrente
        mRecurrente.classList.remove('d-none');
        mRecurrente.classList.add('d-flex');

        // hide Único
        mUnico.classList.add('d-none');
        mUnico.classList.remove('d-flex');
    }
}
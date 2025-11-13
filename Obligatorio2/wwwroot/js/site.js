// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.



let btn = document.querySelector("#btnCancelar")
btn.addEventListener('click', RedireccionCancelar);

function RedireccionCancelar() {
    window.location.href = "/Gastos/Listado";
}
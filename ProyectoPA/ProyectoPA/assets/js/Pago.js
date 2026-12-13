document.addEventListener("DOMContentLoaded", function () {

    const btnConfirmar = document.getElementById("btnConfirmarPago");
    const metodoPago = document.getElementById("IdMetodoPago");

    if (!btnConfirmar || !metodoPago) {
        return;
    }

    const formulario = btnConfirmar.closest("form");

    if (!formulario) {
        return;
    }

    let enviando = false;

    const mensajeError = document.createElement("div");
    mensajeError.className = "invalid-feedback";
    mensajeError.innerHTML = "Debe seleccionar un m&eacute;todo de pago.";

    metodoPago.insertAdjacentElement("afterend", mensajeError);

    formulario.addEventListener("submit", function (event) {

        if (enviando) {
            event.preventDefault();
            return;
        }

        if (metodoPago.value === "") {
            event.preventDefault();
            metodoPago.classList.add("is-invalid");
            metodoPago.focus();
            return;
        }

        metodoPago.classList.remove("is-invalid");
        enviando = true;
        btnConfirmar.disabled = true;

        btnConfirmar.innerHTML =
            '<span class="spinner-border spinner-border-sm me-2"></span>' +
            'Procesando...';

    });

    metodoPago.addEventListener("change", function () {

        if (metodoPago.value !== "") {
            metodoPago.classList.remove("is-invalid");
        }

    });

});
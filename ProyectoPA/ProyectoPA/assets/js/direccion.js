$(function () {

    $('#direccionForm').validate({
        rules: {
            IdProvincia: { required: true, min: 1 },
            IdCanton: { required: true, min: 1 },
            IdDistrito: { required: true, min: 1 },
            OtrosDetalles: { required: true, maxlength: 200 }
        },
        messages: {
            IdProvincia: { required: 'La provincia es obligatoria', min: 'Seleccione una provincia' },
            IdCanton: { required: 'El cantón es obligatorio', min: 'Seleccione un cantón' },
            IdDistrito: { required: 'El distrito es obligatorio', min: 'Seleccione un distrito' },
            OtrosDetalles: { required: 'Los otros detalles son obligatorios', maxlength: 'Los otros detalles no pueden exceder los 200 caracteres' }
        },
        errorElement: 'div',
        errorClass: 'login-error-message',
        errorPlacement: function (error, element) {
            var grupo = element.closest('.campo-clave');
            error.insertAfter(grupo.length ? grupo : element);
        },
        highlight: function (element) {
            $(element).addClass('login-input-invalid');
        },
        unhighlight: function (element) {
            $(element).removeClass('login-input-invalid');
        }
    });

});
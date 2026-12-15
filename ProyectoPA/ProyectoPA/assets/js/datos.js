$(function () {

    $('#datosPersonalesForm').validate({
        rules: {
            Cedula: { required: true, min: 1 },
            Nombre: { required: true, min: 1 },
            PrimerApellido: { required: true, min: 1 },
            SegundoApellido: { required: true, min: 1 }
        },
        messages: {
            Cedula: { required: 'La cédula es obligatoria', min: 'No puede dejar la cédula en blanco' },
            Nombre: { required: 'El nombre es obligatorio', min: 'No puede dejar el nombre en blanco' },
            PrimerApellido: { required: 'El primer apellido es obligatorio', min: 'No puede dejar el primer apellido en blanco' },
            SegundoApellido: { required: 'El segundo apellido es obligatorio', min: 'No puede dejar el segundo apellido en blanco' }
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
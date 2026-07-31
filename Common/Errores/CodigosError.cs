namespace ProyectosExternosApi.Common.Errores
{
    /// <summary>
    /// Códigos de error del contrato con el frontend. No se inventan códigos fuera de esta lista.
    /// </summary>
    public static class CodigosError
    {
        public const string Validacion = "VALIDACION";
        public const string FormularioIncompleto = "FORMULARIO_INCOMPLETO";
        public const string ArchivoInvalido = "ARCHIVO_INVALIDO";
        public const string NoEncontrado = "NO_ENCONTRADO";
        public const string FormularioBloqueado = "FORMULARIO_BLOQUEADO";
        public const string PlazoEdicionFinalizado = "PLAZO_EDICION_FINALIZADO";
        public const string FormularioNoEditable = "FORMULARIO_NO_EDITABLE";
        public const string RecursoDuplicado = "RECURSO_DUPLICADO";
        public const string TipoContenidoNoSoportado = "TIPO_CONTENIDO_NO_SOPORTADO";
        public const string ErrorInterno = "ERROR_INTERNO";
    }
}

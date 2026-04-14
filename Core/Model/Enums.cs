using System;

namespace Core.Model
{
    public enum GastoEstado
    {
        Pendiente,
        Completado,
        Cancelado
    }

    public enum PeriodoTipo
    {
        Semanal,
        Mensual,
        Anual
    }

    public enum UserRole
    {
        Propietario,
        Miembro,
        Invitado
    }

    [Flags]
    public enum PermisoCasaTipo
    {
        Ver = 1,
        Editar = 2,
        GestionarGastos = 4,
        GestionarObservaciones = 8,
        Eliminar = 16
    }
}

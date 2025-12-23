using FrotaApp.Domain.Entities;
using FrotaApp.Domain.Notifications;
using FrotaApp.Domain.Specs.VehicleBusiness.Snapshot;

namespace FrotaApp.Domain.Specs.VehicleBusiness
{
    /// <summary>
    /// Resultado padronizado do processamento de regras de negócio
    /// </summary>
    public class BusinessResult
    {
        public bool Success { get; }
        public VehicleEntity Entity { get; }
        public List<string> AppliedRules { get; }
        public VehicleSnapshot OriginalState { get; }
        public IEnumerable<Notification> Errors { get; }
        public decimal TotalAdjustment => Entity?.Price - OriginalState?.Price ?? 0;

        private BusinessResult(
            bool success,
            VehicleEntity entity,
            List<string> appliedRules,
            VehicleSnapshot originalState,
            IEnumerable<Notification> errors)
        {
            Success = success;
            Entity = entity;
            AppliedRules = appliedRules ?? new List<string>();
            OriginalState = originalState;
            Errors = errors ?? Enumerable.Empty<Notification>();
        }

        public static BusinessResult SuccessResult(
            VehicleEntity entity,
            List<string> appliedRules,
            VehicleSnapshot originalState)
            => new BusinessResult(true, entity, appliedRules, originalState, null);

        public static BusinessResult FailureResult(
            VehicleEntity entity,
            IEnumerable<Notification> errors)
            => new BusinessResult(false, entity, null, null, errors);

        public override string ToString()
            => Success
                ? $"✅ Processado: {AppliedRules.Count} regras aplicadas (Ajuste: {TotalAdjustment:C})"
                : $"❌ Falhou: {Errors.Count()} erros";
    }
}
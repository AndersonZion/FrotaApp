using FrotaApp.Domain.Enums;
using FrotaApp.Domain.Notifications;
using FrotaApp.Domain.Specs;
using FrotaApp.Domain.Specs.VehicleBusiness;
using FrotaApp.Domain.Validations;

namespace FrotaApp.Domain.Entities
{
    /// <summary>
    /// ENTIDADE PRINCIPAL - Vehicle
    /// Coordena validações e aplicação de regras de negócio
    /// </summary>
    public class VehicleEntity : NotifiableEntity
    {
        // Construtor vazio para ORMs
        public VehicleEntity() { }

        // Construtor principal
        public VehicleEntity(
            string name, string color, int modelYear, int categoryId, decimal price, 
            EVehicleType type, decimal mileage = 0)
        {
            Name = name;
            Color = color;
            ModelYear = modelYear;
            CategoryId = categoryId;
            Price = price;
            Type = type;
            Mileage = mileage;
        }

        public VehicleEntity(
            int id, string name, string color, int modelYear, int categoryId, decimal price, 
            EVehicleType type, decimal mileage = 0)
        {
            Id = id;
            Name = name;
            Color = color;
            ModelYear = modelYear;
            CategoryId = categoryId;
            Price = price;
            Type = type;
            Mileage = mileage;
        }

        #region Propriedades
        public string Name { get; private set; } = string.Empty;
        public string Color { get; private set; } = string.Empty;
        public int ModelYear { get; private set; }
        public int CategoryId { get; private set; }
        public decimal Price { get; private set; }
        public EVehicleType Type { get; private set; }
        public decimal Mileage { get; private set; }
        #endregion

        #region Métodos de Modificação de Estado
        /// <summary>
        /// Aplica ajuste de preço (método interno para as specs)
        /// </summary>
        public void ApplyPriceAdjustment(decimal percentage)
        {
            Price += (Price * percentage);
        }

        /// <summary>
        /// Atualiza o preço (método público para casos especiais)
        /// </summary>
        public void UpdatePrice(decimal newPrice)
        {
            Price = newPrice;
        }
        #endregion

        #region Validações e Orquestração
        /// <summary>
        /// VALIDAÇÃO COMPLETA do veículo
        /// 1. Validações básicas (dados obrigatórios, formatos)
        /// 2. Specs de negócio (regras complexas)
        /// </summary>
        public override bool IsValid()
        {
            ClearNotifications();

            // 1. Validações básicas (dados obrigatórios)
            var basicValidation = new VehicleValidations(this).ValidateAll().IsValid();
            if (!basicValidation)
                return false;

            // 2. Specs de negócio (regras complexas) - ADICIONA NOTIFICAÇÕES
            VehicleBusinessSpecs.CreateDefault().Validate(this);

            // Considera válido se não há notificações
            return !HasNotifications;
        }

        /// <summary>
        /// APLICA regras de negócio que MODIFICAM estado
        /// Deve ser chamado APÓS a validação
        /// </summary>
        public void ApplyBusinessRules()
        {
            var rulesApplier = new VehicleBusinessRulesApplier();
            rulesApplier.ApplyBusinessRules(this);
        }

        /// <summary>
        /// Fluxo completo: Valida + Aplica Regras se válido
        /// </summary>
        public bool ValidateAndApplyRules()
        {
            if (IsValid())
            {
                ApplyBusinessRules();
                return true;
            }
            return false;
        }
        #endregion

        public bool Validate() => IsValid();

        public override string ToString() => $"{Name} ({Color}) - {ModelYear} - {Price:C}";
    }
}
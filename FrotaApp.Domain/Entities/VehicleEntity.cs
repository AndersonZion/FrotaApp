using FrotaApp.Domain.Enums;
using FrotaApp.Domain.Notifications;
using FrotaApp.Domain.Validations;

namespace FrotaApp.Domain.Entities
{
    /// <summary>
    /// ENTIDADE PRINCIPAL - Vehicle
    /// Foco em: Estado + Validações BÁSICAS
    /// Removida orquestração complexa
    /// </summary>
    public class VehicleEntity : NotifiableEntity
    {
        // Construtor vazio para ORMs
        public VehicleEntity() { }

        // Construtor principal
        public VehicleEntity(
            string name, string color, int modelYear, EVehicleCategory category, decimal price,
            EVehicleType type, decimal mileage = 0)
        {
            Name = name;
            Color = color;
            ModelYear = modelYear;
            Category = category;
            Price = price;
            Type = type;
            Mileage = mileage;
        }

        public VehicleEntity(
            int id, string name, string color, int modelYear, EVehicleCategory category, decimal price,
            EVehicleType type, decimal mileage = 0)
        {
            Id = id;
            Name = name;
            Color = color;
            ModelYear = modelYear;
            Category = category;
            Price = price;
            Type = type;
            Mileage = mileage;
        }

        #region Propriedades
        public string Name { get; private set; } = string.Empty;
        public string Color { get; private set; } = string.Empty;
        public int ModelYear { get; private set; }
        public EVehicleCategory Category { get; private set; }
        public decimal Price { get; private set; }
        public EVehicleType Type { get; private set; }
        public decimal Mileage { get; private set; }
        #endregion

        #region Métodos de Modificação de Estado (SIMPLES)
        /// <summary>
        /// Ajusta preço por porcentagem (método interno para specs)
        /// </summary>
        internal void AdjustPriceByPercentage(decimal percentage)
        {
            if (percentage == 0) return;

            var adjustment = Price * percentage;
            Price += adjustment;
        }

        /// <summary>
        /// Aplica ajuste absoluto (método interno para specs)
        /// </summary>
        internal void ApplyPriceAdjustment(decimal amount)
        {
            Price += amount;
        }

        /// <summary>
        /// Atualiza o preço (método público para casos especiais)
        /// </summary>
        public void UpdatePrice(decimal newPrice)
        {
            Price = newPrice;
        }

        /// <summary>
        /// Atualiza a quilometragem
        /// </summary>
        public void UpdateMileage(decimal newMileage)
        {
            Mileage = newMileage;
        }
        #endregion

        #region Validações BÁSICAS (apenas dados obrigatórios/formatos)
        /// <summary>
        /// VALIDAÇÃO BÁSICA do veículo (dados obrigatórios e formatos)
        /// NÃO inclui regras de negócio complexas
        /// </summary>
        public bool ValidateBasicData()
        {
            ClearNotifications();

            var validator = new VehicleValidations(this);
            validator.ValidateAll();  // Já adiciona as notificações

            // Retorna true se não houver notificações
            return !HasNotifications;
        }

        /// <summary>
        /// Método para compatibilidade (mantém interface antiga)
        /// </summary>
        public override bool IsValid() => ValidateBasicData();

        // ⚠️ REMOVIDOS: 
        // - ApplyBusinessRules()
        // - ValidateAndApplyRules()
        // - Qualquer referência a specs de negócio
        #endregion

        public override string ToString()
            => $"{Name} ({Color}) - {ModelYear} - {Price:C} - {Type}";
    }
}
using FrotaApp.Domain.Entities;

namespace FrotaApp.Domain.Specs.Interfaces
{
    /// <summary>
    /// Interface ESPECIALIZADA para specs que APLICAM regras (modificam estado)
    /// Diferente de ISpec que só VALIDA.
    /// </summary>
    public interface IBusinessRuleSpec<in T> : ISpec<T> where T : class
    {
        /// <summary>
        /// APLICA a regra de negócio na entidade (modifica estado)
        /// </summary>
        void ApplyRule(T candidate);
    }

    /// <summary>
    /// Implementação base para facilitar criação de novas business rule specs
    /// </summary>
    public abstract class BusinessRuleSpec<T> : IBusinessRuleSpec<T> where T : class
    {
        public abstract bool IsSatisfiedBy(T candidate);
        public abstract void ApplyRule(T candidate);
    }
}


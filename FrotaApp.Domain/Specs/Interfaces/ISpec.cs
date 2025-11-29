namespace FrotaApp.Domain.Specs.Interfaces
{
    /// <summary>
    /// Interface base para TODAS as specifications
    /// Seguindo o Pattern Specification
    /// </summary>
    public interface ISpec<in T> where T : class
    {
         bool IsSatisfiedBy(T candidate);
    }
}
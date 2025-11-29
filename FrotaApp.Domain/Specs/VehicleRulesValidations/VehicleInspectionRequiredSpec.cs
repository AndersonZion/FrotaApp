using FrotaApp.Domain.Entities;
using FrotaApp.Domain.Specs.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FrotaApp.Domain.Specs.VehicleRulesValidations;
/// <summary>
/// Spec de VALIDAÇÃO: Verifica se veículo precisa de inspeção obrigatória
/// REGRA: Veículos com mais de 3 anos OU com alta quilometragem precisam de inspeção
/// </summary>
public class VehicleInspectionRequiredSpec : ISpec<VehicleEntity>
{
    public bool IsSatisfiedBy(VehicleEntity candidate)
    {
        throw new NotImplementedException();
    }
}

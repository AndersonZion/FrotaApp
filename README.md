🔧 EXEMPLOS PRÁTICOS DO SEU PROJETO:
✅ Specs de VALIDAÇÃO que você TEM:
csharp
// ✅ MinimumPriceForUtilitySpec - VERIFICA preço mínimo
// ✅ OldMotorcyclesNotAllowedSpec - VERIFICA idade da moto  
// ✅ SpecialVehiclesNeedEvaluationSpec - VERIFICA necessidade de avaliação
// ✅ OldVehiclesTaxExemptionSpec - VERIFICA elegibilidade para isenção
✅ Specs de APLICAÇÃO que você TEM:
csharp
// ✅ PriceAdjustmentSpec - MODIFICA preço (aplica taxa)
// ✅ SpecialDiscountSpec - MODIFICA preço (aplica desconto)
// ✅ LuxuryVehicleTaxSpec - MODIFICA preço (aplica taxa luxo)

📝 CHECKLIST PARA CRIAR NOVA SPEC:
✅ A regra é complexa?

✅ A regra será reutilizada?

✅ A regra pode evoluir independentemente?

✅ A regra precisa ser testada isoladamente?

✅ A regra tem um propósito claro (verificar OU modificar)?

Se 3+ respostas = SIM → Crie a spec! 🚀

🎯 REGRA DE OURO:
Pergunte: "O que essa regra faz?"
Se a resposta é "VERIFICA se..." → Spec de VALIDAÇÃO

Se a resposta é "CALCULA/MODIFICA..." → Spec de APLICAÇÃO

Se a resposta é "VALIDA campo simples" → Não crie spec

---

# Todos os testes de specs

dotnet test --filter "Category=Domain-Specifications"

# Apenas testes de validação

dotnet test --filter "Category=Domain-Specifications&Type=Validation"

# Apenas testes de aplicação

dotnet test --filter "Category=Domain-Specifications&Type=Application"

# Apenas testes de integração

dotnet test --filter "Category=Domain-Integration"

# Testes específicos de quilometragem

dotnet test --filter "BusinessRule=HighMileage"
dotnet test --filter "BusinessRule=MileageDepreciation"
dotnet test --filter "BusinessRule=MileageIntegration"

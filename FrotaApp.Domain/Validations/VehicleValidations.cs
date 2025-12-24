
using FrotaApp.Domain.Entities;
using FrotaApp.Domain.Enums;

namespace FrotaApp.Domain.Validations;

    /// <summary>
    /// Validações básicas de dados do veículo
    /// Validações simples: campos obrigatórios, formatos, etc.
    /// </summary>
    public class VehicleValidations
    {
        private readonly VehicleEntity _vehicle;

        public VehicleValidations(VehicleEntity vehicle)
        {
            _vehicle = vehicle;
        }

        public VehicleValidations ValidateAll()
        {
            ValidateCategory();
            ValidateName();
            ValidateColor();
     //       ValidateModelYear();
            ValidatePrice();
            ValidateType();
            ValidateMileage();
            return this;
        }

        private void ValidateName()
        {
            if (string.IsNullOrWhiteSpace(_vehicle.Name))
                _vehicle.AddNotification("Name", "Nome é obrigatório");
            else if (_vehicle.Name.Length < 2)
                _vehicle.AddNotification("Name", "Nome deve ter pelo menos 2 caracteres");
        }

        private void ValidateColor()
        {
            if (string.IsNullOrWhiteSpace(_vehicle.Color))
                _vehicle.AddNotification("Color", "Cor é obrigatória");
        }

        //private void ValidateModelYear()
        //{
        //    int currentYear = DateTime.Now.Year;
        //    if (_vehicle.ModelYear < 1900 || _vehicle.ModelYear > currentYear + 1)
        //        _vehicle.AddNotification("ModelYear", $"Ano do modelo deve estar entre 1900 e {currentYear + 1}");
        //}

        private void ValidatePrice()
        {
            if (_vehicle.Price <= 0)
                _vehicle.AddNotification("Price", "Preço deve ser maior que zero");
        }

        private void ValidateType()
        {
            if (!Enum.IsDefined(typeof(EVehicleType), _vehicle.Type))
                _vehicle.AddNotification("Type", "Tipo de veículo inválido");
        }
        private void ValidateMileage()
        {
            if (_vehicle.Mileage < 0)
                _vehicle.AddNotification("Mileage", "Quilometragem não pode ser negativa");

            if (_vehicle.Mileage > 1000000) // 1 milhão de km
                _vehicle.AddNotification("Mileage", "Quilometragem muito alta");
        }

    private void ValidateCategory()
    {
        if (!Enum.IsDefined(typeof(EVehicleCategory), _vehicle.Category))
            _vehicle.AddNotification("Category", "Categoria do veículo inválida");
    }

    public bool IsValid() => !_vehicle.HasNotifications;
    }


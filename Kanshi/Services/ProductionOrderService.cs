using Kanshi.Models;
using Kanshi.Repositories;
using Kanshi.Calculators;

namespace Kanshi.Services
{
    public class ProductionOrderService
    {
        private readonly ProductionOrderRepository _productionOrderRepository;
        private readonly MachineRepository _machineRepository;
        private readonly FinalProductRepository _finalProductRepository;
        private readonly RawMaterialRepository _rawMaterialRepository;

        public ProductionOrderService(
            ProductionOrderRepository productionOrderRepository,
            MachineRepository machineRepository,
            FinalProductRepository finalProductRepository,
            RawMaterialRepository rawMaterialRepository)
        {
            _productionOrderRepository = productionOrderRepository;
            _machineRepository = machineRepository;
            _finalProductRepository = finalProductRepository;
            _rawMaterialRepository = rawMaterialRepository;
        }

        public async Task<ProductionOrder> CreateProductionOrderAsync(
            string productionOrderNumber,
            string status,
            int machineId,
            int usersId,
            int finalProductId,
            int rawMaterialId,
            int rawMaterialQuantity,
            DateTime startTime)
        {
            // 1. Récupérer la machine
            var machine = await _machineRepository.GetByIdAsync(machineId);

            if (machine == null)
                throw new Exception("Machine introuvable.");

            // 2. Récupérer le produit fini
            var product = await _finalProductRepository.GetByIdAsync(finalProductId);

            if (product == null)
                throw new Exception("Produit fini introuvable.");

            // 3. Récupérer la matière première
            var rawMaterial = await _rawMaterialRepository.GetByIdAsync(rawMaterialId);

            if (rawMaterial == null)
                throw new Exception("Matière première introuvable.");

            // 4. Calculer le nombre théorique de barquettes
            int theoreticalFinalProductQuantity =
                FinalProductQuantityCalculator.Calculate(
                    rawMaterialQuantity,
                    rawMaterial.TheoreticalInductrialPace,
                    product.QuantityofProduct);

            // 5. Calculer l'heure théorique de fin
            DateTime endTime = EndTimeCalculator.Calculate(
                startTime,
                rawMaterialQuantity,
                machine.Pace);

            // 6. Créer l'ordre de fabrication
            var order = new ProductionOrder
            {
                ProductionOrderNumber = productionOrderNumber,
                Status = status,

                MachineId = machineId,
                UsersId = usersId,
                FinalProductId = finalProductId,
                RawMaterialId = rawMaterialId,

                RawMaterialQuantity = rawMaterialQuantity,
                TheoreticalFinalProductQuantity = theoreticalFinalProductQuantity,

                StartTime = startTime,
                EndTime = endTime,

                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            // 7. Enregistrer l'ordre en base de données
            return await _productionOrderRepository.CreateAsync(order);
        }
    }
}
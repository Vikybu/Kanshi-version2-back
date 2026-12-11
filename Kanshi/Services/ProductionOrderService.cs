
using Kanshi.Models;
using Kanshi.Repositories;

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
            int finalProductQuantity,
            DateTime startTime,
            DateTime endTime)
        {
            // 1. Vérifier que la machine existe
            var machine = await _machineRepository.GetByIdAsync(machineId);

            if (machine == null)
                throw new Exception("Machine introuvable.");

            // 2. Vérifier que le produit fini existe
            var product = await _finalProductRepository.GetByIdAsync(finalProductId);

            if (product == null)
                throw new Exception("Produit fini introuvable.");

            // 3. Vérifier que la matière première existe
            var rawMaterial = await _rawMaterialRepository.GetByIdAsync(rawMaterialId);

            if (rawMaterial == null)
                throw new Exception("Matière première introuvable.");

            // 4. Vérifier les quantités
            if (rawMaterialQuantity <= 0)
                throw new Exception("La quantité de matière première doit être supérieure à zéro.");

            if (finalProductQuantity <= 0)
                throw new Exception("La quantité de produits finis doit être supérieure à zéro.");

            // 5. Vérifier les dates
            if (endTime <= startTime)
                throw new Exception("La date de fin doit être postérieure à la date de début.");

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
                TheoreticalFinalProductQuantity = finalProductQuantity,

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

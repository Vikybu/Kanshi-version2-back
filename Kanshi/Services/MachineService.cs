using Kanshi.Models;
using Kanshi.Repositories;

namespace Kanshi.Services
{
    public class MachineService
    {
        private readonly MachineRepository _machineRepository;

        public MachineService(
            MachineRepository machineRepository)
        {
            _machineRepository = machineRepository;
        }

        public async Task<List<MachineListDTO>> GetAllMachinesAsync()
        {
            return await _machineRepository.GetMachineListAsync();
        }
    }
}
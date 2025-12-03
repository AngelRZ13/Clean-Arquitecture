using Microsoft.IdentityModel.Tokens;
using pruebaC.Application.Dtos;
using pruebaC.Domain;
using pruebaC.Domain.Entities;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace pruebaC.Application.Service
{
    public class ClienteService
    {
        private readonly IClientRepository _repository;

        public ClienteService(IClientRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Client>> GetClientsAsync() {

            var client = await _repository.GetAllClient();
            if(client.IsNullOrEmpty())
            {
                throw new Exception("No se encontraron registro de nuevos clientes");
            }
            return client;

        }

        public async Task<string> CrearClientAsync(CrearClienteDto clienteDto) { 
        
            var client = new Client (clienteDto.nombre,clienteDto.edad );
            await _repository.AddClient(client);
            return "Cliente ha sido registrado correctamente Client or customer has been saved or registered correctly!!! ";
        
        }

        public async Task<string> DeleteClienteAsync(int id) { 
            
            var client = await _repository.DeletClient(id);

            if(client == null)
            {
                throw new Exception("Cliente no fue encontrado");
            }

            return $"Cliente {client.nombre} + fue eliminado correctamente";
        }

        //task dependiendo de lo que pongas dentro de los simbolos de mayor y menor es lo que va a devolver 
        public async Task<string> UpdateClientAsync(ActualizarClienteDto clienteDto) {

            var client = new Client(clienteDto.Id, clienteDto.nombre, clienteDto.edad);

            if (client == null)
            {
                throw new Exception("Cliente a actualizar no fue encontrado");
            }
            else {
                await _repository.UpdateClient(client);
                return $"Cliente {client.nombre} fue actualizado correctamente";
            }

        }

    }
}

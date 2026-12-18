using ControlDeStock.Models;
using System.Net.Http.Json;

namespace ControlDeStock.Services
{
    public class MovimientoService
    {
        string url = "https://basededatosprueba-43f2.restdb.io/rest/movimiento?apikey=0eb02941b4157bb3f6f863477b58795b87db6";


        public async Task<List<Movimiento>?> GetAllAsync()
        {
            using (HttpClient client = new HttpClient())
            {
                var response = await client.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<List<Movimiento>>();
                }
                else
                {
                    throw new Exception("Error al obtener los movimientos");
                }
            }
        }
        public async Task<bool> DeleteAsync(string _id)
        {
            

            using (HttpClient client = new HttpClient())
            {
                // 1. Usamos la URL correcta apuntando al producto específico con su ID
                string url = $"https://basededatosprueba-43f2.restdb.io/rest/movimiento/{_id}?apikey=0eb02941b4157bb3f6f863477b58795b87db6";

                var response = await client.DeleteAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    return true;
                }
                else
                {
                    string errorDetalle = await response.Content.ReadAsStringAsync();
                    throw new Exception($"Error al eliminar el movimiento. Respuesta API: {errorDetalle}");
                }
            }
        }
                public async Task<bool> UpdateAsync(Movimiento movimiento)
        {
            if (string.IsNullOrWhiteSpace(movimiento._id))
                throw new Exception("El movimiento no tiene un ID válido");

            string urlById = $"https://basededatosprueba-43f2.restdb.io/rest/movimiento/{movimiento._id}?apikey=0eb02941b4157bb3f6f863477b58795b87db6";
            using (HttpClient client = new HttpClient())
            {
                var response = await client.PutAsJsonAsync(urlById, movimiento);
                if (response.IsSuccessStatusCode)
                {
                    return true;
                }
                else
                {
                    string errorDetalle = await response.Content.ReadAsStringAsync();
                    throw new Exception($"Error al actualizar el movimiento. Respuesta API: {errorDetalle}");
                }
            }
        }
        public async Task<bool> AddAsync(Movimiento movimiento)
        {
            using (HttpClient client = new HttpClient())
            {
                var response = await client.PostAsJsonAsync(url, movimiento);
                if (response.IsSuccessStatusCode)
                {
                    return true;
                }
                else
                {
                    string errorDetalle = await response.Content.ReadAsStringAsync();
                    throw new Exception($"Error al agregar el movimiento. Respuesta API: {errorDetalle}");
                }
            }
        }
    }
}

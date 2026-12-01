using System;
using System.Net.Http;
using Newtonsoft.Json;
using SharedModels;

namespace OrderApi.Infrastructure
{
    public class ProductServiceGateway : IServiceGateway<Product>
    {
        private static readonly HttpClient Client = new HttpClient();
        private readonly Uri productServiceBaseUrl;

        public ProductServiceGateway(Uri baseUrl)
        {
        }

        public Product Get(int id)
        {
            var url = new Uri(productServiceBaseUrl.AbsoluteUri.TrimEnd('/') + "/" + id);
            using (var response = Client.GetAsync(url).GetAwaiter().GetResult())
            {
                if (!response.IsSuccessStatusCode)
                {
                    return null;
                }
                var json = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                return JsonConvert.DeserializeObject<Product>(json);
            }
        }
    }
}

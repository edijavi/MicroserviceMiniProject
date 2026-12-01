using System;
using System.Net.Http;
using Newtonsoft.Json;
using SharedModels;

namespace OrderApi.Infrastructure
{
    public class CustomerServiceGateway : IServiceGateway<Customer>
    {
        private static readonly HttpClient Client = new HttpClient();
        private readonly Uri customerServiceBaseUrl;

        public CustomerServiceGateway(Uri baseUrl)
        {
        }

        public Customer Get(int id)
        {
            var url = new Uri(customerServiceBaseUrl.AbsoluteUri.TrimEnd('/') + "/" + id);
            using (var response = Client.GetAsync(url).GetAwaiter().GetResult())
            {
                if (!response.IsSuccessStatusCode)
                {
                    return null;
                }
                var json = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                return JsonConvert.DeserializeObject<Customer>(json);
            }
        }
    }
}

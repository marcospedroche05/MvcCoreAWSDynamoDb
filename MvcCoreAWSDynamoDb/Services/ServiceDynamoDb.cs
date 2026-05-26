using Amazon.DynamoDBv2.DataModel;
using Amazon.DynamoDBv2.DocumentModel;
using MvcCoreAWSDynamoDb.Models;

namespace MvcCoreAWSDynamoDb.Services
{
    public class ServiceDynamoDb
    {
        private IDynamoDBContext context;

        public ServiceDynamoDb(IDynamoDBContext context)
        {
            this.context = context;
        }

        public async Task CreateCocheAsync(Coche car)
        {
            await this.context.SaveAsync<Coche>(car);
        }

        public async Task DeleteCocheAsync(int idcoche)
        {
            await this.context.DeleteAsync<Coche>(idcoche);
        }

        public async Task<Coche> FindCocheAsync(int idcoche)
        {
            return await this.context.LoadAsync<Coche>(idcoche);
        }

        public async Task<List<Coche>> GetCochesAsync()
        {
            ITable tabla = this.context.GetTargetTable<Coche>();
            //LAS BBDD NOSQL NO SABEN SI QUEREMOS UNO, DOS O TODOS
            var scanOptions = new ScanOperationConfig();
            var results = tabla.Scan(scanOptions);
            //RESULTS SON OBJECTOS DOCUMENT
            //QUEREMOS RECUPERAR TODOS
            List<Document> data = await results.GetNextSetAsync();
            //REALIZAMOS LA CONVERSION UTILIZANDO EL CONTEXT
            List<Coche> cars = this.context.FromDocuments<Coche>(data).ToList();
            return cars;
        }

        public async Task<List<Coche>> GetCochesMarcaAsync(string marca)
        {
            List<ScanCondition> conditions = new List<ScanCondition>();
            conditions.Add(new ScanCondition("Marca", ScanOperator.Equal, marca));
            List<Coche> cars = await this.context.ScanAsync<Coche>(conditions).GetNextSetAsync();
            return cars;
        }
    }
}

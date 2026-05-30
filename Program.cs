
using FinanTech.Mappers;
using FinanTech.Services;
using FinanTech.Processors;
using FinanTech.Generators;
using FinanTech.Deliveries;

// 1. Read JSON
var jsonService = new JsonReaderService();
var clientsDto = jsonService.ReadClients("data.json");

// 2. DTO → MODEL
var clients = clientsDto.Select(ClientMapper.ToModel).ToList();

var client = clients.First();

// 3. Build report
var builder = new Builders();

var report = builder
    .AddHeader(client.FullName, client.AccountNumber, client.BankName)
    .AddTransactions(client.Transactions)
    .AddFooter()
    .Build();

// 4. Process
var processor = new DetailedProcessor();
processor.Process(report);

// 5. Generate
var generator = new PdfReportGenerator();
generator.Generate(report);

// 6. Deliver
var delivery = new EmailDelivery();
delivery.Deliver(report.FilePath);

Console.WriteLine("DONE");
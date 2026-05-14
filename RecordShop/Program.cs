using RecordShop;
using RecordShop.Domain;
using RecordShop.Loggers;
using RecordShop.Repositories;
using RecordShop.Services;


// Dependency Injection 
var logger = new ConsoleLogger();

// Inject Logger into the stores and collectors
var stockService = new StockService();
var repository = new RecordRepository("Data Source=recordshop.db");

var reidys = new RecordStore("Reidys", logger, stockService, repository);
var townsend = new RecordStore("Townsend Records, Clitheroe", logger, stockService, repository);
using var stephen = new RecordCollector("Stephen Mulhearn", logger);
stephen.SubscribeToStores([reidys, townsend, reidys]);
using var jane = new RecordCollector("Jane Francis", logger);
jane.SubscribeToStores([reidys, townsend]);

// Sample records
var innocents = new Album("The Innocents", "Erasure");
var col = new MusicSingle("Chains of Love", "Erasure");
var stop = new EP("Crackers International", "Erasure");

reidys.Buy(innocents);
reidys.Buy(col);

jane.UnsubscribeFromAllStores();

townsend.Buy(col);
townsend.Buy(stop);

using Microsoft.EntityFrameworkCore;
using WMS.Models;

namespace warehouse.DB_Context;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<AbcAnalysis> AbcAnalysis { get; set; }
    public DbSet<AgingReports> AgingReports { get; set; }
    public DbSet<Approvals> Approvals { get; set; }
    public DbSet<ApprovalRule> ApprovalRule { get; set; }
    public DbSet<Asset> Assets { get; set; }
    public DbSet<AssetMovement> AssetMovement { get; set; }
    public DbSet<BarcodeMaster> BarcodeMasters { get; set; }
    public DbSet<Bin> Bin { get; set; }
    public DbSet<BinWiseStock> BinWiseStocks { get; set; }
    public DbSet<Bom> Boms { get; set; }
    public DbSet<BomLine> BomLines { get; set; }
    public DbSet<Branch> Branch { get; set; }
    public DbSet<Category> Category { get; set; }
    public DbSet<Company> Company { get; set; }
    public DbSet<Customer> Customer{ get; set; }
    public DbSet<CustomerReturn> CustomerReturn { get; set; }
    public DbSet<Cyclecount> Cyclecount { get; set; }
    public DbSet<Cyclecountline> Cyclecountline { get; set; }
    public DbSet<DeadStock> DeadStock { get; set; }
    public DbSet<FastMovingStock> FastMovingStock { get; set; }
    public DbSet<Grn> Grn { get; set; }
    public DbSet<Grnline> Grnline { get; set; }
    public DbSet<Item> Item { get; set; }
    public DbSet<Manufacturer> Manufacturer { get; set; }
    public DbSet<NearExpiryStock> NearExpiryStock { get; set; }
    public DbSet<NotificationLog> NotificationLog { get; set; }
    public DbSet<NotificationRule> NotificationRule { get; set; }
    public DbSet<Package> Package { get; set; }
    public DbSet<PackageLine> PackageLine { get; set; }
    public DbSet<PickTask> PickTask { get; set; }
    public DbSet<PickWave> PickWave { get; set; }
    public DbSet<Project> Project { get; set; }
    public DbSet<ProjectStage> ProjectStage { get; set; }
    public DbSet<Purchaseorder> Purchaseorder { get; set; }
    public DbSet<Purchaseorderline> Purchaseorderline { get; set; }
    public DbSet<Purchaserequisition> Purchaserequisition { get; set; }
    public DbSet<Purchaserequisitionline> Purchaserequisitionline { get; set; }
    public DbSet<Qualityinspection> Qualityinspection { get; set; }
    public DbSet<Rack> Rack { get; set; }
    public DbSet<RackWiseStock> RackWiseStock { get; set; }
    public DbSet<Shelf> Shelf { get; set; }
    public DbSet<Shipment> Shipment { get; set; }
    public DbSet<ShipmentPackage> ShipmentPackage { get; set; }
    public DbSet<Stockledger> Stockledger { get; set; }
    public DbSet<Stockmovementlog> Stockmovementlog { get; set; }
    public DbSet<StockSummary> StockSummary { get; set; }
    public DbSet<Stocktransfer> Stocktransfer { get; set; }
    public DbSet<Stocktransferline> Stocktransferline { get; set; }
    public DbSet<Subcategory> Subcategory { get; set; }
    public DbSet<Uom> Uom { get; set; }
    public DbSet<Users> Users { get; set; }
    public DbSet<Vendor> Vendor { get; set; }
    public DbSet<VendorReturn> VendorReturn { get; set; }
    public DbSet<VendorReturnLine> VendorReturnLine { get; set; }
    public DbSet<Warehouse> Warehouse { get; set; }
    public DbSet<Zone> Zone { get; set; }
    public DbSet<ZoneWiseStock> ZoneWiseStock { get; set; }
    //public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options):base(options){}
    //public DbSet<AbcAnalysis> AbcAnalysiss => Set<AbcAnalysis>();
    //public DbSet<AgingReport> AgingReports => Set<AgingReport>();
    //public DbSet<Approval> Approvals => Set<Approval>();
    //public DbSet<ApprovalRule> ApprovalRules => Set<ApprovalRule>();
    //public DbSet<Asset> Assets => Set<Asset>();
    //public DbSet<AssetMovement> AssetMovements => Set<AssetMovement>();
    //public DbSet<BarcodeMaster> BarcodeMasters => Set<BarcodeMaster>();
    //public DbSet<Bin> Bins => Set<Bin>();
    //public DbSet<BinWiseStock> BinWiseStocks => Set<BinWiseStock>();
    //public DbSet<Bom> Boms => Set<Bom>();
    //public DbSet<BomLine> BomLines => Set<BomLine>();
    //public DbSet<Branch> Branchs => Set<Branch>();
    //public DbSet<Category> Categorys => Set<Category>();
    //public DbSet<Company> Companys => Set<Company>();
    //public DbSet<Customer> Customers => Set<Customer>();
    //public DbSet<CustomerReturn> CustomerReturns => Set<CustomerReturn>();
    //public DbSet<Cyclecount> Cyclecounts => Set<Cyclecount>();
    //public DbSet<Cyclecountline> Cyclecountlines => Set<Cyclecountline>();
    //public DbSet<DeadStock> DeadStocks => Set<DeadStock>();
    //public DbSet<FastMovingStock> FastMovingStocks => Set<FastMovingStock>();
    //public DbSet<Grn> Grns => Set<Grn>();
    //public DbSet<Grnline> Grnlines => Set<Grnline>();
    //public DbSet<Item> Items => Set<Item>();
    //public DbSet<Manufacturer> Manufacturers => Set<Manufacturer>();
    //public DbSet<NearExpiryStock> NearExpiryStocks => Set<NearExpiryStock>();
    //public DbSet<NotificationLog> NotificationLogs => Set<NotificationLog>();
    //public DbSet<NotificationRule> NotificationRules => Set<NotificationRule>();
    //public DbSet<Package> Packages => Set<Package>();
    //public DbSet<PackageLine> PackageLines => Set<PackageLine>();
    //public DbSet<PickTask> PickTasks => Set<PickTask>();
    //public DbSet<PickWave> PickWaves => Set<PickWave>();
    //public DbSet<Project> Projects => Set<Project>();
    //public DbSet<ProjectStage> ProjectStages => Set<ProjectStage>();
    //public DbSet<Purchaseorder> Purchaseorders => Set<Purchaseorder>();
    //public DbSet<Purchaseorderline> Purchaseorderlines => Set<Purchaseorderline>();
    //public DbSet<Purchaserequisition> Purchaserequisitions => Set<Purchaserequisition>();
    //public DbSet<Purchaserequisitionline> Purchaserequisitionlines => Set<Purchaserequisitionline>();
    //public DbSet<Qualityinspection> Qualityinspections => Set<Qualityinspection>();
    //public DbSet<Rack> Racks => Set<Rack>();
    //public DbSet<RackWiseStock> RackWiseStocks => Set<RackWiseStock>();
    //public DbSet<Shelf> Shelf => Set<Shelf>();
    //public DbSet<Shipment> Shipments => Set<Shipment>();
    //public DbSet<ShipmentPackage> ShipmentPackages => Set<ShipmentPackage>();
    //public DbSet<Stockledger> StockLedgers => Set<Stockledger>()
    //public DbSet<StockSummary> StockSummarys => Set<StockSummary>();
    //public DbSet<Stockledger> Stockledgers => Set<Stockledger>();
    //public DbSet<Stockmovementlog> Stockmovementlogs => Set<Stockmovementlog>();
    //public DbSet<Stocktransfer> Stocktransfers => Set<Stocktransfer>();
    //public DbSet<Stocktransferline> Stocktransferlines => Set<Stocktransferline>();
    //public DbSet<Subcategory> Subcategorys => Set<Subcategory>();
    //public DbSet<Uom> Uoms => Set<Uom>();
    //public DbSet<Users> Userss => Set<Users>();
    //public DbSet<Vendor> Vendors => Set<Vendor>();
    //public DbSet<VendorReturn> VendorReturns => Set<VendorReturn>();
    //public DbSet<VendorReturnLine> VendorReturnLines => Set<VendorReturnLine>();
    //public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    //public DbSet<Zone> Zones => Set<Zone>();
    //public DbSet<ZoneWiseStock> ZoneWiseStocks => Set<ZoneWiseStock>();
}

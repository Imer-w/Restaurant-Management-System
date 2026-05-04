namespace FastServePOS.Models
{
    public sealed class AppSettings
    {
        public string CompanyName { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string TaxNumber { get; set; }
        public string Currency { get; set; }
        public string LogoPath { get; set; }
        public string PrinterName { get; set; }
        public string BackupFolder { get; set; }
        public string LanguageCode { get; set; }
    }
}

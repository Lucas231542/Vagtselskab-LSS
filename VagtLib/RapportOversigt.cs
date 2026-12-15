namespace VagtLib;

public class RapportOversigt
{
    public int VagtRapportId { get; set; }
    public string Virksomhed { get; set; } = "";
    public DateTime StartTid { get; set; }
    public string MedarbejderNavn { get; set; } = "";
    public string Rapport { get; set; } = "";
    public DateTime? LaestAfAdmin { get; set; }
    public DateTime? GodkendtAfAdmin { get; set; } // US8 (Ahmad Jakob Meshal): null = kunden kan ikke se rapporten endnu

}
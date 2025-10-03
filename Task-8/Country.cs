namespace Task_8;

public class Country
{
    public Name Name { get; set; }
    public string Region { get; set; }
    public string Subregion { get; set; }
    public List<double> Latlng { get; set; }
    public double? Area { get; set; }
    public long? Population { get; set; }
}
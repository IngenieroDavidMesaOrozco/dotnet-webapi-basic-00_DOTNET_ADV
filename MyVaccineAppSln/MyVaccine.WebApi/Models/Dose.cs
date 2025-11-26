namespace MyVaccine.WebApi.Models
{
    public class Dose
    {
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty;

        public int VaccineId { get; set; }

        // Hacer la navegación opcional:
        public Vaccine? Vaccine { get; set; }
    }
}

namespace ClasesEjercicioPrueba.Models
{
    public class Vehiculo
    {
        public int Id { get; set; }  // PK Identity
        public string Marca { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public int Año { get; set; }
    }

    
}

namespace pruebaC.Domain.Entities
{
    //1
    public class Client
    {
        public int Id { get; set; }
        public string nombre { get; set; }
        public int edad { get; set; }

        public Client(string nombre, int edad)
        {
            this.nombre = nombre;
            this.edad = edad;
        }

        public Client(int Id, string nombre, int edad)
        {
            this.Id = Id;
            this.nombre = nombre;
            this.edad = edad;
        }

    }
}

namespace TDAs
{
    public class Registro
    {
        public int Id {  get; set; }
        public int Canal { get; set; }
        public string Operacion { get; set; }
        public string Payload { get; set; }
        public Registro()
        {
            Operacion = string.Empty;
            Payload = string.Empty;
        }
    }
}

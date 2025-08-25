namespace DesafioProjetoHospedagem.Models
{
    public class Reserva
    {
        public List<Pessoa> Hospedes { get; set; }
        public Suite Suite { get; set; }
        public int DiasReservados { get; set; }

        public Reserva() { }

        public Reserva(int diasReservados)
        {
            DiasReservados = diasReservados;
        }

        
        public void CadastrarHospedes(List<Pessoa> hospedes)
        {

            if (Suite == null)
            {
                throw new Exception("Suite não cadastrada na reserva.");
            }

            if (hospedes == null)
            {
                throw new ArgumentNullException(nameof(hospedes));
            }

            if (hospedes.Count > Suite.Capacidade)
            {
                throw new Exception("A suíte não comporta essa quantidade de hóspedes.");
            }

            Hospedes = hospedes;
        }

        public void CadastrarSuite(Suite suite)
        {
            Suite = suite;
        }

        public int ObterQuantidadeHospedes()
        {
            return Hospedes == null ? 0 : Hospedes.Count;
        }

        public decimal CalcularValorDiaria()
        {
            if (Suite == null)
                throw new Exception("Suite não cadastrada na reserva.");

          
            decimal valor = DiasReservados * Suite.ValorDiaria;

          
            if (DiasReservados >= 10)
            {
                valor = valor - (valor * 0.10m);
            }

            return valor;
        }

    }
}

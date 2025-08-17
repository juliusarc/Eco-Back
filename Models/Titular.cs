namespace eco_back.Models
{
    public class Titular
    {
        public string CPF { get; set; }
        public string Credencial { get; set; }
        public string Nome { get; set; }
        public char Sexo { get; set; }
        public DateTime DtNascimento { get; set; }
        public string FaixaANS { get; set; }
        public string EstadoCivil { get; set; }
        public string TipoSuplementar { get; set; }
        public string CEP { get; set; }
        public string Bairro { get; set; }
        public string Cidade { get; set; }
        public string Estado { get; set; }
        public bool StatusSegurado { get; set; } = true;
        public DateTime? DataInicio { get; set; }
        public DateTime? DataFim { get; set; }

        // Relação 1 -> N
        public ICollection<Dependente> Dependentes { get; set; }
    }
}

namespace eco_back.Models
{
    public class Dependente
    {
        public string CPF { get; set; }
        public string Credencial { get; set; }
        public string Nome { get; set; }
        public char Sexo { get; set; }
        public DateTime DtNascimento { get; set; }
        public string FaixaANS { get; set; }
        public string EstadoCivil { get; set; }
        public string GrauParentesco { get; set; }
        public string TipoSuplementar { get; set; }
        public bool StatusSegurado { get; set; } = true;
        public DateTime? DataInicio { get; set; }
        public DateTime? DataFim { get; set; }

        // FK
        public string CPFTitular { get; set; }
        public Titular Titular { get; set; }
    }
}
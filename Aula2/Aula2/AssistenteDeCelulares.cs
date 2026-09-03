namespace AssistenteDeCelulares 
{


    public class AssistenciaCelulares()
    {
        public string Tecnico { get; set; }
        public int CapacidadeTotalAparelhos { get; set; }
        public double PorcentagemPronta { get; set; }
        public double TaxaReparoPorHora { get; set; }

        public int CalcularAparelhosFaltantes()
        {
            return CapacidadeTotalAparelhos - PorcentagemPronta;
        }

        public double CalcularTempoRestanteHoras()
        {
            return TaxaReparoPorHora / PorcentagemPronta;
        }

        public double CalcularValorFaltante()
        {
            double CalcularAparelhosFaltantes() *150;
            return
        }

        public bool ReparoExpresso()
        {
            if (TaxaReparoPorHora >= 5 && CalcularTempoRestante() <= 1)
            {
                return true
            }
            else
            {
                return false
            }
        }
    }
}
namespace ConversaoTemperatura.Models
{
    public class Celsius
    {
        public double Valor { get; set; }
        public double Kelvin {  get; set; }
        public double Fahrenheit { get; set; }
        public double Rankinc { get; set; }
        public double Reaumur { get; set; }

     
    }
    public class Kelvin
    {
        public double Valor { get; set; }
        public double Celsius { get; set; }
        public double Fahrenheit { get; set; }
        public double Rankinc { get; set; }
        public double Reaumur { get; set; }

    }
    public class Fahrenheit
    {
        public double Valor { get; set; }
        public double Celsius { get; set; }
        public double Kelvin { get; set; }
        public double Rankinc { get; set; }
        public double Reaumur { get; set; }

    }
    public class Temperatura
    {
       
        
            public double Valor { get; set; }
            public string Escala { get; set; } = "Celsius"; // Celsius, Kelvin ou Fahrenheit

            public double Celsius { get; set; }
            public double Fahrenheit { get; set; }
            public double Kelvin { get; set; }
            public double Reaumur { get; set; }
            public double Rankine { get; set; }

        public void Calcular()
        {
            double celsius = 0;
            double kelvin = 0;
            double fahrenheit = 0;

            if (Escala == "Celsius")
            {
                celsius = Valor;
            }

            if (Escala == "Kelvin")
            {
                kelvin = Valor;
                celsius = kelvin - 273.15;
            }

            if (Escala == "Fahrenheit")
            {
                fahrenheit = Valor;
                celsius = (fahrenheit - 32) / 1.8;
            }

            Celsius = celsius;
            Fahrenheit = (celsius * 1.8) + 32;
            Kelvin = celsius + 273.15;
            Reaumur = celsius * 0.8;
            Rankine = Fahrenheit + 459.67;
        }

        }
}
